using System;
using UnityEngine;

namespace CelestialFarm
{
    public static class Guide
    {
        public static RectTransform Modal(Transform root, string name, string title, int width, int height, Action close)
        {
            Ui.Cover(root, "Backdrop", Ui.Alpha(Ui.Deep, .65f), true);
            var card = Ui.Frame(root, name, (Ui.Width - width) / 2, (Ui.Height - height) / 2, width, height, true);
            Ui.Center(card, title, 70, 21, width - 140, 60, 40, Ui.Dark, true, true);
            Ui.Button(card, "Close", "×", width - 69, 22, 46, 46, close, Ui.Dark, Ui.Cream, 31);
            Ui.Divider(card, 37, 94, width - 74);
            return card;
        }

        public static void Show(Transform root, Action close)
        {
            var card = Modal(root, "Guide", "Cẩm nang tu luyện", 1180, 812, close);
            Row(card, 0, Art.Item(Icon.Sprout), "Gieo, tưới, hái",
                "Chọn hạt bằng 1–5 hoặc lăn chuột. Nhấp ô trống để gieo. Giọt nước báo cần tưới, sao vàng báo đã chín. Trỏ vào cây để xem tiến độ. Nhấp hoặc nhấn E khi đứng gần.");
            Row(card, 1, Art.Symbol(Glyph.Book), Herbs.Count + " loài linh dược",
                "Có 203 cây gốc, 12 giống trà, quả, cây thủy sinh và 12 dị chủng. T mở Dược Phổ để xem manh mối. Cây đã tưới vẫn lớn khi thoát game.");
            Row(card, 2, Art.Symbol(Glyph.Star), "Cấp độ và thuộc tính",
                "Hái cây và trấn yêu lấy tu vi. C nâng thuộc tính. Đầy tầng 20, mở Y để độ kiếp. Mỗi cảnh giới cho một phép mới, dùng từ phím 6 trở đi. Sau Trúc Cơ, chọn đạo tu và nhấn K dùng tuyệt kỹ.");
            Row(card, 3, Art.Symbol(Glyph.Sword), "Trấn yêu bảo vệ vườn",
                "Tránh vùng đỏ, giữ Space để đánh, F hồi máu. Z mở trận pháp, V phóng lửa và sét. I xem kỳ ngộ, gọi trấn thủ từ cấp 5. N chọn linh thú.");
            Row(card, 4, Art.Symbol(Glyph.Sky), "Mùa, thời tiết, ngày đêm",
                "Một ngày dài 3 phút, hai ngày là một mùa. Cây đúng mùa lớn nhanh 25%, trời mưa tự tưới cả vườn, ban đêm yêu quái mạnh hơn. Nhấn L để xem.");
            Row(card, 5, Art.Symbol(Glyph.Cauldron), "Tiên lộ và luyện đan",
                "Nhấn J để gặp Bạch Mi, nhận thưởng chương, rèn đồ, giao việc tông môn. Nhấn U để luyện tay, giữ Space tăng nhiệt, thả để hạ nhiệt, Enter kết đan.");
            Ui.Box(card, 36, 722, 1108, 62, Ui.Dark, true);
            Ui.Center(card, "WASD đi   ·   X nhổ   ·   Q hái   ·   R tưới   ·   G gieo   ·   B giỏ   ·   M chợ   ·   O đơn hàng   ·   Esc dừng\n" +
                "Tab mở Thêm   ·   P hàng phép   ·   F2 bản đồ   ·   F9 ẩn/hiện   ·   Tự ẩn sau 60 giây   ·   Nhấp để hiện lại",
                50, 722, 1080, 60, 17, Ui.LightGold, true);
        }

        static void Row(Transform card, int index, Sprite icon, string title, string body)
        {
            float y = 108 + 101 * index;
            Ui.IconImage(card, icon, 48, y + 10, 74);
            Ui.Label(card, title, 146, y + 2, 980, 32, 22, Ui.Teal, true);
            Ui.Label(card, body, 146, y + 34, 990, 58, 18, Ui.Ink);
        }
    }
}
