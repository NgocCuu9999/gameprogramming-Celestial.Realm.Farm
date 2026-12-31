using System.Collections.Generic;
using UnityEngine;

namespace CelestialFarm
{
    // The book of all 203 herbs. Herbs that are still closed show their outline and the level that opens them.
    public sealed class HerbalDialog : Dialog
    {
        const int Columns = 8, PerPage = 40;
        static readonly string[] Filters = { "Tất cả", "Phàm", "Linh", "Huyền", "Địa", "Thiên" };
        readonly Pager pager = new Pager();
        readonly List<int> list = new List<int>();
        int chosen, filter = -1;

        public HerbalDialog(GardenController game) : base(game) { }

        public override void Opened()
        {
            chosen = S.selected;
            filter = -1;
            pager.Go(chosen / PerPage);
        }

        public override void Turn(int step)
        {
            if (pager.Turn(step)) Redraw();
        }

        protected override void Build(string notice)
        {
            var card = Open("Herbal", "Dược Phổ", 1240, 786);
            Purse(card, S.stones);
            Ui.Label(card, "Đã mở " + S.OpenHerbs + " / " + Herbs.Count + " loài", 900, 30, 260, 39, 19, Ui.Stone, true, TextAnchor.MiddleRight);
            for (int i = 0; i < Filters.Length; i++)
            {
                int to = i - 1;
                Ui.Chip(card, "Filter " + i, Filters[i], 36 + 118 * i, 106, 112, 38, filter == to, () => { filter = to; pager.Go(0); Redraw(); }, 17);
            }
            list.Clear();
            for (int kind = 0; kind < Herbs.Count; kind++)
                if (filter < 0 || (int)Herbs.All[kind].Rank == filter) list.Add(kind);
            int first = pager.First(list.Count, PerPage);
            for (int i = first; i < Mathf.Min(first + PerPage, list.Count); i++)
            {
                int kind = list[i], place = i - first;
                bool open = S.Opened(kind);
                float x = 36 + 89 * (place % Columns), y = 156 + 105 * (place / Columns);
                Cell(card, "Herb " + kind, Art.Crop(kind), x, y, 80, (int)Herbs.All[kind].Rank, "", kind == chosen, () => { chosen = kind; Redraw(); }, !open);
                Ui.Center(card, open ? S.seeds[kind] > 0 ? S.seeds[kind] + " hạt" : Herbs.Time(Herbs.All[kind].Seconds) : "Cấp " + Herbs.LevelOf(kind),
                    x - 4, y + 79, 88, 24, 14, open ? Ui.Teal : Ui.Stone, true);
            }
            pager.Draw(card, "Page", 36, 706, Turn);
            Ui.Notice(card, notice.Length > 0 ? notice : "Mỗi lần lên cấp mở thêm một loài.", 280, 706, 462, 46, 18);
            Detail(card);
        }

        void Detail(Transform card)
        {
            var herb = Herbs.All[chosen];
            bool open = S.Opened(chosen);
            int kind = chosen;
            const float x = 768, w = 436;
            Ui.Box(card, x, 106, w, 646, Ui.Paper);
            Ui.Image(card, "Halo", Art.Circle, x + 143, 116, 150, 150, Ui.Alpha(Ui.Tone((int)herb.Rank, true), .2f));
            var picture = Ui.IconImage(card, Art.Crop(kind), x + 148, 118, 140);
            if (!open) picture.color = Ui.Alpha(Ui.Deep, .6f);
            Ui.Fit(Ui.Center(card, herb.Name, x + 14, 268, w - 28, 40, 27, Ui.Tone((int)herb.Rank, true), true), 16);
            Ui.Center(card, Herbs.Name(herb.Rank) + "   ·   Cấp " + Herbs.LevelOf(kind), x + 14, 306, w - 28, 28, 18, Ui.Ink, true);
            Ui.Fit(Ui.Center(card, herb.Note, x + 24, 334, w - 48, 50, 17, Ui.Stone), 13);
            string season = (herb.Season == Season.Any ? "Quanh năm" : "Mùa " + Herbs.Name(herb.Season)) + (herb.Night ? ", ưa đêm" : "");
            Fact(card, "Chín sau", Herbs.Time(herb.Seconds), x + 26, 392, w - 52);
            Fact(card, "Hợp mùa", season, x + 26, 422, w - 52);
            Fact(card, "Tốc độ lúc này", Percent(Farm.Field.Rate(kind)), x + 26, 452, w - 52);
            Fact(card, "Giá hạt / giá bán", Ui.Number(herb.Cost) + " / " + Ui.Number(herb.Price), x + 26, 482, w - 52);
            Fact(card, "Tu vi / điểm khi hái", "+" + Ui.Number(herb.Experience) + " / +" + Ui.Number(herb.Points), x + 26, 512, w - 52);
            Fact(card, "Hạt / cây trong giỏ", S.seeds[kind] + " / " + S.stock[kind], x + 26, 542, w - 52);
            Fact(card, "Đã hái", Ui.Number(S.grown[kind]) + " cây", x + 26, 572, w - 52);
            if (!open)
            {
                Ui.IconImage(card, Art.Symbol(Glyph.Lock), x + 62, 632, 52);
                Ui.Label(card, "Mở khi đạt cấp " + Herbs.LevelOf(kind), x + 126, 632, 290, 52, 22, Ui.Stone, true);
                return;
            }
            Ui.Button(card, "Plant this", S.selected == kind ? "Đang cầm hạt này" : "Cầm hạt này", x + 22, 616, w - 44, 54,
                () => Game.Choose(kind), S.selected == kind ? Ui.Jade : Ui.Teal, Ui.Cream, 21, Art.Item(Icon.Sprout));
            Ui.Available(Ui.Button(card, "Buy one", "Mua 1  ·  " + Ui.Number(herb.Cost), x + 22, 682, 190, 52, () => Game.Buy(kind, 1),
                Ui.Gold, Ui.Ink, 18), S.stones >= herb.Cost);
            Ui.Available(Ui.Button(card, "Buy ten", "Mua 10  ·  " + Ui.Number(herb.Cost * 10L), x + 224, 682, 190, 52, () => Game.Buy(kind, 10),
                Ui.Gold, Ui.Ink, 18), S.stones >= herb.Cost * 10L);
        }
    }
}
