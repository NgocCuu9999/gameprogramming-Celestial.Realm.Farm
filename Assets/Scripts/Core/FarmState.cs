using System;
using System.Collections.Generic;

namespace CelestialFarm
{
    public enum SeasonResult { Growing, Won, Lost, FreePlay }
    public enum Stage { Empty, Dry, Growing, Ripe, Ruined }

    [Serializable]
    public sealed class Plot
    {
        public int kind = -1, signs;
        public bool watered, broken;
        // A double, because a frame is lost in a float once a plant is days old.
        public double elapsed;
        public float Progress => kind < 0 ? 0 : (float)Math.Min(1, elapsed / Herbs.All[kind].Seconds);
        public Stage Stage => broken ? Stage.Ruined : kind < 0 ? Stage.Empty : !watered ? Stage.Dry :
            elapsed >= Herbs.All[kind].Seconds ? Stage.Ripe : Stage.Growing;

        public void Plant(int seed, bool wet = false, double age = 0)
        {
            kind = seed;
            signs = 0;
            watered = wet;
            elapsed = age;
        }
    }

    // Only data crosses the JSON boundary. Unity object references stay in scene components.
    [Serializable]
    public sealed class FarmState
    {
        // The altar where the fallen wake up, a little below the stones themselves.
        public const float AltarX = -3.2f, AltarY = -5.65f;
        public const int Version = 5, MaxStones = 999999999, MaxScore = 2000000000, QuickSlots = 5;
        public int version = Version;
        public Journey journey = new Journey();
        public int[] seeds = new int[Herbs.Count], stock = new int[Herbs.Count], sold = new int[Herbs.Count], grown = new int[Herbs.Count];
        public int[] quick = { 0, 1, 2, -1, -1 }, traits = new int[6];
        public float[] buffs = new float[3];
        public Plot[] plots = new Plot[Beds.Count];
        public List<Foe> foes = new List<Foe>();
        public int stones = 36, selected, pills = 1, score, best, expansions, harvests, repelled, order = 1;
        // "peak" is the highest level before a fall. Everything that was earned for good goes by Peak.
        public int level = 1, peak = 1, exp, traitPoints, health = Cultivator.StartHealth;
        public SeasonResult result;
        public double clock = 24;
        public int weather;
        public float weatherLeft = 70, healing;
        public float windCooldown, rainCooldown, sowCooldown, wardCooldown, springCooldown, restCooldown, grace;
        public float played, threatIn = 28, playerX = -3.2f, playerY = -2.6f;
        public uint dice = 20260112;
        public long savedUtc;

        public int Peak => Math.Max(peak, level);
        public int TotalSold => Sum(sold);
        public int StockCount => Sum(stock);
        public int SeedCount => Sum(seeds);
        public int Varieties { get { int n = 0; foreach (int v in sold) if (v > 0) n++; return n; } }
        public int OpenHerbs
        {
            get
            {
                int total = Math.Min(Herbs.Classic, Herbs.Starters + Peak - 1);
                foreach (int required in Herbs.BonusLevels) if (Peak >= required) total++;
                return total + Journey.Bits(journey.discoveries);
            }
        }
        public int OpenPlots => Beds.Starting + expansions * Beds.PerBed;
        public int PillPrice => 12 + 3 * (level - 1);
        public bool IsPlaying => result == SeasonResult.Growing || result == SeasonResult.FreePlay;
        public bool HasFoes => foes.Count > 0;

        // Orders grow with every one that is delivered.
        public int TargetSales => Math.Min(60, 6 + 6 * order);
        public int TargetKinds => Math.Min(12, 2 + order);
        public int TargetBeds => Math.Min(Beds.Expansions, order);
        public bool GoalMet => TotalSold >= TargetSales && Varieties >= TargetKinds && expansions >= TargetBeds;

        public long StockPrice
        {
            get
            {
                long sum = 0;
                for (int i = 0; i < stock.Length; i++) if (stock[i] > 0) sum += Produce.Value(this, i, stock[i]);
                return sum;
            }
        }

        static int Sum(int[] values)
        {
            int n = 0;
            foreach (int v in values) n += v;
            return n;
        }

        public bool Unlocked(int plot) => plot >= 0 && plot < plots.Length && Beds.Of(plot) <= expansions;
        public bool Opened(int kind) => Herbs.Exists(kind) && (kind < Herbs.Secret ? Herbs.LevelOf(kind) <= Peak : journey.Discovered(kind));

