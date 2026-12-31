using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace CelestialFarm.Editor
{
    // Generate the little stepped soil mounds directly at the same scale as the farm grid.
    // A tile stores its own pixel texture and sprite so nobody needs a paint program to rebuild it.
    internal static class SoilArt
    {
        const int Width = 80, Height = 66;
        static Color32[] Palette(string hex)
        {
            return Array.ConvertAll(hex.Split(' '), color => (Color32)Art.ColorOf(color));
        }

        public static Tile Create(bool wet, int variant)
        {
            string name = (wet ? "Watered" : "Loam") + variant;
            string path = "Assets/Tiles/" + name + ".asset";
            var tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
            if (tile) return tile;
            var rng = new System.Random(45 + variant * 7);
            var colors = Palette(wet
                ? "4E382C 553226 693E2B 774631 885336 965D3F AC7550 B78456 A8CEE0"
                : "62391F 754526 92542F B76936 C98043 DA914B EEA95F F6BE6B FAD486");
            var t = new Texture2D(Width, Height, TextureFormat.RGBA32, false)
            {
                name = name, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp
            };
            var pixels = new Color32[Width * Height];
            int[] top = new int[Width], lower = new int[Width], left = new int[Height], right = new int[Height];
            for (int x = 0; x < Width; x++)
            {
                top[x] = x % 4 == 0 ? rng.Next(0, 3) : top[x - 1];
                lower[x] = x % 5 == 0 ? rng.Next(0, 3) : lower[x - 1];
            }
            for (int y = 0; y < Height; y++)
            {
                left[y] = y % 5 == 0 ? rng.Next(0, 2) : left[y - 1];
                right[y] = y % 4 == 0 ? rng.Next(0, 3) : right[y - 1];
                for (int x = 0; x < Width; x++)
                {
                    int dx = Math.Min(x - left[y], Width - x - 1 - right[y]);
                    int dy = Math.Min(y - lower[x], Height - y - 1 - top[x]);
                    int edge = Math.Min(Math.Min(dx, dy), (dx + dy - 9) / 2);
                    if (edge < 1) continue;
                    int c = 4;
                    if (edge <= 2) c = 0;
                    else if (edge <= 4) c = y < 13 ? 1 : 3;
                    else if (edge <= 6) c = y < 14 ? 2 : 6;
                    else if (edge <= 8) c = y < 15 ? 3 : 5;
                    else if ((y + (int)(1.6f * Mathf.Sin(.15f * x + variant))) % 13 <= 2) c = 3;
                    else if (y % 13 > 10) c = 5;
                    if (edge > 3 && rng.NextDouble() < .115f) c += rng.Next(2) * 2 - 1;
                    pixels[x + y * Width] = colors[Math.Max(0, Math.Min(7, c))];
                }
            }
            for (int i = 0; i < 68; i++)
            {
                int x = rng.Next(8, Width - 11), y = rng.Next(9, Height - 8);
                int index = x + y * Width;
                int c = rng.Next(3) == 0 ? 6 : 3;
                pixels[index] = colors[c - 1];
                pixels[index + 1] = colors[c - 1];
                pixels[index + Width] = colors[c];
                pixels[index + Width + 1] = colors[c + 1];
                if (i % 4 == 0) pixels[index + Width + 2] = colors[c];
                if (wet && i % 8 == 0) pixels[index + Width + 1] = colors[8];
            }
            t.SetPixels32(pixels);
            t.Apply();
            tile = ScriptableObject.CreateInstance<Tile>();
            tile.name = name;
            tile.colliderType = Tile.ColliderType.None;
            var sprite = Sprite.Create(t, new Rect(0, 0, Width, Height), Vector2.one * .5f, 50, 0, SpriteMeshType.FullRect);
            sprite.name = name;
            tile.sprite = sprite;
            AssetDatabase.CreateAsset(tile, path);
            AssetDatabase.AddObjectToAsset(t, tile);
            AssetDatabase.AddObjectToAsset(sprite, tile);
            EditorUtility.SetDirty(tile);
            return tile;
        }
    }
}
