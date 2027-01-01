using System;

namespace CelestialFarm
{
    // Three horizontal and three vertical lines in the first garden, then one per new bed.
    public static class Arrays
    {
        public const int Lines = 6 + Beds.Expansions;
        public static readonly string[] Names = { "Liệt Hỏa", "Thủy Linh", "Sinh Mệnh", "Thiên Lôi", "Tụ Linh", "Hộ Sơn" };
        public static readonly string[] Notes = {
            "Nổ lửa quanh tâm trận khi kích hoạt.", "Tự tưới mọi luống đang khô.", "Hồi máu trong vòng 4 bước.",
            "Gọi sét đánh toàn vườn khi kích hoạt.", "Tăng 25% tu vi từ cây và quái.", "Giảm 20% sát thương, kể cả lôi kiếp. Cây không bị hút linh khí, đại yêu phá ít đi một ô."
        };
        static readonly int[] Edge = { 1, 2, 0, 1, 2, 0 }, Core = { 2, 0, 2, 0, 1, 1 };
        public static int Seed(int type, int position) => position == 1 ? Core[type] : Edge[type];

        public static int At(int line, int offset)
        {
            if (line < 3) return line * 3 + offset;
            if (line < 6) return line - 3 + offset * 3;
            return Beds.Starting + (line - 6) * 3 + offset;
        }

        public static string Label(int line) => line < 3 ? "Hàng " + (line + 1) : line < 6 ? "Cột " + (line - 2) : Beds.Name(line - 6);
        public static float X(int plot) => Beds.X(plot) * 1.6f;
        public static float Y(int plot) => Beds.Y(plot) * 1.32f;

        public static int Pattern(FarmState s, int line)
        {
            if (line < 0 || line >= 6 + s.expansions) return -1;
            var a = s.plots[At(line, 0)];
            var b = s.plots[At(line, 1)];
            var c = s.plots[At(line, 2)];
            if (!a.watered || !b.watered || !c.watered || a.kind != c.kind || a.kind == b.kind) return -1;
            for (int k = 0; k < Names.Length; k++)
                if (a.kind == Edge[k] && b.kind == Core[k]) return k;
            return -1;
        }

        public static int Active(FarmState s)
        {
            int mask = 0;
            for (int i = 0; i < 6 + s.expansions; i++)
            {
                int k = Pattern(s, i);
                if (k >= 0) mask |= 1 << k;
            }
            return mask;
        }

        public static bool Has(FarmState s, Formation k) => (Active(s) & (1 << (int)k)) != 0;
        public static float Strength(FarmState s) => 1 + .08f * s.journey.Gear(Relic.Seal) +
            (s.journey.Skill(PathKind.Array, 0) ? .35f : 0) + (s.journey.path == PathKind.Array && s.journey.techniqueTime > 0 ? .5f : 0);
        public static float Shield(FarmState s) => Has(s, Formation.Shield) ? Math.Min(.55f, .2f * Strength(s) + (s.journey.Skill(PathKind.Array, 2) ? .12f : 0)) : 0;

        public static void Sync(FarmState s)
        {
            for (int line = 0; line < 6 + s.expansions; line++)
            {
                int k = Pattern(s, line);
                if (k < 0) { s.journey.protectedRows &= ~(1 << line); continue; }
                s.journey.learnedArrays |= 1 << k;
                for (int n = 0; n < 3; n++) s.plots[At(line, n)].signs |= Lineage.ArrayMark;
            }
        }

        public static bool Protect(FarmState s, int line)
        {
            if (!s.IsPlaying || Pattern(s, line) < 0) return false;
            s.journey.protectedRows ^= 1 << line;
            return true;
        }

        public static bool Reserved(FarmState s, int index)
        {
            if (s.journey.protectedRows == 0) return false;
            for (int line = 0; line < 6 + s.expansions; line++)
            {
                if ((s.journey.protectedRows & (1 << line)) == 0 || Pattern(s, line) < 0) continue;
                for (int n = 0; n < 3; n++) if (At(line, n) == index) return true;
            }
            return false;
        }

        public static bool NearLife(FarmState s)
        {
            for (int i = 0; i < 6 + s.expansions; i++)
            {
                if (Pattern(s, i) != (int)Formation.Life) continue;
                int at = At(i, 1);
                float dx = X(at) - s.playerX, dy = Y(at) - s.playerY;
                if (dx * dx + dy * dy <= 16) return true;
            }
            return false;
        }

        // Sow only missing plants of a chosen line. Validate the entire cost before using a single seed.
        public static string Inscribe(FarmState s, int line, int type)
        {
            if (!s.IsPlaying || type < 0 || type >= Names.Length || line < 0 || line >= 6 + s.expansions) return "Chưa mở luống này.";
            int[] need = new int[3];
            for (int n = 0; n < 3; n++)
            {
                int kind = Seed(type, n);
                var plot = s.plots[At(line, n)];
                if (plot.broken) return "Chưa thể gieo. Có ô đất vỡ trong hàng này, hãy sửa trước.";
                if (plot.kind < 0) need[kind]++;
                else if (plot.kind != kind) return "Vướng cây khác. Hãy hái hoặc chọn hàng khác.";
            }
            for (int k = 0; k < 3; k++)
                if (need[k] > s.seeds[k]) return "Thiếu " + (need[k] - s.seeds[k]) + " hạt " + Herbs.All[k].Name + ".";
            for (int n = 0; n < 3; n++)
            {
                var plot = s.plots[At(line, n)];
                if (plot.kind >= 0) continue;
                int kind = Seed(type, n);
                s.seeds[kind]--;
                plot.Plant(kind);
            }
            return Pattern(s, line) >= 0 ? "Trận đã sáng. Có thể khóa hàng để giữ khi thu bằng Q." : "Đã gieo. Hãy tưới đủ ba ô để nối trận.";
        }
    }
}
