using System;
using System.Linq;
using NUnit.Framework;

namespace CelestialFarm.Tests
{
    // Day and night, four seasons and the weather.
    public class AlmanacTests
    {
        Farm farm;
        FarmState s;

        [SetUp]
        public void Fresh()
        {
            s = FarmState.NewGame();
            farm = new Farm(s);
        }

        [Test]
        public void DaysTurnIntoSeasonsAndYears()
        {
            var sky = farm.Sky;
            var seen = new Season[Almanac.YearDays];
            for (int day = 0; day < Almanac.YearDays; day++)
            {
                s.clock = day * Almanac.DaySeconds;
                seen[day] = sky.Season;
                Assert.IsFalse(sky.Night);
                Assert.AreEqual("05:00", sky.Clock);
                s.clock += Almanac.DaySeconds * .7;
                Assert.IsTrue(sky.Night);
                Assert.AreEqual(1, sky.Year);
            }
            Assert.AreEqual(new[] { 0, 0, 1, 1, 2, 2, 3, 3 }, seen.Select(x => (int)x).ToArray());
            s.clock = Almanac.YearDays * Almanac.DaySeconds;
            Assert.AreEqual(2, sky.Year);
            Assert.AreEqual(Season.Spring, sky.Season);
        }

        [Test]
        public void LightFollowsTheClockWithoutJumps()
        {
            float previous = farm.Sky.Daylight;
            bool bright = false, dark = false;
            for (s.clock = 24; s.clock < 24 + Almanac.DaySeconds; s.clock += .5)
            {
                float light = farm.Sky.Daylight;
                Assert.That(light, Is.InRange(0, 1));
                Assert.Less(Math.Abs(light - previous), .1f, "at " + farm.Sky.Clock);
                bright |= light == 1;
                dark |= light == 0;
                previous = light;
            }
            Assert.IsTrue(bright && dark);
        }

        [Test]
        public void EverySeasonHasItsOwnWeatherAndTheSkyAlwaysChanges()
        {
            var seen = new bool[4, 8];
            for (int season = 0; season < 4; season++)
                for (int i = 0; i < 400; i++)
                {
                    s.clock = (season * Almanac.SeasonDays + .1) * Almanac.DaySeconds;
                    int before = s.weather;
                    farm.Sky.Change();
                    Assert.AreNotEqual(before, s.weather);
                    Assert.That(s.weatherLeft, Is.InRange(50, 110));
                    seen[season, s.weather] = true;
                }
            Assert.IsTrue(seen[3, (int)Weather.Snow]);
            Assert.IsFalse(seen[1, (int)Weather.Snow], "No snow in summer");
            Assert.IsTrue(seen[1, (int)Weather.Heat]);
            Assert.IsFalse(seen[3, (int)Weather.Rain], "Rain turns to snow in winter");
            foreach (Weather weather in Enum.GetValues(typeof(Weather)))
            {
                Assert.IsNotEmpty(Almanac.Name(weather));
                Assert.IsNotEmpty(Almanac.Effect(weather));
                Assert.IsTrue(Enumerable.Range(0, 4).Any(i => seen[i, (int)weather]), weather.ToString());
            }
        }

        [Test]
        public void RainWatersEveryPlant()
        {
            Assert.AreEqual(Stage.Dry, s.plots[4].Stage);
            s.weather = (int)Weather.Rain;
            s.weatherLeft = 60;
            farm.Tick(1);
            Assert.AreEqual(Stage.Growing, s.plots[4].Stage);
            Assert.That(s.Valid());
        }

        [Test]
        public void PlantsLikeTheirSeasonTheirHourAndGoodWeather()
        {
            var summer = Herbs.All[1];
            float Rate(int day, float part, Weather weather)
            {
                s.clock = (day + part) * Almanac.DaySeconds;
                s.weather = (int)weather;
                return farm.Sky.Growth(summer);
            }
            float fits = Rate(2, .2f, Weather.Clear), against = Rate(6, .2f, Weather.Clear), neutral = Rate(0, .2f, Weather.Clear);
            Assert.AreEqual(1.25f, fits, .001f);
            Assert.AreEqual(.8f, against, .001f);
            Assert.AreEqual(1, neutral, .001f);
            Assert.Greater(Rate(0, .2f, Weather.Rain), neutral);
            Assert.Less(Rate(0, .2f, Weather.Heat), neutral);
            var moon = Herbs.All.First(h => h.Night);
            s.weather = 0;
            s.clock = .2 * Almanac.DaySeconds;
            float day = farm.Sky.Growth(moon);
            s.clock = .8 * Almanac.DaySeconds;
            Assert.Greater(farm.Sky.Growth(moon), day);
        }

        [Test]
        public void MeditationSkipsToTheNextTurnOfTheDay()
        {
            Assert.IsFalse(farm.Sky.Night);
            double grown = s.plots[5].elapsed;
            Assert.AreEqual(Outcome.Meditate, farm.Meditate());
            Assert.IsTrue(farm.Sky.Night);
            Assert.Greater(s.plots[5].elapsed, grown);
            Assert.AreEqual(Outcome.Cooldown, farm.Meditate());
            s.restCooldown = 0;
            farm.Battle.Spawn(0, 0);
            Assert.AreEqual(Outcome.Danger, farm.Meditate());
            s.foes.Clear();
            Assert.AreEqual(Outcome.Meditate, farm.Meditate());
            Assert.IsFalse(farm.Sky.Night);
            Assert.AreEqual(2, farm.Sky.DayOfSeason);
            Assert.That(s.Valid());
        }

        [Test]
        public void NightMakesMonstersStrongerAndMoreRewarding()
        {
            while (s.level < 12) farm.Hero.Gain(Cultivator.Need(s.level) - s.exp);
            s.clock = .8 * Almanac.DaySeconds;
            var foe = farm.Battle.Spawn(0, 0, FoeRank.Common);
            Assert.IsTrue(foe.night);
            int health = foe.MaxHealth, points = foe.Points;
            foe.night = false;
            Assert.Greater(health, foe.MaxHealth);
            Assert.Greater(points, foe.Points);
            s.foes.Clear();
            float wait = farm.Battle.SpawnDelay;
            s.clock = .2 * Almanac.DaySeconds;
            Assert.Less(wait, farm.Battle.SpawnDelay);
        }
    }
}
