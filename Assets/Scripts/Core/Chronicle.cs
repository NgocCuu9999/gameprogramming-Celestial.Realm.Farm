using System;

namespace CelestialFarm
{
    // The story runs beside the sect's repeatable orders. Every milestone can be met before accepting it.
    public sealed class Chronicle
    {
        public const int StoryCount = 11;
        public static readonly string[] Speakers = { "Bạch Mi", "Bạch Mi", "Đan sư Liễu", "Lão thợ rèn", "Bạch Mi", "Kiếm khách Vân", "Đan sư Liễu", "Bạch Mi", "Kiếm khách Vân", "Bạch Mi", "Đệ tử An" };
        public static readonly string[] Titles = { "Mầm đầu mùa", "Hàng cây phát sáng", "Lò lửa đầu tiên", "Rèn vật hộ thân",
            "Khách phương xa", "Thủ hộ bốn mùa", "Vượt cửa Trúc Cơ", "Hạt giống bí ẩn", "Bốn mùa quy phục", "Con đường phi thăng", "Một mái nhà" };
        public static readonly string[] Lines = {
            "Con còn nhớ cách hái thuốc chứ? Hãy hái cây đã chín ở góc dưới bên phải.",
            "Gieo Hỏa Linh Chi bên trái sen giữa vườn, rồi tưới cả hàng. Một trận bất kỳ cũng được.",
            "Mở lò nâng cao. Luyện thành một mẻ. Ngọc Lộ chỉ cần hai cỏ và hai sen.",
            "Trấn một yêu quái rồi rèn pháp bảo. Ta tặng quặng từ chương trước để con thử tay.",
            "Kỳ ngộ sẽ tự tìm tới cốc. Con hãy đón một lần, hoặc thắp hương ở mục Thiên biến để mời sớm.",
            "Đến mục Thiên biến khi đạt cấp 5. Hãy gọi và hạ một thủ lĩnh mùa.",
            "Tu đến Luyện Khí viên mãn, mang Trúc Cơ Đan qua Cổng Độ Kiếp. Đứng vững trên tế đàn mà đỡ sét, đừng nao núng!",
            "Khám phá ít nhất bốn dị chủng. Dược Phổ có giữ lại các manh mối đấy!",
            "Mỗi mùa có một vị trấn thủ. Đánh bại cả bốn để lấy lại ấn giữ núi.",
            "Mỗi cảnh giới mở một phép mới. Ta hẹn gặp con ở Tiên Đế, sau lần độ kiếp cuối cùng.",
            "Xin sư phụ dựng môn phái và giao việc cho cả ba đệ tử. Chúng con sẽ tiếp quản khu vườn!"
        };
        public static readonly string[] Awards = { "Gieo duyên", "Lục trận đồ", "Bách thảo", "Vạn hoa", "Dị chủng toàn thư", "Đan sư",
            "Thần binh", "Diệt yêu", "Bốn mùa yên bình", "Đại hội", "Thiên kiếp", "Tiên môn", "Dược vương", "Sáu kỳ ngộ" };
        public static readonly string[] Requirements = {
            "Thu hoạch 10 lần", "Lập đủ sáu trận", "Hái 100 loài", "Hái 203 loài", "Mở 12 dị chủng", "Luyện 3 mẻ hoàn mỹ",
            "Rèn một pháp bảo lên bậc 5", "Trừ đại yêu 5 lần", "Hạ bốn trấn thủ", "Thắng 1 hội luyện đan",
            "Đỡ vững 10 tia lôi kiếp", "Thành lập tông môn", "Thu cả 227 loài", "Gặp 6 sự kiện"
        };
        public static readonly string[] Disciples = { "An", "Nhiên", "Tịnh" };
        public static readonly string[] Duties = { "Nghỉ", "Chăm vườn", "Luyện đan", "Hộ viện" };
        readonly Farm f;
        FarmState S => f.State;
        Journey J => S.journey;
        public Chronicle(Farm farm) => f = farm;
        public int Species
        {
            get
            {
                int count = 0;
                foreach (int n in S.grown) if (n > 0) count++;
                return count;
            }
        }
        public bool Complete
        {
            get
            {
                switch (J.chapter)
                {
                    case 0: return S.harvests > 0;
                    case 1: return J.learnedArrays != 0;
                    case 2: return J.mixed > 0;
                    case 3: return S.repelled > 0 && Array.Exists(J.forge, v => v > 0);
                    case 4: return J.eventsSeen != 0;
                    case 5: return J.bossKills > 0;
                    case 6: return S.Peak >= 21;
                    case 7: return Journey.Bits(J.discoveries) >= 4;
                    case 8: return J.bosses == 15;
                    case 9: return S.Peak >= Cultivator.MaxLevel;
                    case 10: return J.founded && !Array.Exists(J.disciples, v => v == 0);
                    default: return false;
                }
            }
        }

