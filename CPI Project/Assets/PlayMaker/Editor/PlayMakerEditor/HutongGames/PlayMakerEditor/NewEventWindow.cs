using HutongGames.Editor;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class NewEventWindow : EditorWindow
	{
		private string titleLabel;

		private TextField editField;

		private string validationError;

		private Rect frame;

		public TextField.EditCommitedCallback EditCommited
		{
			get
			{
				return editField.EditCommited;
			}
			set
			{
				editField.EditCommited = value;
			}
		}

		public static NewEventWindow CreateDropdown(string title, Rect buttonRect, string eventName)
		{
			NewEventWindow newEventWindow = ScriptableObject.CreateInstance<NewEventWindow>();
			newEventWindow.Init(title, eventName);
			buttonRect.y += EditorGUIUtility.singleLineHeight + 6f;
			newEventWindow.ShowAsDropDown(buttonRect, new Vector2(buttonRect.width, 70f));
			return newEventWindow;
		}

		private void Init(string windowTitle, string eventName)
		{
			titleLabel = windowTitle;
			editField = new TextField(this, GUIContent.none);
			editField.Focus();
			editField.EditCommited = CommitNewEvent;
			editField.EditCanceled = Cancel;
			editField.ValidateText = ValidateEvent;
			editField.Text = eventName;
			editField.Validate();
		}

		public void OnGUI()
		{
			FsmEditorStyles.Init();
			GUILayout.Label(titleLabel, EditorStyles.boldLabel);
			editField.OnGUI();
			if (!string.IsNullOrEmpty(validationError))
			{
				GUILayout.Box(validationError, FsmEditorStyles.ErrorBox);
			}
			else if (GUILayout.Button(Strings.Label_Create_Event))
			{
				editField.CommitEdit();
			}
			if (Event.current.type == EventType.Repaint)
			{
				frame = new Rect(position)
				{
					x = 0f,
					y = 0f
				};
				GUIHelpers.BeginGuiColor(FsmEditorStyles.LabelTextColor, 0.5f);
				GUI.Box(frame, GUIContent.none, FsmEditorStyles.SinglePixelFrame);
				GUIHelpers.EndGuiColor();
			}
		}

		private void CommitNewEvent(TextField textField)
		{
			Close();
		}

		private void Cancel(TextField textField)
		{
			Close();
		}

		private bool ValidateEvent(string eventName)
		{
			validationError = "";
			if (string.IsNullOrEmpty(eventName))
			{
				validationError = Strings.Error_Invalid_Event_Name;
				return false;
			}
			return true;
		}
	}
}
