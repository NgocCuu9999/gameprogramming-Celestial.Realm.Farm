using System;

namespace CelestialFarm
{
    public enum Outcome
    {
        None, Plant, Water, Harvest, Waiting, Locked, NoSeeds, NoMoney, NoItems, Buy, Sell,
        Expand, FullyOpen, SellSeed, Heal, FullHealth, NoPill, Wind, Rain, Cooldown, NeedLevel,
        NoRipe, NoDry, Ward, Hit, Repel, Rescue, NoRescue
    }

    // One ruleset for clicks, keyboard actions, and tests. Time only advances from explicit calls.
    public sealed class Farm
    {
        public const int PillPrice = 12, WindDelay = 10, RainDelay = 15, WardDelay = 3;
        public readonly FarmState State;

        public Farm(FarmState state) => State = state ?? throw new ArgumentNullException(nameof(state));

        public void Grow(float seconds)
        {
            if (!State.IsPlaying || !(seconds > 0)) return;
            foreach (var p in State.plots)
                if (p.Stage == Stage.Growing)
                    p.elapsed = Math.Min(Herbs.All[p.kind].Seconds, p.elapsed + seconds);
        }

        public void Tick(float seconds)
        {
            var s = State;
            if (!s.IsPlaying || !(seconds > 0)) return;
            Grow(seconds);
            s.played += seconds;
            s.windCooldown = Math.Max(0, s.windCooldown - seconds);
            s.rainCooldown = Math.Max(0, s.rainCooldown - seconds);
            s.wardCooldown = Math.Max(0, s.wardCooldown - seconds);
            s.grace = Math.Max(0, s.grace - seconds);
            if (s.harvests > 0 && !s.hasSpirit)
                s.threatIn = Math.Max(0, s.threatIn - seconds);
        }

        public Outcome Interact(int index)
        {
            var s = State;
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
                    Harvest(plot);
                    return Outcome.Harvest;
                default: return Outcome.Waiting;
            }
        }

        void Points(int value)
        {
            State.score += value;
            State.best = Math.Max(State.best, State.score);
        }

        void Harvest(Plot plot)
        {
            var herb = Herbs.All[plot.kind];
            State.stock[plot.kind]++;
            State.exp += herb.Experience;
            State.harvests++;
            Points(herb.Points);
            plot.Plant(-1);
        }

        public Outcome CastWind()
        {
            var s = State;
            if (!s.IsPlaying) return Outcome.None;
            if (s.Level < 2) return Outcome.NeedLevel;
            if (s.windCooldown > 0) return Outcome.Cooldown;
            int before = s.harvests;
            foreach (var p in s.plots)
                if (p.Stage == Stage.Ripe) Harvest(p);
            if (s.harvests == before) return Outcome.NoRipe;
            s.windCooldown = WindDelay;
            return Outcome.Wind;
        }

        public Outcome CastRain()
        {
            var s = State;
            if (!s.IsPlaying) return Outcome.None;
            if (s.Level < 3) return Outcome.NeedLevel;
            if (s.rainCooldown > 0) return Outcome.Cooldown;
            bool any = false;
            foreach (var p in s.plots)
                if (p.Stage == Stage.Dry) any = p.watered = true;
            if (!any) return Outcome.NoDry;
            s.rainCooldown = RainDelay;
            return Outcome.Rain;
        }

        public Outcome Buy(int kind)
        {
            var s = State;
            if (!s.IsPlaying || !Herbs.Exists(kind)) return Outcome.None;
            int price = Herbs.All[kind].Cost;
            if (s.stones < price) return Outcome.NoMoney;
            s.stones -= price;
            s.seeds[kind]++;
            s.selected = kind;
            return Outcome.Buy;
        }

        public Outcome BuyPill()
        {
            if (!State.IsPlaying) return Outcome.None;
            if (State.stones < PillPrice) return Outcome.NoMoney;
            State.stones -= PillPrice;
            State.pills++;
            return Outcome.Buy;
        }

        // Returning unused seeds is separate from delivering harvested plants to the sect.
        public Outcome SellSeed(int kind)
        {
            if (!State.IsPlaying || !Herbs.Exists(kind)) return Outcome.None;
            if (State.seeds[kind] == 0) return Outcome.NoSeeds;
            State.seeds[kind]--;
            State.stones += Herbs.All[kind].SeedResale;
            return Outcome.SellSeed;
        }

        public Outcome UsePill()
        {
            if (!State.IsPlaying) return Outcome.None;
            if (State.health == FarmState.MaxHealth) return Outcome.FullHealth;
            if (State.pills == 0) return Outcome.NoPill;
            State.pills--;
            State.health = Math.Min(FarmState.MaxHealth, State.health + 2);
            return Outcome.Heal;
        }

        // kind = -1 sells the whole basket as one transaction, including items beyond the goal.
        public Outcome Sell(int kind = -1)
        {
            var s = State;
            if (!s.IsPlaying || kind < -1 || kind >= Herbs.Count) return Outcome.None;
            int count = 0;
            for (int i = 0; i < Herbs.Count; i++)
            {
                if (kind >= 0 && kind != i) continue;
                int quantity = kind < 0 ? s.stock[i] : Math.Min(1, s.stock[i]);
                s.stones += quantity * Herbs.All[i].Price;
                s.sold[i] += quantity;
                s.stock[i] -= quantity;
                count += quantity;
            }
            if (count == 0) return Outcome.NoItems;
            Points(count * 5);
            CheckWin();
            return Outcome.Sell;
        }

        public Outcome Expand()
        {
            var s = State;
            if (!s.IsPlaying) return Outcome.None;
            if (s.expansions == 2) return Outcome.FullyOpen;
            if (s.stones < s.ExpansionPrice) return Outcome.NoMoney;
            s.stones -= s.ExpansionPrice;
            s.expansions++;
            Points(50);
            CheckWin();
            return Outcome.Expand;
        }

        void CheckWin()
        {
            if (State.result == SeasonResult.Growing && State.GoalMet) State.result = SeasonResult.Won;
        }

        public bool NeedsRescue => State.IsPlaying && State.stones < Herbs.All[0].Cost &&
            State.StockCount == 0 && Array.TrueForAll(State.seeds, n => n == 0) &&
            Array.TrueForAll(State.plots, p => p.Stage == Stage.Empty);

        public Outcome Rescue()
        {
            if (!NeedsRescue) return Outcome.NoRescue;
            State.seeds[0] = 2;
            State.selected = 0;
            return Outcome.Rescue;
        }

        public Outcome CastWard(bool inRange)
        {
            if (!State.IsPlaying) return Outcome.None;
            if (State.wardCooldown > 0) return Outcome.Cooldown;
            State.wardCooldown = WardDelay;
            if (!inRange || !State.hasSpirit) return Outcome.Ward;
            State.repelled++;
            Points(20);
            ClearSpirit();
            return Outcome.Repel;
        }

        public Outcome Contact()
        {
            if (!State.IsPlaying || !State.hasSpirit || State.grace > 0) return Outcome.None;
            ClearSpirit();
            State.grace = 2;
            State.health--;
            if (State.health == 0) State.result = SeasonResult.Lost;
            return Outcome.Hit;
        }

        void ClearSpirit()
        {
            State.hasSpirit = false;
            State.threatIn = 26 - State.Level * 2;
        }
    }
}
