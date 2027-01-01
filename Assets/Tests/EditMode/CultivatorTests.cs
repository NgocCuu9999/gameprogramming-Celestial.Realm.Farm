using System;
using System.Linq;
using NUnit.Framework;

namespace CelestialFarm.Tests
{
    // Levels, attributes and the battle against monsters that grow with the player.
    public class CultivatorTests
    {
        Farm farm;
        FarmState s;

        [SetUp]
        public void Fresh()
        {
            s = FarmState.NewGame();
            farm = new Farm(s);
        }

        void Level(int level)
        {
            while (s.level < level) NextLevel();
        }

        void NextLevel()
        {
            int before = s.level;
            farm.Hero.Gain(Cultivator.Need(s.level) - s.exp);
            if (farm.Hero.Waiting)
            {
                Ascension.Grant(s);
                farm.Ascension.Start();
                for (int i = 0; i < 12 && s.journey.Trial; i++)
                {
                    if (!s.journey.trialHit) s.playerX = -s.playerX;
                    farm.Ascension.Tick(3);
                }
            }
            Assert.AreEqual(before + 1, s.level);
        }

        [Test]
        public void HealthIsABarOf550()
        {
            Assert.AreEqual(550, s.health);
            Assert.AreEqual(550, farm.Hero.MaxHealth);
        }

        [Test]
        public void EveryLevelNeedsMoreAndGivesPointsSeedsScoreAndHealth()
        {
            for (int level = 1; level < Cultivator.MaxLevel; level++)
            {
                Assert.Greater(Cultivator.Need(level + 1), Cultivator.Need(level));
                s.health = 1;
                int score = s.score, points = s.traitPoints, opened = Herbs.OpenedAt(level + 1), told = 0;
                Action<int, bool> listen = (n, first) => told = first ? n : -n;
                farm.Hero.LevelGained += listen;
                int trials = s.journey.breakthroughs;
                NextLevel();
                farm.Hero.LevelGained -= listen;
                Assert.AreEqual(level + 1, s.level);
                Assert.AreEqual(level + 1, told);
                Assert.AreEqual(0, s.exp);
                Assert.AreEqual(points + Cultivator.PointsPerLevel, s.traitPoints);
                int trialReward = s.journey.breakthroughs > trials ? 400 * (trials + 1) : 0;
                Assert.AreEqual(score + Cultivator.LevelBonus(level + 1) + trialReward, s.score);
                Assert.AreEqual(2 + (opened < 3 ? 99 : 0), s.seeds[opened]);
                Assert.AreEqual(farm.Hero.MaxHealth, s.health);
                Assert.IsNotEmpty(Cultivator.Title(s.level));
            }
            Assert.IsTrue(farm.Hero.AtPeak);
            Assert.Greater(farm.Hero.Gain(500), 0);
            Assert.AreEqual(0, s.exp, "The highest level collects nothing");
            Assert.That(s.Valid());
        }

        [Test]
        public void OneBigGainCanSkipSeveralLevels()
        {
            farm.Hero.Gain(Cultivator.Need(1) + Cultivator.Need(2) + Cultivator.Need(3) + 5);
            Assert.AreEqual(4, s.level);
            Assert.AreEqual(5, s.exp);
            Assert.AreEqual(9, s.traitPoints);
            Assert.That(s.Valid());
        }

        [Test]
        public void EachAttributeChangesWhatItPromises()
        {
            Level(40);
            var hero = farm.Hero;
            Func<float>[] effect =
            {
                () => hero.MaxHealth, () => hero.Attack, () => hero.Defence, () => hero.Speed + hero.Dodge + hero.Critical - hero.StrikeDelay,
                () => hero.ExperienceFactor + hero.CooldownFactor, () => hero.GrowthFactor + hero.DoubleHarvest
            };
            foreach (Trait trait in Enum.GetValues(typeof(Trait)))
            {
                float before = effect[(int)trait]();
                Assert.AreEqual(Outcome.Raise, hero.Raise(trait, 5));
                Assert.Greater(effect[(int)trait](), before, trait.ToString());
                Assert.IsNotEmpty(Cultivator.Name(trait));
                Assert.IsNotEmpty(Cultivator.Note(trait));
            }
            Assert.AreEqual(39 * 3 - 30, s.traitPoints);
            Assert.AreEqual(hero.MaxHealth, s.health, "More health is there at once");
            Assert.That(s.Valid());
            s.stones = hero.ResetPrice - 1;
            Assert.AreEqual(Outcome.NoMoney, hero.Forget());
            s.stones = hero.ResetPrice;
            Assert.AreEqual(Outcome.Forget, hero.Forget());
            Assert.AreEqual(39 * 3, s.traitPoints);
            Assert.AreEqual(0, s.stones);
            Assert.AreEqual(hero.MaxHealth, s.health);
            Assert.AreEqual(Outcome.None, hero.Forget());
            Assert.That(s.Valid());
        }

