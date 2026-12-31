using System;
using UnityEditor;
using UnityEngine;

namespace CelestialFarm.Editor
{
    public sealed class ArtImporter : AssetPostprocessor
    {
        public override uint GetVersion() => 2;

        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Resources/Art/", StringComparison.Ordinal)) return;
            var texture = (TextureImporter)assetImporter;
            bool backdrop = assetPath.EndsWith("/Dawn.png") || assetPath.EndsWith("/Garden.png");
            texture.textureType = backdrop ? TextureImporterType.Sprite : TextureImporterType.Default;
            if (backdrop)
            {
                texture.spriteImportMode = SpriteImportMode.Single;
                texture.spritePixelsPerUnit = 104.5f;
            }
            texture.npotScale = TextureImporterNPOTScale.None;
            texture.mipmapEnabled = false;
            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.alphaIsTransparency = true;
            texture.textureCompression = TextureImporterCompression.Uncompressed;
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
            if (!assetPath.EndsWith("ThanhAm.wav", StringComparison.Ordinal)) return;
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
