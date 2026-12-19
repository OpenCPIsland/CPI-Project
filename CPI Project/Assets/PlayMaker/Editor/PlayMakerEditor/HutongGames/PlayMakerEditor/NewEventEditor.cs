using System;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class NewEventEditor
	{
		private bool debug = true;

		public Action<string> OnCommited;

		private string newEventName;

		private string validateError;

		private bool focus;

		public NewEventEditor(Fsm fsm)
		{
			Reset();
		}

		public void Reset()
		{
			newEventName = "";
			validateError = "";
		}

		public void OnGUI()
		{
			GUILayout.BeginHorizontal();
			EditorGUI.BeginChangeCheck();
			GUI.SetNextControlName("focus");
			newEventName = EditorGUILayout.DelayedTextField(FsmEditorContent.AddEventLabel, newEventName);
			if (EditorGUI.EndChangeCheck())
			{
				validateError = FsmEditor.SelectedFsm.ValidateAddEvent(newEventName);
				if (string.IsNullOrEmpty(validateError))
				{
					AddEvent(newEventName);
					newEventName = "";
				}
			}
			if (FsmEditorGUILayout.BrowseButton(enabled: true, "Select Existing Event"))
			{
				Menus.DoEventSelectionContextMenu(AddExistingEvent);
			}
			GUILayout.EndHorizontal();
			if (!string.IsNullOrEmpty(validateError))
			{
				GUILayout.Box(validateError, FsmEditorStyles.ErrorBox);
			}
			if (focus && Event.current.type == EventType.Repaint)
			{
				if (debug)
				{
					Debug.Log("Focus NewEventEditor");
				}
				EditorHacks.FocusTextInControl("focus");
				focus = false;
			}
		}

		public void Focus()
		{
			focus = true;
		}

		private void AddExistingEvent(object userData)
		{
			if (userData is FsmEvent fsmEvent)
			{
				AddEvent(fsmEvent.Name);
			}
		}

		private void AddEvent(string eventName)
		{
			if (debug)
			{
				Debug.Log("AddEvent: " + eventName);
			}
			if (eventName.Replace(" ", "") == "")
			{
				EditorApplication.Beep();
				EditorUtility.DisplayDialog(Strings.Label_Add_Event, Strings.Error_Invalid_Name, Strings.OK);
			}
			else if (FsmEditor.DisconnectCheck())
			{
				FsmEditor.RecordUndo(Strings.Command_Add_Event);
				EditorCommands.AddEvent(eventName);
				if (OnCommited != null)
				{
					OnCommited(eventName);
				}
			}
		}
	}
}
