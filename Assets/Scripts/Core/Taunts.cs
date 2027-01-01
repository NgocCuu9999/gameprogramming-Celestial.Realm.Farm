namespace CelestialFarm
{
    // What the great demons say. New lines can simply be added to a list.
    public static class Taunts
    {
        // Nobody beat them in time and they walk off.
        public static readonly string[] Parting =
        {
            "Đồ gà, có thế cũng không làm được!", "Kiếp sau tu luyện lại cho tốt đi!", "Tu bao nhiêu năm mà đánh như gãi ngứa cho bản tọa.",
            "Về trồng rau đi, tu tiên không hợp với ngươi đâu.", "Kiếm của ngươi chỉ để thái rau thôi à?", "Con hồ ly nhà ngươi đánh còn đau hơn ngươi.",
            "Ta đi đây. Ở lại thêm lại mang tiếng bắt nạt trẻ con.", "Linh tinh ta mang về nhé, ngươi có cầm nổi đâu.",
            "Cấp này mà cũng đòi độ kiếp? Sét nó còn chê.", "Gọi sư phụ ra đây, đánh với ngươi phí sức quá.",
            "Mai ta quay lại, nhớ trồng nhiều cây cho ta phá.", "Bản tọa đứng yên cho đánh mà ngươi còn trượt.",
            "Vừa đánh vừa ngủ à? Ta đợi mỏi cả chân rồi.", "Nói thật nhé, con gà ngoài kia còn dữ hơn ngươi."
        };

        // The furnace goes down.
        public static readonly string[] Furnace =
        {
            "Lò của ngươi cháy đẹp lắm, lần sau nhớ mời ta tới sưởi.", "Cái lò này nướng khoai thì hợp hơn!", "Luyện đan làm gì, có luyện mãi cũng thế thôi."
        };

        // A plot goes down.
        public static readonly string[] Field =
        {
            "Vườn đẹp đấy. À không, vừa nãy thì đẹp.", "Ối, lỡ chân. Mà thôi, cây này cũng xấu.", "Ngươi tưới cả ngày, ta giẫm một cái là xong.",
            "Hết giờ rồi, giờ tới lượt bản tọa!", "Chăm vườn thế này mà cũng gọi là tu tiên à?"
        };

        // The hero went down.
        public static readonly string[] Victory =
        {
            "Mới thế đã nằm? Ta còn chưa khởi động.", "Tụt cảnh giới vui không? Lần sau ta lại giúp.", "Nằm đó mà nghĩ xem vì sao mình yếu thế.",
            "Tế đàn nhà ngươi chắc quen mặt ngươi lắm rồi.", "Ta mới đánh có một tay thôi đấy.", "Đồ gà thì đừng ra gió."
        };

        public static string Pick(string[] lines, int number) => lines[(number % lines.Length + lines.Length) % lines.Length];
    }
}
