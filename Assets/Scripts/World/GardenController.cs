using System;
using UnityEngine;

namespace CelestialFarm
{
    public enum Window { None, Inventory, Market, Guide, Goals, Pause, ConfirmRestart }

    public sealed class GardenController : MonoBehaviour
    {
        public GardenMap map;
        public PlayerMotor player;
        public Spirit spiritPrefab;
        public Landscape landscape;

        public FarmState State => farm.State;
        public bool Paused => !session || session.Loading || farm == null || !State.IsPlaying || Panel != Window.None;
        public Window Panel { get; private set; }
        public bool ThreatInRange => spirit && spirit.WithinWard;
        public int Nearest { get; private set; } = -1;
        public int Hovered { get; private set; } = -1;
        public string DisplayName => session.DisplayName;
        public bool NeedsRescue => farm.NeedsRescue;
        public Spirit Enemy => spirit;

        GameSession session;
        GardenHud hud;
        GardenDialogs dialogs;
        GardenEffects fx;
        Farm farm;
        Spirit spirit;
        int queued = -1, preferred = -1;
        float saveTimer;
        bool ready;
        Camera view;

        void Start()
        {
            session = GameSession.Ensure();
            if (session.State == null)
            {
                try { session.Open(LocalStore.Guest); }
                catch (Exception) { session.Travel("MainMenu"); return; }
            }
            farm = session.Farm;
            if (!State.IsPlaying) { session.Travel("Result"); return; }
            view = landscape.GetComponent<Camera>();
            map.Init(State);
            player.Init(State);
            hud = gameObject.AddComponent<GardenHud>();
            hud.Init(this);
            fx = gameObject.AddComponent<GardenEffects>();
            fx.Init(hud.Overlay);
            dialogs = new GardenDialogs(this, hud.Modals);
            if (State.hasSpirit) SpawnSpirit(false);
            if (session.Notice != null) { hud.Toast(session.Notice); session.Notice = null; }
            Nearest = Closest();
            hud.Refresh();
            ready = true;
        }

        void Update()
        {
            if (!ready || session.Loading || !State.IsPlaying) return;
            if (Shortcuts()) return;
            if (Paused) return;

            float dt = Time.deltaTime;
            farm.Tick(dt);
            saveTimer += dt;
            if (saveTimer >= 5) Save();
            if (!State.hasSpirit && State.harvests > 0 && State.threatIn <= 0) SpawnSpirit(true);

            var mouse = (Vector2)view.ScreenToWorldPoint(Input.mousePosition);
            bool onUi = Ui.MouseOverUi();
            Hovered = onUi ? -1 : map.At(mouse);
            if (Hovered >= 0 && !State.Unlocked(Hovered)) Hovered = -1;

            Vector2 move = Controls.Move;
            player.SetInput(move);
            if (move.sqrMagnitude > .01f) preferred = queued = -1;
            if (!onUi && Input.GetMouseButtonDown(0)) ClickWorld(mouse);
            if (Paused) return;
            if (queued >= 0 && !player.WalkingTo)
            {
                int index = queued;
                queued = -1;
                if (player.Arrived) DoPlot(index);
                else hud.Toast("Đường bị chắn. Hãy đến gần ô đất hơn.");
            }
            Nearest = Closest();
            if (Controls.Down(KeyCode.E)) ActionAtPlayer();
            if (Paused) return;
            if (Controls.Down(KeyCode.Q)) Wind();
            if (Controls.Down(KeyCode.R)) Rain();
            if (Controls.Down(KeyCode.F)) Heal();
            if (Controls.Down(KeyCode.Space)) Ward();
            for (int i = 0; i < Herbs.Count; i++)
                if (Controls.Down(KeyCode.Alpha1 + i)) Select(i);
            State.playerX = player.Position.x;
            State.playerY = player.Position.y;
            player.bodyArt.color = State.grace > 0 && Mathf.Sin(State.played * 26) > 0 ? Ui.Coral : Color.white;
            map.Animate(State.played, player.Position, Ripe);
            hud.Refresh();
        }

