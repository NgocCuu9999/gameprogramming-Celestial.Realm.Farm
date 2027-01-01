#if UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CelestialFarm.Tests
{
    public sealed partial class GardenPlayTests
    {
        [UnityTest]
        public IEnumerator DemosRemainSeparateFromGuestEvenAfterReset()
        {
            var saved = Leveled(9);
            session.Store.Save(LocalStore.Guest, saved, GameSession.Now);
            string path = session.Store.SavePath(LocalStore.Guest);
            var original = File.ReadAllBytes(path);
            foreach (int level in new[] { 20, 61, 201 })
            {
                Click("Practice");
                Click("Sample " + level);
                yield return WaitScene("Garden");
                Assert.IsTrue(session.Practice && game.Practice && S.Valid());
                Assert.AreEqual(level, S.level);
                Assert.IsNull(session.Account);
                S.stones = 1;
                Click("Pause");
                Click("Save");
                Click("Start over");
                Click("Confirm");
                yield return WaitScene("Garden");
                Assert.AreEqual(level, S.level);
                Assert.AreEqual(35000, S.stones);
                Click("Pause");
                Click("Logout");
                yield return WaitScene("MainMenu");
                CollectionAssert.AreEqual(original, File.ReadAllBytes(path));
            }
            yield return StartGarden();
            Assert.AreEqual(9, S.level);
            Assert.IsFalse(session.Practice);
        }

        [UnityTest]
        public IEnumerator AllJournalTabsAndKeyboardShortcutsAreUsable()
        {
            yield return StartGarden();
            yield return Press(KeyCode.J);
            Assert.AreEqual(Window.Journal, game.Panel);
            for (int i = 0; i < 10; i++)
            {
                Click("Tab " + i);
                yield return null;
                Assert.IsNotNull(GameObject.Find("Page content"));
                Assert.AreEqual(Window.Journal, game.Panel);
                Assert.IsTrue(Button("Tab " + i).interactable);
            }
            Assert.IsFalse(Button("Found sect").interactable);
            foreach (var (key, control) in new[] { (KeyCode.Z, "Inscribe"), (KeyCode.N, "Feed 0"), (KeyCode.I, "Invite"),
                (KeyCode.Y, "Make gate pill"), (KeyCode.U, "Manual batch") })
            {
                yield return Press(key);
                Assert.IsNotNull(Button(control));
            }
            yield return Press(KeyCode.J);
            Assert.AreEqual(Window.None, game.Panel);
            Assert.IsTrue(S.Valid());
        }

        [UnityTest]
        public IEnumerator ManualAlchemyFreezesThreatsAndCanBeCancelledOrSealed()
        {
            var s = PracticeGarden.Create(20);
            yield return StartGarden(s);
            yield return Press(KeyCode.U);
            Click("Catalyst");
            Click("Ingredient 203");
            Click("Manual batch");
            int stock = S.stock.Sum();
            double before = S.clock;
            Assert.IsTrue(game.Farm.Alchemy.Running);
            Assert.IsFalse(Button("Tab 0").interactable);
            yield return Press(KeyCode.I);
            Assert.IsTrue(game.Farm.Alchemy.Running);
            yield return Press(KeyCode.Escape);
            Assert.IsFalse(game.Farm.Alchemy.Running);
            Assert.AreEqual(stock, S.stock.Sum());
            yield return Press(KeyCode.U);
            Controls.FireAssist = true;
            Click("Formula 0");
            Click("Manual batch");
            before = S.clock;
            Time.timeScale = 3;
            float until = Time.time + 12;
            while (game.Farm.Alchemy.Running && Time.time < until) yield return null;
            Assert.AreEqual(Batch.Perfect, game.Farm.Alchemy.Result);
            Assert.AreEqual(before, S.clock);
            Assert.AreEqual(stock - 6, S.stock.Sum());
            Assert.AreEqual(s.journey.gatePills[0] + 2, S.journey.gatePills[0]);
            Assert.AreEqual(1, S.journey.mastery[0]);
            Assert.IsFalse(Button("Auto batch").interactable);
            Assert.AreEqual(S.journey.gatePills[0], session.Store.Load(session.Account, GameSession.Now, out _).journey.gatePills[0]);
        }

        [UnityTest]
        public IEnumerator TrialResumesWithTheSameWarningAndCanBeDodged()
        {
            yield return StartGarden(PracticeGarden.Create(20));
            yield return Press(KeyCode.Y);
            Click("Begin trial");
            Assert.IsTrue(S.journey.Trial);
            float x = S.journey.strikeX;
            Click("Pause");
            float remaining = S.journey.trialTimer;
            yield return new WaitForSeconds(.15f);
            Assert.AreEqual(remaining, S.journey.trialTimer);
            Click("Logout");
            yield return WaitScene("MainMenu");
            yield return StartGarden();
            Assert.IsTrue(S.journey.Trial);
            Assert.AreEqual(x, S.journey.strikeX);
            Assert.AreEqual(3, S.journey.gatePills[0]);
            for (int n = 1; n <= 3; n++)
            {
                Assert.AreEqual(n, S.journey.trialRound);
                yield return Stand(new Vector2(n % 2 == 0 ? -3.2f : -6.2f, -2.6f));
                float until = Time.time + 4;
                while (S.journey.trialRound == n && Time.time < until) yield return null;
            }
            Assert.AreEqual(21, S.level);
            Assert.AreEqual(3, S.journey.escaped);
            Assert.AreEqual(1, S.journey.breakthroughs);
            yield return null;
            Assert.IsTrue(Shows("dùng bằng phím 6"), "The banner tells the key of the new power");
            yield return Press(KeyCode.Y);
            Click("Power 0");
            Click("Cast power");
            Assert.IsTrue(S.journey.mounted);
            Assert.IsTrue(S.Valid());
        }

        [UnityTest]
        public IEnumerator FailedTrialRestoresTheLevelAndAllowsAnotherAttempt()
        {
            var state = PracticeGarden.Create(20);
            state.health = 1;
            yield return StartGarden(state);
            yield return Press(KeyCode.Y);
            Click("Begin trial");
            yield return new WaitForSeconds(2.4f);
            Assert.IsFalse(S.journey.Trial);
            Assert.IsTrue(S.IsPlaying && game.Farm.Hero.Waiting && S.health > 0);
            Assert.AreEqual(3, S.journey.gatePills[0]);
            yield return Press(KeyCode.Y);
            Assert.IsTrue(Button("Begin trial").interactable);
        }

        [UnityTest]
        public IEnumerator SchoolPetsEquipmentAndSpecialAttacksShareTheSameSave()
        {
            yield return StartGarden(PracticeGarden.Create(61));
            yield return Press(KeyCode.J);
            Click("Tab 7");
            Click("Path 4");
            Click("Choose path");
            for (int node = 0; node < 4; node++) Click("Learn " + node);
            Click("Tab 3");
            int bond = S.journey.bond[0];
            Click("Partner 0");
            Click("Partner 4");
            Click("Feed 0");
            Assert.Greater(S.journey.bond[0], bond);
            Assert.AreEqual(3, Journey.Bits(S.journey.party));
            Click("Tab 4");
            for (int i = 0; i < 3; i++) Click("Forge " + i);
            Assert.AreEqual(7, S.journey.equipped);
            Click("Tab 5");
            Click("Challenge");
            yield return null;
            Assert.AreEqual(1, game.Battlefield.Bodies.Count);
            Assert.IsTrue(game.Farm.Battle.BossActive);
            int hp = S.foes[0].health;
            yield return Press(KeyCode.V);
            Assert.Less(S.foes[0].health, hp);
            Assert.Greater(S.journey.arrayWait, 0);
            yield return Press(KeyCode.K);
            Assert.Greater(S.journey.techniqueTime, 0);
            var restored = session.Store.Load(session.Account, GameSession.Now, out _);
            Assert.IsTrue(restored.Valid());
            Assert.AreEqual(7, restored.journey.equipped);
            Assert.AreEqual(15, restored.journey.skills);
            Assert.AreEqual(S.journey.party, restored.journey.party);
            Assert.AreEqual(1, restored.foes[0].boss);
        }

        [UnityTest]
        public IEnumerator FindingTheMeteorReallyWalksThereAndOnlyPaysOnce()
        {
            var state = PracticeGarden.Create(20);
            state.playerX = -6f;
            var rules = new Farm(state);
            Assert.IsTrue(rules.Events.Begin(Festival.Meteor));
            yield return StartGarden(state);
            int ore = S.journey.ore;
            yield return Press(KeyCode.I);
            Click("Meteor");
            yield return Arrive();
            Assert.IsFalse(game.Farm.Events.Meteor);
            Assert.AreEqual(ore + 6, S.journey.ore);
            yield return Press(KeyCode.I);
            Assert.IsFalse(Button("Meteor").interactable);
        }

        [UnityTest]
        public IEnumerator TheLastChapterLeadsBackToTheSameWorkingGarden()
        {
            yield return StartGarden(PracticeGarden.Create(201));
            yield return Press(KeyCode.Y);
            Click("Go sect");
            Click("Found sect");
            for (int i = 0; i < 3; i++)
            {
                Click("Recruit " + i);
                Click("Duty " + i + " " + (i + 1));
            }
            Click("Set seed");
            Assert.IsTrue(game.Farm.Chronicle.Complete);
            Click("Tab 0");
            Click("Advance story");
            Assert.IsTrue(Shows("Ngày dược cốc nở hoa"));
            Click("Tab 8");
            Click("Next awards");
            Click("Claim 11");
            Assert.IsFalse(Button("Claim 11").interactable);
            Click("Return to garden");
            int pills = S.pills;
            S.journey.chores = .01f;
            yield return new WaitForSeconds(.2f);
            Assert.AreEqual(pills + 3, S.pills);
            Assert.IsTrue(S.Valid());
            Click("Pause");
            Click("Logout");
            yield return WaitScene("MainMenu");
            yield return StartGarden();
            Assert.IsTrue(S.journey.founded);
            Assert.AreEqual(Chronicle.StoryCount, S.journey.chapter);
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, S.journey.disciples);
        }

        // Nothing comes to the garden while a test looks at something else.
        void Calm()
        {
            S.threatIn = 60;
            S.journey.raidIn = 900;
            if (S.journey.festival == Festival.None) S.journey.eventIn = 900;
        }

        static CanvasGroup Tag(string name) => UnityEngine.Object.FindFirstObjectByType<WorldLabels>().Layer.Find(name).GetComponent<CanvasGroup>();

        static FarmState Sect()
        {
            var state = PracticeGarden.Create(201);
            state.journey.founded = true;
            state.journey.students = 7;
            return state;
        }

        [UnityTest]
        public IEnumerator EverybodyCanBeSpokenToByClickAndByKeyInEveryJob()
        {
            yield return StartGarden(Sect());
            Time.timeScale = 4;
            for (int job = 0; job < 4; job++)
            {
                for (int i = 0; i < 3; i++) S.journey.disciples[i] = job;
                yield return null;
                for (int who = job == 0 ? 1 : 4; who < Residents.People; who++)
                {
                    Calm();
                    string name = ResidentDialog.Names[who] + " in job " + job;
                    Assert.IsTrue(game.People.Here(who), name);
                    var feet = game.People.Feet(who);
                    for (int i = 0; i < Beds.Count; i++)
                    {
                        var gap = feet - game.map.Center(i);
                        Assert.IsTrue(Mathf.Abs(gap.x) > .8f || Mathf.Abs(gap.y) > .66f, name + " stands on plot " + i);
                    }
                    foreach (var station in game.Stations)
                        Assert.Greater(Vector2.Distance(station.Spot, feet), .7f, name + " crowds " + station.Name);
                    game.ClickWorld(feet + Vector2.up * .6f);
                    yield return Arrive();
                    Assert.AreEqual(Window.Conversation, game.Panel, name + " by click, player at " + game.player.Position);
                    Assert.AreEqual(who, game.Speaker, name);
                    Click("Goodbye");
                    yield return Stand(game.People.Feet(who) + Vector2.down * .25f);
                    Assert.AreEqual(who, game.NearbyResident, name);
                    yield return Press(KeyCode.E);
                    Assert.AreEqual(Window.Conversation, game.Panel, name + " by key");
                    Assert.AreEqual(who, game.Speaker, name);
                    Click("Goodbye");
                }
            }
            Click("More");
            Click("Meet fox");
            Assert.AreEqual(7, game.Speaker);
            Click("Visit service");
            Assert.AreEqual(Window.Journal, game.Panel);
        }

        [UnityTest]
        public IEnumerator OnlyTheNearestThingAnswersAndWearsTheKey()
        {
            var state = Sect();
            for (int i = 0; i < 3; i++) state.journey.disciples[i] = i + 1;
            yield return StartGarden(state);
            foreach (var station in game.Stations)
            {
                Calm();
                yield return Stand(station.Spot);
                Assert.IsNotNull(game.NearStation, station.Name);
                Assert.AreEqual(station.place, game.NearStation.place);
                Assert.AreEqual(-1, game.NearbyResident, station.Name);
                Assert.AreEqual(-1, game.Nearest, station.Name);
            }
            for (int i = 0; i < Beds.Count; i++)
            {
                Calm();
                yield return StandAt(i);
                Assert.AreEqual(i, game.Nearest, "Plot " + i);
                Assert.IsNull(game.NearStation, "Plot " + i);
                Assert.AreEqual(-1, game.NearbyResident, "Plot " + i);
            }
            yield return Stand(game.People.Feet(1) + Vector2.down * .3f);
            yield return new WaitForSeconds(.5f);
            Assert.AreEqual(1, Tag("Person 1").alpha);
            Assert.IsTrue(Tag("Person 1").transform.Find("Key").gameObject.activeSelf);
            Assert.AreEqual(0, Tag("Person 2").alpha, "Somebody far away is not named yet");
            Assert.IsNull(game.NearStation);
        }

        [UnityTest]
        public IEnumerator PowersAreOneKeyOrOneClickAway()
        {
            yield return StartGarden(PracticeGarden.Create(61));
            Calm();
            var pictures = Enumerable.Range(0, Ascension.Gifts.Length).Select(i => Art.Gift((Rite)i)).ToArray();
            CollectionAssert.AllItemsAreUnique(pictures, "Every power has a picture of its own");
            yield return Press(KeyCode.Alpha6);
            Assert.IsTrue(S.journey.mounted);
            yield return Press(KeyCode.Alpha7);
            Assert.Greater(S.journey.blades, 0);
            Assert.IsNull(GameObject.Find("Powers"), "Spells work even when folded");
            Click("Spells");
            Click("Power slot 4");
            Assert.Greater(S.journey.copy, 0);
            Assert.AreEqual(Window.None, game.Panel, "The garden goes on");
            yield return new WaitForSeconds(.25f);
            Assert.IsTrue(Shows("Phi kiếm") && Shows("Phân thân"));
            Assert.IsNull(GameObject.Find("Power slot 5"), "The weather belongs to a later realm");
            yield return Press(KeyCode.Alpha9);
            Assert.AreEqual(Window.None, game.Panel);
            Assert.IsTrue(Shows("cấp " + Ascension.Required(Rite.Sky)));
            yield return Press(KeyCode.Alpha6);
            Assert.IsFalse(S.journey.mounted);
        }

        [UnityTest]
        public IEnumerator TheLastRealmPlaysTheWholeRowOfKeys()
        {
            yield return StartGarden(PracticeGarden.Create(201));
            Calm();
            yield return Press(KeyCode.Alpha9);
            Assert.AreEqual(Window.Journal, game.Panel, "The weather has to be chosen");
            Click("Sky next");
            Click("Cast power");
            Assert.AreEqual(Window.None, game.Panel);
            Assert.AreEqual(Weather.Storm, game.Farm.Sky.Weather);
            yield return Press(KeyCode.Alpha9);
            Assert.AreEqual(Window.None, game.Panel, "Still resting");
            int seeds = S.seeds[S.selected];
            yield return Press(KeyCode.Alpha0);
            Assert.AreEqual(S.selected, S.journey.pocket.kind);
            Assert.AreEqual(seeds - 1, S.seeds[S.selected]);
            yield return Press(KeyCode.Minus);
            Assert.Greater(S.journey.fusion, 0);
            int kind = S.plots[9].kind;
            game.Farm.Field.Uproot(9);
            yield return Press(KeyCode.Equals);
            Assert.AreEqual(kind, S.plots[9].kind);
            yield return Press(KeyCode.RightBracket);
            Assert.Greater(S.journey.haste, 0);
            yield return Stand(game.Stations.First(s => s.place == Place.Rift).Spot);
            yield return Press(KeyCode.E);
            Assert.AreEqual(1, S.foes.Count);
            var foe = S.foes[0];
            int health = foe.health;
            yield return Press(KeyCode.LeftBracket);
            Assert.Greater(S.journey.stormWait, 0);
            Assert.Less(foe.health, health);
            Assert.IsTrue(S.Valid());
        }

        [UnityTest]
        public IEnumerator EffectsAreNamedUntilTheyEnd()
        {
            yield return StartGarden(Leveled(5));
            Assert.IsNull(GameObject.Find("Effects"), "Nothing to list");
            S.buffs[(int)Brew.Insight] = 30;
            S.journey.tea = .7f;
            S.journey.snare = 30;
            yield return new WaitForSeconds(.25f);
            var hud = game.GetComponent<GardenHud>();
            foreach (var (index, name) in new[] { (0, "Tu vi +50%"), (4, "Dễ lên phẩm"), (11, "Bị làm chậm") })
            {
                var chip = (RectTransform)GameObject.Find("Effect " + index).transform;
                Controls.TestPointer = chip.TransformPoint(chip.rect.center);
                hud.Refresh();
                Assert.IsTrue(Shows(name), name + " on hover");
            }
            yield return new WaitForSeconds(.8f);
            Assert.IsNull(GameObject.Find("Effect 4"));
            Assert.IsNotNull(GameObject.Find("Effect 0"));
        }

        [UnityTest]
        public IEnumerator TheStoneFallsBeforeItCanBePickedUp()
        {
            yield return StartGarden(PracticeGarden.Create(20));
            Calm();
            var abovePlot = new Vector2(0, -3.2f);
            yield return Stand(abovePlot);
            Assert.GreaterOrEqual(game.Nearest, 0);
            yield return Stand(ValleyLife.Meteor + new Vector2(.8f, .55f));
            int ore = S.journey.ore;
            Assert.IsTrue(game.Farm.Events.Begin(Festival.Meteor));
            yield return null;
            yield return null;
            Assert.IsFalse(game.AtMeteor, "Still in the air");
            Assert.IsFalse(Tag("Fallen stone").gameObject.activeSelf);
            yield return Press(KeyCode.E);
            Assert.AreEqual(ore, S.journey.ore);
            yield return new WaitForSeconds(1.4f);
            Assert.IsTrue(game.AtMeteor);
            var tag = Tag("Fallen stone");
            Assert.AreEqual(1, tag.alpha, .01f, "The stone says what it is");
            Assert.IsTrue(tag.transform.Find("Key").gameObject.activeSelf);
            yield return Stand(abovePlot);
            Assert.AreEqual(-1, game.Nearest, "E belongs to the stone, also right above a plot");
            yield return Stand(new Vector2(4, -2.6f));
            Assert.IsFalse(game.AtMeteor);
            Assert.IsTrue(tag.gameObject.activeSelf, "Its name is still there from afar");
            Assert.IsFalse(tag.transform.Find("Key").gameObject.activeSelf);
            yield return Stand(ValleyLife.Meteor + new Vector2(.8f, .55f));
            yield return Press(KeyCode.E);
            Assert.AreEqual(ore + 6, S.journey.ore);
            Assert.IsFalse(game.AtMeteor);
            yield return new WaitForSeconds(.3f);
            Assert.IsFalse(tag.gameObject.activeSelf);
        }

        [UnityTest]
        public IEnumerator ALongMessageTakesTwoTidyLines()
        {
            yield return StartGarden(PracticeGarden.Create(20));
            Calm();
            var hud = UnityEngine.Object.FindFirstObjectByType<GardenHud>();
            hud.Toast("Đã trấn Vạn Niên Hỏa Linh  ·  +5.595 nguyên thạch  ·  +3 linh tinh  ·  +2 yêu đan  ·  +3 quặng  ·  1 hạt Thiên Đạo Hoa  ·  1 đan hồi phục");
            var frame = (RectTransform)GameObject.Find("Notification").transform;
            var label = frame.GetComponentInChildren<Text>();
            string[] lines = label.text.Split('\n');
            Assert.AreEqual(2, lines.Length);
            foreach (string line in lines)
            {
                Assert.IsFalse(line.StartsWith(" ") || line.EndsWith(" ") || line.EndsWith("·"), line);
                Assert.LessOrEqual(Ui.Length(label, line), label.rectTransform.rect.width, line);
            }
            float tall = frame.rect.height;
            Assert.LessOrEqual(label.preferredHeight, label.rectTransform.rect.height);
            string sentence = "Một câu dài không có dấu ngăn cách thì được ngắt ở khoảng trắng gần giữa câu nhất để hai dòng dài bằng nhau.";
            hud.Toast(sentence);
            Assert.AreEqual(sentence, label.text.Replace('\n', ' '));
            Assert.AreEqual(2, label.text.Split('\n').Length);
            hud.Toast("Đã lưu vườn.");
            Assert.AreEqual("Đã lưu vườn.", label.text);
            Assert.Less(frame.rect.height, tall);
        }

        [UnityTest]
        public IEnumerator EveryEventHasItsPageAndItsGuestCanBeMet()
        {
            yield return StartGarden(PracticeGarden.Create(20));
            for (int i = 0; i < Residents.Count; i++)
                Assert.Greater(game.People.Feet(i).magnitude, 1, "Everybody has a place before they are needed: " + i);
            for (var kind = Festival.BloodMoon; kind <= Festival.Invasion; kind++)
            {
                Calm();
                Assert.IsTrue(game.Farm.Events.Begin(kind), kind.ToString());
                yield return new WaitForSeconds(1.2f);
                Assert.IsTrue(Shows(Phenomena.Names[(int)kind]), "The garden tells about " + kind);
                yield return Press(KeyCode.I);
                Assert.AreEqual(Window.Journal, game.Panel);
                Assert.IsTrue(Shows(Phenomena.Notes[(int)kind]), kind.ToString());
                yield return Press(KeyCode.Escape);
                if (kind == Festival.Trader || kind == Festival.Visitor)
                {
                    int who = kind == Festival.Trader ? 0 : Residents.Beast;
                    Assert.IsTrue(game.People.Here(who));
                    game.ClickWorld(game.People.Feet(who) + Vector2.up * .6f);
                    yield return Arrive();
                    Assert.AreEqual(who == 0 ? Window.Conversation : Window.Journal, game.Panel, kind.ToString());
                    if (who == 0) Click("Visit service");
                    Click(who == 0 ? "Event offer 0" : "Visit");
                    Click("Return to garden");
                    Assert.AreEqual(1, S.journey.stockFlags & 1, kind.ToString());
                }
                if (kind == Festival.Contest)
                {
                    Phenomena.Judge(S, 100);
                    game.Journal(JourneyTab.Events);
                    Assert.IsTrue(Shows("1.  " + game.DisplayName));
                    game.Show(Window.None);
                }
                S.journey.eventLeft = .01f;
                yield return null;
                yield return null;
                Assert.AreEqual(Festival.None, S.journey.festival);
            }
            Assert.AreEqual(127, S.journey.eventsSeen);
            Assert.IsTrue(S.Valid());
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator AFinishedChapterIsRewardedThroughTheOneWhoAsked()
        {
            var state = Leveled(3);
            state.harvests = 1;
            state.journey.learnedArrays = 1;
            state.journey.mixed = 1;
            yield return StartGarden(state);
            Calm();
            for (int chapter = 0; chapter < 3; chapter++)
            {
                if (chapter < 2) { Click("More"); Click("Meet fox"); }
                else
                {
                    yield return Stand(game.People.Feet(1) + Vector2.down * .3f);
                    yield return Press(KeyCode.E);
                    Assert.AreEqual(1, game.Speaker);
                }
                Assert.IsTrue(Shows("Nhận thưởng chương"), "Chapter " + chapter);
                Click("Ask about quest");
                Click("Advance story");
                Assert.AreEqual(chapter + 1, S.journey.chapter);
                Click("Return to garden");
            }
            yield return Press(KeyCode.E);
            Assert.IsFalse(Shows("Nhận thưởng chương"));
        }
    }
}
#endif
