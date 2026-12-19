using System;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;

namespace HutongGames.Editor
{
	[Localizable(false)]
	public class EditorHacks
	{
		private static readonly FieldInfo LastControlIdField;


		private static Type inspectorWindowType;

		private static EditorWindow inspectorWindow;

		public static string[] SortingLayerNames { get; private set; }

		public static Type InspectorWindowType => inspectorWindowType ?? (inspectorWindowType = GetInternalWindowType("UnityEditor.InspectorWindow"));

		static EditorHacks()
		{
			LastControlIdField = typeof(EditorGUIUtility).GetField("s_LastControlID", BindingFlags.NonPublic | BindingFlags.Static);
		}

		public static int GetLastControlId()
		{
			if (LastControlIdField == null)
			{
				Debug.LogError("Compatibility with Unity broke: can't find lastControlId field in EditorGUI");
				return 0;
			}
			return (int)LastControlIdField.GetValue(null);
		}

		public static T WithoutSelectAll<T>(Func<T> guiCall)
		{
			bool flag = Event.current.type == EventType.MouseDown;
			Color cursorColor = GUI.skin.settings.cursorColor;
			if (flag)
			{
				GUI.skin.settings.cursorColor = new Color(0f, 0f, 0f, 0f);
			}
			T result = guiCall();
			if (flag)
			{
				GUI.skin.settings.cursorColor = cursorColor;
			}
			return result;
		}

		public static void FocusTextInControl(string controlName)
		{
			EditorGUI.FocusTextInControl(controlName);
		}

		public static Texture2D GetScriptTypeIcon(string scriptName)
		{
			MonoScript monoScript = FindScript(scriptName, null);
			if (!(monoScript != null))
			{
				return null;
			}
			return EditorGUIUtility.GetIconForObject(monoScript);
		}

		public static string FindScriptPath(Type type)
		{
			MonoScript monoScript = FindScript(type.Name, type);
			if (!(monoScript != null))
			{
				return null;
			}
			return AssetDatabase.GetAssetPath(monoScript);
		}

		public static MonoScript FindScript(string scriptName, Type type)
		{
			string[] array = AssetDatabase.FindAssets(scriptName + " t:MonoScript");
			for (int i = 0; i < array.Length; i++)
			{
				string text = AssetDatabase.GUIDToAssetPath(array[i]);
				if (!string.Equals(Path.GetFileNameWithoutExtension(text), scriptName, StringComparison.Ordinal))
				{
					continue;
				}
				MonoScript monoScript = AssetDatabase.LoadAssetAtPath<MonoScript>(text);
				if (monoScript != null && ((object)type == null || monoScript.GetClass() == type))
				{
					return monoScript;
				}
			}
			return null;
		}

		public static Texture GetIconForObject(GameObject go)
		{
			if (go == null)
			{
				return null;
			}
			return EditorGUIUtility.GetIconForObject(go);
		}

		public static string[] UpdateSortingLayerNames()
		{
			SortingLayer[] layers = SortingLayer.layers;
			string[] array = new string[layers.Length];
			for (int i = 0; i < layers.Length; i++)
			{
				array[i] = layers[i].name;
			}
			return SortingLayerNames = array;
		}

		public static bool IsDocked(EditorWindow editorWindow)
		{
			if (editorWindow == null)
			{
				return false;
			}
			return editorWindow.docked;
		}

		public static bool OpenPrefab(string assetPath, GameObject instanceRoot)
		{
			if (string.IsNullOrEmpty(assetPath) || instanceRoot == null)
			{
				return false;
			}
			return PrefabStageUtility.OpenPrefab(assetPath, instanceRoot) != null;
		}

		public static EditorWindow GetUnityInspectorWindow()
		{
			if (inspectorWindow == null)
			{
				EditorWindow focusedWindow = EditorWindow.focusedWindow;
				inspectorWindow = EditorWindow.GetWindow(InspectorWindowType);
				if (focusedWindow != null)
				{
					focusedWindow.Focus();
				}
			}
			return inspectorWindow;
		}

		public static EditorWindow GetGameView()
		{
			return GetInternalWindow("UnityEditor.GameView");
		}

		private static Type GetInternalWindowType(string windowTypeName)
		{
			return typeof(UnityEditor.Editor).Assembly.GetType(windowTypeName);
		}

		private static EditorWindow GetInternalWindow(string windowTypeName)
		{
			return EditorWindow.GetWindow(typeof(UnityEditor.Editor).Assembly.GetType(windowTypeName));
		}

		public static void SetIsInspectorExpanded(UnityEngine.Object component, bool expand)
		{
			InternalEditorUtility.SetIsInspectorExpanded(component, expand);
		}

		public static void RepaintUnityInspector()
		{
			EditorWindow unityInspectorWindow = GetUnityInspectorWindow();
			if (unityInspectorWindow != null)
			{
				unityInspectorWindow.Repaint();
			}
		}
	}
}
