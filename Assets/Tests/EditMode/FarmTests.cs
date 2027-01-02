using System;
using System.Linq;
using NUnit.Framework;

namespace CelestialFarm.Tests
{
    // Planting, trading and orders.
    public class FarmTests
    {
        Farm farm;
        FarmState s;
        const int Cell = 1;

        [SetUp]
        public void Fresh()
        {
            s = FarmState.NewGame();
            farm = new Farm(s);
            Assert.That(s.Valid());
        }

        void Level(int level)
        {
            while (s.level < level) farm.Hero.Gain(Cultivator.Need(s.level) - s.exp);
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        public void SeedWaterWaitHarvestSell(int kind)
        {
            s.selected = kind;
            int seeds = s.seeds[kind];
            var herb = Herbs.All[kind];
            var plot = s.plots[Cell];
            Assert.AreEqual(Outcome.Plant, farm.Field.Interact(Cell));
            Assert.AreEqual(seeds - 1, s.seeds[kind]);
            farm.Field.Tick(200);
            Assert.AreEqual(Stage.Dry, plot.Stage, "Nothing grows without water");
            Assert.AreEqual(0, plot.Progress);
            Assert.AreEqual(Outcome.Water, farm.Field.Interact(Cell));
            float half = (float)farm.Field.Remaining(plot) / 2;
            farm.Field.Tick(half);
            Assert.AreEqual(.5f, plot.Progress, .001f);
            Assert.AreEqual(Outcome.Waiting, farm.Field.Interact(Cell));
            farm.Field.Tick(half + .1f);
            Assert.AreEqual(Stage.Ripe, plot.Stage);
            Assert.AreEqual(Outcome.Harvest, farm.Field.Interact(Cell));
            Assert.AreEqual(herb.Experience, s.exp);
            Assert.AreEqual(herb.Points, s.score);
            Assert.AreEqual(1, s.stock[kind]);
            Assert.AreEqual(Stage.Empty, plot.Stage);
            Assert.AreEqual(Outcome.Sell, farm.Market.Sell(kind));
            Assert.AreEqual(36 + herb.Price, s.stones);
            Assert.AreEqual(1, s.sold[kind]);
            Assert.AreEqual(Outcome.NoItems, farm.Market.Sell(kind));
            Assert.That(s.Valid());
        }

        [Test]
        public void LockedPlotsInvalidNumbersAndEmptyBagsAreSafe()
        {
            foreach (int plot in new[] { -1, Beds.Starting, Beds.Count, 999 }) Assert.AreEqual(Outcome.Locked, farm.Field.Interact(plot));
            Assert.AreEqual(Outcome.None, farm.Market.Buy(-1));
            Assert.AreEqual(Outcome.None, farm.Market.Buy(Herbs.Count));
            Assert.AreEqual(Outcome.None, farm.Market.Buy(0, 0));
            Assert.AreEqual(Outcome.NeedLevel, farm.Market.Buy(3), "The fourth herb opens at level 2");
            Assert.AreEqual(Outcome.None, farm.Market.Sell(-2));
            Assert.AreEqual(Outcome.NoItems, farm.Market.Sell());
            Assert.AreEqual(Outcome.NoSeeds, farm.Market.SellSeed(50));
            Assert.AreEqual(Outcome.None, farm.Field.Uproot(0), "Nothing is planted there");
            s.seeds[0] = 0;
            Assert.AreEqual(Outcome.NoSeeds, farm.Field.Interact(Cell));
            Assert.AreEqual(36, s.stones);
            Assert.That(s.Valid());
        }

        [Test]
        public void BuyingSeveralSeedsStopsAtTheMoneyAndSellsBackForHalf()
        {
            Assert.AreEqual(Outcome.Buy, farm.Market.Buy(1, 10));
            Assert.AreEqual(4, s.stones, "Four of ten seeds could be paid");
            Assert.AreEqual(3 + 4, s.seeds[1]);
            Assert.AreEqual(1, s.selected, "The new seed is in hand");
            Assert.AreEqual(Outcome.NoMoney, farm.Market.Buy(1));
            Assert.AreEqual(Outcome.SellSeed, farm.Market.SellSeed(1, 100));
            Assert.AreEqual(4 + 7 * 4, s.stones);
            Assert.AreEqual(0, s.TotalSold, "Returned seeds are no delivery");
            Assert.AreEqual(Outcome.Buy, farm.Market.BuyPill());
            Assert.AreEqual(2, s.pills);
            Assert.That(s.Valid());
        }

        [Test]
        public void SeedBarFillsEmptySlotsThenReplacesFinishedSeeds()
        {
            Level(5);
            Assert.AreEqual(new[] { 0, 1, 2, -1, -1 }, s.quick);
            farm.Market.Pick(3);
            farm.Market.Pick(4);
            Assert.AreEqual(new[] { 0, 1, 2, 3, 4 }, s.quick);
            farm.Market.Pick(3);
            Assert.AreEqual(3, s.selected);
            s.seeds[1] = 0;
            farm.Market.Pick(5);
            Assert.AreEqual(new[] { 0, 5, 2, 3, 4 }, s.quick, "The slot without seeds gives way");
            farm.Market.Pick(100);
            Assert.AreEqual(5, s.selected, "Closed herbs cannot be taken");
            Assert.That(s.Valid());
        }

        [Test]
        public void BedsOpenOneAfterAnotherAndPayTheirPrice()
        {
            for (int bed = 0; bed < Beds.Expansions; bed++)
            {
                int plot = Beds.Starting + bed * Beds.PerBed, price = Beds.Price(bed);
                Assert.IsFalse(s.Unlocked(plot));
                s.stones = price - 1;
                Assert.AreEqual(Outcome.NoMoney, farm.Market.Expand());
                s.stones = price + 5;
                s.result = SeasonResult.FreePlay;
                Assert.AreEqual(Outcome.Expand, farm.Market.Expand());
                Assert.AreEqual(5, s.stones);
                Assert.IsTrue(s.Unlocked(plot + Beds.PerBed - 1));
            }
            Assert.AreEqual(Outcome.FullyOpen, farm.Market.Expand());
            Assert.AreEqual(Beds.Count, s.OpenPlots);
            var cells = Enumerable.Range(0, Beds.Count).Select(i => (Beds.X(i), Beds.Y(i))).ToArray();
            Assert.AreEqual(Beds.Count, cells.Distinct().Count(), "Every plot has its own place");
            for (int i = 0; i < Beds.Count; i++) Assert.AreEqual(i, Beds.At(Beds.X(i), Beds.Y(i)));
            Assert.AreEqual(-1, Beds.At(0, 0), "The plaza is no soil");
            Assert.That(s.Valid());
        }

        [Test]
        public void SkillsNeedTheirLevelTheirTargetAndTheirRest()
        {
            Assert.AreEqual(Outcome.NeedLevel, farm.Field.CastWind());
            Assert.AreEqual(Outcome.NeedLevel, farm.Field.CastRain());
            Assert.AreEqual(Outcome.NeedLevel, farm.Field.CastSow());
            Level(Field.SowLevel);
            foreach (var plot in s.plots) plot.Plant(-1);
            Assert.AreEqual(Outcome.NoRipe, farm.Field.CastWind());
            Assert.AreEqual(Outcome.NoDry, farm.Field.CastRain());
            Assert.AreEqual(0, s.windCooldown, "A spell without a target costs nothing");
            s.selected = 0;
            s.seeds[0] = 7;
            Assert.AreEqual(Outcome.Sow, farm.Field.CastSow());
            Assert.AreEqual(7, farm.Field.LastAmount);
            Assert.AreEqual(7, s.plots.Count(p => p.kind == 0));
            Assert.AreEqual(Outcome.Cooldown, farm.Field.CastSow());
            Assert.AreEqual(Outcome.Rain, farm.Field.CastRain());
            Assert.AreEqual(7, farm.Field.LastAmount);
            foreach (var plot in s.plots) if (plot.kind >= 0) plot.elapsed = 1000;
            foreach (var plot in s.plots) if (plot.kind >= 0) plot.elapsed = Herbs.All[plot.kind].Seconds;
            int before = s.harvests;
            Assert.AreEqual(Outcome.Wind, farm.Field.CastWind());
            Assert.AreEqual(before + 7, s.harvests);
            Assert.AreEqual(7, s.stock[0]);
            Assert.AreEqual(Outcome.Cooldown, farm.Field.CastWind());
            farm.Field.Cool(60);
            Assert.AreEqual(0, s.windCooldown + s.rainCooldown + s.sowCooldown);
            Assert.That(s.Valid());
        }

        [Test]
        public void UprootingFreesThePlotAndLosesTheSeed()
        {
            int seeds = s.SeedCount;
            Assert.AreEqual(Outcome.Uproot, farm.Field.Uproot(5));
            Assert.AreEqual(Stage.Empty, s.plots[5].Stage);
            Assert.AreEqual(seeds, s.SeedCount);
            Assert.AreEqual(0, s.StockCount);
            Assert.That(s.Valid());
        }

        [Test]
        public void OrderIsWonOnceAndTheNextOneAsksForMore()
        {
            s.stock = new int[Herbs.Count];
            s.stock[0] = s.stock[1] = s.stock[2] = 4;
            s.stones = 100;
            farm.Market.Sell();
            Assert.AreEqual(SeasonResult.Growing, s.result, "A bed is still missing");
            int stones = s.stones - Beds.Price(0);
            Assert.AreEqual(Outcome.Expand, farm.Market.Expand());
            Assert.AreEqual(SeasonResult.Won, s.result);
            Assert.AreEqual(stones + Market.Reward(1), s.stones);
            Assert.AreEqual(Outcome.None, farm.Field.Interact(Cell), "The garden waits for the player's choice");
            Assert.That(s.Valid());
            int sales = s.TargetSales, kinds = s.TargetKinds;
            s.NextOrder();
            Assert.AreEqual(2, s.order);
            Assert.AreEqual(0, s.TotalSold);
            Assert.Greater(s.TargetSales, sales);
            Assert.Greater(s.TargetKinds, kinds);
            Assert.IsFalse(s.GoalMet);
            Assert.That(s.IsPlaying && s.Valid());
            s.order = 1000;
            Assert.LessOrEqual(s.TargetKinds, 12);
            Assert.LessOrEqual(s.TargetBeds, Beds.Expansions);
        }

        [Test]
        public void RescueOnlyHelpsAnEmptyGardenWithoutMoney()
        {
            Assert.AreEqual(Outcome.NoRescue, farm.Market.Rescue());
            s.stones = 0;
            Array.Clear(s.seeds, 0, s.seeds.Length);
            Assert.AreEqual(Outcome.NoRescue, farm.Market.Rescue(), "Plants are still growing");
            foreach (var plot in s.plots) plot.Plant(-1);
            Assert.AreEqual(Outcome.Rescue, farm.Market.Rescue());
            Assert.AreEqual(2, s.seeds[0]);
            Assert.AreEqual(Outcome.NoRescue, farm.Market.Rescue());
            Assert.That(s.Valid());
        }

        [Test]
        public void FurnaceTakesTheCheapestHerbsThatAreGoodEnough()
        {
            int spirit = Array.FindIndex(Herbs.All, h => h.Rank == Rank.Spirit), rare = Array.FindIndex(Herbs.All, h => h.Rank == Rank.Heaven);
            s.stock[0] = 3;
            s.stock[spirit] = 2;
            s.stock[rare] = 1;
            Assert.AreEqual(Outcome.NoItems, new Farm(FarmState.NewGame()).Furnace.Make(Brew.Might));
            Assert.AreEqual(3, farm.Furnace.Available(Brew.Bloom));
            Assert.AreEqual(Outcome.Brew, farm.Furnace.Make(Brew.Bloom));
            Assert.AreEqual(3, s.stock[0], "Common herbs are too weak for this one");
            Assert.AreEqual(0, s.stock[spirit]);
            Assert.AreEqual(1, s.stock[rare]);
            int kind = s.plots[5].kind;
            float faster = farm.Field.Rate(kind);
            farm.Furnace.Tick(Furnace.Duration + 1);
            Assert.AreEqual(faster, farm.Field.Rate(kind) * 1.5f, .001f);
            int attack = farm.Hero.Attack;
            Assert.AreEqual(Outcome.Brew, farm.Furnace.Make(Brew.Might));
            Assert.AreEqual(1, s.stock[rare], "The rare one is never burnt while cheaper herbs are there");
            Assert.Greater(farm.Hero.Attack, attack * 1.25f);
            Assert.That(s.Valid());
        }

        // A thousand careless players press everything. Whatever they do, the save stays loadable.
        [Test]
        public void RandomPlayNeverBreaksTheSave()
        {
            var random = new Random(7);
            for (int round = 0; round < 12; round++)
            {
                s = FarmState.NewGame(null, (uint)random.Next(1, int.MaxValue));
                farm = new Farm(s);
                if (round > 5)
                {
                    // The later rounds start where the great demons come as well.
                    s.level = 12 + 37 * (round - 6);
                    s.traitPoints = Cultivator.PointsPerLevel * (s.level - 1);
                    s.health = farm.Hero.MaxHealth;
                    s.stones = 100000;
                }
                int raids = 0;
                for (int step = 0; step < 900; step++)
                {
                    farm.Tick((float)random.NextDouble() * 9);
                    switch (random.Next(23))
                    {
                        case 0: farm.Market.Buy(random.Next(Herbs.Count + 1) % s.OpenHerbs, random.Next(6)); break;
                        case 1: farm.Market.Sell(random.Next(-1, 9), random.Next(4)); break;
                        case 2: farm.Market.Expand(); break;
                        case 3: farm.Field.CastWind(); break;
                        case 4: farm.Field.CastRain(); break;
                        case 5: farm.Field.CastSow(); break;
                        case 6: farm.Hero.Raise((Trait)random.Next(6), random.Next(1, 6)); break;
                        case 7: if (random.Next(9) == 0) farm.Hero.Forget(); break;
                        case 8: farm.Furnace.Make((Brew)random.Next(4)); break;
                        case 9: farm.UsePill(); farm.Drink(); break;
                        case 10: farm.Meditate(); break;
                        case 11: farm.Market.Rescue(); farm.Market.SellSeed(random.Next(Herbs.Count), 2); break;
                        case 12: farm.Field.Uproot(random.Next(40)); break;
                        case 13: if (farm.Battle.CanSpawn) farm.Battle.Spawn(random.Next(-9, 9), 0); else farm.Battle.Lure(1, 1); break;
                        case 14: if (s.HasFoes) farm.Battle.Strike(s.foes[0].x, s.foes[0].y); break;
                        case 15: if (s.HasFoes) farm.Battle.Touch(s.foes[0]); break;
                        case 16: farm.Raid.Call(); break;
                        case 17: Raid.Mend(s, random.Next(-1, 31)); break;
                        case 18: if (random.Next(5) == 0) Raid.MendAll(s); break;
                        case 19: farm.Pharmacy.Buy((Medicine)random.Next(-1, Pharmacy.Count + 1), random.Next(2) == 0); break;
                        case 20: if (!farm.Tribulation.Enter() && !farm.Tribulation.Start()) farm.Tribulation.Leave(); break;
                        case 21: farm.Tribulation.Guard(); break;
                        default: farm.Field.Interact(random.Next(-1, 31)); break;
                    }
                    if (s.result == SeasonResult.Lost) s.Recover();
                    else if (s.result == SeasonResult.Won) { if (random.Next(2) == 0) s.NextOrder(); else s.result = SeasonResult.FreePlay; }
                    raids = Math.Max(raids, s.journey.raids);
                    if (!s.Valid()) Assert.Fail("Round " + round + ", step " + step);
                }
                Assert.Greater(s.Peak, 1);
                if (round > 5) Assert.Greater(raids, 0, "Round " + round);
            }
        }
    }
}
