using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace CelestialFarm.Tests
{
    // Great demons, what they destroy, spirit crystals and the medicine that is for sale.
    public class RaidTests
    {
        Farm f;
        FarmState s;
        Journey j => s.journey;

        [SetUp]
        public void Fresh() => Reset(30);

        void Reset(int level, uint seed = 77)
        {
            s = FarmState.NewGame(null, seed);
            s.level = level;
            s.traitPoints = (level - 1) * Cultivator.PointsPerLevel;
            s.harvests = 1;
            f = new Farm(s);
            s.health = f.Hero.MaxHealth;
        }

        void Reload()
        {
            Assert.IsTrue(s.Valid(), "Save before reload");
            s = JsonUtility.FromJson<FarmState>(JsonUtility.ToJson(s));
            Assert.IsTrue(s.Upgrade() && s.Valid(), "Save after reload");
            f = new Farm(s);
        }

        // Nobody walks in these tests, so the demons never reach the hero.
        void Until(RaidPhase phase, float limit = 500)
        {
            for (float t = 0; j.raid != phase && t < limit; t += .5f) f.Tick(.5f);
            Assert.AreEqual(phase, j.raid);
        }

        void Begin()
        {
            j.raidIn = 0;
            Until(RaidPhase.Assault);
        }

        [TestCase(10)]
        [TestCase(20)]
        [TestCase(41)]
        [TestCase(100)]
        [TestCase(201)]
        public void FourOrFiveDemonsAboveTheHeroComeTogether(int level)
        {
            var sizes = new HashSet<int>();
            for (uint seed = 1; seed < 15; seed++)
            {
                Reset(level, seed * 2654435761u);
                j.raidIn = 0;
                Until(RaidPhase.Warning);
                Assert.IsFalse(s.HasFoes, "First there is a warning");
                Assert.IsFalse(f.Battle.CanSpawn, "Nobody else comes meanwhile");
                Until(RaidPhase.Assault);
                sizes.Add(s.foes.Count);
                Assert.AreEqual(1, s.foes.Count(foe => foe.raid == 2), "One leads them");
                foreach (var foe in s.foes)
                {
                    Assert.Greater(foe.raid, 0);
                    Assert.That(foe.level - level, Is.InRange(4, 5));
                    Assert.AreEqual(foe.MaxHealth, foe.health);
                    float dx = foe.x - s.playerX, dy = foe.y - s.playerY;
                    Assert.Greater(dx * dx + dy * dy, 9, "Not right beside the hero");
                }
                Assert.IsTrue(s.Valid());
            }
            CollectionAssert.AreEquivalent(new[] { 4, 5 }, sizes);
        }

        [Test]
        public void TheyLeaveBeginnersAndWatchersAlone()
        {
            Reset(Raid.From - 1);
            for (int i = 0; i < 1500; i++)
            {
                f.Tick(1);
                Assert.AreEqual(RaidPhase.None, j.raid);
            }
            StringAssert.StartsWith("Chưa", f.Raid.Call());
            Reset(Raid.From);
            f.Battle.Quiet = true;
            float wait = j.raidIn;
            for (int i = 0; i < 400; i++) f.Tick(1);
            Assert.AreEqual(wait, j.raidIn, "The clock stands still while nobody plays");
            f.Battle.Quiet = false;
            Until(RaidPhase.Warning);
        }

        [Test]
        public void AFastVictoryPaysCrystalsAndABonusAndNothingBreaks()
        {
            Begin();
            int expected = s.foes.Sum(Raid.Crystals);
            Assert.Greater(expected, 4);
            f.Battle.Volley(1000);
            Assert.AreEqual(RaidPhase.None, j.raid);
            Assert.AreEqual(expected + Raid.CleanBonus, j.crystals);
            Assert.AreEqual(1, j.raidWins);
            Assert.AreEqual(0, Raid.Ruined(s));
            Assert.IsFalse(j.furnaceDown);
            Assert.AreEqual(Outcome.None, Raid.MendAll(s), "Nothing to repair");
            Assert.GreaterOrEqual(j.raidIn, Raid.Wait);
            Reload();
        }

        [Test]
        public void OnlyGreatDemonsCarrySpiritCrystals()
        {
            s.clock = 2;
            foreach (FoeRank rank in Enum.GetValues(typeof(FoeRank)))
            {
                f.Battle.Spawn(0, 0, rank);
                f.Battle.Volley(1000);
            }
            Assert.IsNotNull(f.Battle.Challenge(0, 0));
            f.Battle.Volley(1000);
            Assert.AreEqual(6, s.repelled);
            Assert.AreEqual(0, j.crystals);
            Assert.AreEqual(1, j.gatePills[1], "The lord of the season carries a gate pill instead");
        }

        [Test]
        public void WhoeverStillStandsBreaksSomethingRecoversAndStrikesHarder()
        {
            s.expansions = 3;
            for (int i = 0; i < s.OpenPlots; i++) s.plots[i].Plant(i % 3, true, 1);
            var broken = new List<int>();
            f.Raid.Smashed += (foe, plot) => broken.Add(plot);
            Begin();
            int count = s.foes.Count;
            foreach (var foe in s.foes) foe.health = 1;
            int[] attacks = s.foes.Select(foe => foe.Attack).ToArray();
            Until(RaidPhase.Fury);
            Assert.AreEqual(count, broken.Count);
            Assert.AreEqual(1, broken.Count(at => at < 0), "The leader goes for the furnace");
            Assert.IsTrue(j.furnaceDown);
            Assert.AreEqual(count - 1, Raid.Ruined(s));
            foreach (int at in broken.Where(at => at >= 0))
            {
                Assert.AreEqual(Stage.Ruined, s.plots[at].Stage);
                Assert.AreEqual(-1, s.plots[at].kind, "The plant is gone");
            }
            for (int i = 0; i < count; i++)
            {
                var foe = s.foes[i];
                Assert.IsTrue(foe.fury);
                Assert.AreEqual(Raid.Recovered, (float)foe.health / foe.MaxHealth, .01f, "Nearly full again");
                Assert.AreEqual(Raid.Rage, (float)foe.Attack / attacks[i], .02f);
            }
            Assert.That(j.raidLeft, Is.InRange(Raid.Length(RaidPhase.Fury) - 1, Raid.Length(RaidPhase.Fury)), "One more term");
            Reload();
            Assert.AreEqual(RaidPhase.Fury, j.raid, "A raid survives closing the game");
            Assert.IsTrue(j.furnaceDown && s.foes.All(foe => foe.fury));
            int expected = s.foes.Sum(Raid.Crystals);
            f.Battle.Volley(1000);
            Assert.AreEqual(expected, j.crystals, "Crystals, but no bonus any more");
            Assert.AreEqual(0, j.raidWins);
            Assert.AreEqual(RaidPhase.None, j.raid);
            Assert.AreEqual(count - 1, Raid.Ruined(s), "The ruins stay until they are repaired");
        }

        [Test]
        public void WhenTheSecondTermIsOverTheyWalkOffLaughing()
        {
            List<Foe> gone = null;
            f.Raid.Left += foes => gone = foes;
            Begin();
            int count = s.foes.Count;
            Until(RaidPhase.Fury);
            Assert.IsNull(gone);
            Until(RaidPhase.None);
            Assert.AreEqual(count, gone.Count);
            Assert.AreEqual(2, gone[0].raid, "The leader speaks first");
            Assert.IsFalse(s.HasFoes);
            Assert.AreEqual(0, j.crystals);
            Assert.GreaterOrEqual(j.raidIn, Raid.Wait);
            Reload();
        }

        [Test]
        public void TheTauntsAreManyAndShort()
        {
            CollectionAssert.Contains(Taunts.Parting, "Đồ gà, có thế cũng không làm được!");
            CollectionAssert.Contains(Taunts.Parting, "Kiếp sau tu luyện lại cho tốt đi!");
            Assert.GreaterOrEqual(Taunts.Parting.Length, 10);
            var all = Taunts.Parting.Concat(Taunts.Furnace).Concat(Taunts.Field).Concat(Taunts.Victory).ToArray();
            CollectionAssert.AllItemsAreUnique(all);
            foreach (string line in all) Assert.That(line.Length, Is.InRange(8, 64), line);
            for (int n = -30; n < 30; n++) CollectionAssert.Contains(Taunts.Field, Taunts.Pick(Taunts.Field, n));
        }

        [Test]
        public void AShieldSavesOnePlotAndHalfOfTheGardenAlwaysStays()
        {
            int Broken(bool shield)
            {
                Reset(30, 4242);
                s.expansions = 7;
                foreach (var plot in s.plots) plot.Plant(-1);
                if (shield)
                {
                    Arrays.Inscribe(s, 6, (int)Formation.Shield);
                    for (int i = 9; i < 12; i++) s.plots[i].watered = true;
                }
                Assert.AreEqual(shield, Arrays.Has(s, Formation.Shield));
                Begin();
                Until(RaidPhase.Fury);
                return Raid.Ruined(s);
            }

            Assert.AreEqual(Broken(false) - 1, Broken(true));
            Reset(30);
            for (int i = 0; i < 4; i++)
            {
                Begin();
                Until(RaidPhase.Fury);
                Until(RaidPhase.None);
            }
            Assert.AreEqual(Beds.Starting / 2, Raid.Ruined(s), "Four of nine plots at most");
            Assert.IsTrue(s.Valid());
        }

        [Test]
        public void RebuildingCostsStonesAndNothingWorksBefore()
        {
            s.plots[0].Plant(-1);
            s.plots[0].broken = s.plots[2].broken = true;
            j.furnaceDown = true;
            j.cores = 9;
            for (int i = 0; i < 3; i++) s.stock[i] = s.seeds[i] = 30;
            Assert.AreEqual(Outcome.Broken, f.Furnace.Make(Brew.Might));
            Assert.IsFalse(f.Alchemy.Start(Formula.Dew));
            StringAssert.StartsWith("Chưa", Arrays.Inscribe(s, 0, 0));
            s.stones = 0;
            Assert.AreEqual(Outcome.NoMoney, f.Field.Interact(0), "Earth costs source stones");
            s.selected = 0;
            Assert.AreEqual(Outcome.Sow, f.Field.CastSow());
            Assert.AreEqual(Stage.Ruined, s.plots[0].Stage, "Spells pass over the ruins");
            Assert.AreEqual(Outcome.Rain, f.Field.CastRain());
            f.Field.Rest(4000);
            int ruined = 2, plot = Raid.PlotPrice(s), lab = Raid.FurnacePrice(s);
            Assert.AreEqual(5 * plot, lab);
            Assert.AreEqual(ruined * plot + lab, Raid.Bill(s));
            s.stones = plot + 1;
            Assert.AreEqual(Outcome.Mend, f.Field.Interact(0));
            Assert.AreEqual(1, s.stones);
            Assert.AreEqual(Stage.Empty, s.plots[0].Stage);
            Assert.AreEqual(Outcome.Plant, f.Field.Interact(0), "The plot works again");
            Assert.AreEqual(Outcome.NoMoney, Raid.MendAll(s));
            s.stones = plot + lab + 5;
            Assert.AreEqual(Outcome.Mend, Raid.MendAll(s));
            Assert.AreEqual(5, s.stones);
            Assert.AreEqual(0, Raid.Bill(s));
            Assert.AreEqual(Outcome.Brew, f.Furnace.Make(Brew.Might));
            Assert.IsTrue(f.Alchemy.Start(Formula.Dew));
            Assert.AreEqual(Outcome.None, Raid.Mend(s, 29), "A closed plot cannot be broken");
            int before = 0;
            foreach (int level in new[] { 10, 20, 50, 100, 150, 201 })
            {
                s.level = level;
                Assert.Greater(Raid.PlotPrice(s), before, "Repairs grow with the income");
                before = Raid.PlotPrice(s);
            }
        }

        [Test]
        public void ABoldHeroMayCallThemButNotRightAfterTheLastVisit()
        {
            j.raidIn = Raid.Wait;
            Assert.IsFalse(f.Raid.CanCall);
            StringAssert.StartsWith("Chưa", f.Raid.Call());
            j.raidIn = Raid.Early;
            f.Battle.Spawn(0, 0);
            StringAssert.StartsWith("Chưa", f.Raid.Call());
            s.foes.Clear();
            Assert.IsTrue(f.Raid.CanCall);
            StringAssert.StartsWith("Đã", f.Raid.Call());
            Assert.AreEqual(RaidPhase.Warning, j.raid);
            Assert.AreEqual(Outcome.Danger, f.Meditate());
            Assert.IsNull(f.Battle.Lure(0, 0));
            Assert.IsNull(f.Battle.Challenge(0, 0));
            Assert.IsFalse(f.Events.Begin(Festival.Trader));
        }

        [Test]
        public void ADeathEndsTheRaidWithoutRuins()
        {
            Begin();
            s.health = 1;
            s.traits[(int)Trait.Agility] = 0;
            while (s.IsPlaying) { f.Battle.Touch(s.foes[1]); f.Battle.Tick(2); }
            Assert.AreEqual(1, j.slayer);
            Reload();
            Assert.AreEqual(Cultivator.Toll(30), s.Recover());
            Assert.AreEqual(28, s.level);
            Assert.AreEqual(RaidPhase.None, j.raid);
            Assert.IsFalse(s.HasFoes || j.furnaceDown);
            Assert.AreEqual(0, Raid.Ruined(s));
            Assert.GreaterOrEqual(j.raidIn, Raid.Wait);
            Reload();
        }

        [Test]
        public void EveryMedicineHasTwoPricesAndDoesWhatABrewedOneDoes()
        {
            float Worth() => s.pills + s.buffs.Sum() + j.gatePills.Sum() + j.changes + j.spectral + j.tea + j.haste;
            foreach (Medicine item in Enum.GetValues(typeof(Medicine)))
                foreach (bool crystals in new[] { false, true })
                {
                    Reset(30);
                    int price = crystals ? f.Pharmacy.Crystals(item) : f.Pharmacy.Stones(item);
                    string what = item + (crystals ? " for crystals" : " for stones");
                    Assert.Greater(price, 0, what);
                    Assert.IsNotEmpty(f.Pharmacy.Name(item));
                    Assert.IsNotEmpty(f.Pharmacy.Note(item));
                    s.stones = crystals ? 999999 : price - 1;
                    j.crystals = crystals ? price - 1 : 999;
                    float before = Worth();
                    Assert.AreEqual(crystals ? Outcome.NoCrystal : Outcome.NoMoney, f.Pharmacy.Buy(item, crystals), what);
                    Assert.AreEqual(before, Worth(), what);
                    if (crystals) j.crystals = price; else s.stones = price;
                    Assert.AreEqual(Outcome.Buy, f.Pharmacy.Buy(item, crystals), what);
                    Assert.AreEqual(0, crystals ? j.crystals : s.stones, what);
                    Assert.Greater(Worth(), before, what);
                    Assert.IsTrue(s.Valid(), what);
                }
            Reset(30);
            foreach (Formula recipe in Enum.GetValues(typeof(Formula)))
                Assert.AreEqual(f.Alchemy.Name(recipe), f.Pharmacy.Name(Pharmacy.Made(recipe)), "The furnace makes what the counter sells");
            foreach (Brew brew in Enum.GetValues(typeof(Brew)))
                Assert.AreEqual(Furnace.Name(brew), f.Pharmacy.Name(Pharmacy.Made(brew)), "So does the simple one");
            s.stones = f.Pharmacy.Stones(Medicine.Gate);
            f.Pharmacy.Buy(Medicine.Gate, false);
            Assert.AreEqual("Kết Kim Đan", f.Pharmacy.Name(Medicine.Gate));
            Assert.AreEqual(1, j.gatePills[1]);
            Assert.AreEqual(1, f.Ascension.Pills);
            Assert.AreEqual(Outcome.None, f.Pharmacy.Buy((Medicine)(-1), false));
            Assert.AreEqual(Outcome.None, f.Pharmacy.Buy((Medicine)Pharmacy.Count, true));
            Reset(201);
            s.stones = 99999999;
            Assert.IsFalse(f.Pharmacy.OnSale(Medicine.Gate));
            Assert.AreEqual(Outcome.None, f.Pharmacy.Buy(Medicine.Gate, false));
        }

        // One raid that is won in time pays for about one pill of the next gate.
        [Test]
        public void ACleanRaidRoughlyPaysForOneGatePill()
        {
            foreach (int level in new[] { 20, 60, 120, 200 })
            {
                Reset(level, 31);
                Begin();
                int earned = s.foes.Sum(Raid.Crystals) + Raid.CleanBonus, price = f.Pharmacy.Crystals(Medicine.Gate);
                Assert.That((float)price / earned, Is.InRange(.5f, 3), "Level " + level);
            }
        }
    }
}
