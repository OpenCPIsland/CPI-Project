using UnityEditor;
using UnityEngine;

internal static class LightmapTexturePostProcessor
{
    private const int LightmapTextureSize = 1024;

    internal static void SetLightmapTextureSize()
    {
        foreach (LightmapData lightmap in LightmapSettings.lightmaps)
        {
            SetTextureSize(lightmap.lightmapColor, true);
            SetTextureSize(lightmap.lightmapDir, false);
            SetTextureSize(lightmap.shadowMask, false);
        }
    }

    private static void SetTextureSize(Texture texture, bool isHdr)
    {
        if (texture == null)
        {
            return;
        }

        string assetPath = AssetDatabase.GetAssetPath(texture);
        TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer == null)
        {
            return;
        }

        bool needsReimport = importer.maxTextureSize != LightmapTextureSize
            || importer.mipmapEnabled
            || importer.textureCompression != TextureImporterCompression.CompressedHQ
            || importer.filterMode != FilterMode.Trilinear
            || importer.anisoLevel != 16;

        importer.maxTextureSize = LightmapTextureSize;
        importer.mipmapEnabled = false;
        importer.textureCompression = TextureImporterCompression.CompressedHQ;
        importer.filterMode = FilterMode.Trilinear;
        importer.anisoLevel = 16;

        if (isHdr)
        {
            needsReimport |= SetHdrPlatformOverride(importer, "Android", TextureImporterFormat.RGB9E5);
            needsReimport |= SetHdrPlatformOverride(importer, "iPhone", TextureImporterFormat.RGB9E5);
        }

        if (needsReimport)
        {
            importer.SaveAndReimport();
        }
    }

    private static bool SetHdrPlatformOverride(TextureImporter importer, string platform, TextureImporterFormat format)
    {
        TextureImporterPlatformSettings settings = importer.GetPlatformTextureSettings(platform);
        if (settings.overridden
            && settings.format == format
            && settings.compressionQuality == 100)
        {
            return false;
        }

        settings.overridden = true;
        settings.format = format;
        settings.compressionQuality = 100;
        importer.SetPlatformTextureSettings(settings);
        return true;
    }
}