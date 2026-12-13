using System;
using System.Collections.Generic;
using System.ComponentModel;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class FsmLogger : BaseEditorWindow
	{
		private static FsmLogger instance;

		private Vector2 scrollPosition;

		private float scrollViewHeight;

		private Rect selectedRect;

		private bool autoScroll;

		private FsmState currentState;

		private int numEntriesDrawn;

		private readonly List<float> entryHeights = new List<float>();

		private int firstVisibleEntry;

		private int lastVisibleEntry;

		private float prevWindowHeight;

		private bool updateVisibility;

		private FsmLogEntry prevEntry;

		private FsmLogEntry beforeSelected;

		private FsmLogEntry afterSelected;

		private static FsmLog selectedLog => DebugFlow.SelectedLog;

		private FsmLogEntry selectedEntry => DebugFlow.SelectedLogEntry;

		private int selectedEntryIndex => DebugFlow.SelectedLogEntryIndex;

		public static void ResetView()
		{
			if (!(instance != null))
			{
				return;
			}
			instance.entryHeights.Clear();
			instance.firstVisibleEntry = 0;
			instance.lastVisibleEntry = 0;
			instance.updateVisibility = true;
			if (EditorApplication.isPlayingOrWillChangePlaymode)
			{
				if (EditorApplication.isPaused)
				{
					DebugFlow.Refresh();
				}
				else
				{
					instance.ScrollToLatest();
				}
			}
		}

		public static void SetDebugFlowTime(float time)
		{
			if (instance != null)
			{
				instance.updateVisibility = true;
				instance.autoScroll = true;
			}
		}

		public override void InitWindowTitle()
		{
			SetTitle(Strings.FsmLogger_Title);
		}

		public override void Initialize()
		{
			isToolWindow = true;
			instance = this;
			minSize = new Vector2(200f, 200f);
			DebugFlow.SyncFsmLog(FsmEditor.SelectedFsm);
		}

		private void OnDisable()
		{
			if (instance == this)
			{
				instance = null;
			}
		}

		protected override void DoUpdateHighlightIdentifiers()
		{
			HighlighterHelper.FromPosition(5f, 20f, position.width - 10f, position.height - 40f, "Log Entries");
		}

		public override void DoGUI()
		{
			DoMainToolbar();
			if (FsmEditorSettings.ShowHints)
			{
				GUILayout.Box(Strings.Hint_FsmLog, FsmEditorStyles.HintBox);
			}
			if (!FsmEditorSettings.EnableLogging)
			{
				DoDisabledGUI();
				return;
			}
			GUI.enabled = selectedLog != null;
			HandleKeyboardInput();
			DoLogView();
			DoBottomToolbar();
		}

		private void Update()
		{
			if (selectedLog != null && selectedLog.Entries != null)
			{
				HandleWindowResize();
				UpdateLayoutInfo();
				if (updateVisibility)
				{
					UpdateVisibility();
					Repaint();
				}
				DoAutoScroll();
			}
		}

		private void HandleWindowResize()
		{
			if (prevWindowHeight == 0f)
			{
				prevWindowHeight = position.height;
				return;
			}
			if (prevWindowHeight != position.height)
			{
				UpdateVisibility();
			}
			prevWindowHeight = position.height;
		}

		private static void DoDisabledGUI()
		{
			GUILayout.Label(Strings.Label_Logging_is_disabled_in_Preferences);
			if (GUILayout.Button(Strings.Action_Enable_Logging))
			{
				FsmEditorSettings.EnableLogging = true;
				FsmEditorSettings.SaveSettings();
			}
		}

		private void DoLogView()
		{
			if (selectedLog == null || selectedLog.Entries == null || selectedLog.Entries.Count == 0)
			{
				GUILayout.FlexibleSpace();
				return;
			}
			currentState = null;
			numEntriesDrawn = 0;
			Vector2 vector = GUILayout.BeginScrollView(scrollPosition, false, true);
			if (vector != scrollPosition)
			{
				scrollPosition = vector;
				updateVisibility = true;
			}
			GUIHelpers.BeginGuiColor(Color.white);
			if (selectedLog != null && selectedLog.Entries != null && selectedLog.Entries.Count > 0)
			{
				GUILayout.Space(GetEntryPosition(firstVisibleEntry));
				if (lastVisibleEntry > selectedLog.Entries.Count)
				{
					lastVisibleEntry = selectedLog.Entries.Count;
				}
				for (int i = firstVisibleEntry; i < lastVisibleEntry; i++)
				{
					FsmLogEntry fsmLogEntry = selectedLog.Entries[i];
					DoLogLine(fsmLogEntry, i);
					if (numEntriesDrawn > 0 && eventType == EventType.Repaint && fsmLogEntry == selectedEntry)
					{
						selectedRect = GUILayoutUtility.GetLastRect();
						selectedRect.y -= scrollPosition.y;
					}
				}
				if (lastVisibleEntry < entryHeights.Count)
				{
					GUILayout.Space(GetEntryPosition(entryHeights.Count) - entryHeights[lastVisibleEntry]);
				}
				GUILayout.Space(20f);
			}
			GUIHelpers.EndGuiColor();
			GUILayout.EndScrollView();
			if (eventType == EventType.Repaint)
			{
				scrollViewHeight = GUILayoutUtility.GetLastRect().height;
			}
		}

		private void DoAutoScroll()
		{
			if (autoScroll)
			{
				float num = position.height / 3f;
				if (selectedRect.y - num < 0f)
				{
					scrollPosition.y += selectedRect.y - num;
					Repaint();
				}
				else if (selectedRect.y + selectedRect.height + num > scrollViewHeight)
				{
					scrollPosition.y += selectedRect.y + selectedRect.height - scrollViewHeight + num;
					Repaint();
				}
				autoScroll = false;
			}
			if (!EditorApplication.isPaused && ScrollViewIsAtBottom())
			{
				ScrollToLatest();
			}
		}

		[Localizable(false)]
		private void DoLogLine(FsmLogEntry entry, int index)
		{
			if (!EntryIsVisible(entry))
			{
				return;
			}
			if (entry.LogType == FsmLogType.EnterState)
			{
				currentState = entry.State;
				FsmEditorGUILayout.Divider();
			}
			GUIHelpers.BeginGuiColor((selectedEntry != null && index > selectedEntryIndex) ? new Color(1f, 1f, 1f, 0.3f) : GUI.color);
			if (entry.LogType == FsmLogType.Start || entry.LogType == FsmLogType.Stop)
			{
				GUIHelpers.BeginGuiBackgroundColor(FsmEditorStyles.DefaultBackgroundColor);
			}
			else
			{
				GUIHelpers.BeginGuiBackgroundColor((currentState != null) ? PlayMakerPrefs.Colors[currentState.ColorIndex] : Color.grey);
			}
			GUILayout.BeginVertical(FsmEditorStyles.LogBackground);
			GUIStyle logLine = FsmEditorStyles.LogLine;
			Rect rect = GUILayoutUtility.GetRect(GUIContent.none, logLine);
			Rect rect2 = new Rect(rect);
			rect2.width = 20f;
			Rect rect3 = rect2;
			rect.x += 20f;
			if (Event.current.type == EventType.Repaint)
			{
				FsmEditorStyles.GetLogTypeStyles()[(int)entry.LogType].Draw(rect3, Color.white);
			}
			if (GUI.Button(rect, FsmEditorSettings.LogShowTimecode ? entry.TextWithTimecode : entry.Text, logLine))
			{
				SelectLogEntry(entry);
			}
			if (ShowSentBy(entry))
			{
				if (string.IsNullOrEmpty(entry.Text2))
				{
					entry.Text2 = Strings.FsmLog_Label_Sent_By + Labels.GetFullStateLabel(entry.SentByState);
					if (entry.Action != null)
					{
						entry.Text2 = entry.Text2 + " : " + Labels.GetActionLabel(entry.Action);
					}
				}
				if (GUILayout.Button(entry.Text2, FsmEditorStyles.LogLine2))
				{
					OnClickSentBy(entry);
				}
				EditorGUIUtility.AddCursorRect(GUILayoutUtility.GetLastRect(), MouseCursor.Link);
			}
			else if (ShowEventTarget(entry))
			{
				if (string.IsNullOrEmpty(entry.Text2))
				{
					entry.Text2 = Strings.FsmLog_Label_Target + GetEventTargetLabel(entry);
				}
				if (GUILayout.Button(entry.Text2, FsmEditorStyles.LogLine2))
				{
					OnClickEventTarget(entry);
					GUIUtility.ExitGUI();
					return;
				}
				EditorGUIUtility.AddCursorRect(GUILayoutUtility.GetLastRect(), MouseCursor.Link);
			}
			else if (ShowHitGameObject(entry))
			{
				if (string.IsNullOrEmpty(entry.Text2))
				{
					entry.Text2 = "WITH: " + entry.GameObjectName;
					entry.GameObjectIcon = EditorHacks.GetIconForObject(entry.GameObject);
				}
				if (entry.GameObject != null)
				{
					if (GUILayout.Button(entry.Text2, FsmEditorStyles.LogLine2))
					{
						Selection.activeGameObject = entry.GameObject;
						GUIUtility.ExitGUI();
						return;
					}
					Rect lastRect = GUILayoutUtility.GetLastRect();
					EditorGUIUtility.AddCursorRect(lastRect, MouseCursor.Link);
					if (entry.GameObjectIcon != null)
					{
						lastRect.Set(lastRect.xMin, lastRect.yMin + 2f, 27f, lastRect.height - 2f);
						GUI.Label(lastRect, entry.GameObjectIcon);
					}
				}
				else
				{
					GUILayout.Label(entry.Text2 + " (Destroyed)", FsmEditorStyles.LogLine2);
				}
			}
			GUILayout.EndVertical();
			if (entry == selectedEntry)
			{
				beforeSelected = prevEntry;
				GUI.backgroundColor = Color.white;
				GUILayout.Box(GUIContent.none, FsmEditorStyles.LogLineTimeline);
			}
			if (prevEntry == selectedEntry)
			{
				afterSelected = entry;
			}
			prevEntry = entry;
			numEntriesDrawn++;
			GUIHelpers.EndGuiBackgroundColor();
			GUIHelpers.EndGuiColor();
		}

		private void DoBottomToolbar()
		{
			GUI.enabled = true;
			GUILayout.BeginHorizontal(FsmEditorStyles.ToolbarBottom);
			GUILayout.Space(4f);
			if (GUILayout.Button(Strings.FsmLog_Clear, EditorStyles.toolbarButton, GUILayout.MinWidth(100f)))
			{
				ClearLog();
			}
			HighlighterHelper.FromGUILayout("Clear");
			GUILayout.FlexibleSpace();
			GUILayout.EndHorizontal();
		}

		private void HandleKeyboardInput()
		{
			prevEntry = null;
			int controlID = GUIUtility.GetControlID(FocusType.Keyboard);
			if (Event.current.GetTypeForControl(controlID) == EventType.KeyDown)
			{
				switch (Event.current.keyCode)
				{
				case KeyCode.UpArrow:
					Event.current.Use();
					SelectPreviousLogEntry();
					GUIUtility.ExitGUI();
					break;
				case KeyCode.DownArrow:
					Event.current.Use();
					SelectNextLogEntry();
					GUIUtility.ExitGUI();
					break;
				}
			}
		}

		private void SelectPreviousLogEntry()
		{
			if (selectedEntry != null && beforeSelected != null)
			{
				SelectLogEntry(beforeSelected);
				if (selectedRect.y < position.height / 2f)
				{
					autoScroll = true;
				}
			}
		}

		private void SelectNextLogEntry()
		{
			if (selectedEntry != null && afterSelected != null)
			{
				SelectLogEntry(afterSelected);
				if (selectedRect.y > position.height / 2f)
				{
					autoScroll = true;
				}
			}
		}

		private void DoMainToolbar()
		{
			GUILayout.BeginHorizontal(FsmEditorStyles.Toolbar);
			GUILayout.Space(4f);
			string fullFsmLabel = Labels.GetFullFsmLabel(FsmEditor.SelectedFsm);
			Rect rect = GUILayoutUtility.GetRect(GUIContent.none, EditorStyles.toolbarPopup);
			if (GUI.Button(rect, fullFsmLabel, EditorStyles.toolbarPopup))
			{
				FsmEditorGUILayout.GenerateFsmSelectionMenu(includeAssets: false, hasAddFsmOption: false).DropDown(rect);
			}
			HighlighterHelper.FromGUILayout("FSM Selection");
			if (FsmEditorGUILayout.ToolbarSettingsButton())
			{
				GenerateSettingsMenu().ShowAsContext();
			}
			GUILayout.EndHorizontal();
		}

		private static GenericMenu GenerateSettingsMenu()
		{
			GenericMenu genericMenu = new GenericMenu();
			genericMenu.AddItem(new GUIContent(Strings.Menu_FsmLog_Show_TimeCode), FsmEditorSettings.LogShowTimecode, ToggleShowTimecode);
			genericMenu.AddItem(new GUIContent(Strings.Menu_FsmLog_Show_Sent_By), FsmEditorSettings.LogShowSentBy, ToggleShowSentBy);
			genericMenu.AddItem(new GUIContent(Strings.Menu_FsmLog_Show_State_Exit), FsmEditorSettings.LogShowExit, ToggleShowExit);
			return genericMenu;
		}

		private static void ToggleShowTimecode()
		{
			FsmEditorSettings.LogShowTimecode = !FsmEditorSettings.LogShowTimecode;
			FsmEditorSettings.SaveSettings();
		}

		private static void ToggleShowSentBy()
		{
			FsmEditorSettings.LogShowSentBy = !FsmEditorSettings.LogShowSentBy;
			FsmEditorSettings.SaveSettings();
			instance.ResetLayout();
		}

		private static void ToggleShowExit()
		{
			FsmEditorSettings.LogShowExit = !FsmEditorSettings.LogShowExit;
			FsmEditorSettings.SaveSettings();
			instance.ResetLayout();
		}

		private static void OnClickSentBy(FsmLogEntry entry)
		{
			if (entry.SentByState != null)
			{
				FsmEditor.SelectFsm(entry.SentByState.Fsm);
				FsmEditor.SelectState(entry.SentByState, frameState: true);
				FsmEditor.SelectAction(entry.Action);
			}
		}

		[Localizable(false)]
		private static string GetEventTargetLabel(FsmLogEntry entry)
		{
			FsmEventTarget eventTarget = entry.EventTarget;
			switch (eventTarget.target)
			{
			case FsmEventTarget.EventTarget.Self:
				return null;
			case FsmEventTarget.EventTarget.GameObject:
			{
				GameObject ownerDefaultTarget = FsmEditor.SelectedFsm.GetOwnerDefaultTarget(eventTarget.gameObject);
				if (!(ownerDefaultTarget != null))
				{
					return " GameObject: None";
				}
				return " GameObject: " + ownerDefaultTarget.name;
			}
			case FsmEventTarget.EventTarget.GameObjectFSM:
			{
				GameObject ownerDefaultTarget = FsmEditor.SelectedFsm.GetOwnerDefaultTarget(eventTarget.gameObject);
				if (!(ownerDefaultTarget != null))
				{
					return " GameObjectFSM: None";
				}
				return " GameObjectFSM: " + ownerDefaultTarget.name + " " + eventTarget.fsmName;
			}
			case FsmEventTarget.EventTarget.FSMComponent:
				if (!(eventTarget.fsmComponent != null))
				{
					return " FsmComponent: None";
				}
				return " FsmComponent: " + Labels.GetFullFsmLabel(eventTarget.fsmComponent.Fsm);
			case FsmEventTarget.EventTarget.BroadcastAll:
				return " BroadcastAll";
			case FsmEventTarget.EventTarget.HostFSM:
				return " Host: " + entry.State.Fsm.Host.Name;
			case FsmEventTarget.EventTarget.SubFSMs:
				return " SubFSMs";
			default:
				return null;
			}
		}

		private void OnClickEventTarget(FsmLogEntry entry)
		{
			switch (entry.EventTarget.target)
			{
			case FsmEventTarget.EventTarget.GameObject:
			{
				if (entry.Event == null)
				{
					break;
				}
				GenericMenu genericMenu2 = new GenericMenu();
				foreach (Fsm fsm2 in FsmInfo.GetFsmList(FsmInfo.FindTransitionsUsingEvent(entry.Event.Name)))
				{
					genericMenu2.AddItem(new GUIContent(Labels.GetFullFsmLabel(fsm2)), on: false, FsmEditor.SelectFsm, fsm2);
				}
				genericMenu2.ShowAsContext();
				break;
			}
			case FsmEventTarget.EventTarget.GameObjectFSM:
			{
				Fsm fsm = FsmSelection.FindFsmOnGameObject(FsmEditor.SelectedFsm.GetOwnerDefaultTarget(entry.EventTarget.gameObject), entry.EventTarget.fsmName.Value);
				if (fsm != null)
				{
					FsmEditor.SelectFsm(fsm);
				}
				break;
			}
			case FsmEventTarget.EventTarget.FSMComponent:
				if (entry.EventTarget.fsmComponent != null)
				{
					FsmEditor.SelectFsm(entry.EventTarget.fsmComponent.Fsm);
				}
				break;
			case FsmEventTarget.EventTarget.BroadcastAll:
			{
				if (entry.Event == null)
				{
					break;
				}
				GenericMenu genericMenu = new GenericMenu();
				foreach (Fsm fsm3 in FsmInfo.GetFsmList(FsmInfo.FindTransitionsUsingEvent(entry.Event.Name)))
				{
					genericMenu.AddItem(new GUIContent(Labels.GetFullFsmLabel(fsm3)), on: false, FsmEditor.SelectFsm, fsm3);
				}
				genericMenu.ShowAsContext();
				break;
			}
			case FsmEventTarget.EventTarget.HostFSM:
				FsmEditor.SelectFsm(entry.State.Fsm.Host);
				break;
			case FsmEventTarget.EventTarget.Self:
			case FsmEventTarget.EventTarget.SubFSMs:
				break;
			}
		}

		private void SelectLogEntry(FsmLogEntry entry)
		{
			if (entry != null)
			{
				if (FsmEditorSettings.LogPauseOnSelect && !EditorApplication.isPaused)
				{
					EditorApplication.isPaused = true;
				}
				DebugFlow.SelectLogEntry(entry);
				updateVisibility = true;
			}
		}

		private void ClearLog()
		{
			if (selectedLog != null)
			{
				selectedLog.Clear();
				ResetView();
			}
		}

		private float CalculateEntryHeight(FsmLogEntry entry)
		{
			if (!EntryIsVisible(entry))
			{
				return 0f;
			}
			float num = 20f;
			if (entry.LogType == FsmLogType.EnterState)
			{
				num += 2f;
			}
			return num + 20f * (float)ExtraRows(entry);
		}

		private bool EntryIsVisible(FsmLogEntry entry)
		{
			if (string.IsNullOrEmpty(entry.Text))
			{
				return false;
			}
			if (entry.LogType == FsmLogType.ExitState && !FsmEditorSettings.LogShowExit)
			{
				return false;
			}
			return true;
		}

		private bool ShowSentBy(FsmLogEntry entry)
		{
			if (entry.LogType == FsmLogType.Event && FsmEditorSettings.LogShowSentBy && entry.SentByState != null && entry.SentByState != entry.State)
			{
				return true;
			}
			return false;
		}

		private bool ShowEventTarget(FsmLogEntry entry)
		{
			if (entry.LogType == FsmLogType.SendEvent && entry.EventTarget.target != FsmEventTarget.EventTarget.Self)
			{
				return true;
			}
			return false;
		}

		private bool ShowHitGameObject(FsmLogEntry entry)
		{
			if (!(entry.GameObject != null))
			{
				return !string.IsNullOrEmpty(entry.GameObjectName);
			}
			return true;
		}

		private int ExtraRows(FsmLogEntry entry)
		{
			if (ShowSentBy(entry) || ShowEventTarget(entry) || ShowHitGameObject(entry))
			{
				return 1;
			}
			return 0;
		}

		private void ResetLayout()
		{
			entryHeights.Clear();
			UpdateLayoutInfo();
		}

		private void UpdateLayoutInfo()
		{
			float num = GetEntryPosition(entryHeights.Count);
			while (entryHeights.Count < selectedLog.Entries.Count)
			{
				FsmLogEntry entry = selectedLog.Entries[entryHeights.Count];
				num += CalculateEntryHeight(entry);
				entryHeights.Add(num);
				updateVisibility = true;
			}
		}

		private float GetEntryPosition(int entryIndex)
		{
			if (entryIndex <= 0)
			{
				return 0f;
			}
			return entryHeights[entryIndex - 1];
		}

		private bool ScrollViewIsAtBottom()
		{
			return Math.Abs(scrollPosition.y + scrollViewHeight - GetEntryPosition(entryHeights.Count)) < 100f;
		}

		private void ScrollToLatest()
		{
			scrollPosition.y = float.PositiveInfinity;
		}

		private void UpdateVisibility()
		{
			if (entryHeights.Count != 0)
			{
				float num = 0f;
				if (EditorApplication.isPaused)
				{
					num = 100f;
				}
				firstVisibleEntry = 0;
				while (firstVisibleEntry < entryHeights.Count && entryHeights[firstVisibleEntry] + num < scrollPosition.y)
				{
					firstVisibleEntry++;
				}
				lastVisibleEntry = firstVisibleEntry;
				while (lastVisibleEntry < entryHeights.Count && entryHeights[lastVisibleEntry] - num < scrollPosition.y + position.height)
				{
					lastVisibleEntry++;
				}
				updateVisibility = false;
			}
		}
	}
}
