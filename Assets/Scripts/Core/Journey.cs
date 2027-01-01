using System;

namespace CelestialFarm
{
    public enum PathKind { None, Sword, Elixir, Wood, Array, Beast }
    public enum Spirit { Fox, Dragon, Tiger, Tortoise, Phoenix, Bee }
    public enum Relic { Sword, Robe, Seal, Bell, Fan, Mirror }
    public enum Festival { None, BloodMoon, Meteor, Trader, Bloom, Visitor, Contest, Invasion }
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
        public int cores, ore, keys, changes, nectar, incense, crystals;
        public int[] gatePills = new int[Ascension.Gates];
        public int[] mastery = new int[Alchemy.Count];
        public int mixed, perfect, failed, pillsMade;
        public int gateReserve, trialRound;
        public float trialTimer, strikeX, strikeY;
        public bool trialHit;
        public int escaped, breakthroughs;
        public PathKind path;
        public int skills;
        public float techniqueWait, techniqueTime;
        public bool mounted;
        public float timeWait, blades, copy, fusion, haste, resurrection, weatherWait, stormWait;
        public Plot pocket = new Plot();
        public int lastSeed = -1, lastPlot = -1, lastSigns;
        public double lastAge;
        public int[] bond = new int[6];
        public int tame = 1, party = 1;
        public float petWait, unionWait, petGuard, cloneWait;
        public int[] forge = new int[6];
        public int equipped, enchanted;
        public int chapter, achievements, bosses, bossKills, contests, peaceful, fed, killsInEvent;
        public int[] disciples = new int[3];
        public bool founded;
        public int students, sowKind;
        public float chores;
        public int visitor, rareItem, stockFlags, mutations, eventsSeen, seasonChallenge = -1;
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
        public bool Has(Spirit pet) => (tame & (1 << (int)pet)) != 0;
        public bool With(Spirit pet) => (party & (1 << (int)pet)) != 0;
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

        static bool Counts(int[] a, int size, int max) => a != null && a.Length == size && Array.TrueForAll(a, n => n >= 0 && n <= max);
        static bool Time(float t, float limit = 7200) => t >= 0 && t <= limit;

        public bool Valid(FarmState s)
        {
            if (!Counts(grades, Herbs.Count * 3, 10000000) || !Counts(mastery, Alchemy.Count, int.MaxValue) ||
                !Counts(gatePills, Ascension.Gates, int.MaxValue) || crystals < 0 || raids < 0 || raidWins < 0 ||
                (int)raid < 0 || (int)raid > 3 || !Time(raidLeft, 600) || !Time(raidIn) || slayer < -1 || slayer > 5 ||
                !Counts(bond, 6, 1000) || !Counts(forge, 6, 5) || !Counts(disciples, 3, 3) ||
                discoveries < 0 || discoveries >= (1 << (Herbs.Count - Herbs.Secret)) || qualityBest < 0 || qualityBest > 3 ||
                protectedRows < 0 || protectedRows > 8191 || learnedArrays < 0 || learnedArrays > 63 ||
                cores < 0 || ore < 0 || keys < 0 || changes < 0 || incense < 0 || nectar < 0 || found < 0 || mixed < 0 ||
                perfect < 0 || failed < 0 || pillsMade < 0 || gateReserve < 0 || gateReserve > Cultivator.Need(s.level) * 2 ||
                trialRound < 0 || trialRound > 6 || !Time(trialTimer, 8) || !(Math.Abs(strikeX) <= 20) || !(Math.Abs(strikeY) <= 12) ||
                (Trial && (!s.IsPlaying || !Cultivator.AtGate(s))) || (int)path < 0 || (int)path > 5 || skills < 0 || skills > 15 ||
                !Time(assistWait) || !Time(arrayWait) || !Time(arrayPower) || !Time(timeWait) || !Time(techniqueWait) || !Time(techniqueTime) || !Time(blades) || !Time(copy) ||
                !Time(fusion) || !Time(haste) || !Time(resurrection) || !Time(weatherWait) || !Time(stormWait) ||
                pocket == null || pocket.kind < -1 || pocket.kind >= Herbs.Count || !(pocket.elapsed >= 0) ||
                (pocket.kind == -1 ? pocket.watered || pocket.elapsed != 0 : !pocket.watered || pocket.elapsed > Herbs.All[pocket.kind].Seconds) ||
                lastSeed < -1 || lastSeed >= Herbs.Count || lastPlot < -1 || lastPlot >= s.OpenPlots || lastSigns < 0 || lastSigns > 4095 ||
                (lastSeed < 0 ? lastPlot != -1 || lastAge != 0 : lastPlot < 0 || !(lastAge >= 0 && lastAge <= Herbs.All[lastSeed].Seconds)) ||
                enchanted < 0 || enchanted > 63 || students < 0 || students > 7 || sowKind < 0 || sowKind >= Herbs.Count ||
                tame < 1 || tame > 63 || !Has(Spirit.Fox) || party < 0 || (party & ~tame) != 0 ||
                !Time(petWait) || !Time(unionWait) || !Time(petGuard) || !Time(cloneWait) || equipped < 0 || equipped > 63 ||
                chapter < 0 || chapter > Chronicle.StoryCount || achievements < 0 || bossKills < 0 || bosses < 0 || bosses > 15 ||
                visitor < 0 || visitor > 5 || rareItem < 0 || rareItem > 5 || stockFlags < 0 || stockFlags > 15 || mutations < 0 || eventsSeen < 0 || eventBag < 0 || eventBag > 127 || contestBest < 0 || contestBest > 100 ||
                (int)festival < 0 || (int)festival > 7 || !Time(chores) || !Time(eventIn) || !Time(eventLeft) || !Time(snare) ||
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

        public static int Cheapest(FarmState s)
        {
            int kind = -1;
            for (int i = 0; i < Herbs.Count; i++)
                if (s.stock[i] > 0 && (kind < 0 || Herbs.All[i].Price < Herbs.All[kind].Price)) kind = i;
            return kind;
        }
    }
}
