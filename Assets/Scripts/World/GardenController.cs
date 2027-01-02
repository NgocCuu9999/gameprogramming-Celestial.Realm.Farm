using System;
using UnityEngine;

namespace CelestialFarm
{
    // Turns input into calls of the rules and shows what came of it. The rules themselves live in Farm.
    public sealed partial class GardenController : MonoBehaviour
    {
        public GardenMap map;
        public PlayerMotor player;
        public Monster monsterPrefab;
        public Landscape landscape;

        public Farm Farm { get; private set; }
        public FarmState State => Farm.State;
        public Battlefield Battlefield { get; private set; }
        public Station[] Stations { get; private set; }
        public Window Panel { get; private set; }
        public int Nearest { get; private set; } = -1;
        public int Hovered { get; private set; } = -1;
        public int FocusedPlot => Hovered >= 0 ? Hovered : Nearest;
        public Vector2? PointedWorld { get; private set; }
        public Station NearStation { get; private set; }
        public string DisplayName => session.DisplayName;
        public bool Practice => session.Practice;
        public bool NeedsRescue => Farm.Market.NeedsRescue;
        public bool Paused => !session || session.Loading || Farm == null || !State.IsPlaying || Panel != Window.None || crossing;

        const float ReachPlot = 1.27f, SaveEvery = 10, SaveSoon = 1.5f;
        GameSession session;
        GardenHud hud;
        GardenDialogs dialogs;
        GardenEffects fx;
        SkyEffects sky;
        int preferred = -1, gained, fresh;
        // What to do at the end of the way.
        Action plan;
        float sinceSave;
        bool ready, dirty, night;
        Season season;
        Weather weather;

        void Start()
        {
            session = GameSession.Ensure();
            if (session.State == null)
            {
                try { session.Open(LocalStore.Guest); }
                catch (Exception) { session.Travel("MainMenu"); return; }
            }
            Farm = session.Farm;
            // Nothing is left to do above the clouds when the game was closed right after a trial.
            if (!Farm.Tribulation.Ready) Farm.Tribulation.Leave();
            if (!State.IsPlaying) { session.Travel("Result"); return; }
            Stations = FindObjectsByType<Station>(FindObjectsSortMode.InstanceID);
            map.Init(State);
            player.Init(State, new Walkway());
            landscape.Target = player.transform;
            landscape.Snap();
            Battlefield = gameObject.AddComponent<Battlefield>();
            fx = gameObject.AddComponent<GardenEffects>();
            Battlefield.Init(this, monsterPrefab, fx);
            hud = gameObject.AddComponent<GardenHud>();
            hud.Init(this);
            fx.Init(hud.Labels.Layer);
            dialogs = new GardenDialogs(this, hud.Modals);
            sky = gameObject.AddComponent<SkyEffects>();
            sky.OnBolt = Battlefield.Bolt;
            sky.Init(Farm, landscape, player.transform);
            gameObject.AddComponent<Wildlife>().Init(this);
            Farm.Hero.LevelGained += OnLevel;
            InitJourney();
            (season, weather, night) = (Farm.Sky.Season, Farm.Sky.Weather, Farm.Sky.Night);
            if (session.Notice != null) { hud.Toast(session.Notice, session.Revived ? 7 : 4); session.Notice = null; }
            if (session.Revived) Awaken();
            Look();
            hud.Refresh();
            ready = true;
        }

        void OnDestroy()
        {
            if (Farm != null) Farm.Hero.LevelGained -= OnLevel;
            DetachJourney();
            SoundBus.Surround(Ambience.None);
        }

        void OnLevel(int level, bool first)
        {
            gained++;
            if (first) fresh++;
        }

