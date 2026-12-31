using System;
using System.Linq;
using NUnit.Framework;

namespace CelestialFarm.Tests
{
    public class FarmTests
    {
        Farm farm;
        FarmState state;
        const int Cell = 1;

        [SetUp]
        public void Fresh()
        {
            state = FarmState.NewGame();
            farm = new Farm(state);
            Assert.That(state.Valid());
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        public void SeedWaterWaitHarvestSell(int kind)
        {
            state.selected = kind;
            int seeds = state.seeds[kind];
            var herb = Herbs.All[kind];
            var plot = state.plots[Cell];
            Assert.AreEqual(Outcome.Plant, farm.Interact(Cell));
            Assert.AreEqual(seeds - 1, state.seeds[kind]);
            farm.Tick(200);
            Assert.AreEqual(Stage.Dry, plot.Stage);
            Assert.AreEqual(0, plot.Progress);
            Assert.AreEqual(Outcome.Water, farm.Interact(Cell));
            farm.Tick(herb.Seconds / 2f);
            Assert.AreEqual(.5f, plot.Progress, .0001f);
            Assert.AreEqual(Outcome.Waiting, farm.Interact(Cell));
            farm.Tick(herb.Seconds / 2f);
            Assert.AreEqual(Stage.Ripe, plot.Stage);
            Assert.AreEqual(Outcome.Harvest, farm.Interact(Cell));
            Assert.AreEqual(herb.Experience, state.exp);
            Assert.AreEqual(herb.Points, state.score);
            Assert.AreEqual(1, state.stock[kind]);
            Assert.AreEqual(Stage.Empty, plot.Stage);
            Assert.AreEqual(Outcome.Sell, farm.Sell(kind));
            Assert.AreEqual(36 + herb.Price, state.stones);
            Assert.AreEqual(1, state.sold[kind]);
            Assert.AreEqual(Outcome.NoItems, farm.Sell(kind));
            Assert.That(state.Valid());
        }

        [Test]
        public void LockedCellsInvalidIndicesAndEmptyBagsAreSafe()
        {
            Assert.AreEqual(Outcome.Locked, farm.Interact(0));
            Assert.AreEqual(Outcome.Locked, farm.Interact(-1));
            Assert.AreEqual(Outcome.Locked, farm.Interact(15));
            Assert.AreEqual(Outcome.None, farm.Buy(4));
            Assert.AreEqual(Outcome.None, farm.Sell(-2));
            state.seeds[0] = 0;
            Assert.AreEqual(Outcome.NoSeeds, farm.Interact(Cell));
            Assert.AreEqual(Stage.Empty, state.plots[Cell].Stage);
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        public void SeedResaleDoesNotCountAsHarvestOrEarnPoints(int kind)
        {
            int before = state.seeds[kind];
            Assert.AreEqual(Outcome.Buy, farm.Buy(kind));
            Assert.AreEqual(Outcome.SellSeed, farm.SellSeed(kind));
            Assert.AreEqual(before, state.seeds[kind]);
            Assert.AreEqual(36 - Herbs.All[kind].Cost / 2, state.stones);
            Assert.AreEqual(0, state.TotalSold);
            Assert.AreEqual(0, state.exp);
            Assert.AreEqual(0, state.score);
            state.seeds[kind] = 0;
            Assert.AreEqual(Outcome.NoSeeds, farm.SellSeed(kind));
            Assert.AreEqual(Outcome.None, farm.SellSeed(3));
            Assert.IsTrue(state.Valid());
        }

        [Test]
        public void PurchaseAndTwoExpansionsNeverOverdrawOrDuplicateLand()
        {
            Assert.AreEqual(Outcome.NoMoney, farm.Expand());
            Assert.AreEqual(9, Enumerable.Range(0, 15).Count(state.Unlocked));
            state.stones = 150;
            Assert.AreEqual(Outcome.Expand, farm.Expand());
            Assert.AreEqual(12, Enumerable.Range(0, 15).Count(state.Unlocked));
            Assert.IsTrue(state.Unlocked(0));
            Assert.AreEqual(Outcome.Expand, farm.Expand());
            Assert.AreEqual(15, Enumerable.Range(0, 15).Count(state.Unlocked));
            Assert.AreEqual(Outcome.FullyOpen, farm.Expand());
            Assert.AreEqual(Outcome.NoMoney, farm.Buy(1));
            Assert.AreEqual(Outcome.NoMoney, farm.BuyPill());
            Assert.AreEqual(0, state.stones);
            state.stones = 24;
            Assert.AreEqual(Outcome.Buy, farm.Buy(2));
            Assert.AreEqual(3, state.seeds[2]);
            Assert.AreEqual(2, state.selected);
            Assert.AreEqual(Outcome.Buy, farm.BuyPill());
            Assert.AreEqual(2, state.pills);
            Assert.AreEqual(0, state.stones);
        }

        [Test]
        public void WindOnlyHarvestsRipePlotsAndCannotBeSpammed()
        {
            Assert.AreEqual(Outcome.NeedLevel, farm.CastWind());
            state.exp = 30;
            farm.Grow(20);
            Assert.AreEqual(Outcome.Wind, farm.CastWind());
            Assert.AreEqual(2, state.StockCount);
            Assert.AreEqual(Stage.Dry, state.plots[6].Stage);
            Assert.AreEqual(Outcome.Cooldown, farm.CastWind());
            farm.Tick(Farm.WindDelay);
            Assert.AreEqual(Outcome.NoRipe, farm.CastWind());
            Assert.AreEqual(0, state.windCooldown);
        }

        [Test]
        public void RainRespectsLevelAndDoesNotResetProgress()
        {
            state.exp = 99;
            Assert.AreEqual(Outcome.NeedLevel, farm.CastRain());
            state.exp = 100;
            Assert.AreEqual(Outcome.Rain, farm.CastRain());
            Assert.IsTrue(state.plots[6].watered);
            Assert.AreEqual(7, state.plots[8].elapsed);
            Assert.AreEqual(Outcome.Cooldown, farm.CastRain());
            farm.Tick(15);
            Assert.AreEqual(Outcome.NoDry, farm.CastRain());
            Assert.AreEqual(0, state.rainCooldown);
        }

        [Test]
        public void NoEnemiesBeforeFirstHarvestAndWardHasRange()
        {
            farm.Tick(100);
            Assert.AreEqual(28, state.threatIn);
            farm.Interact(12);
            farm.Tick(28);
            Assert.AreEqual(0, state.threatIn);
            state.hasSpirit = true;
            Assert.AreEqual(Outcome.Ward, farm.CastWard(false));
            Assert.IsTrue(state.hasSpirit);
            Assert.AreEqual(Outcome.Cooldown, farm.CastWard(true));
            farm.Tick(3);
            Assert.AreEqual(Outcome.Repel, farm.CastWard(true));
            Assert.IsFalse(state.hasSpirit);
            Assert.AreEqual(1, state.repelled);
            Assert.AreEqual(5, state.health);
        }

        [Test]
        public void MedicineClampsAndDoesNotWastePills()
        {
            Assert.AreEqual(Outcome.FullHealth, farm.UsePill());
            state.hasSpirit = true;
            Assert.AreEqual(Outcome.Hit, farm.Contact());
            Assert.AreEqual(Outcome.None, farm.Contact());
            Assert.AreEqual(Outcome.Heal, farm.UsePill());
            Assert.AreEqual(5, state.health);
            Assert.AreEqual(0, state.pills);
            state.health = 3;
            Assert.AreEqual(Outcome.NoPill, farm.UsePill());
        }

        [Test]
        public void DeathStopsClockAndRestartKeepsBestOnly()
        {
            farm.Interact(12);
            for (int i = 0; i < 5; i++)
            {
                farm.Tick(3);
                state.hasSpirit = true;
                Assert.AreEqual(Outcome.Hit, farm.Contact());
            }
            Assert.AreEqual(SeasonResult.Lost, state.result);
            float time = state.played;
            farm.Tick(50);
            Assert.AreEqual(time, state.played);
            Assert.AreEqual(Outcome.None, farm.UsePill());
            Assert.AreEqual(Outcome.None, farm.Sell());
            var next = FarmState.NewGame(state);
            Assert.AreEqual(2, next.season);
            Assert.AreEqual(5, next.health);
            Assert.AreEqual(0, next.score);
            Assert.AreEqual(state.score, next.best);
            Assert.IsTrue(state.Valid() && next.Valid());
        }

        [Test]
        public void SaleGoalRequiresEverySpeciesAndAnExpansion()
        {
            state.stock = new[] { 12, 1, 0 };
            farm.Sell();
            Assert.IsFalse(state.GoalMet);
            state.stock[2] = 1;
            farm.Sell();
            Assert.IsFalse(state.GoalMet);
            farm.Expand();
            Assert.AreEqual(SeasonResult.Won, state.result);
            Assert.AreEqual(Outcome.None, farm.Expand());
            state.result = SeasonResult.FreePlay;
            Assert.AreEqual(Outcome.Expand, farm.Expand());
            Assert.AreEqual(SeasonResult.FreePlay, state.result);
        }

        [Test]
        public void CompleteRunCanWinWithOnlyStarterSeedsAndLegalActions()
        {
            farm.Interact(12);
            farm.Interact(6);
            farm.Tick(30);
            farm.Interact(6);
            farm.Interact(8);
            Assert.AreEqual(2, state.Level);
            int[] kinds = { 0, 0, 0, 1, 1, 1, 2, 2, 0 };
            int n = 0;
            for (int i = 0; i < 15; i++)
            {
                if (!state.Unlocked(i)) continue;
                state.selected = kinds[n++];
                Assert.AreEqual(Outcome.Plant, farm.Interact(i));
                Assert.AreEqual(Outcome.Water, farm.Interact(i));
            }
            farm.Tick(30);
            Assert.AreEqual(Outcome.Wind, farm.CastWind());
            Assert.AreEqual(3, state.Level);
            Assert.AreEqual(12, state.StockCount);
            farm.Sell(0);
            farm.Sell(1);
            farm.Sell(2);
            Assert.AreEqual(Outcome.Expand, farm.Expand());
            Assert.AreEqual(SeasonResult.Growing, state.result);
            Assert.AreEqual(Outcome.Sell, farm.Sell());
            Assert.AreEqual(SeasonResult.Won, state.result);
            Assert.AreEqual(12, state.TotalSold);
            Assert.IsTrue(state.Valid());
        }

        [Test]
        public void RescueIsOnlyForAnEmptyGarden()
        {
            state.stones = 0;
            Array.Clear(state.seeds, 0, state.seeds.Length);
            Assert.AreEqual(Outcome.NoRescue, farm.Rescue());
            foreach (var p in state.plots) p.Plant(-1);
            state.stock[0] = 1;
            Assert.IsFalse(farm.NeedsRescue);
            state.stock[0] = 0;
            Assert.AreEqual(Outcome.Rescue, farm.Rescue());
            Assert.AreEqual(Outcome.NoRescue, farm.Rescue());
            Assert.AreEqual(Outcome.Plant, farm.Interact(Cell));
        }
    }
}
