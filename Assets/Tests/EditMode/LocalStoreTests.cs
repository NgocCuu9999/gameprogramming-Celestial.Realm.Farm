using System;
using System.IO;
using System.Text;
using NUnit.Framework;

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
            a.hasSpirit = true;
            a.wardCooldown = 2;
            store.Save("May_1", a, 100);
            var b = store.Load("May_2", 100, out _);
            var g = store.Load(LocalStore.Guest, 100, out _);
            Assert.AreEqual(36, b.stones);
            Assert.AreEqual(36, g.stones);
            var loaded = store.Load("may_1", 999, out bool backup);
            Assert.IsFalse(backup);
            Assert.AreEqual(199, loaded.stones);
            Assert.AreEqual(2, loaded.wardCooldown);
            Assert.AreEqual(5, loaded.health);
            Assert.IsTrue(loaded.hasSpirit);
            Assert.AreEqual(Stage.Dry, loaded.plots[6].Stage);
            Assert.AreEqual(Stage.Ripe, loaded.plots[8].Stage);
            var older = store.Load("May_1", 90, out _);
            Assert.AreEqual(7, older.plots[8].elapsed);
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
