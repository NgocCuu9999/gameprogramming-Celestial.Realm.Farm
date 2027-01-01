using System.Collections.Generic;
using UnityEngine;

namespace CelestialFarm
{
    // Seeds, harvested herbs, land and medicine. Every sale and purchase of the game happens here.
    public sealed class MarketDialog : Dialog
    {
        public enum Shelf { Seeds, Crops, Land, Medicine }

        const int PerPage = 10, InSeason = 9;
        static readonly int[] Amounts = { 1, 5, 10, 50 };
        readonly Pager pager = new Pager();
        readonly List<int> list = new List<int>();
        Shelf shelf;
        int filter = -1, amount = 1;

        public MarketDialog(GardenController game) : base(game) { }

        public void Go(Shelf to)
        {
            shelf = to;
            pager.Go(0);
        }

        public override void Turn(int step)
        {
            if (shelf < Shelf.Land && pager.Turn(step)) Redraw();
        }

        protected override void Build(string notice)
        {
            var card = Open("Shop", "Dược Các", 1180, 806);
            Purse(card);
            string[] names = { "Mua hạt", "Bán cây", "Mở đất", "Đan dược" };
            Sprite[] icons = { Art.Item(Icon.LeafSeed), Art.Item(Icon.Basket), Art.Symbol(Glyph.Shovel), Art.Item(Icon.Pill) };
            for (int i = 0; i < names.Length; i++)
            {
                var to = (Shelf)i;
                Ui.Chip(card, "Shelf " + i, names[i], 40 + 179 * i, 106, 171, 46, shelf == to, () => { Go(to); Redraw(); }, 19, icons[i]);
            }
            if (shelf == Shelf.Land) Land(card);
            else if (shelf == Shelf.Medicine) Medicines(card);
            else
            {
                Ui.Label(card, "Mỗi lần", 776, 106, 90, 46, 18, Ui.Stone, true, TextAnchor.MiddleRight);
                for (int i = 0; i < Amounts.Length; i++)
                {
                    int n = Amounts[i];
                    Ui.Chip(card, "Amount " + n, "×" + n, 876 + 67 * i, 106, 61, 46, amount == n, () => { amount = n; Redraw(); }, 19);
                }
                if (shelf == Shelf.Seeds) Seeds(card); else Crops(card);
                pager.Draw(card, "Page", 40, 742, Turn);
            }
            if (Game.NeedsRescue)
                Ui.Button(card, "Rescue", "Nhận 2 hạt miễn phí từ Bạch Mi", 40, 742, 440, 50, Game.Rescue, Ui.Gold, Ui.Deep, 19, Art.Item(Icon.Fox));
            else
                Ui.Available(Ui.Button(card, "Sell all", "Bán cả giỏ   +" + Ui.Number(S.StockPrice), 300, 742, 330, 50,
                    () => Game.Sell(-1, 1), Ui.Teal, Ui.Cream, 20, Art.Item(Icon.Basket)), S.StockCount > 0);
            Ui.Button(card, "Purchase medicine", "Đan hồi phục  ·  " + Ui.Number(S.PillPrice), 646, 742, 270, 50, Game.BuyPill, Ui.Dark, Ui.Cream, 19, Art.Item(Icon.Pill));
            Ui.Button(card, "Return", "Về vườn", 932, 742, 208, 50, Close);
            Ui.Notice(card, notice.Length > 0 ? notice : OrderLine(), 40, 703, 1100, 34);
        }

        string OrderLine() => S.result == SeasonResult.FreePlay ? "Cây vẫn lớn trong lúc mua bán. Có " + S.pills + " đan hồi phục trong túi." :
            "Đơn hàng: đã bán " + Mathf.Min(S.TotalSold, S.TargetSales) + "/" + S.TargetSales + " cây, " +
            Mathf.Min(S.Varieties, S.TargetKinds) + "/" + S.TargetKinds + " loài, mở " + Mathf.Min(S.expansions, S.TargetBeds) + "/" + S.TargetBeds + " luống.";

        bool Fits(int kind)
        {
            var herb = Herbs.All[kind];
            return filter == InSeason ? herb.Season == Farm.Sky.Season || herb.Season == Season.Any : OnShelf(kind, filter);
        }

