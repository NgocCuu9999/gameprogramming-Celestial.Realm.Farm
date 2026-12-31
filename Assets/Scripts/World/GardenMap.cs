using UnityEngine;
using UnityEngine.Tilemaps;

namespace CelestialFarm
{
    public sealed class GardenMap : MonoBehaviour
    {
        public Tilemap soil;
        public TileBase[] dry, watered;
        readonly SpriteRenderer[] herbs = new SpriteRenderer[15], shades = new SpriteRenderer[15];
        readonly Stage[] lastStage = new Stage[15];
        readonly float[] size = new float[15];
        FarmState state;
        SpriteRenderer fox;
        const float Down = .09f;

        public static Vector3Int Cell(int i) => new Vector3Int(i % 5 - 2, 1 - i / 5, 0);
        public Vector2 Center(int i) => soil.GetCellCenterWorld(Cell(i));
        public static Vector2 ToUi(Vector2 pos) => new Vector2(800 + 100 * pos.x, 450 - 100 * pos.y);
        public static int ToIndex(Vector3Int cell) => cell.x < -2 || cell.x > 2 || cell.y < -1 || cell.y > 1
            ? -1 : FarmState.Index(cell.x + 2, 1 - cell.y);
        public int At(Vector2 world) => ToIndex(soil.WorldToCell(world));

        public void Init(FarmState s)
        {
            state = s;
            var root = new GameObject("Medicinal herbs").transform;
            root.SetParent(transform, false);
            for (int i = 0; i < state.plots.Length; i++)
            {
                var pos = Center(i);
                shades[i] = Art.Place(root, "Leaf shade", Art.Shadow, pos - Vector2.up * .23f, new Vector2(.78f, .19f),
                    5, Ui.Alpha(Ui.Deep, .52f));
                herbs[i] = Art.Place(root, "Herb " + i, Art.Item(Icon.Sprout), pos, Vector2.one, 40 + i);
                Refresh(i);
            }
            var den = new GameObject("Bạch Mi").transform;
            den.position = new Vector3(-5.45f, .47f, 0);
            Art.Place(den, "Shadow", Art.Shadow, Vector2.zero, new Vector2(.94f, .24f), 5, Ui.Alpha(Ui.Deep, .43f));
            fox = Art.Place(den, "Fox", Art.Item(Icon.Fox), Vector2.up * .42f, Vector2.one * 1.15f, 55);
        }

        public void Refresh(int i)
        {
            var plot = state.plots[i];
            var tiles = plot.watered ? watered : dry;
            var tile = state.Unlocked(i) ? tiles[(i + i / 5) % tiles.Length] : null;
            soil.SetTile(Cell(i), tile);
            lastStage[i] = plot.Stage;
            bool active = plot.kind >= 0;
            herbs[i].enabled = shades[i].enabled = active;
            if (!active) return;
            herbs[i].sprite = plot.Progress >= .42f ? Art.Crop(plot.kind) : Art.Item(Icon.Sprout);
            size[i] = plot.Stage == Stage.Ripe ? 1.10f : Mathf.Lerp(.46f, .96f, plot.Progress);
            Art.Size(herbs[i], Vector2.one * size[i]);
        }

        public void RefreshAll()
        {
            for (int i = 0; i < herbs.Length; i++) Refresh(i);
        }

        public void Animate(float time, Vector2 player, System.Action<int> onRipe)
        {
            for (int i = 0; i < herbs.Length; i++)
            {
                var plot = state.plots[i];
                if (plot.kind < 0) continue;
                var renderer = herbs[i];
                if (plot.Stage != lastStage[i])
                {
                    Refresh(i);
                    if (plot.Stage == Stage.Ripe) onRipe(i);
                }
                if (plot.Stage == Stage.Growing && size[i] < .45f + plot.Progress * .5f) Refresh(i);
                var pos = Center(i);
                float bob = plot.Stage == Stage.Ripe ? Mathf.Sin(time * 3 + i) * .033f : 0;
                renderer.transform.localPosition = pos + Vector2.up * (size[i] * .4f - .24f + bob - Down);
                renderer.transform.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(1.9f * time + i * 3) * 2.8f);
                float alpha = Mathf.Abs(player.x - pos.x) < .36f && Mathf.Abs(player.y - pos.y) < .7f ? .67f : 1;
                renderer.color = new Color(1, 1, 1, alpha);
            }
            fox.transform.localPosition = Vector3.up * (.44f + .028f * Mathf.Sin(time * 3.3f));
        }
    }
}
