using System;
using UnityEditor;
using UnityEngine;

namespace HutongGames.Editor
{
	public class HtmlTextEditor
	{
		private class Styles
		{
			public readonly GUIStyle Margins;

			public readonly GUIStyle TextAreaWithWordWrap;

			public Styles()
			{
				Margins = new GUIStyle
				{
					padding = new RectOffset(2, 4, 0, 0)
				};
				TextAreaWithWordWrap = new GUIStyle(EditorStyles.textArea)
				{
					wordWrap = true
				};
				TextAreaWithWordWrap.margin = new RectOffset();
			}
		}

		public Action OnCommit;

		private HtmlText htmlText;

		private bool startEditing;

		private string originalText;

		private bool stopEditing;

		private bool cancelEditing;

		private Rect editArea;

		private static Styles styles;

		public bool locked { get; set; }

		public bool commitOnEnter { get; set; }

		public bool isEditing { get; private set; }

		public string OnGUI(string text, float width = -1f)
		{
			if (styles == null)
			{
				styles = new Styles();
			}
			if (width < 0f)
			{
				width = EditorGUIUtility.currentViewWidth;
			}
			width -= 30f;
			Event current = Event.current;
			EventType type = current.type;
			bool flag = type == EventType.Repaint;
			string text2 = "HtmlTextEditor_" + GUIUtility.GetControlID(FocusType.Keyboard);
			if (isEditing)
			{
				GUI.SetNextControlName(text2);
				if (current.isKey)
				{
					switch (Event.current.keyCode)
					{
					case KeyCode.Return:
					case KeyCode.KeypadEnter:
						if (commitOnEnter)
						{
							stopEditing = true;
							current.Use();
						}
						break;
					case KeyCode.Escape:
						cancelEditing = true;
						break;
					}
				}
				text = EditorGUILayout.TextArea(text, styles.TextAreaWithWordWrap);
				if (flag)
				{
					editArea = GUILayoutUtility.GetLastRect();
				}
				if (startEditing)
				{
					GUI.FocusControl(text2);
					startEditing = false;
				}
				if (GUI.GetNameOfFocusedControl() != text2)
				{
					stopEditing = true;
				}
				if (type == EventType.MouseDown && !editArea.Contains(current.mousePosition))
				{
					stopEditing = true;
				}
				if (flag)
				{
					if (stopEditing)
					{
						isEditing = false;
						stopEditing = false;
						text = text.Trim();
						HandleUtility.Repaint();
						if (OnCommit != null)
						{
							OnCommit();
						}
					}
					if (cancelEditing)
					{
						text = originalText;
						isEditing = false;
						cancelEditing = false;
						HandleUtility.Repaint();
					}
				}
				return text;
			}
			if (htmlText == null || htmlText.rawText != text)
			{
				htmlText = HtmlText.ParseHtml(text);
			}
			GUILayout.BeginVertical(styles.Margins);
			htmlText.DoGUILayout(width);
			GUILayout.EndVertical();
			if (!locked && type == EventType.MouseDown && current.button == 0 && GUILayoutUtility.GetLastRect().Contains(Event.current.mousePosition))
			{
				if (current.clickCount == 2)
				{
					startEditing = true;
					HandleUtility.Repaint();
				}
				GUI.FocusControl("");
				current.Use();
			}
			if (flag && startEditing)
			{
				isEditing = true;
				originalText = text;
				HandleUtility.Repaint();
			}
			return text;
		}
	}
}
