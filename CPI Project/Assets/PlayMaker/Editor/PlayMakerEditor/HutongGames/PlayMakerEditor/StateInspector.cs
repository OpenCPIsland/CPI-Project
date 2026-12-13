using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.ActionsInternal;
using UnityEditor;
using UnityEditor.AnimatedValues;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	[Localizable(false)]
	public class StateInspector
	{
		private class Spacer
		{
			private readonly int atIndex;

			public readonly AnimFloat height;

			public static void Add(int atIndex, float height)
			{
				foreach (Spacer spacer in spacers)
				{
					if (spacer.atIndex == atIndex)
					{
						spacer.height.value += height;
						spacer.height.target = 0f;
						return;
					}
				}
				spacers.Add(new Spacer(atIndex, height));
			}

			private Spacer(int atIndex, float height)
			{
				this.atIndex = atIndex;
				this.height = new AnimFloat(height)
				{
					target = 0f,
					speed = 5f
				};
				this.height.valueChanged.AddListener(UpdateFx);
			}

			public static void Draw(int atIndex)
			{
				foreach (Spacer spacer in spacers)
				{
					if (spacer.atIndex == atIndex)
					{
						spacer.Draw();
					}
				}
			}

			private void Draw()
			{
				GUILayout.Box(GUIContent.none, GUIStyle.none, GUILayout.Height(height.value));
				FsmEditorGUILayout.Divider();
			}
		}

		public class DraggingActions
		{
			public List<FsmStateAction> actions;

			public FsmState fromState;
		}

		private static FsmStateAction mouseOverAction;

		private static FsmStateAction mouseDownAction;

		private static bool mouseOverActionTitlebar;

		private static Rect mouseOverActionRect;

		private static bool mouseOverActionPanel;

		private static List<FsmStateAction> selectedActions = new List<FsmStateAction>();

		private static FsmStateAction lastSelectedAction;

		private static FsmStateAction editingActionName;

		private static string nameError;

		private static string newActionName;

		private static bool isRepaint;

		private Vector2 mousePos;

		private Vector2 mousePosInScrollView;

		private static ScrollView scrollView;

		private Rect lastActionRect;

		private Vector2 descriptionScrollPos;

		private bool editingActions;

		private bool actionsDirty;

		private bool takeActionScreenshots;

		private int activeActionIndex;

		private static bool focusControl;

		private static readonly Dictionary<FsmStateAction, AnimBool> actionIsOpen = new Dictionary<FsmStateAction, AnimBool>();

		private static readonly Dictionary<FsmStateAction, Rect> actionArea = new Dictionary<FsmStateAction, Rect>();

		private static FsmState cachedState;

		private SerializedObject serializedOwner;

		private SerializedProperty stateProp;

		private static TextField nameField;

		private static readonly List<Spacer> spacers = new List<Spacer>();

		private bool inClosedHeader;

		public static List<FsmStateAction> SelectedActions => selectedActions ?? (selectedActions = new List<FsmStateAction>());

		public FsmStateAction SelectedAction
		{
			get
			{
				if (SelectedActions.Count != 1)
				{
					return null;
				}
				return SelectedActions[0];
			}
		}

		public FsmStateAction FirstSelectedAction
		{
			get
			{
				if (SelectedActions.Count <= 0)
				{
					return null;
				}
				return SelectedActions[0];
			}
		}

		public FsmStateAction LastSelectedAction
		{
			get
			{
				if (SelectedActions.Count <= 0)
				{
					return null;
				}
				return SelectedActions[selectedActions.Count - 1];
			}
		}

		public static bool ShowRequiredFieldFootnote { get; set; }

		public static Rect ActionsPanelRect { get; private set; }

		public static Vector2 ScrollPosition
		{
			get
			{
				InitScrollView();
				return scrollView.ScrollPosition;
			}
		}

		public static void Init()
		{
			FsmEditor.ReloadFSM();
			cachedState = null;
			nameError = "";
			actionIsOpen.Clear();
			actionArea.Clear();
			mouseDownAction = null;
			InitScrollView();
		}

		private static void InitScrollView()
		{
			if (scrollView == null)
			{
				scrollView = new ScrollView(FsmEditor.Window);
			}
			scrollView.Animate = FsmEditorSettings.AnimateUI;
		}

		public static void Close()
		{
			actionIsOpen.Clear();
			actionArea.Clear();
			InitScrollView();
		}

		public void Reset()
		{
			descriptionScrollPos = Vector2.zero;
			SanityCheckActionSelection();
			BuildIsOpenList();
			UpdateAutoSummarize();
			ActionsInitEditor();
			cachedState = FsmEditor.SelectedState;
			lastActionRect = default;
			FsmEditor.InvalidatePixelCache();
			InitSerializedProperties();
			Keyboard.ResetFocus(immediate: true);
			nameError = "";
			nameField = new TextField(FsmEditor.Window, GUIContent.none);
			nameField.ValidateText = ValidateNewStateName;
			nameField.EditCommited = SetStateName;
			nameField.FocusLost = SetStateName;
			nameField.Text = FsmEditor.SelectedStateName;
		}

		private void InitSerializedProperties()
		{
			if (FsmEditor.SelectedState == null)
			{
				return;
			}
			int stateIndex = Fsm.GetStateIndex(FsmEditor.SelectedFsm, FsmEditor.SelectedState);
			if (stateIndex == -1)
			{
				return;
			}
			serializedOwner = GUIHelpers.GetSerializedObject(FsmEditor.SelectedFsmOwner);
			if (serializedOwner != null)
			{
				string propertyPath = "fsm.states.Array.data[" + stateIndex + "]";
				stateProp = serializedOwner.FindProperty(propertyPath);
			}
		}

		private static void ActionsInitEditor()
		{
			if (FsmEditor.SelectedState != null && FsmEditor.SelectedState.ActionsLoaded)
			{
				FsmStateAction[] actions = FsmEditor.SelectedState.Actions;
				for (int i = 0; i < actions.Length; i++)
				{
					actions[i].InitEditor(FsmEditor.SelectedFsm);
				}
				FsmTemplateControlEditor.ClearCache();
			}
		}

		private static void UpdateAutoSummarize()
		{
			if (FsmEditor.SelectedState != null && FsmEditor.SelectedState.ActionsLoaded)
			{
				FsmStateAction[] actions = FsmEditor.SelectedState.Actions;
				for (int i = 0; i < actions.Length; i++)
				{
					UpdateAutoSummarize(actions[i]);
				}
			}
		}

		private static void BuildIsOpenList()
		{
			actionIsOpen.Clear();
			if (FsmEditorSettings.AnimateUI && FsmEditor.SelectedState != null && FsmEditor.SelectedState.ActionsLoaded)
			{
				FsmStateAction[] actions = FsmEditor.SelectedState.Actions;
				foreach (FsmStateAction fsmStateAction in actions)
				{
					AnimBool animBool = new AnimBool(fsmStateAction.IsOpen)
					{
						speed = 5f
					};
					animBool.valueChanged.AddListener(UpdateFx);
					actionIsOpen.Add(fsmStateAction, animBool);
				}
			}
		}

		public static void SanityCheckActionSelection()
		{
			if (selectedActions == null)
			{
				selectedActions = new List<FsmStateAction>();
				return;
			}
			if (FsmEditor.SelectedFsm == null || FsmEditor.SelectedState == null)
			{
				selectedActions.Clear();
				return;
			}
			List<FsmStateAction> list = new List<FsmStateAction>();
			foreach (FsmStateAction selectedAction in selectedActions)
			{
				if (!UnityEditor.ArrayUtility.Contains(FsmEditor.SelectedState.Actions, selectedAction))
				{
					list.Add(selectedAction);
				}
			}
			foreach (FsmStateAction item in list)
			{
				selectedActions.Remove(item);
				if (lastSelectedAction == item)
				{
					lastSelectedAction = null;
				}
			}
		}

		public void EditingActions()
		{
			actionsDirty = true;
			editingActions = true;
		}

		private void CommitActionEdits()
		{
			if (!actionsDirty || editingActions || GUIUtility.hotControl != 0)
			{
				return;
			}
			if (FsmEditor.SelectedState != null)
			{
				FsmEditor.SaveActions(FsmEditor.SelectedState);
				FsmStateAction[] actions = FsmEditor.SelectedState.Actions;
				foreach (FsmStateAction fsmStateAction in actions)
				{
					if (fsmStateAction.IsAutoNamed)
					{
						fsmStateAction.Name = fsmStateAction.AutoName();
					}
				}
				FsmEditor.SetFsmDirty();
			}
			actionsDirty = false;
		}

		public void Update()
		{
			actionsDirty |= FsmEditor.ActionEditor.Update();
			CommitActionEdits();
			ResetGuiState();
			UpdateActionSequence();
		}

		private void ResetGuiState()
		{
			editingActions = false;
			ShowRequiredFieldFootnote = false;
		}

		private void UpdateActionSequence()
		{
			FsmState selectedState = FsmEditor.SelectedState;
			if (selectedState != null && selectedState.IsSequence && selectedState.ActiveActionIndex != activeActionIndex)
			{
				activeActionIndex = selectedState.ActiveActionIndex;
				Repaint();
			}
		}

		public void OnGUI()
		{
			if (InspectorPanel.DoUsesTemplateUI())
			{
				GUILayout.FlexibleSpace();
				return;
			}
			if (serializedOwner == null)
			{
				HandleClickOnEmptySpace();
				return;
			}
			if (cachedState != FsmEditor.SelectedState)
			{
				Reset();
			}
			InitScrollView();
			CustomActionEditor.maxEditorWidth = FsmEditor.InspectorPanelWidth;
			if (scrollView.VerticalScrollbarVisible)
			{
				CustomActionEditor.maxEditorWidth -= FsmEditorStyles.ScrollBarWidth;
			}
			if (!ValidateSelection())
			{
				HandleClickOnEmptySpace();
				return;
			}
			serializedOwner.Update();
			EditorGUI.BeginChangeCheck();
			isRepaint = Event.current.type == EventType.Repaint;
			FsmState selectedState = FsmEditor.SelectedState;
			UpdateMouse();
			DoStateNameGUI(selectedState);
			DoActionsPanel();
			DoBottomPanel();
			HandleKeyboardInput();
			HandleDragAndDrop();
			UpdateMouseOverInfo(selectedState);
			if (EditorGUI.EndChangeCheck())
			{
				serializedOwner.ApplyModifiedProperties();
				FsmEditor.SaveActions(selectedState);
				FsmEditor.SetFsmDirty();
				actionsDirty = false;
			}
		}

		private void UpdateMouse()
		{
			if (Event.current.isMouse || Event.current.type == EventType.DragUpdated)
			{
				mousePos = Event.current.mousePosition;
			}
		}

		private void UpdateMouseOverInfo(FsmState state)
		{
			if (state == null)
			{
				return;
			}
			mouseOverActionPanel = ActionsPanelRect.Contains(mousePos);
			mouseOverAction = null;
			mouseOverActionTitlebar = false;
			mouseOverActionRect = Rect.zero;
			lastActionRect = Rect.zero;
			if (!mouseOverActionPanel || state.Actions.Length == 0)
			{
				return;
			}
			for (int i = 0; i < state.Actions.Length; i++)
			{
				FsmStateAction key = state.Actions[i];
				if (actionArea.TryGetValue(key, out var value) && value.Contains(mousePosInScrollView))
				{
					mouseOverAction = key;
					mouseOverActionTitlebar = mousePosInScrollView.y - value.y < 22f;
					mouseOverActionRect = value;
					break;
				}
			}
			FsmStateAction key2 = state.Actions[state.Actions.Length - 1];
			actionArea.TryGetValue(key2, out lastActionRect);
			if (lastSelectedAction != null && actionArea.TryGetValue(lastSelectedAction, out var value2))
			{
				scrollView.SetAutoScrollTarget(value2);
			}
		}

		private void HandleClickOnEmptySpace()
		{
			if (!FsmEditorGUILayout.ClickableEmptySpace())
			{
				return;
			}
			DeselectActions();
			if (Event.current.clickCount > 1)
			{
				FsmEditor.OpenActionWindow();
			}
			if (Event.current.rawType == EventType.ContextClick)
			{
				if (FsmEditor.SelectedState == null)
				{
					Menus.ShowStateSelectionContextMenu();
				}
				else
				{
					DoStateSettingsMenu();
				}
			}
			Event.current.Use();
		}

		private static bool ValidateSelection()
		{
			if (FsmEditor.SelectedFsm == null)
			{
				return false;
			}
			if (FsmEditor.SelectedState == null)
			{
				if (FsmEditorSettings.ShowHints)
				{
					GUILayout.Box(Strings.Hint_State_Inspector, FsmEditorStyles.HintBox);
				}
				return false;
			}
			return true;
		}

		private void DoStateNameGUI(FsmState state)
		{
			GUILayout.BeginVertical(FsmEditorStyles.TopBarBG);
			GUILayout.BeginHorizontal(FsmEditorStyles.StandardPadding);
			nameField.OnGUI();
			GUIHelpers.BeginGuiColor(PlayMakerPrefs.Colors[state.ColorIndex]);
			if (GUILayout.Button(GUIContent.none, FsmEditorStyles.ColorSwatch, GUILayout.Width(16f), GUILayout.Height(16f)))
			{
				Menus.AddColorMenu(new GenericMenu(), "", state.ColorIndex, EditorCommands.SetStateColorIndex).ShowAsContext();
			}
			GUIHelpers.EndGuiColor();
			if (FsmEditorGUILayout.SettingsButton())
			{
				DoStateSettingsMenu();
			}
			GUILayout.EndHorizontal();
			if (!string.IsNullOrEmpty(nameError))
			{
				GUILayout.Box(nameError, FsmEditorStyles.ErrorBox);
			}
			if (FsmEditorSettings.ShowHints)
			{
				GUILayout.Box(Strings.Hint_State_Inspector_Workflow, FsmEditorStyles.HintBox);
			}
			if (FsmEditorSettings.ShowStateDescription)
			{
				string text = FsmEditorGUILayout.ScrollableTextAreaWithHint(ref descriptionScrollPos, state.Description, Strings.Label_Description___, GUILayout.ExpandHeight(expand: true));
				if (text != state.Description)
				{
					state.Description = text;
					FsmEditor.GraphView.UpdateStateSize(state);
					FsmEditor.SetFsmDirty(errorCheck: false);
				}
			}
			else
			{
				GUILayout.Space(2f);
			}
			GUILayout.Space(2f);
			GUILayout.EndVertical();
		}

		private static bool ValidateNewStateName(string newName)
		{
			nameError = FsmEditor.SelectedFsm.ValidateNewStateName(FsmEditor.SelectedState, newName);
			return string.IsNullOrEmpty(nameError);
		}

		private static void SetStateName(TextField textField)
		{
			if (string.IsNullOrEmpty(nameError))
			{
				EditorCommands.RenameState(FsmEditor.SelectedState, textField.Text);
			}
		}

		private void DoActionsPanel()
		{
			if (DebugFlow.ActiveAndScrubbing)
			{
				GUILayout.Box((FsmEditorSettings.EnableDebugFlow && FsmEditor.SelectedFsmDebugFlowEnabled) ? Strings.Hint_DebugFlow : Strings.Hint_DebugFlow_Disabled, FsmEditorStyles.HintBox);
			}
			GUILayout.BeginVertical();
			DoActionsListGUI(FsmEditor.SelectedState);
			GUILayout.EndVertical();
			switch (Event.current.type)
			{
			case EventType.Repaint:
				ActionsPanelRect = GUILayoutUtility.GetLastRect();
				if (takeActionScreenshots)
				{
					takeActionScreenshots = false;
					DocHelpers.EndStateActionListCapture();
				}
				break;
			case EventType.ContextClick:
				DoStateSettingsMenu();
				break;
			}
			GUI.enabled = true;
		}

		private static void UpdateFx()
		{
			Repaint();
			foreach (Spacer item in spacers.Where((Spacer d) => d.height.value < 0.01f).ToList())
			{
				spacers.Remove(item);
			}
		}

		private void DoActionsListGUI(FsmState state)
		{
			if (!ActionsListIsValid(state))
			{
				FsmEditor.SelectedFsm.Reload();
			}
			ActionEditor.FSMEventTargetContextGlobal = null;
			FsmEditor.ActionEditor.Reset();
			inClosedHeader = false;
			if (FsmEditorSettings.ShowHints)
			{
				DoHints(state);
			}
			scrollView.Begin(enabled: true);
			HighlighterHelper.SetScrollPosition(scrollView.ScrollPosition);
			HighlighterHelper.StartArea(scrollView.Area);
			if (Event.current.isMouse || Event.current.type == EventType.DragUpdated)
			{
				mousePosInScrollView = Event.current.mousePosition;
			}
			if (DebugFlow.ActiveAndScrubbing)
			{
				GUI.enabled = false;
			}
			GUILayout.Space(2f);
			GUILayout.BeginVertical();
			for (int i = 0; i < state.Actions.Length; i++)
			{
				if (FsmEditorSettings.AnimateUI)
				{
					Spacer.Draw(i);
				}
				FsmStateAction fsmStateAction = state.Actions[i];
				if (fsmStateAction == null)
				{
					continue;
				}
				try
				{
					DoActionGUI(fsmStateAction);
					if (isRepaint)
					{
						actionArea[fsmStateAction] = GUILayoutUtility.GetLastRect();
					}
				}
				catch (Exception ex)
				{
					if (ex is ExitGUIException)
					{
						throw;
					}
					EditorGUILayout.HelpBox(Strings.Error_Editing_Action + Environment.NewLine + ex.Message, MessageType.Error);
				}
				if (takeActionScreenshots && isRepaint)
				{
					DocHelpers.CaptureStateInspectorAction(GUILayoutUtility.GetLastRect(), fsmStateAction.ToString(), i);
				}
			}
			if (state.Actions.Length != 0)
			{
				DrawSplitLine();
			}
			HighlighterHelper.EndVertical("Action List");
			HandleClickOnEmptySpace();
			DrawDropInsertLine();
			scrollView.End();
		}

		private bool ActionsListIsValid(FsmState state)
		{
			if (state.Actions.Length != 0)
			{
				FsmStateAction fsmStateAction = state.Actions[0];
				if (fsmStateAction != null && fsmStateAction.GetType() == typeof(FsmStateAction))
				{
					UnityEngine.Debug.LogWarning("Re-init FsmStateAction");
					return false;
				}
			}
			return true;
		}

		private void DoHints(FsmState state)
		{
			if (state.Actions.Length == 0)
			{
				GUILayout.Box(Strings.Hint_Use_Action_Browser_To_Add_Actions, FsmEditorStyles.HintBox);
			}
			else
			{
				GUILayout.Box((Application.platform == RuntimePlatform.OSXEditor) ? Strings.Hint_Action_Shortcuts_OSX : Strings.Hint_Action_Shortcuts, FsmEditorStyles.HintBox);
			}
			if (state.IsSequence)
			{
				GUILayout.Box(Strings.Hint_Sequence_States, FsmEditorStyles.HintBox);
			}
			FsmEditorGUILayout.Divider();
		}

		private static bool IsActionBeingDragged(FsmStateAction action)
		{
			if (DragAndDropManager.IsDragging && DragAndDropManager.MoveActions != null)
			{
				return selectedActions.Contains(action);
			}
			return false;
		}

		private void DoActionGUI(FsmStateAction action)
		{
			if (FsmEditor.SelectedState == null)
			{
				return;
			}
			Header header = action as Header;
			bool flag = header != null;
			if (!flag && inClosedHeader)
			{
				return;
			}
			action.Init(FsmEditor.SelectedState);
			bool flag2 = IsActionBeingDragged(action);
			bool num = FsmEditorSettings.DimFinishedActions && !DebugFlow.ActiveAndScrubbing && Application.isPlaying && (!action.Active || !FsmEditor.SelectedState.Active);
			if (flag)
			{
				GUILayout.Space(5f);
				inClosedHeader = !header.IsOpen;
			}
			GUIHelpers.BeginGuiColor((num | flag2) ? FsmEditorStyles.DimmedStateColor : GUI.color);
			EditorGUILayout.BeginVertical();
			EditorGUI.BeginDisabledGroup(flag2);
			DoActionTitlebar(action, flag2);
			EditorGUI.EndDisabledGroup();
			EditorGUI.BeginDisabledGroup(!action.Enabled && !flag);
			AnimBool value = null;
			if (FsmEditorSettings.AnimateUI && actionIsOpen.TryGetValue(action, out value))
			{
				EditorGUILayout.BeginFadeGroup(value.faded);
			}
			if ((value != null && value.faded > 0f) || action.IsOpen)
			{
				if (FsmEditor.ActionEditor.OnGUI(action))
				{
					actionsDirty = true;
				}
				string text = action.ErrorCheck();
				if (!string.IsNullOrEmpty(text) && !text.StartsWith("@"))
				{
					GUILayout.Box(text, FsmEditorStyles.ActionErrorBox);
				}
				List<string> runtimeErrors = FsmErrorChecker.GetRuntimeErrors(action);
				if (runtimeErrors.Count > 0)
				{
					foreach (string item in runtimeErrors)
					{
						GUILayout.Box(item, FsmEditorStyles.ActionErrorBox);
					}
				}
			}
			if (FsmEditorSettings.AnimateUI && value != null)
			{
				EditorGUILayout.EndFadeGroup();
			}
			GUIHelpers.EndGuiColor();
			EditorGUI.EndDisabledGroup();
			if (flag)
			{
				GUILayout.Space(6f);
			}
			if (!action.State.IsSequence)
			{
				if (action.IsOpen)
				{
					GUILayout.Space(6f);
				}
			}
			else if (action != FsmEditor.SelectedState.Actions[FsmEditor.SelectedState.Actions.Length - 1])
			{
				FsmEditorGUILayout.SequenceDivider();
			}
			EditorGUILayout.EndVertical();
			if (mouseOverAction != action || !mouseOverActionTitlebar)
			{
				return;
			}
			switch (Event.current.type)
			{
			case EventType.MouseDown:
				mouseDownAction = action;
				SelectAction(action);
				if (Event.current.clickCount > 1)
				{
					EditActionName(action);
				}
				Event.current.Use();
				break;
			case EventType.MouseUp:
				mouseDownAction = null;
				if (!Event.current.shift && !Event.current.control)
				{
					selectedActions.Clear();
					AddActionToSelection(lastSelectedAction);
				}
				break;
			}
		}

		private void DrawSplitLine()
		{
			Rect rect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none, GUILayout.Height(2f));
			if (isRepaint)
			{
				rect.height = 1f;
				GUI.DrawTexture(rect, FsmEditorStyles.SplitLine);
			}
		}

		private void DrawSplitLine(Rect rect)
		{
			rect.height = 1f;
			GUI.DrawTexture(rect, FsmEditorStyles.SplitLine);
		}

		private void DoActionTitlebar(FsmStateAction action, bool isBeingDragged)
		{
			CustomActionEditor customEditor = CustomActionEditors.GetCustomEditor(action);
			bool flag = customEditor != null;
			bool flag2 = FsmErrorChecker.ActionHasErrors(action);
			bool flag3 = action is Header;
			DrawState drawState = FsmDrawState.GetDrawState(FsmEditor.SelectedFsm, FsmEditor.SelectedState, action);
			Color color = FsmEditorStyles.ActionColors[(int)drawState];
			bool flag4 = IsActionSelected(action) && !isBeingDragged;
			EditorGUILayout.BeginHorizontal(flag4 ? FsmEditorStyles.SelectedRow : FsmEditorStyles.ActionTitlebar);
			bool flag5 = FsmEditorGUILayout.ActionFoldout(action.IsOpen);
			if (flag5 != action.IsOpen)
			{
				if (EditorGUI.actionKey)
				{
					EditorCommands.OpenAllActions(FsmEditor.SelectedState, flag5);
					foreach (KeyValuePair<FsmStateAction, AnimBool> item in actionIsOpen)
					{
						item.Value.target = action.IsOpen;
					}
				}
				else
				{
					ToggleActionIsOpen(action);
				}
				Keyboard.ResetFocus();
			}
			bool flag6 = !flag || customEditor.showCategoryIcon;
			if (flag6)
			{
				Texture categoryIcon = Actions.GetCategoryIcon(action.GetType());
				if (categoryIcon != null)
				{
					GUILayout.Label(categoryIcon, GUIStyle.none, GUILayout.MaxWidth(16f), GUILayout.Height(15f));
					GUILayout.Space(2f);
				}
			}
			GUIHelpers.BeginGuiColorKeepAlpha(color);
			bool flag7 = !flag || customEditor.showEnabledCheckbox;
			if (flag7)
			{
				bool flag8 = GUILayout.Toggle(action.Enabled, "", FsmEditorStyles.ActionToggle);
				if (flag8 != action.Enabled)
				{
					if (EditorGUI.actionKey)
					{
						EditorCommands.EnableAllActions(FsmEditor.SelectedState, flag8);
					}
					else
					{
						EditorCommands.EnableAction(action, flag8);
					}
				}
			}
			string actionLabel = Labels.GetActionLabel(action);
			bool flag9 = editingActionName == action;
			if (flag9)
			{
				DoEditActionName(action);
			}
			else
			{
				if (flag2 && !flag3)
				{
					FsmEditorContent.ErrorIcon.tooltip = FsmErrorChecker.GetActionErrors(action);
					GUILayout.Box(FsmEditorContent.ErrorIcon, FsmEditorStyles.InlineErrorIcon);
				}
				else
				{
					GUILayout.Box(GUIContent.none, GUIStyle.none);
				}
				GUIStyle style;
				if (flag3)
				{
					style = (flag4 ? FsmEditorStyles.ActionHeaderSelected : FsmEditorStyles.ActionHeader);
				}
				else
				{
					style = (flag4 ? FsmEditorStyles.ActionTitleSelected : FsmEditorStyles.ActionTitle);
				}
				int num = 62 + (flag7 ? 16 : 0) + (flag6 ? 16 : 0) + (flag2 ? 16 : 0) + (scrollView.VerticalScrollbarVisible ? FsmEditorStyles.ScrollBarWidth : 0);
				GUILayout.Box(actionLabel, style, GUILayout.MaxWidth(FsmEditor.InspectorPanelWidth - (float)num));
			}
			if (Event.current.keyCode == KeyCode.F2 && SelectedAction == action)
			{
				EditActionName(action);
				Repaint();
			}
			GUIHelpers.EndGuiColor();
			if (!flag9)
			{
				GUILayout.FlexibleSpace();
			}
			else
			{
				GUILayout.Space(10f);
			}
			if (Actions.ActionHasSceneGUI(action.GetType()))
			{
				FsmEditorGUILayout.SceneGizmoIcon(Strings.Tooltip_Uses_scene_gizmos);
			}
			if (FsmEditorGUILayout.HelpButtonSmall(Actions.GetTooltip(action)))
			{
				EditorCommands.OpenWikiPage(action);
				SelectAction(action);
			}
			if (FsmEditorGUILayout.SettingsButton())
			{
				DoActionContextMenu(action);
				SelectAction(action);
			}
			EditorGUILayout.EndHorizontal();
			if (flag4 && isRepaint)
			{
				DrawSplitLine(GUILayoutUtility.GetLastRect());
			}
			DrawActionProgressBar(action, color);
			if (action.IsOpen)
			{
				GUILayout.Space(3f);
			}
		}

		private void DrawActionProgressBar(FsmStateAction action, Color actionColor)
		{
			if (isRepaint && Application.isPlaying && action.Active && action.State.Active)
			{
				Rect lastRect = GUILayoutUtility.GetLastRect();
				float progress = action.GetProgress();
				if (progress > 0f)
				{
					lastRect.height = 1f;
					lastRect.y--;
					lastRect.width *= progress;
					GUIHelpers.DrawTexture(lastRect, EditorGUIUtility.whiteTexture, actionColor);
					Repaint();
				}
			}
		}

		private static void DoEditActionName(FsmStateAction action)
		{
			GUI.SetNextControlName("EditActionName");
			newActionName = EditorGUILayout.TextField(newActionName, GUILayout.ExpandWidth(expand: true));
			if (focusControl)
			{
				GUI.FocusControl("EditActionName");
				focusControl = false;
			}
			if (GUI.GetNameOfFocusedControl() != "EditActionName")
			{
				CommitActionNameEdit(action);
			}
			if (FsmEditorGUILayout.ResetButton())
			{
				EditorCommands.ResetActionName(action);
				UpdateAutoSummarize(action);
				editingActionName = null;
				Repaint();
			}
			if (Event.current.isKey)
			{
				if (Keyboard.EnterKeyPressed())
				{
					CommitActionNameEdit(action);
				}
				if (Event.current.keyCode == KeyCode.Escape)
				{
					editingActionName = null;
					Repaint();
				}
			}
		}

		private static void CommitActionNameEdit(FsmStateAction action)
		{
			EditorCommands.RenameAction(action, newActionName);
			UpdateAutoSummarize(action);
			editingActionName = null;
			Repaint();
		}

		private void DrawDropInsertLine()
		{
			if (FsmEditor.MouseOverInspector && mouseOverActionPanel && (DragAndDropManager.IsDragging || DragAndDropManager.IsDraggingObject))
			{
				GUI.Box((mouseOverAction != null) ? new Rect(0f, mouseOverActionRect.y - 2f, FsmEditor.InspectorPanelWidth, 4f) : new Rect(0f, lastActionRect.y + lastActionRect.height, FsmEditor.InspectorPanelWidth, 4f), "", FsmEditorStyles.InsertLine);
				Repaint();
			}
		}

		private void HandleDragAndDrop()
		{
			if (!FsmEditor.GraphView.IsDragging)
			{
				EventType type = Event.current.type;
				if (!DragAndDropManager.IsDragging && type == EventType.MouseDrag && mouseDownAction != null)
				{
					StartDragSelectedActions();
				}
				if (type == EventType.DragUpdated || type == EventType.DragPerform)
				{
					UpdateDragAndDrop();
				}
			}
		}

		private void UpdateUnityObjectDrag()
		{
			UnityEngine.Object[] objectReferences = DragAndDrop.objectReferences;
			if (objectReferences == null || objectReferences.Length == 0)
			{
				return;
			}
			UnityEngine.Object obj = objectReferences[0];
			if (!(obj == null))
			{
				DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
				if (Event.current.type == EventType.DragPerform)
				{
					mouseDownAction = null;
					ActionUtility.ShowObjectContextMenu(FsmEditor.SelectedFsm, FsmEditor.SelectedState, obj, mouseOverAction);
				}
			}
		}

		[Localizable(false)]
		private static void StartDragSelectedActions()
		{
			if (selectedActions.Count != 0 && DragAndDropManager.StartMoveActions(new DraggingActions
			{
				actions = new List<FsmStateAction>(selectedActions),
				fromState = FsmEditor.SelectedState
			}))
			{
				CopyActions(selectedActions);
			}
		}

		private void UpdateDragAndDrop()
		{
			switch (DragAndDropManager.mode)
			{
			case DragAndDropManager.DragMode.None:
				UpdateUnityObjectDrag();
				break;
			case DragAndDropManager.DragMode.AddAction:
				UpdateDragNewAction();
				break;
			case DragAndDropManager.DragMode.MoveActions:
				UpdateDragSelectedActions();
				break;
			case DragAndDropManager.DragMode.AddTemplate:
				UpdateDragTemplate();
				break;
			}
			Repaint();
		}

		private void UpdateDragSelectedActions()
		{
			DragAndDropManager.SetStandardVisualMode();
			if (Event.current.type == EventType.DragPerform)
			{
				DropDraggedActions();
				mouseDownAction = null;
			}
		}

		[Localizable(false)]
		private void UpdateDragNewAction()
		{
			DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
			if (Event.current.type == EventType.DragPerform && DragAndDropManager.AddAction != null)
			{
				DropNewAction(DragAndDropManager.AddAction);
				mouseDownAction = null;
			}
		}

		private void UpdateDragTemplate()
		{
			DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
			if (Event.current.type == EventType.DragPerform)
			{
				DropTemplate(DragAndDropManager.AddTemplate);
				mouseDownAction = null;
			}
		}

		private void EndDragAndDrop()
		{
			DragAndDropManager.Reset();
		}

		private static void DoBottomPanel()
		{
			GUILayout.BeginVertical(FsmEditorStyles.BottomBarBG);
			if (ShowRequiredFieldFootnote)
			{
				GUILayout.Label(Strings.Hint_Required_Fields, EditorStyles.boldLabel);
			}
			EditorGUILayout.BeginHorizontal();
			GUILayout.Space(5f);
			bool flag = GUILayout.Toggle(FsmEditorSettings.DebugActionParameters, FsmEditorContent.DebugActions, FsmEditorStyles.ToolbarCheckbox);
			if (flag != FsmEditorSettings.DebugActionParameters)
			{
				FsmEditorSettings.DebugActionParameters = flag;
				FsmEditorSettings.SaveSettings();
			}
			HighlighterHelper.FromGUILayout("Debug");
			GUILayout.Space(5f);
			bool flag2 = GUILayout.Toggle(FsmEditor.SelectedState.HideUnused, FsmEditorContent.HideUnused, FsmEditorStyles.ToolbarCheckbox);
			if (flag2 != FsmEditor.SelectedState.HideUnused)
			{
				FsmEditor.SelectedState.HideUnused = flag2;
				FsmEditor.SetFsmDirty(errorCheck: false);
			}
			HighlighterHelper.FromGUILayout("Hide Unused");
			GUILayout.FlexibleSpace();
			if (GUILayout.Button(new GUIContent(Strings.Label_Action_Browser, Strings.Tooltip_Action_Browser)))
			{
				FsmEditor.OpenActionWindow();
				GUIUtility.ExitGUI();
			}
			EditorGUILayout.EndHorizontal();
			if (FsmEditorSettings.ShowHints)
			{
				GUILayout.Box(Strings.Hint_Action_Browser_Workflow, FsmEditorStyles.HintBox);
			}
			GUILayout.EndVertical();
		}

		public void ResetScrollPosition()
		{
			InitScrollView();
			scrollView.ScrollToTop();
		}

		private void HandleKeyboardInput()
		{
			if (!FsmEditor.InspectorHasFocus || Event.current.type != EventType.KeyDown || GUIUtility.hotControl != 0 || GUIUtility.keyboardControl != 0)
			{
				return;
			}
			switch (Event.current.keyCode)
			{
			case KeyCode.UpArrow:
				if (EditorGUI.actionKey)
				{
					MoveActionsUp();
				}
				else
				{
					SelectPreviousAction();
				}
				break;
			case KeyCode.DownArrow:
				if (EditorGUI.actionKey)
				{
					MoveActionsDown();
				}
				else
				{
					SelectNextAction();
				}
				break;
			case KeyCode.Return:
			case KeyCode.Space:
				ToggleSelectedActionOpen();
				break;
			}
		}

		private void DoStateSettingsMenu()
		{
			GenerateStateSettingsMenu().ShowAsContext();
		}

		private GenericMenu GenerateStateSettingsMenu()
		{
			GenericMenu genericMenu = new GenericMenu();
			genericMenu.AddItem(new GUIContent(Strings.Action_Sequence), FsmEditor.SelectedState.IsSequence, EditorCommands.ToggleIsSequence, FsmEditor.SelectedState);
			genericMenu.AddSeparator("");
			genericMenu.AddItem(new GUIContent("Add Header"), on: false, () =>
			{
				AddActionToTop(typeof(Header));
			});
			genericMenu.AddItem(new GUIContent("Add Comment"), on: false, () =>
			{
				AddActionToTop(Actions.GetCommentAction());
			});
			genericMenu.AddItem(new GUIContent(Strings.Menu_Show_State_Description), FsmEditorSettings.ShowStateDescription, ToggleShowStateDescription);
			genericMenu.AddItem(new GUIContent(Strings.Menu_Dim_Unused_Parameters), FsmEditorSettings.DimUnusedActionParameters, ToggleDimUnusedParameters);
			string root = Strings.Menu_Set_State_Color.Split('/')[0];
			genericMenu = Menus.AddColorMenu(genericMenu, root, FsmEditor.SelectedState.ColorIndex, EditorCommands.SetStateColorIndex);
			genericMenu.AddSeparator("");
			genericMenu.AddItem(FsmEditorContent.MenuSelectAllActions, on: false, SelectAllActions);
			if (selectedActions.Count > 0)
			{
				genericMenu.AddItem(FsmEditorContent.MenuCopySelectedActions, on: false, CopySelectedActions);
			}
			else
			{
				genericMenu.AddDisabledItem(FsmEditorContent.MenuCopySelectedActions);
			}
			if (FsmEditor.Clipboard.CanPasteActions())
			{
				genericMenu.AddItem(FsmEditorContent.MenuPasteActions, on: false, PasteActions);
			}
			else
			{
				genericMenu.AddDisabledItem(FsmEditorContent.MenuPasteActions);
			}
			genericMenu.AddSeparator("");
			genericMenu.AddItem(new GUIContent(Strings.Menu_Delete_All_Actions), on: false, DeleteAllActions);
			genericMenu.AddSeparator("");
			genericMenu.AddItem(new GUIContent(Strings.Menu_Action_Browser), on: false, FsmEditor.OpenActionWindow);
			genericMenu.AddSeparator("");
			genericMenu.AddItem(new GUIContent(Strings.Menu_Online_Help), on: false, OpenOnlineHelp);
			return genericMenu;
		}

		private static void OpenOnlineHelp()
		{
			EditorCommands.OpenWikiPage(WikiPages.StateInspector);
		}

		private static void ToggleShowStateDescription()
		{
			FsmEditorSettings.ShowStateDescription = !FsmEditorSettings.ShowStateDescription;
			FsmEditorSettings.SaveSettings();
		}

		private static void ToggleDimUnusedParameters()
		{
			FsmEditorSettings.DimUnusedActionParameters = !FsmEditorSettings.DimUnusedActionParameters;
			FsmEditorSettings.SaveSettings();
		}

		private void DoActionContextMenu(FsmStateAction action)
		{
			GenerateActionContextMenu(action).ShowAsContext();
		}

		private GenericMenu GenerateActionContextMenu(FsmStateAction action)
		{
			GenericMenu genericMenu = new GenericMenu();
			genericMenu.AddItem(new GUIContent(Strings.Menu_Reset), on: false, ResetAction, action);
			genericMenu.AddSeparator("");
			genericMenu.AddItem(new GUIContent(Strings.Menu_Edit_Name), on: false, EditActionName, action);
			genericMenu.AddItem(new GUIContent(Strings.Menu_Auto_Name), action.IsAutoNamed, AutoName, action);
			genericMenu.AddItem(new GUIContent("Add Header"), on: false, () =>
			{
				AddActionBeforeSelectedAction(typeof(Header));
			});
			genericMenu.AddItem(new GUIContent("Add Comment"), on: false, () =>
			{
				AddActionBeforeSelectedAction(Actions.GetCommentAction());
			});
			genericMenu.AddSeparator("");
			genericMenu.AddItem(FsmEditorContent.MenuCopySelectedActions, on: false, CopySelectedActions);
			if (FsmEditor.Clipboard.CanPasteActions())
			{
				genericMenu.AddItem(new GUIContent(Strings.Menu_Paste_Actions_Before), on: false, PasteActionsBeforeSelected);
				genericMenu.AddItem(new GUIContent(Strings.Menu_Paste_Actions_Replace), on: false, PasteActionsReplaceSelected);
				genericMenu.AddItem(new GUIContent(Strings.Menu_Paste_Actions_After), on: false, PasteActionsAfterSelected);
			}
			else
			{
				genericMenu.AddDisabledItem(FsmEditorContent.MenuPasteActions);
			}
			genericMenu.AddSeparator("");
			genericMenu.AddItem(new GUIContent("Move To Top"), on: false, MoveActionsToTop);
			genericMenu.AddItem(new GUIContent("Move Up"), on: false, MoveActionsUp);
			genericMenu.AddItem(new GUIContent("Move Down"), on: false, MoveActionsDown);
			genericMenu.AddItem(new GUIContent("Move To Bottom"), on: false, MoveActionsToBottom);
			genericMenu.AddSeparator("");
			genericMenu.AddItem(new GUIContent(Strings.Menu_Edit_Script), on: false, ActionScripts.EditAsset, action);
			genericMenu.AddItem(new GUIContent(Strings.Menu_Find_Action_In_Browser), on: false, FindActionInBrowser, action);
			if (Actions.CategoryContainsAction("Favorites", action.GetType()))
			{
				genericMenu.AddItem(new GUIContent(Strings.Menu_Remove_From_Favorrites), on: false, ActionSelector.RemoveFromFavorites, action.GetType());
			}
			else
			{
				genericMenu.AddItem(new GUIContent(Strings.Menu_Add_To_Favorites), on: false, ActionSelector.AddToFavorites, action.GetType());
			}
			genericMenu.AddSeparator("");
			string text = ((action is Header) ? "Remove Header" : Strings.Menu_Remove_Action);
			if (IsActionSelected(action))
			{
				if (selectedActions.Count > 1)
				{
					text = "Remove Actions";
				}
				genericMenu.AddItem(new GUIContent(text), on: false, () =>
				{
					DeleteSelectedActions();
				});
			}
			else
			{
				genericMenu.AddItem(new GUIContent(text), on: false, RemoveAction, action);
			}
			if (action is Header)
			{
				genericMenu.AddItem(new GUIContent("Convert Header to Comment"), on: false, () =>
				{
					ConvertHeaderToComment(action);
				});
			}
			if (action.GetType() == Actions.GetCommentAction())
			{
				genericMenu.AddItem(new GUIContent("Convert Comment to Header"), on: false, () =>
				{
					ConvertCommentToHeader(action);
				});
			}
			return AddCustomSettingsMenuItems(genericMenu, action);
		}

		private static void ConvertCommentToHeader(FsmStateAction comment)
		{
			if (!(comment.GetType() != Actions.GetCommentAction()))
			{
				FsmState selectedState = FsmEditor.SelectedState;
				if (selectedState != null)
				{
					FsmEditor.RecordUndo("Convert Comment to Header");
					Header header = (Header)selectedState.InsertAction(typeof(Header), comment);
					header.InitEditor(selectedState.Fsm);
					header.comment = Actions.GetComment(comment);
					selectedState.DeleteAction(comment);
					FsmEditor.UpdateActionUsage();
				}
			}
		}

		private static void ConvertHeaderToComment(FsmStateAction header)
		{
			if (header is Header)
			{
				FsmState selectedState = FsmEditor.SelectedState;
				if (selectedState != null)
				{
					FsmEditor.RecordUndo("Convert Header to Comment");
					FsmStateAction fsmStateAction = selectedState.InsertAction(Actions.GetCommentAction(), header);
					fsmStateAction.InitEditor(selectedState.Fsm);
					Actions.SetComment(fsmStateAction, ((Header)header).comment);
					selectedState.DeleteAction(header);
					FsmEditor.UpdateActionUsage();
				}
			}
		}

		private static GenericMenu AddCustomSettingsMenuItems(GenericMenu menu, FsmStateAction action)
		{
			int num = 0;
			MethodInfo[] methods = action.GetType().GetMethods(BindingFlags.FlattenHierarchy | BindingFlags.Public | BindingFlags.Static);
			Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
			MethodInfo[] array = methods;
			foreach (MethodInfo methodInfo in array)
			{
				object[] customAttributes = methodInfo.GetCustomAttributes(typeof(SettingsMenuItemStateAttribute), inherit: true);
				if (customAttributes.Length != 0)
				{
					if (methodInfo.ReturnType != typeof(bool) && methodInfo.GetParameters().Length != 0)
					{
						UnityEngine.Debug.LogWarning("SettingsMenuItemStateAttribute on method: " + methodInfo.Name + "\\nMethod should return bool and have no parameters!");
						continue;
					}
					SettingsMenuItemStateAttribute settingsMenuItemStateAttribute = (SettingsMenuItemStateAttribute)customAttributes[0];
					dictionary.Add(settingsMenuItemStateAttribute.MenuItem, (bool)methodInfo.Invoke(null, null));
				}
			}
			array = methods;
			foreach (MethodInfo methodInfo2 in array)
			{
				object[] customAttributes2 = methodInfo2.GetCustomAttributes(typeof(SettingsMenuItemAttribute), inherit: true);
				if (customAttributes2.Length == 0)
				{
					continue;
				}
				if (methodInfo2.ReturnType != typeof(void) && methodInfo2.GetParameters().Length != 0)
				{
					UnityEngine.Debug.LogWarning("SettingsMenuItemAttribute on method: " + methodInfo2.Name + "\\nMethod should return void and have no parameters!");
					continue;
				}
				if (num == 0)
				{
					menu.AddSeparator("");
				}
				SettingsMenuItemAttribute settingsMenuItemAttribute = (SettingsMenuItemAttribute)customAttributes2[0];
				GenericMenu.MenuFunction func = Delegate.CreateDelegate(typeof(GenericMenu.MenuFunction), methodInfo2) as GenericMenu.MenuFunction;
				dictionary.TryGetValue(settingsMenuItemAttribute.MenuItem, out var value);
				menu.AddItem(new GUIContent(settingsMenuItemAttribute.MenuItem), value, func);
				num++;
			}
			return menu;
		}

		private static void AutoName(object userdata)
		{
			EditorCommands.AutoNameAction((FsmStateAction)userdata);
		}

		private static void EditActionName(object userdata)
		{
			EditActionName((FsmStateAction)userdata);
		}

		private static void EditActionName(FsmStateAction action)
		{
			focusControl = true;
			editingActionName = action;
			newActionName = Labels.GetActionLabel(action);
		}

		private static void ResetAction(object userdata)
		{
			EditorCommands.ResetAction((FsmStateAction)userdata);
		}

		private static void RemoveAction(object userdata)
		{
			FsmStateAction action = (FsmStateAction)userdata;
			if (FsmEditorSettings.AnimateUI)
			{
				AddSpacer(action);
			}
			FsmEditor.SelectedState.DeleteAction(action);
		}

		private static void AddSpacers(List<FsmStateAction> actions)
		{
			if (FsmEditor.SelectedState == null)
			{
				return;
			}
			List<FsmStateAction> list = new List<FsmStateAction>(FsmEditor.SelectedState.Actions);
			foreach (FsmStateAction action in actions)
			{
				int atIndex = list.IndexOf(action);
				if (actionArea.TryGetValue(action, out var value))
				{
					Spacer.Add(atIndex, value.height);
				}
				list.Remove(action);
			}
		}

		private static void AddSpacer(FsmStateAction action)
		{
			int actionIndex = GetActionIndex(action);
			if (actionArea.TryGetValue(action, out var value))
			{
				Spacer.Add(actionIndex, value.height);
			}
		}

		private static void FindActionInBrowser(object userdata)
		{
			ActionSelector.FindAction(((FsmStateAction)userdata).GetType());
		}

		private void FillGapsInSelection()
		{
			if (SelectedActions.Count > 0)
			{
				MultiSelectToAction(LastSelectedAction);
			}
		}

		private void MoveActionsToTop()
		{
			if (FsmEditor.DisconnectCheck())
			{
				FillGapsInSelection();
				if (Actions.GetLowestActionIndex(FsmEditor.SelectedState, SelectedActions) != 0)
				{
					FsmEditor.RecordUndo(Strings.Command_Move_Actions);
					CopyActions(SelectedActions);
					FsmEditor.SelectedState.DeleteActions(SelectedActions, undo: false);
					PasteActionsAtIndex(0, undo: false);
					lastSelectedAction = SelectedActions[0];
					AutoScroll();
					Repaint();
				}
			}
		}

		private void MoveActionsUp()
		{
			if (FsmEditor.DisconnectCheck())
			{
				FillGapsInSelection();
				int lowestActionIndex = Actions.GetLowestActionIndex(FsmEditor.SelectedState, SelectedActions);
				if (lowestActionIndex != 0)
				{
					FsmEditor.RecordUndo(Strings.Command_Move_Actions);
					CopyActions(SelectedActions);
					FsmEditor.SelectedState.DeleteActions(SelectedActions, undo: false);
					PasteActionsAtIndex(lowestActionIndex - 1, undo: false);
					lastSelectedAction = SelectedActions[0];
					AutoScroll();
					Repaint();
				}
			}
		}

		private void MoveActionsDown()
		{
			if (FsmEditor.DisconnectCheck())
			{
				FillGapsInSelection();
				int highestActionIndex = Actions.GetHighestActionIndex(FsmEditor.SelectedState, SelectedActions);
				if (highestActionIndex != FsmEditor.SelectedState.Actions.Length - 1)
				{
					FsmEditor.RecordUndo(Strings.Command_Move_Actions);
					CopyActions(SelectedActions);
					highestActionIndex = Math.Max(0, highestActionIndex - SelectedActions.Count + 1);
					FsmEditor.SelectedState.DeleteActions(SelectedActions, undo: false);
					PasteActionsAtIndex(highestActionIndex + 1, undo: false);
					lastSelectedAction = LastSelectedAction;
					AutoScroll();
					Repaint();
				}
			}
		}

		private void MoveActionsToBottom()
		{
			if (FsmEditor.DisconnectCheck())
			{
				FillGapsInSelection();
				if (Actions.GetHighestActionIndex(FsmEditor.SelectedState, SelectedActions) != FsmEditor.SelectedState.Actions.Length - 1)
				{
					FsmEditor.RecordUndo(Strings.Command_Move_Actions);
					CopyActions(SelectedActions);
					FsmEditor.SelectedState.DeleteActions(SelectedActions, undo: false);
					PasteActionsAtIndex(FsmEditor.SelectedState.Actions.Length, undo: false);
					lastSelectedAction = LastSelectedAction;
					AutoScroll();
					Repaint();
				}
			}
		}

		private static void AutoScroll()
		{
			InitScrollView();
			scrollView.AutoScroll();
		}

		private void MoveActionToTop(object userdata)
		{
			if (userdata != null)
			{
				FsmStateAction action = (FsmStateAction)userdata;
				EditorCommands.MoveActionToTop(FsmEditor.SelectedState, action);
				AutoOpenSelectedActions();
				AutoScroll();
				Keyboard.ResetFocus();
			}
		}

		public static bool IsActionSelected(FsmStateAction action)
		{
			return SelectedActions.Contains(action);
		}

		public void SelectAction(FsmStateAction action, bool frame = false)
		{
			Keyboard.ResetFocus();
			editingActionName = null;
			SanityCheckActionSelection();
			if (Event.current == null || EditorWindow.focusedWindow != FsmEditor.Window)
			{
				lastSelectedAction = action;
				selectedActions.Clear();
				AddActionToSelection(action);
			}
			else if (Event.current.button == 1)
			{
				if (!selectedActions.Contains(action))
				{
					lastSelectedAction = action;
					selectedActions.Clear();
					selectedActions.Add(action);
				}
				Repaint();
				DoActionContextMenu(action);
			}
			else if (Event.current.shift)
			{
				MultiSelectToAction(action);
			}
			else if (Event.current.control)
			{
				ToggleActionSelection(action);
			}
			else
			{
				lastSelectedAction = action;
				if (!selectedActions.Contains(action))
				{
					selectedActions.Clear();
					AddActionToSelection(action);
				}
			}
			if (frame)
			{
				AutoScroll();
			}
			SanityCheckActionSelection();
			Repaint();
		}

		private static void AddActionToSelection(FsmStateAction action)
		{
			SanityCheckActionSelection();
			if (lastSelectedAction == null)
			{
				lastSelectedAction = action;
			}
			if (!selectedActions.Contains(action))
			{
				selectedActions.Add(action);
			}
		}

		private static void ToggleActionSelection(FsmStateAction action)
		{
			SanityCheckActionSelection();
			if (SelectedActions.Contains(action))
			{
				selectedActions.Remove(action);
			}
			else
			{
				selectedActions.Add(action);
			}
		}

		public void SelectPreviousAction()
		{
			SanityCheckActionSelection();
			if (SelectedAction != null)
			{
				int actionIndex = GetActionIndex(SelectedAction);
				if (actionIndex > 0)
				{
					SelectAction(FsmEditor.SelectedState.Actions[actionIndex - 1], frame: true);
				}
			}
			else if (SelectedActions.Count > 0)
			{
				int num = GetActionIndex(LastSelectedAction);
				if (num <= 0)
				{
					num = 1;
				}
				if (!Event.current.shift && !Event.current.control)
				{
					SelectedActions.Clear();
					SelectAction(FsmEditor.SelectedState.Actions[num - 1], frame: true);
				}
				else
				{
					SelectedActions.RemoveRange(1, selectedActions.Count - 1);
					MultiSelectToAction(FsmEditor.SelectedState.Actions[num - 1]);
				}
			}
		}

		public void SelectNextAction()
		{
			SanityCheckActionSelection();
			int num = FsmEditor.SelectedState.Actions.Length;
			if (SelectedAction != null)
			{
				int actionIndex = GetActionIndex(SelectedAction);
				if (actionIndex != num - 1)
				{
					SelectAction(FsmEditor.SelectedState.Actions[actionIndex + 1], frame: true);
				}
			}
			else if (SelectedActions.Count > 0)
			{
				int num2 = GetActionIndex(LastSelectedAction);
				if (num2 >= num - 1)
				{
					num2 = num - 2;
				}
				if (!Event.current.shift && !Event.current.control)
				{
					SelectedActions.Clear();
					SelectAction(FsmEditor.SelectedState.Actions[num2 + 1], frame: true);
				}
				else
				{
					SelectedActions.RemoveRange(1, selectedActions.Count - 1);
					MultiSelectToAction(FsmEditor.SelectedState.Actions[num2 + 1]);
				}
			}
		}

		public void MultiSelectToAction(FsmStateAction action)
		{
			SanityCheckActionSelection();
			if (SelectedActions.Count == 0)
			{
				return;
			}
			int actionIndex = GetActionIndex(FirstSelectedAction);
			int actionIndex2 = GetActionIndex(action);
			SelectedActions.Clear();
			if (actionIndex2 > actionIndex)
			{
				for (int i = actionIndex; i <= actionIndex2; i++)
				{
					SelectedActions.Add(FsmEditor.SelectedState.Actions[i]);
				}
			}
			else
			{
				for (int num = actionIndex; num >= actionIndex2; num--)
				{
					SelectedActions.Add(FsmEditor.SelectedState.Actions[num]);
				}
			}
			Repaint();
		}

		public void ToggleSelectedActionOpen()
		{
			if (SelectedActions.Count <= 0)
			{
				return;
			}
			bool isOpen = !SelectedActions[0].IsOpen;
			foreach (FsmStateAction selectedAction in SelectedActions)
			{
				SetActionIsOpen(selectedAction, isOpen);
			}
			Repaint();
		}

		public static void SetActionIsOpen(FsmStateAction action, bool isOpen)
		{
			if (action != null)
			{
				EditorCommands.OpenAction(action, isOpen);
				if (FsmEditorSettings.AnimateUI && actionIsOpen.TryGetValue(action, out var value))
				{
					value.target = action.IsOpen;
				}
				UpdateAutoSummarize(action);
			}
		}

		private static void UpdateAutoSummarize(FsmStateAction action)
		{
			if (FsmEditorSettings.AutoSummarizeFoldedActions)
			{
				bool flag = !string.IsNullOrEmpty(action.Name);
				if (action.IsOpen && !action.IsAutoNamed && !flag)
				{
					action.DisplayName = null;
					action.Name = null;
				}
				else if (!flag)
				{
					action.DisplayName = action.AutoName();
				}
			}
		}

		public static void ToggleActionIsOpen(FsmStateAction action)
		{
			SetActionIsOpen(action, !action.IsOpen);
		}

		public static void SelectAllActions()
		{
			if (FsmEditor.SelectedState != null)
			{
				FsmStateAction[] actions = FsmEditor.SelectedState.Actions;
				for (int i = 0; i < actions.Length; i++)
				{
					AddActionToSelection(actions[i]);
				}
			}
		}

		public void DeselectActions()
		{
			lastSelectedAction = null;
			SelectedActions.Clear();
			GUIUtility.keyboardControl = 0;
			DragAndDropManager.Reset();
			Repaint();
		}

		private static int GetActionIndex(FsmStateAction action)
		{
			return Actions.GetActionIndex(FsmEditor.SelectedState, action);
		}

		public void AddAction(Type actionType)
		{
			FsmEditor.InvalidatePixelCache();
			FsmEditor.Inspector.SetMode(InspectorMode.StateInspector);
			if (SelectedAction != null)
			{
				AddActionBeforeSelectedAction(actionType);
			}
			else
			{
				SelectAction(EditorCommands.AddAction(FsmEditor.SelectedState, actionType));
				AutoOpenSelectedActions();
				scrollView.ScrollToBottom();
			}
			FsmEditor.RepaintAll();
		}

		public void AddActionToTop(Type actionType)
		{
			FsmEditor.Inspector.SetMode(InspectorMode.StateInspector);
			FsmStateAction fsmStateAction = EditorCommands.AddAction(FsmEditor.SelectedState, actionType);
			MoveActionToTop(fsmStateAction);
			SelectAction(fsmStateAction);
			scrollView.ScrollToTop();
			AutoOpenSelectedActions();
			FsmEditor.RepaintAll();
		}

		public void AddActionToEnd(Type actionType)
		{
			FsmEditor.Inspector.SetMode(InspectorMode.StateInspector);
			SelectAction(EditorCommands.AddAction(FsmEditor.SelectedState, actionType));
			scrollView.ScrollToBottom();
			FsmEditor.RepaintAll();
		}

		public void AddActionBeforeSelectedAction(Type actionType)
		{
			FsmEditor.Inspector.SetMode(InspectorMode.StateInspector);
			FsmStateAction action = EditorCommands.AddAction(FsmEditor.SelectedState, actionType);
			EditorCommands.MoveActionBefore(FsmEditor.SelectedState, action, lastSelectedAction);
			SelectAction(action);
			AutoOpenSelectedActions();
			FsmEditor.RepaintAll();
		}

		public void AddActionAfterSelectedAction(Type actionType)
		{
			FsmEditor.Inspector.SetMode(InspectorMode.StateInspector);
			FsmStateAction action = EditorCommands.AddAction(FsmEditor.SelectedState, actionType);
			EditorCommands.MoveActionAfter(FsmEditor.SelectedState, action, lastSelectedAction);
			SelectAction(action);
			AutoOpenSelectedActions();
			FsmEditor.RepaintAll();
		}

		private void DropTemplate(FsmTemplate template)
		{
			if (!(template == null))
			{
				DropNewAction(Actions.GetRunFsmAction());
				Actions.SetRunFsmActionTemplate(SelectedAction, template);
			}
		}

		private void DropNewAction(Type actionType)
		{
			if (!(actionType == null))
			{
				FsmStateAction fsmStateAction = EditorCommands.InsertAction(FsmEditor.SelectedState, actionType, mouseOverAction);
				if (fsmStateAction != null)
				{
					EndDragAndDrop();
					SelectAction(fsmStateAction);
					Reset();
					AutoOpenSelectedActions();
					AutoScroll();
				}
			}
		}

		public void DropDraggedActions()
		{
			if (IsActionSelected(mouseOverAction))
			{
				EndDragAndDrop();
				return;
			}
			if (!FsmEditor.DisconnectCheck())
			{
				EndDragAndDrop();
				Repaint();
				return;
			}
			DraggingActions moveActions = DragAndDropManager.MoveActions;
			if (mouseOverAction == null || moveActions.fromState != FsmEditor.SelectedState)
			{
				FsmEditor.RecordUndo(Strings.Command_Move_Actions);
				if (!Event.current.shift)
				{
					moveActions.fromState.DeleteActions(moveActions.actions, undo: false);
				}
				PasteActions(undo: false);
			}
			else
			{
				FsmEditor.RecordUndo(Strings.Command_Move_Actions);
				moveActions.fromState.DeleteActions(moveActions.actions, undo: false);
				PasteActionsBefore(mouseOverAction, undo: false);
			}
			EndDragAndDrop();
			Reset();
			AutoOpenSelectedActions();
		}

		public void DeleteSelectedActions(bool undo = true)
		{
			if (FsmEditorSettings.AnimateUI)
			{
				AddSpacers(selectedActions);
			}
			FsmEditor.SelectedState.DeleteActions(selectedActions, undo);
		}

		public static void DeleteAllActions()
		{
			if (FsmEditor.SelectedState.Actions.Length != 0 && Dialogs.AreYouSure(Strings.Command_Delete_All_Actions))
			{
				FsmEditor.SelectedState.DeleteActions(FsmEditor.SelectedState.Actions);
			}
		}

		private static void AutoOpenSelectedActions()
		{
			if (!FsmEditorSettings.AnimateUI)
			{
				return;
			}
			foreach (FsmStateAction selectedAction in SelectedActions)
			{
				if (actionIsOpen.TryGetValue(selectedAction, out var value))
				{
					value.value = false;
					value.target = selectedAction.IsOpen;
				}
			}
		}

		private void PasteActionsAtIndex(int index, bool undo)
		{
			if (FsmEditor.DisconnectCheck())
			{
				selectedActions = FsmEditor.Clipboard.PasteActions(FsmEditor.SelectedState, index, undo);
				UpdateAutoSummarize();
			}
		}

		private void PasteActionsBeforeSelected()
		{
			PasteActionsBeforeSelected(undo: true);
		}

		private void PasteActionsBeforeSelected(bool undo)
		{
			PasteActionsBefore(SelectedAction, undo);
		}

		private void PasteActionsBefore(FsmStateAction action, bool undo = true)
		{
			if (FsmEditor.DisconnectCheck())
			{
				int actionIndex = GetActionIndex(action);
				selectedActions = FsmEditor.Clipboard.PasteActions(FsmEditor.SelectedState, actionIndex, undo);
				UpdateAutoSummarize();
			}
		}

		private void PasteActionsReplaceSelected()
		{
			PasteActionsReplaceSelected(undo: true);
		}

		private void PasteActionsReplaceSelected(bool undo)
		{
			if (FsmEditor.DisconnectCheck())
			{
				int actionIndex = GetActionIndex(SelectedAction);
				FsmEditor.SelectedState.Actions = ArrayUtility.Remove(FsmEditor.SelectedState.Actions, SelectedAction);
				selectedActions = FsmEditor.Clipboard.PasteActions(FsmEditor.SelectedState, actionIndex, undo);
				UpdateAutoSummarize();
			}
		}

		public void PasteActionsAfterSelected()
		{
			PasteActionsAfterSelected(undo: true);
		}

		public void PasteActionsAfterSelected(bool undo)
		{
			if (FsmEditor.DisconnectCheck())
			{
				if (SelectedAction == null)
				{
					selectedActions = FsmEditor.Clipboard.PasteActions(FsmEditor.SelectedState, FsmEditor.SelectedState.Actions.Length, undo);
				}
				else
				{
					int actionIndex = GetActionIndex(SelectedAction);
					selectedActions = FsmEditor.Clipboard.PasteActions(FsmEditor.SelectedState, actionIndex + 1, undo);
				}
				UpdateAutoSummarize();
			}
		}

		private static void PasteActions()
		{
			PasteActions(undo: true);
		}

		private static void PasteActions(bool undo)
		{
			if (FsmEditor.DisconnectCheck())
			{
				selectedActions = FsmEditor.Clipboard.PasteActions(FsmEditor.SelectedState, FsmEditor.SelectedState.Actions.Length, undo);
				UpdateAutoSummarize();
			}
		}

		public void CutSelectedActions()
		{
			if (FsmEditor.DisconnectCheck())
			{
				SanityCheckActionSelection();
				CopyActions(SelectedActions);
				DeleteSelectedActions();
			}
		}

		public static void CopySelectedActions()
		{
			SanityCheckActionSelection();
			CopyActions(SelectedActions);
		}

		private static void CopyActions(List<FsmStateAction> actions)
		{
			if (FsmEditor.SelectedState != null && actions != null && actions.Count > 0)
			{
				FsmEditor.Clipboard.CopyActions(FsmEditor.SelectedState, actions);
			}
		}

		private static void Repaint()
		{
			FsmEditor.Repaint(instant: true);
		}
	}
}
