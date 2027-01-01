using System;
using System.Collections.Generic;
using UnityEngine;

namespace CelestialFarm
{
    // What the player carries: seeds on the left, harvested herbs on the right, medicine below.
    public sealed class BagDialog : Dialog
    {
        const int Columns = 6, PerPage = 24;
        readonly Pager seeds = new Pager(), crops = new Pager();
        readonly List<int> list = new List<int>();

        public BagDialog(GardenController game) : base(game) { }

        public override void Turn(int step)
        {
            if (seeds.Turn(step) | crops.Turn(step)) Redraw();
        }

        protected override void Build(string notice)
        {
            var card = Open("Bag", "Giỏ linh dược", 1180, 790);
            Purse(card);
            Ui.Label(card, "Hạt giống  ·  " + S.SeedCount, 40, 104, 330, 46, 21, Ui.Dark, true);
            Ui.Label(card, "Dược liệu đã hái  ·  " + S.StockCount, 604, 104, 330, 46, 21, Ui.Dark, true);
            Grid(card, "Choose seed ", S.seeds, seeds, 40, "Chưa có hạt. Mua ở Dược Các.", kind => Game.Choose(kind));
            Grid(card, "Look at ", S.stock, crops, 604, "Chưa hái cây nào.", kind => Game.Show(Window.Bag,
                Herbs.All[kind].Name + "  ·  Hạ " + Produce.Qty(S, kind, 0) + "   Trung " + Produce.Qty(S, kind, 1) +
                "   Thượng " + Produce.Qty(S, kind, 2) + "   Cực " + Produce.Qty(S, kind, 3) +
                "  ·  Cả loại " + Ui.Number(Produce.Value(S, kind, S.stock[kind])) + " nguyên thạch"));
            Ui.Divider(card, 47, 606, 1086);
            Ui.IconImage(card, Art.Item(Icon.Pill), 48, 625, 74);
            Ui.Fit(Ui.Label(card, "Đan hồi phục  ×" + S.pills, 130, 626, 200, 36, 21, Ui.Ink, true), 14);
            Ui.Label(card, "Hồi 40% máu  ·  Phím F", 130, 662, 205, 31, 16, Ui.Stone);
            Ui.Available(Ui.Button(card, "Take pill", "Dùng đan", 338, 634, 134, 56, Game.Heal, null, null, 20), S.pills > 0);
            Ui.IconImage(card, GatePill(S.level), 492, 625, 74);
            Ui.Fit(Ui.Label(card, Alchemy.GatePill(S.level) + "  ×" + Farm.Ascension.Pills, 574, 626, 196, 36, 21, Ui.Ink, true), 14);
            Ui.Label(card, "Để độ kiếp  ·  Phím Y", 574, 662, 196, 31, 16, Ui.Stone);
            Ui.Button(card, "Open herbal", "Dược Phổ", 774, 634, 180, 56, () => Game.Show(Window.Herbal), Ui.Dark, Ui.Cream, 20, Art.Symbol(Glyph.Book));
            Ui.Button(card, "Open shop", "Đến chợ", 966, 634, 174, 56, () => Game.Show(Window.Market), Ui.Gold, Ui.Deep, 20, Art.Item(Icon.Market));
            Ui.Notice(card, notice.Length > 0 ? notice : "Nhấp một loại hạt để cầm và về vườn gieo. Cả giỏ bán được " + Ui.Number(S.StockPrice) + " nguyên thạch.",
                40, 712, 1100, 48, 20);
        }

        void Grid(Transform card, string name, int[] counts, Pager pager, float x, string empty, Action<int> click)
        {
            list.Clear();
            for (int kind = Herbs.Count - 1; kind >= 0; kind--) if (counts[kind] > 0) list.Add(kind);
            int first = pager.First(list.Count, PerPage);
            if (list.Count == 0) Ui.Center(card, empty, x, 300, 536, 60, 20, Ui.Stone, true);
            for (int i = first; i < Mathf.Min(first + PerPage, list.Count); i++)
            {
                int kind = list[i], place = i - first;
                Cell(card, name + kind, Art.Crop(kind), x + 91 * (place % Columns), 158 + 92 * (place / Columns), 84, (int)Herbs.All[kind].Rank,
                    counts[kind].ToString(), counts == S.seeds && kind == S.selected, () => click(kind));
            }
            pager.Draw(card, name + "page", x + 314, 104, step => { if (pager.Turn(step)) Redraw(); });
        }
    }
}
