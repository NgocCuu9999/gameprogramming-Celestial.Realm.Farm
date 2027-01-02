using System;

namespace CelestialFarm
{
    public enum Medicine { Gate, Healing, Insight, Might, Bloom, Renewal, Warding, Dew, Gale }

    // Finished medicine for those who do not want to brew. Everything has two prices, one in source stones and one in spirit crystals.
    public sealed class Pharmacy
    {
        public const int Count = 9;
        // Stones in spoils of an ordinary monster, so the prices grow with the income of the level.
        static readonly float[] Worth = { 24, 0, 8, 6, 8, 12, 6, 7, 7 };
        static readonly int[] Rarity = { 8, 1, 3, 2, 3, 4, 2, 3, 3 };
        readonly FarmState s;

        public Pharmacy(FarmState state) => s = state;

        public static float Unit(int level) => (3 + .8f * level) * (1 + level / 60f);
        public static int Round(float price) => Math.Max(10, (int)Math.Round(price / 10) * 10);

        static bool Basic(Medicine m) => m >= Medicine.Healing && m <= Medicine.Bloom;
        static Brew AsBrew(Medicine m) => m == Medicine.Healing ? Brew.Healing : (Brew)(m - Medicine.Insight);
        static Formula AsFormula(Medicine m) => m == Medicine.Gate ? Formula.Ascent : (Formula)(m - Medicine.Renewal + 1);
        // What comes out of the two furnaces.
        public static Medicine Made(Brew brew) => brew == Brew.Healing ? Medicine.Healing : Medicine.Insight + (int)brew;
        public static Medicine Made(Formula recipe) => recipe == Formula.Ascent ? Medicine.Gate : Medicine.Renewal + ((int)recipe - 1);

        public string Name(Medicine m) => Basic(m) ? Furnace.Name(AsBrew(m)) : Alchemy.Name(s, AsFormula(m));
        public string Note(Medicine m)
        {
            int gate = Ascension.Gate(s.level);
            if (m == Medicine.Gate) return gate < 0 ? "Đã qua cửa cuối cùng" : "Độ kiếp vào " + Cultivator.Realm((gate + 1) * Cultivator.RealmLevels + 1);
            return Basic(m) ? Furnace.Note(AsBrew(m)) : Alchemy.Effects[(int)AsFormula(m)].TrimEnd('.');
        }

        public int Stones(Medicine m) => m == Medicine.Healing ? Furnace.PillsPerBatch * s.PillPrice : Round(Worth[(int)m] * Unit(s.level));
        public int Crystals(Medicine m) => Rarity[(int)m] + (m == Medicine.Gate ? 2 * Math.Max(0, Ascension.Gate(s.level)) : 0);
        public bool OnSale(Medicine m) => m != Medicine.Gate || Ascension.Gate(s.level) >= 0;
        public bool Affordable(Medicine m, bool crystals) => OnSale(m) && (crystals ? s.journey.crystals >= Crystals(m) : s.stones >= Stones(m));

        public Outcome Buy(Medicine m, bool crystals)
        {
            if (!s.IsPlaying || m < Medicine.Gate || m > Medicine.Gale || !OnSale(m)) return Outcome.None;
            if (!Affordable(m, crystals)) return crystals ? Outcome.NoCrystal : Outcome.NoMoney;
            if (crystals) s.journey.crystals -= Crystals(m);
            else s.stones -= Stones(m);
            if (Basic(m)) Furnace.Grant(s, AsBrew(m));
            else Alchemy.Grant(s, AsFormula(m), 1);
            return Outcome.Buy;
        }
    }
}