        void Update()
        {
            if (!ready || session.Loading) return;
            sinceSave += Time.unscaledDeltaTime;
            if (session.SaveTrouble(out string trouble)) ReportSaveError(trouble);
            if (!State.IsPlaying || crossing || hud.HandleInput(Time.unscaledDeltaTime) || Shortcuts()) return;
            float dt = Time.deltaTime;
            if (Paused)
            {
                // Watered plants follow the real clock, no matter which window is open.
                Farm.Field.Rest(dt);
                if (Panel == Window.Journal) dialogs.Journal.TickFire(dt);
                return;
            }
            State.playerX = player.Position.x;
            State.playerY = player.Position.y;
            Farm.Battle.Quiet = hud.Calm;
            Farm.Tick(dt);
            TickJourney(dt);
            if (Paused) return;
            player.speed = Farm.Hero.Speed;
            Battlefield.Tick();
            Announce();
            if (sinceSave >= (dirty ? SaveSoon : SaveEvery)) { Stamp(); session.SaveAside(); }

            var mouse = landscape.ToWorld(Controls.Pointer);
            bool click = Controls.Down(KeyCode.Mouse0);
            bool onUi = Ui.MouseOverUi(click);
            PointedWorld = onUi ? (Vector2?)null : mouse;
            Hovered = onUi ? -1 : map.At(mouse);
            if (Hovered >= 0 && !State.Unlocked(Hovered)) Hovered = -1;

            // Nobody leaves the dais during the trial.
            bool trial = State.journey.Trial;
            var move = trial ? Vector2.zero : Controls.Move;
            player.SetInput(move);
            if (move.sqrMagnitude > .01f) DropPlans();
            if (click && !onUi && !hud.DismissMenu())
            {
                if (trial) Guard();
                else ClickWorld(mouse);
            }
            if (Paused) return;
            Arrive();
            Look();
            Keys(onUi);
            if (Paused) return;
            State.playerX = player.Position.x;
            State.playerY = player.Position.y;
            player.bodyArt.color = (State.grace > 0 || shock > 0) && Mathf.Sin(State.played * 26) > 0 ? Ui.Coral : Color.white;
            map.Animate(State.played, Farm.Sky.Weather == Weather.Gale ? 1 : 0, 1 - Farm.Sky.Daylight, player.Position, Ripe);
            Celebrate();
            hud.Tick(dt);
        }

        bool Shortcuts()
        {
            if (Controls.Down(KeyCode.Escape))
            {
                Show(Panel == Window.None ? Window.Pause : Panel == Window.ConfirmRestart ? Window.Pause : Window.None);
                return true;
            }
            if (Panel == Window.ConfirmRestart || Panel == Window.ConfirmUproot) return true;
            if (Farm.Alchemy.Running) return false;
            if (JourneyShortcuts()) return true;
            if (Controls.Down(KeyCode.B)) return Toggle(Window.Bag);
            if (Controls.Down(KeyCode.M)) return Toggle(Window.Market);
            if (Controls.Down(KeyCode.T)) return Toggle(Window.Herbal);
            if (Controls.Down(KeyCode.C)) return Toggle(Window.Stats);
            if (Controls.Down(KeyCode.L)) return Toggle(Window.Sky);
            if (Controls.Down(KeyCode.O)) return Toggle(Window.Orders);
            if (Controls.Down(KeyCode.H)) return Toggle(Window.Guide);
            if (Panel == Window.None) return false;
            float wheel = Input.mouseScrollDelta.y;
            if (wheel < 0 || Controls.Down(KeyCode.RightArrow)) dialogs.Turn(1);
            else if (wheel > 0 || Controls.Down(KeyCode.LeftArrow)) dialogs.Turn(-1);
            return false;
        }

        void Keys(bool onUi)
        {
            if (!State.journey.Trial && Controls.Down(KeyCode.E)) ActionAtPlayer();
            if (Paused) return;
            if (Controls.Down(KeyCode.F)) Heal();
            // The sword may be swung by holding the key down. A guard needs the right moment.
            if (Controls.Down(KeyCode.Space) || !Away && Input.GetKey(KeyCode.Space) && State.wardCooldown <= 0) Ward();
            if (Controls.Down(KeyCode.K)) CastTechnique();
            for (int i = 0; i < QuickBar.Keys.Length; i++)
                if (Controls.Down(QuickBar.Keys[i])) QuickCast((Rite)i);
            if (Paused || Away) return;
            if (Controls.Down(KeyCode.Q)) Wind();
            if (Controls.Down(KeyCode.R)) Rain();
            if (Controls.Down(KeyCode.G)) Sow();
            if (Controls.Down(KeyCode.V)) Discharge();
            if (Controls.Down(KeyCode.X)) AskUproot();
            for (int i = 0; i < FarmState.QuickSlots; i++)
                if (Controls.Down(KeyCode.Alpha1 + i)) Select(i);
            float wheel = onUi ? 0 : Input.mouseScrollDelta.y;
            if (wheel != 0) Cycle(wheel < 0 ? 1 : -1);
        }

