#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CelestialFarm.Tests
{
    public sealed class GardenPlayTests
    {
        string folder;
        GameSession session;

        [UnitySetUp]
        public IEnumerator Enter()
        {
            folder = Path.Combine(Path.GetTempPath(), "CRF-Play-" + Guid.NewGuid().ToString("N"));
            GameSession.TestDirectory = folder;
            yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return null;
            session = GameSession.Current;
            Assert.IsNotNull(session);
        }

        [UnityTearDown]
        public IEnumerator Exit()
        {
            Controls.TestKey = KeyCode.None;
            Controls.TestMove = Vector2.zero;
            yield return SceneManager.LoadSceneAsync("MainMenu");
            if (GameSession.Current) UnityEngine.Object.Destroy(GameSession.Current.gameObject);
            yield return null;
            GameSession.TestDirectory = null;
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }

        static Button Button(string name) =>
            UnityEngine.Object.FindObjectsByType<Button>(FindObjectsSortMode.None).First(b => b.name == name);

        IEnumerator WaitScene(string name)
        {
            float until = Time.realtimeSinceStartup + 10;
            while ((session.Loading || SceneManager.GetActiveScene().name != name) && Time.realtimeSinceStartup < until)
                yield return null;
            Assert.AreEqual(name, SceneManager.GetActiveScene().name);
            Assert.IsFalse(session.Loading);
        }

        static InputField Field(string id) => GameObject.Find(id).GetComponent<InputField>();

        static bool Shows(string part) =>
            UnityEngine.Object.FindObjectsByType<Text>(FindObjectsSortMode.None).Any(t => t.text.Contains(part));

        // Held for exactly one Update, like a quick tap.
        static IEnumerator Press(KeyCode key)
        {
            Controls.TestKey = key;
            yield return null;
            Controls.TestKey = KeyCode.None;
        }

        [UnityTest]
        public IEnumerator RegistrationConfirmPasswordAndSignInFromMenu()
        {
            string password = Guid.NewGuid().ToString("N");
            Button("Register").onClick.Invoke();
            Field("Username").text = "Test_123";
            Field("Password").text = password;
            Field("Confirm").text = "Incorrect";
            Assert.AreEqual(InputField.ContentType.Password, Field("Password").contentType);
            Assert.AreEqual(InputField.ContentType.Password, Field("Confirm").contentType);
            Button("Submit").onClick.Invoke();
            yield return null;
            Assert.AreEqual("MainMenu", SceneManager.GetActiveScene().name);
            Assert.IsFalse(Directory.Exists(folder));
            Field("Confirm").text = password;
            Button("Submit").onClick.Invoke();
            yield return WaitScene("Garden");
            Assert.AreEqual("Test_123", session.DisplayName);
            var game = UnityEngine.Object.FindFirstObjectByType<GardenController>();
            game.ActionAtPlayer();
            game.Show(Window.Pause);
            Button("Logout").onClick.Invoke();
            yield return WaitScene("MainMenu");
            Assert.IsNull(session.Account);
            Button("Login").onClick.Invoke();
            Field("Username").text = "test_123";
            Field("Password").text = "wrong password";
            Button("Submit").onClick.Invoke();
            for (float until = Time.realtimeSinceStartup + 10; !Shows("chưa đúng") && Time.realtimeSinceStartup < until;)
                yield return null;
            yield return null;
            yield return null;
            Assert.AreEqual("MainMenu", SceneManager.GetActiveScene().name);
            Assert.AreEqual("", Field("Password").text);
            Assert.IsTrue(Field("Password").isFocused, "The next try starts in the empty password field");
            Assert.AreEqual("test_123", Field("Username").text);
            Field("Password").text = password;
            Button("Submit").onClick.Invoke();
            yield return WaitScene("Garden");
            Assert.AreEqual("Test_123", session.DisplayName);
            Assert.AreEqual(1, session.State.harvests);
        }

        [UnityTest]
        public IEnumerator ConfirmingRestartIsRequiredAndEscapeEquivalentKeepsProgress()
        {
            yield return StartGarden();
            var game = UnityEngine.Object.FindFirstObjectByType<GardenController>();
            game.ActionAtPlayer();
            Button("Pause").onClick.Invoke();
            Button("New season").onClick.Invoke();
            Button("Cancel").onClick.Invoke();
            Assert.AreEqual(Window.Pause, game.Panel);
            Assert.AreEqual(1, session.State.season);
            Assert.AreEqual(1, session.State.StockCount);
            Button("New season").onClick.Invoke();
            Button("Confirm").onClick.Invoke();
            yield return WaitScene("Garden");
            Assert.AreEqual(2, session.State.season);
            Assert.AreEqual(0, session.State.StockCount);
            Assert.AreEqual(15, session.State.best);
        }

        IEnumerator StartGarden()
        {
            Button("Guest").onClick.Invoke();
            yield return WaitScene("Garden");
        }

        [UnityTest]
        public IEnumerator MenuGardenClickToWalkInventoryShopPauseReload()
        {
            Button("Register").onClick.Invoke();
            Assert.IsNotNull(GameObject.Find("Confirm"));
            Button("Back").onClick.Invoke();
            yield return StartGarden();
            var game = UnityEngine.Object.FindFirstObjectByType<GardenController>();
            Assert.AreEqual(9, game.map.soil.GetUsedTilesCount() > 0 ?
                Enumerable.Range(0, 15).Count(i => game.map.soil.HasTile(GardenMap.Cell(i))) : 0);
            game.ActionAtPlayer();
            Assert.AreEqual(1, game.State.harvests);
            var point = game.map.Center(1);
            game.ClickWorld(point);
            yield return new WaitForSeconds(1.6f);
            Assert.AreEqual(Stage.Dry, game.State.plots[1].Stage);
            game.ClickWorld(point);
            Assert.AreEqual(Stage.Growing, game.State.plots[1].Stage);
            Button("Inventory").onClick.Invoke();
            float elapsed = game.State.plots[1].elapsed;
            yield return new WaitForSeconds(.3f);
            Assert.AreEqual(elapsed, game.State.plots[1].elapsed);
            Button("Open shop").onClick.Invoke();
            Button("Sell all").onClick.Invoke();
            Assert.AreEqual(46, game.State.stones);
            Button("Buy 0").onClick.Invoke();
            Assert.AreEqual(42, game.State.stones);
            Button("Sell seed 0").onClick.Invoke();
            Assert.AreEqual(44, game.State.stones);
            Assert.AreEqual(1, game.State.TotalSold);
            Button("Return").onClick.Invoke();
            Button("Pause").onClick.Invoke();
            Button("Logout").onClick.Invoke();
            yield return WaitScene("MainMenu");
            yield return StartGarden();
            Assert.AreEqual(44, session.State.stones);
            Assert.AreEqual(1, session.State.TotalSold);
        }

        [UnityTest]
        public IEnumerator KeyboardPlantsWatersHarvestsAndCastsEverySkill()
        {
            yield return StartGarden();
            var s = session.State;
            yield return Press(KeyCode.E);
            Assert.AreEqual(1, s.harvests);
            yield return Press(KeyCode.Alpha2);
            yield return Press(KeyCode.E);
            Assert.AreEqual(1, s.plots[12].kind);
            Assert.AreEqual(Stage.Dry, s.plots[12].Stage);
            yield return Press(KeyCode.E);
            Assert.AreEqual(Stage.Growing, s.plots[12].Stage);

            s.plots[12].elapsed = Herbs.All[1].Seconds;
            yield return Press(KeyCode.Q);
            Assert.AreEqual(1, s.harvests, "Wind is still locked at level 1");
            s.exp = FarmState.SecondLevel;
            yield return Press(KeyCode.Q);
            Assert.AreEqual(2, s.harvests);
            yield return Press(KeyCode.R);
            Assert.AreEqual(Stage.Growing, s.plots[6].Stage);
            s.health = 2;
            yield return Press(KeyCode.F);
            Assert.AreEqual(4, s.health);
            yield return Press(KeyCode.Space);
            Assert.Greater(s.wardCooldown, 0);
        }

        [UnityTest]
        public IEnumerator KeyboardOpensPanelsAndWalkingByHandCancelsTheClickedTarget()
        {
            yield return StartGarden();
            var game = UnityEngine.Object.FindFirstObjectByType<GardenController>();
            foreach (var (key, panel) in new[]
            {
                (KeyCode.B, Window.Inventory), (KeyCode.M, Window.Market),
                (KeyCode.H, Window.Guide), (KeyCode.Escape, Window.Pause)
            })
            {
                yield return Press(key);
                Assert.AreEqual(panel, game.Panel);
                yield return Press(KeyCode.E);
                Assert.AreEqual(0, game.State.harvests, "Garden keys must be ignored behind a panel");
                yield return Press(KeyCode.Escape);
                Assert.AreEqual(Window.None, game.Panel);
            }

            game.ClickWorld(new Vector2(4.6f, -2.6f));
            Assert.IsTrue(game.player.WalkingTo);
            float x = game.player.Position.x;
            Controls.TestMove = Vector2.left;
            yield return new WaitForSeconds(.35f);
            Controls.TestMove = Vector2.zero;
            Assert.IsFalse(game.player.WalkingTo);
            Assert.Less(game.player.Position.x, x - .8f);
        }

        [UnityTest]
        public IEnumerator DialogsReplaceToastsAndReportFailedSaves()
        {
            yield return StartGarden();
            var game = UnityEngine.Object.FindFirstObjectByType<GardenController>();
            Button("Wind").onClick.Invoke();
            Assert.IsNotNull(GameObject.Find("Notification"), "A locked skill explains itself in a toast");
            Button("Pause").onClick.Invoke();
            Assert.IsNull(GameObject.Find("Notification"), "A toast must not cover the dialog title");

            string path = session.Store.SavePath(session.Account);
            using (new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            {
                Button("Save").onClick.Invoke();
                Assert.IsTrue(Shows("Chưa lưu được vườn"));
                Button("Logout").onClick.Invoke();
                Assert.IsFalse(session.Loading, "Leaving is blocked until the garden is safe");
                game.Show(Window.Market);
                Button("Buy 0").onClick.Invoke();
                Assert.AreEqual(32, game.State.stones);
                Assert.IsTrue(Shows("Chưa lưu được vườn"), "The purchase message must not hide the failed save");
            }
            Button("Buy 0").onClick.Invoke();
            Assert.IsFalse(Shows("Chưa lưu được vườn"));
            Assert.AreEqual(28, session.Store.Load(session.Account, GameSession.Now, out _).stones);

            Assert.IsFalse(Button("Sell 1").interactable);
            Assert.Less(Button("Sell 1").GetComponent<CanvasGroup>().alpha, .5f);
            Assert.IsTrue(Button("Sell seed 1").interactable);
        }

        [UnityTest]
        public IEnumerator DynamicPlayerStopsAtPondCollider()
        {
            yield return StartGarden();
            var game = UnityEngine.Object.FindFirstObjectByType<GardenController>();
            var rb = game.player.GetComponent<Rigidbody2D>();
            rb.position = new Vector2(5.26f, 0);
            game.enabled = false;
            game.player.SetInput(Vector2.right);
            yield return new WaitForSeconds(.4f);
            Assert.Greater(game.player.Position.x, 5.3f);
            Assert.Less(game.player.Position.x, 5.53f);
            game.player.Stop();
            game.enabled = true;
        }

        [UnityTest]
        public IEnumerator PhysicalSpiritContactLosesAndRestartResets()
        {
            yield return StartGarden();
            var game = UnityEngine.Object.FindFirstObjectByType<GardenController>();
            game.ActionAtPlayer();
            game.State.health = 1;
            game.State.threatIn = 0;
            yield return null;
            yield return null;
            Assert.IsNotNull(game.Enemy);
            game.Enemy.GetComponent<Rigidbody2D>().position = game.player.Position;
            yield return new WaitForSeconds(.2f);
            yield return WaitScene("Result");
            Assert.AreEqual(SeasonResult.Lost, session.State.result);
            Button("Again").onClick.Invoke();
            yield return WaitScene("Garden");
            Assert.AreEqual(5, session.State.health);
            Assert.AreEqual(2, session.State.season);
            Assert.Greater(session.State.best, 0);
        }

        [UnityTest]
        public IEnumerator WardDestroysSpiritBeforeContact()
        {
            yield return StartGarden();
            var game = UnityEngine.Object.FindFirstObjectByType<GardenController>();
            game.ActionAtPlayer();
            game.State.threatIn = 0;
            yield return null;
            yield return null;
            game.Enemy.GetComponent<Rigidbody2D>().position = game.player.Position + Vector2.right;
            yield return new WaitForFixedUpdate();
            Assert.IsTrue(game.ThreatInRange);
            Button("Ward").onClick.Invoke();
            yield return null;
            Assert.AreEqual(5, session.State.health);
            Assert.IsFalse(session.State.hasSpirit);
            Assert.AreEqual(1, session.State.repelled);
            Assert.IsTrue(!game.Enemy);
        }

        [UnityTest]
        public IEnumerator WinOpensResultsAndFreePlayKeepsProgress()
        {
            yield return StartGarden();
            var game = UnityEngine.Object.FindFirstObjectByType<GardenController>();
            game.State.stock = new[] { 4, 4, 4 };
            Button("Shop").onClick.Invoke();
            Button("Sell all").onClick.Invoke();
            Button("Expand").onClick.Invoke();
            yield return WaitScene("Result");
            Assert.AreEqual(SeasonResult.Won, session.State.result);
            Button("Again").onClick.Invoke();
            yield return WaitScene("Garden");
            Assert.AreEqual(SeasonResult.FreePlay, session.State.result);
            Assert.AreEqual(12, session.State.TotalSold);
            Assert.AreEqual(1, session.State.expansions);
        }
    }
}
#endif