        bool Shortcuts()
        {
            if (Controls.Down(KeyCode.Escape))
            {
                Show(Panel == Window.None ? Window.Pause : Panel == Window.ConfirmRestart ? Window.Pause : Window.None);
                return true;
            }
            if (Panel == Window.ConfirmRestart) return true;
            if (Controls.Down(KeyCode.B)) { Toggle(Window.Inventory); return true; }
            if (Controls.Down(KeyCode.M)) { Toggle(Window.Market); return true; }
            if (Controls.Down(KeyCode.H)) { Toggle(Window.Guide); return true; }
            return false;
        }

        public void ClickWorld(Vector2 point)
        {
            if (Paused) return;
            if ((point.x < -4.75f && point.y > 1.48f) || Vector2.Distance(point, new Vector2(-5.45f, .89f)) < .69f)
            {
                Show(Window.Market);
                return;
            }
            int index = map.At(point);
            queued = preferred = -1;
            if (index < 0) { player.WalkTo(point); return; }
            if (!State.Unlocked(index)) { Show(Window.Market); return; }
            if (CanReach(index))
            {
                player.Stop();
                DoPlot(index);
            }
            else
            {
                queued = index;
                Vector2 center = map.Center(index);
                float side = player.Position.x < center.x ? -.52f : .52f;
                player.WalkTo(center + new Vector2(side, -.52f));
            }
        }

        bool CanReach(int index) => index >= 0 && Vector2.Distance(player.Position, map.Center(index)) < 1.27f;

        int Closest()
        {
            if (preferred >= 0 && CanReach(preferred)) return preferred;
            int index = -1;
            float min = 1.12f;
            for (int i = 0; i < State.plots.Length; i++)
            {
                if (!State.Unlocked(i) || !CanReach(i)) continue;
                float distance = Vector2.Distance(map.Center(i), player.Position + Vector2.up * .29f);
                if (distance >= min) continue;
                min = distance;
                index = i;
            }
            return index;
        }

        public void ActionAtPlayer()
        {
            if (Paused) return;
            int index = Closest();
            if (index >= 0) { queued = -1; player.Stop(); DoPlot(index); }
            else if (player.Position.x < -4.1f && player.Position.y > -.35f) Show(Window.Market);
            else hud.Toast("Hãy đến gần ô đất hoặc nhấp chuột vào ô muốn chăm.");
        }

        public void Select(int index)
        {
            if (!Herbs.Exists(index)) return;
            State.selected = index;
            if (State.seeds[index] == 0 && Panel == Window.None) hud.Toast("Đã hết hạt này. Nhấn M để mua ở Dược Các.");
            hud.Refresh();
        }

        void DoPlot(int index)
        {
            preferred = index;
            Nearest = index;
            var p = State.plots[index];
            int kind = p.kind;
            int before = State.Level;
            var outcome = farm.Interact(index);
            var pos = map.Center(index);
            switch (outcome)
            {
                case Outcome.Waiting:
                    hud.Toast(Herbs.All[kind].Name + "  ·  Còn " + Mathf.CeilToInt(Herbs.All[kind].Seconds - p.elapsed) + " giây");
                    return;
                case Outcome.NoSeeds:
                    hud.Toast("Hết hạt " + Herbs.All[State.selected].Name + ". Chọn hạt khác hoặc nhấn M để mua.");
                    return;
                case Outcome.Plant:
                    SoundBus.Play(Cue.Seed);
                    fx.Burst(pos, Ui.Gold, 10, .6f);
                    break;
                case Outcome.Water:
                    SoundBus.Play(Cue.Water);
                    fx.Drops(pos, 14);
                    break;
                case Outcome.Harvest:
                    SoundBus.Play(Cue.Harvest);
                    fx.Burst(pos, Ui.LightGold, 17, .95f);
                    fx.Caption(pos, "+1 " + Herbs.All[kind].ShortName + "  ·  +" + Herbs.All[kind].Experience + " tu vi", Ui.LightGold);
                    break;
                default: return;
            }
            player.Act();
            map.Refresh(index);
            LevelUp(before);
            Save();
            hud.Refresh();
        }

