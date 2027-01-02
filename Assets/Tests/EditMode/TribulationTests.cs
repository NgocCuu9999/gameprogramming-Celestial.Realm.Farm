using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace CelestialFarm.Tests
{
    // The gate in the garden, the altar behind it and the guard against the lightning.
    public class TribulationTests
    {
        Farm f;
        FarmState s;
        readonly List<Block> met = new List<Block>();
        Journey j => s.journey;
        Tribulation t => f.Tribulation;

        // A hero who has completed a realm and holds the pills for its gate.
        void Complete(int level, int pills = 1)
        {
            s = FarmState.NewGame(null, 1203);
            s.level = level;
            s.traitPoints = (level - 1) * Cultivator.PointsPerLevel;
            s.exp = Cultivator.Need(level);
            s.harvests = 1;
            Ascension.Grant(s, pills);
            Open(s);
            s.health = f.Hero.MaxHealth;
        }

        void Open(FarmState state)
        {
            s = state;
            f = new Farm(s);
            met.Clear();
            t.Struck += (block, damage) => met.Add(block);
        }

        void Reload()
        {
            Assert.IsTrue(s.Valid(), "Playable before saving");
            var loaded = JsonUtility.FromJson<FarmState>(JsonUtility.ToJson(s));
            Assert.IsTrue(loaded.Upgrade() && loaded.Valid(), "Playable after saving");
            Open(loaded);
        }

        // Raises the guard so many seconds before every bolt. With pills, one is swallowed after every hit.
        public static void Withstand(Farm farm, float before, bool pills = false)
        {
            var journey = farm.State.journey;
            for (int n = 0; journey.Trial && n < 5000; n++)
            {
                if (farm.Tribulation.Gathering && journey.trialTimer <= before) farm.Tribulation.Guard();
                if (pills) farm.UsePill();
                farm.Tribulation.Tick(.01f);
            }
            Assert.IsFalse(journey.Trial, "Every storm ends");
        }

        // Up to the last moment before the bolt falls.
        void Gather(float left)
        {
            Assert.IsTrue(t.Gathering);
            t.Tick(j.trialTimer - left);
            Assert.AreEqual(left, j.trialTimer, .001f);
        }

        void Fall() => t.Tick(j.trialTimer);

        [Test]
        public void TheGateOpensForACompletedRealmWithItsPillAndInPeace()
        {
            Complete(20, 0);
            s.exp--;
            Assert.IsFalse(f.Hero.Waiting || t.Ready || t.Enter(), "One point of cultivation is missing");
            f.Hero.Gain(32);
            f.Hero.Gain(57);
            Assert.IsTrue(f.Hero.Waiting);
            Assert.AreEqual(88, j.gateReserve);
            j.gatePills[1] = 9;
            StringAssert.Contains("Trúc Cơ Đan", t.Obstacle);
            Assert.IsFalse(t.Enter(), "Only the pill of the next realm opens this gate");
            j.gatePills[0] = 2;
            f.Battle.Spawn(0, 0);
            StringAssert.Contains("yêu quái", t.Obstacle);
            Assert.IsFalse(t.Enter());
            s.foes.Clear();
            j.raid = RaidPhase.Warning;
            StringAssert.Contains("đại yêu", t.Obstacle);
            Assert.IsFalse(t.Enter());
            j.raid = RaidPhase.None;
            Assert.IsNull(t.Obstacle);
            Assert.IsTrue(t.Enter());
            Assert.AreEqual(2, j.gatePills[0], "Walking through the gate costs nothing");
            Withstand(Begin(), .2f);
            Assert.AreEqual(21, s.level);
            Assert.AreEqual(88, s.exp, "What was gathered at the gate counts for the next level");
            Assert.AreEqual(0, j.gateReserve);
            Assert.AreEqual(1, j.gatePills[0]);
            Assert.AreEqual(9, f.Ascension.Pills, "The pills of the second gate were kept for it");
            Assert.IsTrue(t.Leave());
            Reload();
        }

        Farm Begin()
        {
            if (!j.within) Assert.IsTrue(t.Enter());
            Assert.IsTrue(t.Start());
            return f;
        }

        [Test]
        public void TheStormIsOnlyCalledOnTheAltar()
        {
            Complete(40, 2);
            s.playerX = 3;
            Assert.IsFalse(t.Start(), "Not from the garden");
            Assert.IsFalse(t.Leave());
            Assert.AreEqual(3, s.playerX);
            Assert.IsTrue(t.Enter());
            Assert.AreEqual((Tribulation.LandingX, Tribulation.LandingY), (s.playerX, s.playerY));
            Assert.IsFalse(t.Enter());
            Assert.IsFalse(j.Trial || t.Guard(), "Nothing falls before the hero asks for it");
            f.Tick(300);
            Assert.IsFalse(j.Trial);
            Reload();
            Assert.IsTrue(j.within && t.Ready);
            Assert.IsTrue(t.Start());
            Assert.AreEqual((Tribulation.AltarX, Tribulation.AltarY), (s.playerX, s.playerY));
            Assert.AreEqual(1, j.gatePills[1]);
            Assert.AreEqual(1, j.trialRound);
            Assert.IsFalse(t.Start() || t.Leave(), "Nobody walks away from the lightning");
            Withstand(f, .2f);
            Assert.IsTrue(j.within, "The hero stays up there to look around");
            Assert.IsTrue(t.Leave());
            Assert.AreEqual((Tribulation.GardenX, Tribulation.GardenY), (s.playerX, s.playerY));
            Reload();
        }

        [Test]
        public void TheWorldBelowWaitsBeyondTheGate()
        {
            Complete(40);
            j.eventIn = 20;
            j.raidIn = 30;
            s.threatIn = 10;
            s.plots[5].Plant(40, true, 0);
            Assert.IsTrue(t.Enter());
            for (int i = 0; i < 100; i++) f.Tick(1);
            Assert.AreEqual((20f, 30f), (j.eventIn, j.raidIn));
            Assert.IsFalse(s.HasFoes || f.Battle.CanSpawn || f.Battle.CanDuel || f.Raid.CanCall);
            Assert.IsNull(f.Battle.Lure(0, 0));
            Assert.IsNull(f.Battle.Challenge(0, 0));
            Assert.IsFalse(f.Events.Begin(Festival.Trader));
            Assert.AreEqual(Outcome.Danger, f.Meditate());
            Assert.Greater(s.plots[5].elapsed, 90, "Watered plants follow the real clock");
            Assert.IsTrue(t.Leave());
            f.Tick(1);
            Assert.Less(j.raidIn, 30);
        }

        [TestCase(.79f, Block.Held)]
        [TestCase(.5f, Block.Held)]
        [TestCase(.27f, Block.Held)]
        [TestCase(.24f, Block.Perfect)]
        [TestCase(.02f, Block.Perfect)]
        [TestCase(.82f, Block.None, Description = "Too early, the guard is gone when the bolt arrives")]
        [TestCase(0, Block.None, Description = "No guard at all")]
        public void TheMomentOfTheGuardDecides(float before, Block block)
        {
            foreach (int level in new[] { 20, 200 })
            {
                // The result must not depend on how many pictures a second the computer draws.
                foreach (float frame in new[] { .004f, .0167f, .034f, .1f, 2 })
                {
                    Complete(level);
                    Begin();
                    Gather(before > 0 ? before : .5f);
                    if (before > 0) Assert.IsTrue(t.Guard());
                    int health = s.health, damage = -1;
                    t.Struck += (how, amount) => damage = amount;
                    for (int n = 0; n < 1000 && t.Gathering; n++) t.Tick(frame);
                    Assert.AreEqual(new[] { block }, met.ToArray(), "Level " + level + ", step " + frame);
                    float share = block == Block.None ? 1 : block == Block.Held ? .35f : 0;
                    Assert.AreEqual((int)(f.Hero.MaxHealth * t.Power * share), damage, 1);
                    Assert.AreEqual(health - damage, s.health);
                    Assert.AreEqual(block == Block.None ? 0 : 1, j.blocked);
                }
            }
        }

        [Test]
        public void AGuardNeedsARestBeforeTheNextOne()
        {
            Complete(20);
            Begin();
            Assert.IsTrue(t.Guard());
            Assert.IsFalse(t.Guard(), "It is up already");
            t.Tick(Tribulation.GuardTime);
            Assert.AreEqual(0, j.guard);
            Assert.IsFalse(t.CanGuard || t.Guard(), "The hero must recover first");
            t.Tick(Tribulation.GuardRest);
            Assert.IsTrue(t.CanGuard);
            Gather(.4f);
            Assert.IsTrue(t.Closing);
            Assert.IsTrue(t.Guard());
            Fall();
            Assert.IsFalse(t.Gathering || t.Closing || t.Guard(), "Between two bolts there is nothing to meet");
            t.Tick(Tribulation.Breath);
            Assert.AreEqual(2, j.trialRound);
            Assert.IsTrue(t.CanGuard, "Every bolt finds a rested hero");
        }

        [Test]
        public void EveryBoltCanBeMetAndNoneComesWithoutAWarning()
        {
            for (int level = 20; level <= 200; level += 20)
            {
                Complete(level);
                Begin();
                Assert.That(t.Bolts, Is.InRange(3, Tribulation.MostBolts));
                var waits = new List<float>();
                int bolts = t.Bolts;
                for (int n = 1; n <= bolts; n++)
                {
                    Assert.AreEqual(n, j.trialRound);
                    waits.Add(j.trialTimer);
                    Assert.Greater(j.trialTimer, Tribulation.GuardTime + .05f, "The ring is seen before it closes");
                    Gather(.1f);
                    Assert.IsTrue(t.Guard());
                    Fall();
                    if (j.trialHit) t.Tick(Tribulation.Breath);
                }
                Assert.AreNotEqual(waits[1], waits[2], "The storm has a rhythm, not a beat");
                Assert.AreEqual(level + 1, s.level);
            }
        }

        // Pills alone are enough in the beginning. Later the guard is needed, but it never has to be perfect.
        [Test]
        public void TheGuardBecomesNecessaryButNeverHasToBePerfect()
        {
            for (int level = 20; level <= 200; level += 20)
            {
                foreach (bool guard in new[] { false, true })
                {
                    Complete(level);
                    s.pills = 9;
                    Begin();
                    Withstand(f, guard ? .5f : 0, true);
                    Assert.AreEqual(guard || level <= 60, s.level == level + 1, "Level " + level + (guard ? " with" : " without") + " a guard");
                }
                Complete(level);
                s.pills = 0;
                Begin();
                Withstand(f, .2f);
                Assert.AreEqual(level + 1, s.level, "A steady hand needs no pills");
            }
        }

        [Test]
        public void OnePillFitsBetweenTwoBolts()
        {
            Complete(20);
            s.pills = 5;
            Begin();
            Fall();
            Assert.AreEqual(Outcome.Heal, f.UsePill());
            s.health = 400;
            Assert.AreEqual(Outcome.Cooldown, f.UsePill());
            Assert.AreEqual(4, s.pills);
            t.Tick(Tribulation.Breath);
            Assert.AreEqual(Outcome.Cooldown, f.UsePill(), "The next bolt is on its way");
            s.health = f.Hero.MaxHealth;
            Fall();
            Assert.AreEqual(Outcome.Heal, f.UsePill());
            Assert.AreEqual(3, s.pills);
        }

        [Test]
        public void ProtectionWorksAgainstTheSkyAsWell()
        {
            int Open(System.Action prepare)
            {
                Complete(120);
                prepare();
                Begin();
                int health = s.health;
                Fall();
                return health - s.health;
            }
            int bare = Open(() => { });
            Assert.AreEqual(bare * .72f, Open(() => j.spectral = 90), 2, "Kim Cương Đan");
            Assert.AreEqual(bare * .88f, Open(() => { j.forge[(int)Relic.Mirror] = 3; j.equipped = 1 << (int)Relic.Mirror; }), 2, "Kính Hộ Tâm");
        }

        [Test]
        public void AFailureKeepsTheCultivationAndCostsOnePill()
        {
            Complete(60, 2);
            bool? passed = null;
            t.Finished += ok => passed = ok;
            Begin();
            Withstand(f, 0);
            Assert.AreEqual(false, passed);
            Assert.AreEqual(60, s.level);
            Assert.IsTrue(s.IsPlaying && f.Hero.Waiting && j.within);
            Assert.AreEqual(f.Hero.MaxHealth / 3, s.health);
            Assert.AreEqual(1, f.Ascension.Pills);
            Assert.AreEqual(0, j.breakthroughs);
            Reload();
            s.health = f.Hero.MaxHealth;
            Assert.IsTrue(t.Start(), "The second pill may be used at once");
            Withstand(f, 0);
            Assert.AreEqual(0, f.Ascension.Pills);
            Assert.IsFalse(t.Ready || t.Start());
            Assert.IsTrue(t.Leave(), "The way home is always open");
            Assert.IsFalse(t.Enter());
            Reload();
        }

        [Test]
        public void AClosedGameContinuesInTheMiddleOfTheStorm()
        {
            Complete(100);
            Begin();
            Gather(.3f);
            t.Guard();
            Fall();
            Assert.AreEqual(new[] { Block.Held }, met.ToArray());
            Reload();
            Assert.IsTrue(j.trialHit);
            t.Tick(Tribulation.Breath);
            Gather(.6f);
            t.Guard();
            t.Tick(.1f);
            f.Field.Rest(15000);
            Assert.AreEqual(.5f, j.trialTimer, .001f, "A pause stops the storm");
            Reload();
            Assert.AreEqual(2, j.trialRound);
            Fall();
            Assert.AreEqual(new[] { Block.Held }, met.ToArray(), "The guard was saved with it");
            Withstand(f, .2f);
            Assert.AreEqual(101, s.level);
        }

        [Test]
        public void AnInterruptedBoltGathersOnceMore()
        {
            Complete(100);
            Begin();
            Gather(.1f);
            t.Guard();
            Reload();
            t.Resume();
            Assert.AreEqual(t.Charge + Tribulation.Breath, j.trialTimer, .001f);
            Assert.AreEqual(0, j.guard + j.guardWait);
            Assert.AreEqual(1, j.trialRound);
            Assert.AreEqual(0, f.Ascension.Pills, "The pill is not given back");
            Fall();
            Assert.AreEqual(new[] { Block.None }, met.ToArray());
            float rest = j.trialTimer;
            t.Resume();
            Assert.IsTrue(j.trialHit);
            Assert.AreEqual(rest, j.trialTimer, "Nothing is repeated between two bolts");
            Withstand(f, .2f);
            t.Resume();
            Assert.IsFalse(j.Trial);
            Assert.AreEqual(101, s.level);
        }

        [Test]
        public void AnOrderIsSettledAfterTheWayHome()
        {
            Complete(20);
            s.stock[0] = 200;
            s.expansions = s.TargetBeds;
            for (int i = 0; i < s.TargetKinds; i++) s.sold[i] = 1;
            Assert.IsTrue(t.Enter());
            f.Market.Sell(0, 200);
            Assert.IsTrue(s.GoalMet);
            Assert.AreEqual(SeasonResult.Growing, s.result, "The altar is no place to celebrate an order");
            Withstand(Begin(), .2f);
            Assert.AreEqual(SeasonResult.Growing, s.result);
            Assert.IsTrue(t.Leave());
            Assert.AreEqual(SeasonResult.Won, s.result);
        }

        [Test]
        public void TheAltarIsOutOfSightOfTheGarden()
        {
            // The widest window shows 14.1 units to each side of its middle.
            Assert.Greater(Tribulation.AltarX - Landscape.Width / 2, Landscape.Width);
            Assert.IsTrue(Tribulation.Holds(Tribulation.AltarX, Tribulation.AltarY));
            Assert.IsTrue(Tribulation.Holds(Tribulation.LandingX, Tribulation.LandingY));
            Assert.IsFalse(Tribulation.Holds(Tribulation.GardenX, Tribulation.GardenY));
            Complete(20);
            s.playerX = Tribulation.AltarX;
            Assert.IsFalse(s.Valid(), "Nobody gets there without the gate");
            s.playerX = 0;
            Assert.IsTrue(t.Enter());
            s.playerX = 0;
            Assert.IsFalse(s.Valid());
        }
    }
}
