using System;

namespace CelestialFarm
{
    // Planting, growing and harvesting, by hand or with a spell.
    public sealed class Field
    {
        public const int WindDelay = 10, RainDelay = 15, SowDelay = 8, WindLevel = 2, RainLevel = 3, SowLevel = 5;
        readonly FarmState s;
        readonly Almanac sky;
        readonly Cultivator hero;
        public int LastAmount { get; private set; }
        public int LastExperience { get; private set; }

        public Field(FarmState state, Almanac almanac, Cultivator cultivator)
        {
            s = state;
            sky = almanac;
            hero = cultivator;
        }

        public float Rate(int kind) => sky.Growth(Herbs.All[kind]) * hero.GrowthFactor * (s.buffs[(int)Brew.Bloom] > 0 ? 1.5f : 1);
        public double Remaining(Plot plot) => plot.kind < 0 ? 0 : (Herbs.All[plot.kind].Seconds - plot.elapsed) / Rate(plot.kind);

        // Under the open sky: season, night, weather and medicine count.
        public void Tick(float seconds)
        {
            bool wet = sky.Raining;
            foreach (var p in s.plots)
            {
                if (p.kind < 0) continue;
                if (wet) p.watered = true;
                if (p.Stage == Stage.Growing) p.elapsed = Math.Min(Herbs.All[p.kind].Seconds, p.elapsed + seconds * (double)Rate(p.kind));
            }
        }

        // Real time that passed while the garden was paused or closed. Only watered plants grow.
        public void Rest(double seconds)
        {
            if (!s.IsPlaying || !(seconds > 0)) return;
            foreach (var p in s.plots)
                if (p.Stage == Stage.Growing) p.elapsed = Math.Min(Herbs.All[p.kind].Seconds, p.elapsed + seconds * hero.GrowthFactor);
        }

        public Outcome Interact(int index)
        {
            if (!s.IsPlaying) return Outcome.None;
            if (!s.Unlocked(index)) return Outcome.Locked;
            var plot = s.plots[index];
            switch (plot.Stage)
            {
                case Stage.Empty:
                    if (s.seeds[s.selected] == 0) return Outcome.NoSeeds;
                    s.seeds[s.selected]--;
                    plot.Plant(s.selected);
                    return Outcome.Plant;
                case Stage.Dry:
                    plot.watered = true;
                    return Outcome.Water;
                case Stage.Ripe:
                    LastAmount = LastExperience = 0;
                    Harvest(plot);
                    return Outcome.Harvest;
                default: return Outcome.Waiting;
            }
        }

        void Harvest(Plot plot)
        {
            var herb = Herbs.All[plot.kind];
            int amount = s.Chance(hero.DoubleHarvest) ? 2 : 1;
            s.stock[plot.kind] += amount;
            s.grown[plot.kind] += amount;
            s.harvests++;
            LastAmount += amount;
            plot.Plant(-1);
            s.AddScore(herb.Points);
            LastExperience += hero.Gain(herb.Experience, sky.ExperienceFactor);
        }

        // A plant that takes days must not block its plot for ever. The seed is lost.
        public Outcome Uproot(int index)
        {
            if (!s.IsPlaying || !s.Unlocked(index) || s.plots[index].kind < 0) return Outcome.None;
            s.plots[index].Plant(-1);
            return Outcome.Uproot;
        }

        public Outcome CastWind()
        {
            if (!s.IsPlaying) return Outcome.None;
            if (s.level < WindLevel) return Outcome.NeedLevel;
            if (s.windCooldown > 0) return Outcome.Cooldown;
            LastAmount = LastExperience = 0;
            foreach (var p in s.plots)
                if (p.Stage == Stage.Ripe) Harvest(p);
            if (LastAmount == 0) return Outcome.NoRipe;
            s.windCooldown = WindDelay;
            return Outcome.Wind;
        }

        public Outcome CastRain()
        {
            if (!s.IsPlaying) return Outcome.None;
            if (s.level < RainLevel) return Outcome.NeedLevel;
            if (s.rainCooldown > 0) return Outcome.Cooldown;
            LastAmount = 0;
            foreach (var p in s.plots)
                if (p.Stage == Stage.Dry) { p.watered = true; LastAmount++; }
            if (LastAmount == 0) return Outcome.NoDry;
            s.rainCooldown = RainDelay;
            return Outcome.Rain;
        }

        // Fills empty plots with the selected seed until the seeds or the plots run out.
        public Outcome CastSow()
        {
            if (!s.IsPlaying) return Outcome.None;
            if (s.level < SowLevel) return Outcome.NeedLevel;
            if (s.sowCooldown > 0) return Outcome.Cooldown;
            if (s.seeds[s.selected] == 0) return Outcome.NoSeeds;
            LastAmount = 0;
            for (int i = 0; i < s.plots.Length && s.seeds[s.selected] > 0; i++)
            {
                if (!s.Unlocked(i) || s.plots[i].kind >= 0) continue;
                s.plots[i].Plant(s.selected);
                s.seeds[s.selected]--;
                LastAmount++;
            }
            if (LastAmount == 0) return Outcome.NoRoom;
            s.sowCooldown = SowDelay;
            return Outcome.Sow;
        }

        public void Cool(float seconds)
        {
            s.windCooldown = Math.Max(0, s.windCooldown - seconds);
            s.rainCooldown = Math.Max(0, s.rainCooldown - seconds);
            s.sowCooldown = Math.Max(0, s.sowCooldown - seconds);
        }
    }
}
