using System;
using HutongGames.Editor;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class FsmEditorGUI
	{
		public static bool ButtonNoGuiChanged(Rect rect, GUIContent label, GUIStyle guiStyle)
		{
			bool changed = GUI.changed;
			bool result = GUI.Button(rect, label, guiStyle);
			GUI.changed = changed;
			return result;
		}

		public static void ReadonlyTextField(Rect rect, string value)
		{
			if (Event.current.type == EventType.Repaint)
			{
				GUIHelpers.BeginGuiBackgroundColor(Color.white);
				EditorGUI.BeginDisabledGroup(disabled: true);
				EditorStyles.textField.Draw(rect, value);
				EditorGUI.EndDisabledGroup();
				GUIHelpers.EndGuiBackgroundColor();
			}
		}

		public static void ReadonlyObjectField(Rect rect, UnityEngine.Object value, Type objectType)
		{
			GUIContent content = EditorGUIUtility.ObjectContent(value, objectType);
			GUIHelpers.BeginGuiColorFaded();
			if (GUI.Button(rect, content, value ? FsmEditorStyles.ReadonlyObjectField : FsmEditorStyles.ReadonlyObjectFieldNone) && (bool)value)
			{
				EditorGUIUtility.PingObject(value);
			}
			GUIHelpers.EndGuiColor();
		}

		public static bool Foldout(Rect rect, bool open)
		{
			bool enabled = GUI.enabled;
			GUI.enabled = true;
			bool changed = GUI.changed;
			open = EditorGUI.Toggle(rect, open, EditorStyles.foldout);
			if (Application.isPlaying)
			{
				GUI.changed = changed;
			}
			GUI.enabled = enabled;
			return open;
		}

		public static bool HelpButton(Rect rect, string tooltip = "Online Help")
		{
			FsmEditorContent.HelpButton.tooltip = ((!DragAndDropManager.IsDragging) ? tooltip : null);
			bool result = GUI.Button(rect, FsmEditorContent.HelpButton, GUIStyle.none);
			HighlighterHelper.FromRect(rect, "Online Help");
			return result;
		}

		public static bool DeleteButton(Rect rect)
		{
			FsmEditorContent.DeleteButton.tooltip = ((!DragAndDropManager.IsDragging) ? Strings.Command_Delete : null);
			if (!GUIHelpers.IsHidpi)
			{
				rect.y++;
			}
			rect.height = EditorStyles.popup.fixedHeight;
			rect.width = rect.height + (float)((!GUIHelpers.IsHidpi) ? 2 : 0);
			rect.height--;
			return GUI.Button(rect, FsmEditorContent.DeleteButton, FsmEditorStyles.MiniButton);
		}
	}
}
