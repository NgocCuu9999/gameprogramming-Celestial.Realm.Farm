using System;

namespace CelestialFarm
{
    // A plot remembers exposures until it is picked, even when its neighbour ripens earlier.
    public sealed class Lineage
    {
        public const int LightningMark = 2, DemonMark = 8, ArrayMark = 16;
        public static readonly string[] Groups = { "Sơn trà", "Linh quả", "Thủy sinh", "Dị chủng" };
        public static readonly string[] Clues = {
            "Nấm đỏ kề bên một đóa sen xanh. Khi cả hai cùng đẫm nước, chúng có thể để lại hạt lạ.",
            "Đợi cơn giông. Vệt sét có thể gieo mầm vào một luống đã tưới.",
            "Đêm thứ hai của mỗi mùa, trăng tròn soi xuống những chiếc lá còn ướt.",
            "Đất quanh nơi yêu quái ngã xuống có thể giữ lại một phần yêu khí.",
            "Ba cây cùng sáng. Dòng linh khí chảy qua sẽ để lại dấu trên lá.",
            "Giữa luống trà, thử trồng xen một cây cho trái ngọt.",
            "Hạt gạo và lá nổi trên mặt nước từng mọc cạnh nhau.",
            "Lá ưa đông lưu giữ hơi lạnh khi tuyết đầu mùa rơi xuống.",
            "Một mầm cây ưa hạ cần hơi nóng của ngày nắng gắt.",
            "Vào kỳ trăng đỏ, đừng vội hái hết những cây đã tưới.",
            "Một linh thú bé xíu mang phấn hoa bay ngang luống thủy sinh.",
            "Hãy để hai giống cây bí ẩn khác nhau bén rễ cạnh nhau."
        };
        public static readonly string[] Hints = {
            "Tưới Hỏa Linh Chi cạnh Bích Tâm Liên.", "Để một cây được sét giông chạm tới.",
            "Đón trăng tròn vào đêm thứ hai mỗi mùa.", "Hạ yêu quái gần luống đã tưới.",
            "Dưỡng cây trong một trận pháp.", "Cho sơn trà mọc cạnh một linh quả.",
            "Tưới Linh Mễ cạnh một cây thủy sinh.", "Ươm cây mùa đông trong tuyết.",
            "Hong cây mùa hạ dưới nắng gắt.", "Giữ một cây qua lúc Huyết Nguyệt.",
            "Để Linh Phong thụ phấn cho thủy sinh.", "Trồng hai dị chủng khác nhau cạnh nhau."
        };
        public static string Group(int kind) => kind < Herbs.Classic ? "Dược thảo" :
            Groups[Math.Min(3, (kind - Herbs.Classic) / 4)];
        public static bool Tea(int k) => k >= Herbs.Classic && k < Herbs.Classic + 4;
        public static bool Fruit(int k) => k >= Herbs.Classic + 4 && k < Herbs.Classic + 8;
        public static bool Water(int k) => k >= Herbs.Classic + 8 && k < Herbs.Secret;

        readonly FarmState s;
        readonly Almanac sky;
        public int LastFind { get; private set; } = -1;
        public int LastGrade { get; private set; }
        public Lineage(FarmState state, Almanac almanac) { s = state; sky = almanac; }
        public void Begin() { LastFind = -1; LastGrade = 0; }

        public void Observe()
        {
            Arrays.Sync(s);
            bool full = sky.Night && sky.DayOfSeason == 2;
            bool bee = s.journey.With(Spirit.Bee);
            for (int i = 0; i < s.OpenPlots; i++)
            {
                var p = s.plots[i];
                if (p.kind < 0 || !p.watered) continue;
                if (full) p.signs |= 4;
                if (sky.Weather == Weather.Snow && Herbs.All[p.kind].Season == Season.Winter) p.signs |= 128;
                if (sky.Weather == Weather.Heat && Herbs.All[p.kind].Season == Season.Summer) p.signs |= 256;
                if (s.journey.festival == Festival.BloodMoon) p.signs |= 512;
                if (bee && Water(p.kind)) p.signs |= 1024;
                Link(p, Beds.At(Beds.X(i) + 1, Beds.Y(i)));
                Link(p, Beds.At(Beds.X(i), Beds.Y(i) + 1));
            }
        }

