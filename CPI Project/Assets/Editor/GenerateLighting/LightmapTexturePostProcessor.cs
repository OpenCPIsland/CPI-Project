using UnityEditor;
using UnityEngine;

internal static class LightmapTexturePostProcessor
{
    private const int LightmapTextureSize = 2048;

    [InitializeOnLoadMethod]
    private static void RegisterBakeCallback()
    {
        Lightmapping.bakeCompleted -= SetLightmapTextureSize;
        Lightmapping.bakeCompleted += SetLightmapTextureSize;
    }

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
            needsReimport |= assetPath.EndsWith(".exr", System.StringComparison.OrdinalIgnoreCase)
                && LightmapExrCompactor.Compact(assetPath);
        }

        if (needsReimport)
        {
            importer.SaveAndReimport();
        }
    }
}