        public void AddScore(int points)
        {
            score = Math.Min(MaxScore, score + points);
            best = Math.Max(best, score);
        }

        // The random sequence is part of the save, so tests and reloads repeat exactly.
        public int Dice(int sides)
        {
            dice ^= dice << 13;
            dice ^= dice >> 17;
            dice ^= dice << 5;
            return (int)(dice % (uint)sides);
        }

        public bool Chance(float probability) => Dice(10000) < probability * 10000;

        public static FarmState NewGame(FarmState previous = null, uint seed = 0)
        {
            var data = new FarmState();
            if (seed != 0) data.dice = seed;
            if (previous != null) data.best = Math.Max(previous.best, previous.score);
            for (int i = 0; i < data.plots.Length; i++) data.plots[i] = new Plot();
            data.seeds[0] = 6;
            data.seeds[1] = 3;
            data.seeds[2] = 2;
            data.plots[8].Plant(0, true, Herbs.All[0].Seconds);
            data.plots[4].Plant(2);
            data.plots[5].Plant(1, true, 45);
            return data;
        }

        // Killed: the hero wakes at the altar some levels lower. Garden, basket, money and the order stay as they were.
        // Returns the number of levels that were lost.
        public int Recover()
        {
            var j = journey;
            result = j.leisure || GoalMet ? SeasonResult.FreePlay : SeasonResult.Growing;
            j.leisure = false;
            j.slayer = -1;
            j.within = j.trialHit = j.dosed = false;
            j.trialRound = 0;
            j.trialTimer = j.guard = j.guardWait = 0;
            j.snare = 0;
            j.festival = Festival.None;
            j.eventLeft = 0;
            j.eventIn = 65;
            foes.Clear();
            if (j.raid != RaidPhase.None) Raid.Close(this);
            j.raidIn = Math.Max(j.raidIn, 60);
            var hero = new Cultivator(this);
            int lost = hero.Fall();
            health = hero.MaxHealth;
            healing = 0;
            threatIn = 30;
            grace = 0;
            playerX = AltarX;
            playerY = AltarY;
            return lost;
        }

        public void NextOrder()
        {
            order++;
            Array.Clear(sold, 0, sold.Length);
            result = SeasonResult.Growing;
        }

        // Version 1 had three herbs, fifteen plots, five hearts and three levels. Nothing of it is thrown away.
        public bool Upgrade()
        {
            if (version == Version) return true;
            if (version == 3 || version == 4)
            {
                if (journey == null || journey.keys < 0) return false;
                if (version == 3) journey.Renew(level);
                version = Version;
                return journey.Settle(this);
            }
            if (version == 2)
            {
                if (!Counts(seeds, Herbs.Classic) || !Counts(stock, Herbs.Classic) ||
                    !Counts(sold, Herbs.Classic) || !Counts(grown, Herbs.Classic, 0, int.MaxValue)) return false;
                Array.Resize(ref seeds, Herbs.Count);
                Array.Resize(ref stock, Herbs.Count);
                Array.Resize(ref sold, Herbs.Count);
                Array.Resize(ref grown, Herbs.Count);
                journey = new Journey();
                version = Version;
                return true;
            }
            if (version != 1) return false;
            journey = new Journey();
            if (seeds?.Length != 3 || stock?.Length != 3 || sold?.Length != 3 || plots?.Length != 15 || Array.IndexOf(plots, null) >= 0 ||
                health < 0 || health > 5 || expansions < 0 || expansions > 2 || exp < 0) return false;
            version = Version;
            Array.Resize(ref seeds, Herbs.Count);
            Array.Resize(ref stock, Herbs.Count);
            Array.Resize(ref sold, Herbs.Count);
            grown = new int[Herbs.Count];
            quick = new[] { 0, 1, 2, -1, -1 };
            traits = new int[6];
            buffs = new float[3];
            foes = new List<Foe>();
            order = 1;
            int[] seconds = { 12, 20, 30 };
            var old = plots;
            plots = new Plot[Beds.Count];
            for (int i = 0; i < plots.Length; i++) plots[i] = new Plot();
            for (int i = 0; i < old.Length; i++)
            {
                int row = i / 5, column = i % 5, to = column == 0 ? 9 + row : column == 4 ? 12 + row : row * 3 + column - 1;
                var p = old[i];
                if (p.kind < -1 || p.kind > 2) return false;
                plots[to] = p;
                if (p.kind >= 0) p.elapsed = Math.Min(1, p.elapsed / seconds[p.kind]) * Herbs.All[p.kind].Seconds;
            }
            health = health * Cultivator.StartHealth / 5;
            int earned = exp;
            exp = traitPoints = 0;
            level = 1;
            int points = score, record = best;
            if (earned > 0) new Cultivator(this).RestoreExperience(earned);
            if (health > 0 && result == SeasonResult.Lost) health = 0;
            score = points;
            best = record;
            playerX = -3.2f;
            playerY = -2.6f;
            clock = 24;
            weather = 0;
            weatherLeft = 70;
            threatIn = 28;
            return true;
        }

