using UnityEngine;
using UnityEditor;

namespace Fabric
{
    [CustomEditor(typeof(FabricSpringBoard))]
    public class FabricSpringBoardEditor : Editor
    {
        [MenuItem("Fabric/Utils/SpringBoard")]
        static void CreateSpringBoard()
        {
            GameObject component = new GameObject("Fabric SpringBoard");
            Undo.RegisterCreatedObjectUndo(component, "Create Fabric SpringBoard");

            component.AddComponent<FabricSpringBoard>();

            GameObject target = Selection.activeGameObject;
            if (target != null)
            {
                component.transform.parent = target.transform;
            }
        }

        FabricSpringBoard springBoard;

        private void OnEnable()
        {
            springBoard = target as FabricSpringBoard;
        }

        public override void OnInspectorGUI()
        {
            GUILayout.BeginHorizontal("Box");

            GUILayout.Label("Fabric Prefab:", GUILayout.MaxWidth(100));

            Rect drop_area = GUILayoutUtility.GetRect(100.0f, 20.0f, GUILayout.ExpandWidth(true));

            string label = "Drop Fabric Manager Prefab here!!";

            var orig = GUI.backgroundColor;
            GUI.backgroundColor = Color.red;
            if (!string.IsNullOrEmpty(springBoard._fabricManagerPrefabPath))
            {
                GUI.backgroundColor = Color.green;
                label = springBoard._fabricManagerPrefabPath;
            }

            GUI.Box(drop_area, label);
            GUI.backgroundColor = orig;

            string droppedPath;
            if (TryGetDroppedPrefabPath(drop_area, out droppedPath))
            {
                SetPrefabPath(droppedPath);
            }

            if (GUILayout.Button("Clear", GUILayout.MaxWidth(50)))
            {
                SetPrefabPath("");
            }

            GUILayout.EndHorizontal();

            GUILayout.Space(5);

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Load"))
            {
                springBoard.Load();
            }

            if (GUILayout.Button("Unload"))
            {
                springBoard.Unload();
            }
            GUILayout.EndHorizontal();
        }

        void SetPrefabPath(string path)
        {
            if (springBoard._fabricManagerPrefabPath == path)
            {
                return;
            }
            Undo.RecordObject(springBoard, "Set Fabric Prefab Path");
            springBoard._fabricManagerPrefabPath = path;
            EditorUtility.SetDirty(springBoard);
        }

        bool TryGetDroppedPrefabPath(Rect drop_area, out string prefabPath)
        {
            prefabPath = null;
            UnityEngine.Event evt = UnityEngine.Event.current;

            if (evt.type != EventType.DragUpdated && evt.type != EventType.DragPerform)
            {
                return false;
            }

            if (!drop_area.Contains(evt.mousePosition))
            {
                return false;
            }

            if (DragAndDrop.objectReferences == null || DragAndDrop.objectReferences.Length == 0 || !(DragAndDrop.objectReferences[0] is GameObject))
            {
                DragAndDrop.visualMode = DragAndDropVisualMode.Rejected;
                return false;
            }

            DragAndDrop.visualMode = DragAndDropVisualMode.Copy;

            if (evt.type != EventType.DragPerform)
            {
                return false;
            }

            DragAndDrop.AcceptDrag();
            evt.Use();

            string assetPath = AssetDatabase.GetAssetPath(DragAndDrop.objectReferences[0]);
            int index = assetPath.LastIndexOf("Resources/");
            if (index < 0)
            {
                return false;
            }

            assetPath = assetPath.Substring(index + "Resources/".Length);
            if (assetPath.EndsWith(".prefab"))
            {
                assetPath = assetPath.Substring(0, assetPath.Length - ".prefab".Length);
            }

            prefabPath = assetPath;
            return true;
        }
    }
}
