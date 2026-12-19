using System;
using System.Collections.Generic;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class StateSelector : BaseEditorWindow
	{
		private struct StateRow
		{
			public FsmState state;

			public GUIContent label;
		}

		private static Vector2 scrollPosition;

		private static float scrollViewHeight;

		private static Rect selectedRect;

		private static bool autoScroll;

		private List<StateRow> stateList;

		private Fsm targetFsm;

		private FsmState lastSelectedState;

		public override void Initialize()
		{
			isToolWindow = true;
			minSize = new Vector2(200f, 100f);
			InitGUI();
		}

		public override void InitWindowTitle()
		{
			SetTitle(Strings.Lable_States);
		}

		private void InitGUI()
		{
			if (FsmEditor.SelectedFsm != null)
			{
				stateList = new List<StateRow>();
				FsmState[] states = FsmEditor.SelectedFsm.States;
				foreach (FsmState fsmState in states)
				{
					StateRow item = new StateRow
					{
						state = fsmState,
						label = new GUIContent(fsmState.Name, fsmState.Name + ((!string.IsNullOrEmpty(fsmState.Description)) ? ("\n" + fsmState.Description) : ""))
					};
					stateList.Add(item);
				}
				stateList.Sort((StateRow a, StateRow b) => string.Compare(a.label.text, b.label.text, StringComparison.Ordinal));
			}
		}

		public override void DoGUI()
		{
			if (targetFsm != FsmEditor.SelectedFsm)
			{
				targetFsm = FsmEditor.SelectedFsm;
				InitGUI();
			}
			if (Event.current.type == EventType.MouseDown && Event.current.button == 0 && GUIUtility.hotControl == 0)
			{
				GUIUtility.keyboardControl = 0;
			}
			HandleKeyboardInput();
			DoToolbar();
			if (FsmEditorSettings.ShowHints)
			{
				GUILayout.Box(Strings.Hint_State_Selector, FsmEditorStyles.HintBox);
			}
			scrollPosition = GUILayout.BeginScrollView(scrollPosition);
			if (FsmEditor.SelectedFsm != null)
			{
				foreach (StateRow state in stateList)
				{
					DoStateRow(state);
				}
			}
			HighlighterHelper.EndScrollView("State List");
			DoAutoScroll();
			FsmEditorGUILayout.PanelDivider();
			GUILayout.BeginHorizontal();
			GUILayout.FlexibleSpace();
			GUILayout.EndHorizontal();
			EditorGUILayout.Space();
		}

		private void Update()
		{
			if (!FsmEditorSettings.DisableEditorWhenPlaying && lastSelectedState != FsmEditor.SelectedState)
			{
				lastSelectedState = FsmEditor.SelectedState;
				autoScroll = true;
				Repaint();
			}
		}

		public override void OnFsmChanged(Fsm fsm)
		{
			InitGUI();
		}

		private void DoAutoScroll()
		{
			if (FsmEditor.SelectedState != null && Event.current.type == EventType.Repaint && autoScroll)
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

		private static void DoStateRow(StateRow row)
		{
			if (FsmEditorGUILayout.TableRow(new GUIContent[1] { row.label }, new float[1] { 1f }, FsmEditor.SelectedStateName == row.state.Name, row.state.HasErrors) >= 0)
			{
				SelectState(row.state);
				GUIUtility.ExitGUI();
			}
			if (row.state == FsmEditor.SelectedState && Event.current.type == EventType.Repaint)
			{
				selectedRect = GUILayoutUtility.GetLastRect();
				selectedRect.y -= scrollPosition.y;
			}
		}

		private static void DoToolbar()
		{
			GUILayout.BeginHorizontal(EditorStyles.toolbar);
			GUILayout.Space(4f);
			if (GUILayout.Button(Labels.GetFullFsmLabel(FsmEditor.SelectedFsm), EditorStyles.toolbarDropDown))
			{
				Menus.ShowFsmOwnerSelectionMenu();
			}
			GUILayout.Space(4f);
			HighlighterHelper.EndHorizontal("FSM Selection");
		}

		private void HandleKeyboardInput()
		{
			if (Keyboard.IsGuiEventKeyboardShortcut())
			{
				switch (Event.current.keyCode)
				{
				default:
					return;
				case KeyCode.UpArrow:
					SelectPrevious();
					break;
				case KeyCode.DownArrow:
					SelectNext();
					break;
				}
				Event.current.Use();
				GUIUtility.ExitGUI();
			}
		}

		private static void SelectState(FsmState state)
		{
			FsmEditor.SelectState(state, frameState: true);
			FsmEditor.RepaintAll();
		}

		private void SelectPrevious()
		{
			if (FsmEditor.SelectedState != null)
			{
				int num = stateList.FindIndex((StateRow x) => x.state == FsmEditor.SelectedState);
				if (num > 0)
				{
					SelectState(stateList[num - 1].state);
				}
				autoScroll = true;
			}
		}

		private void SelectNext()
		{
			if (FsmEditor.SelectedState != null)
			{
				int num = stateList.FindIndex((StateRow x) => x.state == FsmEditor.SelectedState);
				if (num < FsmEditor.SelectedFsm.States.Length - 1)
				{
					SelectState(stateList[num + 1].state);
				}
				autoScroll = true;
			}
		}
	}
}
