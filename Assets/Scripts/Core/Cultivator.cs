using System;

namespace CelestialFarm
{
    public enum Trait { Body, Power, Guard, Agility, Insight, Root }

    // Levels, attributes and everything that follows from them.
    public sealed class Cultivator
    {
        public const int MaxLevel = Herbs.Classic - Herbs.Starters + 1, StartHealth = 550, PointsPerLevel = 3, TraitLimit = 100;
        public const int RealmLevels = 20, Layers = 9, DeepestFall = 5;
        static readonly string[] Realms =
        {
            "Luyện Khí", "Trúc Cơ", "Kim Đan", "Nguyên Anh", "Hóa Thần", "Luyện Hư", "Hợp Thể", "Đại Thừa", "Độ Kiếp", "Chân Tiên"
        };
        static readonly string[] Names = { "Căn Cốt", "Linh Lực", "Hộ Thể", "Thân Pháp", "Ngộ Tính", "Linh Căn" };
        static readonly string[] Notes =
        {
            "+24 sinh lực, hồi phục nhanh hơn", "+5 công kích", "+3 phòng ngự", "Đi nhanh, ra đòn nhanh, né và chí mạng",
            "+1,5% tu vi, kỹ năng hồi nhanh hơn", "Cây lớn nhanh 1%, thêm 0,5% hái đôi"
        };
        readonly FarmState s;
        // The level, and whether it was reached for the first time. Levels lost in a fight come back without new gifts.
        public event Action<int, bool> LevelGained;

        public Cultivator(FarmState state) => s = state;

        public static string Name(Trait trait) => Names[(int)trait];
        public static string Note(Trait trait) => Notes[(int)trait];
        // The first two steps keep the old thresholds of 30 and 100. The fourth power takes over past level 60,
        // where attributes multiply the harvest and herbs that need days pay for whole levels.
        public static int Need(int level)
        {
            int n = level - 1;
            return 30 + 40 * n + 6 * n * (n - 1) / 10 + n * n * n * n / 3200;
        }

        public static int LevelBonus(int level) => 40 + 10 * level;
        public static string Realm(int level) => level >= MaxLevel ? "Tiên Đế" : Realms[(level - 1) / RealmLevels];
        // Two levels make a layer and the ninth layer has three. The last level of a realm is its completion, in front of the gate.
        public static bool Complete(int level) => level < MaxLevel && level % RealmLevels == 0;
        public static int Layer(int level) => Math.Min(Layers, (level - 1) % RealmLevels / 2 + 1);
        public static string Title(int level) => level >= MaxLevel ? "Tiên Đế" :
            Realm(level) + (Complete(level) ? " viên mãn" : " tầng " + Layer(level));
        // Counts the small realms behind a level: nine layers and the completion of every realm.
        public static int Step(int level) => (level - 1) / RealmLevels * (Layers + 1) + (Complete(level) ? Layers : Layer(level) - 1);

        // What a death costs: one level in the first realm and one more in every realm above it, but never more than five small realms.
        public static int Toll(int level)
        {
            int lost = Math.Min(level - 1, 1 + (level - 1) / RealmLevels);
            while (Step(level) - Step(level - lost) > DeepestFall) lost--;
            return lost;
        }

        int T(Trait trait) => s.traits[(int)trait];
        public int MaxHealth => StartHealth + 12 * (s.level - 1) + 24 * T(Trait.Body);
        Journey J => s.journey;
        public int Attack => (int)((45 + 3 * (s.level - 1) + 5 * T(Trait.Power)) * (s.buffs[(int)Brew.Might] > 0 ? 1.3f : 1) *
            (1 + .08f * J.Gear(Relic.Sword) + (J.Skill(PathKind.Sword, 0) ? .18f : 0) +
             (J.fusion > 0 ? .45f : 0) + (J.path == PathKind.Sword && J.techniqueTime > 0 ? .6f : 0)));
        public int Defence => 10 + (s.level - 1) + 3 * T(Trait.Guard) + J.Gear(Relic.Robe) * (6 + s.level / 3);
        public float Speed => (4.8f + .016f * T(Trait.Agility)) * (J.mounted && s.level >= 21 ? 1.52f : 1) * (J.snare > 0 ? .55f : 1);
        public float Dodge => .02f + .0033f * T(Trait.Agility);
        public float Critical => .05f + .004f * T(Trait.Agility) + (J.Skill(PathKind.Sword, 1) ? .22f : 0);
        public float StrikeDelay => 1.1f * (1 - .0045f * T(Trait.Agility)) * (J.Skill(PathKind.Sword, 2) ? .8f : 1);
        public float ExperienceFactor => (1 + .015f * T(Trait.Insight)) * (s.buffs[(int)Brew.Insight] > 0 ? 1.5f : 1) *
            (J.focus > 0 ? 1.3f : 1) * (Arrays.Has(s, Formation.Insight) ? 1 + .25f * Arrays.Strength(s) : 1);
        public float CooldownFactor => 1 + .006f * T(Trait.Insight) + J.Gear(Relic.Bell) * .07f;
        public float GrowthFactor => 1 + .01f * T(Trait.Root) + (J.Skill(PathKind.Wood, 0) ? .25f : 0) + .08f * J.Gear(Relic.Fan);
        public float DoubleHarvest => .005f * T(Trait.Root) + (J.Skill(PathKind.Wood, 1) ? .18f : 0);
        public float Recovery => MaxHealth * (.0025f + .00006f * T(Trait.Body));
        public int SpentPoints { get { int n = 0; foreach (int t in s.traits) n += t; return n; } }
        public int ResetPrice => 50 * s.level;
        public bool AtPeak => s.level >= MaxLevel;
        public static bool AtGate(FarmState state) => state.level > 0 && Complete(state.level) && state.exp == Need(state.level);
        public bool Waiting => AtGate(s);
        public float Progress => AtPeak ? 1 : (float)s.exp / Need(s.level);

