using System.Collections.Generic;
using UnityEngine;

namespace CelestialFarm
{
    public enum Icon
    {
        Leaf, Mushroom, Lotus, Sprout, LeafSeed, MushroomSeed, LotusSeed, Water,
        Stone, Basket, Pill, Wind, Spirit, Fox, Market, Scroll
    }

    // Same order as ICONS in ArtSource/draw/icons.py. The first eight match Weather, the next four Season.
    public enum Glyph
    {
        Clear, Cloudy, Rain, Storm, Mist, Heat, Gale, Snow, Spring, Summer, Autumn, Winter, Sun, Moon,
        Body, Power, Guard, Agility, Insight, Root, Book, Cauldron, Fountain, Meditate, Orders, Sky, Monster,
        Star, Essence, Sword, Lock, Pouch, Shovel, Gift, Crown, Arrow, Plus, Ride, Volley, Double
    }

    public static class Art
    {
        static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();
        static readonly Sprite[] Items = new Sprite[16], HeroFrames = new Sprite[9];
        static Texture2D items, hero;
        static readonly Sprite[] Cells = new Sprite[256], Glyphs = new Sprite[40];
        static readonly Texture2D[] Pages = new Texture2D[4];
        static Texture2D glyphs;
        static Sprite panel, pill, capsule, circle, shadow, sparkle, petal, ring, dangerRing, glow, streak, flake, dot, cloud, eye, menu, drop;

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

        // The four Herbs pages hold 8 x 8 pictures each: 200 herbs, 12 seedlings, 11 monsters, 8 animals with two frames.
        const int SeedlingCell = 200, MonsterCell = SeedlingCell + Herbs.Families, AnimalCell = MonsterCell + 11;

        static Sprite Cell(int index)
        {
            if (Cells[index]) return Cells[index];
            int page = index / 64;
            if (!Pages[page]) Pages[page] = Resources.Load<Texture2D>("Art/Herbs" + page);
            float d = Pages[page].width / 8f;
            var sprite = Sprite.Create(Pages[page], new Rect(index % 8 * d, (7 - index % 64 / 8) * d, d, d), Vector2.one * .5f, d, 0, SpriteMeshType.FullRect);
            sprite.name = "Cell " + index;
            return Cells[index] = sprite;
        }

        static readonly Sprite[] Valley = new Sprite[24], Spirits = new Sprite[64];
        static Texture2D valleySheet, spiritSheet;
        static Sprite SheetCell(string sheet, ref Texture2D texture, Sprite[] cells, int index)
        {
            if (cells[index]) return cells[index];
            if (!texture) texture = Resources.Load<Texture2D>("Art/" + sheet);
            float d = texture.width / 8f;
            var area = new Rect(index % 8 * d, texture.height - (index / 8 + 1) * d, d, d);
            var sprite = Sprite.Create(texture, area, Vector2.one * .5f, d, 0, SpriteMeshType.FullRect);
            sprite.name = sheet + " " + index;
            return cells[index] = sprite;
        }

        public static Sprite SpiritArt(int index) => SheetCell("Spirits", ref spiritSheet, Spirits, index);
        public static Sprite Crop(int kind) => kind >= Herbs.Classic ? SheetCell("HerbsValley", ref valleySheet, Valley, kind - Herbs.Classic) :
            kind < Herbs.Starters ? Item((Icon)kind) : Cell(kind - Herbs.Starters);
        public static Sprite Seedling(int kind) => kind < 2 ? Item(Icon.Sprout) : Cell(SeedlingCell + Herbs.All[kind].Seedling);
        public static Sprite Monster(int species) => species == 0 ? Item(Icon.Spirit) : Cell(MonsterCell + species - 1);
        public static Sprite Portrait(Foe foe) => foe.boss > 0 ? SpiritArt(23 + foe.boss) : Monster(foe.species);
        public static Sprite Animal(int animal, int frame) => Cell(AnimalCell + animal * 2 + frame);

        public static Sprite Symbol(Glyph glyph)
        {
            int index = (int)glyph;
            if (Glyphs[index]) return Glyphs[index];
            if (!glyphs) glyphs = Resources.Load<Texture2D>("Art/Icons");
            float d = glyphs.width / 8f;
            var sprite = Sprite.Create(glyphs, new Rect(index % 8 * d, glyphs.height - (index / 8 + 1) * d, d, d), Vector2.one * .5f, d, 0, SpriteMeshType.FullRect);
            sprite.name = glyph.ToString();
            return Glyphs[index] = sprite;
        }

