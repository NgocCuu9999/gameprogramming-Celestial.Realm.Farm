using System;
using UnityEditor;
using UnityEngine;

namespace CelestialFarm.Editor
{
    public sealed class ArtImporter : AssetPostprocessor
    {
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
