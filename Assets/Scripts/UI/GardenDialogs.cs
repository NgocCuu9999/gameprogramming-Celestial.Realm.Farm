using UnityEngine;
using UnityEngine.UI;

namespace CelestialFarm
{
    public sealed class GardenDialogs
    {
        readonly GardenController game;
        readonly RectTransform root;
        FarmState S => game.State;
        void Close() => game.Show(Window.None);

        public GardenDialogs(GardenController owner, RectTransform container)
        {
            game = owner;
            root = container;
        }

        public void Draw(Window panel, string notice)
        {
            Ui.Clear(root);
            switch (panel)
            {
                case Window.Inventory: Inventory(notice); break;
                case Window.Market: Market(notice); break;
                case Window.Guide: Guide.Show(root, Close); break;
                case Window.Goals: Goals(); break;
                case Window.Pause: Pause(notice); break;
                case Window.ConfirmRestart: Confirm(); break;
            }
        }

        void Market(string notice)
        {
            var card = Guide.Modal(root, "Shop", "Dược Các", 1054, 770, Close);
            Ui.IconImage(card, Art.Item(Icon.Stone), 40, 27, 43);
            Ui.Label(card, S.stones.ToString(), 91, 29, 173, 39, 25, Ui.Teal, true);
            Ui.Label(card, "Linh dược", 54, 103, 250, 42, 19, Ui.Stone, true);
            Ui.Center(card, "Hạt", 330, 103, 62, 42, 19, Ui.Stone, true);
            Ui.Center(card, "Cây", 395, 103, 62, 42, 19, Ui.Stone, true);
            Ui.Center(card, "Mua hạt", 475, 103, 161, 42, 19, Ui.Stone, true);
            Ui.Center(card, "Bán hạt", 650, 103, 161, 42, 19, Ui.Stone, true);
            Ui.Center(card, "Bán cây", 825, 103, 175, 42, 19, Ui.Stone, true);
            for (int i = 0; i < Herbs.Count; i++)
            {
                int k = i;
                var herb = Herbs.All[i];
                int y = 147 + 105 * i;
                Ui.Box(card, 36, y, 982, 94, Ui.Paper, true);
                Ui.IconImage(card, Art.Crop(i), 48, y + 5, 81);
                Ui.Label(card, herb.Name, 135, y + 8, 195, 38, 21, Ui.Ink, true);
                Ui.Label(card, herb.Seconds + " giây   ·   +" + herb.Experience + " tu vi", 135, y + 47, 195, 31, 17, Ui.Stone);
                Ui.Fit(Ui.Center(card, S.seeds[i].ToString(), 330, y + 24, 62, 46, 25, Ui.Ink, true), 13);
                Ui.Fit(Ui.Center(card, S.stock[i].ToString(), 395, y + 24, 62, 46, 25, Ui.Teal, true), 13);
                Ui.Button(card, "Buy " + i, "Mua  " + herb.Cost, 475, y + 19, 161, 56, () => game.Trade(TradeAction.Buy, k),
                    Ui.Teal, Ui.Cream, 20, Art.Seed(i));
                Ui.Available(Ui.Button(card, "Sell seed " + i, "Bán  +" + herb.SeedResale, 650, y + 19, 161, 56,
                    () => game.Trade(TradeAction.SellSeed, k), Ui.Dark, Ui.Cream, 20, Art.Seed(i)), S.seeds[i] > 0);
                Ui.Available(Ui.Button(card, "Sell " + i, "Bán  +" + herb.Price, 825, y + 19, 175, 56,
                    () => game.Trade(TradeAction.Sell, k), Ui.Gold, Ui.Ink, 21, Art.Item(Icon.Stone)), S.stock[i] > 0);
            }
            Ui.Button(card, "Purchase medicine", "Mua đan  ·  12", 37, 472, 271, 63, () => game.Trade(TradeAction.Pill),
                Ui.Dark, Ui.Cream, 20, Art.Item(Icon.Pill));
            string label = S.expansions == 2 ? "Đã đủ 15 ô" : "Mở 3 ô " + (S.expansions == 0 ? "trái" : "phải") + "  ·  " + S.ExpansionPrice;
            Ui.Available(Ui.Button(card, "Expand", label, 326, 472, 306, 63, () => game.Trade(TradeAction.Expand),
                Ui.Dark, Ui.Cream, 20, Art.Item(Icon.Sprout)), S.expansions < 2);
            Ui.Available(Ui.Button(card, "Sell all", "Bán hết cây   +" + S.StockPrice, 650, 472, 368, 63,
                () => game.Trade(TradeAction.Sell), Ui.Teal, Ui.Cream, 21, Art.Item(Icon.Basket)), S.StockCount > 0);
            Ui.Divider(card, 42, 558, 970);
            if (game.NeedsRescue)
            {
                Ui.Button(card, "Rescue", "Nhận 2 hạt miễn phí từ Bạch Mi", 219, 574, 616, 66,
                    () => game.Trade(TradeAction.Rescue), Ui.Gold, Ui.Deep, 22, Art.Item(Icon.Fox));
            }
            else
            {
                string summary = "Đã bán " + S.TotalSold + "/12 cây   ·   " + S.Varieties + "/3 loại   ·   " + (9 + S.expansions * 3) + " ô đất";
                Ui.Center(card, summary, 39, 580, 976, 51, 22, Ui.Ink, true);
            }
            Ui.Center(card, string.IsNullOrEmpty(notice) ? "Giao dịch bằng linh thạch. Vườn tạm dừng trong lúc mua bán." : notice,
                32, 645, 990, 34, 19, notice.Contains("Chưa") ? Ui.Red : Ui.Teal, true);
            Ui.Button(card, "Return", "Về vườn", 404, 690, 246, 53, Close);
        }