        [Test]
        public void AttributesStopAtTheirLimitAndNeedPoints()
        {
            Assert.AreEqual(Outcome.NoPoints, farm.Hero.Raise(Trait.Power));
            Level(60);
            Assert.AreEqual(Outcome.Raise, farm.Hero.Raise(Trait.Power, 500));
            Assert.AreEqual(Cultivator.TraitLimit, s.traits[(int)Trait.Power]);
            Assert.AreEqual(Outcome.FullTrait, farm.Hero.Raise(Trait.Power));
            Assert.AreEqual(59 * 3 - 100, s.traitPoints);
            Assert.That(s.Valid());
        }

        [Test]
        public void MonstersGrowWithThePlayerAndDifferInStrength()
        {
            float Strength(int level)
            {
                s = FarmState.NewGame(null, 99);
                farm = new Farm(s);
                Level(level);
                float sum = 0;
                for (int i = 0; i < 300; i++)
                {
                    var foe = farm.Battle.Spawn(0, 0);
                    Assert.IsTrue(foe.Valid);
                    sum += foe.MaxHealth;
                    s.foes.Clear();
                }
                return sum / 300;
            }

            float low = Strength(1), middle = Strength(30), high = Strength(120);
            Assert.Greater(middle, low * 3);
            Assert.Greater(high, middle * 2);
            var ranks = new int[5];
            var kinds = new int[Breed.All.Length];
            int weakest = int.MaxValue, strongest = 0;
            for (int i = 0; i < 1500; i++)
            {
                var foe = farm.Battle.Spawn(0, 0);
                ranks[foe.rank]++;
                kinds[foe.species]++;
                weakest = Math.Min(weakest, foe.MaxHealth);
                strongest = Math.Max(strongest, foe.MaxHealth);
                s.foes.Clear();
            }
            foreach (int n in ranks) Assert.Greater(n, 0);
            foreach (int n in kinds) Assert.Greater(n, 0);
            Assert.Greater(ranks[(int)FoeRank.Common], ranks[(int)FoeRank.King]);
            Assert.Greater(strongest, weakest * 8);
        }

        [Test]
        public void FirstLevelsOnlyMeetWeakMonsters()
        {
            for (int i = 0; i < 200; i++)
            {
                var foe = farm.Battle.Spawn(0, 0);
                Assert.Less(foe.rank, (int)FoeRank.Elite);
                Assert.AreEqual(1, foe.level);
                s.foes.Clear();
            }
        }

        [Test]
        public void BeatingAMonsterGivesPointsExperienceAndStones()
        {
            var foe = farm.Battle.Spawn(1, 0, FoeRank.Common);
            int points = foe.Points, stones = s.stones + foe.Stones, strokes = 0;
            while (s.HasFoes && strokes++ < 30)
            {
                Assert.AreEqual(Outcome.Hit, farm.Battle.Strike(0, 0));
                Assert.AreEqual(Outcome.Cooldown, farm.Battle.Strike(0, 0), "The arm needs a moment");
                farm.Battle.Tick(2);
            }
            Assert.That(strokes, Is.InRange(2, 8));
            Assert.IsTrue(farm.Battle.Hits.Count == 0 || farm.Battle.Hits[0].killed);
            Assert.AreEqual(1, s.repelled);
            Assert.AreEqual(stones, s.stones);
            Assert.GreaterOrEqual(s.score, points);
            Assert.Greater(s.exp + s.level, 1);
            Assert.That(s.Valid());
        }

        [Test]
        public void SwordOnlyReachesMonstersInItsRing()
        {
            var far = farm.Battle.Spawn(Battle.Range + .1f, 0);
            Assert.AreEqual(Outcome.Ward, farm.Battle.Strike(0, 0));
            Assert.AreEqual(far.MaxHealth, far.health);
            farm.Battle.Tick(5);
            var near = farm.Battle.Spawn(0, Battle.Range - .1f);
            Assert.AreEqual(Outcome.Hit, farm.Battle.Strike(0, 0));
            Assert.Less(near.health, near.MaxHealth);
            Assert.AreEqual(far.MaxHealth, far.health);
        }

