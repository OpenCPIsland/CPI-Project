using System;
using UnityEditor;
using UnityEngine;

namespace HutongGames.Editor
{
	public class EditableLabel : BaseControl
	{
		public delegate void EditCommitedCallback(EditableLabel editableLabel);

		public delegate void ContextClickCallback(EditableLabel editableLabel);

		public delegate void ClickCallback(EditableLabel editableLabel);

		private bool isEditing;

		private string originalText;

		public EditCommitedCallback EditCommited;

		public Action OnCommit;

		public ContextClickCallback ContextClick;

		public ClickCallback Click;

		private bool startEditing;

		private bool stopEditing;

		public TextField editableTextField { get; private set; }

		public string Text { get; set; }

		public GUIStyle EditStyle
		{
			set
			{
				editableTextField.EditStyle = value;
				editableTextField.useEditStyleMargins = true;
			}
		}

		public EditableLabel(EditorWindow window, string text = "")
			: base(window)
		{
			Style = EditorStyles.label;
			Text = text;
			editableTextField = new TextField(window, GUIContent.none, text)
			{
				EditCommited = CommitEdit,
				EditCanceled = CancelEditing,
				FocusLost = CommitEdit
			};
			controlName = editableTextField.ControlName;
		}

		public override void OnGUI(params GUILayoutOption[] options)
		{
			GUILayout.Space(2f);
			OnGUI(GUILayoutUtility.GetRect(GUIContent.none, Style));
			GUILayout.Space(2f);
		}

		public override void OnGUI(Rect rect)
		{
			base.OnGUI(rect);
			if (isEditing)
			{
				editableTextField.OnGUI(rect);
			}
			else
			{
				GUI.Label(rect, Text, Style ?? EditorStyles.label);
				if (rect.Contains(Event.current.mousePosition))
				{
					if (Event.current.clickCount >= 2)
					{
						startEditing = true;
					}
					else if (Event.current.type == EventType.MouseUp)
					{
						if (Click != null)
						{
							Click(this);
						}
					}
					else if (Event.current.type == EventType.ContextClick)
					{
						if (ContextClick != null)
						{
							ContextClick(this);
						}
						Event.current.Use();
					}
				}
			}
			if (Event.current.type == EventType.Repaint)
			{
				if (startEditing)
				{
					StartEditing();
				}
				if (stopEditing)
				{
					StopEditing();
				}
			}
		}

		public void StartEditing()
		{
			startEditing = false;
			isEditing = true;
			originalText = Text;
			editableTextField.Focus();
			Repaint();
		}

		public void StopEditing()
		{
			stopEditing = false;
			isEditing = false;
			GUIUtility.keyboardControl = 0;
			Repaint();
		}

		public void CancelEditing(TextField textField)
		{
			Text = originalText;
			stopEditing = true;
		}

		private void CommitEdit(TextField textField)
		{
			Text = textField.Text;
			if (EditCommited != null)
			{
				EditCommited(this);
			}
			if (OnCommit != null)
			{
				OnCommit();
			}
			stopEditing = true;
			GUI.changed = true;
		}
	}
}
