using System.Collections.Generic;
using UnityEngine;

namespace CelestialFarm
{
    // Locked mutations show a clue. The seed is unlocked permanently after discovery.
    public sealed class HerbalDialog : Dialog
    {
        const int Columns = 8, PerPage = 40;
        static readonly int[] Widths = { 72, 65, 60, 73, 57, 69, 57, 57, 64, 92 };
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
            for (int i = 0, left = 36; i < Shelves.Length; left += Widths[i++] + 4)
            {
                int to = i - 1;
                Ui.Chip(card, "Filter " + i, Shelves[i], left, 106, Widths[i], 38, filter == to, () => { filter = to; pager.Go(0); chosen = to < 5 ? chosen : to == 8 ? Herbs.Secret : Herbs.Classic + (to - 5) * 4; Redraw(); }, 14);
            }
            list.Clear();
            for (int kind = 0; kind < Herbs.Count; kind++) if (OnShelf(kind, filter)) list.Add(kind);
            int first = pager.First(list.Count, PerPage);
            for (int i = first; i < Mathf.Min(first + PerPage, list.Count); i++)
            {
                int kind = list[i], place = i - first;
                bool open = S.Opened(kind);
                float x = 36 + 89 * (place % Columns), y = 156 + 105 * (place / Columns);
                Cell(card, "Herb " + kind, Art.Crop(kind), x, y, 80, (int)Herbs.All[kind].Rank, "", kind == chosen, () => { chosen = kind; Redraw(); }, !open);
                Ui.Center(card, open ? S.seeds[kind] > 0 ? S.seeds[kind] + " hạt" : Herbs.Time(Herbs.All[kind].Seconds) : kind >= Herbs.Secret ? "Bí ẩn" : "Cấp " + Herbs.LevelOf(kind),
                    x - 4, y + 79, 88, 24, 14, open ? Ui.Teal : Ui.Stone, true);
            }
            pager.Draw(card, "Page", 36, 706, Turn);
            Ui.Notice(card, notice.Length > 0 ? notice : "Ghép cây và đón thiên tượng để mở dị chủng.", 280, 706, 462, 46, 18);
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
            bool secret = kind >= Herbs.Secret;
            bool hidden = !open && secret;
            var picture = Ui.IconImage(card, Art.Crop(kind), x + 148, 118, 140);
            if (!open) picture.color = Ui.Alpha(Ui.Deep, .9f);
            Ui.Fit(Ui.Center(card, hidden ? "Dị chủng chưa biết" : herb.Name, x + 14, 268, w - 28, 40, 27, Ui.Tone((int)herb.Rank, true), true), 16);
            if (hidden)
            {
                Ui.Center(card, "Manh mối", x + 26, 327, w - 52, 50, 23, Ui.Teal, true);
                Ui.Divider(card, x + 70, 389, w - 140);
                Ui.Fit(Ui.Center(card, Lineage.Clues[kind - Herbs.Secret], x + 38, 400, w - 76, 156, 21, Ui.Ink), 17);
                Ui.IconImage(card, Art.Symbol(Glyph.Lock), x + 187, 575, 62);
                Ui.Center(card, "Hái cây mang dấu để tìm hạt. Khi tìm thấy, công thức sẽ hiện ở đây.", x + 35, 640, w - 70, 95, 17, Ui.Stone);
                return;
            }
            Ui.Center(card, Herbs.Name(herb.Rank) + (secret ? "   ·   Dị chủng" : "   ·   Cấp " + Herbs.LevelOf(kind)), x + 14, 306, w - 28, 28, 18, Ui.Ink, true);
            string description = secret ? "Cách lai   ·   " + Lineage.Hints[kind - Herbs.Secret] :
                Lineage.Tea(kind) ? "Sơn trà   ·   Tăng cơ hội hái phẩm cao trong 90 giây." :
                Lineage.Fruit(kind) ? "Linh quả   ·   Mỗi quả cho 1 mật linh để nuôi thú." :
                Lineage.Water(kind) ? "Thủy sinh   ·   Lớn nhanh dưới mưa. Hái xong tăng 30% tu vi trong 60 giây." : herb.Note;
            Ui.Fit(Ui.Center(card, description, x + 24, 334, w - 48, 50, 17, Ui.Stone), 13);
            string season = (herb.Season == Season.Any ? "Quanh năm" : "Mùa " + Herbs.Name(herb.Season)) + (herb.Night ? ", ưa đêm" : "");
            Fact(card, "Chín sau", Herbs.Time(herb.Seconds), x + 26, 392, w - 52);
            Fact(card, "Hợp mùa", season, x + 26, 422, w - 52);
            Fact(card, "Tốc độ lúc này", Percent(Farm.Field.Rate(kind)), x + 26, 452, w - 52);
            Fact(card, "Giá hạt / giá bán", Ui.Number(herb.Cost) + " / " + Ui.Number(herb.Price), x + 26, 482, w - 52);
            Fact(card, "Tu vi / điểm khi hái", "+" + Ui.Number(herb.Experience) + " / +" + Ui.Number(herb.Points), x + 26, 512, w - 52);
            Fact(card, "Hạt / cây trong giỏ", S.seeds[kind] + " / " + S.stock[kind], x + 26, 542, w - 52);
            string grades = "";
            for (int i = 0; i < 4; i++) grades += (i == 0 ? "" : "   ") + Produce.Names[i] + " " + Produce.Qty(S, kind, i);
            Ui.Fit(Ui.Center(card, S.stock[kind] > 0 ? grades : "Đã hái " + Ui.Number(S.grown[kind]) + " cây", x + 20, 572, w - 40, 32, 16, Ui.Teal, true), 13);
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
