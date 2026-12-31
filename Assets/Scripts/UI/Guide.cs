using System;
using UnityEngine;

namespace CelestialFarm
{
    public static class Guide
    {
        public static RectTransform Modal(Transform root, string name, string title, int width, int height, Action close)
        {
            Ui.Image(root, "Backdrop", null, 0, 0, 1600, 900, Ui.Alpha(Ui.Deep, .65f), true);
            var card = Ui.Frame(root, name, (1600 - width) / 2f, (900 - height) / 2f, width, height, true);
            Ui.Center(card, title, 70, 21, width - 140, 60, 42, Ui.Dark, true, true);
            Ui.Button(card, "Close", "×", width - 69, 22, 46, 46, close, Ui.Dark, Ui.Cream, 31);
            Ui.Divider(card, 37, 94, width - 74);
            return card;
        }

        public static void Show(Transform root, Action close)
        {
            var card = Modal(root, "Guide", "Cẩm nang tu luyện", 980, 702, close);
            Row(card, 114, Icon.Sprout, "Gieo và tưới", "Chọn hạt bằng 1, 2, 3. Nhấp ô trống để gieo, nhấp lần nữa để tưới. Hoặc di chuyển bằng WASD / mũi tên và nhấn E khi đứng gần.");
            Row(card, 213, Icon.Basket, "Thu hoạch và bán", "Nhấp cây chín để hái. B mở giỏ, M mở Dược Các. Bán dược liệu lấy linh thạch, mua hạt và mở luống mới. Esc tạm dừng và lưu.");
            Row(card, 312, Icon.Wind, "Tu vi và kỹ năng", "30 tu vi mở Phong Thuật (Q) để thu mọi cây chín. 100 tu vi mở Vũ Thuật (R) để tưới cả vườn. Kỹ năng cần thời gian hồi.");
            Row(card, 411, Icon.Spirit, "Bảo vệ vườn", "Sau lần hái đầu, yêu linh sẽ tìm đến. Nhấn Space khi nó ở gần để trấn yêu. Va chạm mất một tim. Nhấn F dùng đan hồi hai tim.");
            Ui.Box(card, 36, 528, 908, 130, Ui.Dark);
            Ui.IconImage(card, Art.Item(Icon.Fox), 54, 543, 96);
            Ui.Label(card, "Lời nhắn của Bạch Mi", 174, 539, 734, 35, 23, Ui.LightGold, true);
            Ui.Label(card, "Bán 12 cây, có đủ cả 3 loại và mở thêm một luống để hoàn thành vụ. Nếu hết vốn và vườn trống, đến Dược Các nhận hạt cứu trợ.", 174, 577, 735, 63, 20, Ui.Cream);
        }

        static void Row(Transform card, int y, Icon icon, string title, string body)
        {
            Ui.IconImage(card, Art.Item(icon), 48, y + 8, 75);
            Ui.Label(card, title, 150, y, 760, 32, 23, Ui.Teal, true);
            Ui.Label(card, body, 150, y + 32, 785, 56, 20, Ui.Ink);
        }
    }
}
