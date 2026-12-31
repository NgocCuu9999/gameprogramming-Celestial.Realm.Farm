using System.Collections.Generic;
using UnityEngine;

namespace CelestialFarm
{
    public enum Icon
    {
        Leaf, Mushroom, Lotus, Sprout, LeafSeed, MushroomSeed, LotusSeed, Water,
        Stone, Basket, Pill, Wind, Spirit, Fox, Market, Scroll
    }

    public static class Art
    {
        static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();
        static readonly Sprite[] Items = new Sprite[16], HeroFrames = new Sprite[9];
        static Texture2D items, hero;
        static Sprite panel, pill, capsule, circle, heart, shadow, sparkle, petal, ring;

        public static Sprite Whole(string file)
        {
            if (Cache.TryGetValue(file, out Sprite sprite) && sprite) return sprite;
            var t = Resources.Load<Texture2D>("Art/" + file);
            sprite = Sprite.Create(t, new Rect(0, 0, t.width, t.height), Vector2.one * .5f, 100, 0, SpriteMeshType.FullRect);
            sprite.name = file;
            return Cache[file] = sprite;
        }

        public static Sprite Item(Icon icon)
        {
            int index = (int)icon;
            if (Items[index]) return Items[index];
            if (!items) items = Resources.Load<Texture2D>("Art/Items");
            float d = items.width / 4f;
            var bounds = new Rect(index % 4 * d + 2, (3 - index / 4) * d + 2, d - 4, d - 4);
            var sprite = Sprite.Create(items, bounds, Vector2.one * .5f, 310, 0, SpriteMeshType.FullRect);
            sprite.name = icon.ToString();
            return Items[index] = sprite;
        }

        public static Sprite Crop(int index) => Item((Icon)index);
        public static Sprite Seed(int index) => Item((Icon)(4 + index));

        // Foot pivots compensate for the sash and long asymmetric hair in each pose.
        public static Sprite Hero(int row, int frame)
        {
            int index = row * 3 + frame;
            if (HeroFrames[index]) return HeroFrames[index];
            if (!hero) hero = Resources.Load<Texture2D>("Art/Hero");
            int[] centers = { 232, 625, 1014, 224, 611, 1006, 223, 612, 1005 };
            int[] bottom = { 387, 390, 390, 802, 796, 802, 1225, 1228, 1226 };
            var rect = new Rect(centers[index] - 155, hero.height - bottom[index] - 5, 310, 390);
            var s = Sprite.Create(hero, rect, new Vector2(.5f, 5f / 390f), 350, 0, SpriteMeshType.FullRect);
            s.name = "Herbalist " + row + "-" + frame;
            return HeroFrames[index] = s;
        }

        static Sprite Shape(string name, int size, System.Func<float,float,float> mask, float border = 0)
        {
            var t = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = name, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp
            };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = (x + .5f) * 2f / size - 1, v = (y + .5f) * 2f / size - 1;
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(255 * Mathf.Clamp01(mask(u, v))));
            }
            t.SetPixels32(pixels);
            t.Apply(false, true);
            var s = Sprite.Create(t, new Rect(0, 0, size, size), Vector2.one * .5f, size, 0,
                SpriteMeshType.FullRect, Vector4.one * border);
            s.name = name;
            return s;
        }

        static Sprite Round(int size, float radius)
        {
            return Shape("Corner " + size, size, (u, v) =>
            {
                float dx = Mathf.Max(0, Mathf.Abs(u) - 1 + radius);
                float dy = Mathf.Max(0, Mathf.Abs(v) - 1 + radius);
                return .5f + (radius - Mathf.Sqrt(dx * dx + dy * dy)) * size * .5f;
            }, Mathf.Ceil(radius * size * .5f));
        }

        public static Sprite Panel => panel ? panel : panel = Round(64, .62f);
        public static Sprite Pill => pill ? pill : pill = Round(24, .7f);
        public static Sprite Capsule => capsule ? capsule : capsule = Round(64, 1);
        public static Sprite Circle => circle ? circle : circle = Shape("Circle", 96,
            (u, v) => (1 - Mathf.Sqrt(u * u + v * v)) * 48);
        public static Sprite Shadow => shadow ? shadow : shadow = Shape("Shadow", 72,
            (u, v) => Mathf.SmoothStep(0, 1, (1 - (u * u + v * v)) * 1.7f));
        public static Sprite Ring => ring ? ring : ring = Shape("Ring", 256, (u, v) =>
        {
            float distance = Mathf.Sqrt(u * u + v * v);
            return Mathf.Max(0, 1 - Mathf.Abs(distance - .95f) * 56) +
                   .35f * Mathf.Max(0, 1 - Mathf.Abs(distance - .90f) * 80);
        });
        public static Sprite Sparkle => sparkle ? sparkle : sparkle = Shape("Starlight", 48, (u, v) =>
            (1 - Mathf.Pow(Mathf.Abs(u), .5f) - Mathf.Pow(Mathf.Abs(v), .5f)) * 24);
        public static Sprite Petal => petal ? petal : petal = Shape("Blossom", 32, (u, v) =>
            (1 - u * u - v * v * 4 - Mathf.Abs(u) * .25f) * 20);
        public static Sprite Heart => heart ? heart : heart = Shape("Heart", 64, (u, v) =>
        {
            v = v * 1.27f + .11f;
            u *= 1.18f;
            float d = u * u + v * v - .79f;
            return .5f + (u * u * v * v * v - d * d * d) * 100;
        });

        public static Color ColorOf(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out Color c);
            return c;
        }

        public static SpriteRenderer Place(Transform parent, string name, Sprite sprite, Vector2 position,
            Vector2 size, int order, Color? color = null)
        {
            var obj = new GameObject(name, typeof(SpriteRenderer));
            obj.transform.SetParent(parent, false);
            obj.transform.localPosition = position;
            var r = obj.GetComponent<SpriteRenderer>();
            r.sprite = sprite;
            r.sortingOrder = order;
            r.color = color ?? Color.white;
            Size(r, size);
            return r;
        }

        public static void Size(SpriteRenderer renderer, Vector2 size)
        {
            Vector3 original = renderer.sprite.bounds.size;
            renderer.transform.localScale = new Vector3(size.x / original.x, size.y / original.y, 1);
        }
    }
}
