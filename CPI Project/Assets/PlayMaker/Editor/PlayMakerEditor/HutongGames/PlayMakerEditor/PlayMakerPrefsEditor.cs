using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	[CustomEditor(typeof(PlayMakerPrefs))]
	public class PlayMakerPrefsEditor : UnityEditor.Editor
	{
		private SerializedProperty debugLinesDuration;

		private SerializedProperty colorsArray;

		private SerializedProperty colorNamesArray;

		private SerializedProperty tweenFromColor;

		private SerializedProperty tweenToColor;

		private SerializedProperty arrowColor;

		private SerializedProperty logPerfWarnings;

		private SerializedProperty showEventHandlers;

		private SerializedProperty oldActionNamesArray;

		private SerializedProperty newActionNamesArray;

		public void OnEnable()
		{
			debugLinesDuration = serializedObject.FindProperty("debugLinesDuration");
			colorsArray = serializedObject.FindProperty("colors");
			colorNamesArray = serializedObject.FindProperty("colorNames");
			tweenFromColor = serializedObject.FindProperty("tweenFromColor");
			tweenToColor = serializedObject.FindProperty("tweenToColor");
			arrowColor = serializedObject.FindProperty("arrowColor");
			logPerfWarnings = serializedObject.FindProperty("logPerformanceWarnings");
			showEventHandlers = serializedObject.FindProperty("showEventHandlerComponents");
			oldActionNamesArray = serializedObject.FindProperty("oldActionNames");
			newActionNamesArray = serializedObject.FindProperty("newActionNames");
		}

		public override void OnInspectorGUI()
		{
			FsmEditorStyles.Init();
			EditorGUIUtility.labelWidth = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none, GUILayout.Height(0f)).width * 0.5f;
			serializedObject.Update();
			EditorGUI.BeginChangeCheck();
			DoDebugGUI();
			DoColorsGUI();
			DoPoolGUI();
			DoRenamedActionsGUI();
			if (EditorGUI.EndChangeCheck())
			{
				serializedObject.ApplyModifiedProperties();
			}
		}

		private void DoRenamedActionsGUI()
		{
			PlayMakerPrefs playMakerPrefs = (PlayMakerPrefs)target;
			Header("Renamed Actions");
			EditorGUILayout.HelpBox("Use action renaming rules to recover Missing Actions if an action was renamed.", MessageType.None);
			if (oldActionNamesArray.arraySize > 0)
			{
				EditorGUILayout.LabelField("Old Name", "New Name");
			}
			for (int i = 0; i < oldActionNamesArray.arraySize; i++)
			{
				SerializedProperty arrayElementAtIndex = oldActionNamesArray.GetArrayElementAtIndex(i);
				SerializedProperty arrayElementAtIndex2 = newActionNamesArray.GetArrayElementAtIndex(i);
				GUILayout.BeginHorizontal();
				EditorGUILayout.PropertyField(arrayElementAtIndex, GUIContent.none);
				EditorGUILayout.PropertyField(arrayElementAtIndex2, GUIContent.none);
				if (FsmEditorGUILayout.DeleteButton())
				{
					Undo.RecordObject(playMakerPrefs, "Delete Action Rename Rule");
					playMakerPrefs.DeleteActionRenameRule(i);
				}
				GUILayout.EndHorizontal();
			}
			GUILayout.Space(5f);
			if (FsmEditorGUILayout.CenteredButton("Add Rename Rule", 200f))
			{
				Undo.RecordObject(playMakerPrefs, "Add Action Rename Rule");
				playMakerPrefs.AddActionRenameRule("", "");
			}
		}

		private void DoColorsGUI()
		{
			PlayMakerPrefs playMakerPrefs = (PlayMakerPrefs)target;
			Header("Scene GUI Colors");
			EditorGUILayout.PropertyField(tweenFromColor);
			EditorGUILayout.PropertyField(tweenToColor);
			EditorGUILayout.PropertyField(arrowColor);
			Header("Default Colors");
			for (int i = 0; i < 8; i++)
			{
				SerializedProperty arrayElementAtIndex = colorsArray.GetArrayElementAtIndex(i);
				SerializedProperty arrayElementAtIndex2 = colorNamesArray.GetArrayElementAtIndex(i);
				GUILayout.BeginHorizontal();
				EditorGUILayout.PropertyField(arrayElementAtIndex2, GUIContent.none);
				EditorGUILayout.PropertyField(arrayElementAtIndex, GUIContent.none);
				GUILayout.EndHorizontal();
			}
			GUILayout.Space(5f);
			if (FsmEditorGUILayout.CenteredButton("Reset Default Colors", 200f))
			{
				playMakerPrefs.ResetDefaultColors();
			}
			Header("Custom Colors");
			for (int j = 8; j < 24; j++)
			{
				SerializedProperty arrayElementAtIndex3 = colorsArray.GetArrayElementAtIndex(j);
				SerializedProperty arrayElementAtIndex4 = colorNamesArray.GetArrayElementAtIndex(j);
				GUILayout.BeginHorizontal();
				EditorGUILayout.PropertyField(arrayElementAtIndex4, GUIContent.none);
				EditorGUILayout.PropertyField(arrayElementAtIndex3, GUIContent.none);
				GUILayout.EndHorizontal();
			}
		}

		private void DoDebugGUI()
		{
			Header("Debug");
			EditorGUILayout.PropertyField(logPerfWarnings);
			EditorGUILayout.PropertyField(showEventHandlers);
			EditorGUILayout.PropertyField(debugLinesDuration);
		}

		private void DoPoolGUI()
		{
		}

		private void Header(string title)
		{
			GUILayout.Space(10f);
			GUILayout.Label(title.ToUpper(), EditorStyles.boldLabel);
			FsmEditorGUILayout.LightDivider();
			GUILayout.Space(2f);
		}
	}
}