        [Test]
        public void TouchHurtsOnceThenGivesTimeToEscapeUntilTheHealthIsGone()
        {
            var foe = farm.Battle.Spawn(0, 0, FoeRank.Common);
            int hits = 0;
            for (int i = 0; i < 100 && s.IsPlaying; i++)
            {
                int before = s.health, damage = farm.Battle.Touch(foe);
                Assert.GreaterOrEqual(damage, 0);
                Assert.AreEqual(Math.Max(0, before - damage), s.health);
                if (damage > 0) hits++;
                if (s.IsPlaying) Assert.AreEqual(-1, farm.Battle.Touch(foe), "No second hit during the grace");
                farm.Battle.Tick(Battle.Grace + .01f);
            }
            Assert.That(hits, Is.InRange(8, 25), "550 health last for a while");
            Assert.AreEqual(SeasonResult.Lost, s.result);
            Assert.AreEqual(0, s.health);
            Assert.That(s.Valid());
            Assert.AreEqual(-1, farm.Battle.Touch(foe));
            s.stones = 100;
            s.sold[0] = 5;
            Assert.AreEqual(0, s.Recover(), "There is no level below the first");
            Assert.AreEqual(1, s.level);
            Assert.AreEqual(farm.Hero.MaxHealth, s.health);
            Assert.AreEqual(100, s.stones, "Money stays");
            Assert.AreEqual(5, s.TotalSold, "So does the order");
            Assert.IsFalse(s.HasFoes);
            Assert.That(s.IsPlaying && s.Valid());
        }

        [Test]
        public void EveryRealmHasNineLayersAndThenItsCompletion()
        {
            for (int realm = 0; realm < Ascension.Gates; realm++)
            {
                int start = realm * Cultivator.RealmLevels + 1;
                string[] titles = Enumerable.Range(start, Cultivator.RealmLevels).Select(Cultivator.Title).Distinct().ToArray();
                Assert.AreEqual(Cultivator.Layers + 1, titles.Length);
                for (int i = 0; i < Cultivator.Layers; i++) Assert.AreEqual(Cultivator.Realm(start) + " tầng " + (i + 1), titles[i]);
                Assert.AreEqual(Cultivator.Realm(start) + " viên mãn", titles[Cultivator.Layers]);
                for (int level = start; level < start + Cultivator.RealmLevels; level++)
                    Assert.AreEqual(level == start + Cultivator.RealmLevels - 1, Cultivator.Complete(level), "Only the last level waits for a trial");
            }
            Assert.AreEqual("Luyện Khí tầng 9", Cultivator.Title(19));
            Assert.AreEqual("Luyện Khí viên mãn", Cultivator.Title(20));
            Assert.AreEqual("Trúc Cơ tầng 1", Cultivator.Title(21));
            Assert.AreEqual("Luyện Hư tầng 2", Cultivator.Title(103));
            Assert.AreEqual("Tiên Đế", Cultivator.Title(201));
        }

        [Test]
        public void ADeathCostsMoreInHigherRealmsButNeverMoreThanFiveSmallRealms()
        {
            // Every new title on the way up is one small realm.
            for (int level = 2; level <= Cultivator.MaxLevel; level++)
                Assert.AreEqual(Cultivator.Title(level) != Cultivator.Title(level - 1) ? 1 : 0, Cultivator.Step(level) - Cultivator.Step(level - 1), "Level " + level);
            Assert.AreEqual(0, Cultivator.Toll(1));
            int most = 0;
            for (int level = 2; level <= Cultivator.MaxLevel; level++)
            {
                int toll = Cultivator.Toll(level), fall = Cultivator.Step(level) - Cultivator.Step(level - toll);
                if (level <= Cultivator.RealmLevels) Assert.AreEqual(1, toll, "One level in the first realm");
                else Assert.GreaterOrEqual(toll, Cultivator.Toll(level - Cultivator.RealmLevels), "Level " + level);
                Assert.That(level - toll, Is.InRange(1, level - 1));
                Assert.LessOrEqual(fall, 5, "Level " + level);
                most = Math.Max(most, fall);
            }
            Assert.AreEqual(5, most);
            Assert.AreEqual(10, Cultivator.Toll(Cultivator.MaxLevel));
            Assert.AreEqual("Luyện Khí tầng 9", Cultivator.Title(21 - Cultivator.Toll(21)), "A fresh Trúc Cơ falls back through the gate");
        }

