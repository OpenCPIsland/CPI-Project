using System.ComponentModel;
using HutongGames.PlayMakerEditor;
using UnityEditor;
using UnityEngine;

namespace HutongGames.Editor
{
	[Localizable(false)]
	public class TextField : BaseControl
	{
		public delegate void EditCommitedCallback(TextField textField);

		public delegate void LostFocusCallback(TextField textField);

		public delegate void EditingCancelledCallback(TextField textField);

		public delegate bool ValidateCallback(string text);

		private GUIStyle editStyle;

		public bool useEditStyleMargins;

		private GUIStyle hintTextStyle;

		private GUIContent label = GUIContent.none;

		private string text;

		private string[] autoCompleteStrings;

		private bool showBrowseButton;

		public EditCommitedCallback EditCommited;

		public LostFocusCallback FocusLost;

		public EditingCancelledCallback EditCanceled;

		public ValidateCallback ValidateText;

		private bool hadFocus;

		private string originalText;

		private Rect browseButtonRect;

		public GUIStyle EditStyle
		{
			get
			{
				return editStyle ?? (editStyle = EditorStyles.textField);
			}
			set
			{
				editStyle = value;
			}
		}

		public GUIStyle HintTextStyle
		{
			get
			{
				GUIStyle gUIStyle = hintTextStyle;
				if (gUIStyle == null)
				{
					GUIStyle gUIStyle2 = new GUIStyle(GUI.skin.textField)
					{
						normal = 
						{
							textColor = new Color(0.5f, 0.5f, 0.5f, 0.75f)
						}
					};
					GUIStyle gUIStyle3 = gUIStyle2;
					hintTextStyle = gUIStyle2;
					gUIStyle = gUIStyle3;
				}
				return gUIStyle;
			}
			set
			{
				hintTextStyle = value;
			}
		}

		public GUIContent Label
		{
			get
			{
				return label;
			}
			set
			{
				label = value;
			}
		}

		public string Text
		{
			get
			{
				return text;
			}
			set
			{
				if (!(text == value))
				{
					text = value;
					DoValidateText();
				}
			}
		}

		public string HintText { get; set; }

		public string[] AutoCompleteStrings
		{
			get
			{
				return autoCompleteStrings;
			}
			set
			{
				autoCompleteStrings = value;
				showBrowseButton = autoCompleteStrings != null && autoCompleteStrings.Length != 0;
			}
		}

		public bool IsValid { get; private set; }

		public TextField(string label, string text = "")
			: base(null)
		{
			Label = new GUIContent(label);
			Text = text;
		}

		public TextField(GUIContent label, string text = "")
			: base(null)
		{
			Label = label;
			Text = text;
		}

		public TextField(EditorWindow window, string label, string text = "")
			: base(window)
		{
			Label = new GUIContent(label);
			Text = text;
		}

		public TextField(EditorWindow window, GUIContent label, string text = "")
			: base(window)
		{
			Label = label;
			Text = text;
		}

		public override void OnGUI(params GUILayoutOption[] options)
		{
			if (useEditStyleMargins)
			{
				GUILayoutUtility.GetRect(0f, 0f, editStyle.margin.top, editStyle.margin.top);
			}
			Rect rect = GUILayoutUtility.GetRect(GUIContent.none, EditStyle, options);
			OnGUI(rect);
			if (useEditStyleMargins)
			{
				GUILayoutUtility.GetRect(0f, 0f, editStyle.margin.bottom, editStyle.margin.bottom);
			}
		}

		public override void OnGUI(Rect rect)
		{
			base.OnGUI(rect);
			bool changed = GUI.changed;
			EditorGUI.BeginChangeCheck();
			if (showBrowseButton)
			{
				browseButtonRect.Set(rect.xMax - 20f, rect.y, 20f, rect.height);
				rect.width -= 22f;
			}
			if (HasFocus)
			{
				if (!hadFocus)
				{
					originalText = Text;
				}
				if (Event.current.isKey)
				{
					if (Keyboard.CommitKeyPressed())
					{
						CommitEdit();
						Event.current.Use();
						GUIHelpers.SafeExitGUI();
					}
					else if (Event.current.keyCode == KeyCode.Escape)
					{
						CancelEdit();
						Event.current.Use();
						GUIHelpers.SafeExitGUI();
					}
				}
				hadFocus = true;
			}
			else if (hadFocus)
			{
				hadFocus = false;
				LostFocus();
			}
			if (!HasFocus && string.IsNullOrEmpty(Text) && !string.IsNullOrEmpty(HintText))
			{
				EditorGUI.TextField(rect, Label, HintText, HintTextStyle);
			}
			else
			{
				Text = EditorGUI.TextField(rect, Label, Text, EditStyle);
			}
			if (showBrowseButton)
			{
				int num = EditorGUI.Popup(browseButtonRect, -1, AutoCompleteStrings);
				if (num != -1)
				{
					Text = AutoCompleteStrings[num];
					CommitEdit();
				}
			}
			if (EditorGUI.EndChangeCheck())
			{
				DoValidateText();
			}
			if (NeedsCommit())
			{
				GUI.changed = changed;
			}
			UpdateFocus();
		}

		public void CancelTextEdit()
		{
			Text = originalText;
		}

		public void Validate()
		{
			DoValidateText();
		}

		private void DoValidateText()
		{
			IsValid = ValidateText == null || ValidateText(Text);
		}

		public void CommitEdit()
		{
			Validate();
			if (IsValid)
			{
				DoCommitEdit();
			}
			GUI.changed = true;
			UseEvent();
		}

		private void CancelEdit()
		{
			if (EditCanceled != null)
			{
				EditCanceled(this);
			}
			CancelTextEdit();
			GUIUtility.keyboardControl = 0;
			hadFocus = false;
			UseEvent();
			GUIHelpers.SafeExitGUI();
		}

		private static void UseEvent()
		{
			if (Event.current != null)
			{
				Event.current.Use();
			}
		}

		private void LostFocus()
		{
			DoLostFocus();
		}

		private void DoCommitEdit()
		{
			if (EditCommited != null)
			{
				EditCommited(this);
			}
			hadFocus = false;
		}

		private bool NeedsCommit()
		{
			return EditCommited != null;
		}

		private void DoLostFocus()
		{
			if (FocusLost != null)
			{
				FocusLost(this);
			}
		}
	}
}
