using System.Linq;
using NUnit.Framework;

namespace CelestialFarm.Tests
{
    // The table of 227 herbs is generated, so its promises are checked here.
    public class HerbTests
    {
        [Test]
        public void EveryLevelOpensOneClassicHerbAndSpecialSeedsHaveTheirOwnConditions()
        {
            Assert.AreEqual(227, Herbs.All.Length);
            Assert.AreEqual(-1, Herbs.OpenedAt(1));
            for (int level = 2; level <= Cultivator.MaxLevel; level++)
            {
                int kind = Herbs.OpenedAt(level);
                Assert.AreEqual(level + 1, kind);
                Assert.AreEqual(level, Herbs.LevelOf(kind));
            }
            Assert.AreEqual(-1, Herbs.OpenedAt(Cultivator.MaxLevel + 1));
            var s = FarmState.NewGame();
            Assert.AreEqual(3, s.OpenHerbs);
            s.level = Cultivator.MaxLevel;
            Assert.AreEqual(Herbs.Secret, s.OpenHerbs);
            Assert.IsFalse(s.Opened(Herbs.Count - 1));
            for (int k = Herbs.Secret; k < Herbs.Count; k++) Lineage.Discover(s, k);
            Assert.AreEqual(Herbs.Count, s.OpenHerbs);
            Assert.IsTrue(s.Opened(Herbs.Count - 1));
        }

        [Test]
        public void NamesAreUniqueAndEveryHerbIsWorthPlanting()
        {
            Assert.AreEqual(Herbs.Count, Herbs.All.Select(h => h.Name).Distinct().Count());
            Assert.AreEqual(Herbs.Count, Herbs.All.Select(h => h.Note).Distinct().Count());
            foreach (var herb in Herbs.All)
            {
                Assert.Greater(herb.Cost, 0, herb.Name);
                Assert.Greater(herb.Price, herb.Cost, herb.Name);
                Assert.Greater(herb.Experience, 0, herb.Name);
                Assert.Greater(herb.Points, 0, herb.Name);
                Assert.That(herb.Seedling, Is.InRange(0, Herbs.Families - 1), herb.Name);
                Assert.Less(herb.Name.Length, 24, herb.Name);
            }
        }

        [Test]
        public void GrowingTimesReachFromOneMinuteToSeveralDays()
        {
            Assert.AreEqual(60, Herbs.All.Min(h => h.Seconds));
            Assert.GreaterOrEqual(Herbs.All.Max(h => h.Seconds), 3 * 86400);
            Assert.GreaterOrEqual(Herbs.All.Count(h => h.Seconds <= 900), 40, "Many quick herbs");
            Assert.GreaterOrEqual(Herbs.All.Count(h => h.Seconds >= 86400), 8, "Some take days");
            double previous = 0;
            foreach (var rank in Herbs.All.GroupBy(h => h.Rank).OrderBy(g => g.Key))
            {
                double middle = rank.OrderBy(h => h.Seconds).ElementAt(rank.Count() / 2).Seconds;
                Assert.Greater(middle, previous, "Rarer herbs take longer: " + rank.Key);
                previous = middle;
            }
            foreach (Season season in System.Enum.GetValues(typeof(Season)))
                Assert.GreaterOrEqual(Herbs.All.Count(h => h.Season == season), 15, season.ToString());
        }

        [TestCase(0, "0s")]
        [TestCase(45, "45s")]
        [TestCase(60, "1p")]
        [TestCase(90, "1p30")]
        [TestCase(725, "12p")]
        [TestCase(3600, "1g")]
        [TestCase(19200, "5g 20p")]
        [TestCase(86400, "1n")]
        [TestCase(183600, "2n 3g")]
        public void TimesAreShortEnoughForALabel(int seconds, string text) => Assert.AreEqual(text, Herbs.Time(seconds));
    }
}
