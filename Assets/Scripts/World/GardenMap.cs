using UnityEngine;
using UnityEngine.Tilemaps;

namespace CelestialFarm
{
    // Shows the plots of the save: soil tiles, plants, weeds on land that is not bought yet.
    public sealed class GardenMap : MonoBehaviour
    {
        public Tilemap soil;
        public TileBase[] dry, watered;
        public Sprite[] weedArt;
        public Sprite signArt;
        const float SeedlingShare = .35f;
        static readonly Color Thirsty = Art.ColorOf("DCD0B4");
        readonly SpriteRenderer[] herbs = new SpriteRenderer[Beds.Count], shades = new SpriteRenderer[Beds.Count],
            weeds = new SpriteRenderer[Beds.Count], glows = new SpriteRenderer[Beds.Count], ruins = new SpriteRenderer[Beds.Count];
        readonly Stage[] lastStage = new Stage[Beds.Count];
        readonly float[] size = new float[Beds.Count];
        FarmState state;
        SpriteRenderer sign;

        public static Vector3Int Cell(int i) => new Vector3Int(Beds.X(i), Beds.Y(i), 0);
        public Vector2 Center(int i) => soil.GetCellCenterWorld(Cell(i));

        public int At(Vector2 world)
        {
            var cell = soil.WorldToCell(world);
            return Beds.At(cell.x, cell.y);
        }

        public void Init(FarmState s)
        {
            state = s;
            var root = new GameObject("Medicinal herbs").transform;
            root.SetParent(transform, false);
            for (int i = 0; i < Beds.Count; i++)
            {
                var pos = Center(i);
                int order = Art.Depth(pos.y - .36f);
                shades[i] = Art.Place(root, "Leaf shade", Art.Shadow, pos - Vector2.up * .36f, new Vector2(.86f, .22f), 5, Ui.Alpha(Ui.Deep, .5f));
                herbs[i] = Art.Place(root, "Herb " + i, Art.Item(Icon.Sprout), pos, Vector2.one, order);
                glows[i] = Art.Place(root, "Aura", Art.Glow, pos + Vector2.up * .1f, Vector2.one * 2.1f, 3049, Color.clear);
                glows[i].sharedMaterial = Art.Paint("Glow");
                weeds[i] = Art.Place(root, "Weeds", weedArt[i % weedArt.Length], pos - Vector2.up * .55f, new Vector2(1.3f, .96f), order);
            }
            sign = Art.Place(root, "Land sign", signArt, Vector2.zero, new Vector2(1.15f, 1.38f), 0);
            RefreshAll();
        }

        // The middle plot of the bed that can be bought next, or -1.
        public int NextLand => state.expansions < Beds.Expansions ? state.OpenPlots + 1 : -1;

        public void Refresh(int i)
        {
            var plot = state.plots[i];
            bool open = state.Unlocked(i), active = plot.kind >= 0;
            var tiles = plot.watered ? watered : dry;
            soil.SetTile(Cell(i), open ? tiles[(i + i / 3) % tiles.Length] : null);
            lastStage[i] = plot.Stage;
            weeds[i].enabled = !open && i != NextLand;
            if (plot.broken && !ruins[i])
                ruins[i] = Art.Place(herbs[i].transform.parent, "Ruined soil " + i, Art.SpiritArt(49), Center(i), new Vector2(1.58f, 1.58f), 6);
            if (ruins[i]) ruins[i].enabled = plot.broken;
            herbs[i].enabled = shades[i].enabled = active;
            if (!active) { glows[i].enabled = false; return; }
            bool young = plot.Progress < SeedlingShare;
            float full = plot.kind < Herbs.Starters ? 1.10f : 1.35f;
            herbs[i].sprite = young ? Art.Seedling(plot.kind) : Art.Crop(plot.kind);
            size[i] = young ? Mathf.Lerp(.5f, .8f, plot.Progress / SeedlingShare) :
                plot.Stage == Stage.Ripe ? full : Mathf.Lerp(.68f, .9f, (plot.Progress - SeedlingShare) / (1 - SeedlingShare)) * full;
            Art.Size(herbs[i], Vector2.one * size[i]);
        }

        public void RefreshAll()
        {
            for (int i = 0; i < herbs.Length; i++) Refresh(i);
            sign.enabled = NextLand >= 0;
            if (!sign.enabled) return;
            var at = Center(NextLand) - Vector2.up * .5f;
            sign.transform.localPosition = at + Vector2.up * .5f;
            sign.sortingOrder = Art.Depth(at.y);
        }

        public void Animate(float time, float wind, float dark, Vector2 player, System.Action<int> onRipe)
        {
            for (int i = 0; i < herbs.Length; i++)
            {
                var plot = state.plots[i];
                if (plot.kind < 0) continue;
                if (plot.Stage != lastStage[i])
                {
                    Refresh(i);
                    if (plot.Stage == Stage.Ripe) onRipe(i);
                }
                else if (plot.Stage == Stage.Growing && Time.frameCount % 30 == i) Refresh(i);
                bool ripe = plot.Stage == Stage.Ripe;
                var pos = Center(i);
                float bob = ripe ? Mathf.Sin(time * 3 + i) * .033f : 0;
                var plant = herbs[i];
                plant.transform.localPosition = pos + Vector2.up * (size[i] * .41f - .36f + bob);
                plant.transform.localRotation = Quaternion.Euler(0, 0, Mathf.Sin((1.9f + wind) * time + i * 3) * (2.4f + 4 * wind));
                float alpha = Mathf.Abs(player.x - pos.x) < .42f && player.y > pos.y - .4f && player.y < pos.y + .7f ? .62f : 1;
                plant.color = Ui.Alpha(plot.Stage == Stage.Dry ? Thirsty : Color.white, alpha);
                // Spirit light: rare plants shine at night, ripe ones a little at any time.
                int rank = (int)Herbs.All[plot.kind].Rank;
                float light = dark * (.10f + .10f * rank) + (ripe ? .05f + .05f * rank + .12f * dark : 0);
                glows[i].enabled = light > .02f && !(plot.Stage == Stage.Dry);
                glows[i].color = Ui.Alpha(Ui.Tone(rank), light * (.85f + .15f * Mathf.Sin(time * 2.3f + i)));
            }
        }
    }
}
