#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CelestialFarm.Tests
{
    // Through the gate to the altar above the clouds, and home again.
    public sealed partial class GardenPlayTests
    {
        static readonly Vector2 Dais = new Vector2(Tribulation.AltarX, Tribulation.AltarY);

        Station At(Place place) => game.Stations.First(s => s.place == place);
        // The sign of a place, as long as it may be seen at all.
        GameObject Sign(Place place) => GameObject.Find(At(place).Name);

        // Until the screen is bright again on the other side of the gate.
        IEnumerator Crossed(bool away)
        {
            float until = Time.time + 6;
            while ((game.Crossing || game.Away != away) && Time.time < until) yield return null;
            Assert.AreEqual(away, game.Away);
            Assert.IsFalse(game.Crossing);
            yield return null;
        }

        // Presses Space so many seconds before every bolt, until the storm is over.
        IEnumerator Withstand(float before)
        {
            float until = Time.time + 40;
            while (S.journey.Trial && Time.time < until)
                yield return game.Farm.Tribulation.CanGuard && S.journey.trialTimer <= before ? Press(KeyCode.Space) : null;
            Assert.IsFalse(S.journey.Trial);
        }

        [UnityTest]
        public IEnumerator TheGateLeadsToTheAltarWhereTheLightningIsBlocked()
        {
            yield return StartGarden(PracticeGarden.Create(20));
            Calm();
            int pills = S.journey.gatePills[0];
            yield return Press(KeyCode.Y);
            Click("Begin trial");
            Assert.AreEqual(Window.None, game.Panel);
            Assert.IsFalse(S.journey.Trial || game.Away, "The way leads through the gate first");
            yield return Arrive();
            Assert.Less(Vector2.Distance(game.player.Position, At(Place.Gate).Spot), .2f);
            Assert.AreEqual("Bước vào", At(Place.Gate).Action);
            yield return Crossed(true);
            Assert.Less(Vector2.Distance(game.player.Position, new Vector2(Tribulation.LandingX, Tribulation.LandingY)), .1f);
            Assert.Less(Vector2.Distance(Camera.main.transform.position, Landscape.Summit), .2f);
            Assert.AreEqual(pills, S.journey.gatePills[0]);
            foreach (string name in new[] { "Seeds", "Wind", "Rain", "Sow" }) Assert.IsNull(GameObject.Find(name), name + " belongs to the garden");
            Assert.IsNotNull(Sign(Place.Dais));
            foreach (var key in new[] { KeyCode.Q, KeyCode.R, KeyCode.G, KeyCode.X, KeyCode.F2 }) yield return Press(key);
            Assert.AreEqual(Window.None, game.Panel);
            Assert.AreEqual(0, S.windCooldown + S.rainCooldown + S.sowCooldown);
            Assert.IsNull(GameObject.Find("Minimap"));
            yield return Press(KeyCode.Space);
            Assert.AreEqual(0, S.journey.guard, "Nothing to guard against yet");
            // Nobody falls off the edge.
            foreach (var way in new[] { Vector2.right, Vector2.down, Vector2.left, Vector2.up })
            {
                Controls.TestMove = way;
                yield return new WaitForSeconds(.9f);
                Assert.IsTrue(Tribulation.Holds(game.player.Position.x, game.player.Position.y), "Running " + way);
                Assert.Less(Vector2.Distance(game.player.Limit(game.player.Position), game.player.Position), .01f);
            }
            Controls.TestMove = Vector2.zero;
            yield return Stand(Dais + new Vector2(.4f, -.3f));
            Assert.AreEqual(Place.Dais, game.NearStation.place);
            yield return Press(KeyCode.E);
            yield return Arrive();
            Assert.IsTrue(S.journey.Trial);
            Assert.AreEqual(pills - 1, S.journey.gatePills[0]);
            Assert.AreEqual(Dais, game.player.Position);
            // The hero stays there, whatever is pressed.
            Controls.TestMove = Vector2.right;
            game.ActionAtPlayer();
            yield return new WaitForSeconds(.3f);
            Controls.TestMove = Vector2.zero;
            Assert.AreEqual(Dais, game.player.Position);
            Assert.IsTrue(S.journey.Trial && game.Away);
            Assert.IsTrue(Shows("Tia sét 1 / 3"));
            yield return Withstand(.5f);
            Assert.AreEqual(21, S.level);
            Assert.AreEqual(3, S.journey.blocked);
            Assert.AreEqual(1, S.journey.breakthroughs);
            yield return null;
            Assert.IsTrue(Shows("dùng bằng phím 6"), "The banner tells the key of the new power");
            Assert.AreEqual(Place.Return, game.NearStation.place, "Only the way home is left");
            yield return new WaitForSeconds(.3f);
            Assert.IsNotNull(Sign(Place.Return));
            Assert.IsNull(Sign(Place.Dais), "Nothing hangs in front of the last number");
            yield return Crossed(false);
            Assert.Less(Vector2.Distance(game.player.Position, new Vector2(Tribulation.GardenX, Tribulation.GardenY)), .1f);
            Assert.IsNotNull(GameObject.Find("Seeds"));
            yield return null;
            Assert.AreEqual(Place.Gate, game.NearStation.place);
            Assert.AreEqual("Xem cổng", game.NearStation.Action);
            Assert.IsTrue(Shows("Xem cổng"), "The button under the garden does not promise a way in");
            yield return Press(KeyCode.E);
            Assert.IsFalse(game.Crossing, "The gate sleeps until the next realm is complete");
            Assert.IsTrue(Shows("Cổng Độ Kiếp chưa mở"));
            yield return Press(KeyCode.Y);
            Click("Power 0");
            Click("Cast power");
            Assert.IsTrue(S.journey.mounted);
            Assert.IsTrue(S.Valid());
        }

        [UnityTest]
        public IEnumerator TheStormGoesOnWhereTheGameWasClosed()
        {
            yield return StartGarden(PracticeGarden.Create(20));
            Calm();
            game.WalkToTrial();
            yield return Arrive();
            yield return Crossed(true);
            yield return Press(KeyCode.Y);
            Assert.IsTrue(Shows("Bước lên tế đàn"));
            Click("Begin trial");
            yield return Arrive();
            Assert.IsTrue(S.journey.Trial);
            int pills = S.journey.gatePills[0];
            while (S.journey.trialRound == 1) yield return game.Farm.Tribulation.CanGuard && S.journey.trialTimer < .4f ? Press(KeyCode.Space) : null;
            Assert.AreEqual(1, S.journey.blocked);
            Click("Pause");
            float remaining = S.journey.trialTimer;
            yield return new WaitForSeconds(.15f);
            Assert.AreEqual(remaining, S.journey.trialTimer, "A pause stops the lightning");
            Click("Logout");
            yield return WaitScene("MainMenu");
            yield return StartGarden();
            Assert.IsTrue(S.journey.Trial && game.Away);
            Assert.AreEqual(2, S.journey.trialRound);
            Assert.AreEqual(game.Farm.Tribulation.Charge + Tribulation.Breath, S.journey.trialTimer, .4f, "The bolt gathers once more, so there is time to see it");
            Assert.AreEqual(pills, S.journey.gatePills[0]);
            Assert.AreEqual(Dais, game.player.Position);
            Assert.Less(Vector2.Distance(Camera.main.transform.position, Landscape.Summit), .2f);
            yield return Withstand(.2f);
            Assert.AreEqual(21, S.level);
            Assert.AreEqual(3, S.journey.blocked);
            // Closed again before the storm sends the hero home: the next visit begins in the garden.
            Click("Pause");
            Click("Logout");
            yield return WaitScene("MainMenu");
            yield return StartGarden();
            Assert.IsFalse(game.Away);
            Assert.AreEqual(21, S.level);
            Assert.Less(Vector2.Distance(game.player.Position, new Vector2(Tribulation.GardenX, Tribulation.GardenY)), .1f);
        }

        [UnityTest]
        public IEnumerator TheMouseAloneIsEnoughForATribulation()
        {
            Controls.TestPointer = new Vector2(-200, -200);
            yield return StartGarden(PracticeGarden.Create(20));
            Calm();
            int pills = S.journey.gatePills[0];
            for (int visit = 0; visit < 2; visit++)
            {
                game.ClickWorld(At(Place.Gate).Position + Vector2.up * 1.3f);
                yield return Arrive();
                yield return Crossed(true);
                if (visit > 0) break;
                // Somebody who is not ready may go back, and nothing is lost.
                game.ClickWorld(At(Place.Return).Position + Vector2.up);
                yield return Arrive();
                yield return Crossed(false);
                Assert.AreEqual(pills, S.journey.gatePills[0]);
            }
            game.ClickWorld(Dais + new Vector2(.5f, .2f));
            yield return Arrive();
            Assert.IsTrue(S.journey.Trial);
            // Every click next to the buttons raises the guard now, no matter where.
            Controls.TestPointer = new Vector2(Screen.width * .2f, Screen.height * .55f);
            while (S.journey.Trial)
                yield return game.Farm.Tribulation.CanGuard && S.journey.trialTimer <= .4f ? Press(KeyCode.Mouse0) : null;
            Assert.AreEqual(21, S.level);
            Assert.AreEqual(3, S.journey.blocked);
            game.ClickWorld(At(Place.Return).Position + Vector2.up);
            yield return Arrive();
            yield return Crossed(false);
        }

        [UnityTest]
        public IEnumerator AFailedTrialSendsTheHeroHomeForAnotherAttempt()
        {
            var state = PracticeGarden.Create(20);
            yield return StartGarden(state);
            Calm();
            int pills = S.journey.gatePills[0];
            for (int attempt = 1; attempt < 3; attempt++)
            {
                game.WalkToTrial();
                yield return Arrive();
                yield return Crossed(true);
                game.WalkToTrial();
                yield return Arrive();
                Assert.IsTrue(S.journey.Trial);
                S.health = 1;
                yield return Withstand(-1);
                Assert.AreEqual(20, S.level);
                Assert.IsTrue(S.IsPlaying && game.Farm.Hero.Waiting && S.health > 0);
                Assert.AreEqual(pills - attempt, S.journey.gatePills[0]);
                yield return null;
                Assert.IsTrue(Shows("Độ kiếp thất bại"));
                yield return new WaitForSeconds(.3f);
                Assert.IsNull(Sign(Place.Dais), "Nothing hangs in front of the last number");
                yield return new WaitForSeconds(.9f);
                Assert.IsNotNull(Sign(Place.Dais), "The dais takes the next pill at once");
                yield return Crossed(false);
                yield return Press(KeyCode.Y);
                Assert.IsTrue(Button("Begin trial").interactable);
                yield return Press(KeyCode.Escape);
            }
            Assert.IsTrue(S.Valid());
        }

        // The altar is a picture of its own, so its edge must never come into view, and no panel may hide the hero.
        [UnityTest]
        public IEnumerator TheAltarFitsIntoAnyWindow()
        {
            var state = PracticeGarden.Create(20);
            yield return StartGarden(state);
            Calm();
            game.WalkToTrial();
            yield return Arrive();
            yield return Crossed(true);
            game.WalkToTrial();
            yield return Arrive();
            Assert.IsTrue(S.journey.Trial);
            var canvas = (RectTransform)GameObject.Find("Garden HUD").transform;
            var painting = GameObject.Find("Summit background").GetComponent<SpriteRenderer>().bounds;
            var pillars = UnityEngine.Object.FindFirstObjectByType<ThunderAltar>().pillars;
            foreach (var size in Shapes)
            {
                yield return Reshape(size);
                S.journey.trialTimer = 2;
                game.GetComponent<GardenHud>().Toast("Lôi kiếp bắt đầu! Vòng sáng khép tới bệ đá thì nhấn Space để đỡ", 4);
                yield return new WaitForSeconds(.25f);
                var camera = Camera.main;
                float tall = camera.orthographicSize, wide = tall * camera.aspect;
                Vector2 centre = camera.transform.position;
                Assert.That(centre.x - wide, Is.GreaterThanOrEqualTo(painting.min.x - .01f), "Left at " + size);
                Assert.That(centre.x + wide, Is.LessThanOrEqualTo(painting.max.x + .01f), "Right at " + size);
                Assert.That(centre.y - tall, Is.GreaterThanOrEqualTo(painting.min.y - .01f), "Bottom at " + size);
                Assert.That(centre.y + tall, Is.LessThanOrEqualTo(painting.max.y + .01f), "Top at " + size);
                foreach (var pillar in pillars)
                    Assert.IsTrue(Mathf.Abs(pillar.bounds.center.x - centre.x) + pillar.bounds.extents.x < wide && pillar.bounds.max.y < centre.y + tall, "Pillar at " + size);
                // From the dais to the guard above the hero.
                Vector2 Point(Vector2 world) => (Vector2)canvas.InverseTransformPoint(WorldOnCanvas(canvas, camera, world)) - canvas.rect.min;
                var low = Point(Dais + new Vector2(-1.3f, -.75f));
                var high = Point(ThunderAltar.Shield + new Vector2(1.3f, .6f));
                var stage = Rect.MinMaxRect(low.x, low.y, high.x, high.y);
                foreach (string panel in new[] { "Top left corner/Player", "Top edge/Warning", "Top edge/Notification", "Top right corner/Sky", "Top right corner/Currency",
                    "Bottom edge/Actions", "Bottom right corner/Shortcuts" })
                {
                    var at = Placed(canvas, panel);
                    Inside(at, canvas.rect.size, panel + " at " + size);
                    Assert.IsFalse(at.Overlaps(stage), panel + " hides the altar at " + size + ": " + at + " and " + stage);
                }
            }
        }

        static Vector3 WorldOnCanvas(RectTransform canvas, Camera camera, Vector2 world)
        {
            RectTransformUtility.ScreenPointToWorldPointInRectangle(canvas, camera.WorldToScreenPoint(world), camera, out var at);
            return at;
        }
    }
}
#endif