        static bool Counts(int[] values, int length, int min = 0, int max = 10000000) =>
            values != null && values.Length == length && Array.TrueForAll(values, v => v >= min && v <= max);

        static bool InRange(double n, double min, double max) => n >= min && n <= max;

        public bool Valid()
        {
            if (version != Version || !Counts(seeds, Herbs.Count) || !Counts(stock, Herbs.Count) || !Counts(sold, Herbs.Count) ||
                !Counts(grown, Herbs.Count, 0, int.MaxValue) || !Counts(quick, QuickSlots, -1, Herbs.Count - 1) ||
                !Counts(traits, 6, 0, Cultivator.TraitLimit) || buffs == null || buffs.Length != 3 ||
                !Array.TrueForAll(buffs, b => InRange(b, 0, Furnace.Duration)) ||
                plots == null || plots.Length != Beds.Count || !Herbs.Exists(selected) || foes == null || foes.Count > 6 ||
                expansions < 0 || expansions > Beds.Expansions || level < 1 || level > Cultivator.MaxLevel || peak < 0 || peak > Cultivator.MaxLevel ||
                exp < 0 || (level < Cultivator.MaxLevel && exp >= Cultivator.Need(level) && !Cultivator.AtGate(this)) || traitPoints < 0 ||
                traitPoints > Cultivator.PointsPerLevel * (Peak - 1) || !Enum.IsDefined(typeof(SeasonResult), result) ||
                health < 0 || (health == 0) != (result == SeasonResult.Lost) || stones < 0 || stones > MaxStones ||
                pills < 0 || score < 0 || best < 0 || harvests < 0 || order < 1 || repelled < 0 || savedUtc < 0 || dice == 0 ||
                !Enum.IsDefined(typeof(Weather), weather) || !InRange(clock, 0, 1e12) || !InRange(weatherLeft, 0, 200) ||
                !InRange(healing, 0, 100) ||
                !InRange(played, 0, float.MaxValue) || !InRange(threatIn, 0, 60) || !InRange(grace, 0, 5) ||
                !InRange(windCooldown, 0, Field.WindDelay) || !InRange(rainCooldown, 0, Field.RainDelay) ||
                !InRange(sowCooldown, 0, Field.SowDelay) || !InRange(wardCooldown, 0, 3) ||
                !InRange(springCooldown, 0, Farm.SpringDelay) || !InRange(restCooldown, 0, Farm.RestDelay)) return false;
            var hero = new Cultivator(this);
            if (journey == null || !journey.Valid(this)) return false;
            if (!(journey.within ? Tribulation.Holds(playerX, playerY) : InRange(playerX, -14, 14) && InRange(playerY, -8, 8))) return false;
            if (health > hero.MaxHealth || hero.SpentPoints + traitPoints != Cultivator.PointsPerLevel * (Peak - 1)) return false;
            foreach (var foe in foes) if (foe == null || !foe.Valid) return false;
            for (int i = 0; i < plots.Length; i++)
            {
                var plot = plots[i];
                if (plot == null || plot.kind < -1 || plot.kind >= Herbs.Count || plot.signs < 0 || plot.signs > 4095) return false;
                if (plot.kind < 0)
                {
                    if (plot.watered || plot.elapsed != 0 || plot.broken && !Unlocked(i)) return false;
                }
                else if (plot.broken || !Unlocked(i) || !InRange(plot.elapsed, 0, Herbs.All[plot.kind].Seconds) ||
                         (!plot.watered && plot.elapsed != 0)) return false;
            }
            return true;
        }
    }
}
