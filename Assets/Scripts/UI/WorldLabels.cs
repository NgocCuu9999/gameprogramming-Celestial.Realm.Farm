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

        const float KeyRoom = 30, KnownFrom = 2.7f;
        static readonly Color WaterBlue = Art.ColorOf("66E9FF");
        // The stone from the sky wears a tag like everybody else and comes after the last of them.
        const int Stone = Residents.Count;
        readonly Image[] symbols = new Image[Beds.Count];
        RectTransform growing;
        Meter growth;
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
                corners[k] = Ui.Rect(Layer, "Selection", 0, 0, 20, 20);
                Ui.Box(corners[k], k % 2 == 0 ? 0 : 16, 0, 4, 20, Ui.LightGold, true);
                Ui.Box(corners[k], 0, k < 2 ? 0 : 16, 20, 4, Ui.LightGold, true);
            }
            // A single meter belongs to the plot under inspection. Its countdown lives in the context line.
            growing = Ui.Rect(Layer, "Growth", 0, 0, 110, 13);
            Ui.Capsule(growing, 0, 0, 110, 13, Ui.Alpha(Ui.Deep, .9f));
            growth = new Meter(growing, 3, 3, 104, 7, Ui.Mint);
            for (int i = 0; i < symbols.Length; i++)
            {
                symbols[i] = Ui.Image(Layer, "Crop state " + i, Art.Drop, 0, 0, 32, 32, Color.white);
                Ui.Shadow(symbols[i], Ui.Alpha(Ui.Deep, .8f), 0, -2);
            }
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
            if (!Layer || !Layer.gameObject.activeInHierarchy) return;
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
            foreach (var tag in places) Fade(tag.group, tag.root, tag.near, step, tag.close);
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
            for (int i = 0; i < symbols.Length; i++) Plot(i);
            var player = game.player.Position;
            var point = game.PointedWorld;
            foreach (var tag in places)
            {
                Show(tag.root, !Covered(tag.place.Top));
                bool near = game.NearStation && game.NearStation.place == tag.place.place;
                tag.close = near || tag.place.Distance(player) < KnownFrom || point.HasValue && tag.place.Contains(point.Value);
                if (near != tag.near) Caption(tag, near);
            }
            int pointed = point.HasValue && game.People != null ? game.People.At(point.Value) : -1;
            foreach (var tag in faces) Person(tag, player, pointed);
            Selection();
            int next = game.map.NextLand;
            int hovered = point.HasValue ? game.map.At(point.Value) : -1;
            bool inspect = next >= 0 && (Vector2.Distance(player, game.map.Center(next)) < KnownFrom ||
                hovered >= 0 && Beds.Of(hovered) == Beds.Of(next));
            Show(land, inspect);
            if (!inspect || next == landShown) return;
            landShown = next;
            Put(land, game.map.Center(next), -75, 22);
            landName.text = Beds.Name(state.expansions);
            landPrice.text = Ui.Number(Beds.Price(state.expansions));
        }

        // People are introduced from a few steps away, so a busy garden is not covered with names.
        void Person(NameTag tag, Vector2 player, int pointed)
        {
            bool stone = tag.who == Stone;
            bool here = game.People != null && (stone ? game.MeteorLanded : game.People.Here(tag.who)) && !Covered(Top(tag));
            bool fresh = here && !tag.root.gameObject.activeSelf;
            if (fresh) tag.group.alpha = 0;
            Show(tag.root, here);
            if (!here) return;
            // A stone that fell into the garden may be seen from anywhere. It lies there for a minute only.
            tag.close = stone || pointed == tag.who || Vector2.Distance(player, game.People.Feet(tag.who)) < KnownFrom;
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
            var stage = plot.Stage;
            var at = game.map.Center(i);
            var symbol = symbols[i];
            bool dry = stage == Stage.Dry;
            bool seen = (dry || stage == Stage.Ripe) && game.landscape.Sees(at);
            Show(symbol, seen);
            if (!seen) return;
            symbol.sprite = dry ? Art.Drop : Art.Sparkle;
            symbol.color = dry ? WaterBlue : Ui.LightGold;
            Put(symbol.rectTransform, at, 26, -61 - Mathf.Sin(state.played * 4 + i) * 3);
        }

        void Selection()
        {
            int focus = game.FocusedPlot;
            if (!state.Unlocked(focus)) focus = -1;
            bool show = focus >= 0 && state.plots[focus].Stage == Stage.Growing;
            Show(growing, show);
            if (show)
            {
                Put(growing, game.map.Center(focus), -55, 43);
                growth.Set(state.plots[focus].Progress);
            }
            for (int k = 0; k < corners.Length; k++)
            {
                Show(corners[k], focus >= 0);
                if (focus >= 0) Put(corners[k], game.map.Center(focus), k % 2 == 0 ? -78 : 58, k < 2 ? -64 : 44);
            }
        }

        void Monsters()
        {
            var bodies = game.Battlefield.Bodies;
            int n = 0;
            for (int i = 0; i < bodies.Count && n < foes.Length; i++)
            {
                var body = bodies[i];
                // Boss health is already pinned to the upper edge, even when the boss is off screen.
                if (!body || body.Beaten || body.Foe.boss != 0 || !game.landscape.Sees(body.Position)) continue;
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