        public string Advance()
        {
            if (!S.IsPlaying || !Complete) return "Chưa hoàn thành mục tiêu chương.";
            J.chapter++;
            J.ore += 2;
            J.incense++;
            int earned = 30 * J.chapter;
            S.stones = Math.Min(FarmState.MaxStones, S.stones + earned);
            S.AddScore(J.chapter * 100);
            if (J.chapter == 1) { S.seeds[1]++; S.seeds[2]++; }
            if (J.chapter == 2) { Produce.Add(S, 0, 2, 0); Produce.Add(S, 2, 2, 0); }
            if (J.chapter == 5) J.cores += 2;
            if (J.chapter == 6) Ascension.Grant(S);
            return "Thưởng chương " + J.chapter + "  ·  +" + earned + " nguyên thạch, 2 quặng và 1 hương.";
        }

        public bool Earned(int id)
        {
            switch (id)
            {
                case 0: return S.harvests >= 10;
                case 1: return J.learnedArrays == 63;
                case 2: return Species >= 100;
                case 3: return Species >= 203;
                case 4: return Journey.Bits(J.discoveries) == 12;
                case 5: return J.perfect >= 3;
                case 6: return Array.Exists(J.forge, v => v == Armoury.Highest);
                case 7: return J.raidWins >= 5;
                case 8: return J.bosses == 15;
                case 9: return J.contests > 0;
                case 10: return J.blocked >= 10;
                case 11: return J.founded;
                case 12: return Species == Herbs.Count;
                case 13: return J.eventsSeen == Phenomena.Everything;
                default: return false;
            }
        }

        public string Claim(int id)
        {
            if (!S.IsPlaying || !Earned(id) || (J.achievements & (1 << id)) != 0) return "Chưa thể nhận thưởng.";
            J.achievements |= 1 << id;
            J.ore += 3;
            J.incense++;
            S.pills += 2;
            S.AddScore(500);
            return Awards[id] + "  ·  +3 tinh quặng, 1 hương, 2 Hồi Nguyên Đan.";
        }

        public string Found()
        {
            if (!S.IsPlaying || S.level < Cultivator.MaxLevel || J.founded) return "Chỉ Tiên Đế mới có thể khai tông.";
            J.founded = true;
            J.chores = 30;
            S.AddScore(10000);
            return "Linh Dược Tông khai môn. Hãy nhận đệ tử và phân công việc.";
        }

        public string Recruit(int index)
        {
            if (!S.IsPlaying || !J.founded || index < 0 || index >= Disciples.Length) return "Hãy khai tông trước.";
            int bit = 1 << index;
            if ((J.students & bit) != 0) return "Đệ tử đã nhập môn.";
            J.students |= bit;
            return Disciples[index] + " đã bái sư. Hãy chọn một việc.";
        }

        public string SetSeed()
        {
            if (!S.IsPlaying || !J.founded) return "Hãy khai tông trước.";
            J.sowKind = S.selected;
            return "Đệ tử sẽ gieo " + Herbs.All[J.sowKind].Name + " và luôn để lại hạt cuối.";
        }

        public string Assign(int index, Job duty)
        {
            if (!S.IsPlaying || !J.founded || index < 0 || index >= 3 || (int)duty < 0 || (int)duty > 3) return "Hãy khai tông trước.";
            if ((J.students & (1 << index)) == 0) return "Hãy nhận đệ tử trước.";
            J.disciples[index] = (int)duty;
            return Disciples[index] + "  ·  " + Duties[(int)duty];
        }

        public void Tick(float seconds)
        {
            if (!J.founded || J.within) return;
            J.chores = Math.Max(0, J.chores - seconds);
            if (J.chores > 0) return;
            J.chores = 30;
            foreach (int duty in J.disciples)
                switch ((Job)duty)
                {
                    case Job.Garden:
                        if (S.seeds[J.sowKind] > 1)
                            for (int i = 0; i < S.OpenPlots; i++)
                            {
                                if (S.plots[i].Stage != Stage.Empty || Arrays.Reserved(S, i)) continue;
                                S.plots[i].Plant(J.sowKind, true);
                                S.seeds[J.sowKind]--;
                                break;
                            }
                        foreach (var p in S.plots)
                        {
                            if (p.kind < 0) continue;
                            p.watered = true;
                            p.elapsed = Math.Min(Herbs.All[p.kind].Seconds, p.elapsed + 90);
                        }
                        break;
                    case Job.Alchemy:
                        if (S.stock[0] < 2 || J.furnaceDown) break;
                        Produce.Value(S, 0, 2, true);
                        S.pills += 3;
                        break;
                    case Job.Guard:
                        S.threatIn = Math.Min(60, S.threatIn + 12);
                        f.Hero.Heal(.16f * f.Hero.MaxHealth);
                        break;
                }
        }
    }
}
