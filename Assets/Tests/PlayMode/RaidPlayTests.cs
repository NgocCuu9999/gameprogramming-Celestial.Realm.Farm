#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CelestialFarm.Tests
{
    // The great demons, their ruins, the medicine shelf and the altar as the player sees them.
    public sealed partial class GardenPlayTests
    {
        static FarmState Hunted(int level, RaidPhase phase = RaidPhase.None)
        {
            var state = Leveled(level);
            state.harvests = 1;
            state.expansions = 1;
            state.journey.eventIn = 900;
            for (int i = 0; i < state.OpenPlots; i++) state.plots[i].Plant(0, true, 1);
            if (phase == RaidPhase.None) return state;
            state.journey.raidIn = 0;
            var rules = new Farm(state);
            for (int i = 0; i < 400 && state.journey.raid != phase; i++) rules.Tick(.5f);
            Assert.AreEqual(phase, state.journey.raid);
            state.threatIn = 60;
            return state;
        }

        IEnumerator Until(RaidPhase phase)
        {
            S.journey.raidLeft = Mathf.Min(S.journey.raidLeft, .01f);
            for (float end = Time.realtimeSinceStartup + 5; S.journey.raid != phase && Time.realtimeSinceStartup < end;) yield return null;
            Assert.AreEqual(phase, S.journey.raid);
            yield return new WaitForSeconds(.25f);
        }

        Station Stove => game.Stations.First(s => s.place == Place.Furnace);

        [UnityTest]
        public IEnumerator GreatDemonsWarnBreakTheGardenAndLeaveLaughing()
        {
            var state = Hunted(30);
            state.plots[11].Plant(-1);
            state.plots[11].broken = true;
            yield return StartGarden(state);
            yield return Stand(new Vector2(6, -2.6f));
            S.journey.raidIn = 0;
            yield return Until(RaidPhase.Warning);
            Assert.IsTrue(Shows("Đại yêu sắp tới!"));
            Assert.AreEqual(0, game.Battlefield.Bodies.Count);
            yield return Until(RaidPhase.Assault);
            int count = S.foes.Count;
            Assert.That(count, Is.InRange(4, 5));
            Assert.AreEqual(count, game.Battlefield.Bodies.Count);
            Assert.IsTrue(Shows("Đại yêu tấn công  ·  Còn " + count + " con"));
            Assert.IsFalse(Stove.Broken);
            foreach (var foe in S.foes) foe.health /= 2;
            yield return Until(RaidPhase.Fury);
            Assert.IsTrue(S.foes.All(foe => foe.fury && foe.health > foe.MaxHealth * .85f));
            Assert.IsTrue(Shows("Đại yêu cuồng nộ"));
            Assert.IsTrue(Stove.Broken);
            Assert.IsTrue(Shows("Đại yêu đã phá " + (S.plots.Count(p => p.broken) - 1) + " ô đất và lò đan"), "The old damage is not counted again");
            Assert.AreEqual("LoDanVo", Stove.GetComponent<SpriteRenderer>().sprite.texture.name);
            int plot = System.Array.FindIndex(S.plots, p => p.broken);
            Assert.GreaterOrEqual(plot, 0);
            Assert.IsTrue(GameObject.Find("Ruined soil " + plot).GetComponent<SpriteRenderer>().enabled);
            Assert.IsTrue(Taunts.Furnace.Concat(Taunts.Field).Any(Shows), "They mock the gardener");
            yield return Until(RaidPhase.None);
            Assert.IsFalse(S.HasFoes);
            Assert.AreEqual(count, game.Battlefield.Bodies.Count(b => b), "They stay for their last words");
            Assert.IsTrue(Shows(Taunts.Parting[0]), "The best line comes first");
            int health = S.health;
            Time.timeScale = 4;
            yield return new WaitForSeconds(6.3f);
            Assert.GreaterOrEqual(S.health, health, "Whoever leaves hurts nobody");
            Assert.AreEqual(0, game.Battlefield.Bodies.Count(b => b));
            Assert.IsNull(GameObject.Find("Speech"));
            Assert.AreEqual(0, S.journey.crystals);
            var saved = session.Store.Load(session.Account, GameSession.Now, out _);
            Assert.IsTrue(saved.journey.furnaceDown && saved.plots[plot].broken);
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator BeatingTheDemonsInTimePaysCrystals()
        {
            yield return StartGarden(Hunted(30, RaidPhase.Assault));
            Assert.AreEqual(S.foes.Count, game.Battlefield.Bodies.Count, "They come back with the save");
            int expected = S.foes.Sum(Raid.Crystals) + Raid.CleanBonus;
            foreach (var foe in S.foes) foe.health = 1;
            var bodies = game.Battlefield.Bodies.ToArray();
            for (float end = Time.time + 20; S.HasFoes && Time.time < end;)
            {
                S.health = game.Farm.Hero.MaxHealth;
                foreach (var body in bodies.Where(b => b)) body.GetComponent<Rigidbody2D>().position = game.player.Position + Vector2.right;
                if (S.wardCooldown <= 0) Click("Ward");
                yield return null;
            }
            Assert.AreEqual(RaidPhase.None, S.journey.raid);
            Assert.AreEqual(expected, S.journey.crystals);
            Assert.AreEqual(1, S.journey.raidWins);
            yield return new WaitForSeconds(.25f);
            Assert.AreEqual(0, Raid.Bill(S), "Nothing is broken");
            Assert.AreEqual(expected.ToString(), GameObject.Find("Spirit crystals").GetComponentInChildren<UnityEngine.UI.Text>().text);
        }

        [UnityTest]
        public IEnumerator RuinsAreRepairedWithTheKeyAndTheFurnaceOnTheSpot()
        {
            var state = Hunted(20);
            state.plots[8].Plant(-1);
            state.plots[8].broken = state.journey.furnaceDown = true;
            state.stones = 0;
            yield return StartGarden(state);
            Calm();
            Assert.IsTrue(Stove.Broken, "The ruin is there from the start");
            yield return StandAt(8);
            yield return new WaitForSeconds(.25f);
            Assert.IsTrue(Shows("Sửa đất"), "The button says what it does here");
            yield return Press(KeyCode.E);
            Assert.AreEqual(Stage.Ruined, S.plots[8].Stage);
            Assert.IsTrue(Shows("Ô đất này đã vỡ"));
            S.stones = Raid.Bill(S);
            yield return Press(KeyCode.E);
            Assert.AreEqual(Stage.Empty, S.plots[8].Stage);
            Assert.IsFalse(GameObject.Find("Ruined soil 8").GetComponent<SpriteRenderer>().enabled);
            yield return Press(KeyCode.E);
            Assert.AreEqual(Stage.Dry, S.plots[8].Stage, "Planted again at once");
            yield return Stand(Stove.Spot);
            yield return Press(KeyCode.E);
            Assert.AreEqual(Window.Furnace, game.Panel);
            Assert.IsFalse(Button("Brew 0").interactable);
            Click("Rebuild furnace");
            Assert.IsFalse(S.journey.furnaceDown || Stove.Broken);
            Assert.AreEqual(0, S.stones);
            Assert.IsNotNull(Button("Advanced furnace"));
            Assert.AreEqual("LoLuyenDan", Stove.GetComponent<SpriteRenderer>().sprite.texture.name);
        }

        [UnityTest]
        public IEnumerator MedicineIsSoldForStonesAndForCrystals()
        {
            var state = Leveled(40);
            state.exp = Cultivator.Need(40);
            yield return StartGarden(state);
            Calm();
            yield return Press(KeyCode.Y);
            Assert.IsTrue(Shows("Kim Đan") || Shows("Trúc Cơ viên mãn"));
            for (int i = 1; i <= Cultivator.Layers; i++) Assert.IsTrue(Shows(i.ToString()));
            Assert.IsTrue(Shows("Viên mãn"));
            Assert.IsFalse(Button("Begin trial").interactable, "No pill yet");
            Click("Buy gate pill");
            Assert.AreEqual(Window.Market, game.Panel);
            Assert.IsTrue(Shows("Kết Kim Đan"));
            for (int i = 0; i < Pharmacy.Count; i++) Assert.IsFalse(Button("Trade medicine " + i).interactable, "No crystals " + i);
            var shelf = Enumerable.Range(0, Pharmacy.Count).Select(i => GameObject.Find("Medicine " + i).transform.GetChild(1).GetComponent<Image>().sprite).ToArray();
            CollectionAssert.AllItemsAreUnique(shelf);
            game.Journal(JourneyTab.Alchemy);
            yield return null;
            var recipes = GameObject.Find("Page content").GetComponentsInChildren<Image>().Where(p => p.rectTransform.sizeDelta.x == 70).Select(p => p.sprite).ToArray();
            var made = System.Enum.GetValues(typeof(Formula)).Cast<Formula>().Select(r => shelf[(int)Pharmacy.Made(r)]).ToArray();
            CollectionAssert.AreEqual(made, recipes, "The furnace and the counter show the same picture of a medicine");
            S.stones = game.Farm.Pharmacy.Stones(Medicine.Gate);
            S.journey.crystals = game.Farm.Pharmacy.Crystals(Medicine.Might) + game.Farm.Pharmacy.Crystals(Medicine.Healing);
            game.ShowMedicine();
            Click("Buy medicine 0");
            Assert.AreEqual(1, S.journey.gatePills[1]);
            Assert.AreEqual(0, S.stones);
            Assert.IsFalse(Button("Buy medicine 0").interactable);
            int pills = S.pills;
            Click("Trade medicine 1");
            Assert.AreEqual(pills + Furnace.PillsPerBatch, S.pills);
            Click("Trade medicine 3");
            Assert.Greater(S.buffs[(int)Brew.Might], 0);
            Assert.AreEqual(0, S.journey.crystals);
            var saved = session.Store.Load(session.Account, GameSession.Now, out _);
            Assert.AreEqual(1, saved.journey.gatePills[1]);
            yield return Press(KeyCode.Escape);
            yield return Press(KeyCode.Y);
            Click("Begin trial");
            yield return Arrive();
            yield return Crossed(true);
            Assert.AreEqual(1, S.journey.gatePills[1], "Walking through the gate costs nothing");
            yield return Press(KeyCode.Y);
            Click("Begin trial");
            yield return Arrive();
            Assert.IsTrue(S.journey.Trial);
            Assert.AreEqual(0, S.journey.gatePills[1]);
        }

        [UnityTest]
        public IEnumerator ADemonSendsTheHeroToTheAltarAndTheRaidIsOver()
        {
            var state = Hunted(50, RaidPhase.Fury);
            state.plots[0].Plant(-1);
            yield return StartGarden(state);
            int ruins = Raid.Bill(S);
            Assert.Greater(ruins, 0);
            var body = game.Battlefield.Bodies[0];
            string killer = body.Foe.Name;
            for (float end = Time.time + 9; S.IsPlaying && Time.time < end;)
            {
                S.health = Mathf.Min(S.health, 1);
                body.GetComponent<Rigidbody2D>().position = game.player.Position;
                yield return new WaitForFixedUpdate();
            }
            yield return WaitScene("Result");
            Assert.IsTrue(Shows(killer), "The one who did it is named");
            Assert.IsTrue(Taunts.Victory.Any(Shows));
            Assert.IsTrue(Shows(Cultivator.Title(50)) && Shows(Cultivator.Title(47)) && Shows("Tụt 3 cấp, còn cấp 47"));
            Click("Again");
            yield return WaitScene("Garden");
            Assert.AreEqual(47, S.level);
            Assert.AreEqual(RaidPhase.None, S.journey.raid);
            Assert.AreEqual(0, game.Battlefield.Bodies.Count);
            Assert.Less(Vector2.Distance(game.player.Position, new Vector2(FarmState.AltarX, FarmState.AltarY)), .2f);
            Assert.IsTrue(Stove.Broken, "What was broken stays broken");
            var saved = session.Store.Load(session.Account, GameSession.Now, out _);
            Assert.AreEqual(47, saved.level);
            Assert.AreEqual(50, saved.peak);
        }

        [UnityTest]
        public IEnumerator NobodyComesWhileTheInterfaceIsHidden()
        {
            yield return StartGarden(Hunted(12));
            var hud = game.GetComponent<GardenHud>();
            yield return Press(KeyCode.F9);
            Assert.IsTrue(hud.Hidden && hud.Calm);
            S.threatIn = S.journey.raidIn = .05f;
            yield return new WaitForSeconds(.5f);
            Assert.IsFalse(S.HasFoes);
            Assert.AreEqual(RaidPhase.None, S.journey.raid);
            yield return Press(KeyCode.F9);
            Assert.IsFalse(hud.Calm);
            for (float end = Time.time + 2; S.journey.raid == RaidPhase.None && Time.time < end;) yield return null;
            Assert.AreEqual(RaidPhase.Warning, S.journey.raid);
            Assert.IsFalse(S.HasFoes, "The demons have the garden to themselves");
        }

        [UnityTest]
        public IEnumerator RaidPanelsAndSpeechStayInsideAnyWindow()
        {
            var state = Hunted(199, RaidPhase.Fury);
            state.stones = 123456789;
            state.score = state.best = 2000000000;
            state.journey.crystals = 12345;
            yield return StartGarden(state);
            var canvas = (RectTransform)GameObject.Find("Garden HUD").transform;
            string[] panels =
            {
                "Top left corner/Player", "Top edge/Warning", "Top right corner/Sky", "Top right corner/Currency", "Top right corner/Pause",
                "Top right corner/Hide interface", "Bottom left corner/Seeds", "Bottom edge/Actions", "Bottom right corner/Shortcuts"
            };
            var bodies = game.Battlefield.Bodies.ToArray();
            Vector2[] places = { new Vector2(-12, -6), new Vector2(13, 5), new Vector2(0, 5.5f) };
            foreach (var size in Shapes)
            {
                S.health = game.Farm.Hero.MaxHealth;
                S.journey.raidLeft = 50;
                S.grace = 1.2f;
                yield return Reshape(size);
                for (int i = 0; i < places.Length; i++)
                {
                    bodies[i].GetComponent<Rigidbody2D>().position = places[i];
                    bodies[i].transform.position = places[i];
                    game.Speak(bodies[i], Taunts.Parting.OrderByDescending(line => line.Length).ElementAt(i), 0, .5f);
                }
                yield return null;
                yield return null;
                Vector2 window = canvas.rect.size;
                var at = panels.Select(p => Placed(canvas, p)).ToArray();
                for (int i = 0; i < at.Length; i++)
                {
                    Inside(at[i], window, panels[i] + " at " + size);
                    for (int k = 0; k < i; k++) Assert.IsFalse(at[i].Overlaps(at[k]), panels[i] + " covers " + panels[k] + " at " + size);
                }
                var layer = Object.FindFirstObjectByType<WorldLabels>().Layer;
                var bubbles = Enumerable.Range(0, layer.childCount).Select(i => (RectTransform)layer.GetChild(i)).Where(t => t.name == "Speech" && t.gameObject.activeSelf).ToArray();
                Assert.AreEqual(3, bubbles.Length);
                foreach (var bubble in bubbles)
                {
                    var corners = new Vector3[4];
                    bubble.GetWorldCorners(corners);
                    Vector2 low = (Vector2)canvas.InverseTransformPoint(corners[0]) - canvas.rect.min, high = (Vector2)canvas.InverseTransformPoint(corners[2]) - canvas.rect.min;
                    Inside(Rect.MinMaxRect(low.x, low.y, high.x, high.y), window, "Speech at " + size);
                }
                foreach (var label in new[] { "Top edge/Warning", "Top right corner/Currency", "Top left corner/Player" }.Select(p => canvas.Find(p)))
                    foreach (var text in label.GetComponentsInChildren<UnityEngine.UI.Text>())
                    {
                        float smallest = text.resizeTextForBestFit ? (float)text.resizeTextMinSize / text.fontSize : 1;
                        Assert.LessOrEqual(Ui.Length(text, text.text) * smallest, text.rectTransform.rect.width + .5f, label.name + ": " + text.text + " at " + size);
                    }
                yield return new WaitForSeconds(.55f);
            }
        }
    }
}
#endif