        // What the player is standing next to. E belongs to the nearest thing, so only one of the three stays set.
        // The stone from the sky lies there for a minute only, so within reach it comes before everything else.
        void Look()
        {
            NearStation = null;
            NearbyResident = -1;
            Nearest = AtMeteor || State.journey.Trial ? -1 : Closest();
            if (AtMeteor || State.journey.Trial) return;
            // Without a storm to call, the way home is all that is left up there, no matter where the hero stands.
            if (Away && !Farm.Tribulation.Ready) { NearStation = Array.Find(Stations, s => s.place == Place.Return); return; }
            float best = Nearest >= 0 ? Vector2.Distance(map.Center(Nearest), player.Position) : float.MaxValue;
            foreach (var station in Stations)
                if (station.Near(player.Position) && station.Distance(player.Position) <= best)
                {
                    best = station.Distance(player.Position);
                    NearStation = station;
                    Nearest = -1;
                }
            NearbyResident = life ? life.People.Closest(player.Position, Mathf.Min(TalkReach, best)) : -1;
            if (NearbyResident < 0) return;
            NearStation = null;
            Nearest = -1;
        }

        void DropPlans()
        {
            preferred = -1;
            plan = null;
        }

        void Arrive()
        {
            if (player.WalkingTo || plan == null) return;
            var then = plan;
            plan = null;
            if (player.Arrived) then();
            else hud.Toast("Đường bị chắn. Hãy đi vòng rồi thử lại.");
        }

        public void WalkTo(Vector2 point)
        {
            if (Paused) return;
            DropPlans();
            player.WalkTo(point);
            fx.Wave(player.Limit(point), Ui.Cream, .3f);
        }

        public void ClickWorld(Vector2 point)
        {
            if (Paused) return;
            DropPlans();
            foreach (var monster in Battlefield.Bodies)
                if (monster && !monster.Beaten && Vector2.Distance(point, monster.Position + Vector2.up * .4f) < .7f)
                {
                    if (Vector2.Distance(monster.Position, player.Position) < Battle.Range) Ward();
                    else player.WalkTo(monster.Position);
                    return;
                }
            if (ClickValley(point)) return;
            Station station = null;
            foreach (var s in Stations)
                if (s.Contains(point) && (!station || s.Position.y < station.Position.y)) station = s;
            if (station)
            {
                if (station.Near(player.Position)) { player.Stop(); Use(station); return; }
                player.WalkTo(station.Spot);
                plan = () => Use(station);
                return;
            }
            int index = map.At(point);
            if (index < 0) { WalkTo(point); return; }
            if (!State.Unlocked(index)) { ShowLand(); return; }
            if (CanReach(index))
            {
                player.Stop();
                DoPlot(index);
                return;
            }
            var center = map.Center(index);
            player.WalkTo(center + new Vector2(player.Position.x < center.x ? -.52f : .52f, -.52f));
            plan = () => DoPlot(index);
        }

        bool CanReach(int index) => index >= 0 && Vector2.Distance(player.Position, map.Center(index)) < ReachPlot;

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
            Look();
            plan = null;
            if (AtMeteor) { player.Stop(); PickUp(); }
            else if (NearbyResident >= 0) Talk(NearbyResident);
            else if (NearStation) { player.Stop(); Use(NearStation); }
            else if (Nearest >= 0) { player.Stop(); DoPlot(Nearest); }
            else hud.Toast(Away ? "Hãy bước lên bệ đá giữa sân, hoặc qua cổng về vườn." : "Hãy đến gần ô đất hoặc một nơi có bảng tên.");
        }

        void Use(Station station)
        {
            switch (station.place)
            {
                case Place.Shop: Show(Window.Market); break;
                case Place.Orders: Show(Window.Orders); break;
                case Place.Sundial: Show(Window.Sky); break;
                case Place.Stele: Show(Window.Stats); break;
                case Place.Furnace: Show(Window.Furnace); break;
                case Place.Dummy: Ward(); break;
                case Place.Spring: Drink(); break;
                case Place.Pavilion: Meditate(); break;
                case Place.Rift:
                    if (!Battlefield.Lure(station.Position)) hud.Toast("Hãy trấn hết yêu quái trong vườn trước.");
                    break;
                case Place.Altar: Altar(); break;
                case Place.Gate: EnterGate(); break;
                case Place.Dais: StepOnDais(); break;
                case Place.Return: GoHome(); break;
            }
        }