        public int Gain(int experience, float factor = 1)
        {
            int amount = Math.Max(1, (int)Math.Round(experience * ExperienceFactor * factor));
            if (AtPeak) return amount;
            Award(amount, false);
            return amount;
        }

        // Used only for conversion of version 1 gardens. An existing realm is never taken away.
        internal void RestoreExperience(int amount) => Award(amount, true);

        internal void Breakthrough()
        {
            if (!Waiting) return;
            int extra = J.gateReserve;
            J.gateReserve = 0;
            s.exp = 0;
            Advance();
            Award(extra, false);
        }

        void Award(int amount, bool migration)
        {
            long pool = (long)s.exp + amount;
            while (!AtPeak && pool >= Need(s.level))
            {
                pool -= Need(s.level);
                if (!migration && Complete(s.level))
                {
                    s.exp = Need(s.level);
                    J.gateReserve = (int)Math.Min(s.exp * 2L, J.gateReserve + pool);
                    return;
                }
                Advance();
            }
            s.exp = AtPeak ? 0 : (int)pool;
        }

        void Advance()
        {
            s.level++;
            bool first = s.level > s.peak;
            if (first) Reward();
            s.health = MaxHealth;
            LevelGained?.Invoke(s.level, first);
        }

        void Reward()
        {
            s.traitPoints += PointsPerLevel;
            s.AddScore(LevelBonus(s.level));
            int herb = Herbs.OpenedAt(s.level);
            if (herb >= 0) s.seeds[herb] += 2;
            for (int i = 0; i < Herbs.Extra; i++)
                if (Herbs.BonusLevels[i] == s.level) s.seeds[Herbs.Classic + i] += 2;
        }

        // Killed by a monster. The level drops, back through a gate as well, and the bar stays as full as it was.
        // Attribute points, seeds and known herbs were earned for good, so they stay.
        internal int Fall()
        {
            int lost = Toll(s.level);
            if (lost == 0) return 0;
            float filled = AtPeak ? 0 : Math.Min(.99f, Progress);
            s.peak = s.Peak;
            s.level -= lost;
            s.exp = (int)(Need(s.level) * filled);
            J.gateReserve = 0;
            if (s.level < Ascension.Required(Rite.Flight)) J.mounted = false;
            return lost;
        }

        public Outcome Raise(Trait trait, int amount = 1)
        {
            int i = (int)trait;
            amount = Math.Min(amount, Math.Min(s.traitPoints, TraitLimit - s.traits[i]));
            if (!s.IsPlaying || amount <= 0) return s.traits[i] >= TraitLimit ? Outcome.FullTrait : Outcome.NoPoints;
            int before = MaxHealth;
            s.traits[i] += amount;
            s.traitPoints -= amount;
            s.health += MaxHealth - before;
            return Outcome.Raise;
        }

        public Outcome Forget()
        {
            if (!s.IsPlaying || SpentPoints == 0) return Outcome.None;
            if (s.stones < ResetPrice) return Outcome.NoMoney;
            s.stones -= ResetPrice;
            s.traitPoints += SpentPoints;
            Array.Clear(s.traits, 0, s.traits.Length);
            s.health = Math.Min(s.health, MaxHealth);
            return Outcome.Forget;
        }

        public void Heal(float amount)
        {
            s.healing += amount;
            int whole = (int)s.healing;
            s.healing -= whole;
            s.health = Math.Min(MaxHealth, s.health + whole);
            if (s.health == MaxHealth) s.healing = 0;
        }
    }
}
