using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEngine;

public static class CheckBrokenAddressables
{
    [MenuItem("Tools/Find Broken Addressable Group or Schema")]
    public static void FindBroken()
    {
        var settings = AddressableAssetSettingsDefaultObject.Settings;
        if (settings == null)
        {
            Debug.LogError("AddressableAssetSettings is null.");
            return;
        }

        for (int i = 0; i < settings.groups.Count; i++)
        {
            var group = settings.groups[i];
            if (group == null)
            {
                Debug.LogError($"[BROKEN] Null group at index {i} in AddressableAssetSettings.asset");
                continue;
            }

            for (int j = 0; j < group.Schemas.Count; j++)
            {
                if (group.Schemas[j] == null)
                {
                    Debug.LogError($"[BROKEN] Group '{group.Name}' has a NULL schema at index {j}!", group);
                }
            }
        }
        Debug.Log("Addressables check complete.");
    }

    [MenuItem("Tools/Remove Null Addressable Groups")]
    public static void RemoveNullGroups()
    {
        var settings = AddressableAssetSettingsDefaultObject.Settings;
        if (settings == null)
        {
            Debug.LogError("AddressableAssetSettings is null.");
            return;
        }

        int removed = settings.groups.RemoveAll(g => g == null);
        EditorUtility.SetDirty(settings);
        AssetDatabase.SaveAssets();
        Debug.Log($"Removed {removed} null group(s) from AddressableAssetSettings.asset.");
    }
}
