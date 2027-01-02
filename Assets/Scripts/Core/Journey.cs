using System;

namespace CelestialFarm
{
    public enum PathKind { None, Sword, Elixir, Wood, Array }
    public enum Relic { Sword, Robe, Seal, Bell, Fan, Mirror }
    public enum Festival { None, BloodMoon, Meteor, Trader, Bloom, Contest, Invasion }
    public enum Formation { Fire, Rain, Life, Thunder, Insight, Shield }
    public enum Job { Rest, Garden, Alchemy, Guard }
    public enum Rite { Flight, Blades, Clone, Sky, Field, Union, Revive, Storm, Time, Sect }

    // Save only values. Open windows, particle effects and in-flight projectiles never own rewards.
    [Serializable]
    public sealed class Journey
    {
        public int discoveries, found, qualityBest, gradeHarvests;
        // stock[] includes every quality. Only the three better grades need extra storage.
        public int[] grades = new int[3 * Herbs.Count];
        public int protectedRows, learnedArrays;
        public float assistWait, arrayWait, arrayPower;
        // "keys" was the only kind of gate pill up to version 3. Now every gate has its own.
        public int cores, ore, keys, changes, incense, crystals;
        public int[] gatePills = new int[Ascension.Gates];
        public int[] mastery = new int[Alchemy.Count];
        public int mixed, perfect, failed, pillsMade;
        // "within" means beyond the gate, on the ground of the tribulation altar. A trial only runs there.
        public bool within;
        public int gateReserve, trialRound;
        public float trialTimer, guard, guardWait;
        // The bolt of this round has struck, and the one pill that fits between two bolts is gone.
        public bool trialHit, dosed;
        public int blocked, breakthroughs;
        public PathKind path;
        public int skills;
        public float techniqueWait, techniqueTime;
        public bool mounted;
        public float timeWait, blades, copy, fusion, haste, resurrection, weatherWait, stormWait;
        public Plot pocket = new Plot();
        public int lastSeed = -1, lastPlot = -1, lastSigns;
        public double lastAge;
        public float unionWait, cloneWait;
        public int[] forge = new int[6];
        public int equipped, enchanted;
        public int chapter, achievements, bosses, bossKills, contests, peaceful, killsInEvent;
        public int[] disciples = new int[3];
        public bool founded;
        public int students, sowKind;
        public float chores;
        public int rareItem, stockFlags, mutations, eventsSeen, seasonChallenge = -1;
        public Festival festival;
        public float eventIn = 65, eventLeft, snare, spectral, tea, focus, bladesWait;
        public int eventBag, eventCycle, contestBest;
        public RaidPhase raid;
        public float raidLeft, raidIn = Raid.FirstWait;
        public int raids, raidWins;
        public bool furnaceDown;
        // Who struck the last blow, as an index of the monsters, and whether the order was already settled then.
        public int slayer = -1;
        public bool leisure;
        public bool Trial => trialRound > 0;
        public bool Skill(PathKind kind, int index) => path == kind && (skills & (1 << index)) != 0;
        public bool Marked(int item) => (enchanted & (1 << item)) != 0;
        public int Gear(Relic item) => (equipped & (1 << (int)item)) != 0 ? forge[(int)item] + (Marked((int)item) ? 1 : 0) : 0;
        public int Workers(Job duty) => (disciples[0] == (int)duty ? 1 : 0) + (disciples[1] == (int)duty ? 1 : 0) + (disciples[2] == (int)duty ? 1 : 0);
        public bool Discovered(int kind) => kind >= Herbs.Secret && kind < Herbs.Count && (discoveries & (1 << (kind - Herbs.Secret))) != 0;
        public static int Bits(int n)
        {
            int total = 0;
            for (int v = n; v > 0; v &= v - 1) total++;
            return total;
        }

        // Version 3 had one pill for all gates and no great demons. The old pills open the gate ahead.
        internal void Renew(int level)
        {
            gatePills = new int[Ascension.Gates];
            gatePills[Math.Min(Ascension.Gates - 1, Math.Max(0, level - 1) / Cultivator.RealmLevels)] = keys;
            keys = crystals = raids = raidWins = 0;
            raid = RaidPhase.None;
            raidLeft = 0;
            raidIn = Raid.FirstWait;
            furnaceDown = leisure = false;
            slayer = -1;
        }

        // Up to version 4 spirit beasts lived in the valley: one path, one pill, one event and two awards belonged to them.
        // Lightning fell in the garden in those days, so a trial that was running is called off and its pill comes back.
        internal bool Settle(FarmState s)
        {
            const int tamer = 5, visitor = 5, treat = 2, awards = 3 << 6;
            var known = mastery;
            if (known?.Length != Alchemy.Count + 1) return false;
            mastery = new int[Alchemy.Count];
            for (int i = 0; i < mastery.Length; i++) mastery[i] = known[i < treat ? i : i + 1];
            if ((int)path == tamer)
            {
                path = PathKind.None;
                skills = 0;
                techniqueTime = 0;
            }
            if ((int)festival == visitor)
            {
                festival = Festival.None;
                eventLeft = 0;
            }
            else if ((int)festival > visitor) festival--;
            eventBag = Without(eventBag, visitor - 1);
            eventsSeen = Without(eventsSeen, visitor - 1);
            achievements &= ~awards;
            if (!Trial) return true;
            trialRound = 0;
            trialTimer = 0;
            trialHit = false;
            Ascension.Grant(s);
            return true;
        }

        // Takes one bit out of a mask and lets the higher ones move up.
        static int Without(int mask, int bit)
        {
            int low = (1 << bit) - 1;
            return (mask & low) | ((mask >> 1) & ~low);
        }

