using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace CelestialFarm.Tests
{
    public class JourneyTests
    {
        Farm f;
        FarmState s;
        Journey j => s.journey;

        [SetUp]
        public void Fresh() => Reset(1);

        void Reset(int level)
        {
            s = FarmState.NewGame(null, 241);
            s.level = level;
            s.traitPoints = (level - 1) * 3;
            f = new Farm(s);
            s.health = f.Hero.MaxHealth;
        }

        void Reload()
        {
            Assert.IsTrue(s.Valid(), "Save before reload");
            string json = JsonUtility.ToJson(s, true);
            Assert.Less(System.Text.Encoding.UTF8.GetByteCount(json), 128 * 1024);
            s = JsonUtility.FromJson<FarmState>(json);
            Assert.That(s.Upgrade() && s.Valid());
            f = new Farm(s);
        }

        [Test]
        public void UpgradeAddsOnlyEmptySlotsAndNewDefaultsToAnOldGarden()
        {
            Reset(62);
            s.version = 2;
            s.selected = 19;
            s.seeds[19] = 77;
            s.grown[6] = 203;
            s.stock[62] = 12;
            s.sold[5] = 9;
            s.plots[5].Plant(19, true, 10);
            var old = f.Battle.Spawn(1, 2);
            s.journey = null;
            Array.Resize(ref s.stock, 203);
            Array.Resize(ref s.grown, 203);
            Array.Resize(ref s.sold, 203);
            Array.Resize(ref s.seeds, 203);
            Assert.That(s.Upgrade());
            Reload();
            Assert.AreEqual(62, s.level);
            Assert.AreEqual(77, s.seeds[19]);
            Assert.AreEqual(203, s.grown[6]);
            Assert.AreEqual(12, s.stock[62]);
            Assert.AreEqual(9, s.sold[5]);
            Assert.AreEqual(19, s.plots[5].kind);
            Assert.AreEqual(old.health, s.foes[0].health);
            Assert.IsTrue(j.With(Spirit.Fox));
            Assert.IsFalse(s.Opened(Herbs.Secret));
            Assert.IsTrue(s.Opened(214));
            Assert.IsTrue(s.seeds.Skip(203).All(x => x == 0));
        }

        [Test]
        public void InvalidNewDataDoesNotBecomeAValidSave()
        {
            j.grades[4] = 1;
            Assert.IsFalse(s.Valid());
            j.grades[4] = 0;
            j.trialRound = 1;
            Assert.IsFalse(s.Valid());
            j.trialRound = 0;
            j.bond = null;
            Assert.IsFalse(s.Valid());
            Reset(1);
            s.version = 2;
            Assert.IsFalse(s.Upgrade());
        }

        [TestCase(0, 0)]
        [TestCase(1, 3)]
        [TestCase(2, 4)]
        [TestCase(3, 7)]
        [TestCase(4, 9)]
        [TestCase(5, 12)]
        public void EveryPatternWorksAcrossAllBedDirections(int type, int row)
        {
            Reset(5);
            s.expansions = 7;
            foreach (var p in s.plots) p.Plant(-1);
            Arrays.Inscribe(s, row, type);
            Assert.AreEqual(-1, Arrays.Pattern(s, row), "Dry lines have no magic");
            Assert.AreEqual(Outcome.Rain, f.Field.CastRain());
            Assert.AreEqual(type, Arrays.Pattern(s, row));
            Assert.That(Arrays.Protect(s, row));
            f.Field.Rest(400);
            Assert.AreEqual(Outcome.NoRipe, f.Field.CastWind());
            Reload();
            Assert.IsTrue(Arrays.Reserved(s, Arrays.At(row, 0)));
            Assert.That(Arrays.Protect(s, row));
            Assert.AreEqual(Outcome.Wind, f.Field.CastWind());
            Assert.AreEqual(3, f.Field.LastAmount);
            Assert.IsFalse(Arrays.Has(s, (Formation)type));
            Assert.AreEqual(1 << type, j.learnedArrays);
            Reload();
        }

        [Test]
        public void AMountainShieldKeepsEveryPlantFromBeingEaten()
        {
            Reset(20);
            s.expansions = 1;
            foreach (var p in s.plots) p.Plant(-1);
            s.plots[0].Plant(0, true, 30);
            s.plots[1].Plant(0, true, 4);
            s.plots[2].Plant(0, true, 1);
            Assert.IsTrue(f.Field.Bite(0));
            Assert.AreEqual(22, s.plots[0].elapsed, .01);
            Assert.IsTrue(f.Field.Bite(1));
            Assert.AreEqual(0, s.plots[1].elapsed, .01, "A bite never costs more than there is");
            Assert.IsFalse(f.Field.Bite(2), "Seedlings are too small");
            Assert.IsFalse(f.Field.Bite(3), "Nothing grows there");
            Arrays.Inscribe(s, 6, (int)Formation.Shield);
            for (int i = 9; i < 12; i++) s.plots[i].watered = true;
            Assert.IsTrue(Arrays.Has(s, Formation.Shield));
            Assert.IsFalse(f.Field.Edible(0), "The formation protects the whole garden, not its own line only");
            Assert.IsFalse(f.Field.Bite(0));
            Assert.AreEqual(22, s.plots[0].elapsed, .01);
        }

        [Test]
        public void StarterPuzzleCanBeCompletedWithOneSeedAndRefusesOverwrite()
        {
            var before = s.seeds.ToArray();
            Arrays.Inscribe(s, 1, 0);
            Assert.AreEqual(before[1] - 1, s.seeds[1]);
            f.Field.Interact(3);
            f.Field.Interact(4);
            Assert.That(Arrays.Has(s, Formation.Fire));
            int left = s.SeedCount;
            Arrays.Inscribe(s, 1, 5);
            Assert.AreEqual(left, s.SeedCount);
            var near = f.Battle.Spawn(-6, .2f);
            var far = f.Battle.Spawn(7, 1);
            Assert.IsTrue(f.Battle.Discharge());
            Assert.Less(near.health, near.MaxHealth);
            Assert.AreEqual(far.MaxHealth, far.health);
            Assert.IsFalse(f.Battle.Discharge());
            Reload();
        }

        [Test]
        public void AFlowerRemembersItsNeighbourWhenTheFirstOneIsPicked()
        {
            s.plots[1].Plant(1, true, 90);
            s.plots[2].Plant(2, true, 20);
            f.Field.Interact(1);
            Assert.That(s.Opened(215));
            Assert.AreEqual(2, s.seeds[215]);
            Assert.AreNotEqual(0, s.plots[2].signs & 1);
            Assert.AreEqual(Outcome.NeedLevel, f.Market.Buy(216));
            s.stones = 999;
            Assert.AreEqual(Outcome.Buy, f.Market.Buy(215));
            Assert.AreEqual(215, s.selected);
            Reload();
        }

        [Test]
        public void TwelveRecipesHaveRealWorldTriggers()
        {
            int[] pairs = { 1, 2, 211, 203, 207, 3, 215, 216, 0 };
            for (int i = 0; i < 9; i++) s.plots[i].Plant(pairs[i], true, 0);
            j.tame |= 1 << (int)Spirit.Bee;
            j.party = 1 << (int)Spirit.Bee;
            s.clock = 1.8 * Almanac.DaySeconds;
            s.weather = (int)Weather.Heat;
            f.Events.Begin(Festival.BloodMoon);
            f.Field.Lineage.Observe();
            int marks = s.plots.Aggregate(0, (m, p) => m | p.signs);
            s.plots[0].Plant(205, true);
            s.weather = (int)Weather.Snow;
            s.plots[3].Plant(1, true);
            s.plots[4].Plant(0, true);
            s.plots[5].Plant(1, true);
            f.Field.Lineage.Observe();
            Lineage.StrikePlant(s, Lineage.LightningMark, 0, 0, 20);
            Lineage.StrikePlant(s, Lineage.DemonMark, 0, 0, 20);
            marks |= s.plots.Aggregate(0, (m, p) => m | p.signs);
            Assert.AreEqual(4095, marks);
            for (int i = 0; i < 12; i++)
            {
                s.plots[0].Plant(0, true, 60);
                s.plots[0].signs = 1 << i;
                f.Field.Lineage.Gather(s.plots[0], 1);
                Assert.IsTrue(s.Opened(Herbs.Secret + i));
            }
            Assert.AreEqual(12, Journey.Bits(j.discoveries));
            Reload();
        }

        [Test]
        public void BetterProduceSellsForMoreAndIsNotWastedByTheStove()
        {
            for (int n = 0; n < 4; n++) Produce.Add(s, 0, 2, n);
            long price = s.StockPrice;
            Assert.AreEqual(120, price);
            f.Furnace.Make(Brew.Might);
            Assert.AreEqual(0, Produce.Qty(s, 0, 0));
            Assert.AreEqual(1, Produce.Qty(s, 0, 1));
            Assert.AreEqual(2, Produce.Qty(s, 0, 3));
            int before = s.stones;
            long expected = s.StockPrice;
            f.Market.Sell(-1);
            Assert.AreEqual(before + expected, s.stones);
            Assert.That(j.grades.All(v => v == 0));
            Reload();
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(4)]
        [TestCase(5)]
        public void BatchMustBeSealedOnceAndMasteredBeforeAutomation(int index)
        {
            Formula recipe = (Formula)index;
            for (int n = 0; n < 3; n++) s.stock[n] = 40;
            j.cores = 50;
            var a = f.Alchemy;
            Assert.That(!a.Start(recipe, -1, true));
            Assert.That(a.Start(recipe, 0));
            Assert.AreEqual(Batch.None, a.Seal());
            a.Cancel();
            Assert.AreEqual(40, s.stock[0]);
            Assert.That(a.Start(recipe));
            a.Tick(10, false);
            Assert.AreEqual(Batch.Failed, a.Result);
            for (int i = 0; i < 3; i++)
            {
                Assert.IsTrue(a.Start(recipe, 0));
                for (int t = 0; t < 360 && a.Running; t++) a.Tick(.02f, a.Heat < a.Center);
                Assert.AreEqual(Batch.Perfect, a.Result);
                Assert.AreEqual(Batch.None, a.Seal());
            }
            Assert.AreEqual(3, j.perfect);
            Reload();
            Assert.That(f.Alchemy.Start(recipe, -1, true));
            Assert.AreEqual(4, j.mixed);
            Assert.AreEqual(7, j.pillsMade);
            Assert.AreEqual(1, j.failed);
            Reload();
        }

        [Test]
        public void ATrialNeedsAPillAndPeaceAndCanResumeAfterClosing()
        {
            Reset(20);
            f.Hero.Gain(Cultivator.Need(20) + 31);
            f.Hero.Gain(57);
            Assert.That(f.Hero.Waiting);
            Assert.AreEqual(88, j.gateReserve);
            Assert.IsFalse(f.Ascension.Ready);
            j.gatePills[1] = 9;
            StringAssert.Contains("Trúc Cơ Đan", f.Ascension.Start());
            Assert.IsFalse(j.Trial, "Only the pill of the next realm opens this gate");
            j.gatePills[0] = 2;
            f.Battle.Spawn(0, 0);
            f.Ascension.Start();
            Assert.That(!j.Trial && j.gatePills[0] == 2);
            s.foes.Clear();
            j.raid = RaidPhase.Warning;
            f.Ascension.Start();
            Assert.That(!j.Trial && j.gatePills[0] == 2);
            j.raid = RaidPhase.None;
            f.Ascension.Start();
            Assert.AreEqual(1, j.gatePills[0]);
            Assert.That(j.Trial && !f.Battle.CanSpawn);
            f.Field.Rest(15000);
            Assert.AreEqual(1, j.trialRound);
            Reload();
            for (int i = 0; i < 12 && j.Trial; i++) f.Ascension.Tick(3);
            Assert.AreEqual(20, s.level);
            Assert.That(s.IsPlaying && f.Hero.Waiting && s.health > 0 && !j.Trial);
            f.Ascension.Start();
            int waves = f.Ascension.Waves;
            for (int i = 0; i < 12 && j.Trial; i++)
            {
                if (!j.trialHit) s.playerX *= -1;
                f.Ascension.Tick(3);
            }
            Assert.AreEqual(waves, j.escaped);
            Assert.AreEqual(21, s.level);
            Assert.AreEqual(88, s.exp);
            Assert.AreEqual(0, j.gateReserve);
            Assert.AreEqual(0, j.gatePills[0]);
            Assert.AreEqual(9, f.Ascension.Pills, "The pill of the second gate was kept for it");
            Reload();
        }

        [TestCase(PathKind.Sword)]
        [TestCase(PathKind.Elixir)]
        [TestCase(PathKind.Wood)]
        [TestCase(PathKind.Array)]
        [TestCase(PathKind.Beast)]
        public void PathBranchesAndRespecRespectTheirCost(PathKind kind)
        {
            f.Ascension.Follow(kind);
            Assert.AreEqual(PathKind.None, j.path);
            Reset(36);
            f.Ascension.Follow(kind);
            Assert.AreEqual(kind, j.path);
            Assert.That(!f.Ascension.CanLearn(2));
            f.Ascension.Learn(0);
            Assert.IsFalse(f.Ascension.CanLearn(3));
            foreach (int i in new[] { 2, 3, 1 }) f.Ascension.Learn(i);
            Assert.AreEqual(15, j.skills);
            f.Ascension.Technique();
            Assert.Greater(j.techniqueTime, 0);
            Assert.AreEqual(0, f.Ascension.SkillPoints);
            PathKind next = kind == PathKind.Sword ? PathKind.Beast : PathKind.Sword;
            f.Ascension.Follow(next);
            Assert.AreEqual(kind, j.path);
            j.changes = 1;
            f.Ascension.Follow(next);
            Assert.AreEqual(next, j.path);
            Assert.AreEqual(0, j.changes);
            Assert.AreEqual(4, f.Ascension.SkillPoints);
            Reload();
        }

        [Test]
        public void TenPowersArePlayableAtPeak()
        {
            Reset(201);
            var a = f.Ascension;
            a.Cast(Rite.Flight);
            Assert.That(j.mounted);
            a.Cast(Rite.Blades);
            a.Cast(Rite.Clone);
            a.Cast(Rite.Sky, Weather.Snow);
            Assert.Greater(j.blades + j.copy, 0);
            Assert.AreEqual(Weather.Snow, f.Sky.Weather);
            a.Cast(Rite.Field);
            f.Field.Rest(35);
            int before = s.harvests;
            a.Cast(Rite.Field);
            Assert.AreEqual(before + 1, s.harvests);
            a.Cast(Rite.Union);
            Assert.Greater(j.fusion, 0);
            f.Field.Uproot(4);
            int count = s.seeds[2];
            a.Cast(Rite.Revive);
            Assert.AreEqual(count, s.seeds[2]);
            Assert.AreEqual(2, s.plots[4].kind);
            Assert.IsTrue(s.plots[4].watered);
            f.Battle.Spawn(6, 2);
            a.Cast(Rite.Storm);
            Assert.AreEqual(1, f.Battle.Hits.Count);
            a.Cast(Rite.Time);
            Assert.GreaterOrEqual(j.haste, 45);
            a.Cast(Rite.Sect);
            Assert.That(j.founded);
            for (int i = 0; i < 3; i++)
            {
                f.Chronicle.Recruit(i);
                f.Chronicle.Assign(i, (Job)(i + 1));
            }
            s.stock[0] = 3;
            int pills = s.pills;
            f.Chronicle.Tick(31);
            Assert.AreEqual(pills + 3, s.pills);
            Assert.AreEqual(1, s.stock[0]);
            Assert.That(s.plots[5].Stage == Stage.Ripe);
            Reload();
        }

        [Test]
        public void FoxEvolvesAndPartyAndGearHaveSlotLimits()
        {
            Reset(60);
            j.ore = j.cores = j.nectar = 50;
            for (int n = 0; n < 15; n++) f.Pets.Feed(Spirit.Fox);
            Assert.AreEqual(9, Companions.Level(s, Spirit.Fox));
            f.Ascension.Follow(PathKind.Beast);
            f.Ascension.Learn(0);
            f.Ascension.Learn(2);
            foreach (Spirit pet in Enum.GetValues(typeof(Spirit))) if (pet != Spirit.Fox)
            {
                f.Pets.Tame(pet);
                f.Pets.Toggle(pet);
            }
            Assert.AreEqual(63, j.tame);
            Assert.AreEqual(3, Journey.Bits(j.party));
            foreach (Relic relic in Enum.GetValues(typeof(Relic))) f.Pets.Forge(relic);
            Assert.AreEqual(3, Journey.Bits(j.equipped));
            var foe = f.Battle.Spawn(-3, -3);
            Assert.That(f.Battle.Assist());
            Assert.Less(foe.health, foe.MaxHealth);
            Reload();
        }

        [Test]
        public void TheEventBagDoesNotRepeatAndAClosedGameCannotSpendItsTimer()
        {
            Reset(6);
            s.harvests = 1;
            for (int i = 0; i < 7; i++)
            {
                f.Events.Tick(200);
                Assert.AreNotEqual(Festival.None, j.festival);
                Assert.AreEqual(i + 1, Journey.Bits(j.eventsSeen));
                float left = j.eventLeft;
                LocalStore.CatchUp(s, 1000000);
                Assert.AreEqual(left, j.eventLeft);
                f.Events.Tick(100);
                Assert.AreEqual(Festival.None, j.festival);
                Reload();
            }
            f.Events.Tick(100);
            Assert.AreEqual(1, Journey.Bits(j.eventBag));
        }

        [Test]
        public void MerchantVisitorAndMeteorOnlyPayOnce()
        {
            s.harvests = 1;
            s.stones = 200;
            f.Events.Begin(Festival.Trader);
            f.Events.Trade(0);
            f.Events.Trade(0);
            Assert.AreEqual(100, s.stones);
            Assert.AreEqual(1, Journey.Bits(j.discoveries));
            f.Events.Tick(65);
            f.Events.Begin(Festival.Visitor);
            f.Events.Visit();
            f.Events.Visit();
            Assert.AreEqual(2, Journey.Bits(j.tame));
            Assert.AreEqual(0, j.nectar);
            f.Events.Tick(65);
            f.Events.Begin(Festival.Meteor);
            f.Events.Collect();
            Assert.AreEqual(0, j.ore);
            s.playerX = Phenomena.MeteorX;
            s.playerY = Phenomena.MeteorY;
            f.Events.Collect();
            f.Events.Collect();
            Assert.AreEqual(6, j.ore);
            Reload();
        }

        [Test]
        public void SeasonBossOnlyPaysOnceAndGrantsCollectionReward()
        {
            Reset(5);
            for (int season = 0; season < 4; season++)
            {
                s.clock = season * 360 + 2;
                var boss = f.Battle.Challenge(0, 0);
                Assert.AreEqual(season + 1, boss.boss);
                Assert.IsFalse(f.Battle.CanSpawn);
                Reload();
                f.Battle.Volley(1000);
                Assert.AreEqual(0, s.foes.Count);
                Assert.IsFalse(f.Battle.CanDuel);
            }
            Assert.AreEqual(15, j.bosses);
            Assert.AreEqual(4, j.gatePills[0]);
            Assert.That(f.Chronicle.Earned(8));
            int ore = j.ore;
            f.Chronicle.Claim(8);
            f.Chronicle.Claim(8);
            Assert.AreEqual(ore + 3, j.ore);
            Reload();
        }

        [Test]
        public void PetsEatTheCheapestHerbAndLeaveTheRest()
        {
            // The dear herb lies first in the basket.
            int dear = 40, cheap = Herbs.Classic;
            Assert.Less(Herbs.All[cheap].Price, Herbs.All[dear].Price);
            Array.Clear(s.stock, 0, s.stock.Length);
            Produce.Add(s, dear, 2, 0);
            Produce.Add(s, cheap, 1, 0);
            Assert.AreEqual(cheap, Produce.Cheapest(s));
            f.Pets.Feed(Spirit.Fox);
            Assert.AreEqual(0, s.stock[cheap]);
            Assert.AreEqual(2, s.stock[dear]);
            f.Pets.Feed(Spirit.Fox);
            Assert.AreEqual(1, s.stock[dear]);
            Assert.AreEqual(2, j.fed);
            Reload();
        }

        [Test]
        public void AContestRanksTheBestBatchAndPaysEveryPlaceOnce()
        {
            s.harvests = 1;
            Assert.That(f.Events.Begin(Festival.Contest));
            int stones = s.stones, score = s.score, incense = j.incense;
            int[] marks = Enumerable.Range(0, 3).Select(i => Phenomena.Rival(s, i)).ToArray();
            Assert.That(marks[0] < marks[1] && marks[1] < marks[2] && marks[2] < 100);
            Assert.AreEqual(4, Phenomena.Place(s));
            Phenomena.Judge(s, marks[0]);
            Assert.AreEqual(4, Phenomena.Place(s), "A draw goes to the rival");
            Assert.AreEqual(1, j.ore, "Taking part");
            Phenomena.Judge(s, marks[1] + 1);
            Assert.AreEqual(2, Phenomena.Place(s));
            Assert.AreEqual(3, j.ore);
            Phenomena.Judge(s, marks[0] + 1);
            Assert.AreEqual(marks[1] + 1, j.contestBest, "A worse batch changes nothing");
            Assert.AreEqual(0, j.contests);
            Phenomena.Judge(s, 100);
            Phenomena.Judge(s, 100);
            Assert.AreEqual(1, Phenomena.Place(s));
            Assert.AreEqual(4, j.ore);
            Assert.AreEqual(stones + 200, s.stones);
            Assert.AreEqual(score + 400, s.score);
            Assert.AreEqual(incense + 1, j.incense);
            Assert.AreEqual(1, j.contests);
            Assert.That(f.Chronicle.Earned(9));
            Reload();
            Assert.AreEqual(100, j.contestBest);
            f.Events.Tick(70);
            Assert.AreEqual(Festival.None, j.festival);
            Phenomena.Judge(s, 100);
            Assert.AreEqual(4, j.ore, "Nobody judges after the contest");
            Assert.That(f.Events.Begin(Festival.Contest));
            Assert.AreEqual(0, j.contestBest);
            Assert.AreEqual(4, Phenomena.Place(s));
        }

        [Test]
        public void OnlyABatchMadeByHandIsJudged()
        {
            for (int n = 0; n < 3; n++) s.stock[n] = 40;
            j.cores = 50;
            j.mastery[(int)Formula.Beast] = Alchemy.Mastery;
            f.Events.Begin(Festival.Contest);
            Assert.That(f.Alchemy.Start(Formula.Beast, -1, true));
            Assert.AreEqual(0, j.contestBest);
            Assert.That(f.Alchemy.Start(Formula.Beast));
            f.Alchemy.Tick(10, false);
            Assert.AreEqual(Batch.Failed, f.Alchemy.Result);
            Assert.AreEqual(0, j.contestBest);
            Assert.That(f.Alchemy.Start(Formula.Beast, 0));
            for (int t = 0; t < 400 && f.Alchemy.Running; t++) f.Alchemy.Tick(.02f, f.Alchemy.Heat < f.Alchemy.Center);
            Assert.AreEqual(Batch.Perfect, f.Alchemy.Result);
            Assert.AreEqual(f.Alchemy.Points, j.contestBest);
            // A steady hand and a common herb as catalyst are enough for the first place at any contest.
            Assert.Greater(f.Alchemy.Points, 82);
            for (j.eventCycle = 0; j.eventCycle < 13; j.eventCycle++) Assert.LessOrEqual(Phenomena.Rival(s, 2), 82);
            Reload();
        }

        [Test]
        public void TheTraderKeepsOneOfferAndShowsAnotherNextTime()
        {
            s.harvests = 1;
            s.stones = 500;
            f.Events.Begin(Festival.Trader);
            int offer = f.Events.Offer;
            for (int season = 1; season < 5; season++)
            {
                s.clock = season * Almanac.SeasonDays * Almanac.DaySeconds + 2;
                Assert.AreEqual(offer, f.Events.Offer);
            }
            f.Events.Trade(0);
            Assert.AreEqual(2, s.seeds[offer]);
            Reload();
            Assert.AreEqual(offer, f.Events.Offer);
            f.Events.Tick(70);
            f.Events.Begin(Festival.Trader);
            Assert.AreNotEqual(offer, f.Events.Offer);
        }

        [Test]
        public void PowersRunOutDuringARest()
        {
            Reset(201);
            f.Ascension.Cast(Rite.Blades);
            f.Ascension.Cast(Rite.Clone);
            f.Ascension.Cast(Rite.Time);
            Assert.Greater(f.Sky.UntilTurn, 45);
            Assert.AreEqual(Outcome.Meditate, f.Meditate());
            Assert.AreEqual(0, j.blades + j.copy + j.haste);
            Assert.AreEqual(0, f.Ascension.Wait(Rite.Blades));
            Reload();
        }

        [Test]
        public void TheFallenStoneCoversNoPlot()
        {
            for (int i = 0; i < Beds.Count; i++)
                Assert.IsTrue(Math.Abs(Arrays.X(i) - Phenomena.MeteorX) > 1.2f || Math.Abs(Arrays.Y(i) - Phenomena.MeteorY) > .95f, "Plot " + i);
        }
    }
}
