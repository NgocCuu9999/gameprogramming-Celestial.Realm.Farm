using System;
using UnityEngine;

namespace CelestialFarm
{
    // Harvested herbs become medicine at the furnace on the plaza.
    public sealed class FurnaceDialog : Dialog
    {
        static readonly Glyph[] Icons = { Glyph.Insight, Glyph.Power, Glyph.Root, Glyph.Essence };

        public FurnaceDialog(GardenController game) : base(game) { }

        protected override void Build(string notice)
        {
            bool down = S.journey.furnaceDown;
            var card = Open("Furnace", down ? "Lò đan đã vỡ" : "Lò luyện đan", 1000, 690);
            foreach (Brew brew in Enum.GetValues(typeof(Brew)))
            {
                int i = (int)brew, need = Furnace.Amount(brew), have = Farm.Furnace.Available(brew);
                float y = 112 + 112 * i;
                Ui.Box(card, 40, y, 920, 102, Ui.Paper, true);
                Ui.IconImage(card, Art.Symbol(Icons[i]), 54, y + 12, 78);
                Ui.Label(card, Furnace.Name(brew), 150, y + 8, 460, 38, 23, Ui.Dark, true);
                Ui.Label(card, Furnace.Note(brew), 150, y + 42, 470, 28, 17, Ui.Ink);
                string rank = Furnace.Needs(brew) == Rank.Common ? "" : " từ " + Herbs.Name(Furnace.Needs(brew)) + " trở lên";
                Ui.Label(card, "Cần " + need + " cây" + rank + "  ·  Đang có " + have, 150, y + 68, 470, 28, 16, have >= need ? Ui.Teal : Ui.Red, true);
                if (i < S.buffs.Length && S.buffs[i] > 0)
                    Ui.Center(card, "Còn " + Herbs.Time(S.buffs[i]), 610, y + 26, 130, 50, 18, Ui.Teal, true);
                Ui.Available(Ui.Button(card, "Brew " + i, "Luyện", 752, y + 23, 188, 56, () => Game.Brew(brew), Ui.Teal, Ui.Cream, 22, Art.Symbol(Glyph.Cauldron)), have >= need && !down);
            }
            Ui.Notice(card, notice.Length > 0 ? notice : down ? "Đại yêu đã phá lò. Không luyện được cho tới khi dựng lại." : "Lò dùng những cây rẻ nhất trong giỏ trước.", 40, 572, 920, 40, 19);
            if (down)
            {
                int price = Raid.FurnacePrice(S);
                Ui.Button(card, "Return", "Về vườn", 200, 618, 225, 50, Close);
                Ui.Available(Ui.Button(card, "Rebuild furnace", "Dựng lại lò  ·  " + Ui.Number(price), 446, 618, 354, 50,
                    Game.MendFurnace, Ui.Gold, Ui.Deep, 21, Art.Item(Icon.Stone)), S.stones >= price);
                return;
            }
            Ui.Button(card, "Return", "Về vườn", 200, 618, 225, 50, Close);
            Ui.Button(card, "Advanced furnace", "Luyện nâng cao   U", 446, 618, 354, 50,
                () => Game.Journal(JourneyTab.Alchemy), Ui.Gold, Ui.Deep, 21, Art.Symbol(Glyph.Cauldron));
        }
    }
}