        void Link(Plot p, int index)
        {
            if (index < 0) return;
            var q = s.plots[index];
            int a = p.kind, b = q.kind;
            if (!q.watered || a == b || b < 0) return;
            int flag = (a == 1 && b == 2) || (a == 2 && b == 1) ? 1 :
                (Tea(a) && Fruit(b)) || (Tea(b) && Fruit(a)) ? 32 :
                (Water(a) && b == 3) || (Water(b) && a == 3) ? 64 :
                a >= Herbs.Secret && b >= Herbs.Secret ? 2048 : 0;
            p.signs |= flag;
            q.signs |= flag;
        }

        public static int StrikePlant(FarmState s, int mark, float x, float y, float radius)
        {
            int nearest = -1;
            float best = radius * radius;
            for (int i = 0; i < s.OpenPlots; i++)
            {
                var p = s.plots[i];
                if (!p.watered || p.kind < 0 || (p.signs & mark) != 0) continue;
                float dx = x - Arrays.X(i), dy = y - Arrays.Y(i), d = dx * dx + dy * dy;
                if (d > best) continue;
                best = d;
                nearest = i;
            }
            if (nearest >= 0) s.plots[nearest].signs |= mark;
            return nearest;
        }

        public static bool Discover(FarmState s, int kind)
        {
            if (kind < Herbs.Secret || kind >= Herbs.Count) return false;
            bool first = !s.journey.Discovered(kind);
            s.journey.discoveries |= 1 << (kind - Herbs.Secret);
            s.seeds[kind] += first ? 2 : 1;
            s.journey.found++;
            return first;
        }

        public int Gather(Plot plot, int amount)
        {
            int k = plot.kind;
            var j = s.journey;
            int signs = plot.signs;
            float chance = .14f + (j.With(Spirit.Bee) ? .18f + Companions.Level(s, Spirit.Bee) * .01f : 0) +
                (j.Skill(PathKind.Wood, 2) ? .25f : 0) + (j.festival == Festival.Bloom ? .25f : 0);
            if (signs != 0)
            {
                int eligible = signs & ~j.discoveries;
                if (eligible != 0 || s.Chance(chance))
                {
                    // Prefer an undiscovered recipe, rare exposures before common ones.
                    int candidates = eligible != 0 ? eligible : signs;
                    int at = 0;
                    for (int i = 0; i < Hints.Length; i++)
                        if ((candidates & (1 << i)) != 0) { at = i; if (i != 4) break; }
                    int kind = Herbs.Secret + at;
                    if (Discover(s, kind) || LastFind < 0) LastFind = kind;
                    j.mutations++;
                }
            }
            int fortune = (signs != 0 ? 12 : 0) + (j.festival == Festival.Bloom ? 20 : 0) +
                (j.tea > 0 ? 18 : 0) + (Herbs.All[k].Season == sky.Season ? 6 : 0) +
                (j.With(Spirit.Bee) ? 8 : 0) + (k >= Herbs.Secret ? 12 : 0);
            int roll = s.level == 1 && signs == 0 ? 0 : s.Dice(100) + fortune;
            int grade = roll >= 112 ? 3 : roll >= 91 ? 2 : roll >= 63 ? 1 : 0;
            LastGrade = Math.Max(LastGrade, grade);
            Produce.Add(s, k, amount, grade);
            if (Tea(k)) j.tea = Math.Max(j.tea, 90);
            if (Fruit(k)) j.nectar += amount;
            if (Water(k)) j.focus = Math.Max(j.focus, 60);
            return grade;
        }
    }
}
