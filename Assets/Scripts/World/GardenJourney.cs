using UnityEngine;

namespace CelestialFarm
{
    public sealed partial class GardenController
    {
        // A little less than the reach of a station, because people stand closer to the paths.
        const float TalkReach = .91f;
        ValleyLife life;
        bool gateShown, trialOver;
        Festival eventShown;
        int knownLines;
        float cloneDelay, slowRefresh;

        public int Speaker { get; private set; } = 7;
        public int NearbyResident { get; private set; } = -1;
        public Residents People => life ? life.People : null;
        public bool MeteorLanded => life && life.MeteorLanded && Farm.Events.Meteor;
        public bool AtMeteor => MeteorLanded && Vector2.Distance(player.Position, ValleyLife.Meteor) < 1.75f;

        public void Talk(int who)
        {
            if (Paused || who < 0 || who >= ResidentDialog.Names.Length) return;
            Speaker = who;
            player.Stop();
            Show(Window.Conversation);
        }

        // The beast has no words. It is won over on the page of events.
        void Meet(int who)
        {
            if (who == Residents.Beast) Journal(JourneyTab.Events);
            else Talk(who);
        }

        // People, visitors and the fallen stone. The player walks up to them first, like to everything else in the garden.
        bool ClickValley(Vector2 point)
        {
            if (!life) return false;
            if (life.StoneAt(point)) { WalkToMeteor(); return true; }
            int who = life.People.At(point);
            if (who < 0) return false;
            Vector2 feet = life.People.Feet(who), way = player.Position - feet;
            if (way.magnitude < TalkReach) { player.Stop(); Meet(who); return true; }
            player.WalkTo(feet + way.normalized * .72f);
            plan = () => { if (life.People.Here(who)) Meet(who); };
            return true;
        }

        bool ClickPet(Vector2 point)
        {
            int pet = life ? life.PetAt(point) : -1;
            if (pet < 0) return false;
            if (pet == (int)Spirit.Fox) Talk(7);
            else Journal(JourneyTab.Pets);
            return true;
        }

        void PickUp()
        {
            if (Farm.Events.Meteor) Record(Farm.Events.Collect());
        }

        void InitJourney()
        {
            Farm.Field.Lineage.Observe();
            knownLines = Arrays.Active(State);
            eventShown = State.journey.festival;
            life = gameObject.AddComponent<ValleyLife>();
            life.Init(this, fx);
            Farm.Ascension.Strike += StrikeAt;
            Farm.Ascension.Finished += TrialDone;
            InitRaid();
        }

        void DetachJourney()
        {
            SoundBus.BattleMusic(false);
            if (Farm == null) return;
            Farm.Ascension.Strike -= StrikeAt;
            Farm.Ascension.Finished -= TrialDone;
            DetachRaid();
            Farm.Alchemy.Cancel();
        }

        bool JourneyShortcuts()
        {
            if (Controls.Down(KeyCode.J))
            {
                if (Panel == Window.Journal) Show(Window.None);
                else Journal(JourneyTab.Story);
                return true;
            }
            if (Controls.Down(KeyCode.Z)) Journal(JourneyTab.Formations);
            else if (Controls.Down(KeyCode.U)) Journal(JourneyTab.Alchemy);
            else if (Controls.Down(KeyCode.N)) Journal(JourneyTab.Pets);
            else if (Controls.Down(KeyCode.I)) Journal(JourneyTab.Events);
            else if (Controls.Down(KeyCode.Y)) Journal(JourneyTab.Realm);
            else return false;
            return true;
        }

        public void Journal(JourneyTab tab)
        {
            if (Farm.Alchemy.Running || session.Loading) return;
            dialogs.Journal.SetPage(tab);
            Show(Window.Journal);
        }

        public void Record(string message, bool leave = false)
        {
            if (leave && Panel != Window.None) Show(Window.None);
            Farm.Field.Lineage.Observe();
            map.RefreshAll();
            dirty = true;
            if (Save() && !string.IsNullOrEmpty(message)) Tell(message, 3.3f);
        }

        public void CastGift(Rite gift, Weather weather)
        {
            bool storm = gift == Rite.Storm && State.HasFoes && Farm.Ascension.Wait(gift) <= 0 && State.level >= Ascension.Required(gift);
            string text = Farm.Ascension.Cast(gift, weather);
            if (storm)
            {
                if (Panel != Window.None) Show(Window.None);
                foreach (var hit in Farm.Battle.Hits) sky.BoltAt(new Vector2(hit.foe.x, hit.foe.y));
                Battlefield.Report(player.Position);
            }
            SoundBus.Play(Cue.Magic);
            Record(text, gift != Rite.Field && gift != Rite.Revive);
        }

        public void Challenge()
        {
            if (!Farm.Battle.CanDuel) return;
            Show(Window.None);
            Battlefield.Challenge();
            Save();
        }

        public void WalkToMeteor()
        {
            if (!Farm.Events.Meteor) return;
            if (Panel != Window.None) Show(Window.None);
            WalkTo(ValleyLife.Meteor);
            plan = PickUp;
        }

        public void CastTechnique()
        {
            if (Paused) return;
            Record(Farm.Ascension.Technique());
        }

