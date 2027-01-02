using System;

namespace CelestialFarm
{
    // Relics are forged from star ore. Three of them can be worn at the same time.
    public sealed class Armoury
    {
        public const int Slots = 3, Highest = 5;
        public static readonly string[] Names = { "Thanh Vân Kiếm", "Huyền Thiết Y", "Trận Tâm Ấn", "Chuông Gió", "Quạt Ba Tiêu", "Kính Hộ Tâm" };
        public static readonly string[] Effects = { "+8% công", "Tăng phòng ngự theo cấp", "+8% sức trận", "+7% hồi phép", "+8% tốc độ cây", "-4% sát thương" };
        readonly FarmState s;
        Journey J => s.journey;

        public Armoury(FarmState state) => s = state;

        static bool Exists(int i) => i >= 0 && i < Names.Length;
        public static int Cost(int level) => 2 + level * 2;

        public string Forge(Relic relic)
        {
            int i = (int)relic;
            if (!s.IsPlaying || !Exists(i) || J.forge[i] >= Highest) return "Đã đạt cấp rèn tối đa.";
            int amount = Cost(J.forge[i]);
            if (J.ore < amount) return "Thiếu tinh quặng. Săn thủ lĩnh hoặc nhặt thiên thạch.";
            J.ore -= amount;
            J.forge[i]++;
            if (J.forge[i] == 1 && Journey.Bits(J.equipped) < Slots) J.equipped |= 1 << i;
            return "Đã rèn " + Names[i] + " bậc " + J.forge[i] + ".";
        }

        public string Equip(Relic relic)
        {
            int i = (int)relic;
            if (!s.IsPlaying || !Exists(i) || J.forge[i] == 0) return "Hãy rèn pháp bảo trước.";
            if (J.Gear(relic) == 0 && Journey.Bits(J.equipped) >= Slots) return "Chỉ mang được ba món. Hãy tháo một món.";
            J.equipped ^= 1 << i;
            return (J.Gear(relic) > 0 ? "Đã mang " : "Đã tháo ") + Names[i] + ".";
        }
    }
}