        [Test]
        public void TheDeadWakeAtTheAltarLowerButKeepWhatTheyEarned()
        {
            Level(45);
            farm.Hero.Raise(Trait.Body, 20);
            int newest = Herbs.OpenedAt(45), seeds = s.seeds[newest], points = s.traitPoints, score = s.score;
            s.stones = 777;
            s.sold[0] = 4;
            s.exp = Cultivator.Need(45) / 2;
            s.journey.mounted = true;
            var foe = farm.Battle.Spawn(0, 0, FoeRank.King);
            farm.Battle.Spawn(5, 0);
            s.traits[(int)Trait.Agility] = 0;
            s.health = 1;
            while (s.IsPlaying) { farm.Battle.Touch(foe); farm.Battle.Tick(2); }
            Assert.AreEqual(0, s.journey.slayer, "The result screen knows who did it");
            Assert.IsTrue(s.Valid());
            Assert.AreEqual(Cultivator.Toll(45), s.Recover());
            Assert.AreEqual(42, s.level);
            Assert.AreEqual(45, s.Peak);
            Assert.AreEqual(.5f, farm.Hero.Progress, .01f, "The bar is as full as before");
            Assert.AreEqual(farm.Hero.MaxHealth, s.health);
            Assert.AreEqual(FarmState.AltarX, s.playerX);
            Assert.AreEqual(FarmState.AltarY, s.playerY);
            Assert.AreEqual(777, s.stones);
            Assert.AreEqual(4, s.TotalSold);
            Assert.AreEqual(SeasonResult.Growing, s.result);
            Assert.IsFalse(s.HasFoes);
            Assert.AreEqual(-1, s.journey.slayer);
            Assert.IsTrue(s.journey.mounted, "Still high enough to fly");
            Assert.IsTrue(s.Opened(newest), "A known herb stays known");
            Assert.IsTrue(s.Valid());
            int news = 0;
            farm.Hero.LevelGained += (n, first) => { if (first) news++; };
            Level(45);
            Assert.AreEqual(0, news);
            Assert.AreEqual(points, s.traitPoints, "No second gift for the same level");
            Assert.AreEqual(seeds, s.seeds[newest]);
            Assert.AreEqual(score, s.score);
            Level(46);
            Assert.AreEqual(1, news);
            Assert.AreEqual(points + Cultivator.PointsPerLevel, s.traitPoints);
            Assert.IsTrue(s.Valid());
        }

        [Test]
        public void FallingBackThroughAGateNeedsItsPillAgain()
        {
            Level(21);
            s.journey.mounted = true;
            s.health = 0;
            s.result = SeasonResult.Lost;
            Assert.AreEqual(2, s.Recover());
            Assert.AreEqual("Luyện Khí tầng 9", Cultivator.Title(s.level));
            Assert.IsFalse(s.journey.mounted, "The flying sword belongs to the realm above");
            StringAssert.StartsWith("Chưa", farm.Ascension.Cast(Rite.Flight));
            Assert.AreEqual(0, farm.Ascension.Pills);
            int trials = s.journey.breakthroughs;
            while (s.level < 20) NextLevel();
            farm.Hero.Gain(Cultivator.Need(20) + 50);
            Assert.AreEqual(20, s.level);
            Assert.IsTrue(farm.Hero.Waiting);
            farm.Ascension.Start();
            Assert.IsFalse(s.journey.Trial);
            NextLevel();
            Assert.AreEqual(21, s.level);
            Assert.AreEqual(trials + 1, s.journey.breakthroughs);
            Assert.IsTrue(s.Valid());
        }

        [Test]
        public void MonstersWaitForTheFirstHarvestAndNeverCrowd()
        {
            farm.Tick(5);
            s.threatIn = 0;
            Assert.IsFalse(farm.Battle.CanSpawn);
            s.harvests = 1;
            Assert.IsTrue(farm.Battle.CanSpawn);
            for (int i = 0; i < 50; i++) if (farm.Battle.CanSpawn) farm.Battle.Spawn(0, 0);
            Assert.AreEqual(1, s.foes.Count);
            s.foes.Clear(); // Resolve the first encounter before starting a trial.
            Level(100);
            for (int i = 0; i < 50; i++) if (farm.Battle.CanSpawn) farm.Battle.Spawn(0, 0);
            Assert.That(s.foes.Count, Is.InRange(3, 4));
            Assert.IsNull(farm.Battle.Lure(0, 0), "The rift stays closed during a fight");
            s.foes.Clear();
            Assert.GreaterOrEqual(farm.Battle.Lure(0, 0).rank, (int)FoeRank.Elite);
        }

        [Test]
        public void PillSpringAndRestHeal()
        {
            Assert.AreEqual(Outcome.FullHealth, farm.UsePill());
            s.health = 100;
            Assert.AreEqual(Outcome.Heal, farm.UsePill());
            Assert.AreEqual(100 + 220, s.health);
            Assert.AreEqual(Outcome.NoPill, farm.UsePill());
            farm.Tick(10);
            Assert.That(s.health, Is.InRange(330, 338), "Health comes back slowly by itself");
            Assert.AreEqual(Outcome.Drink, farm.Drink());
            Assert.AreEqual(550, s.health);
            s.health = 10;
            Assert.AreEqual(Outcome.Cooldown, farm.Drink());
            farm.Tick(Farm.SpringDelay);
            Assert.AreEqual(Outcome.Drink, farm.Drink());
            Assert.That(s.Valid());
        }
    }
}
