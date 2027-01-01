using System.Collections.Generic;
using UnityEngine;

namespace CelestialFarm
{
    // What the player sees and hears of the great demons, of their damage and of the altar. The rules are in Raid.
    public sealed partial class GardenController
    {
        const float Speech = 2.9f;
        RaidPhase raidShown;
        Station furnace;
        // What this raid has broken.
        int plotsDown;
        bool furnaceFell;
        int lastLine = -1;
        bool walkedOff;

        void InitRaid()
        {
            raidShown = State.journey.raid;
            furnace = System.Array.Find(Stations, s => s.place == Place.Furnace);
            ShowFurnace();
            Farm.Raid.Smashed += Smash;
            Farm.Raid.Left += Depart;
        }

        void DetachRaid()
        {
            Farm.Raid.Smashed -= Smash;
            Farm.Raid.Left -= Depart;
        }

        void ShowFurnace()
        {
            if (furnace) furnace.Break(State.journey.furnaceDown);
        }

        // Index -1 is the furnace.
        void Smash(Foe foe, int plot)
        {
            bool lab = plot < 0;
            Vector2 at = !lab ? map.Center(plot) : furnace ? furnace.Position + Vector2.up * .8f : player.Position;
            fx.Burst(at, Art.ColorOf("C98043"), 26, 1.5f);
            fx.Burst(at, Ui.Coral, 16, 1.1f);
            fx.Wave(at, Ui.Coral, lab ? 2.6f : 1.5f);
            if (lab) ShowFurnace();
            else map.Refresh(plot);
            // One after the other. Five voices at once cannot be read.
            int before = plotsDown + (furnaceFell ? 1 : 0);
            if (before < 2) Battlefield.Say(foe, Taunts.Pick(lab ? Taunts.Furnace : Taunts.Field, Random.Range(0, 100)), before * Speech, Speech);
            if (lab) furnaceFell = true;
            else plotsDown++;
            SoundBus.Play(Cue.Crash);
            landscape.Shake(.24f);
            dirty = true;
        }

        // Two of them have the last word, the others just walk off with them.
        void Depart(List<Foe> gone)
        {
            int speakers = Mathf.Min(2, gone.Count);
            for (int i = 0; i < gone.Count; i++)
            {
                if (i < speakers) Battlefield.Say(gone[i], Parting(), i * Speech, Speech);
                Battlefield.Leave(gone[i], speakers * Speech);
            }
            walkedOff = dirty = true;
        }

        // The two best lines come first, later any of them, but never the same one twice in a row.
        string Parting()
        {
            int pick = lastLine < 1 ? lastLine + 1 : Random.Range(0, Taunts.Parting.Length);
            lastLine = pick == lastLine ? (pick + 1) % Taunts.Parting.Length : pick;
            return Taunts.Parting[lastLine];
        }

        public void Speak(Monster body, string line, float wait, float seconds) => hud.Labels.Speak(body, line, wait, seconds);

        void TickRaid()
        {
            var j = State.journey;
            if (j.raid == raidShown) return;
            var before = raidShown;
            raidShown = j.raid;
            switch (j.raid)
            {
                case RaidPhase.Warning:
                    SoundBus.Play(Cue.Thunder);
                    landscape.Shake(.1f);
                    hud.Toast("Yêu khí dày đặc! Một bầy đại yêu sắp tới. Hãy chuẩn bị đan và về gần lò.", 5);
                    break;
                case RaidPhase.Assault:
                    SoundBus.Play(Cue.Laugh);
                    landscape.Shake(.16f);
                    hud.Toast(Farm.Raid.Standing + " đại yêu đã vào cốc! Hạ hết trong " + Herbs.Time(j.raidLeft) + ", nếu không chúng sẽ phá vườn.", 5);
                    break;
                case RaidPhase.Fury:
                    SoundBus.Play(Cue.Laugh);
                    hud.Toast(Damage() + "  ·  Máu chúng hồi gần đầy và đánh đau hơn", 6);
                    plotsDown = 0;
                    furnaceFell = false;
                    break;
                default:
                    if (before == RaidPhase.Warning) break;
                    SoundBus.Play(walkedOff ? Cue.Laugh : Cue.Win);
                    hud.Toast(walkedOff ? "Đại yêu cười nhạo rồi bỏ đi. Sửa lại vườn bằng nguyên thạch nhé." :
                        before == RaidPhase.Assault ? "Đã quét sạch bầy đại yêu trước khi chúng kịp phá  ·  Thưởng thêm " + Raid.CleanBonus + " linh tinh" :
                        "Cuối cùng cũng quét sạch bầy đại yêu! Giờ sửa lại vườn thôi.", 6);
                    walkedOff = false;
                    break;
            }
            hud.Refresh();
        }

        string Damage()
        {
            if (plotsDown == 0) return furnaceFell ? "Đại yêu đã phá lò đan" : "Đại yêu không phá thêm được gì";
            return "Đại yêu đã phá " + plotsDown + " ô đất" + (furnaceFell ? " và lò đan" : "");
        }

        void Altar()
        {
            int lost = Cultivator.Toll(State.level);
            string now = Cultivator.Title(State.level), then = Cultivator.Title(State.level - lost);
            fx.Rise(player.Position + Vector2.up * .6f, Ui.Mint, 12, .7f);
            hud.Toast(lost == 0 ? "Ai bị yêu quái hạ sẽ tỉnh lại ở tế đàn này." :
                "Bị yêu quái hạ, bạn sẽ tỉnh lại ở đây và tụt " + lost + " cấp, " + (then == now ? "vẫn ở " : "về ") + then + ".", 5);
        }

        // The hero was killed and wakes up here.
        void Awaken()
        {
            session.Revived = false;
            fx.Pillar(player.Position, Ui.Mint, 2.6f);
            fx.Rise(player.Position, Ui.LightGold, 34, .9f);
            SoundBus.Play(Cue.Drink);
        }

        public void CallRaid()
        {
            bool called = Farm.Raid.CanCall;
            Record(Farm.Raid.Call(), called);
        }

        public void MendFurnace()
        {
            var outcome = Raid.Mend(State, -1);
            ShowFurnace();
            Trade(outcome, "Lò đan đã được dựng lại.");
        }

        public void MendAll()
        {
            var outcome = Raid.MendAll(State);
            ShowFurnace();
            int left = Raid.Bill(State);
            Trade(outcome, left == 0 ? "Vườn và lò đan đã lành lặn như cũ." : "Đã sửa một phần. Phần còn lại cần " + Ui.Number(left) + " nguyên thạch.");
        }
    }
}
