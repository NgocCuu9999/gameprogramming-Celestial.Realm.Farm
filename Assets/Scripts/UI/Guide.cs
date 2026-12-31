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
                "Chọn hạt bằng phím 1 đến 5 hoặc lăn chuột. Nhấp ô trống để gieo, nhấp lần nữa để tưới, nhấp cây chín để hái. Phím E làm việc với ô hoặc nơi đứng gần.");
            Row(card, 1, Art.Symbol(Glyph.Book), Herbs.Count + " loài linh dược",
                "Mỗi lần lên cấp mở thêm một loài và tặng 2 hạt. Loài thường chín sau vài phút, loài hiếm cần vài giờ đến vài ngày. Cây đã tưới vẫn lớn khi bạn thoát game.");
            Row(card, 2, Art.Symbol(Glyph.Star), "Cấp độ và thuộc tính",
                "Hái cây và diệt yêu quái đều cho tu vi và điểm thưởng. Mỗi cấp tặng 3 điểm thuộc tính, nhấn C để nâng. Kỹ năng Q, R, G mở ở cấp 2, 3, 5.");
            Row(card, 3, Art.Symbol(Glyph.Sword), "Trấn yêu bảo vệ vườn",
                "Yêu quái mạnh dần theo cấp của bạn, có loại yếu, tinh anh, thủ lĩnh và yêu vương. Nhấn Space khi nó vào tầm kiếm. Hết sinh lực là thất bại, F để dùng đan.");
            Row(card, 4, Art.Symbol(Glyph.Sky), "Mùa, thời tiết, ngày đêm",
                "Một ngày dài 3 phút, hai ngày là một mùa. Cây đúng mùa lớn nhanh 25%, trời mưa tự tưới cả vườn, ban đêm yêu quái mạnh hơn. Nhấn L để xem.");
            Row(card, 5, Art.Symbol(Glyph.Cauldron), "Các nơi trong cốc",
                "Lò luyện đan pha thuốc tăng sức, Linh Tuyền hồi đầy máu, Đình Tọa Thiền chờ sáng hoặc tối, Khe Yêu Khí dụ yêu quái mạnh. Nhấp vào nơi đó để đi tới.");
            Ui.Box(card, 36, 722, 1108, 62, Ui.Dark, true);
            Ui.Center(card, "WASD đi   ·   E làm   ·   X nhổ   ·   T dược phổ   ·   B giỏ   ·   M chợ   ·   C thuộc tính   ·   L thiên thời   ·   Esc dừng",
                50, 722, 1080, 60, 18, Ui.LightGold, true);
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
