using UnityEngine;

namespace CelestialFarm
{
    // The walk through the gate, the altar behind it and what the player sees and hears of every bolt. The rules are in Tribulation.
    public sealed partial class GardenController
    {
        // Time to enjoy the victory, or to get over the defeat, before the storm sends the hero home.
        const float Farewell = 3.2f;
        ThunderAltar altar;
        bool crossing;
        float farewell, shock;
        // What was last said about the gate: nothing, that a pill is missing, that it is open.
        int gateNews;

        // Beyond the gate there is no garden to work in.
        public bool Away => State.journey.within;
        public bool Crossing => crossing;
        // The sign of the dais hangs where the numbers rise, so it waits until the last one has faded. Without another storm to call it stays away.
        public bool DaisCalls => Farm.Tribulation.Ready && farewell < Farewell - .8f;

        void InitTribulation()
        {
            altar = FindFirstObjectByType<ThunderAltar>();
            altar.Init(this, fx);
            Farm.Tribulation.Struck += Struck;
            Farm.Tribulation.Finished += TrialDone;
            Farm.Tribulation.Resume();
        }

        void DetachTribulation()
        {
            Farm.Tribulation.Struck -= Struck;
            Farm.Tribulation.Finished -= TrialDone;
        }

        void TickTribulation(float dt)
        {
            altar.Tick(dt);
            shock = Mathf.Max(0, shock - dt);
            if (farewell > 0 && (farewell -= dt) <= 0) GoHome();
            int news = !Farm.Hero.Waiting ? 0 : Farm.Ascension.Pills > 0 ? 2 : 1;
            if (news > gateNews && !Away)
            {
                if (news == 2) SoundBus.Play(Cue.Magic);
                Tell("Đã tích đầy tu vi ở " + Cultivator.Title(State.level) + ". " + (news == 2 ? "Cổng Độ Kiếp ở phía bắc vườn đã mở. Nhấn Y để xem." :
                    "Cần " + Alchemy.GatePill(State.level) + " để mở Cổng Độ Kiếp, nhấn Y để xem."), 5);
            }
            gateNews = news;
        }

        // Everything that changes does so while the screen is dark.
        void Cross(System.Action change)
        {
            player.Stop();
            DropPlans();
            farewell = 0;
            crossing = true;
            SoundBus.Play(Cue.Gate);
            hud.Blink(() => { crossing = false; change(); });
        }

        // The rules have put the hero somewhere else. Body, camera and sky follow at once.
        void Appear()
        {
            player.Stand(new Vector2(State.playerX, State.playerY));
            landscape.Snap();
            sky.Settle();
            Look();
            hud.Refresh();
        }

        void EnterGate()
        {
            string shut = Farm.Tribulation.Obstacle;
            if (shut != null) { hud.Toast(shut, 4); return; }
            Cross(() =>
            {
                if (!Farm.Tribulation.Enter()) return;
                Appear();
                Save();
                hud.Toast("Tế Đàn Độ Kiếp  ·  Hồi đầy máu rồi bước lên bệ đá giữa sân, nhấn E để bắt đầu", 6);
            });
        }

        void GoHome()
        {
            if (!Away || State.journey.Trial) return;
            Cross(() =>
            {
                if (!Farm.Tribulation.Leave()) return;
                Appear();
                // The order of the season waited for the end of the trial.
                FinishOrSave();
            });
        }

        // The pill is swallowed on the dais and nowhere else.
        void StepOnDais()
        {
            string shut = Farm.Tribulation.Obstacle;
            if (shut != null) { hud.Toast("Chưa thể độ kiếp. Hãy qua cổng về vườn.", 3.5f); return; }
            var dais = new Vector2(Tribulation.AltarX, Tribulation.AltarY);
            if (Vector2.Distance(player.Position, dais) > .2f)
            {
                player.WalkTo(dais);
                plan = StepOnDais;
                return;
            }
            if (!Farm.Tribulation.Start()) return;
            player.Stand(dais);
            SoundBus.Play(Cue.Thunder);
            landscape.Shake(.08f);
            Save();
            hud.Toast("Lôi kiếp bắt đầu! Vòng sáng khép tới bệ đá thì nhấn Space để đỡ", 4.5f);
        }

        // From the page of the realm: to the gate, or to the dais when the gate lies behind the hero already.
        public void WalkToTrial()
        {
            if (Panel != Window.None) Show(Window.None);
            if (Away) { StepOnDais(); return; }
            var gate = System.Array.Find(Stations, s => s.place == Place.Gate);
            player.WalkTo(gate.Spot);
            plan = () => Use(gate);
        }

        void Guard()
        {
            if (!State.journey.Trial) { hud.Toast("Lôi kiếp chưa tới. Bước lên bệ đá rồi nhấn E để bắt đầu."); return; }
            if (!Farm.Tribulation.Guard()) return;
            player.Act();
            SoundBus.Play(Cue.Guard);
            hud.Refresh();
        }

        void Struck(Block block, int damage)
        {
            var over = player.Position + Vector2.up * 1.1f;
            altar.Strike(sky, block);
            if (State.health > 0) altar.Kindle(State.journey.trialRound, Farm.Tribulation.Bolts);
            if (block == Block.Perfect) fx.Number(over, "Hoàn hảo!", Ui.LightGold, true);
            else if (block == Block.Held) fx.Number(over, "Đỡ được  -" + Ui.Number(damage), Ui.Mint, true);
            else
            {
                fx.Number(over, "-" + Ui.Number(damage), Ui.Coral, true);
                shock = .7f;
            }
            SoundBus.Play(block == Block.None ? Cue.Bruise : block == Block.Held ? Cue.Block : Cue.Perfect);
            landscape.Shake(block == Block.None ? .26f : block == Block.Held ? .12f : .06f);
            dirty = true;
        }

        void TrialDone(bool success)
        {
            farewell = Farewell;
            dirty = true;
            SoundBus.Play(success ? Cue.Win : Cue.Lose);
            if (success)
            {
                fx.Pillar(player.Position, Ui.LightGold, 3);
                fx.Rise(player.Position, Ui.LightGold, 34, 1.1f);
                hud.Toast("Độ kiếp thành công. Đã bước vào " + Cultivator.Title(State.level) + "!", 5);
                return;
            }
            altar.Darken();
            hud.Toast("Độ kiếp thất bại. Giữ nguyên tu vi, mất một viên " + Alchemy.GatePill(State.level) + ".", 5);
        }
    }
}
