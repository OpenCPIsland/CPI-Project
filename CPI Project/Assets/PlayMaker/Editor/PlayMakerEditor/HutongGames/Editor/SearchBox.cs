using System.ComponentModel;
using HutongGames.PlayMakerEditor;
using UnityEditor;
using UnityEngine;

namespace HutongGames.Editor
{
	[Localizable(false)]
	public class SearchBox
	{
		public EditorApplication.CallbackFunction SearchChanged;

		private EditorWindow window;

		private string saveKey;

		private bool focusSearchBox;

		private string searchString = "";

		private int searchMode;

		private bool searchChanged;

		private GUIContent[] searchModesMenuItems;

		private string[] searchModes = new string[1] { "" };

		private Rect searchModePopupButton;

		private GUIStyle searchFieldStyle;

		private GUIStyle searchFieldCancelButtonStyle;

		private GUIStyle searchFieldCancelButtonEmptyStyle;

		public string SearchString => searchString;

		public bool HasPopupSearchModes { get; set; }

		public string[] SearchModes
		{
			get
			{
				return searchModes;
			}
			set
			{
				searchModes = value;
			}
		}

		public int SearchMode
		{
			get
			{
				return searchMode;
			}
			set
			{
				SelectSearchMode(null, null, value);
			}
		}

		public bool HasFocus { get; private set; }

		public SearchBox(EditorWindow window)
		{
			this.window = window;
			saveKey = ((window != null) ? window.GetType().ToString() : "SearchBox");
			SetSearchFilter(EditorPrefs.GetString(saveKey + ".SearchString", ""));
			SearchMode = EditorPrefs.GetInt(saveKey + ".SearchMode", 0);
		}

		public void Clear()
		{
			SetSearchFilter("");
			Keyboard.ResetFocus(immediate: true);
		}

		public void Focus()
		{
			focusSearchBox = true;
		}

		public void OnGUI()
		{
			InitStyles();
			DoSearchBox(GUILayoutUtility.GetRect(1f, 200f, 16f, 16f, searchFieldStyle));
			HighlighterHelper.FromGUILayout("Search");
			if (searchModes.Length != 0)
			{
				Rect lastRect = GUILayoutUtility.GetLastRect();
				HighlighterHelper.FromPosition(lastRect.x, lastRect.y, 16f, lastRect.height, "Search Mode");
			}
			if (searchChanged && Event.current.type == EventType.Layout)
			{
				if (SearchChanged != null)
				{
					SearchChanged();
				}
				searchChanged = false;
			}
		}

		private void DoSearchBox(Rect position)
		{
			if (Event.current.type == EventType.MouseDown && position.Contains(Event.current.mousePosition))
			{
				focusSearchBox = true;
			}
			if (Event.current.type == EventType.ValidateCommand && Event.current.commandName == "Find")
			{
				Event.current.Use();
				return;
			}
			if (Event.current.type == EventType.ExecuteCommand && Event.current.commandName == "Find")
			{
				focusSearchBox = true;
			}
			GUI.SetNextControlName("SearchField");
			if (focusSearchBox)
			{
				EditorHacks.FocusTextInControl("SearchField");
				if (Event.current.type == EventType.Repaint)
				{
					focusSearchBox = false;
				}
			}
			HasFocus = GUI.GetNameOfFocusedControl() == "SearchField";
			if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape)
			{
				if (HasFocus)
				{
					SetSearchFilter(string.Empty);
					GUIUtility.keyboardControl = 0;
					Event.current.Use();
				}
				else
				{
					if (string.IsNullOrEmpty(searchString))
					{
						searchMode = 0;
					}
					SetSearchFilter(string.Empty);
				}
			}
			string text = ToolbarSearchField(position, searchString);
			if (searchString != text)
			{
				SetSearchFilter(text);
				window.Repaint();
			}
		}

