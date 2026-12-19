using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.IO;

public class MtSummitLightingBake : MonoBehaviour
{
    [MenuItem("Project/Generate lighting/Lightmap baking/Mt. Blizzard Summit")]
    static void OpenScene()
    {
        BakeMtSummit();
    }

    static double bakeStartTime;

    static void BakeMtSummit()
    {
        EditorSceneManager.OpenScene("Assets/Game/World/Scenes/MtBlizzardSummit.unity");
        Scene activeScene = SceneManager.GetActiveScene();

        if (activeScene.IsValid())
        {
        }
        else
        {
            Debug.LogError("No active scene found.");
        }

        if (activeScene.IsValid())
        {
            string gameObjectName = "GameObjectLocations";
            GameObject[] rootObjects = activeScene.GetRootGameObjects();
            GameObject targetObject = null;

            foreach (GameObject obj in rootObjects)
            {
                if (obj.name == gameObjectName)
                {
                    targetObject = obj;
                    break;
                }
            }

            if (targetObject != null)
            {
                GameObjectLocations Gol = targetObject.GetComponent<GameObjectLocations>();

                string folderPath = "Assets/Game/World/Scenes/MtBlizzardSummit";
                string[] files = Directory.GetFiles(folderPath, "*", SearchOption.AllDirectories);

                foreach (string file in files)
                {
                    if (file.EndsWith(".exr") || file.EndsWith("LightingData.asset"))
                    {
                        AssetDatabase.DeleteAsset(file.Replace(Application.dataPath, "Assets"));
                    }
                }

                Gol.ChangeSkybox(Gol.HerbertBaseCubemap);

                Gol.ChangeSource(AmbientMode.Skybox);

                EnableForBake(Gol.EnableDuringBake);

                _postBakeAction = () =>
                {
                    Gol.ChangeSkybox(Gol.HerbertBaseCubemap);

                    Gol.ChangeSource(AmbientMode.Skybox);

                };

                bakeStartTime = EditorApplication.timeSinceStartup;
                EditorApplication.update += UpdateProgressBar;
                Lightmapping.bakeCompleted += OnBakeCompleted;
                Lightmapping.BakeAsync();
                return;
            }
            else
            {
                Debug.LogError("GameObject not found: " + gameObjectName);
            }
        }
        else
        {
            Debug.LogError("No active scene found.");
        }
    }

    private static void SetStaticRecursively(GameObject parent, bool flag)
    {
        foreach (Transform child in parent.transform)
        {
            child.gameObject.isStatic = flag;
            SetStaticRecursively(child.gameObject, flag);
        }
    }

    private static System.Action _postBakeAction = null;

    private static readonly List<GameObject> enabledForBake = new List<GameObject>();

    private static void EnableForBake(GameObject[] objects)
    {
        RestoreEnabledForBake();
        if (objects == null)
        {
            return;
        }
        foreach (GameObject obj in objects)
        {
            if (obj != null && !obj.activeSelf)
            {
                obj.SetActive(true);
                enabledForBake.Add(obj);
            }
        }
    }

    private static void RestoreEnabledForBake()
    {
        foreach (GameObject obj in enabledForBake)
        {
            if (obj != null)
            {
                obj.SetActive(false);
            }
        }
        enabledForBake.Clear();
    }

    static void OnBakeCompleted()
    {
        EditorUtility.ClearProgressBar();
        EditorApplication.update -= UpdateProgressBar;
        Lightmapping.bakeCompleted -= OnBakeCompleted;

        LightmapTexturePostProcessor.SetLightmapTextureSize();
        _postBakeAction?.Invoke();
        _postBakeAction = null;
        RestoreEnabledForBake();
    }

    static void UpdateProgressBar()
    {
        if (Lightmapping.isRunning)
        {
            double elapsed = EditorApplication.timeSinceStartup - bakeStartTime;
            EditorUtility.DisplayProgressBar(
                "Baking Lightmaps...",
                $"Busy for {elapsed:F1} seconds.\nPlease wait while Unity bakes the lightmaps.",
                0.5f
            );
            EditorApplication.QueuePlayerLoopUpdate();
            SceneView.RepaintAll();
        }
        else
        {
            EditorUtility.ClearProgressBar();
            EditorApplication.update -= UpdateProgressBar;
            RestoreEnabledForBake();
        }
    }
}