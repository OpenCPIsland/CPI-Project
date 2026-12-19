using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class ForceAssetReserialization
{
    const string Menu = "Project/Force Asset Reserialization/";
    const ForceReserializeAssetsOptions Native = ForceReserializeAssetsOptions.ReserializeAssets;
    const ForceReserializeAssetsOptions Meta = ForceReserializeAssetsOptions.ReserializeMetadata;

    [MenuItem(Menu + "All", false, 0)]
    public static void ReserializeAllAssets() => Reserialize(Native, null);

    [MenuItem(Menu + "Unity Assets/Prefabs", false, 20)]
    public static void ReserializePrefabs() => Reserialize(Native, ".prefab");

    [MenuItem(Menu + "Unity Assets/Scenes", false, 21)]
    public static void ReserializeScenes() => Reserialize(Native, ".unity");

    [MenuItem(Menu + "Unity Assets/Materials", false, 22)]
    public static void ReserializeMaterials() => Reserialize(Native, ".mat");

    [MenuItem(Menu + "Unity Assets/Assets (.asset)", false, 23)]
    public static void ReserializeScriptableAssets() => Reserialize(Native, ".asset");

    [MenuItem(Menu + "Unity Assets/Animation Clips", false, 24)]
    public static void ReserializeAnimationClips() => Reserialize(Native, ".anim");

    [MenuItem(Menu + "Unity Assets/Animator Controllers", false, 25)]
    public static void ReserializeAnimatorControllers() => Reserialize(Native, ".controller");

    [MenuItem(Menu + "Unity Assets/Animator Override Controllers", false, 26)]
    public static void ReserializeAnimatorOverrideControllers() => Reserialize(Native, ".overridecontroller");

    [MenuItem(Menu + "Unity Assets/Avatar Masks", false, 27)]
    public static void ReserializeAvatarMasks() => Reserialize(Native, ".mask");

    [MenuItem(Menu + "Unity Assets/Physics Materials", false, 28)]
    public static void ReserializePhysicsMaterials() => Reserialize(Native, ".physicmaterial", ".physicsmaterial");

    [MenuItem(Menu + "Unity Assets/Physics Materials 2D", false, 29)]
    public static void ReserializePhysicsMaterials2D() => Reserialize(Native, ".physicsmaterial2d");

    [MenuItem(Menu + "Unity Assets/Audio Mixers", false, 30)]
    public static void ReserializeAudioMixers() => Reserialize(Native, ".mixer");

    [MenuItem(Menu + "Unity Assets/Cubemaps", false, 35)]
    public static void ReserializeCubemaps() => Reserialize(Native, ".cubemap");

    [MenuItem(Menu + "Unity Assets/Lighting Settings", false, 36)]
    public static void ReserializeLightingSettings() => Reserialize(Native, ".lighting");

    [MenuItem(Menu + "Unity Assets/Lightmap Parameters", false, 37)]
    public static void ReserializeLightmapParameters() => Reserialize(Native, ".giparams");

    [MenuItem(Menu + "Imported Assets/Assembly Definitions", false, 55)]
    public static void ReserializeAssemblyDefinitions() => Reserialize(Meta, ".asmdef");

    [MenuItem(Menu + "Imported Assets/Assembly Definition References", false, 56)]
    public static void ReserializeAssemblyDefinitionReferences() => Reserialize(Meta, ".asmref");

    [MenuItem(Menu + "Imported Assets/Scripts", false, 57)]
    public static void ReserializeScripts() => Reserialize(Meta, ".cs");

    [MenuItem(Menu + "Imported Assets/Textures", false, 58)]
    public static void ReserializeTextures() => Reserialize(Meta, ".png", ".jpg", ".jpeg", ".tga", ".psd", ".tif", ".tiff", ".bmp", ".gif", ".exr", ".hdr", ".iff", ".pict");

    [MenuItem(Menu + "Imported Assets/Models", false, 59)]
    public static void ReserializeModels() => Reserialize(Meta, ".fbx", ".obj", ".dae", ".3ds", ".dxf", ".blend", ".max", ".ma", ".mb");

    [MenuItem(Menu + "Imported Assets/Audio", false, 60)]
    public static void ReserializeAudio() => Reserialize(Meta, ".wav", ".mp3", ".ogg", ".aif", ".aiff", ".flac", ".mod", ".it", ".s3m", ".xm");

    [MenuItem(Menu + "Imported Assets/Video", false, 61)]
    public static void ReserializeVideo() => Reserialize(Meta, ".mp4", ".mov", ".webm", ".avi", ".m4v", ".mpg", ".mpeg", ".ogv", ".wmv", ".asf", ".dv", ".vp8");

    [MenuItem(Menu + "Imported Assets/Fonts", false, 62)]
    public static void ReserializeFonts() => Reserialize(Meta, ".ttf", ".otf", ".ttc", ".dfont", ".fnt");

    [MenuItem(Menu + "Imported Assets/Shaders", false, 63)]
    public static void ReserializeShaders() => Reserialize(Meta, ".shader", ".cginc", ".hlsl", ".compute", ".raytrace");

    [MenuItem(Menu + "Imported Assets/Text Assets", false, 65)]
    public static void ReserializeTextAssets() => Reserialize(Meta, ".txt", ".json", ".xml", ".bytes", ".csv", ".yaml", ".html", ".htm", ".md");

    [MenuItem(Menu + "Imported Assets/Plugins", false, 66)]
    public static void ReserializePlugins() => Reserialize(Meta, ".dll", ".so", ".aar", ".jar", ".a", ".bundle");

    [MenuItem(Menu + "Imported Assets/Input Actions", false, 67)]
    public static void ReserializeInputActions() => Reserialize(Meta, ".inputactions");

    [MenuItem("Assets/Force Reserialize Selected", false, 40)]
    public static void ReserializeSelected()
    {
        HashSet<string> assetSet = new HashSet<string>(StringComparer.Ordinal);
        foreach (string guid in Selection.assetGUIDs)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (AssetDatabase.IsValidFolder(path))
                AddPaths(assetSet, Array.ConvertAll(AssetDatabase.FindAssets("", new[] { path }), AssetDatabase.GUIDToAssetPath));
            else
                AddPaths(assetSet, new[] { path });
        }
        if (assetSet.Count == 0)
            return;
        string[] assets = new string[assetSet.Count];
        assetSet.CopyTo(assets);
        Array.Sort(assets, StringComparer.OrdinalIgnoreCase);
        try
        {
            for (int i = 0; i < assets.Length; i++)
            {
                if (EditorUtility.DisplayCancelableProgressBar(
                    "Force Reserialize Selected",
                    $"{System.IO.Path.GetFileName(assets[i])} ({i + 1}/{assets.Length})",
                    (float)i / assets.Length))
                {
                    break;
                }
                AssetDatabase.ForceReserializeAssets(new[] { assets[i] }, ForceReserializeAssetsOptions.ReserializeAssetsAndMetadata);
            }
            AssetDatabase.SaveAssets();
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }
    }

    [MenuItem("Assets/Force Reserialize Selected", true)]
    private static bool CanReserializeSelected()
    {
        return Selection.assetGUIDs != null && Selection.assetGUIDs.Length > 0;
    }

    private static void Reserialize(ForceReserializeAssetsOptions options, params string[] extensions)
    {
        HashSet<string> filter = extensions == null || extensions.Length == 0
            ? null
            : new HashSet<string>(extensions, StringComparer.OrdinalIgnoreCase);

        HashSet<string> assetSet = new HashSet<string>(StringComparer.Ordinal);
        AddPaths(assetSet, AssetDatabase.GetAllAssetPaths());

        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab");
        for (int i = 0; i < prefabGuids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(prefabGuids[i]);
            if (!string.IsNullOrEmpty(path))
                assetSet.Add(path);
        }

        List<string> assets = new List<string>(assetSet);

        if (assets.Count == 0)
            return;

        try
        {
            Dictionary<string, List<string>> assetsByType = new Dictionary<string, List<string>>();

            for (int i = 0; i < assets.Count; i++)
            {
                string path = assets[i];
                string extension = System.IO.Path.GetExtension(path).ToLowerInvariant();

                if (string.IsNullOrEmpty(extension))
                    extension = "<no extension>";

                if (filter != null && !filter.Contains(extension))
                    continue;

                if (!assetsByType.TryGetValue(extension, out List<string> typeAssets))
                {
                    typeAssets = new List<string>();
                    assetsByType.Add(extension, typeAssets);
                }

                typeAssets.Add(path);
            }

            int total = 0;
            foreach (List<string> list in assetsByType.Values)
                total += list.Count;

            if (total == 0)
                return;

            int processed = 0;

            foreach (KeyValuePair<string, List<string>> type in assetsByType)
            {
                List<string> typeAssets = type.Value;

                if (type.Key == ".prefab")
                    SortPrefabsByNestingDepth(typeAssets);

                for (int i = 0; i < typeAssets.Count; i++)
                {
                    string path = typeAssets[i];

                    if (IsTaskDefinition(path))
                    {
                        processed++;
                        continue;
                    }

                    float progress = (float)processed / total;

                    if (EditorUtility.DisplayCancelableProgressBar(
                        "Force Asset Reserialization",
                        $"Reserializing {type.Key} ({i + 1}/{typeAssets.Count})",
                        progress))
                    {
                        return;
                    }

                    if (type.Key == ".prefab")
                        ReserializePrefab(path);
                    else if (type.Key == ".asmdef")
                        ReserializeAssemblyDefinition(path);
                    else if (type.Key == ".asmref")
                        ReserializeAssemblyDefinitionReference(path);
                    else
                        AssetDatabase.ForceReserializeAssets(
                            new[] { path },
                            options);

                    processed++;
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }
    }

    private static void ReserializePrefab(string path)
    {
        GameObject root = null;
        try
        {
            root = PrefabUtility.LoadPrefabContents(path);
            if (root == null)
                return;

            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                EditorUtility.SetDirty(t.gameObject);
                foreach (Component c in t.GetComponents<Component>())
                    if (c != null)
                        EditorUtility.SetDirty(c);
            }

            PrefabUtility.SaveAsPrefabAsset(root, path, out bool success);
            if (!success)
                Debug.LogWarning($"Force Asset Reserialization: failed to save prefab {path}");
        }
        catch (Exception e)
        {
            Debug.LogError($"Force Asset Reserialization: {path}\n{e}");
        }
        finally
        {
            if (root != null)
                PrefabUtility.UnloadPrefabContents(root);
        }
    }

    [Serializable]
    private class AssemblyDefinitionData
    {
        public string name;
        public string rootNamespace;
        public string[] references = new string[0];
        public string[] includePlatforms = new string[0];
        public string[] excludePlatforms = new string[0];
        public bool allowUnsafeCode;
        public bool overrideReferences;
        public string[] precompiledReferences = new string[0];
        public bool autoReferenced = true;
        public string[] defineConstraints = new string[0];
        public VersionDefine[] versionDefines = new VersionDefine[0];
        public bool noEngineReferences;
    }

    [Serializable]
    private class VersionDefine
    {
        public string name;
        public string expression;
        public string define;
    }

    [Serializable]
    private class AssemblyDefinitionReferenceData
    {
        public string reference;
    }

    private static void ReserializeAssemblyDefinition(string path)
    {
        RewriteJson(path, json =>
        {
            AssemblyDefinitionData data = new AssemblyDefinitionData();
            JsonUtility.FromJsonOverwrite(json, data);
            return JsonUtility.ToJson(data, true);
        });
    }

    private static void ReserializeAssemblyDefinitionReference(string path)
    {
        RewriteJson(path, json =>
        {
            AssemblyDefinitionReferenceData data = new AssemblyDefinitionReferenceData();
            JsonUtility.FromJsonOverwrite(json, data);
            return JsonUtility.ToJson(data, true);
        });
    }

    private static void RewriteJson(string path, Func<string, string> reserialize)
    {
        try
        {
            string fullPath = System.IO.Path.GetFullPath(path);
            byte[] bytes = System.IO.File.ReadAllBytes(fullPath);
            bool bom = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;
            string original = new System.Text.UTF8Encoding(false).GetString(bytes, bom ? 3 : 0, bytes.Length - (bom ? 3 : 0));
            bool crlf = original.Contains("\r\n");
            bool trailingNewline = original.EndsWith("\n");

            string json = reserialize(original).Replace("\r\n", "\n");
            if (crlf)
                json = json.Replace("\n", "\r\n");
            if (trailingNewline)
                json += crlf ? "\r\n" : "\n";

            if (json != original)
                System.IO.File.WriteAllText(fullPath, json, new System.Text.UTF8Encoding(bom));

            AssetDatabase.ForceReserializeAssets(new[] { path }, Meta);
        }
        catch (Exception e)
        {
            Debug.LogError($"Force Asset Reserialization: {path}\n{e}");
        }
    }

    private static void SortPrefabsByNestingDepth(List<string> prefabs)
    {
        Dictionary<string, int> depth = new Dictionary<string, int>(StringComparer.Ordinal);
        for (int i = 0; i < prefabs.Count; i++)
        {
            int count = 0;
            foreach (string dep in AssetDatabase.GetDependencies(prefabs[i], true))
                if (dep != prefabs[i] && dep.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
                    count++;
            depth[prefabs[i]] = count;
        }
        prefabs.Sort((a, b) => depth[a].CompareTo(depth[b]));
    }

    private static void AddPaths(HashSet<string> paths, string[] candidates)
    {
        for (int i = 0; i < candidates.Length; i++)
        {
            string path = candidates[i];
            if (path.StartsWith("Assets/", StringComparison.Ordinal) && !AssetDatabase.IsValidFolder(path))
                paths.Add(path);
        }
    }

    private static bool IsTaskDefinition(string path)
    {
        return path.EndsWith(".asset", StringComparison.OrdinalIgnoreCase)
            && path.IndexOf("/Definitions/Tasks/", StringComparison.OrdinalIgnoreCase) >= 0;
    }
}
