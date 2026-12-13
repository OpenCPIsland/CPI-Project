using System;
using System.ComponentModel;
using HutongGames.Editor;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	[Localizable(false)]
	public class PopupListWindow : EditorWindow
	{
		private TextField editField;

		private Vector2 scrollPosition;

		private float scrollViewHeight;

		private Rect selectedRect;

		private bool autoScroll;

		private int selectedIndex = -1;

		public string SelectedText
		{
			get
			{
				if (selectedIndex == -1 || ListItems.Length == 0)
				{
					return "";
				}
				return ListItems[Mathf.Min(selectedIndex, ListItems.Length - 1)].text;
			}
			set
			{
				selectedIndex = -1;
				for (int i = 0; i < ListItems.Length; i++)
				{
					if (ListItems[i].text == value)
					{
						selectedIndex = i;
					}
				}
			}
		}

		public GUIContent[] ListItems { get; set; }

		public static PopupListWindow CreateWindow(Rect buttonRect, Vector2 windowSize)
		{
			PopupListWindow popupListWindow = ScriptableObject.CreateInstance<PopupListWindow>();
			popupListWindow.ShowAsDropDown(buttonRect, windowSize);
			popupListWindow.Init();
			return popupListWindow;
		}

		private void Init()
		{
			scrollPosition = default;
			editField = new TextField(this, GUIContent.none);
			editField.Focus();
		}

		private void OnGUI()
		{
			FsmEditorStyles.Init();
			editField.OnGUI();
			DoKeyboardGUI();
			DoListView();
		}

		private void DoKeyboardGUI()
		{
			if (GUIUtility.keyboardControl != 0)
			{
				return;
			}
			int controlID = GUIUtility.GetControlID(FocusType.Keyboard);
			if (Event.current.GetTypeForControl(controlID) == EventType.KeyDown)
			{
				switch (Event.current.keyCode)
				{
				case KeyCode.UpArrow:
					Event.current.Use();
					SelectPrevious();
					GUIUtility.ExitGUI();
					break;
				case KeyCode.DownArrow:
					Event.current.Use();
					SelectNext();
					GUIUtility.ExitGUI();
					break;
				case KeyCode.Escape:
					Event.current.Use();
					_ = GUIUtility.keyboardControl;
					GUIUtility.ExitGUI();
					break;
				}
			}
		}

		private void DoListView()
		{
			if (ListItems == null || ListItems.Length == 0)
			{
				return;
			}
			scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
			GUIContent[] listItems = ListItems;
			foreach (GUIContent gUIContent in listItems)
			{
				bool flag = gUIContent.text == SelectedText;
				GUILayout.BeginHorizontal(flag ? FsmEditorStyles.SelectedEventBox : FsmEditorStyles.TableRowBoxNoDivider);
				GUILayout.Label(style: flag ? FsmEditorStyles.TableRowTextSelected : FsmEditorStyles.TableRowText, text: gUIContent.text, options: Array.Empty<GUILayoutOption>());
				GUILayout.EndHorizontal();
				if (flag)
				{
					selectedRect = GUILayoutUtility.GetLastRect();
					selectedRect.y -= scrollPosition.y;
					selectedRect.y += 20f;
				}
			}
			EditorGUILayout.EndScrollView();
			DoAutoScroll();
		}

		private void DoAutoScroll()
		{
			if (!string.IsNullOrEmpty(SelectedText) && Event.current.type == EventType.Repaint && autoScroll)
			{
				scrollViewHeight = GUILayoutUtility.GetLastRect().height;
				if (selectedRect.y < 0f)
				{
					scrollPosition.y += selectedRect.y;
					Repaint();
				}
				else if (selectedRect.y + selectedRect.height > scrollViewHeight)
				{
					scrollPosition.y += selectedRect.y + selectedRect.height - scrollViewHeight;
					Repaint();
				}
				autoScroll = false;
			}
		}

		private void SelectListItem(int listItemIndex)
		{
			selectedIndex = listItemIndex;
			autoScroll = true;
		}

		private void SelectPrevious()
		{
			if (selectedIndex == -1)
			{
				SelectFirst();
			}
			else
			{
				SelectListItem(selectedIndex - 1);
			}
		}

		private void SelectNext()
		{
			if (selectedIndex == -1)
			{
				SelectLast();
			}
			else
			{
				SelectListItem(selectedIndex + 1);
			}
		}

		private void SelectFirst()
		{
			SelectListItem(0);
		}

		private void SelectLast()
		{
			SelectListItem(ListItems.Length - 1);
		}
	}
}
