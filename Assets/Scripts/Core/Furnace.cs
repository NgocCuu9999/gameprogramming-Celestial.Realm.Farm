using System;

namespace CelestialFarm
{
    public enum Brew { Insight, Might, Bloom, Healing }

    // Harvested herbs become medicine. A recipe asks for a number of herbs of at least one rank and takes the cheapest.
    public sealed class Furnace
    {
        public const int Duration = 180, PillsPerBatch = 3;
        static readonly string[] Names = { "Tụ Linh Đan", "Thần Lực Đan", "Sinh Cơ Dịch", "Hồi Nguyên Đan" };
        static readonly string[] Notes =
        {
            "Tu vi nhận được tăng 50% trong 3 phút", "Công kích tăng 30% trong 3 phút", "Cây lớn nhanh gấp rưỡi trong 3 phút",
            "Thêm 3 viên đan hồi phục"
        };
        static readonly int[] Amounts = { 4, 3, 2, 3 };
        static readonly Rank[] Ranks = { Rank.Common, Rank.Common, Rank.Spirit, Rank.Common };
        readonly FarmState s;

        public Furnace(FarmState state) => s = state;

        public static string Name(Brew brew) => Names[(int)brew];
        public static string Note(Brew brew) => Notes[(int)brew];
        public static int Amount(Brew brew) => Amounts[(int)brew];
        public static Rank Needs(Brew brew) => Ranks[(int)brew];

        public int Available(Brew brew)
        {
            int n = 0;
            for (int i = 0; i < s.stock.Length; i++)
                if (Herbs.All[i].Rank >= Needs(brew)) n += s.stock[i];
            return n;
        }

        public Outcome Make(Brew brew)
        {
            if (!s.IsPlaying) return Outcome.None;
            if (s.journey.furnaceDown) return Outcome.Broken;
            if (Available(brew) < Amount(brew)) return Outcome.NoItems;
            for (int left = Amount(brew); left > 0; left--) Produce.Value(s, Cheapest(brew), 1, true);
            Grant(s, brew);
            return Outcome.Brew;
        }

        public static void Grant(FarmState s, Brew brew)
        {
            if (brew == Brew.Healing) s.pills += PillsPerBatch;
            else s.buffs[(int)brew] = Duration;
        }

        int Cheapest(Brew brew)
        {
            int best = -1;
            for (int i = 0; i < s.stock.Length; i++)
                if (s.stock[i] > 0 && Herbs.All[i].Rank >= Needs(brew) && (best < 0 || Herbs.All[i].Price < Herbs.All[best].Price)) best = i;
            return best;
        }

        public void Tick(float seconds)
        {
            for (int i = 0; i < s.buffs.Length; i++) s.buffs[i] = Math.Max(0, s.buffs[i] - seconds);
        }
    }
}