        void Drink()
        {
            var result = Farm.Drink();
            if (result != Outcome.Drink)
            {
                hud.Toast(result == Outcome.Cooldown ? "Suối đang tụ linh khí. Quay lại sau " + Herbs.Time(State.springCooldown) + "." : Message(result));
                return;
            }
            SoundBus.Play(Cue.Drink);
            fx.Drops(player.Position, 24);
            fx.Burst(player.Position, Ui.Mint, 20, .9f);
            hud.Toast("Nước Linh Tuyền hồi đầy sinh lực.");
            dirty = true;
        }

        void Meditate()
        {
            float skipped = Farm.Sky.UntilTurn;
            var result = Farm.Meditate();
            if (result != Outcome.Meditate)
            {
                hud.Toast(result == Outcome.Danger ? State.HasFoes ? "Yêu quái còn trong vườn, chưa thể tọa thiền." : "Đại yêu sắp tới, chưa thể tọa thiền." :
                    "Tâm chưa tĩnh lại. Chờ " + Herbs.Time(State.restCooldown) + ".");
                return;
            }
            SoundBus.Play(Cue.Magic);
            hud.Blink();
            map.RefreshAll();
            night = Farm.Sky.Night;
            hud.Toast("Tọa thiền đến " + (night ? "tối" : "sáng") + ". Vườn lớn thêm " + Herbs.Time(skipped) + ".", 3.5f);
            Save();
        }

        public void Select(int slot)
        {
            int kind = State.quick[slot];
            if (kind < 0) { hud.Toast("Ô này còn trống. Nhấn T để chọn hạt trong Dược Phổ."); return; }
            Farm.Market.Pick(kind);
            if (State.seeds[kind] == 0 && Panel == Window.None) hud.Toast("Đã hết hạt " + Herbs.All[kind].Name + ". Nhấn M để mua ở Dược Các.");
            hud.Refresh();
        }

        void Cycle(int step)
        {
            int at = Array.IndexOf(State.quick, State.selected);
            for (int i = 1; i < FarmState.QuickSlots; i++)
            {
                int slot = ((at + step * i) % FarmState.QuickSlots + FarmState.QuickSlots) % FarmState.QuickSlots;
                if (State.quick[slot] < 0) continue;
                Select(slot);
                return;
            }
        }

        // From the bag or the book: take this seed and go back to the garden.
        public void Choose(int kind)
        {
            Farm.Market.Pick(kind);
            Show(Window.None);
            hud.Toast(State.seeds[kind] > 0 ? "Đang cầm hạt " + Herbs.All[kind].Name + "." : "Chưa có hạt " + Herbs.All[kind].Name + ". Nhấn M để mua.");
        }

        void DoPlot(int index)
        {
            preferred = Nearest = index;
            var plot = State.plots[index];
            int kind = plot.kind;
            var outcome = Farm.Field.Interact(index);
            var pos = map.Center(index);
            switch (outcome)
            {
                case Outcome.Waiting:
                    hud.Toast(Herbs.All[kind].Name + "  ·  Còn " + Herbs.Time(Farm.Field.Remaining(plot)) + ". Nhấn X nếu muốn nhổ.");
                    return;
                case Outcome.NoSeeds:
                    hud.Toast("Hết hạt " + Herbs.All[State.selected].Name + ". Chọn hạt khác hoặc nhấn M để mua.");
                    return;
                case Outcome.NoMoney:
                    hud.Toast("Ô đất này đã vỡ. Cần " + Ui.Number(Raid.PlotPrice(State)) + " nguyên thạch để sửa.");
                    return;
                case Outcome.Mend:
                    SoundBus.Play(Cue.Seed);
                    fx.Burst(pos, Ui.Gold, 18, .8f);
                    fx.Caption(pos, "Đã sửa đất  ·  -" + Ui.Number(Raid.PlotPrice(State)), Ui.LightGold);
                    break;
                case Outcome.Plant:
                    SoundBus.Play(Cue.Seed);
                    fx.Burst(pos, Ui.Gold, 10, .6f);
                    break;
                case Outcome.Water:
                    SoundBus.Play(Cue.Water);
                    fx.Drops(pos, 14);
                    break;
                case Outcome.Harvest:
                    var herb = Herbs.All[kind];
                    SoundBus.Play(Cue.Harvest);
                    fx.Burst(pos, Ui.LightGold, 17, .95f);
                    fx.Caption(pos, "+" + Farm.Field.LastAmount + " " + herb.Name + "  ·  +" + Farm.Field.LastExperience + " tu vi", Ui.LightGold);
                    AnnounceHarvest();
                    break;
                default: return;
            }
            player.Work(outcome);
            map.Refresh(index);
            dirty = true;
            hud.Refresh();
        }