        void Inventory(string notice)
        {
            var card = Guide.Modal(root, "Bag", "Giỏ linh dược", 956, 686, Close);
            Ui.Center(card, "Chọn hạt để trở về vườn và gieo. Dược liệu đã hái có thể bán ở Dược Các.",
                40, 104, 876, 49, 19, Ui.Stone);
            for (int i = 0; i < 3; i++)
            {
                int k = i;
                int x = 35 + 299 * i;
                Ui.Box(card, x, 168, 284, 285, Ui.Paper);
                Ui.IconImage(card, Art.Crop(i), x + 87, 174, 109);
                Ui.Center(card, Herbs.All[i].Name, x + 10, 279, 264, 41, 23, Ui.Dark, true);
                Ui.Center(card, "Hạt " + S.seeds[i] + "     ·     Cây " + S.stock[i], x + 5, 323, 274, 38, 21, Ui.Teal, true);
                Ui.Button(card, "Choose seed " + i, k == S.selected ? "Đang chọn" : "Chọn hạt", x + 18, 375, 248, 57,
                    () => { game.Select(k); Close(); }, k == S.selected ? Ui.Jade : Ui.Teal, Ui.Cream, 20, Art.Seed(i));
            }
            Ui.IconImage(card, Art.Item(Icon.Pill), 54, 472, 74);
            Ui.Label(card, "Đan hồi phục  ×" + S.pills, 139, 474, 300, 35, 22, Ui.Ink, true);
            Ui.Label(card, "Hồi 2 tim  ·  Phím F", 139, 510, 305, 31, 18, Ui.Stone);
            Ui.Button(card, "Take pill", "Dùng đan", 451, 485, 184, 55, game.Heal);
            Ui.Button(card, "Open shop", "Đến chợ", 662, 485, 253, 55,
                () => game.Show(Window.Market), Ui.Gold, Ui.Deep, 22, Art.Item(Icon.Market));
            Ui.Divider(card, 47, 571, 862);
            Ui.Center(card, string.IsNullOrEmpty(notice) ? "Giá bán cả giỏ  ·  " + S.StockPrice + " linh thạch" : notice,
                37, 593, 882, 53, 22, Ui.Teal, true);
        }