		private string ToolbarSearchField(Rect position, string text)
		{
			if (HasPopupSearchModes && DoSearchModePopup(position))
			{
				DoSearchModeMenu(position);
			}
			Rect position2 = position;
			position2.x += position.width - 14f;
			position2.width = 14f;
			if (!string.IsNullOrEmpty(text))
			{
				EditorGUIUtility.AddCursorRect(position2, MouseCursor.Arrow);
			}
			if (Event.current.type == EventType.MouseUp && position2.Contains(Event.current.mousePosition))
			{
				text = "";
				GUIUtility.keyboardControl = 0;
				GUI.changed = true;
			}
			Rect position3 = position;
			if (!FsmEditorStyles.UsingFlatStyle)
			{
				position3.width -= 14f;
			}
			text = EditorGUI.TextField(position3, text, searchFieldStyle);
			if (text == string.Empty && (!HasFocus || EditorWindow.focusedWindow != window || searchMode != 0) && Event.current.type == EventType.Repaint)
			{
				EditorGUI.BeginDisabledGroup(disabled: true);
				Color backgroundColor = GUI.backgroundColor;
				GUI.backgroundColor = Color.clear;
				if (HasFocus && !(EditorWindow.focusedWindow != window) && searchMode > 0)
				{
					searchFieldStyle.alignment = TextAnchor.UpperRight;
					searchFieldStyle.Draw(position3, searchModes[searchMode] + "\u00a0", isHover: false, isActive: false, on: false, hasKeyboardFocus: false);
					searchFieldStyle.alignment = TextAnchor.UpperLeft;
				}
				EditorGUI.EndDisabledGroup();
				GUI.backgroundColor = backgroundColor;
			}
			GUI.Button(position2, GUIContent.none, (text != "") ? searchFieldCancelButtonStyle : searchFieldCancelButtonEmptyStyle);
			return text;
		}

		private void InitStyles()
		{
			if (searchFieldStyle == null || searchFieldCancelButtonStyle == null || searchFieldCancelButtonEmptyStyle == null)
			{
				if (GUI.skin.FindStyle("ToolbarSeachTextFieldPopup") != null)
				{
					searchFieldStyle = (HasPopupSearchModes ? "ToolbarSeachTextFieldPopup" : "ToolbarSeachTextField");
					searchFieldCancelButtonStyle = "ToolbarSeachCancelButton";
					searchFieldCancelButtonEmptyStyle = "ToolbarSeachCancelButtonEmpty";
				}
				else
				{
					searchFieldStyle = (HasPopupSearchModes ? "ToolbarSearchTextFieldPopup" : "ToolbarSearchTextField");
					searchFieldCancelButtonStyle = "ToolbarSearchCancelButton";
					searchFieldCancelButtonEmptyStyle = "ToolbarSearchCancelButtonEmpty";
				}
			}
		}

		private bool DoSearchModePopup(Rect position)
		{
			searchModePopupButton.Set(position.xMin, position.yMin, 20f, position.height);
			if (searchModes.Length != 0 && Event.current.type == EventType.MouseDown)
			{
				return searchModePopupButton.Contains(Event.current.mousePosition);
			}
			return false;
		}

		private void DoSearchModeMenu(Rect position)
		{
			if (searchModesMenuItems == null)
			{
				searchModesMenuItems = new GUIContent[searchModes.Length];
				for (int i = 0; i < searchModes.Length; i++)
				{
					searchModesMenuItems[i] = new GUIContent(searchModes[i]);
				}
			}
			EditorUtility.DisplayCustomMenu(position, searchModesMenuItems, searchMode, SelectSearchMode, null);
			Event.current.Use();
		}

		private void SelectSearchMode(object userData, string[] options, int selected)
		{
			if (searchMode != selected)
			{
				searchMode = selected;
				searchChanged = true;
				window.Repaint();
				EditorPrefs.SetInt(saveKey + ".SearchMode", searchMode);
			}
		}

		private void SetSearchFilter(string searchFilter)
		{
			if (!(searchFilter == searchString))
			{
				searchString = searchFilter;
				HasFocus = false;
				searchChanged = true;
				window.Repaint();
				EditorPrefs.SetString(saveKey + ".SearchString", searchString);
			}
		}
	}
}
