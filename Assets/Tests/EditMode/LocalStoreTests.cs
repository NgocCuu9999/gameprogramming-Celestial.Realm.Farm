using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

namespace CelestialFarm.Tests
{
    public class LocalStoreTests
    {
        LocalStore store;
        string folder;
        [SetUp]
        public void SetUp()
        {
            folder = Path.Combine(Path.GetTempPath(), "CRF-Tests-" + Guid.NewGuid().ToString("N"));
            store = new LocalStore(folder);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }

        [Test]
        public void SaveBesideTheGameNeverReplacesANewerOne()
        {
            var state = FarmState.NewGame(null, 9);
            state.stones = 70;
            Assert.IsTrue(store.SaveAside("Sen", state, 100).Wait(5000));
            Assert.AreEqual(70, store.Load("Sen", 100, out _).stones);
            for (int i = 0; i < 30; i++)
            {
                state.stones = 1000 + i;
                var late = store.SaveAside("Sen", state, 100);
                state.stones = 5000 + i;
                store.Save("Sen", state, 100);
                Assert.IsTrue(late.Wait(5000));
                Assert.AreEqual(5000 + i, store.Load("Sen", 100, out bool recovered).stones);
                Assert.IsFalse(recovered);
            }
            Assert.IsEmpty(Directory.GetFiles(folder, "*.tmp"));
        }