        void AskUproot()
        {
            int index = Hovered >= 0 && CanReach(Hovered) ? Hovered : Nearest;
            if (index < 0 || State.plots[index].kind < 0) { hud.Toast("Đứng cạnh cây muốn nhổ rồi nhấn X."); return; }
            if (State.plots[index].Stage == Stage.Ripe) { DoPlot(index); return; }
            preferred = index;
            Show(Window.ConfirmUproot, "Nhổ " + Herbs.All[State.plots[index].kind].Name + "? " + (State.level < Ascension.Required(Rite.Revive) ?
                "Cây chưa chín và hạt giống sẽ mất." : "Phím " + QuickBar.Signs[(int)Rite.Revive] + " hồi sinh được cây này, cho đến khi bạn nhổ cây khác."));
        }

        public void Uproot()
        {
            int index = preferred;
            Show(Window.None);
            if (Farm.Field.Uproot(index) != Outcome.Uproot) return;
            SoundBus.Play(Cue.Seed);
            fx.Burst(map.Center(index), Art.ColorOf("C98043"), 14, .7f);
            map.Refresh(index);
            Save();
        }

        void Celebrate()
        {
            if (gained == 0) return;
            hud.LevelUp(State.level, gained, fresh);
            gained = fresh = 0;
            fx.Burst(player.Position, Ui.Mint, 28, 1.45f);
            fx.Burst(player.Position, Ui.LightGold, 18, 1.1f);
            fx.Wave(player.Position, Ui.LightGold, 2.4f);
            SoundBus.Play(Cue.Level);
            dirty = true;
        }

        void Ripe(int i)
        {
            if (!landscape.Sees(map.Center(i), 0)) return;
            fx.Burst(map.Center(i), Ui.LightGold, 9, .85f);
            SoundBus.Play(Cue.Ripe);
        }

        // Tells about a new season, nightfall and changes of the weather.
        void Announce()
        {
            var now = Farm.Sky;
            bool away = Away;
            SoundBus.Surround(away ? State.journey.Trial ? Ambience.Rain : Ambience.None :
                now.Raining ? Ambience.Rain : now.Night && now.Season != Season.Winter ? Ambience.Crickets : Ambience.None);
            // Above the clouds nobody cares for the weather of the garden.
            if (away) { }
            else if (now.Season != season) hud.Toast("Sang mùa " + Herbs.Name(now.Season) + ". Cây mùa " + Herbs.Name(now.Season) + " lớn nhanh hơn 25%.", 3.5f);
            else if (now.Weather != weather) hud.Toast(Almanac.Name(now.Weather) + "  ·  " + Almanac.Effect(now.Weather), 3.2f);
            else if (now.Night != night) hud.Toast(now.Night ? "Trời tối. Yêu quái mạnh và hung hơn, thưởng cũng nhiều hơn." : "Trời sáng. Một ngày mới trong cốc.", 3.2f);
            (season, weather, night) = (now.Season, now.Weather, now.Night);
        }

        public void Wind()
        {
            if (Paused) return;
            var outcome = Farm.Field.CastWind();
            if (outcome != Outcome.Wind) { hud.Toast(Message(outcome, Field.WindLevel)); return; }
            fx.Wave(player.Position, Ui.LightGold, 8);
            Everywhere(at => fx.Burst(at, Ui.Mint, 6, .94f));
            hud.Toast("Phong Thuật  ·  Thu " + Farm.Field.LastAmount + " cây  ·  +" + Ui.Number(Farm.Field.LastExperience) + " tu vi");
            Cast();
            AnnounceHarvest();
        }