        void LevelUp(int previous)
        {
            if (State.Level <= previous) return;
            string unlock = State.Level == 2 ? "Phong Thuật (Q)" : "Vũ Thuật (R)";
            if (previous == 1 && State.Level == 3) unlock = "Phong Thuật (Q) và Vũ Thuật (R)";
            hud.Toast("Đột phá " + State.Realm + "  ·  Mở " + unlock, 4);
            fx.Burst(player.Position, Ui.Mint, 28, 1.45f);
            SoundBus.Play(Cue.Level);
        }

        void Ripe(int i)
        {
            fx.Burst(map.Center(i), Ui.LightGold, 9, .85f);
            SoundBus.Play(Cue.Ripe);
        }

        public void Wind()
        {
            if (Paused) return;
            int before = State.Level, count = State.harvests;
            var outcome = farm.CastWind();
            if (outcome != Outcome.Wind) { hud.Toast(Message(outcome, 2)); return; }
            fx.Wave(player.Position, Ui.LightGold, 8);
            for (int i = 0; i < 15; i++)
                if (State.Unlocked(i)) fx.Burst(map.Center(i), Ui.Mint, 8, .94f);
            hud.Toast("Phong Thuật  ·  Đã thu " + (State.harvests - count) + " cây.");
            Cast();
            LevelUp(before);
        }

        public void Rain()
        {
            if (Paused) return;
            var outcome = farm.CastRain();
            if (outcome != Outcome.Rain) { hud.Toast(Message(outcome, 3)); return; }
            for (int i = 0; i < 15; i++)
                if (State.Unlocked(i)) fx.Drops(map.Center(i), 18);
            hud.Toast("Vũ Thuật  ·  Đã tưới tất cả cây khô.");
            Cast();
        }

        void Cast()
        {
            player.Act();
            map.RefreshAll();
            SoundBus.Play(Cue.Magic);
            Save();
            hud.Refresh();
        }

        public void Ward()
        {
            if (Paused) return;
            var outcome = farm.CastWard(ThreatInRange);
            if (outcome == Outcome.Cooldown) { hud.Toast(Message(outcome)); return; }
            fx.Wave(player.Position, Ui.Mint, 2.35f);
            if (outcome == Outcome.Repel)
            {
                fx.Burst(spirit.Position, Ui.Gold, 24, 1.18f);
                Despawn();
                hud.Toast("Đã trấn yêu  ·  +20 điểm");
            }
            else hud.Toast(State.hasSpirit ? "Yêu linh còn ở xa. Chờ nó vào vòng trấn." : "Chưa có yêu linh ở gần.");
            Cast();
        }

        void SpawnSpirit(bool isNew)
        {
            if (isNew)
            {
                State.hasSpirit = true;
                State.spiritX = player.Position.x > 0 ? -5.6f : 5.15f;
                State.spiritY = player.Position.y < 0 ? 1.7f : -2.4f;
                hud.Toast("Yêu linh xuất hiện! Đợi đến gần rồi nhấn Space.", 3.6f);
            }
            spirit = Instantiate(spiritPrefab, new Vector3(State.spiritX, State.spiritY, 0), Quaternion.identity);
            spirit.Init(this, player, new Vector2(State.spiritX, State.spiritY));
            fx.Burst(spirit.Position, Art.ColorOf("EB8CFD"), 22, 1);
        }

        void Despawn()
        {
            if (spirit) Destroy(spirit.gameObject);
            spirit = null;
        }

        public void SpiritContact(Spirit other)
        {
            if (other != spirit || Paused || farm.Contact() != Outcome.Hit) return;
            Despawn();
            fx.Burst(player.Position, Ui.Coral, 20, .9f);
            SoundBus.Play(Cue.Bruise);
            hud.Toast("Mất 1 tim  ·  Nhấn F để dùng đan hồi phục.");
            hud.Refresh();
            FinishOrSave();
        }

        public void Heal()
        {
            if (Panel != Window.None && Panel != Window.Inventory) return;
            var result = farm.UsePill();
            if (result == Outcome.Heal)
            {
                fx.Burst(player.Position, Ui.Mint, 15, .75f);
                SoundBus.Play(Cue.Harvest);
            }
            Tell(Message(result));
            if (result == Outcome.Heal) Save();
        }

