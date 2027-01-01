using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CelestialFarm
{
    // The whole valley in one corner: plots by state, monsters, the visible part. A click walks there.
    public sealed class Minimap : MonoBehaviour, IPointerClickHandler
    {
        const float Wide = 232, High = Wide * Landscape.Height / Landscape.Width, Scale = Wide / Landscape.Width;
        static readonly Color Bare = Art.ColorOf("8A5A34"), Closed = Art.ColorOf("5B5A44"), Dry = Art.ColorOf("5BC4F2"),
            Green = Art.ColorOf("2E8B47"), Ripe = Art.ColorOf("FFE07A"), Ruin = Art.ColorOf("C4472F");
        GardenController game;
        readonly Image[] plots = new Image[Beds.Count], foes = new Image[6];
        RectTransform player, view;
        Image wonder;

        public static float FrameWidth => Wide + 16;
        public static float FrameHeight => High + 16;

        public static Minimap Make(GardenController game, Transform root, float x, float y)
        {
            var frame = Ui.Frame(root, "Minimap", x, y, FrameWidth, FrameHeight, false, true);
            var area = Ui.Rect(frame, "Map", 8, 8, Wide, High);
            area.gameObject.AddComponent<RectMask2D>();
            var map = area.gameObject.AddComponent<Minimap>();
            map.game = game;
            var land = Ui.Image(area, "Valley", Art.Whole("Garden"), 0, 0, Wide, High, Art.ColorOf("C9D3C4"), true);
            land.preserveAspect = false;
            for (int i = 0; i < map.plots.Length; i++)
                map.plots[i] = map.Dot("Plot", Art.Dot, game.map.Center(i), 1.44f * Scale, 1.16f * Scale, Bare);
            foreach (var station in game.Stations)
                if (station.place != Place.Rift) map.Dot(station.Name, Art.Circle, station.Position + Vector2.up * .5f, 7, 7, Ui.LightGold);
            for (int i = 0; i < map.foes.Length; i++) map.foes[i] = map.Dot("Monster", Art.Circle, Vector2.zero, 9, 9, Ui.Coral);
            map.wonder = map.Dot("Visitor or meteor", Art.Sparkle, Vector2.zero, 22, 22, Ui.LightGold);
            map.view = Ui.Rect(area, "View", 0, 0, 10, 10);
            for (int i = 0; i < 4; i++)
            {
                var side = Ui.Image(map.view, "Side", null, 0, 0, 1, 1, Ui.Alpha(Ui.Cream, .8f)).rectTransform;
                side.anchorMin = i == 1 ? Vector2.right : Vector2.zero;
                side.anchorMax = i == 0 ? Vector2.up : Vector2.one;
                if (i == 2) side.anchorMax = Vector2.right;
                if (i == 3) side.anchorMin = Vector2.up;
                side.pivot = new Vector2(.5f, .5f);
                side.anchoredPosition = Vector2.zero;
                side.sizeDelta = i < 2 ? new Vector2(1.5f, 0) : new Vector2(0, 1.5f);
            }
            map.player = map.Dot("Player", Art.Circle, Vector2.zero, 10, 10, Color.white).rectTransform;
            return map;
        }

        static Vector2 At(Vector2 world, float w, float h) =>
            new Vector2((world.x + Landscape.Width / 2) * Scale - w / 2, -(Landscape.Height / 2 - world.y) * Scale + h / 2);

        Image Dot(string name, Sprite sprite, Vector2 world, float w, float h, Color color)
        {
            var at = At(world, w, h);
            return Ui.Image(transform, name, sprite, at.x, -at.y, w, h, color);
        }

        public void Refresh()
        {
            var state = game.State;
            for (int i = 0; i < plots.Length; i++)
            {
                var stage = state.plots[i].Stage;
                plots[i].color = !state.Unlocked(i) ? Closed : stage == Stage.Dry ? Dry : stage == Stage.Growing ? Green : stage == Stage.Ripe ? Ripe : stage == Stage.Ruined ? Ruin : Bare;
            }
            for (int i = 0; i < foes.Length; i++)
            {
                foes[i].enabled = i < state.foes.Count;
                if (foes[i].enabled) foes[i].rectTransform.anchoredPosition = At(new Vector2(state.foes[i].x, state.foes[i].y), 9, 9);
            }
            // Something to walk up to: the fallen stone, the trader or the beast that came to visit.
            var festival = state.journey.festival;
            int guest = festival == Festival.Trader ? 0 : festival == Festival.Visitor ? Residents.Beast : -1;
            bool person = guest >= 0 && game.People != null && game.People.Here(guest);
            wonder.enabled = person || game.Farm.Events.Meteor;
            if (wonder.enabled)
            {
                wonder.rectTransform.anchoredPosition = At(person ? game.People.Feet(guest) : ValleyLife.Meteor, 22, 22);
                wonder.color = Ui.Alpha(Ui.LightGold, .65f + .35f * Mathf.Sin(state.played * 5));
            }
            player.anchoredPosition = At(game.player.Position + Vector2.up * .3f, 10, 10);
            Vector2 size = game.landscape.HalfView * 2 * Scale;
            view.sizeDelta = size;
            view.anchoredPosition = At(game.landscape.Center, size.x, size.y);
        }

        public void OnPointerClick(PointerEventData click)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform, click.position, click.pressEventCamera, out var local);
            game.WalkTo(new Vector2(local.x / Scale - Landscape.Width / 2, local.y / Scale + Landscape.Height / 2));
        }
    }
}
