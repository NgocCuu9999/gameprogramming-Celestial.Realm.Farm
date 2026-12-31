using UnityEngine;

namespace CelestialFarm
{
    [RequireComponent(typeof(Camera))]
    public sealed class Landscape : MonoBehaviour
    {
        Camera view;
        float previousAspect;
        SpriteRenderer[] motes;
        Vector3[] origin;
        [SerializeField] bool garden;
        public bool Garden { set => garden = value; }
        public bool Frozen { get; set; }
        float time;

        void Awake()
        {
            view = GetComponent<Camera>();
            Fit();
            motes = new SpriteRenderer[garden ? 39 : 59];
            origin = new Vector3[motes.Length];
            var rng = new System.Random(71);
            var holder = new GameObject("Blossoms and fireflies").transform;
            for (int i = 0; i < motes.Length; i++)
            {
                bool pink = i % 3 == 0;
                origin[i] = new Vector3((float)rng.NextDouble() * 16 - 8, (float)rng.NextDouble() * 9 - 4.5f, 0);
                float size = (float)rng.NextDouble() * .105f + (pink ? .065f : .025f);
                motes[i] = Art.Place(holder, pink ? "Petal" : "Light", pink ? Art.Petal : Art.Sparkle,
                    origin[i], Vector2.one * size, 450, pink ? Art.ColorOf("FFBCC5") : Ui.LightGold);
            }
        }

        void Fit()
        {
            previousAspect = view.aspect;
            view.orthographicSize = Mathf.Max(4.5f, 8f / view.aspect);
        }

        void Update()
        {
            if (!Mathf.Approximately(previousAspect, view.aspect)) Fit();
            if (Frozen) return;
            time += Time.deltaTime;
            for (int i = 0; i < motes.Length; i++)
            {
                bool pink = i % 3 == 0;
                float t = time * (.45f + .08f * (i % 7));
                float dx = pink ? -t * .42f + Mathf.Sin(t + i) * .51f : .12f * Mathf.Sin(t * 2 + i);
                float dy = pink ? -t * .48f : t * .12f;
                float x = Mathf.Repeat(origin[i].x + 8 + dx, 16) - 8;
                float y = Mathf.Repeat(origin[i].y + 4.5f + dy, 9) - 4.5f;
                var sprite = motes[i];
                sprite.transform.position = new Vector3(x, y, 0);
                sprite.transform.rotation = Quaternion.Euler(0, 0, t * 85 + i * 53);
                float fade = Mathf.Clamp01(Mathf.Min(8 - Mathf.Abs(x), 4.5f - Mathf.Abs(y)) * 3);
                sprite.color = Ui.Alpha(sprite.color, fade * (pink ? .9f : .5f + .42f * Mathf.Sin(3 * t + i)));
            }
        }
    }
}