        [Test]
        public void SaveBesideTheGameReportsABlockedFile()
        {
            var state = FarmState.NewGame(null, 9);
            store.Save("Sen", state, 100);
            using (new FileStream(store.SavePath("Sen"), FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            {
                var task = store.SaveAside("Sen", state, 101);
                Assert.Throws<AggregateException>(() => task.Wait(5000));
                Assert.IsInstanceOf<IOException>(task.Exception.InnerException);
            }
            Assert.IsTrue(store.SaveAside("Sen", state, 102).Wait(5000));
        }

        [TestCase("")]
        [TestCase("ab")]
        [TestCase("../a")]
        [TestCase("A a")]
        [TestCase("red:fox")]
        [TestCase("abc01234567890123456789")]
        public void InvalidNamesCannotBecomePaths(string name) =>
            Assert.Throws<ProfileException>(() => LocalStore.Normalize(name));

        [Test]
        public void RegisterRejectsWeakLengthDuplicateAndWrongPassword()
        {
            string password = "Sen_" + Guid.NewGuid().ToString("N");
            Assert.Throws<ProfileException>(() => store.Authenticate("Sen", "tiny", true));
            Assert.AreEqual("Sen", store.Authenticate("Sen", password, true));
            Assert.Throws<ProfileException>(() => store.Authenticate("sen", password, true));
            Assert.Throws<ProfileException>(() => store.Authenticate("Sen", password + "a", false));
            Assert.AreEqual("Sen", store.Authenticate(" SEN ", password, false));
            string json = File.ReadAllText(Directory.GetFiles(folder)[0]);
            Assert.IsFalse(json.Contains(password));
            Assert.IsTrue(json.Contains("salt") && json.Contains("verifier"));
        }

        [Test]
        public void PasswordHashMatchesPublishedVectorOnBothPaths()
        {
            const string secret = "passwordPASSWORDpassword";
            var salt = Encoding.ASCII.GetBytes("saltSALTsaltSALTsaltSALTsaltSALTsalt");
            const string published = "34-8C-89-DB-CB-D3-2B-2F-32-D8-14-B8-11-6E-84-CF-" +
                                     "2B-17-34-7E-BC-18-00-18-1C-4E-2A-1F-B8-DD-53-E1";
            Assert.AreEqual(published, BitConverter.ToString(PasswordHash.Managed(secret, salt, 4096)));
            Assert.AreEqual(published, BitConverter.ToString(PasswordHash.Native(secret, salt, 4096)));
            const string accented = "Bích Tâm Liên 123";
            CollectionAssert.AreEqual(PasswordHash.Managed(accented, salt, 900), PasswordHash.Derive(accented, salt, 900));
        }

        [Test]
        public void GardensAndGuestAreIsolatedAndDryCropsStayDryOffline()
        {
            var a = FarmState.NewGame();
            a.stones = 199;
            a.wardCooldown = 1;
            new Farm(a).Battle.Spawn(3, 1);
            store.Save("May_1", a, 100);
            var b = store.Load("May_2", 100, out _);
            var g = store.Load(LocalStore.Guest, 100, out _);
            Assert.AreEqual(36, b.stones);
            Assert.AreEqual(36, g.stones);
            var loaded = store.Load("may_1", 999, out bool backup);
            Assert.IsFalse(backup);
            Assert.AreEqual(199, loaded.stones);
            Assert.AreEqual(1, loaded.wardCooldown);
            Assert.AreEqual(Cultivator.StartHealth, loaded.health);
            Assert.AreEqual(1, loaded.foes.Count);
            Assert.AreEqual(a.foes[0].MaxHealth, loaded.foes[0].health);
            Assert.AreEqual(Stage.Dry, loaded.plots[4].Stage);
            Assert.AreEqual(Stage.Ripe, loaded.plots[5].Stage);
            var older = store.Load("May_1", 90, out _);
            Assert.AreEqual(45, older.plots[5].elapsed, "A clock that was set back adds nothing");
        }

        [Test]
        public void LongAbsenceRipensWateredPlantsButNotWithoutLimit()
        {
            var s = FarmState.NewGame();
            int slow = Array.FindIndex(Herbs.All, h => h.Seconds >= 2 * 86400);
            s.plots[0].Plant(slow, true);
            s.plots[1].Plant(slow);
            store.Save("Xa_nha", s, 1000);
            var later = store.Load("Xa_nha", 1000 + 86400, out _);
            Assert.AreEqual(86400, later.plots[0].elapsed, .001);
            Assert.AreEqual(Stage.Dry, later.plots[1].Stage);
            Assert.AreEqual(1000 + 86400, later.savedUtc);
            var years = store.Load("Xa_nha", 1000 + 900L * 86400, out _);
            Assert.AreEqual(Stage.Ripe, years.plots[0].Stage);
            Assert.IsTrue(years.Valid());
        }

        // Exactly what version 1.0 wrote: three herbs, fifteen plots, five hearts.
        [Test]
        public void SaveOfTheFirstVersionIsConverted()
        {
            var plots = new string[15];
            for (int i = 0; i < 15; i++) plots[i] = "{\"kind\":-1,\"watered\":false,\"elapsed\":0.0}";
            plots[1] = "{\"kind\":0,\"watered\":true,\"elapsed\":12.0}";
            plots[5] = "{\"kind\":2,\"watered\":true,\"elapsed\":15.0}";
            plots[13] = "{\"kind\":1,\"watered\":false,\"elapsed\":0.0}";
            string json = "{\"version\":1,\"seeds\":[4,2,1],\"stock\":[3,0,2],\"sold\":[5,1,0],\"stones\":77,\"selected\":1,\"pills\":2," +
                "\"score\":310,\"best\":640,\"expansions\":1,\"harvests\":14,\"repelled\":3,\"season\":2,\"exp\":120,\"health\":3,\"result\":0," +
                "\"windCooldown\":3.5,\"rainCooldown\":0.0,\"wardCooldown\":1.0,\"played\":200.0,\"threatIn\":9.0,\"hasSpirit\":true," +
                "\"spiritX\":2.0,\"spiritY\":1.0,\"playerX\":1.5,\"playerY\":-2.6,\"savedUtc\":1000,\"plots\":[" + string.Join(",", plots) + "]}";
            Directory.CreateDirectory(folder);
            File.WriteAllText(store.SavePath("Cu_1"), json);
            var s = store.Load("Cu_1", 1000, out bool backup);
            Assert.IsFalse(backup);
            Assert.IsTrue(s.Valid());
            Assert.AreEqual(FarmState.Version, s.version);
            Assert.AreEqual(Herbs.Count, s.seeds.Length);
            Assert.AreEqual(new[] { 4, 2, 1 }, new[] { s.seeds[0], s.seeds[1], s.seeds[2] });
            Assert.AreEqual(new[] { 3, 0, 2 }, new[] { s.stock[0], s.stock[1], s.stock[2] });
            Assert.AreEqual(77, s.stones);
            Assert.AreEqual(310, s.score);
            Assert.AreEqual(640, s.best);
            Assert.AreEqual(14, s.harvests);
            Assert.GreaterOrEqual(s.level, 3, "120 experience were the third level");
            Assert.AreEqual(Stage.Ripe, s.plots[0].Stage);
            Assert.AreEqual(Stage.Growing, s.plots[10].Stage, "The left column became the first bed that is bought");
            Assert.AreEqual(.5f, s.plots[10].Progress, .01f);
            Assert.AreEqual(1, s.plots[8].kind);
            store.Save("Cu_1", s, 1001);
            Assert.AreEqual(s.level, store.Load("Cu_1", 1001, out _).level);
        }

        // Version 3 knew one kind of gate pill and neither great demons nor a level that can be lost.
        [Test]
        public void SaveOfTheThirdVersionKeepsItsGatePills()
        {
            var old = PracticeGarden.Create(61);
            old.journey.keys = 4;
            old.journey.mastery = new[] { 1, 2, 7, 3, 4, 5 };
            old.savedUtc = 1000;
            string json = JsonUtility.ToJson(old).Replace("\"version\":" + FarmState.Version, "\"version\":3");
            foreach (string field in new[] { "peak", "broken", "crystals", "gatePills", "raid", "raidLeft", "raidIn", "raids", "raidWins", "furnaceDown", "slayer", "leisure", "fury" })
                json = Regex.Replace(json, "\"" + field + "\":(\\[[^\\]]*\\]|[^,}]*),?", "").Replace(",}", "}");
            Assert.IsFalse(json.Contains("raid") || json.Contains("gatePills") || json.Contains("peak"));
            Directory.CreateDirectory(folder);
            File.WriteAllText(store.SavePath("Cu_3"), json);
            var s = store.Load("Cu_3", 1000, out bool backup);
            Assert.IsFalse(backup);
            Assert.IsTrue(s.Valid());
            Assert.AreEqual(61, s.level);
            Assert.AreEqual(61, s.Peak);
            Assert.AreEqual(4, new Farm(s).Ascension.Pills, "They open the gate ahead");
            Assert.AreEqual(4, s.journey.gatePills[3]);
            Assert.AreEqual(0, s.journey.keys + s.journey.crystals + Raid.Ruined(s));
            Assert.AreEqual(Raid.FirstWait, s.journey.raidIn);
            Assert.AreEqual(old.stones, s.stones);
            Assert.AreEqual(old.StockCount, s.StockCount);
            Assert.AreEqual(old.journey.ore, s.journey.ore);
            Assert.AreEqual(new[] { 1, 2, 3, 4, 5 }, s.journey.mastery, "The treat for beasts is gone, every other recipe keeps its practice");
            store.Save("Cu_3", s, 1001);
            Assert.AreEqual(4, store.Load("Cu_3", 1001, out _).journey.gatePills[3]);
        }

        // In version 4 spirit beasts lived in the valley, and the lightning of a trial fell into the garden.
        [TestCase(Festival.Contest, Festival.None, TestName = "SaveOfTheFourthVersion (beast guest)")]
        [TestCase(Festival.Invasion, Festival.Contest, TestName = "SaveOfTheFourthVersion (contest)")]
        [TestCase((Festival)7, Festival.Invasion, TestName = "SaveOfTheFourthVersion (invasion)")]
        public void SaveOfTheFourthVersionOnlyLosesTheBeasts(Festival then, Festival now)
        {
            var old = PracticeGarden.Create(20);
            var j = old.journey;
            j.mastery = new[] { 1, 2, 7, 3, 4, 5 };
            j.path = (PathKind)5;
            j.skills = 15;
            j.festival = then;
            j.eventLeft = 20;
            j.eventsSeen = 127;
            j.eventBag = 16 | 64 | 2;
            j.achievements = 1 | 1 << 6 | 1 << 7 | 1 << 8;
            j.trialRound = 2;
            j.trialTimer = 1.2f;
            j.trialHit = true;
            old.savedUtc = 1000;
            int pills = j.gatePills[0];
            string json = JsonUtility.ToJson(old).Replace("\"version\":" + FarmState.Version, "\"version\":4")
                .Replace("\"discoveries\":", "\"bond\":[3,1,0,0,0,0],\"tame\":3,\"party\":2,\"nectar\":7,\"fed\":4,\"petGuard\":1.5,\"visitor\":2,\"escaped\":12,\"strikeX\":-3.5,\"strikeY\":-2.6,\"discoveries\":");
            Directory.CreateDirectory(folder);
            File.WriteAllText(store.SavePath("Cu_4"), json);
            var s = store.Load("Cu_4", 1000, out bool backup);
            Assert.IsFalse(backup);
            Assert.IsTrue(s.Valid());
            Assert.AreEqual(FarmState.Version, s.version);
            Assert.AreEqual(now, s.journey.festival);
            Assert.AreEqual(Phenomena.Everything, s.journey.eventsSeen);
            Assert.AreEqual(2 | 32, s.journey.eventBag, "The guest is gone, the contest and the invasion moved up");
            Assert.AreEqual(1 | 1 << 8, s.journey.achievements);
            Assert.AreEqual(PathKind.None, s.journey.path);
            Assert.AreEqual(0, s.journey.skills);
            Assert.AreEqual(new[] { 1, 2, 3, 4, 5 }, s.journey.mastery);
            Assert.IsFalse(s.journey.Trial || s.journey.within);
            Assert.AreEqual(pills + 1, s.journey.gatePills[0], "The storm in the garden is called off and its pill comes back");
            Assert.AreEqual(old.level, s.level);
            Assert.AreEqual(old.stones, s.stones);
            Assert.AreEqual(old.StockCount, s.StockCount);
            Assert.AreEqual(old.SeedCount, s.SeedCount);
            Assert.IsTrue(new Farm(s).Tribulation.Ready, "The gate is open");
            store.Save("Cu_4", s, 1001);
            Assert.AreEqual(pills + 1, store.Load("Cu_4", 1001, out _).journey.gatePills[0]);
        }

        [Test]
        public void DamagedPrimaryRecoversWithoutOverwritingGoodBackup()
        {
            var s = FarmState.NewGame();
            string path = store.SavePath("Linh");
            store.Save("Linh", s, 100);
            s.stones = 90;
            store.Save("Linh", s, 102);
            File.WriteAllText(path, "{bad json");
            var loaded = store.Load("Linh", 104, out bool backup);
            Assert.IsTrue(backup);
            Assert.AreEqual(36, loaded.stones);
            store.Save("Linh", loaded, 104);
            Assert.AreEqual(36, store.Load("Linh", 104, out backup).stones);
            Assert.IsFalse(backup);
            Assert.IsTrue(File.Exists(path + ".bak"));
            File.WriteAllText(path, "{}");
            File.WriteAllText(path + ".bak", "{}");
            Assert.Throws<ProfileException>(() => store.Load("Linh", 105, out _));
            Assert.AreEqual("{}", File.ReadAllText(path));
        }

        [Test]
        public void InvalidStateCannotReplaceExistingFile()
        {
            var s = FarmState.NewGame();
            store.Save("Hoa", s, 100);
            s.plots[0].kind = 999;
            Assert.Throws<ProfileException>(() => store.Save("Hoa", s, 102));
            Assert.IsTrue(store.Load("Hoa", 100, out _).Valid());
            s.plots[0].kind = -1;
            s.playerX = float.NaN;
            Assert.IsFalse(s.Valid());
        }
    }
}
