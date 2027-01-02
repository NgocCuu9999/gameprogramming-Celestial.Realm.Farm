using System;
using UnityEditor;
using UnityEngine;

namespace CelestialFarm.Editor
{
    // Import settings follow from the folder and the name, so a new picture never needs manual setup.
    public sealed class ArtImporter : AssetPostprocessor
    {
        public const string Props = "Assets/Art/Props/";
        public const float PropScale = 104;

        public override uint GetVersion() => 4;

        void OnPreprocessTexture()
        {
            bool prop = assetPath.StartsWith(Props, StringComparison.Ordinal);
            if (!prop && !assetPath.StartsWith("Assets/Resources/Art/", StringComparison.Ordinal)) return;
            var texture = (TextureImporter)assetImporter;
            bool garden = assetPath.EndsWith("/Garden.png"), summit = assetPath.EndsWith("/Summit.png");
            bool backdrop = garden || summit || assetPath.EndsWith("/Dawn.png");
            bool sheet = assetPath.Contains("/Herbs") || assetPath.EndsWith("/Icons.png") || assetPath.EndsWith("/Spirits.png");
            texture.textureType = backdrop || prop ? TextureImporterType.Sprite : TextureImporterType.Default;
            if (backdrop || prop)
            {
                texture.spriteImportMode = SpriteImportMode.Single;
                texture.spritePixelsPerUnit = prop ? PropScale : 104.5f;
                var settings = new TextureImporterSettings();
                texture.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                // Scenery is placed by the point where it touches the ground.
                settings.spriteAlignment = (int)(prop ? SpriteAlignment.BottomCenter : SpriteAlignment.Center);
                texture.SetTextureSettings(settings);
            }
            texture.maxTextureSize = 4096;
            texture.npotScale = TextureImporterNPOTScale.None;
            // The valley is also drawn as the small map, and herbs from field size down to a button.
            texture.mipmapEnabled = garden || sheet;
            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.alphaIsTransparency = true;
            texture.textureCompression = garden || summit || sheet ? TextureImporterCompression.CompressedHQ : TextureImporterCompression.Uncompressed;
        }

        // The lettering came with a faint haze that stops in a hard line at the top of the picture.
        // It is trimmed while importing, so the original PNG stays exactly as it was created.
        void OnPostprocessTexture(Texture2D texture)
        {
            if (!assetPath.EndsWith("/Art/Logo.png", StringComparison.Ordinal)) return;
            const float haze = 48, solid = 250;
            var pixels = texture.GetPixels32();
            for (int i = 0; i < pixels.Length; i++)
                pixels[i].a = (byte)(255 * Mathf.Clamp01((pixels[i].a - haze) / (solid - haze)));
            texture.SetPixels32(pixels);
            texture.Apply(false);
        }

        void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith("Assets/Resources/Audio/", StringComparison.Ordinal)) return;
            var music = (AudioImporter)assetImporter;
            var settings = music.defaultSampleSettings;
            settings.loadType = AudioClipLoadType.CompressedInMemory;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = .72f;
            settings.preloadAudioData = true;
            music.defaultSampleSettings = settings;
        }
    }
}