        void Goals()
        {
            var card = Guide.Modal(root, "Goals", "Đơn hàng môn phái", 836, 610, Close);
            Ui.Center(card, "Hoàn thành cả ba điều kiện để thắng vụ trồng này.", 35, 108, 766, 48, 21, Ui.Stone);
            Goal(card, 174, Icon.Basket, "Bán 12 cây linh dược", S.TotalSold, 12);
            string missing = "";
            for (int i = 0; i < Herbs.Count; i++)
                if (S.sold[i] == 0) missing += (missing.Length == 0 ? "" : ", ") + Herbs.All[i].ShortName;
            Goal(card, 261, Icon.Lotus, "Bán đủ cả 3 loài", S.Varieties, 3);
            Goal(card, 348, Icon.Sprout, "Mở rộng ít nhất một luống", S.expansions, 1);
            Ui.Center(card, missing.Length == 0 ? "Đã giao đủ chủng loại." : "Còn thiếu " + missing, 25, 442, 786, 41, 19, Ui.Teal, true);
            Ui.Button(card, "Visit market", "Đến Dược Các", 247, 506, 342, 62,
                () => game.Show(Window.Market), Ui.Teal, Ui.Cream, 22, Art.Item(Icon.Market));
        }

        static void Goal(Transform p, int y, Icon icon, string title, int n, int target)
        {
            Ui.Box(p, 46, y, 744, 76, Ui.Paper, true);
            Ui.IconImage(p, Art.Item(icon), 63, y + 4, 68);
            Ui.Label(p, title, 158, y, 437, 76, 23, Ui.Dark, true);
            Ui.Center(p, n >= target ? "Hoàn thành" : n + " / " + target, 576, y, 200, 76, 20, Ui.Teal, true);
        }

        void Pause(string notice)
        {
            var card = Guide.Modal(root, "Pause", "Tạm dừng", 622, 694, Close);
            Ui.Center(card, "Vụ " + S.season + "     ·     Kỷ lục " + S.best + " điểm", 26, 107, 570, 44, 21, Ui.Stone, true);
            Ui.Button(card, "Resume", "Tiếp tục", 58, 169, 506, 63, Close);
            Ui.Button(card, "Music", SoundBus.MusicOn ? "Nhạc bật" : "Nhạc tắt", 58, 254, 242, 55,
                () => { SoundBus.ToggleMusic(); game.Show(Window.Pause); }, Ui.Dark, Ui.Cream, 20);
            Ui.Button(card, "Effects", SoundBus.EffectsOn ? "Hiệu ứng bật" : "Hiệu ứng tắt", 322, 254, 242, 55,
                () => { SoundBus.ToggleEffects(); game.Show(Window.Pause); }, Ui.Dark, Ui.Cream, 20);
            Ui.Button(card, "Save", "Lưu vườn", 58, 329, 242, 55, game.SaveButton, Ui.Dark, Ui.Cream, 20);
            Ui.Button(card, "Help", "Cẩm nang", 322, 329, 242, 55, () => game.Show(Window.Guide), Ui.Dark, Ui.Cream, 20);
            Ui.Button(card, "New season", "Bắt đầu vụ mới", 58, 405, 506, 55, () => game.Show(Window.ConfirmRestart), Ui.Gold, Ui.Ink, 20);
            Ui.Button(card, "Logout", "Lưu và về trình đơn", 58, 482, 506, 55, game.Leave, Ui.Teal, Ui.Cream, 20);
            Ui.Button(card, "Quit", "Lưu và thoát game", 58, 557, 506, 55, game.Exit, Ui.Red, Ui.Cream, 20);
            Ui.Center(card, notice.Length > 0 ? notice : "Esc để tiếp tục chăm vườn", 22, 626, 578, 42, 19,
                notice.Contains("Chưa") ? Ui.Red : Ui.Stone, true);
        }

        void Confirm()
        {
            var card = Guide.Modal(root, "Confirm restart", "Bắt đầu vụ mới?", 668, 382, () => game.Show(Window.Pause));
            Ui.Center(card, "Cây, giỏ đồ, tu vi và linh thạch của vụ này sẽ được đặt lại. Bạn giữ được tài khoản và kỷ lục.",
                62, 128, 544, 108, 22, Ui.Ink);
            Ui.Button(card, "Cancel", "Quay lại", 59, 272, 262, 64, () => game.Show(Window.Pause));
            Ui.Button(card, "Confirm", "Chơi lại", 345, 272, 262, 64, game.Restart, Ui.Red, Ui.Cream);
        }
    }
}