        // Newest herbs first, because those are the ones the player just waited for.
        void Seeds(Transform card)
        {
            for (int i = 0; i <= Shelves.Length; i++)
            {
                int to = i - 1;
                Ui.Chip(card, "Filter " + i, i < Shelves.Length ? Shelves[i] : "Hợp mùa", 40 + 100.4f * i, 160, 96, 36, filter == to, () => { filter = to; pager.Go(0); Redraw(); }, 15);
            }
            list.Clear();
            for (int kind = Herbs.Count - 1; kind >= 0; kind--) if (S.Opened(kind) && Fits(kind)) list.Add(kind);
            int first = pager.First(list.Count, PerPage);
            if (list.Count == 0) Ui.Center(card, "Chưa mở loài nào thuộc nhóm này.", 40, 400, 1100, 50, 22, Ui.Stone, true);
            for (int i = first; i < Mathf.Min(first + PerPage, list.Count); i++)
            {
                int kind = list[i];
                var herb = Herbs.All[kind];
                var row = Row(card, i - first, kind, Herbs.Time(herb.Seconds) + "  ·  +" + herb.Experience + " tu vi  ·  Giá bán " + Ui.Number(herb.Price),
                    "Có " + S.seeds[kind] + " hạt  ·  " + Herbs.Name(herb.Season) + (herb.Night ? "  ·  Ưa đêm" : ""));
                Ui.Available(Ui.Button(row, "Buy " + kind, "Mua  " + Ui.Number((long)herb.Cost * amount), 396, 7, 142, 44,
                    () => Game.Buy(kind, amount), Ui.Teal, Ui.Cream, 18), S.stones >= herb.Cost);
                Ui.Available(Ui.Button(row, "Sell seed " + kind, "Trả hạt  +" + Ui.Number((long)herb.SeedResale * Mathf.Min(amount, Mathf.Max(1, S.seeds[kind]))),
                    396, 55, 142, 32, () => Game.SellSeed(kind, amount), Ui.Dark, Ui.Cream, 15), S.seeds[kind] > 0);
            }
            int place = list.Count - first, soon = Herbs.OpenedAt(S.level + 1);
            if (filter >= 0 || soon < 0 || place >= PerPage) return;
            var next = Row(card, place, soon, "Loài kế tiếp, tặng 2 hạt khi lên cấp", Herbs.Name(Herbs.All[soon].Rank) + "  ·  Chín sau " + Herbs.Time(Herbs.All[soon].Seconds));
            next.gameObject.AddComponent<CanvasGroup>().alpha = .55f;
            Ui.Center(next, "Cấp " + (S.level + 1), 396, 0, 142, 94, 21, Ui.Ink, true);
        }

        void Crops(Transform card)
        {
            Ui.Label(card, "Dược liệu bán ở đây được tính vào đơn hàng. Hạt giống trả lại thì không tính.", 44, 160, 1090, 36, 17, Ui.Stone);
            list.Clear();
            for (int kind = Herbs.Count - 1; kind >= 0; kind--) if (S.stock[kind] > 0) list.Add(kind);
            int first = pager.First(list.Count, PerPage);
            if (list.Count == 0) Ui.Center(card, "Giỏ đang trống. Hãy hái cây chín rồi quay lại.", 40, 400, 1100, 50, 22, Ui.Stone, true);
            for (int i = first; i < Mathf.Min(first + PerPage, list.Count); i++)
            {
                int kind = list[i], stock = S.stock[kind];
                var herb = Herbs.All[kind];
                var row = Row(card, i - first, kind, "Trong giỏ có " + stock + " cây", S.sold[kind] > 0 ? "Đơn này đã bán " + S.sold[kind] : "Đơn này chưa bán loài này");
                int n = Mathf.Min(amount, stock);
                Ui.Button(row, "Sell " + kind, "Bán " + n + "  +" + Ui.Number(Produce.Value(S, kind, n)), 372, 7, 166, 44,
                    () => Game.Sell(kind, amount), Ui.Gold, Ui.Ink, 18);
                Ui.Button(row, "Sell every " + kind, "Bán hết  +" + Ui.Number(Produce.Value(S, kind, stock)), 372, 55, 166, 32,
                    () => Game.Sell(kind, stock), Ui.Dark, Ui.Cream, 15);
            }
        }

        RectTransform Row(Transform card, int index, int kind, string first, string second)
        {
            var herb = Herbs.All[kind];
            var row = Ui.Rect(card, "Row " + kind, 40 + 555 * (index % 2), 204 + 99 * (index / 2), 545, 94);
            Ui.Box(row, 0, 0, 545, 94, Ui.Paper, true);
            Ui.IconImage(row, Art.Crop(kind), 6, 6, 82);
            Ui.Fit(Ui.Label(row, herb.Name, 96, 5, 286, 32, 20, Ui.Tone((int)herb.Rank, true), true), 13);
            Ui.Fit(Ui.Label(row, first, 96, 36, 278, 26, 15, Ui.Ink), 11);
            Ui.Fit(Ui.Label(row, second, 96, 61, 278, 26, 15, Ui.Stone), 11);
            return row;
        }

