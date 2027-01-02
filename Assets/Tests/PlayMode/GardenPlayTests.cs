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
    public sealed partial class GardenPlayTests
    {
        string folder;
        GameSession session;
        GardenController game;
        FarmState S => session.State;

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
            Time.timeScale = 1;
            Controls.TestKey = KeyCode.None;
            Controls.FireAssist = false;
            Controls.TestMove = Vector2.zero;
            Controls.TestPointer = null;
            // Waits for a save that is still being written, before its folder is removed.
            if (GameSession.Current) GameSession.Current.Save(out _);
            yield return SceneManager.LoadSceneAsync("MainMenu");
            if (GameSession.Current) UnityEngine.Object.Destroy(GameSession.Current.gameObject);
            yield return null;
            GameSession.TestDirectory = null;
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }

        static Button Button(string name) =>
            UnityEngine.Object.FindObjectsByType<Button>(FindObjectsSortMode.None).First(b => b.name == name);

        static void Click(string name)
        {
            var button = Button(name);
            Assert.IsTrue(button.interactable, name + " can be used");
            button.onClick.Invoke();
        }

        IEnumerator WaitScene(string name)
        {
            float until = Time.realtimeSinceStartup + 15;
            while ((session.Loading || SceneManager.GetActiveScene().name != name) && Time.realtimeSinceStartup < until)
                yield return null;
            Assert.AreEqual(name, SceneManager.GetActiveScene().name);
            Assert.IsFalse(session.Loading);
            game = UnityEngine.Object.FindFirstObjectByType<GardenController>();
        }

        IEnumerator StartGarden(FarmState state = null)
        {
            if (state != null) session.Store.Save(LocalStore.Guest, state, GameSession.Now);
            Click("Guest");
            yield return WaitScene("Garden");
            Physics2D.SyncTransforms();
        }

        static InputField Field(string id) => GameObject.Find(id).GetComponent<InputField>();

        static bool Shows(string part) =>
            UnityEngine.Object.FindObjectsByType<Text>(FindObjectsSortMode.None).Any(t => t.text.Replace('\n', ' ').Contains(part));

        // Held for exactly one Update, like a quick tap.
        static IEnumerator Press(KeyCode key)
        {
            Controls.TestKey = key;
            yield return null;
            Controls.TestKey = KeyCode.None;
        }

        IEnumerator Stand(Vector2 at)
        {
            game.player.Stop();
            game.player.GetComponent<Rigidbody2D>().position = at;
            game.player.transform.position = at;
            yield return new WaitForFixedUpdate();
            yield return null;
        }

        IEnumerator StandAt(int plot) => Stand(game.map.Center(plot) + new Vector2(.5f, -.5f));

        IEnumerator Arrive()
        {
            float until = Time.realtimeSinceStartup + 12;
            yield return null;
            while (game.player.WalkingTo && Time.realtimeSinceStartup < until) yield return null;
            yield return null;
        }

        static FarmState Leveled(int level, uint seed = 5)
        {
            var s = FarmState.NewGame(null, seed);
            var hero = new Cultivator(s);
            for (int i = 1; i < level; i++)
            {
                s.level++;
                s.AddScore(Cultivator.LevelBonus(s.level));
                s.traitPoints += Cultivator.PointsPerLevel;
                s.seeds[Herbs.OpenedAt(s.level)] += 2;
            }
            s.health = hero.MaxHealth;
            return s;
        }

        // Small, almost square, half a screen, maximised, 16:10, 21:9 and 24:10.
        static readonly Vector2Int[] Shapes =
        {
            new Vector2Int(1280, 720), new Vector2Int(800, 480), new Vector2Int(1024, 821), new Vector2Int(960, 1009), new Vector2Int(1920, 1009),
            new Vector2Int(1920, 1200), new Vector2Int(2560, 1080), new Vector2Int(3440, 1440)
        };

        // Shows the scene in a picture of the given size, laid out like a window of that shape.
        static IEnumerator Reshape(Vector2Int size)
        {
            var camera = Camera.main;
            if (camera.targetTexture) camera.targetTexture.Release();
            camera.targetTexture = new RenderTexture(size.x, size.y, 24);
            foreach (var canvas in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
            {
                if (!canvas.isRootCanvas) continue;
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.planeDistance = 1;
            }
            yield return null;
            yield return null;
            yield return null;
        }

        // In layout units from the lower left corner of the window.
        static Rect Placed(RectTransform canvas, string path)
        {
            var item = canvas.Find(path) as RectTransform;
            Assert.IsNotNull(item, path);
            var corners = new Vector3[4];
            item.GetWorldCorners(corners);
            Vector2 low = (Vector2)canvas.InverseTransformPoint(corners[0]) - canvas.rect.min, high = (Vector2)canvas.InverseTransformPoint(corners[2]) - canvas.rect.min;
            return Rect.MinMaxRect(low.x, low.y, high.x, high.y);
        }

        static void Inside(Rect item, Vector2 window, string what) => Assert.IsTrue(
            item.xMin > -.5f && item.yMin > -.5f && item.xMax < window.x + .5f && item.yMax < window.y + .5f, what + " " + item + " in " + window);

        [UnityTest]
        public IEnumerator PanelsKeepToTheEdgesOfAnyWindow()
        {
            // At the peak with everything running, so that every panel is there and as wide as it gets.
            var state = Leveled(Cultivator.MaxLevel);
            var j = state.journey;
            for (int i = 0; i < state.buffs.Length; i++) state.buffs[i] = Furnace.Duration;
            j.haste = j.tea = j.focus = j.spectral = j.blades = j.copy = j.fusion = j.techniqueTime = j.snare = 3000;
            j.path = PathKind.Sword;
            j.skills = 15;
            state.quick = new[] { 0, 1, 2, 3, 4 };
            state.expansions = 1;
            state.plots[11].Plant(24, true);
            Assert.IsTrue(new Farm(state).Events.Begin(Festival.Bloom));
            for (int i = 3; i < 6; i++) state.plots[i].Plant(i == 4 ? 2 : 1, true);
            yield return StartGarden(state);
            var canvas = (RectTransform)GameObject.Find("Garden HUD").transform;
            string[] panels =
            {
                "Top left corner/Player", "Top left corner/Effects", "Top edge/Warning", "Top right corner/Sky",
                "Top right corner/Currency", "Top right corner/Pause", "Top right corner/Hide interface",
                "Bottom left corner/Seeds", "Bottom edge/Actions", "Bottom right corner/Shortcuts"
            };
            foreach (var size in Shapes)
            {
                game.Show(Window.None);
                yield return Reshape(size);
                Vector2 window = canvas.rect.size;
                Assert.GreaterOrEqual(window.x, Ui.Narrow - .5f, "Width at " + size);
                Assert.GreaterOrEqual(window.y, Ui.Height - .5f, "Height at " + size);
                Assert.AreEqual((float)size.x / size.y, window.x / window.y, .01f);
                var at = panels.Select(p => Placed(canvas, p)).ToArray();
                for (int i = 0; i < at.Length; i++)
                {
                    Inside(at[i], window, panels[i] + " at " + size);
                    for (int k = 0; k < i; k++) Assert.IsFalse(at[i].Overlaps(at[k]), panels[i] + " covers " + panels[k] + " at " + size);
                }
                Assert.AreEqual(24, at[0].xMin, .5f, "Left edge at " + size);
                Assert.AreEqual(window.y - 18, at[0].yMax, .5f, "Upper edge at " + size);
                Assert.AreEqual(window.y - 18, at[2].yMax, .5f);
                Assert.AreEqual(window.x / 2, at[2].center.x, .5f, "Warning in the middle at " + size);
                Assert.AreEqual(window.y - 18, at[3].yMax, .5f);
                Assert.AreEqual(window.x - 26, at[5].xMax, .5f, "Right edge at " + size);
                Assert.AreEqual(24, at[7].xMin, .5f);
                Assert.AreEqual(window.x - 24, at[9].xMax, .5f);
                Assert.AreEqual(16, at[8].yMin, .5f, "Lower edge at " + size);
                // Move the pointer to a growing plot. Only its meter should be visible.
                Controls.TestPointer = Camera.main.WorldToScreenPoint(game.map.Center(5));
                yield return new WaitForSeconds(.2f);
                Assert.AreEqual(5, game.Hovered);
                var names = UnityEngine.Object.FindFirstObjectByType<WorldLabels>().Layer.GetComponentsInChildren<CanvasGroup>();
                foreach (var sign in names.Where(n => n.alpha > 0))
                {
                    var name = Placed(canvas, "Layout/World labels/" + sign.name);
                    Inside(name, window, sign.name + " at " + size);
                    for (int i = 0; i < at.Length; i++) Assert.IsFalse(at[i].Overlaps(name), panels[i] + " covers " + sign.name + " at " + size);
                }
                Vector2 plant = Camera.main.WorldToViewportPoint(game.map.Center(5));
                var label = Placed(canvas, "Layout/World labels/Growth");
                Assert.IsNotNull(GameObject.Find("Growth"));
                Assert.AreEqual(plant.x * window.x, label.center.x, 1.5f, "Label at " + size);
                Assert.AreEqual(plant.y * window.y - 43, label.yMax, 1.5f, "Label at " + size);
                Controls.TestPointer = Camera.main.WorldToScreenPoint(game.map.Center(11));
                yield return new WaitForSeconds(.2f);
                Assert.AreEqual(11, game.Hovered);
                var description = Placed(canvas, "Bottom edge/Plant in focus");
                Inside(description, window, "Plant description at " + size);
                Assert.IsFalse(description.Overlaps(Placed(canvas, "Layout/World labels/Growth")), "Description over lower plot at " + size);
                for (int i = 0; i < at.Length; i++)
                    Assert.IsFalse(description.Overlaps(at[i]), panels[i] + " covers the description at " + size);
                // A single harvest may trigger a level, an event and a seed discovery together.
                var hud = game.GetComponent<GardenHud>();
                hud.LevelUp(state.level, 1, 1);
                hud.Toast("Hạt dị chủng  ·  Âm Dương Liên");
                hud.Refresh();
                var notices = new[] { "Top edge/Warning", "Top edge/Level up", "Top edge/Notification",
                    "Bottom edge/Plant in focus" }.Select(p => Placed(canvas, p)).ToArray();
                for (int i = 0; i < notices.Length; i++)
                {
                    Inside(notices[i], window, "Notice at " + size);
                    for (int k = 0; k < i; k++) Assert.IsFalse(notices[i].Overlaps(notices[k]), "Notices overlap at " + size);
                }
                hud.HideToast();
                foreach (var (button, path) in new[] { ("Spells", "Bottom edge/Powers"), ("More", "Bottom right corner/Garden menu"),
                    ("Show map", "Bottom right corner/Map panel") })
                {
                    Click(button);
                    yield return null;
                    Assert.IsTrue(canvas.Find(path).gameObject.activeInHierarchy, path);
                    var panel = Placed(canvas, path);
                    Inside(panel, window, path);
                    for (int i = 0; i < at.Length; i++) Assert.IsFalse(panel.Overlaps(at[i]), path + " covers " + panels[i] + " at " + size);
                    if (button == "Spells") Assert.AreEqual(11, canvas.Find(path).GetComponentsInChildren<Button>().Length, "Slots at " + size);
                    if (canvas.Find("Bottom edge/Plant in focus").gameObject.activeInHierarchy)
                        Assert.IsFalse(panel.Overlaps(Placed(canvas, "Bottom edge/Plant in focus")), path + " covers the description");
                }
                Controls.TestPointer = null;
                foreach (var open in new[] { Window.Herbal, Window.Stats, Window.Market, Window.Guide, Window.Pause, Window.Journal, Window.Conversation, Window.Bag, Window.Sky })
                {
                    game.Show(open);
                    yield return null;
                    var dialogs = (RectTransform)canvas.Find("Front/Dialogs");
                    var card = dialogs.GetChild(dialogs.childCount - 1);
                    var place = Placed(canvas, "Front/Dialogs/" + card.name);
                    Inside(place, window, open + " at " + size);
                    Assert.AreEqual(window.x / 2, place.center.x, .5f);
                    Assert.AreEqual(window.y / 2, place.center.y, .5f);
                }
            }
        }

        [UnityTest]
        public IEnumerator MenusFillAnyWindow()
        {
            for (int scene = 0; scene < 2; scene++)
            {
                if (scene == 1)
                {
                    var won = FarmState.NewGame();
                    won.result = SeasonResult.Won;
                    session.Store.Save(LocalStore.Guest, won, GameSession.Now);
                    Click("Guest");
                    yield return WaitScene("Result");
                }
                foreach (var size in Shapes)
                {
                    yield return Reshape(size);
                    var view = Camera.main;
                    var picture = GameObject.Find("Dawn background").GetComponent<SpriteRenderer>().bounds;
                    Vector2 low = view.ViewportToWorldPoint(Vector2.zero), high = view.ViewportToWorldPoint(Vector2.one);
                    Assert.IsTrue(picture.min.x < low.x + .01f && picture.min.y < low.y + .01f && picture.max.x > high.x - .01f &&
                        picture.max.y > high.y - .01f, "Picture fills " + size);
                    var canvas = (RectTransform)GameObject.Find(scene == 0 ? "Main menu" : "Season results").transform;
                    Vector2 window = canvas.rect.size;
                    if (scene == 1)
                    {
                        Inside(Placed(canvas, "Layout/Report"), window, "Report at " + size);
                        Assert.AreEqual(window.x / 2, Placed(canvas, "Layout/Report").center.x, .5f);
                        continue;
                    }
                    var logo = Placed(canvas, "Top left corner/Content/Linh Dược Cốc");
                    Assert.AreEqual(64, logo.xMin, .5f, "Logo at " + size);
                    Assert.AreEqual(window.y - 96, logo.yMax, .5f, "Logo at " + size);
                    Inside(Placed(canvas, "Top left corner/Content/Guest"), window, "Guest at " + size);
                    Inside(Placed(canvas, "Top left corner/Content/Practice"), window, "Sample garden at " + size);
                    Assert.AreEqual(41, Placed(canvas, "Bottom left corner/Quit").yMin, .5f, "Lower edge at " + size);
                    var curtain = (RectTransform)GameObject.Find("Transition").transform;
                    var fade = Placed(curtain, "Layout/Fade");
                    Assert.IsTrue(fade.xMin < 0 && fade.yMin < 0 && fade.xMax > window.x && fade.yMax > window.y, "Curtain fills " + size);
                }
            }
        }

        [UnityTest]
        public IEnumerator RegistrationConfirmPasswordAndSignInFromMenu()
        {
            string password = Guid.NewGuid().ToString("N");
            Click("Register");
            Field("Username").text = "Test_123";
            Field("Password").text = password;
            Field("Confirm").text = "Incorrect";
            Assert.AreEqual(InputField.ContentType.Password, Field("Password").contentType);
            Assert.AreEqual(InputField.ContentType.Password, Field("Confirm").contentType);
            Click("Submit");
            yield return null;
            Assert.AreEqual("MainMenu", SceneManager.GetActiveScene().name);
            Assert.IsFalse(Directory.Exists(folder));
            Field("Confirm").text = password;
            Click("Submit");
            yield return WaitScene("Garden");
            Assert.AreEqual("Test_123", session.DisplayName);
            yield return StandAt(8);
            game.ActionAtPlayer();
            Assert.AreEqual(1, S.harvests);
            game.Show(Window.Pause);
            Click("Logout");
            yield return WaitScene("MainMenu");
            Assert.IsNull(session.Account);
            Click("Login");
            Field("Username").text = "test_123";
            Field("Password").text = "wrong password";
            Click("Submit");
            for (float until = Time.realtimeSinceStartup + 10; !Shows("chưa đúng") && Time.realtimeSinceStartup < until;)
                yield return null;
            yield return null;
            yield return null;
            Assert.AreEqual("MainMenu", SceneManager.GetActiveScene().name);
            Assert.AreEqual("", Field("Password").text);
            Assert.IsTrue(Field("Password").isFocused, "The next try starts in the empty password field");
            Assert.AreEqual("test_123", Field("Username").text);
            Field("Password").text = password;
            Click("Submit");
            yield return WaitScene("Garden");
            Assert.AreEqual("Test_123", session.DisplayName);
            Assert.AreEqual(1, S.harvests);
        }

        [UnityTest]
        public IEnumerator StartingOverNeedsAConfirmationAndKeepsTheRecord()
        {
            yield return StartGarden(Leveled(9));
            int best = S.best;
            Assert.Greater(best, 0);
            Click("Pause");
            Click("Start over");
            Click("Cancel");
            Assert.AreEqual(Window.Pause, game.Panel);
            Assert.AreEqual(9, S.level);
            Click("Start over");
            Click("Confirm");
            yield return WaitScene("Garden");
            Assert.AreEqual(1, S.level);
            Assert.AreEqual(550, S.health);
            Assert.AreEqual(best, S.best);
        }

        [UnityTest]
        public IEnumerator ClickToWalkBagShopPauseAndReload()
        {
            Click("Register");
            Assert.IsNotNull(GameObject.Find("Confirm"));
            Click("Back");
            yield return StartGarden();
            Assert.AreEqual(Beds.Starting, Enumerable.Range(0, Beds.Count).Count(i => game.map.soil.HasTile(GardenMap.Cell(i))));
            game.ClickWorld(game.map.Center(8));
            Assert.IsTrue(game.player.WalkingTo);
            yield return Arrive();
            Assert.AreEqual(1, S.harvests);
            game.ClickWorld(game.map.Center(1));
            yield return Arrive();
            Assert.AreEqual(Stage.Dry, S.plots[1].Stage);
            game.ClickWorld(game.map.Center(1));
            Assert.AreEqual(Stage.Growing, S.plots[1].Stage);
            Click("Inventory");
            double age = S.plots[1].elapsed;
            float clock = (float)S.clock;
            yield return new WaitForSeconds(.4f);
            Assert.AreEqual(age + .4, S.plots[1].elapsed, .15, "Plants follow the real clock behind a window");
            Assert.AreEqual(clock, (float)S.clock, "The day waits");
            Click("Open shop");
            Click("Sell all");
            Assert.AreEqual(46, S.stones);
            Click("Buy 0");
            Assert.AreEqual(42, S.stones);
            Click("Sell seed 0");
            Assert.AreEqual(44, S.stones);
            Assert.AreEqual(1, S.TotalSold);
            Click("Return");
            Click("Pause");
            Click("Logout");
            yield return WaitScene("MainMenu");
            yield return StartGarden();
            Assert.AreEqual(44, S.stones);
            Assert.AreEqual(1, S.TotalSold);
        }

        [UnityTest]
        public IEnumerator KeyboardPlantsWatersHarvestsAndCastsEverySkill()
        {
            yield return StartGarden();
            yield return StandAt(8);
            yield return Press(KeyCode.E);
            Assert.AreEqual(1, S.harvests);
            yield return Press(KeyCode.Alpha2);
            yield return Press(KeyCode.E);
            Assert.AreEqual(1, S.plots[8].kind);
            Assert.AreEqual(Stage.Dry, S.plots[8].Stage);
            yield return Press(KeyCode.E);
            Assert.AreEqual(Stage.Growing, S.plots[8].Stage);

            S.plots[8].elapsed = Herbs.All[1].Seconds;
            yield return Press(KeyCode.Q);
            Assert.AreEqual(1, S.harvests, "Wind is still locked at level 1");
            while (S.level < 5) game.Farm.Hero.Gain(Cultivator.Need(S.level) - S.exp);
            yield return null;
            Assert.IsTrue(Shows("Đột phá"), "A level-up is celebrated");
            Assert.IsTrue(Shows("+12 điểm"), "Four levels give twelve points");
            yield return Press(KeyCode.Q);
            Assert.AreEqual(2, S.harvests);
            S.plots[4].watered = false;
            S.plots[4].elapsed = 0;
            yield return Press(KeyCode.R);
            Assert.AreEqual(Stage.Growing, S.plots[4].Stage);
            yield return Press(KeyCode.Alpha1);
            S.seeds[0] = 20;
            int seeds = S.seeds[0], empty = S.plots.Take(S.OpenPlots).Count(p => p.kind < 0);
            yield return Press(KeyCode.G);
            Assert.AreEqual(Mathf.Max(0, seeds - empty), S.seeds[0]);
            Assert.AreEqual(Mathf.Min(empty, seeds), S.plots.Count(p => p.kind == 0));
            S.health = 100;
            yield return Press(KeyCode.F);
            Assert.That(S.health, Is.InRange(100 + (int)(game.Farm.Hero.MaxHealth * .4f), 104 + (int)(game.Farm.Hero.MaxHealth * .4f)));
            yield return Press(KeyCode.Space);
            Assert.Greater(S.wardCooldown, 0);
            yield return Press(KeyCode.X);
            Assert.AreEqual(Window.ConfirmUproot, game.Panel);
            Click("Confirm");
            Assert.AreEqual(Window.None, game.Panel);
            Assert.AreEqual(-1, S.plots[8].kind);
        }

        [UnityTest]
        public IEnumerator EveryWindowOpensByKeyAndBlocksTheGarden()
        {
            yield return StartGarden(Leveled(30));
            yield return StandAt(8);
            foreach (var (key, panel) in new[]
            {
                (KeyCode.B, Window.Bag), (KeyCode.M, Window.Market), (KeyCode.T, Window.Herbal), (KeyCode.C, Window.Stats),
                (KeyCode.L, Window.Sky), (KeyCode.O, Window.Orders), (KeyCode.H, Window.Guide), (KeyCode.Escape, Window.Pause)
            })
            {
                yield return Press(key);
                Assert.AreEqual(panel, game.Panel);
                yield return Press(KeyCode.RightArrow);
                yield return Press(KeyCode.LeftArrow);
                yield return Press(KeyCode.E);
                Assert.AreEqual(0, S.harvests, "Garden keys must be ignored behind a window");
                yield return Press(KeyCode.Escape);
                Assert.AreEqual(Window.None, game.Panel);
            }
            foreach (Window panel in Enum.GetValues(typeof(Window)))
            {
                game.Show(panel);
                yield return null;
            }
            game.Show(Window.None);

            game.ClickWorld(new Vector2(2.4f, -2.7f));
            Assert.IsTrue(game.player.WalkingTo);
            float x = game.player.Position.x;
            Controls.TestMove = Vector2.right;
            yield return new WaitForSeconds(.35f);
            Controls.TestMove = Vector2.zero;
            Assert.IsFalse(game.player.WalkingTo, "Walking by hand cancels the clicked target");
            Assert.Greater(game.player.Position.x, x + .8f);
        }

        [UnityTest]
        public IEnumerator DialogsReplaceToastsAndReportFailedSaves()
        {
            yield return StartGarden();
            Assert.IsNull(GameObject.Find("Wind"), "Locked skills do not occupy a slot");
            yield return Press(KeyCode.Q);
            Assert.IsTrue(Shows("cấp 2"));
            Assert.IsNotNull(GameObject.Find("Notification"), "A locked skill explains itself in a toast");
            Click("Pause");
            Assert.IsNull(GameObject.Find("Notification"), "A toast must not cover the dialog title");

            string path = session.Store.SavePath(session.Account);
            using (new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            {
                Click("Save");
                Assert.IsTrue(Shows("Chưa lưu được vườn"));
                Click("Logout");
                Assert.IsFalse(session.Loading, "Leaving is blocked until the garden is safe");
                game.Show(Window.Market);
                Click("Buy 0");
                Assert.AreEqual(32, S.stones);
                Assert.IsTrue(Shows("Chưa lưu được vườn"), "The purchase message must not hide the failed save");
            }
            game.Show(Window.None);
            yield return null;
            using (new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            {
                yield return StandAt(8);
                game.ActionAtPlayer();
                for (float until = Time.realtimeSinceStartup + 6; !Shows("Chưa lưu được vườn") && Time.realtimeSinceStartup < until;)
                    yield return null;
                Assert.IsTrue(Shows("Chưa lưu được vườn"), "The save beside the game reports its trouble too");
            }
            S.stock[0] = 0;
            game.Show(Window.Market);
            Click("Buy 0");
            Assert.IsFalse(Shows("Chưa lưu được vườn"));
            Assert.AreEqual(28, session.Store.Load(session.Account, GameSession.Now, out _).stones);
            Assert.IsFalse(Button("Sell all").interactable);
            Assert.Less(Button("Sell all").GetComponent<CanvasGroup>().alpha, .5f);
        }

        [UnityTest]
        public IEnumerator PondStopsThePlayerExceptOnTheLanding()
        {
            yield return StartGarden();
            foreach (var (y, dry) in new[] { (1.6f, true), (-.4f, false) })
            {
                yield return Stand(new Vector2(11.4f, y));
                Controls.TestMove = Vector2.right;
                yield return new WaitForSeconds(.6f);
                Controls.TestMove = Vector2.zero;
                if (dry) Assert.Less(game.player.Position.x, 11.95f, "The bank is solid");
                else Assert.That(game.player.Position.x, Is.InRange(12.9f, 13.45f), "The landing reaches over the water");
            }
        }

        // The valley was laid out by a script, so every place and every plot is walked to once.
        [UnityTest]
        public IEnumerator EveryPlaceAndPlotCanBeReachedOnFoot()
        {
            var state = Leveled(4);
            state.expansions = Beds.Expansions;
            foreach (var plot in state.plots) plot.Plant(-1);
            yield return StartGarden(state);
            Assert.IsNull(GameObject.Find("Land for sale"), "No sign when all the land is open");
            S.threatIn = 60;
            Time.timeScale = 6;
            foreach (var station in game.Stations.Where(p => !p.Beyond))
            {
                game.WalkTo(station.Spot);
                Assert.IsTrue(game.player.WalkingTo, "Way to " + station.Name);
                yield return Arrive();
                Assert.IsTrue(station.Near(game.player.Position), "Arrived at " + station.Name + ", stands at " + game.player.Position);
                Assert.IsNotNull(game.NearStation, station.Name);
            }
            foreach (int i in new[] { 0, 4, 6, 10, 13, 16, 19, 20, 22, 23, 25, 26, 28, 29 })
            {
                game.ClickWorld(game.map.Center(i));
                yield return Arrive();
                Assert.AreEqual(Stage.Dry, S.plots[i].Stage, "Planted plot " + i + ", stands at " + game.player.Position);
                S.seeds[S.selected]++;
            }
            Assert.AreEqual(2, game.Stations.Count(p => p.Beyond), "The altar and the way back are reached through the gate only");
            foreach (Place place in Enum.GetValues(typeof(Place))) Assert.IsTrue(game.Stations.Any(s => s.place == place), place.ToString());
        }

        [UnityTest]
        public IEnumerator AClickBeyondTheFenceLeadsToTheFence()
        {
            yield return StartGarden();
            S.threatIn = 60;
            Time.timeScale = 6;
            // A monster at any entrance can be clicked, and so can the corners of the picture.
            var doors = Enumerable.Range(0, Battle.Doors.GetLength(0)).Select(i => new Vector2(Battle.Doors[i, 0], Battle.Doors[i, 1]));
            foreach (var far in doors.Concat(new[] { new Vector2(-12, 5.3f), new Vector2(13, 5.3f), new Vector2(13, -6), new Vector2(-12, -6) }))
            {
                game.WalkTo(far);
                Assert.IsTrue(game.player.WalkingTo, "A way towards " + far);
                yield return Arrive();
                Assert.Less(Vector2.Distance(game.player.Position, far), 2.6f, "Went towards " + far + ", stands at " + game.player.Position);
            }
        }

        [UnityTest]
        public IEnumerator PlacesDoWhatTheirSignSays()
        {
            yield return StartGarden(Leveled(4));
            foreach (var (place, panel) in new[]
            {
                (Place.Shop, Window.Market), (Place.Orders, Window.Orders), (Place.Sundial, Window.Sky), (Place.Stele, Window.Stats), (Place.Furnace, Window.Furnace)
            })
            {
                yield return Stand(game.Stations.First(s => s.place == place).Spot);
                yield return Press(KeyCode.E);
                Assert.AreEqual(panel, game.Panel, place.ToString());
                game.Show(Window.None);
            }
            yield return Stand(game.Stations.First(s => s.place == Place.Altar).Spot);
            yield return Press(KeyCode.E);
            Assert.AreEqual(Window.None, game.Panel);
            Assert.IsTrue(Shows("tụt 1 cấp, vẫn ở Luyện Khí tầng 2"), "The altar tells what a death costs");
            S.level = 3;
            yield return Press(KeyCode.E);
            Assert.IsTrue(Shows("tụt 1 cấp, về Luyện Khí tầng 1"), "And names the layer below");
            S.level = 4;
            S.health = 50;
            yield return Stand(game.Stations.First(s => s.place == Place.Spring).Spot);
            yield return Press(KeyCode.E);
            Assert.AreEqual(game.Farm.Hero.MaxHealth, S.health);
            Assert.IsFalse(game.Farm.Sky.Night);
            yield return Stand(game.Stations.First(s => s.place == Place.Pavilion).Spot);
            yield return Press(KeyCode.E);
            Assert.IsTrue(game.Farm.Sky.Night);
            yield return Stand(game.Stations.First(s => s.place == Place.Rift).Spot);
            yield return Press(KeyCode.E);
            Assert.AreEqual(1, S.foes.Count);
            Assert.AreEqual(1, game.Battlefield.Bodies.Count);
        }

        [UnityTest]
        public IEnumerator MonsterContactDrainsTheBarAndTheDeadWakeAtTheAltarOneLevelLower()
        {
            yield return StartGarden(Leveled(6));
            S.stones = 100;
            S.harvests = 1;
            S.threatIn = 0;
            yield return null;
            yield return null;
            Assert.AreEqual(1, game.Battlefield.Bodies.Count);
            var body = game.Battlefield.Bodies[0];
            int full = S.health;
            body.GetComponent<Rigidbody2D>().position = game.player.Position;
            for (float until = Time.time + 3; S.health == full && Time.time < until;)
            {
                body.GetComponent<Rigidbody2D>().position = game.player.Position;
                yield return new WaitForFixedUpdate();
            }
            Assert.Less(S.health, full);
            Assert.Greater(S.health, full / 2, "One bump is a small part of the bar");
            S.health = 1;
            S.traits[(int)Trait.Agility] = 0;
            for (float until = Time.time + 9; S.IsPlaying && Time.time < until;)
            {
                S.health = Mathf.Min(S.health, 1);
                body.GetComponent<Rigidbody2D>().position = game.player.Position;
                yield return new WaitForFixedUpdate();
            }
            yield return WaitScene("Result");
            Assert.AreEqual(SeasonResult.Lost, S.result);
            Assert.IsTrue(Shows("Bạn đã ngã xuống"));
            Assert.IsTrue(Shows("Cấp 6") && Shows("Cấp 5"), "From this level to that one");
            Assert.IsTrue(Shows("Tụt 1 cấp, vẫn ở Luyện Khí tầng 3"));
            Assert.IsTrue(Taunts.Victory.Any(Shows), "The winner has something to say");
            Click("Again");
            yield return WaitScene("Garden");
            Assert.AreEqual(5, S.level);
            Assert.AreEqual(6, S.Peak);
            Assert.AreEqual(game.Farm.Hero.MaxHealth, S.health);
            Assert.AreEqual(100, S.stones, "Only the cultivation suffers");
            Assert.AreEqual(0, game.Battlefield.Bodies.Count);
            Assert.AreEqual(Place.Altar, game.NearStation.place, "Awake in front of the altar");
            Assert.IsTrue(Shows("Bạn tỉnh lại ở Tế Đàn"));
            Assert.IsFalse(session.Revived, "The light shines once");
        }

        [UnityTest]
        public IEnumerator SwordBeatsAMonsterAndPaysForIt()
        {
            var state = Leveled(3);
            var rules = new Farm(state);
            rules.Battle.Spawn(-2, -2.6f, FoeRank.Common);
            yield return StartGarden(state);
            Assert.AreEqual(1, game.Battlefield.Bodies.Count, "Monsters come back with the save");
            Assert.IsTrue(game.Battlefield.InReach);
            var foe = S.foes[0];
            int stones = S.stones, score = S.score, exp = S.exp;
            for (float until = Time.time + 25; S.HasFoes && Time.time < until;)
            {
                S.health = 400;
                if (S.wardCooldown <= 0 && game.Battlefield.InReach) Click("Ward");
                yield return null;
            }
            Assert.IsFalse(S.HasFoes);
            Assert.AreEqual(1, S.repelled);
            Assert.AreEqual(stones + foe.Stones, S.stones);
            Assert.GreaterOrEqual(S.score, score + foe.Points);
            Assert.IsTrue(S.exp > exp || S.level > 3);
            yield return new WaitForSeconds(.7f);
            Assert.AreEqual(0, game.Battlefield.Bodies.Count(b => b), "The body fades away");
        }

        [UnityTest]
        public IEnumerator AttributesAreRaisedInTheTableAndSaved()
        {
            yield return StartGarden(Leveled(5));
            Click("Attributes");
            Assert.AreEqual(Window.Stats, game.Panel);
            int attack = game.Farm.Hero.Attack, health = game.Farm.Hero.MaxHealth;
            Click("Raise 1");
            Click("Raise five 0");
            Assert.AreEqual(attack + 5, game.Farm.Hero.Attack);
            Assert.AreEqual(health + 5 * 24, game.Farm.Hero.MaxHealth);
            Assert.AreEqual(12 - 6, S.traitPoints);
            var saved = session.Store.Load(session.Account, GameSession.Now, out _);
            Assert.AreEqual(1, saved.traits[1]);
            Assert.AreEqual(5, saved.traits[0]);
            Click("Raise five 5");
            Click("Raise 5");
            Assert.IsFalse(Button("Raise 0").interactable, "No points are left");
        }

        [UnityTest]
        public IEnumerator BookShowsAll227HerbsWithTheirPictures()
        {
            var seen = Enumerable.Range(0, Herbs.Count).Select(Art.Crop).Distinct().Count();
            Assert.AreEqual(Herbs.Count, seen, "Every herb has its own picture");
            for (int i = 0; i < Herbs.Count; i++) Assert.IsNotNull(Art.Seedling(i).texture);
            for (int i = 0; i < Breed.All.Length; i++) Assert.IsNotNull(Art.Monster(i).texture);
            yield return StartGarden(Leveled(20));
            Click("More");
            Click("Herbal");
            int cells = 0;
            for (int page = 0; page < 6; page++)
            {
                yield return null;
                cells += UnityEngine.Object.FindObjectsByType<Button>(FindObjectsSortMode.None).Count(b => b.name.StartsWith("Herb "));
                if (page < 5) Click("Page next");
            }
            Assert.AreEqual(Herbs.Count, cells);
            Assert.IsTrue(Shows("Cấp " + Cultivator.MaxLevel));
            Click("Herb 202");
            Assert.IsTrue(Shows("Mở khi đạt cấp 201"));
        }

        [UnityTest]
        public IEnumerator SeasonsWeatherAndNightRunWithoutErrors()
        {
            yield return StartGarden(Leveled(12));
            Time.timeScale = 3;
            for (int day = 0; day < Almanac.YearDays; day += 2)
                foreach (float part in new[] { .3f, .8f })
                {
                    S.clock = (day + part) * Almanac.DaySeconds;
                    for (int i = 0; i < 2; i++)
                    {
                        S.weather = (day + i + (part > .5f ? 4 : 0)) % 8;
                        S.weatherLeft = 60;
                        yield return new WaitForSeconds(.8f);
                    }
                }
            S.weather = (int)Weather.Storm;
            S.weatherLeft = 200;
            yield return new WaitForSeconds(14);
            Assert.IsTrue(S.Valid());
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator WinOffersTheNextOrderOrFreePlay()
        {
            var state = FarmState.NewGame();
            state.stock[0] = state.stock[1] = state.stock[2] = 4;
            yield return StartGarden(state);
            Click("Shop");
            Click("Sell all");
            Click("Shelf 2");
            Click("Expand");
            yield return WaitScene("Result");
            Assert.AreEqual(SeasonResult.Won, S.result);
            Click("Again");
            yield return WaitScene("Garden");
            Assert.AreEqual(SeasonResult.FreePlay, S.result);
            Assert.AreEqual(12, S.TotalSold);
            Assert.AreEqual(1, S.expansions);
            Click("More");
            Click("Objectives");
            Click("Next order");
            Assert.AreEqual(2, S.order);
            Assert.AreEqual(SeasonResult.Growing, S.result);
            Assert.IsTrue(Shows("Đơn hàng thứ 2"));
        }
    }
}
#endif
