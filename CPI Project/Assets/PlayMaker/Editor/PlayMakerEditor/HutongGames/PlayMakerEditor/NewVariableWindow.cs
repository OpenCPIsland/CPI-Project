using HutongGames.Editor;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class NewVariableWindow : EditorWindow
	{
		private string titleLabel;

		private FsmVariables fsmVariables;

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

		public static NewVariableWindow CreateDropdown(string title, Rect buttonRect, FsmVariables fsmVariables, string variableName)
		{
			NewVariableWindow newVariableWindow = ScriptableObject.CreateInstance<NewVariableWindow>();
			newVariableWindow.Init(title, fsmVariables, variableName);
			buttonRect.y += EditorGUIUtility.singleLineHeight + 6f;
			newVariableWindow.ShowAsDropDown(buttonRect, new Vector2(buttonRect.width, 70f));
			return newVariableWindow;
		}

		private void Init(string windowTitle, FsmVariables variables, string variableName)
		{
			titleLabel = windowTitle;
			fsmVariables = variables;
			editField = new TextField(this, GUIContent.none);
			editField.Focus();
			editField.EditCommited = Commit;
			editField.EditCanceled = Cancel;
			editField.ValidateText = ValidateVariableName;
			editField.Text = variableName;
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
			else
			{
				EditorGUI.BeginDisabledGroup(string.IsNullOrEmpty(editField.Text));
				if (GUILayout.Button(Strings.Label_Create_Variable))
				{
					editField.CommitEdit();
				}
				EditorGUI.EndDisabledGroup();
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

		private void Commit(TextField textField)
		{
			Close();
		}

		private void Cancel(TextField textField)
		{
			Close();
		}

		private bool ValidateVariableName(string variableName)
		{
			validationError = "";
			if (string.IsNullOrEmpty(variableName))
			{
				return false;
			}
			if (fsmVariables.Contains(variableName))
			{
				validationError = Strings.Error_Name_already_exists;
				return false;
			}
			return true;
		}
	}
}
