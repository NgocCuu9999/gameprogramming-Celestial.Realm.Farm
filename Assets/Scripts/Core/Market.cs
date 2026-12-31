using System;

namespace CelestialFarm
{
    // Trade at the herb house, new beds and the orders of the sect.
    public sealed class Market
    {
        readonly FarmState s;
        public Market(FarmState state) => s = state;

        void Earn(long stones) => s.stones = (int)Math.Min(FarmState.MaxStones, s.stones + stones);

        public Outcome Buy(int kind, int amount = 1)
        {
            if (!s.IsPlaying || !Herbs.Exists(kind) || amount < 1) return Outcome.None;
            if (!s.Opened(kind)) return Outcome.NeedLevel;
            int cost = Herbs.All[kind].Cost;
            amount = Math.Min(amount, s.stones / cost);
            if (amount == 0) return Outcome.NoMoney;
            s.stones -= cost * amount;
            s.seeds[kind] += amount;
            Pick(kind);
            return Outcome.Buy;
        }

        // The seed in hand is always on the bar. A new kind takes an empty slot first, then the one after the current slot.
        public void Pick(int kind)
        {
            if (!s.Opened(kind)) return;
            int before = Array.IndexOf(s.quick, s.selected);
            s.selected = kind;
            if (Array.IndexOf(s.quick, kind) >= 0) return;
            int slot = Array.IndexOf(s.quick, -1);
            for (int i = 0; slot < 0 && i < s.quick.Length; i++)
                if (s.seeds[s.quick[i]] == 0) slot = i;
            if (slot < 0) slot = (before + 1) % s.quick.Length;
            s.quick[slot] = kind;
        }

        public Outcome BuyPill()
        {
            if (!s.IsPlaying) return Outcome.None;
            if (s.stones < s.PillPrice) return Outcome.NoMoney;
            s.stones -= s.PillPrice;
            s.pills++;
            return Outcome.Buy;
        }

        // Returning unused seeds is separate from delivering harvested plants to the sect.
        public Outcome SellSeed(int kind, int amount = 1)
        {
            if (!s.IsPlaying || !Herbs.Exists(kind) || amount < 1) return Outcome.None;
            amount = Math.Min(amount, s.seeds[kind]);
            if (amount == 0) return Outcome.NoSeeds;
            s.seeds[kind] -= amount;
            Earn((long)Herbs.All[kind].SeedResale * amount);
            return Outcome.SellSeed;
        }

        // kind = -1 sells the whole basket as one transaction, including items beyond the goal.
        public Outcome Sell(int kind = -1, int amount = 1)
        {
            if (!s.IsPlaying || kind < -1 || kind >= Herbs.Count || amount < 1) return Outcome.None;
            int count = 0;
            long earned = 0, points = 0;
            for (int i = 0; i < Herbs.Count; i++)
            {
                if (kind >= 0 && kind != i) continue;
                int quantity = kind < 0 ? s.stock[i] : Math.Min(amount, s.stock[i]);
                earned += (long)quantity * Herbs.All[i].Price;
                points += (long)quantity * Math.Max(5, Herbs.All[i].Points / 5);
                s.sold[i] += quantity;
                s.stock[i] -= quantity;
                count += quantity;
            }
            if (count == 0) return Outcome.NoItems;
            Earn(earned);
            s.AddScore((int)Math.Min(FarmState.MaxScore - s.score, points));
            CheckOrder();
            return Outcome.Sell;
        }

        public Outcome Expand()
        {
            if (!s.IsPlaying) return Outcome.None;
            if (s.expansions == Beds.Expansions) return Outcome.FullyOpen;
            int price = Beds.Price(s.expansions);
            if (s.stones < price) return Outcome.NoMoney;
            s.stones -= price;
            s.expansions++;
            s.AddScore(50 * s.expansions);
            CheckOrder();
            return Outcome.Expand;
        }

        public static int Reward(int order) => 60 * order;
        public static int Praise(int order) => 200 * order;

        void CheckOrder()
        {
            if (s.result != SeasonResult.Growing || !s.GoalMet) return;
            Earn(Reward(s.order));
            s.AddScore(Praise(s.order));
            s.result = SeasonResult.Won;
        }

        public bool NeedsRescue => s.IsPlaying && s.stones < Herbs.All[0].Cost && s.StockCount == 0 && s.SeedCount == 0 &&
            Array.TrueForAll(s.plots, p => p.Stage == Stage.Empty);

        public Outcome Rescue()
        {
            if (!NeedsRescue) return Outcome.NoRescue;
            s.seeds[0] = 2;
            Pick(0);
            return Outcome.Rescue;
        }
    }
}