        // From the bar above the tools or its keys. The weather still has to be chosen, so that one opens its page.
        public void QuickCast(Rite rite)
        {
            if (Paused) return;
            if (State.level < Ascension.Required(rite))
            {
                Tell(Ascension.Gifts[(int)rite] + " mở ở " + Cultivator.Realm(Ascension.Required(rite)) + ", cấp " + Ascension.Required(rite) + ".");
                return;
            }
            if (rite != Rite.Sky || Farm.Ascension.Wait(rite) > 0) { CastGift(rite, Weather.Rain); return; }
            dialogs.Journal.Pick(rite);
            Journal(JourneyTab.Realm);
        }

        public void Discharge()
        {
            if (Paused) return;
            if (!Farm.Battle.Discharge())
            {
                Tell(State.journey.arrayWait > 0 ? "Trận còn hồi " + Herbs.Time(State.journey.arrayWait) + "." :
                    "Cần địch trong vòng 5 bước của Liệt Hỏa hoặc lập Thiên Lôi. Nhấn Z để xem.");
                return;
            }
            Battlefield.Report(player.Position);
            for (int i = 0; i < 6 + State.expansions; i++)
            {
                int pattern = Arrays.Pattern(State, i);
                if (pattern < 0) continue;
                Vector2 origin = map.Center(Arrays.At(i, 1));
                if (pattern == (int)Formation.Fire)
                {
                    fx.Wave(origin, Ui.Coral, 5);
                    fx.Burst(origin, Ui.Gold, 30, 2);
                }
                if (pattern == (int)Formation.Thunder)
                    foreach (var hit in Farm.Battle.Hits) sky.BoltAt(new Vector2(hit.foe.x, hit.foe.y));
            }
            SoundBus.Play(Cue.Magic);
            dirty = true;
        }

        void AnnounceHarvest()
        {
            var lineage = Farm.Field.Lineage;
            if (lineage.LastFind >= 0)
                Tell("Hạt dị chủng   ·   " + Herbs.All[lineage.LastFind].Name + "   ·   Xem Dược Phổ bằng T.", 3.5f);
            else if (lineage.LastGrade > 0)
                fx.Caption(player.Position + Vector2.up * .95f, Produce.Names[lineage.LastGrade] + " phẩm", Ui.Mint);
        }

        void StrikeAt(float x, float y, int damage)
        {
            var at = new Vector2(x, y);
            sky.BoltAt(at);
            fx.Burst(at, Ui.LightGold, 35, 1.4f);
            fx.Wave(at, Ui.Coral, Farm.Ascension.Radius);
            fx.Number(player.Position + Vector2.up, damage == 0 ? "Né" : "-" + damage, damage == 0 ? Ui.Mint : Ui.Coral, true);
            landscape.Shake(damage > 0 ? .16f : .045f);
            dirty = true;
        }

        void TrialDone(bool success)
        {
            trialOver = true;
            hud.Toast(success ? "Độ kiếp thành công. Đã bước vào " + Cultivator.Title(State.level) + "!" :
                "Thiên kiếp thất bại. Giữ nguyên tu vi, mất một viên " + Alchemy.GatePill(State.level) + ".", 5);
            SoundBus.Play(success ? Cue.Win : Cue.Lose);
        }

        void TickJourney(float dt)
        {
            var j = State.journey;
            if (trialOver)
            {
                trialOver = false;
                Farm.Market.CheckOrder();
                FinishOrSave();
                if (!State.IsPlaying) return;
            }
            life.Tick(dt);
            TickRaid();
            SoundBus.BattleMusic(j.Trial || Farm.Battle.BossActive || j.raid != RaidPhase.None || j.festival == Festival.Invasion ||
                j.festival == Festival.BloodMoon || State.HasFoes && State.level >= 5);
            if (Farm.Hero.Waiting && !gateShown)
            {
                gateShown = true;
                Tell("Đã tích đầy tu vi ở " + Cultivator.Title(State.level) + ". " + (Farm.Ascension.Pills > 0 ? "Nhấn Y để độ kiếp." :
                    "Cần " + Alchemy.GatePill(State.level) + " để độ kiếp, nhấn Y để xem."), 5);
            }
            else if (!Farm.Hero.Waiting) gateShown = false;
            if (j.festival != eventShown)
            {
                eventShown = j.festival;
                if (eventShown != Festival.None)
                {
                    if (j.Trial || Farm.Battle.BossActive) Tell(Farm.Events.Title + "   ·   Nhấn I để xem.", 4);
                    SoundBus.Play(Cue.Magic);
                }
            }
            if ((slowRefresh -= dt) <= 0)
            {
                slowRefresh = .33f;
                int mask = Arrays.Active(State);
                if ((mask & ~knownLines) != 0)
                {
                    Tell("Trận pháp đã sáng! Nhấn Z để xem và khóa hàng.", 4);
                    SoundBus.Play(Cue.Magic);
                }
                knownLines = mask;
            }
            if (j.copy > 0 && (cloneDelay -= dt) <= 0)
            {
                cloneDelay = 1.5f;
                for (int i = 0; i < State.OpenPlots; i++)
                {
                    if (State.plots[i].Stage != Stage.Ripe || Arrays.Reserved(State, i)) continue;
                    if (Farm.Field.Interact(i) == Outcome.Harvest)
                    {
                        map.Refresh(i);
                        fx.Burst(map.Center(i), Ui.Mint, 12, 1);
                        AnnounceHarvest();
                        dirty = true;
                    }
                    break;
                }
            }
        }
    }
}