        public void Rain()
        {
            if (Paused) return;
            var outcome = Farm.Field.CastRain();
            if (outcome != Outcome.Rain) { hud.Toast(Message(outcome, Field.RainLevel)); return; }
            Everywhere(at => fx.Drops(at, 14));
            hud.Toast("Vũ Thuật  ·  Đã tưới " + Farm.Field.LastAmount + " cây.");
            Cast();
        }

        public void Sow()
        {
            if (Paused) return;
            var outcome = Farm.Field.CastSow();
            if (outcome != Outcome.Sow)
            {
                hud.Toast(outcome == Outcome.NoSeeds ? "Hết hạt " + Herbs.All[State.selected].Name + ". Nhấn M để mua." : Message(outcome, Field.SowLevel));
                return;
            }
            Everywhere(at => fx.Burst(at, Ui.Gold, 5, .6f));
            hud.Toast("Địa Thuật  ·  Đã gieo " + Farm.Field.LastAmount + " ô " + Herbs.All[State.selected].Name + ".");
            Cast();
        }

        void Everywhere(Action<Vector2> effect)
        {
            for (int i = 0; i < Beds.Count; i++)
                if (State.Unlocked(i) && landscape.Sees(map.Center(i))) effect(map.Center(i));
        }

        void Cast()
        {
            player.Act();
            map.RefreshAll();
            SoundBus.Play(Cue.Magic);
            dirty = true;
            hud.Refresh();
        }

        public void Ward()
        {
            if (Paused) return;
            if (Away) Guard();
            else if (Battlefield.Strike()) dirty = true;
        }

        // After a bump: either the round is lost or it goes on with less health.
        public void Wounded()
        {
            if (State.IsPlaying) dirty = true;
            else FinishOrSave();
        }

        public void Heal()
        {
            if (Panel != Window.None && Panel != Window.Bag) return;
            var result = Farm.UsePill();
            if (result == Outcome.Heal)
            {
                fx.Burst(player.Position, Ui.Mint, 15, .75f);
                SoundBus.Play(Cue.Harvest);
                dirty = true;
            }
            Tell(result == Outcome.Cooldown ? "Giữa hai tia sét chỉ kịp nuốt một viên đan." : Message(result));
        }

        public void Buy(int kind, int amount) => Trade(Farm.Market.Buy(kind, amount), "Đã mua hạt " + Herbs.All[kind].Name + ". Trong giỏ có ", kind);
        public void SellSeed(int kind, int amount) => Trade(Farm.Market.SellSeed(kind, amount), "Đã trả lại hạt " + Herbs.All[kind].Name + ". Còn ", kind);
        public void BuyPill() => Trade(Farm.Market.BuyPill(), "Đã mua 1 đan hồi phục.");
        public void Expand() => Trade(Farm.Market.Expand(), "Đã mở " + Beds.Name(Mathf.Max(0, State.expansions - 1)) + ", thêm 3 ô đất.");
        public void Rescue() => Trade(Farm.Market.Rescue(), "Bạch Mi tặng bạn 2 hạt " + Herbs.All[0].Name + ".");
        public void BuyMedicine(Medicine medicine, bool crystals) => Trade(Farm.Pharmacy.Buy(medicine, crystals),
            "Đã mua " + Farm.Pharmacy.Name(medicine) + ". " + Farm.Pharmacy.Note(medicine) + ".");
        public void Brew(Brew brew) => Trade(Farm.Furnace.Make(brew), "Đã luyện " + Furnace.Name(brew) + ". " + Furnace.Note(brew) + ".");
        public void Raise(Trait trait, int amount) => Trade(Farm.Hero.Raise(trait, amount), Cultivator.Name(trait) + " tăng lên " + State.traits[(int)trait] + ".");
        public void Forget() => Trade(Farm.Hero.Forget(), "Đã lấy lại mọi điểm thuộc tính.");

        public void Sell(int kind, int amount)
        {
            int before = State.stones;
            var outcome = Farm.Market.Sell(kind, amount);
            Trade(outcome, "Đã bán  ·  +" + Ui.Number(State.stones - before) + " nguyên thạch");
        }

