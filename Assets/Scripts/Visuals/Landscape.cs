using UnityEngine;

namespace CelestialFarm
{
    // The camera. Menus show one still picture, the garden is larger than the screen and scrolls with the player.
    [RequireComponent(typeof(Camera))]
    public sealed class Landscape : MonoBehaviour
    {
        public const float Width = 28.249f, Height = 16;
        // The middle of the second painting, a little above the tribulation altar. Up there the camera stands still.
        public static readonly Vector2 Summit = new Vector2(Tribulation.AltarX, Tribulation.AltarY + .8f);
        [SerializeField] bool garden;
        public bool Garden { set => garden = value; }
        public bool Frozen { get; set; }
        public Transform Target { get; set; }
        public Camera View { get; private set; }
        public Vector2 HalfView => new Vector2(View.orthographicSize * View.aspect, View.orthographicSize);
        public Vector2 Center => transform.position;
        bool Above => Target && Target.position.x > Width;
        float previousAspect, time, shake;
        SpriteRenderer[] motes;
        Vector3[] origin;

        void Awake()
        {
            View = GetComponent<Camera>();
            gameObject.AddComponent<Limiter>();        // the camera also carries the listener
            Fit();
            motes = new SpriteRenderer[garden ? 30 : 59];
            origin = new Vector3[motes.Length];
            var rng = new System.Random(71);
            var holder = new GameObject("Blossoms and fireflies").transform;
            for (int i = 0; i < motes.Length; i++)
            {
                bool pink = i % 3 == 0;
                origin[i] = new Vector3((float)rng.NextDouble() * 16, (float)rng.NextDouble() * 9, 0);
                float size = (float)rng.NextDouble() * .105f + (pink ? .065f : .025f);
                motes[i] = Art.Place(holder, pink ? "Petal" : "Light", pink ? Art.Petal : Art.Sparkle,
                    origin[i], Vector2.one * size, 4000, pink ? Art.ColorOf("FFBCC5") : Ui.LightGold);
            }
        }

        // The garden shows as much as the interface has room for, 100 layout units to one unit of the world.
        // A menu fills the window with its picture and lets the rest of it run over the edge.
        void Fit()
        {
            previousAspect = View.aspect;
            View.orthographicSize = garden ? Mathf.Max(Ui.Height, Ui.Narrow / View.aspect) / 200 : Mathf.Min(4.5f, 8 / View.aspect);
        }

        // Follows the camera, so a click hits the same plot in a window of any shape.
        public Vector2 ToWorld(Vector2 screen) => View.ScreenToWorldPoint(screen);
        public bool Sees(Vector2 point, float margin = 1) => Mathf.Abs(point.x - Center.x) < HalfView.x + margin &&
            Mathf.Abs(point.y - Center.y) < HalfView.y + margin;

        public void Shake(float strength) => shake = Mathf.Max(shake, strength);

        Vector3 Goal()
        {
            if (Above) return new Vector3(Summit.x, Summit.y, -10);
            Vector2 half = HalfView, p = Target ? (Vector2)Target.position + Vector2.up * .3f : Vector2.zero;
            // A short walk along the middle path keeps both rows of beds clear of the top and bottom tools.
            if (garden && Target) p.y = Mathf.MoveTowards(p.y, -1.32f, 1f);
            float x = Mathf.Max(0, Width / 2 - half.x), y = Mathf.Max(0, Height / 2 - half.y);
            return new Vector3(Mathf.Clamp(p.x, -x, x), Mathf.Clamp(p.y, -y, y), -10);
        }

        public void Snap() => transform.position = Goal();

        void LateUpdate()
        {
            if (!Mathf.Approximately(previousAspect, View.aspect))
            {
                Fit();
                if (garden && Target) Snap();
            }
            if (garden && Target)
            {
                var goal = Goal();
                var next = Vector3.Lerp(transform.position, goal, 1 - Mathf.Exp(-7 * Time.deltaTime));
                if (shake > 0 && !Frozen)
                {
                    shake = Mathf.Max(0, shake - Time.deltaTime * .5f);
                    next += (Vector3)(Random.insideUnitCircle * shake);
                }
                transform.position = (goal - next).sqrMagnitude < 1e-6f ? goal : next;
            }
            if (Frozen) return;
            time += Time.deltaTime;
            Vector2 half = HalfView;
            bool above = Above;
            for (int i = 0; i < motes.Length; i++)
            {
                bool pink = i % 3 == 0;
                float t = time * (.45f + .08f * (i % 7));
                float dx = pink ? -t * .42f + Mathf.Sin(t + i) * .51f : .12f * Mathf.Sin(t * 2 + i);
                float dy = pink ? -t * .48f : t * .12f;
                // Wrapped around the view, so the garden needs no more of them than the menu.
                float x = Mathf.Repeat(origin[i].x + dx - Center.x + half.x, half.x * 2) - half.x;
                float y = Mathf.Repeat(origin[i].y + dy - Center.y + half.y, half.y * 2) - half.y;
                var sprite = motes[i];
                // No tree reaches up to the altar, so no petals fall there.
                sprite.enabled = !pink || !above;
                sprite.transform.position = new Vector3(Center.x + x, Center.y + y, 0);
                sprite.transform.rotation = Quaternion.Euler(0, 0, t * 85 + i * 53);
                float fade = Mathf.Clamp01(Mathf.Min(half.x - Mathf.Abs(x), half.y - Mathf.Abs(y)) * 3);
                sprite.color = Ui.Alpha(sprite.color, fade * (pink ? .9f : .5f + .42f * Mathf.Sin(3 * t + i)));
            }
        }
    }
}