        // Two prices for everything. Spirit crystals come from the great demons only.
        void Medicines(Transform card)
        {
            var shop = Farm.Pharmacy;
            Ui.Label(card, "Trả bằng nguyên thạch hoặc linh tinh. Chỉ đại yêu mới rơi linh tinh, chúng kéo tới từ cấp " + Raid.From + ".", 44, 160, 1090, 36, 17, Ui.Stone);
            for (int i = 0; i < Pharmacy.Count; i++)
            {
                var item = (Medicine)i;
                var row = Ui.Rect(card, "Medicine " + i, 40 + 555 * (i % 2), 204 + 99 * (i / 2), 545, 94);
                Ui.Box(row, 0, 0, 545, 94, item == Medicine.Gate ? Ui.Cream : Ui.Paper, true);
                Ui.IconImage(row, Picture(item), 10, 10, 74);
                Ui.Fit(Ui.Label(row, shop.Name(item), 96, 4, 290, 30, 20, Ui.Teal, true), 13);
                Ui.Fit(Ui.Label(row, Owned(item), 390, 4, 144, 30, 15, Ui.Stone, true, TextAnchor.MiddleRight), 11);
                Ui.Fit(Ui.Label(row, shop.Note(item), 96, 31, 438, 24, 15, Ui.Ink), 11);
                if (!shop.OnSale(item)) continue;
                Ui.Available(Ui.Button(row, "Buy medicine " + i, Ui.Number(shop.Stones(item)), 96, 56, 160, 33,
                    () => Game.BuyMedicine(item, false), Ui.Teal, Ui.Cream, 17, Art.Item(Icon.Stone)), shop.Affordable(item, false));
                Ui.Available(Ui.Button(row, "Trade medicine " + i, Ui.Number(shop.Crystals(item)), 266, 56, 160, 33,
                    () => Game.BuyMedicine(item, true), Ui.Dark, Ui.Cream, 17, Art.SpiritArt(48)), shop.Affordable(item, true));
            }
        }

        Sprite Picture(Medicine item) => item == Medicine.Gate ? GatePill(S.level) : item == Medicine.Healing ? Art.Item(Icon.Pill) :
            Art.Symbol(new[] { Glyph.Insight, Glyph.Power, Glyph.Root, Glyph.Meditate, Glyph.Gift, Glyph.Guard, Glyph.Essence, Glyph.Gale }[item - Medicine.Insight]);

        // What is left of it, in pills or in time.
        string Owned(Medicine item)
        {
            var j = S.journey;
            switch (item)
            {
                case Medicine.Gate: return "Có " + Farm.Ascension.Pills + " viên";
                case Medicine.Healing: return "Có " + S.pills + " viên";
                case Medicine.Renewal: return "Có " + j.changes + " viên";
                case Medicine.Beast: return "Có " + j.nectar + " mật linh";
                case Medicine.Warding: return Running(j.spectral);
                case Medicine.Dew: return Running(j.tea);
                case Medicine.Gale: return Running(j.haste);
                default: return Running(S.buffs[item - Medicine.Insight]);
            }
        }

        static string Running(float left) => left > 0 ? "Còn " + Herbs.Time(left) : "";

        void Land(Transform card)
        {
            for (int i = 0; i < Beds.Expansions; i++)
            {
                float y = 166 + 75 * i;
                bool open = i < S.expansions, next = i == S.expansions;
                Ui.Box(card, 40, y, 640, 68, next ? Ui.Cream : Ui.Paper, true);
                Ui.IconImage(card, open ? Art.Item(Icon.Sprout) : next ? Art.Symbol(Glyph.Shovel) : Art.Symbol(Glyph.Lock), 54, y + 8, 52);
                Ui.Label(card, Beds.Name(i), 124, y + 5, 280, 32, 21, Ui.Dark, true);
                Ui.Label(card, "Thêm 3 ô đất", 124, y + 35, 280, 26, 16, Ui.Stone);
                if (next) Ui.Available(Ui.Button(card, "Expand", "Mở  " + Ui.Number(Beds.Price(i)), 470, y + 10, 194, 48, Game.Expand,
                    Ui.Teal, Ui.Cream, 20, Art.Item(Icon.Stone)), S.stones >= Beds.Price(i));
                else Ui.Center(card, open ? "Đã mở" : Ui.Number(Beds.Price(i)) + " nguyên thạch", 470, y, 194, 68, 18, open ? Ui.Teal : Ui.Stone, true);
            }
            Ui.Box(card, 704, 166, 436, 518, Ui.Dark);
            Ui.IconImage(card, Art.Item(Icon.Fox), 862, 182, 120);
            Ui.Center(card, S.OpenPlots + " / " + Beds.Count + " ô đất", 724, 306, 396, 44, 28, Ui.LightGold, true);
            Ui.Label(card, "Càng nhiều luống, càng nhiều cây lớn cùng lúc. Loài chín sau nhiều giờ nên trồng ở luống xa, chừa luống gần cho loài chín nhanh.",
                734, 364, 376, 130, 19, Ui.Cream, false, TextAnchor.UpperCenter);
            Ui.Label(card, "Mỗi luống mới tặng thêm điểm thưởng và là một phần của đơn hàng.", 734, 512, 376, 80, 19, Ui.Pale, false, TextAnchor.UpperCenter);
        }
    }
}