        void Trade(Outcome outcome, string message, int seeds = -1)
        {
            bool done = outcome == Outcome.Buy || outcome == Outcome.Sell || outcome == Outcome.SellSeed || outcome == Outcome.Expand ||
                outcome == Outcome.Rescue || outcome == Outcome.Brew || outcome == Outcome.Raise || outcome == Outcome.Forget || outcome == Outcome.Mend;
            Tell(!done ? Message(outcome) : seeds >= 0 ? message + State.seeds[seeds] + " hạt." : message);
            if (!done) return;
            SoundBus.Play(outcome == Outcome.Brew || outcome == Outcome.Raise || outcome == Outcome.Forget ? Cue.Magic : Cue.Coin);
            map.RefreshAll();
            FinishOrSave();
        }

        // One place for feedback. An open dialog has its own notice line, the garden uses a toast.
        public void Tell(string message, float seconds = 2.5f)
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

        bool Toggle(Window panel)
        {
            Show(Panel == panel ? Window.None : panel);
            return true;
        }

        void ShowLand()
        {
            dialogs.Market.Go(MarketDialog.Shelf.Land);
            Show(Window.Market);
        }

        public void ShowMedicine()
        {
            dialogs.Market.Go(MarketDialog.Shelf.Medicine);
            Show(Window.Market);
        }

        public void Show(Window panel, string notice = "")
        {
            if (session.Loading || !State.IsPlaying) return;
            if (panel != Window.Journal && Farm.Alchemy.Running) Farm.Alchemy.Cancel();
            Panel = panel;
            hud.DialogChanged();
            plan = null;
            landscape.Frozen = panel != Window.None;
            player.Pause(landscape.Frozen);
            dialogs.Draw(panel, notice);
            hud.Refresh();
        }

        public void SaveButton()
        {
            if (Practice) { Show(Window.Pause, "Vườn mẫu chỉ dùng thử và không ghi ra máy."); return; }
            if (Save()) Show(Window.Pause, "Đã lưu vườn trên máy.");
        }

        void Stamp()
        {
            // The clock can run ahead of the frames when the window was in the background or the computer slept.
            long missed = GameSession.Now - State.savedUtc - (long)sinceSave;
            if (State.savedUtc > 0 && missed > 5) Farm.Field.Rest(Math.Min(missed, LocalStore.MaxAbsence));
            sinceSave = 0;
            dirty = false;
            State.playerX = player.Position.x;
            State.playerY = player.Position.y;
        }

        bool Save()
        {
            Stamp();
            if (session.Save(out string message)) return true;
            ReportSaveError(message);
            return false;
        }

        void ReportSaveError(string message)
        {
            if (hud.Hidden) hud.DialogChanged();
            Tell(message, 5);
        }

        public void NextOrder()
        {
            Farm.State.NextOrder();
            Save();
            Show(Window.Orders);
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
            if (!ready || !session || session.Loading || !State.IsPlaying) return;
#if CELESTIAL_CAPTURE
            return;
#else
            if (!focused && Panel == Window.None) Show(Window.Pause);
            Save();
#endif
        }

        static string Message(Outcome outcome, int level = 0)
        {
            switch (outcome)
            {
                case Outcome.NoMoney: return "Chưa đủ nguyên thạch.";
                case Outcome.NoCrystal: return "Chưa đủ linh tinh. Chỉ đại yêu mới làm rơi linh tinh.";
                case Outcome.Broken: return "Chưa thể luyện. Lò đan đã vỡ, hãy dựng lại trước.";
                case Outcome.FullyOpen: return "Vườn đã mở hết 30 ô đất.";
                case Outcome.NoItems: return "Chưa đủ dược liệu.";
                case Outcome.NoSeeds: return "Không còn hạt loại này.";
                case Outcome.Heal: return "Đã dùng đan, hồi 40% sinh lực.";
                case Outcome.NoPill: return "Hết đan. Mua thêm ở Dược Các hoặc luyện ở lò đan.";
                case Outcome.FullHealth: return "Sinh lực đã đầy.";
                case Outcome.NoRipe: return "Chưa có cây chín để thu hoạch.";
                case Outcome.NoDry: return "Không có cây cần tưới.";
                case Outcome.NoRoom: return "Không còn ô đất trống.";
                case Outcome.NeedLevel: return "Đạt cấp " + level + " để mở kỹ năng này.";
                case Outcome.Cooldown: return "Kỹ năng đang hồi. Hãy đợi thêm một chút.";
                case Outcome.NoPoints: return "Chưa có điểm thuộc tính. Hãy lên cấp.";
                case Outcome.FullTrait: return "Thuộc tính này đã đạt tối đa.";
                default: return "";
            }
        }
    }
}