        // One picture for each power of a realm: the same on its page, in the quick bar and among the running effects.
        static readonly Glyph[] Powers = { Glyph.Ride, Glyph.Volley, Glyph.Double, Glyph.Sky, Glyph.Root, Glyph.Monster, Glyph.Essence, Glyph.Storm, Glyph.Moon, Glyph.Crown };
        public static Sprite Gift(Rite rite) => rite == Rite.Union ? SpiritArt(0) : Symbol(Powers[(int)rite]);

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
        // The iris and eyelids stay legible at the size of a single toolbar key.
        public static Sprite Eye => eye ? eye : eye = Shape("Eye", 96, (u, v) =>
        {
            float lid = .59f - .68f * u * u;
            float rim = .081f - Mathf.Abs(Mathf.Abs(v) - lid);
            float iris = .29f - Mathf.Sqrt(u * u + v * v);
            return .5f + Mathf.Max(iris, Mathf.Min(lid + .018f, rim)) * 48;
        });
        public static Sprite Menu => menu ? menu : menu = Shape("Menu", 96, (u, v) =>
        {
            float x = Mathf.Abs(Mathf.Abs(u) - .47f), y = Mathf.Abs(Mathf.Abs(v) - .47f);
            return .5f + (.155f - new Vector2(Mathf.Max(x - .20f, 0), Mathf.Max(y - .20f, 0)).magnitude) * 48;
        });
        public static Sprite Drop => drop ? drop : drop = Shape("Water drop", 48, (u, v) =>
        {
            // A round lower half and two tangents meeting at the tip.
            float edge = v > 0 ? .53f * (.96f - v) - Mathf.Abs(u) :
                .58f - Mathf.Sqrt(u * u + (v + .27f) * (v + .27f));
            return .5f + edge * 24;
        });
        public static Sprite Shadow => shadow ? shadow : shadow = Shape("Shadow", 72,
            (u, v) => Mathf.SmoothStep(0, 1, (1 - (u * u + v * v)) * 1.7f));
        public static Sprite Ring => ring ? ring : ring = Shape("Ring", 256, (u, v) =>
        {
            float distance = Mathf.Sqrt(u * u + v * v);
            return Mathf.Max(0, 1 - Mathf.Abs(distance - .95f) * 56) +
                   .35f * Mathf.Max(0, 1 - Mathf.Abs(distance - .90f) * 80);
        });
        // Thick edge and moving inner dashes stay readable on a dark garden in a small window.
        public static Sprite DangerRing => dangerRing ? dangerRing : dangerRing = Shape("Hazard", 256, (u, v) =>
        {
            float radius = Mathf.Sqrt(u * u + v * v);
            float rim = (1 - Mathf.Abs(radius - .95f) * 29) * 2.15f;
            float tick = Mathf.Cos(Mathf.Atan2(v, u) * 24) > -.1f ? (1 - Mathf.Abs(radius - .84f) * 25) * 1.4f : 0;
            return Mathf.Max(0, rim, tick);
        });
        public static Sprite Sparkle => sparkle ? sparkle : sparkle = Shape("Starlight", 48, (u, v) =>
            (1 - Mathf.Pow(Mathf.Abs(u), .5f) - Mathf.Pow(Mathf.Abs(v), .5f)) * 24);
        public static Sprite Petal => petal ? petal : petal = Shape("Blossom", 32, (u, v) =>
            (1 - u * u - v * v * 4 - Mathf.Abs(u) * .25f) * 20);
        public static Sprite Glow => glow ? glow : glow = Shape("Glow", 128, (u, v) =>
        {
            float r = Mathf.Clamp01(1 - Mathf.Sqrt(u * u + v * v));
            return r * r * (3 - 2 * r);
        });
        public static Sprite Streak => streak ? streak : streak = Shape("Streak", 32, (u, v) =>
            (1 - Mathf.Abs(u) * 9) * (1 - Mathf.Abs(v)) * 1.6f);
        public static Sprite Flake => flake ? flake : flake = Shape("Flake", 32, (u, v) =>
        {
            float r = Mathf.Sqrt(u * u + v * v), a = Mathf.Atan2(v, u) * 3 / Mathf.PI;
            return Mathf.Max((.34f - r) * 12, (1 - r) * 6 * (1 - Mathf.Abs(a - Mathf.Round(a)) * r * 13));
        });
        // A bank of storm cloud, wide discs that melt into each other. Drawn about twice as wide as high.
        static readonly Vector3[] Puffs =
        {
            new Vector3(-.58f, -.18f, .40f), new Vector3(-.26f, .16f, .52f), new Vector3(.20f, .24f, .56f), new Vector3(.60f, -.08f, .38f),
            new Vector3(-.02f, -.24f, .60f), new Vector3(.38f, -.30f, .44f), new Vector3(-.40f, -.34f, .42f)
        };
        public static Sprite Cloud => cloud ? cloud : cloud = Shape("Cloud", 160, (u, v) =>
        {
            float solid = 0;
            foreach (var puff in Puffs)
            {
                float d = Mathf.Sqrt((u - puff.x) * (u - puff.x) + (v - puff.y) * (v - puff.y)) / puff.z;
                solid = Mathf.Max(solid, Mathf.SmoothStep(0, 1, (1 - d) * 2.6f));
            }
            return solid;
        });
        public static Sprite Dot => dot ? dot : dot = Shape("Dot", 4, (u, v) => 1);

        // One shared material per shader file in Resources/Shaders.
        static readonly Dictionary<string, Material> Materials = new Dictionary<string, Material>();
        public static Material Paint(string shader)
        {
            if (Materials.TryGetValue(shader, out Material material) && material) return material;
            return Materials[shader] = new Material(Resources.Load<Shader>("Shaders/" + shader)) { name = shader };
        }

        // Higher on the screen means further away. Everything that stands on the ground is sorted this way.
        public static int Depth(float y) => 500 - Mathf.RoundToInt(y * 20);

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