        static bool Counts(int[] a, int size, int max) => a != null && a.Length == size && Array.TrueForAll(a, n => n >= 0 && n <= max);
        static bool Time(float t, float limit = 7200) => t >= 0 && t <= limit;

        public bool Valid(FarmState s)
        {
            if (!Counts(grades, Herbs.Count * 3, 10000000) || !Counts(mastery, Alchemy.Count, int.MaxValue) ||
                !Counts(gatePills, Ascension.Gates, int.MaxValue) || crystals < 0 || raids < 0 || raidWins < 0 ||
                (int)raid < 0 || (int)raid > 3 || !Time(raidLeft, 600) || !Time(raidIn) || slayer < -1 || slayer > 5 ||
                !Counts(forge, Armoury.Names.Length, Armoury.Highest) || !Counts(disciples, 3, 3) ||
                discoveries < 0 || discoveries >= (1 << (Herbs.Count - Herbs.Secret)) || qualityBest < 0 || qualityBest > 3 ||
                protectedRows < 0 || protectedRows > 8191 || learnedArrays < 0 || learnedArrays > 63 ||
                cores < 0 || ore < 0 || keys < 0 || changes < 0 || incense < 0 || found < 0 || mixed < 0 ||
                perfect < 0 || failed < 0 || pillsMade < 0 || gateReserve < 0 || gateReserve > Cultivator.Need(s.level) * 2 ||
                trialRound < 0 || trialRound > Tribulation.MostBolts || !Time(trialTimer, 8) || !Time(guard, 2) || !Time(guardWait, 4) || blocked < 0 ||
                (Trial && (!within || !s.IsPlaying || !Cultivator.AtGate(s))) || (int)path < 0 || (int)path > 4 || skills < 0 || skills > 15 ||
                !Time(assistWait) || !Time(arrayWait) || !Time(arrayPower) || !Time(timeWait) || !Time(techniqueWait) || !Time(techniqueTime) || !Time(blades) || !Time(copy) ||
                !Time(fusion) || !Time(haste) || !Time(resurrection) || !Time(weatherWait) || !Time(stormWait) ||
                pocket == null || pocket.kind < -1 || pocket.kind >= Herbs.Count || !(pocket.elapsed >= 0) ||
                (pocket.kind == -1 ? pocket.watered || pocket.elapsed != 0 : !pocket.watered || pocket.elapsed > Herbs.All[pocket.kind].Seconds) ||
                lastSeed < -1 || lastSeed >= Herbs.Count || lastPlot < -1 || lastPlot >= s.OpenPlots || lastSigns < 0 || lastSigns > 4095 ||
                (lastSeed < 0 ? lastPlot != -1 || lastAge != 0 : lastPlot < 0 || !(lastAge >= 0 && lastAge <= Herbs.All[lastSeed].Seconds)) ||
                enchanted < 0 || enchanted > 63 || students < 0 || students > 7 || sowKind < 0 || sowKind >= Herbs.Count ||
                !Time(unionWait) || !Time(cloneWait) || equipped < 0 || equipped > 63 ||
                chapter < 0 || chapter > Chronicle.StoryCount || achievements < 0 || bossKills < 0 || bosses < 0 || bosses > 15 ||
                rareItem < 0 || rareItem > 5 || stockFlags < 0 || stockFlags > 15 || mutations < 0 || eventsSeen < 0 || eventsSeen > Phenomena.Everything ||
                eventBag < 0 || eventBag > Phenomena.Everything || contestBest < 0 || contestBest > 100 ||
                festival < Festival.None || festival > Festival.Invasion || !Time(chores) || !Time(eventIn) || !Time(eventLeft) || !Time(snare) ||
                !Time(spectral) || !Time(tea) || !Time(focus) || !Time(bladesWait)) return false;
            if (founded && s.Peak < Cultivator.MaxLevel || !founded && students != 0) return false;
            for (int i = 0; i < disciples.Length; i++)
                if (disciples[i] != 0 && (students & (1 << i)) == 0) return false;
            for (int i = 0; i < forge.Length; i++)
                if (forge[i] == 0 && (Marked(i) || (equipped & (1 << i)) != 0)) return false;
            for (int i = 0; i < Herbs.Count; i++)
                if (grades[3 * i] + grades[3 * i + 1] + grades[3 * i + 2] > s.stock[i]) return false;
            return true;
        }
    }

    // Consuming an ingredient or selling one herb always takes the cheapest grade first.
    public static class Produce
    {
        public static readonly string[] Names = { "Hạ", "Trung", "Thượng", "Cực" };
        static readonly int[] Percent = { 100, 125, 160, 220 };

        public static int Qty(FarmState s, int kind, int grade)
        {
            var a = s.journey.grades;
            int p = 3 * kind;
            return grade == 0 ? s.stock[kind] - a[p] - a[p + 1] - a[p + 2] : a[p + grade - 1];
        }

        public static void Add(FarmState s, int kind, int count, int grade)
        {
            s.stock[kind] += count;
            if (grade > 0) s.journey.grades[3 * kind + grade - 1] += count;
            s.journey.qualityBest = Math.Max(s.journey.qualityBest, grade);
            if (grade > 0) s.journey.gradeHarvests += count;
        }

        public static long Value(FarmState s, int kind, int count, bool take = false)
        {
            long sum = 0;
            int left = Math.Min(count, s.stock[kind]);
            for (int grade = 0; left > 0 && grade <= 3; grade++)
            {
                int n = Math.Min(left, Qty(s, kind, grade));
                sum += n * (Herbs.All[kind].Price * (long)Percent[grade] / 100);
                left -= n;
                if (!take || n == 0) continue;
                s.stock[kind] -= n;
                if (grade > 0) s.journey.grades[3 * kind + grade - 1] -= n;
            }
            return sum;
        }
    }
}