        public void Trade(TradeAction action, int kind = -1)
        {
            if (Panel != Window.Market) return;
            int previous = State.stones;
            Outcome result;
            switch (action)
            {
                case TradeAction.Buy: result = farm.Buy(kind); break;
                case TradeAction.SellSeed: result = farm.SellSeed(kind); break;
                case TradeAction.Pill: result = farm.BuyPill(); break;
                case TradeAction.Expand: result = farm.Expand(); break;
                case TradeAction.Rescue: result = farm.Rescue(); break;
                default: result = farm.Sell(kind); break;
            }
            string message = result == Outcome.Sell ? "Đã bán  ·  +" + (State.stones - previous) + " linh thạch" : Message(result);
            if (result == Outcome.SellSeed) message = "Đã bán 1 hạt  ·  +" + (State.stones - previous) + " linh thạch. Đơn hàng chỉ tính cây đã hái.";
            Tell(message);
            if (previous == State.stones && result != Outcome.Rescue) return;
            SoundBus.Play(Cue.Coin);
            map.RefreshAll();
            FinishOrSave();
        }

        // One place for feedback. An open dialog has its own notice line, the garden uses a toast.
        void Tell(string message, float seconds = 2.5f)
        {
            if (Panel == Window.None) hud.Toast(message, seconds);
            else dialogs.Draw(Panel, message);
            hud.Refresh();
        }

        void FinishOrSave()
        {
            Save();
            if (State.IsPlaying) return;
            player.Pause(true);
            landscape.Frozen = true;
            session.Travel("Result");
        }

        public void Toggle(Window panel) => Show(Panel == panel ? Window.None : panel);

        public void Show(Window panel, string notice = "")
        {
            if (session.Loading || !State.IsPlaying) return;
            Panel = panel;
            if (panel != Window.None) hud.HideToast();
            queued = -1;
            landscape.Frozen = panel != Window.None;
            player.Pause(landscape.Frozen);
            dialogs.Draw(panel, notice);
            hud.Refresh();
        }

        public void SaveButton()
        {
            if (Save()) Show(Window.Pause, "Đã lưu vườn trên máy.");
        }

        bool Save()
        {
            saveTimer = 0;
            State.playerX = player.Position.x;
            State.playerY = player.Position.y;
            if (session.Save(out string message)) return true;
            Tell(message, 5);
            return false;
        }

        public void Restart()
        {
            if (!session.Restart(out string message)) Show(Window.Pause, message);
        }

        public void Leave()
        {
            if (Save()) session.LogOut();
        }

        public void Exit()
        {
            if (Save()) GameSession.Quit();
        }

        void OnApplicationFocus(bool focused)
        {
            if (focused || !ready || !session || session.Loading || !State.IsPlaying) return;
#if CELESTIAL_CAPTURE
            return;
#else
            if (Panel == Window.None) Show(Window.Pause);
            Save();
#endif
        }

        static string Message(Outcome outcome, int level = 0)
        {
            switch (outcome)
            {
                case Outcome.Buy: return "Đã mua và cất vào giỏ.";
                case Outcome.NoMoney: return "Chưa đủ linh thạch.";
                case Outcome.Expand: return "Đã mở thêm 3 ô đất.";
                case Outcome.FullyOpen: return "Vườn đã được mở rộng tối đa.";
                case Outcome.NoItems: return "Chưa có dược liệu để bán.";
                case Outcome.NoSeeds: return "Không còn hạt loại này để bán.";
                case Outcome.Heal: return "Đã dùng đan hồi phục.";
                case Outcome.NoPill: return "Hết đan. Mua thêm ở Dược Các.";
                case Outcome.FullHealth: return "Sinh lực đã đầy.";
                case Outcome.NoRipe: return "Chưa có cây chín để thu hoạch.";
                case Outcome.NoDry: return "Không có cây cần tưới.";
                case Outcome.NeedLevel: return "Đạt cấp " + level + " để mở kỹ năng này.";
                case Outcome.Cooldown: return "Kỹ năng đang hồi. Hãy đợi thêm một chút.";
                case Outcome.Rescue: return "Bạch Mi tặng bạn 2 hạt Bạch Linh Thảo.";
                default: return "";
            }
        }
    }

    public enum TradeAction { Buy, Sell, SellSeed, Pill, Expand, Rescue }
}
