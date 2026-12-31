using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CelestialFarm
{
    // Everything written on the garden itself: growth bars, place names, monster health.
    // The whole layer slides against the camera, so its children never have to follow anything.
    [DefaultExecutionOrder(50)]
    public sealed class WorldLabels : MonoBehaviour
    {
        sealed class PlotTag
        {
            public RectTransform bar;
            public Meter growth;
            public Text time;
            public Image symbol;
            public float next;
        }

        // The name of a station or of somebody who lives here. Whatever E would use now shows the key instead of its name.
        sealed class NameTag
        {
            public Station place;
            public int who = -1;
            public RectTransform root;
            public CanvasGroup group;
            public Image plate;
            public Text name;
            public GameObject key;
            public bool near, close = true;
        }

        sealed class FoeTag
        {
            public RectTransform root;
            public Text name, health;
            public Meter bar;
            public Foe foe;
            public int shown;
        }

        const float KeyRoom = 30, KnownFrom = 4.4f;
        // The stone from the sky wears a tag like everybody else and comes after the last of them.
        const int Stone = Residents.Count;
        readonly PlotTag[] plots = new PlotTag[Beds.Count];
        readonly List<NameTag> places = new List<NameTag>(), faces = new List<NameTag>();
        readonly FoeTag[] foes = new FoeTag[6];
        readonly RectTransform[] corners = new RectTransform[4];
        readonly List<Rect> covered = new List<Rect>();
        Rect window;
        GardenController game;
        FarmState state;
        RectTransform land;
        CanvasGroup landGroup;
        Text landName, landPrice;
        int landShown = -2;

        public RectTransform Layer { get; private set; }
        // The panels in front of this layer.
        public readonly List<RectTransform> Panels = new List<RectTransform>();

        // A point of the garden in the coordinates of this layer.
        public static Vector2 ToLayer(Vector2 world) => new Vector2(800 + 100 * world.x, 450 - 100 * world.y);

        static void Put(RectTransform item, Vector2 world, float dx = 0, float dy = 0)
        {
            var at = ToLayer(world);
            item.anchoredPosition = new Vector2(at.x + dx, -at.y - dy);
        }

        public void Init(GardenController controller, RectTransform root)
        {
            game = controller;
            state = game.State;
            Layer = Ui.Rect(root, "World labels", 0, 0, 1600, 900);
            Layer.gameObject.AddComponent<Canvas>();
            for (int k = 0; k < 4; k++)
            {
                corners[k] = Ui.Rect(Layer, "Selection", 0, 0, 25, 25);
                Ui.Box(corners[k], k % 2 == 0 ? 0 : 19, 0, 6, 25, Ui.Cream, true);
                Ui.Box(corners[k], 0, k < 2 ? 0 : 19, 25, 6, Ui.Cream, true);
            }
            for (int i = 0; i < plots.Length; i++) plots[i] = MakePlot(i);
            foreach (var place in game.Stations)
                if (place.place != Place.Dummy || places.TrueForAll(p => p.place.place != Place.Dummy)) places.Add(MakeName(place, -1));
            for (int i = 0; i <= Stone; i++) faces.Add(MakeName(null, i));
            land = Ui.Rect(Layer, "Land for sale", 0, 0, 150, 58);
            landGroup = land.gameObject.AddComponent<CanvasGroup>();
            Ui.Box(land, 0, 0, 150, 58, Ui.Alpha(Ui.Deep, .88f), true);
            landName = Ui.Center(land, "", 4, 3, 142, 26, 17, Ui.Cream, true);
            Ui.IconImage(land, Art.Item(Icon.Stone), 34, 28, 27);
            landPrice = Ui.Label(land, "", 66, 28, 80, 26, 17, Ui.LightGold, true);
            for (int i = 0; i < foes.Length; i++) foes[i] = MakeFoe();
            Refresh();
        }

        PlotTag MakePlot(int i)
        {
            var tag = new PlotTag { bar = Ui.Rect(Layer, "Plot " + i, 0, 0, 122, 25) };
            Put(tag.bar, game.map.Center(i), -61, 34);
            Ui.Box(tag.bar, 0, 0, 122, 25, Ui.Alpha(Ui.Deep, .9f), true);
            tag.growth = new Meter(tag.bar, 8, 8, 52, 9, Ui.Mint);
            tag.time = Ui.Center(tag.bar, "", 62, -1, 58, 25, 14, Ui.Cream, true);
            tag.symbol = Ui.IconImage(Layer, Art.Item(Icon.Water), 0, 0, 42);
            return tag;
        }

        NameTag MakeName(Station station, int who)
        {
            var tag = new NameTag { place = station, who = who, root = Ui.Rect(Layer, station ? station.Name : who == Stone ? "Fallen stone" : "Person " + who, 0, 0, 200, 30) };
            tag.group = tag.root.gameObject.AddComponent<CanvasGroup>();
            tag.plate = Ui.Box(tag.root, 0, 0, 200, 30, Ui.Alpha(Ui.Deep, .8f), true);
            tag.name = Ui.Center(tag.root, "", 0, -1, 200, 30, 16, Ui.Cream, true);
            tag.key = Ui.Rect(tag.root, "Key", 6, 2, 26, 26).gameObject;
            Ui.Key(tag.key.transform, "E", 0, 0, 26);
            if (station) Caption(tag, false);
            else tag.root.gameObject.SetActive(false);
            return tag;
        }

        void Caption(NameTag tag, bool near)
        {
            tag.near = near;
            tag.key.SetActive(near);
            tag.name.text = near ? Action(tag) : Title(tag);
            tag.name.color = near ? Ui.LightGold : Ui.Cream;
            tag.plate.color = near ? Ui.Teal : Ui.Alpha(Ui.Deep, .78f);
            float shift = near ? KeyRoom : 0, width = Mathf.Ceil(tag.name.preferredWidth) + 22 + shift;
            tag.root.sizeDelta = tag.plate.rectTransform.sizeDelta = new Vector2(width, 30);
            tag.name.rectTransform.sizeDelta = new Vector2(width - shift, 30);
            tag.name.rectTransform.anchoredPosition = new Vector2(shift, 1);
            Put(tag.root, Top(tag), -width / 2, -36);
        }

        string Title(NameTag tag) => tag.place ? tag.place.Name : tag.who == Stone ? "Thiên thạch" : game.People.Name(tag.who);
        string Action(NameTag tag) => tag.place ? tag.place.Action : tag.who == Stone ? "Nhặt đá" : game.People.Action(tag.who);
        Vector2 Top(NameTag tag) => tag.place ? tag.place.Top : tag.who == Stone ? ValleyLife.StoneTop : game.People.Head(tag.who);

        FoeTag MakeFoe()
        {
            var tag = new FoeTag { root = Ui.Rect(Layer, "Monster", 0, 0, 220, 44) };
            tag.name = Ui.Center(tag.root, "", 0, 0, 220, 24, 16, Ui.Cream, true);
            var edge = tag.name.gameObject.AddComponent<Outline>();
            edge.effectColor = Ui.Deep;
            edge.effectDistance = new Vector2(1.5f, -1.5f);
            Ui.Capsule(tag.root, 50, 24, 120, 18, Ui.Deep);
            tag.bar = new Meter(tag.root, 52, 26, 116, 14, Ui.Red, Ui.Alpha(Ui.Pale, .2f));
            tag.health = Ui.Center(tag.root, "", 50, 23, 120, 18, 12, Ui.Cream, true);
            tag.root.gameObject.SetActive(false);
            return tag;
        }

        void LateUpdate()
        {
            if (!Layer) return;
            var center = game.landscape.Center;
            Layer.anchoredPosition = new Vector2(-100 * center.x, -100 * center.y);
            Monsters();
            GiveWay(Time.deltaTime * 8);
        }

        // A name that runs under a panel or over the edge of the window fades away. Half a name looks like a mistake.
        void GiveWay(float step)
        {
            window = ((RectTransform)Layer.parent.parent).rect;
            covered.Clear();
            foreach (var panel in Panels)
                if (panel.gameObject.activeInHierarchy) covered.Add(Area(panel));
            foreach (var tag in places) Fade(tag.group, tag.root, tag.near, step);
            foreach (var tag in faces) Fade(tag.group, tag.root, tag.near, step, tag.close);
            Fade(landGroup, land, false, step);
        }

        void Fade(CanvasGroup group, RectTransform item, bool needed, float step, bool wanted = true)
        {
            bool free = wanted;
            if (!needed && wanted)
            {
                var own = Area(item);
                free = own.xMin > window.xMin && own.yMin > window.yMin && own.xMax < window.xMax && own.yMax < window.yMax;
                foreach (var panel in covered) free &= !panel.Overlaps(own);
            }
            group.alpha = Mathf.MoveTowards(group.alpha, free ? 1 : 0, step);
        }

        Rect Area(RectTransform item)
        {
            Vector2 corner = Layer.parent.InverseTransformPoint(item.position), size = item.sizeDelta;
            return new Rect(corner.x, corner.y - size.y, size.x, size.y);
        }

        public void Refresh()
        {
            for (int i = 0; i < plots.Length; i++) Plot(i);
            var player = game.player.Position;
            foreach (var tag in places)
            {
                Show(tag.root, !Covered(tag.place.Top));
                bool near = game.NearStation && game.NearStation.place == tag.place.place;
                if (near != tag.near) Caption(tag, near);
            }
            foreach (var tag in faces) Person(tag, player);
            Selection();
            int next = game.map.NextLand;
            if (next == landShown) return;
            landShown = next;
            land.gameObject.SetActive(next >= 0);
            if (next < 0) return;
            Put(land, game.map.Center(next), -75, 22);
            landName.text = Beds.Name(state.expansions);
            landPrice.text = Ui.Number(Beds.Price(state.expansions));
        }

        // People are introduced from a few steps away, so a busy garden is not covered with names.
        void Person(NameTag tag, Vector2 player)
        {
            bool stone = tag.who == Stone;
            bool here = game.People != null && (stone ? game.MeteorLanded : game.People.Here(tag.who)) && !Covered(Top(tag));
            bool fresh = here && !tag.root.gameObject.activeSelf;
            if (fresh) tag.group.alpha = 0;
            Show(tag.root, here);
            if (!here) return;
            // A stone that fell into the garden may be seen from anywhere. It lies there for a minute only.
            tag.close = stone || Vector2.Distance(player, game.People.Feet(tag.who)) < KnownFrom;
            bool near = stone ? game.AtMeteor : game.NearbyResident == tag.who;
            if (fresh || near != tag.near) Caption(tag, near);
            // Somebody at work takes a few steps, and the name goes along.
            else Put(tag.root, Top(tag), -tag.root.sizeDelta.x / 2, -36);
        }

        // The name and health of a monster win over the sign behind it.
        bool Covered(Vector2 top)
        {
            foreach (var body in game.Battlefield.Bodies)
                if (body && !body.Beaten && Vector2.Distance(body.Head, top) < 1.35f) return true;
            return false;
        }

        static void Show(Component item, bool visible)
        {
            if (item.gameObject.activeSelf != visible) item.gameObject.SetActive(visible);
        }

        void Plot(int i)
        {
            var plot = state.plots[i];
            var tag = plots[i];
            var stage = plot.Stage;
            var at = game.map.Center(i);
            bool seen = stage != Stage.Empty && game.landscape.Sees(at), growing = seen && stage == Stage.Growing;
            Show(tag.bar, growing);
            Show(tag.symbol, seen && !growing);
            if (growing)
            {
                tag.growth.Set(plot.Progress);
                if (Time.time < tag.next && tag.time.text.Length > 0) return;
                tag.next = Time.time + .4f;
                tag.time.text = Herbs.Time(game.Farm.Field.Remaining(plot));
            }
            else if (seen)
            {
                bool dry = stage == Stage.Dry;
                tag.symbol.sprite = dry ? Art.Item(Icon.Water) : Art.Sparkle;
                tag.symbol.color = dry ? Color.white : Ui.LightGold;
                Put(tag.symbol.rectTransform, at, 20, -72 - Mathf.Sin(state.played * 4 + i) * 4);
                tag.time.text = "";
            }
        }

        void Selection()
        {
            int focus = game.Hovered >= 0 ? game.Hovered : game.Nearest;
            if (!state.Unlocked(focus)) focus = -1;
            for (int k = 0; k < corners.Length; k++)
            {
                Show(corners[k], focus >= 0);
                if (focus >= 0) Put(corners[k], game.map.Center(focus), k % 2 == 0 ? -79 : 54, k < 2 ? -65 : 40);
            }
        }

        void Monsters()
        {
            var bodies = game.Battlefield.Bodies;
            int n = 0;
            for (int i = 0; i < bodies.Count && n < foes.Length; i++)
            {
                var body = bodies[i];
                if (!body || body.Beaten || !game.landscape.Sees(body.Position)) continue;
                var tag = foes[n++];
                Show(tag.root, true);
                Put(tag.root, body.Head, -110, -46);
                if (tag.foe != body.Foe)
                {
                    tag.foe = body.Foe;
                    tag.shown = -1;
                    tag.name.text = "Cấp " + tag.foe.level + "  " + tag.foe.Name;
                    tag.name.color = Ui.Tone(tag.foe.rank);
                }
                if (tag.shown == tag.foe.health) continue;
                tag.shown = tag.foe.health;
                tag.bar.Set((float)tag.foe.health / tag.foe.MaxHealth);
                tag.health.text = Ui.Number(tag.foe.health);
            }
            for (; n < foes.Length; n++) Show(foes[n].root, false);
        }
    }
}
