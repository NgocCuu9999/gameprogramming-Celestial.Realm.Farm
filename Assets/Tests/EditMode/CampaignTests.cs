using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace CelestialFarm.Tests
{
    public sealed class CampaignTests
    {
        static Farm Reload(Farm f)
        {
            Assert.IsTrue(f.State.Valid(), "Playable before saving");
            string json = JsonUtility.ToJson(f.State);
            var s = JsonUtility.FromJson<FarmState>(json);
            Assert.IsTrue(s.Upgrade() && s.Valid(), "Playable after saving");
            return new Farm(s);
        }

        static void FinishChapter(Farm f, int chapter)
        {
            Assert.AreEqual(chapter, f.State.journey.chapter);
            Assert.IsTrue(f.Chronicle.Complete, "Chapter " + chapter);
            f.Chronicle.Advance();
            Assert.AreEqual(chapter + 1, f.State.journey.chapter);
        }

        static void BrewByHand(Farm f, Formula formula)
        {
            var a = f.Alchemy;
            Assert.IsTrue(a.Start(formula));
            for (int n = 0; n < 150 && a.Running; n++) a.Tick(.05f, a.Heat < a.Center);
            Assert.AreEqual(Batch.Perfect, a.Result);
        }

        [Test]
        public void TheFirstFiveChaptersArePlayableOnTheStartingSupplies()
        {
            var f = new Farm(FarmState.NewGame(null, 614));
            var s = f.State;
            Assert.AreEqual(Outcome.Harvest, f.Field.Interact(8));
            FinishChapter(f, 0);
            Arrays.Inscribe(s, 1, (int)Formation.Fire);
            f.Field.Interact(3);
            f.Field.Interact(4);
            Assert.IsTrue(Arrays.Has(s, Formation.Fire));
            FinishChapter(f, 1);
            BrewByHand(f, Formula.Beast);
            FinishChapter(f, 2);
            f.Pets.Forge(Relic.Sword);
            var foe = f.Battle.Spawn(Arrays.X(4), Arrays.Y(4), FoeRank.Common);
            Assert.IsTrue(f.Battle.Discharge());
            for (int i = 0; i < 6 && s.HasFoes; i++)
            {
                f.Battle.Tick(1.2f);
                f.Battle.Strike(foe.x, foe.y);
            }
            Assert.IsFalse(s.HasFoes);
            FinishChapter(f, 3);
            for (int i = 0; i < 3; i++) f.Pets.Feed(Spirit.Fox);
            FinishChapter(f, 4);
            Assert.GreaterOrEqual(s.journey.cores, 3);
            Assert.AreEqual(5, Reload(f).State.journey.chapter);
        }

        [Test]
        public void LevelOneThroughTwoHundredAndOneHasTenPlayableGates()
        {
            var f = new Farm(FarmState.NewGame(null, 615));
            int total = 0;
            string[] pills =
            {
                "Trúc Cơ Đan", "Kết Kim Đan", "Ngưng Anh Đan", "Hóa Thần Đan", "Luyện Hư Đan",
                "Hợp Thể Đan", "Đại Thừa Đan", "Độ Kiếp Đan", "Chân Tiên Đan", "Tiên Đế Đan"
            };
            for (int gate = 20; gate <= 200; gate += 20)
            {
                var s = f.State;
                for (int level = s.level; level <= gate; level++)
                    f.Hero.Gain(Cultivator.Need(level) - s.exp);
                Assert.AreEqual(gate, s.level);
                Assert.IsTrue(f.Hero.Waiting);
                Assert.IsFalse(f.Alchemy.Name(Formula.Ascent).EndsWith("Đan Đan"));
                Assert.AreEqual(pills[gate / 20 - 1], f.Alchemy.Name(Formula.Ascent));
                f.Ascension.Start();
                Assert.IsFalse(s.journey.Trial, "The pills of the earlier gates open nothing here");
                for (int k = 0; k < 3; k++) s.stock[k] += f.Alchemy.Need(Formula.Ascent, k);
                s.journey.cores += f.Alchemy.Need(Formula.Ascent, 3);
                BrewByHand(f, Formula.Ascent);
                Assert.AreEqual(2, f.Ascension.Pills, "One perfect batch is enough, with a spare one");
                f.Ascension.Start();
                Assert.IsTrue(s.journey.Trial);
                Assert.AreEqual(1, s.journey.gatePills[gate / 20 - 1]);
                total += f.Ascension.Waves;
                f = Reload(f);
                s = f.State;
                for (int n = 0; s.journey.Trial && n < 1000; n++)
                {
                    s.playerX = s.journey.strikeX < 0 ? 3 : -3;
                    f.Tick(.05f);
                }
                Assert.AreEqual(gate + 1, s.level);
                Assert.AreEqual(total, s.journey.escaped);
                Assert.IsTrue(f.State.Valid());
            }
            Assert.AreEqual(10, f.State.journey.breakthroughs);
            Assert.AreEqual(201, f.State.level);
            Assert.IsTrue(f.Hero.AtPeak);
            Assert.AreEqual(600, f.State.traitPoints);
            for (int i = 0; i < Herbs.Secret; i++) Assert.IsTrue(f.State.Opened(i), Herbs.All[i].Name);
            Reload(f);
        }

        [Test]
        public void ARelicFromTheTraderKeepsItsBonusWhenReforgedAndReequipped()
        {
            var s = PracticeGarden.Create(61);
            var f = new Farm(s);
            f.Events.Begin(Festival.Trader);
            int n = s.journey.rareItem, before = s.stones;
            var relic = (Relic)n;
            f.Events.Trade(3);
            f.Events.Trade(3);
            Assert.AreEqual(before - Phenomena.Price(3), s.stones);
            Assert.AreEqual(2, s.journey.Gear(relic));
            for (int i = 0; i < 5; i++) f.Pets.Forge(relic);
            Assert.AreEqual(6, s.journey.Gear(relic));
            f.Pets.Equip(relic);
            Assert.AreEqual(0, s.journey.Gear(relic));
            f = Reload(f);
            f.Pets.Equip(relic);
            Assert.AreEqual(6, f.State.journey.Gear(relic));
            f.Events.Tick(61);
            f.Events.Begin(Festival.Trader);
            Assert.AreNotEqual(n, f.State.journey.rareItem);
        }

        [Test]
        public void AnUprootedPlantReturnsWithItsAgeOrAsOneSeedWhenOccupied()
        {
            var f = new Farm(PracticeGarden.Create(201));
            var old = f.State.plots[2];
            double age = old.elapsed;
            int kind = old.kind, signs = old.signs;
            f.Field.Uproot(2);
            f = Reload(f);
            f.Ascension.Cast(Rite.Revive);
            var s = f.State;
            Assert.AreEqual(age, s.plots[2].elapsed, .0001);
            Assert.AreEqual(signs, s.plots[2].signs);
            Assert.AreEqual(kind, s.plots[2].kind);
            f.Field.Uproot(2);
            f.Field.Interact(2);
            int supply = s.seeds[kind];
            f.Ascension.Cast(Rite.Revive);
            Assert.AreEqual(supply, s.seeds[kind], "Cooldown blocks duplication");
            f.Ascension.Tick(61);
            f.Ascension.Cast(Rite.Revive);
            Assert.AreEqual(s.selected, s.plots[2].kind);
            Assert.AreEqual(supply + 1, s.seeds[kind]);
            f.Ascension.Tick(61);
            f.Ascension.Cast(Rite.Revive);
            Assert.AreEqual(supply + 1, s.seeds[kind]);
            Reload(f);
        }

        [Test]
        public void DisciplesOnlyUseTheAssignedSeedAndLeaveTheLastOne()
        {
            var f = new Farm(PracticeGarden.Create(201));
            var s = f.State;
            f.Chronicle.Found();
            f.Chronicle.Assign(0, Job.Garden);
            Assert.AreEqual(0, s.journey.Workers(Job.Garden));
            f.Chronicle.Recruit(0);
            f.Chronicle.Assign(0, Job.Garden);
            f.Market.Pick(203);
            f.Chronicle.SetSeed();
            f.Market.Pick(0);
            s.seeds[203] = 2;
            int main = s.seeds[0];
            f.Chronicle.Tick(31);
            Assert.AreEqual(203, s.plots[8].kind);
            Assert.IsTrue(s.plots[8].watered);
            Assert.AreEqual(1, s.seeds[203]);
            f.Chronicle.Tick(31);
            Assert.AreEqual(1, s.seeds[203]);
            Assert.AreEqual(-1, s.plots[27].kind);
            Assert.AreEqual(main, s.seeds[0]);
            Reload(f);
        }

        [Test]
        public void CatalystReservesTheBaseRecipeAndFoodNeverShortensMedicine()
        {
            var s = PracticeGarden.Create(61);
            var f = new Farm(s);
            s.stock[0] = f.Alchemy.Need(Formula.Ascent, 0);
            Assert.IsFalse(f.Alchemy.Enough(Formula.Ascent, 0));
            Assert.AreEqual(0, f.Alchemy.Spare(Formula.Ascent, 0));
            Assert.IsTrue(f.Alchemy.Enough(Formula.Ascent, 207));
            BrewByHand(f, Formula.Dew);
            float boosted = s.journey.focus;
            f.Field.Rest(300);
            f.Field.Interact(0);
            f.Field.Interact(2);
            Assert.AreEqual(boosted, s.journey.focus);
            Assert.AreEqual(boosted, s.journey.tea);
            Reload(f);
        }

        [Test]
        public void EveryCropAndGradeCanBePricedAndSoldTogether()
        {
            var s = PracticeGarden.Create(201);
            var f = new Farm(s);
            for (int i = 0; i < Herbs.Count; i++)
                for (int grade = 0; grade < 4; grade++)
                    Produce.Add(s, i, 3, grade);
            f = Reload(f);
            s = f.State;
            long expected = s.StockPrice;
            int stones = s.stones;
            Assert.AreEqual(Outcome.Sell, f.Market.Sell());
            Assert.AreEqual(Math.Min(FarmState.MaxStones, stones + expected), s.stones);
            Assert.AreEqual(0, s.StockCount);
            Assert.IsTrue(s.journey.grades.All(q => q == 0));
            Reload(f);
        }
    }
}
