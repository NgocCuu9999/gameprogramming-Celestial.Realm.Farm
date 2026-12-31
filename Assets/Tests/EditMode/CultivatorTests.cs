using System;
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
                s.journey.keys += farm.Ascension.Price;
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
                Action<int> listen = n => told = n;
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
            s.Recover();
            Assert.AreEqual(farm.Hero.MaxHealth, s.health);
            Assert.AreEqual(80, s.stones);
            Assert.AreEqual(0, s.TotalSold);
            Assert.IsFalse(s.HasFoes);
            Assert.That(s.IsPlaying && s.Valid());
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
