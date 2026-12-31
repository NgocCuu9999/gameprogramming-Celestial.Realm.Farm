using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace CelestialFarm.Editor
{
    // A lotus of overlapping mathematical petals for the application icon.
    static class AppIcon
    {
        const string Path = "Assets/Prefabs/LotusIcon.png";
        public static void Install()
        {
            if (!File.Exists(Path))
            {
                const int n = 256;
                var texture = new Texture2D(n, n, TextureFormat.RGBA32, false);
                Color deep = Art.ColorOf("07373D"), jade = Art.ColorOf("1F806B"), blue = Art.ColorOf("37D8EF");
                Color mint = Art.ColorOf("BCFFDB"), gold = Art.ColorOf("FFD477");
                for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    float x = (i + .5f) / 128 - 1, y = (j + .5f) / 128 - 1;
                    float r = Mathf.Sqrt(x * x + y * y);
                    var color = r > .98f ? Color.clear : r > .944f || Mathf.Abs(r - .885f) < .009f ? gold :
                        Color.Lerp(deep, jade, Mathf.Clamp01(1 - r));
                    for (int k = 3; k >= 0; k--)
                    {
                        float angle = k * .52f;
                        float a = Mathf.Abs(x) * Mathf.Sin(angle) + (y + .35f) * Mathf.Cos(angle);
                        float b = Mathf.Abs(x) * Mathf.Cos(angle) - (y + .35f) * Mathf.Sin(angle);
                        float u = a / (1.06f - .12f * k);
                        if (u < 0 || u > 1) continue;
                        float radius = Mathf.Pow(Mathf.Sin(u * Mathf.PI), .86f) * .22f;
                        if (Mathf.Abs(b) < radius)
                            color = radius - Mathf.Abs(b) < .026f ? deep :
                                Color.Lerp(k == 3 ? jade : blue, mint, u * .78f + b);
                    }
                    if (Mathf.Abs(x) + 1.8f * Mathf.Abs(y + .46f) < .18f) color = gold;
                    texture.SetPixel(i, j, color);
                }
                texture.Apply();
                File.WriteAllBytes(Path, texture.EncodeToPNG());
                Object.DestroyImmediate(texture);
                AssetDatabase.ImportAsset(Path, ImportAssetOptions.ForceSynchronousImport);
                var importer = (TextureImporter)AssetImporter.GetAtPath(Path);
                importer.textureType = TextureImporterType.Default;
                importer.alphaIsTransparency = true;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(Path);
            var current = PlayerSettings.GetIcons(NamedBuildTarget.Unknown, IconKind.Application);
            if (current.Length == 0 || current[0] != icon)
                PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Application);
        }
    }
}
