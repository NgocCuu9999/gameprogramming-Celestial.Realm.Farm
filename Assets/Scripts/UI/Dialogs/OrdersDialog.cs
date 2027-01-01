using UnityEngine;

namespace CelestialFarm
{
    // The goal of the current round. Finishing it wins, and the next one asks for more.
    public sealed class OrdersDialog : Dialog
    {
        public OrdersDialog(GardenController game) : base(game) { }

        protected override void Build(string notice)
        {
            bool free = S.result == SeasonResult.FreePlay;
            var card = Open("Goals", free ? "Chăm vườn tự do" : "Đơn hàng thứ " + S.order, 860, 640);
            if (free)
            {
                Ui.IconImage(card, Art.Item(Icon.Scroll), 355, 120, 150);
                Ui.Center(card, "Bạn đã giao xong đơn thứ " + S.order + ". Đơn kế tiếp lớn hơn và thưởng nhiều hơn. Vườn, cấp độ và nguyên thạch được giữ nguyên.",
                    90, 290, 680, 110, 22, Ui.Ink);
                Ui.Button(card, "Next order", "Nhận đơn thứ " + (S.order + 1), 230, 430, 400, 66, Game.NextOrder, Ui.Teal, Ui.Cream, 24, Art.Item(Icon.Scroll));
                Ui.Center(card, "Kỷ lục " + Ui.Number(S.best) + " điểm", 90, 520, 680, 44, 21, Ui.Teal, true);
                return;
            }
            Ui.Center(card, "Đủ cả ba điều kiện là hoàn thành. Bị yêu quái hạ không làm mất tiến độ đơn.", 35, 106, 790, 44, 20, Ui.Stone);
            Goal(card, 162, Art.Item(Icon.Basket), "Bán " + S.TargetSales + " cây linh dược", S.TotalSold, S.TargetSales);
            Goal(card, 254, Art.Item(Icon.Lotus), "Bán đủ " + S.TargetKinds + " loài khác nhau", S.Varieties, S.TargetKinds);
            Goal(card, 346, Art.Symbol(Glyph.Shovel), "Mở " + S.TargetBeds + " luống đất mới", S.expansions, S.TargetBeds);
            Ui.IconImage(card, Art.Symbol(Glyph.Gift), 232, 440, 54);
            Ui.Label(card, "Thưởng " + Ui.Number(Market.Reward(S.order)) + " nguyên thạch và " + Ui.Number(Market.Praise(S.order)) + " điểm", 298, 440, 470, 54, 20, Ui.Teal, true);
            Ui.Button(card, "Visit market", "Đến Dược Các", 259, 524, 342, 62, () => Game.Show(Window.Market), Ui.Teal, Ui.Cream, 22, Art.Item(Icon.Market));
        }

        static void Goal(Transform p, int y, Sprite icon, string title, int n, int target)
        {
            Ui.Box(p, 46, y, 768, 82, Ui.Paper, true);
            Ui.IconImage(p, icon, 60, y + 8, 66);
            Ui.Label(p, title, 146, y + 4, 440, 46, 22, Ui.Dark, true);
            new Meter(p, 146, y + 56, 440, 11, Ui.Jade, Ui.Alpha(Ui.Stone, .3f)).Set(Mathf.Clamp01((float)n / target));
            Ui.Center(p, n >= target ? "Xong" : n + " / " + target, 604, y, 196, 82, 22, n >= target ? Ui.Teal : Ui.Ink, true);
        }
    }
}
