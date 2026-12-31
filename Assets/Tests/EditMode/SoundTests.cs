using NUnit.Framework;

namespace CelestialFarm.Tests
{
    public class SoundTests
    {
        [Test]
        public void LoudMomentsAreRoundedOffAndQuietOnesStayAsTheyAre()
        {
            float before = -1;
            for (int i = 0; i <= 400; i++)
            {
                float wave = i * .01f, now = Limiter.Soften(wave);
                if (wave <= Limiter.Untouched) Assert.AreEqual(wave, now, 1e-6f);
                Assert.Greater(now, before, "level " + wave);
                Assert.Less(now, 1);
                Assert.AreEqual(-now, Limiter.Soften(-wave), 1e-6f);
                before = now;
            }
        }
    }
}
