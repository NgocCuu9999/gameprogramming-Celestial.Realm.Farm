using UnityEngine;

namespace CelestialFarm
{
    public enum Motion { Spin, Pulse, Steam }

    // Small life for the scenery: the turning rift, glowing crystals, steam over the furnace and the incense.
    public sealed class Ornament : MonoBehaviour
    {
        public Motion motion;
        public float rate = 1;
        const int Puffs = 5;
        SpriteRenderer[] puffs;
        GardenController game;
        Station place;
        Vector3 scale;
        float time;

        void Start()
        {
            game = FindFirstObjectByType<GardenController>();
            place = GetComponentInParent<Station>();
            scale = transform.localScale;
            if (motion != Motion.Steam) return;
            puffs = new SpriteRenderer[Puffs];
            for (int i = 0; i < Puffs; i++)
                puffs[i] = Art.Place(transform, "Puff", Art.Glow, Vector2.zero, Vector2.one * .5f, Art.Depth(transform.position.y) + 40, Color.clear);
        }

        void Update()
        {
            if (game && game.Paused) return;
            time += Time.deltaTime * rate;
            if (motion == Motion.Spin) transform.localRotation = Quaternion.Euler(0, 0, time * 60);
            else if (motion == Motion.Pulse) transform.localScale = scale * (1 + .035f * Mathf.Sin(time * 2.4f));
            else
                for (int i = 0; i < Puffs; i++)
                {
                    float t = Mathf.Repeat(time * .35f + (float)i / Puffs, 1);
                    puffs[i].transform.localPosition = new Vector3(Mathf.Sin(t * 5 + i) * .12f * (1 + t), t * 1.1f, 0);
                    puffs[i].transform.localScale = Vector3.one * Mathf.Lerp(.16f, .55f, t);
                    // Dark smoke comes out of a broken furnace.
                    puffs[i].color = Ui.Alpha(place && place.Broken ? Art.ColorOf("3A3440") : Art.ColorOf("F1F5EE"), .5f * Mathf.Sin(t * Mathf.PI));
                }
        }
    }
}
