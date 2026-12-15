using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace Fabric
{
#if UNITY_EDITOR
    using UnityEditor;

    class FabricSpringBoardListener : AssetModificationProcessor
    {
        public static string[] OnWillSaveAssets(string[] assets)
        {
            if (FabricSpringBoard._isPresent)
            {
                FabricSpringBoard.DestroyFabricManagerInEditor();
            }
            return assets;
        }
    }
#endif

    [AutoStaticsCleanup]
    [ExecuteInEditMode]
    public partial class FabricSpringBoard : MonoBehaviour
    {
        public string _fabricManagerPrefabPath;

        public static bool _isPresent = false;

        void OnEnable()
        {
            _isPresent = true;
        }

        void Awake()
        {
            Load();
        }

        public void Load()
        {
            if (GetFabricManagerInEditor() != null || string.IsNullOrEmpty(_fabricManagerPrefabPath))
            {
                return;
            }

#if UNITY_EDITOR
            if (!EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return;
            }
#endif

            GameObject prefabGO = Resources.Load<GameObject>(_fabricManagerPrefabPath);
            if (prefabGO != null)
            {
                Instantiate(prefabGO);
            }
        }

#if UNITY_EDITOR
        public void Unload()
        {
            DestroyFabricManagerInEditor();
        }

        public static void DestroyFabricManagerInEditor()
        {
            FabricManager fabricManager = GetFabricManagerInEditor();
            if (fabricManager != null)
            {
                DestroyImmediate(fabricManager.gameObject);
            }
        }

        void OnDestroy()
        {
            if (!EditorApplication.isPlayingOrWillChangePlaymode)
            {
                DestroyFabricManagerInEditor();
            }
            _isPresent = false;
        }
#endif

        public static FabricManager GetFabricManagerInEditor()
        {
            FabricManager[] fabricManagers = Resources.FindObjectsOfTypeAll<FabricManager>();
            for (int i = 0; i < fabricManagers.Length; i++)
            {
                FabricManager fabricManager = fabricManagers[i];
                if (fabricManager == null || fabricManager.hideFlags == HideFlags.HideInHierarchy)
                {
                    continue;
                }
#if UNITY_EDITOR
                if (EditorUtility.IsPersistent(fabricManager))
                {
                    continue;
                }
#endif
                if (!fabricManager.gameObject.scene.IsValid())
                {
                    continue;
                }
                return fabricManager;
            }
            return null;
        }
    }
}
