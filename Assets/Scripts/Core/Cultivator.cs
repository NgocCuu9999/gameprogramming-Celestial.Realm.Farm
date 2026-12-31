using System;

namespace CelestialFarm
{
    public enum Trait { Body, Power, Guard, Agility, Insight, Root }

    // Levels, attributes and everything that follows from them.
    public sealed class Cultivator
    {
        public const int MaxLevel = Herbs.Count - Herbs.Starters + 1, StartHealth = 550, PointsPerLevel = 3, TraitLimit = 100;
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
        public event Action<int> LevelGained;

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
        public static string Realm(int level) => level >= MaxLevel ? "Tiên Đế" : Realms[(level - 1) / 20];
        public static string Title(int level) => level >= MaxLevel ? "Tiên Đế" : Realm(level) + " tầng " + ((level - 1) % 20 + 1);

        int T(Trait trait) => s.traits[(int)trait];
        public int MaxHealth => StartHealth + 12 * (s.level - 1) + 24 * T(Trait.Body);
        public int Attack => (int)((45 + 3 * (s.level - 1) + 5 * T(Trait.Power)) * (s.buffs[(int)Brew.Might] > 0 ? 1.3f : 1));
        public int Defence => 10 + (s.level - 1) + 3 * T(Trait.Guard);
        public float Speed => 4.8f + .016f * T(Trait.Agility);
        public float Dodge => .02f + .0033f * T(Trait.Agility);
        public float Critical => .05f + .004f * T(Trait.Agility);
        public float StrikeDelay => 1.1f * (1 - .0045f * T(Trait.Agility));
        public float ExperienceFactor => (1 + .015f * T(Trait.Insight)) * (s.buffs[(int)Brew.Insight] > 0 ? 1.5f : 1);
        public float CooldownFactor => 1 + .006f * T(Trait.Insight);
        public float GrowthFactor => 1 + .01f * T(Trait.Root);
        public float DoubleHarvest => .005f * T(Trait.Root);
        public float Recovery => MaxHealth * (.0025f + .00006f * T(Trait.Body));
        public int SpentPoints { get { int n = 0; foreach (int t in s.traits) n += t; return n; } }
        public int ResetPrice => 50 * s.level;
        public bool AtPeak => s.level >= MaxLevel;
        public float Progress => AtPeak ? 1 : (float)s.exp / Need(s.level);

        public int Gain(int experience, float factor = 1)
        {
            int amount = Math.Max(1, (int)Math.Round(experience * ExperienceFactor * factor));
            if (AtPeak) return amount;
            s.exp += amount;
            while (!AtPeak && s.exp >= Need(s.level))
            {
                s.exp -= Need(s.level);
                s.level++;
                s.traitPoints += PointsPerLevel;
                s.AddScore(LevelBonus(s.level));
                int herb = Herbs.OpenedAt(s.level);
                if (herb >= 0) s.seeds[herb] += 2;
                s.health = MaxHealth;
                LevelGained?.Invoke(s.level);
            }
            if (AtPeak) s.exp = 0;
            return amount;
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
