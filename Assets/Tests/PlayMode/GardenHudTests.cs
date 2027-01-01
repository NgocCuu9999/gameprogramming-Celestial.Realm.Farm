#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CelestialFarm.Tests
{
    public sealed partial class GardenPlayTests
    {
        static Vector2 CenterOf(RectTransform rect) => rect.TransformPoint(rect.rect.center);

        static GameObject HitAt(Vector2 point)
        {
            var events = EventSystem.current;
            var hits = new List<RaycastResult>();
            events.RaycastAll(new PointerEventData(events) { position = point }, hits);
            return hits.Count > 0 ? hits[0].gameObject : null;
        }

        // A sentence that needs more lines than its label has runs over its neighbours. One that shrinks to fit loses its end.
        static void Spills(string place, List<string> found)
        {
            Canvas.ForceUpdateCanvases();
            foreach (var text in Object.FindObjectsByType<Text>(FindObjectsSortMode.None))
            {
                if (text.text.Length == 0 || text.horizontalOverflow == HorizontalWrapMode.Overflow) continue;
                Vector2 box = text.rectTransform.rect.size;
                bool spills;
                if (text.resizeTextForBestFit)
                {
                    var generator = new TextGenerator();
                    generator.Populate(text.text, text.GetGenerationSettings(box));
                    spills = generator.characterCountVisible < text.text.Length;
                }
                else spills = text.preferredHeight > box.y + 2;
                if (spills) found.Add(place + "  " + box.x + " x " + box.y + "  " + text.text);
            }
        }

        [UnityTest]
        public IEnumerator EverySentenceOfEveryWindowFitsItsPlace([Values(1, 20, 64, 199, 201)] int level)
        {
            var state = level == 1 ? FarmState.NewGame() : Hunted(level, level == 199 ? RaidPhase.Fury : RaidPhase.None);
            if (level > 1)
            {
                var j = state.journey;
                state.stones = 123456789;
                state.pills = 120;
                state.score = state.best = 2000000000;
                j.crystals = 12345;
                j.cores = j.ore = j.incense = j.nectar = j.changes = 250;
                for (int i = 0; i < state.seeds.Length; i++) state.seeds[i] = 99;
                for (int i = 0; i < state.stock.Length; i++) state.stock[i] = 99;
                for (int i = 0; i < j.gatePills.Length; i++) j.gatePills[i] = 99;
                if (Cultivator.Complete(level)) state.exp = Cultivator.Need(level);
            }
            yield return StartGarden(state);
            var found = new List<string>();
            for (var window = Window.Bag; window < Window.Journal; window++)
            {
                game.Show(window);
                yield return null;
                Spills(window.ToString(), found);
            }
            for (int shelf = 1; shelf < 4; shelf++)
            {
                game.Show(Window.Market);
                Click("Shelf " + shelf);
                yield return null;
                Spills("Shelf " + shelf, found);
            }
            for (var tab = JourneyTab.Story; tab <= JourneyTab.Sect; tab++)
            {
                game.Journal(tab);
                yield return null;
                Spills(tab.ToString(), found);
            }
            game.Show(Window.None);
            for (int i = 0; i < ResidentDialog.Names.Length; i++)
            {
                game.Talk(i);
                yield return null;
                Spills("Talk " + i, found);
                game.Show(Window.None);
            }
            Assert.IsEmpty(found, string.Join("\n", found));
        }

        [UnityTest]
        public IEnumerator CompactGardenOnlyShowsToolsThatCanBeUsed()
        {
            Controls.TestPointer = new Vector2(-200, -200);
            yield return StartGarden();
            foreach (string name in new[] { "Seed 1", "Seed 2", "Seed 3", "Act", "Pill", "Ward", "Inventory", "Shop", "More", "Hide interface" })
                Assert.IsNotNull(Button(name), name);
            foreach (string name in new[] { "Seed 4", "Seed 5", "Wind", "Rain", "Sow", "Spells", "Powers", "Garden menu", "Minimap", "Plant in focus" })
                Assert.IsNull(GameObject.Find(name), name);
            Click("More");
            Assert.AreEqual(Window.None, game.Panel);
            var menu = GameObject.Find("Garden menu").GetComponent<RectTransform>();
            yield return null;
            Controls.TestPointer = CenterOf((RectTransform)Button("Herbal").transform);
            yield return Press(KeyCode.Mouse0);
            Assert.IsTrue(menu.gameObject.activeInHierarchy, "Mouse-down on a menu item never reaches the garden");
            Assert.IsFalse(game.player.WalkingTo);
            Controls.TestPointer = new Vector2(-200, -200);
            foreach (var (button, panel) in new[] {
                ("Herbal", Window.Herbal), ("Objectives", Window.Orders), ("Stats", Window.Stats), ("Help", Window.Guide),
                ("Sky details", Window.Sky), ("Meet fox", Window.Conversation), ("Journal", Window.Journal),
                ("Realm", Window.Journal), ("Events", Window.Journal), ("Formations", Window.Journal),
                ("Alchemy", Window.Journal), ("Pets", Window.Journal) })
            {
                // Raycasts use the depth calculated in the first rendered frame after the drawer opens.
                yield return null;
                Assert.IsTrue(menu.gameObject.activeInHierarchy);
                var target = Button(button);
                Assert.AreEqual(target.gameObject, HitAt(CenterOf((RectTransform)target.transform)), button);
                Click(button);
                Assert.AreEqual(panel, game.Panel, button);
                Assert.IsFalse(menu.gameObject.activeInHierarchy);
                yield return Press(KeyCode.Escape);
                yield return Press(KeyCode.Tab);
            }
            Click("Show map");
            Assert.IsNotNull(GameObject.Find("Minimap"));
            Assert.IsFalse(menu.gameObject.activeInHierarchy);
            yield return Press(KeyCode.F2);
            Assert.IsNull(GameObject.Find("Minimap"));
            yield return Press(KeyCode.Tab);
            yield return Press(KeyCode.Escape);
            Assert.IsFalse(menu.gameObject.activeInHierarchy);
            Assert.AreEqual(Window.None, game.Panel, "Esc dismisses the drawer before pause");
            while (S.level < 5) game.Farm.Hero.Gain(Cultivator.Need(S.level) - S.exp);
            game.GetComponent<GardenHud>().Refresh();
            foreach (string name in new[] { "Wind", "Rain", "Sow" }) Assert.IsNotNull(Button(name));
        }

        [UnityTest]
        public IEnumerator InspectOnePlotAtATimeByPointerOrProximity()
        {
            Controls.TestPointer = new Vector2(-200, -200);
            yield return StartGarden();
            Assert.IsNull(GameObject.Find("Growth"));
            Assert.IsNotNull(GameObject.Find("Crop state 4"), "Water needed");
            Assert.IsNotNull(GameObject.Find("Crop state 8"), "Ready to pick");
            Controls.TestPointer = Camera.main.WorldToScreenPoint(game.map.Center(5));
            yield return new WaitForSeconds(.18f);
            Assert.AreEqual(5, game.Hovered);
            Assert.IsTrue(Shows(Herbs.All[S.plots[5].kind].Name) && Shows("Còn "));
            Assert.IsNotNull(GameObject.Find("Growth"));
            Controls.TestPointer = Camera.main.WorldToScreenPoint(game.map.Center(4));
            yield return new WaitForSeconds(.18f);
            Assert.IsTrue(Shows("Cần tưới nước"));
            Assert.IsNull(GameObject.Find("Growth"));
            Controls.TestPointer = new Vector2(-200, -200);
            yield return StandAt(5);
            Assert.IsNotNull(GameObject.Find("Growth"));
            yield return StandAt(8);
            Click("More");
            Controls.TestPointer = Camera.main.WorldToScreenPoint(game.map.Center(8));
            yield return Press(KeyCode.Mouse0);
            Assert.IsNull(GameObject.Find("Garden menu"));
            Assert.AreEqual(Stage.Ripe, S.plots[8].Stage, "Dismissal never harvests");
            yield return Press(KeyCode.Mouse0);
            Assert.AreEqual(Stage.Empty, S.plots[8].Stage, "Next click harvests normally");
        }

        [UnityTest]
        public IEnumerator ManualViewHidesTheWholeCanvasAndCanWalkAndWakeWithoutClickThrough()
        {
            yield return StartGarden();
            var hud = game.GetComponent<GardenHud>();
            var canvas = GameObject.Find("Garden HUD").GetComponent<CanvasGroup>();
            var bag = CenterOf((RectTransform)Button("Inventory").transform);
            Assert.AreEqual(Button("Inventory").gameObject, HitAt(bag));
            Click("More");
            Click("Hide interface");
            Assert.IsTrue(hud.Hidden);
            Assert.IsFalse(canvas.blocksRaycasts);
            Assert.IsNull(HitAt(bag));
            double age = S.plots[5].elapsed;
            float start = game.player.Position.x;
            Controls.TestPointer = new Vector2(111, 111);
            Controls.TestMove = Vector2.right;
            yield return Press(KeyCode.D);
            yield return new WaitForSeconds(.35f);
            Controls.TestMove = Vector2.zero;
            Assert.Greater(game.player.Position.x, start + .4f);
            Assert.Greater(S.plots[5].elapsed, age);
            Assert.IsTrue(hud.Hidden);
            Assert.AreEqual(0, canvas.alpha);
            Assert.IsFalse(canvas.gameObject.activeSelf, "No labels, damage numbers, popups or menu");
            hud.Toast("Hidden notice");
            yield return StandAt(8);
            Controls.TestPointer = Camera.main.WorldToScreenPoint(game.map.Center(8));
            yield return Press(KeyCode.Mouse0);
            yield return new WaitForSeconds(.3f);
            Assert.IsFalse(hud.Hidden);
            Assert.AreEqual(1, canvas.alpha);
            Assert.IsTrue(canvas.blocksRaycasts);
            Assert.AreEqual(Stage.Ripe, S.plots[8].Stage);
            Assert.IsFalse(Shows("Hidden notice"));
            Assert.IsNull(GameObject.Find("Garden menu"));
            Assert.AreEqual(Button("Inventory").gameObject, HitAt(bag));
            yield return Press(KeyCode.F9);
            Assert.IsTrue(hud.Hidden);
            yield return Press(KeyCode.Escape);
            Assert.IsFalse(hud.Hidden);
            Assert.AreEqual(Window.None, game.Panel);
            yield return Press(KeyCode.F9);
            yield return Press(KeyCode.B);
            Assert.AreEqual(Window.Bag, game.Panel);
            Assert.IsFalse(hud.Hidden);
            yield return Press(KeyCode.F9);
            Assert.IsNotNull(GameObject.Find("Open shop"), "F9 cannot hide a modal");
        }

        [UnityTest]
        public IEnumerator AutoHideUsesSixtyIdleSecondsAndResetsOnInputAndDialogs()
        {
            const string pref = "hideIdleHud";
            int saved = PlayerPrefs.GetInt(pref, -1);
            try
            {
                PlayerPrefs.SetInt(pref, 1);
                Controls.TestPointer = new Vector2(200, 200);
                yield return StartGarden();
                var hud = game.GetComponent<GardenHud>();
                Assert.IsTrue(hud.AutoHide);
                // Feed the same elapsed-time input as the controller, without adding minutes to the suite.
                game.Show(Window.None);
                hud.HandleInput(59.99f);
                Assert.IsFalse(hud.Hidden);
                Controls.TestPointer = new Vector2(300, 200);
                hud.HandleInput(.25f);
                Assert.IsFalse(hud.Hidden);
                hud.HandleInput(59);
                Controls.TestMove = Vector2.up;
                hud.HandleInput(2);
                Controls.TestMove = Vector2.zero;
                Assert.IsFalse(hud.Hidden);
                hud.HandleInput(60);
                Assert.IsTrue(hud.Hidden);
                Controls.TestPointer = new Vector2(301, 200);
                hud.HandleInput(.01f);
                Assert.IsFalse(hud.Hidden, "Mouse movement wakes an idle garden");
                hud.HandleInput(60);
                yield return Press(KeyCode.Tab);
                Assert.IsNotNull(GameObject.Find("Garden menu"));
                Click("Pause");
                hud.HandleInput(90);
                Assert.IsFalse(hud.Hidden);
                Click("Auto hide");
                Assert.IsFalse(hud.AutoHide);
                Click("Resume");
                hud.HandleInput(120);
                Assert.IsFalse(hud.Hidden);
                yield return Press(KeyCode.F9);
                Assert.IsTrue(hud.Hidden, "The manual switch is independent");
                game.Show(Window.Pause);
                Assert.IsFalse(hud.Hidden);
                Click("Auto hide");
                Click("Resume");
                hud.HandleInput(59);
                Assert.IsFalse(hud.Hidden, "Reading a dialog does not count");
                hud.HandleInput(1);
                Assert.IsTrue(hud.Hidden);
            }
            finally
            {
                if (saved < 0) PlayerPrefs.DeleteKey(pref);
                else PlayerPrefs.SetInt(pref, saved);
                PlayerPrefs.Save();
            }
        }
    }
}
#endif
