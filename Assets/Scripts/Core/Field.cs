using System;

namespace CelestialFarm
{
    // Planting, growing and harvesting, by hand or with a spell.
    public sealed class Field
    {
        public const int WindDelay = 10, RainDelay = 15, SowDelay = 8, WindLevel = 2, RainLevel = 3, SowLevel = 5;
        public const float FruitHeals = .15f;
        readonly FarmState s;
        readonly Almanac sky;
        readonly Cultivator hero;
        public readonly Lineage Lineage;
        float survey;
        public int LastAmount { get; private set; }
        public int LastExperience { get; private set; }

        public Field(FarmState state, Almanac almanac, Cultivator cultivator)
        {
            s = state;
            sky = almanac;
            hero = cultivator;
            Lineage = new Lineage(s, sky);
        }

        public float Rate(int kind)
        {
            var j = s.journey;
            return sky.Growth(Herbs.All[kind]) * hero.GrowthFactor * (s.buffs[(int)Brew.Bloom] > 0 ? 1.5f : 1) *
                (j.festival == Festival.Bloom ? 1.65f : 1) * (j.haste > 0 ? 4 : 1) * (j.path == PathKind.Wood && j.techniqueTime > 0 ? 2 : 1) *
                (Lineage.Water(kind) && sky.Raining ? 1.4f : 1);
        }
        public double Remaining(Plot plot) => plot.kind < 0 ? 0 : (Herbs.All[plot.kind].Seconds - plot.elapsed) / Rate(plot.kind);

        // Under the open sky: season, night, weather and medicine count.
        public void Tick(float seconds)
        {
            bool wet = sky.Raining || s.journey.copy > 0 || Arrays.Has(s, Formation.Rain);
            foreach (var p in s.plots)
            {
                if (p.kind < 0) continue;
                if (wet) p.watered = true;
                if (p.Stage == Stage.Growing) p.elapsed = Math.Min(Herbs.All[p.kind].Seconds, p.elapsed + seconds * (double)Rate(p.kind));
            }
            GrowPocket(seconds, false);
            survey -= seconds;
            if (survey <= 0) { Lineage.Observe(); survey = .32f; }
        }

        void GrowPocket(double seconds, bool away)
        {
            var p = s.journey.pocket;
            if (p.Stage == Stage.Growing)
                p.elapsed = Math.Min(Herbs.All[p.kind].Seconds, p.elapsed + 2 * seconds * (away ? hero.GrowthFactor : Rate(p.kind)));
        }

        public string Pocket()
        {
            if (!s.IsPlaying || s.level < 101) return "Cần Luyện Hư.";
            var p = s.journey.pocket;
            if (p.kind < 0)
            {
                if (s.seeds[s.selected] <= 0) return "Hết hạt đang cầm.";
                s.seeds[s.selected]--;
                p.Plant(s.selected, true);
                return "Linh điền đã gieo " + Herbs.All[p.kind].Name + ".";
            }
            if (p.Stage != Stage.Ripe) return "Linh điền đang nuôi cây.";
            LastAmount = LastExperience = 0;
            Lineage.Begin();
            Harvest(p);
            return "Thu linh điền, nhận " + LastExperience + " tu vi.";
        }

        // Real time that passed while the garden was paused or closed. Only watered plants grow.
        public void Rest(double seconds)
        {
            if (!s.IsPlaying || !(seconds > 0)) return;
            GrowPocket(seconds, true);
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
                    Lineage.Observe();
                    return Outcome.Water;
                case Stage.Ripe:
                    LastAmount = LastExperience = 0;
                    Lineage.Begin();
                    Lineage.Observe();
                    Harvest(plot);
                    Arrays.Sync(s);
                    return Outcome.Harvest;
                case Stage.Ruined: return Raid.Mend(s, index);
                default: return Outcome.Waiting;
            }
        }

        void Harvest(Plot plot)
        {
            var herb = Herbs.All[plot.kind];
            int amount = s.Chance(hero.DoubleHarvest) ? 2 : 1;
            Lineage.Gather(plot, amount);
            // A spirit fruit is eaten on the spot.
            if (Lineage.Fruit(plot.kind)) hero.Heal(FruitHeals * hero.MaxHealth * amount);
            s.grown[plot.kind] += amount;
            s.harvests++;
            LastAmount += amount;
            plot.Plant(-1);
            s.AddScore(herb.Points);
            LastExperience += hero.Gain(herb.Experience, sky.ExperienceFactor);
        }

        // Some monsters feed on growing plants. Locked lines are out of their reach, and Hộ Sơn keeps the whole garden safe.
        public bool Edible(int index)
        {
            var plot = s.plots[index];
            return plot.Stage == Stage.Growing && plot.elapsed > 2 && !Arrays.Reserved(s, index) && !Arrays.Has(s, Formation.Shield);
        }

        // A bite costs at most eight seconds of growth. Days of care can never disappear in one attack.
        public bool Bite(int index)
        {
            if (!s.IsPlaying || !s.Unlocked(index) || !Edible(index)) return false;
            s.plots[index].elapsed = Math.Max(0, s.plots[index].elapsed - 8);
            return true;
        }

        // Keep only the last uprooted plant. Revival never replaces a newer crop.
        public Outcome Uproot(int index)
        {
            if (!s.IsPlaying || !s.Unlocked(index) || s.plots[index].kind < 0) return Outcome.None;
            var old = s.plots[index];
            s.journey.lastPlot = index;
            s.journey.lastSeed = old.kind;
            s.journey.lastAge = old.elapsed;
            s.journey.lastSigns = old.signs;
            s.plots[index].Plant(-1);
            Arrays.Sync(s);
            return Outcome.Uproot;
        }

        internal string Revive()
        {
            var j = s.journey;
            if (j.lastSeed < 0 || !s.Unlocked(j.lastPlot)) return "Chưa có cây vừa nhổ.";
            string name = Herbs.All[j.lastSeed].Name;
            var p = s.plots[j.lastPlot];
            if (p.broken) return "Ô cũ đang vỡ nên chưa hồi sinh được. Hãy sửa ô đất trước.";
            bool occupied = p.kind >= 0;
            if (occupied) s.seeds[j.lastSeed]++;
            else
            {
                p.Plant(j.lastSeed, true, j.lastAge);
                p.signs = j.lastSigns;
                Lineage.Observe();
            }
            j.lastSeed = j.lastPlot = -1;
            j.lastAge = j.lastSigns = 0;
            j.resurrection = 60;
            return occupied ? "Ô cũ đã có cây. Đã hoàn một hạt " + name + "." : "Đã hồi sinh " + name + " tại ô cũ.";
        }

        public Outcome CastWind()
        {
            if (!s.IsPlaying) return Outcome.None;
            if (s.level < WindLevel) return Outcome.NeedLevel;
            if (s.windCooldown > 0) return Outcome.Cooldown;
            LastAmount = LastExperience = 0;
            Lineage.Begin();
            Lineage.Observe();
            for (int i = 0; i < s.OpenPlots; i++)
                if (s.plots[i].Stage == Stage.Ripe && !Arrays.Reserved(s, i)) Harvest(s.plots[i]);
            Arrays.Sync(s);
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
            Lineage.Observe();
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
                if (!s.Unlocked(i) || s.plots[i].Stage != Stage.Empty) continue;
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
