using UnityEngine;

namespace CelestialFarm
{
    // The same people can be reached in the village or through their page in Tiên lộ.
    public sealed class ResidentDialog : Dialog
    {
        public static readonly string[] Names = { "Vân Du", "Đan sư Liễu", "Lão thợ rèn", "Kiếm khách Vân", "An", "Nhiên", "Tịnh", "Bạch Mi" };
        static readonly string[] Roles = { "Thương nhân phương xa", "Người giữ lửa", "Người đúc pháp bảo", "Người giữ cổng cốc", "Đệ tử", "Đệ tử", "Đệ tử", "Trưởng lão giữ cốc" };
        static readonly string[] Actions = { "Xem hàng", "Vào lò đan", "Rèn pháp bảo", "Chọn đạo tu", "Giao việc", "Giao việc", "Giao việc", "Xem cốt truyện" };
        static readonly JourneyTab[] Pages = {
            JourneyTab.Events, JourneyTab.Alchemy, JourneyTab.Relics, JourneyTab.Path, JourneyTab.Sect, JourneyTab.Sect, JourneyTab.Sect, JourneyTab.Story
        };
        public ResidentDialog(GardenController game) : base(game) { }

        // The one who asked for it hears about it first.
        bool Expects(int who) => Farm.Chronicle.Complete && Chronicle.Speakers[S.journey.chapter] == (who == 4 ? "Đệ tử An" : Names[who]);

        string Words(int who)
        {
            var j = S.journey;
            if (Expects(who)) return who == Residents.Keeper ? "Con làm xong rồi! Ta nhìn thấy hết đấy. Mở trang cốt truyện để nhận thưởng nhé." :
                who == 4 ? "Sư phụ, môn phái đã thành hình rồi. Mời người mở trang cốt truyện nhận lễ của chúng con." :
                "Ta đã nghe chuyện con làm được. Phần thưởng của chương này ở trang cốt truyện, con mở ra nhận đi.";
            switch (who)
            {
                case 0: return "Ta qua đây khi mây đổi hướng. Trên xe còn ít hạt dị chủng và một món mang ấn của ta. Mỗi món chỉ bán một lần thôi.";
                case 1: return j.mixed == 0 ?
                    "Lần đầu nhóm lửa, cứ thử Ngọc Lộ. Hai Bạch Linh Thảo, hai " + Herbs.All[2].Name + " là đủ. Khi kim chạm mép trên vùng xanh, con nhớ thả tay." :
                    "Đến giữa mẻ, lửa phải nóng hơn một chút. Muốn lấy đan hoàn mỹ thì kiên nhẫn giữ nhiệt đến cuối và kết khi kim còn trong vùng xanh.";
                case 2: return j.equipped == 0 ?
                    "Mang cho ta hai mảnh tinh quặng. Thanh Vân Kiếm giúp chém mạnh hơn, còn Huyền Thiết Y sẽ đỡ đòn thay con." :
                    "Con chỉ có thể mang ba món. Trước khi lên tế đàn, thử thay kiếm bằng Kính Hộ Tâm. Khi sét đánh xuống, con sẽ thấy khác ngay.";
                case 3: return S.level < 21 ?
                    "Ta từng chọn đường kiếm, còn con chưa cần vội. Khi Luyện Khí viên mãn, hãy mang Trúc Cơ Đan qua Cổng Độ Kiếp rồi đứng vững mà đỡ từng tia sét." :
                    "Chọn gốc trước rồi chọn một nhánh. Đến khi học được tuyệt kỹ, nhấn K giữa vườn. Muốn đổi đường đi, tìm Liễu luyện Chuyển Đạo Đan.";
                case Residents.Keeper: return j.chapter < Chronicle.StoryCount ? Chronicle.Lines[j.chapter] :
                    "Từ ngày con hái cây thuốc đầu tiên, ta đã mong được thấy cả thung lũng nở hoa. Giờ thì ta yên lòng rồi.";
            }
            switch ((Job)j.disciples[who - 4])
            {
                case Job.Garden: return "Con đang chăm các luống và gieo " + Herbs.All[j.sowKind].Name + ". Con sẽ giữ lại một hạt để sư phụ còn nhân giống.";
                case Job.Alchemy: return "Con trông lò thuốc. Mỗi hai Bạch Linh Thảo trong giỏ sẽ luyện được ba viên đan hồi phục.";
                case Job.Guard: return "Con canh cổng. Khi yêu quái kéo tới, sư phụ hãy dụ chúng vào gần Liệt Hỏa Trận rồi nhấn V.";
                default: return "Con đã sẵn sàng. Sư phụ cần con gieo hạt, canh lò hay giữ cổng?";
            }
        }

        protected override void Build(string notice)
        {
            int who = Game.Speaker;
            bool keeper = who == Residents.Keeper;
            var card = Open("Conversation", Names[who], 910, 505);
            Ui.Box(card, 32, 118, 846, 255, Ui.Dark);
            Ui.Image(card, "Glow", Art.Circle, 54, 141, 209, 209, Ui.Alpha(Ui.Mint, .13f));
            Ui.IconImage(card, Residents.Face(who), 58, 138, 203);
            Ui.Label(card, Roles[who], 290, 140, 550, 47, 24, Ui.LightGold, true);
            Ui.Fit(Ui.Label(card, Words(who), 290, 188, 554, 157, 21, Ui.Cream), 17);
            Ui.Button(card, "Goodbye", "Chào từ biệt", 34, 405, 240, 61, Close, Ui.Dark, Ui.Cream, 20);
            bool reward = Expects(who);
            Ui.Button(card, "Ask about quest", reward ? "Nhận thưởng chương" : keeper ? "Xem thành tựu" : "Xem cốt truyện", 294, 405, 273, 61,
                () => Game.Journal(keeper && !reward ? JourneyTab.Awards : JourneyTab.Story), reward ? Ui.Gold : Ui.Teal, reward ? Ui.Ink : Ui.Cream, 20);
            Ui.Button(card, "Visit service", Actions[who], 588, 405, 288, 61, () => Game.Journal(Pages[who]), Ui.Gold, Ui.Ink, 20);
        }
    }
}
