namespace CelestialFarm
{
    // Where the 30 plots lie on the soil grid: one square bed at first, then seven rows of three.
    public static class Beds
    {
        public const int Starting = 9, PerBed = 3, Expansions = 7, Count = Starting + PerBed * Expansions;
        static readonly int[] Prices = { 60, 90, 250, 600, 1500, 4000, 10000 };
        static readonly string[] Names = { "Nam Uyển", "Trung Uyển", "Hạ Uyển", "Liên Uyển", "Đông Uyển", "Trúc Uyển", "Đan Uyển" };
        // First cell and direction of every extra bed.
        static readonly int[,] Rows = { { -5, -3, 1, 0 }, { -1, 1, 0, -1 }, { -1, -3, 1, 0 }, { 3, -3, 1, 0 }, { 6, 1, 0, -1 }, { -7, 1, 0, -1 }, { 4, 1, 0, -1 } };

        public static int Price(int expansion) => expansion < Expansions ? Prices[expansion] : 0;
        public static string Name(int expansion) => Names[expansion];
        // 0 for the first bed, 1 to 7 for the rows that are bought.
        public static int Of(int plot) => plot < Starting ? 0 : (plot - Starting) / PerBed + 1;
        public static int X(int plot) => plot < Starting ? plot % 3 - 5 : Rows[Of(plot) - 1, 0] + (plot - Starting) % PerBed * Rows[Of(plot) - 1, 2];
        public static int Y(int plot) => plot < Starting ? 1 - plot / 3 : Rows[Of(plot) - 1, 1] + (plot - Starting) % PerBed * Rows[Of(plot) - 1, 3];

        public static int At(int x, int y)
        {
            for (int i = 0; i < Count; i++)
                if (X(i) == x && Y(i) == y) return i;
            return -1;
        }
    }
}
