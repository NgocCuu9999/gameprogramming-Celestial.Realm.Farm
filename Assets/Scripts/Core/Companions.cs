using System;

namespace CelestialFarm
{
    public sealed class Companions
    {
        public static readonly string[] Names = { "Bạch Mi", "Thanh Long", "Bạch Hổ", "Huyền Vũ", "Chu Tước", "Linh Phong" };
        public static readonly string[] Awakened = { "Cửu Vĩ Thiên Hồ", "Thương Thiên Long", "Thần Hổ", "Huyền Minh Quy", "Hỏa Phượng", "Kim Sí Linh Phong" };
        public static readonly string[] Gifts = {
            "Nhặt hạt và quà sau trận. Có thể tìm thấy dị chủng.", "Tăng tốc cây, tự gọi mưa khi còn ô khô.",
            "Vồ kẻ địch gần nhất.", "Dựng khiên khi giao chiến.", "Phun lửa trên diện rộng và ổn định nhiệt lò.", "Thụ phấn, tăng phẩm chất và tỉ lệ hạt lai."
        };
        static readonly int[] Cost = { 0, 4, 2, 3, 5, 1 };
        public static readonly string[] Relics = { "Thanh Vân Kiếm", "Huyền Thiết Y", "Trận Tâm Ấn", "Chuông Gió", "Quạt Ba Tiêu", "Kính Hộ Tâm" };
        public static readonly string[] Effects = { "+8% công", "Tăng phòng ngự theo cấp", "+8% sức trận", "+7% hồi phép", "+8% tốc độ cây", "-4% sát thương" };
        readonly Farm f;
        FarmState S => f.State;
        Journey J => S.journey;
        public Companions(Farm farm) => f = farm;
        public static int Level(FarmState s, Spirit pet) => Math.Min(9, 1 + s.journey.bond[(int)pet] / 20);
        public int Slots => J.Skill(PathKind.Beast, 2) ? 3 : J.Skill(PathKind.Beast, 0) ? 2 : 1;
        public static int TameCost(Spirit pet) => Cost[(int)pet];
        public string Name(Spirit pet) => Level(S, pet) == 9 ? Awakened[(int)pet] : Names[(int)pet];
        public string Tame(Spirit pet)
        {
            if (!S.IsPlaying || (int)pet < 0 || (int)pet >= 6 || J.Has(pet)) return "Linh thú đã ở bên bạn.";
            bool visit = J.festival == Festival.Visitor && J.visitor == (int)pet;
            int amount = visit ? 0 : TameCost(pet);
            if (J.cores < amount) return "Thiếu yêu đan. Hãy trấn yêu hoặc chờ thần thú ghé thăm.";
            J.cores -= amount;
            J.tame |= 1 << (int)pet;
            return Name(pet) + " đã kết khế ước.";
        }

        public string Toggle(Spirit pet)
        {
            if (!S.IsPlaying || (int)pet < 0 || (int)pet >= 6 || !J.Has(pet)) return "Chưa thu phục linh thú.";
            int bit = 1 << (int)pet;
            if (J.With(pet))
            {
                J.party &= ~bit;
                if (J.party == 0) J.fusion = 0;
                return Name(pet) + " về nghỉ.";
            }
            if (Slots == 1) J.party = 0;
            if (Journey.Bits(J.party) >= Slots) return "Đủ số thú đồng hành. Hãy cho một thú nghỉ.";
            J.party |= bit;
            return Name(pet) + " đang đồng hành.";
        }

        public string Feed(Spirit pet)
        {
            if (!S.IsPlaying || (int)pet < 0 || (int)pet >= 6 || !J.Has(pet)) return "Chưa thu phục linh thú.";
            int i = (int)pet, before = Level(S, pet), food = Produce.Cheapest(S);
            if (before >= 9) return "Linh thú đã tiến hóa đến đỉnh.";
            if (J.nectar == 0 && food < 0) return "Cần một mật linh hoặc một dược liệu.";
            bool honey = J.nectar > 0;
            if (honey) J.nectar--;
            else Produce.Value(S, food, 1, true);
            int amount = (honey ? 12 : 5) * (J.Skill(PathKind.Beast, 1) ? 2 : 1);
            J.bond[i] = Math.Min(160, J.bond[i] + amount);
            J.fed++;
            return Name(pet) + (Level(S, pet) > before ? " tiến hóa lên cấp " + Level(S, pet) + "!" : "  ·  +" + amount + " thân mật.");
        }

        public static void Loot(FarmState s, Foe foe, ref Hit hit)
        {
            var j = s.journey;
            if (!j.With(Spirit.Fox)) return;
            int level = Level(s, Spirit.Fox);
            if (s.Chance(.01f * level + .015f * foe.rank))
            {
                hit.foxSeed = Herbs.Secret + s.Dice(12);
                Lineage.Discover(s, hit.foxSeed);
            }
            else if (s.Chance(.25f + .03f * level))
            {
                hit.foxSeed = s.Dice(Math.Min(Herbs.Classic, s.level + Herbs.Starters - 1));
                s.seeds[hit.foxSeed]++;
            }
        }

        public static int ForgeCost(int level) => 2 + level * 2;
        public string Forge(Relic relic)
        {
            int i = (int)relic;
            if (!S.IsPlaying || i < 0 || i >= 6 || J.forge[i] >= 5) return "Đã đạt cấp rèn tối đa.";
            int amount = ForgeCost(J.forge[i]);
            if (J.ore < amount) return "Thiếu tinh quặng. Săn thủ lĩnh hoặc nhặt thiên thạch.";
            J.ore -= amount;
            J.forge[i]++;
            if (J.forge[i] == 1 && Journey.Bits(J.equipped) < 3) J.equipped |= 1 << i;
            return "Đã rèn " + Relics[i] + " bậc " + J.forge[i] + ".";
        }

        public string Equip(Relic relic)
        {
            int i = (int)relic;
            if (!S.IsPlaying || i < 0 || i >= 6 || J.forge[i] == 0) return "Hãy rèn pháp bảo trước.";
            if (J.Gear(relic) == 0 && Journey.Bits(J.equipped) >= 3) return "Chỉ mang được ba món. Hãy tháo một món.";
            J.equipped ^= 1 << i;
            return (J.Gear(relic) > 0 ? "Đã mang " : "Đã tháo ") + Relics[i] + ".";
        }

        public void Tick(float seconds)
        {
            J.petWait = Math.Max(0, J.petWait - seconds);
            J.petGuard = Math.Max(0, J.petGuard - seconds);
            if (J.petWait > 0) return;
            bool active = false;
            if (J.With(Spirit.Dragon) && !J.Trial && Array.Exists(S.plots, p => p.Stage == Stage.Dry))
            {
                S.weather = (int)Weather.Rain;
                S.weatherLeft = Math.Max(12, Math.Min(S.weatherLeft, 24));
                active = true;
            }
            if (J.With(Spirit.Tortoise) && (S.HasFoes || J.Trial))
            {
                J.petGuard = 3 + Level(S, Spirit.Tortoise) * .5f;
                active = true;
            }
            if (active) J.petWait = J.path == PathKind.Beast && J.techniqueTime > 0 ? 4 : 14;
        }
    }
}
