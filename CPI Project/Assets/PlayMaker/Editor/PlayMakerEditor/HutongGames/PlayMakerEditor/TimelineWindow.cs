using System;
using System.Collections.Generic;
using System.ComponentModel;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class TimelineWindow : BaseEditorWindow
	{
		public enum FsmFilter
		{
			All,
			OnSelectedObject,
			RecentlySelected,
			WithErrors,
			InScene
		}

		private static readonly string[] fsmFilterLabels = new string[5]
		{
			Strings.FilterMenu_All_FSMs,
			Strings.FilterMenu_On_Selected_Objects,
			Strings.FilterMenu_Recently_Selected,
			Strings.FilterMenu_FSMs_With_Errors,
			Strings.FilterMenu_FSMs_in_Scene
		};

		private static TimelineWindow instance;

		private Vector2 scrollPosition;

		private FsmFilter filterMode = FsmFilter.InScene;

		private readonly List<Fsm> fsmList = new List<Fsm>();

		private float listWidth = 100f;

		private float toolbarHeight;

		private float scrollbarHeight;

		private int firstVisibleItem;

		private int lastVisibleItem;

		private int selectedIndex;

		private bool autoScroll;

		private Rect filterRect;

		private Rect timelineRect;

		private Rect splitterRect;

		private bool draggingSplitter;

		private Rect listArea;

		private Rect listItemArea;

		private Rect graphArea;

		private Rect canvasArea;

		private Rect stateBox;

		private TimelineControl timelineControl;

		private LineDrawer line;

		private float lastDebugTime;

		public static TimelineWindow Instance => instance;

		public List<Fsm> FsmList
		{
			get
			{
				if (fsmList == null)
				{
					RefreshList();
				}
				return fsmList;
			}
		}

		private float timeScale => timelineControl.TimeScale;

		protected override void OnEnable()
		{
			base.OnEnable();
			this.timelineControl = new TimelineControl();
			line = new LineDrawer();
			TimelineControl timelineControl = this.timelineControl;
			timelineControl.TimelineClicked = (TimelineControl.TimelineClickedHandler)Delegate.Combine(timelineControl.TimelineClicked, new TimelineControl.TimelineClickedHandler(TimelineClicked));
			DebugFlow.LogEntrySelected = (DebugFlow.LogEntrySelectedHandler)Delegate.Combine(DebugFlow.LogEntrySelected, new DebugFlow.LogEntrySelectedHandler(LogEntrySelected));
			fsmList.Clear();
			Repaint();
		}

		public override void Initialize()
		{
			isToolWindow = true;
			if (instance == null)
			{
				instance = this;
			}
			minSize = new Vector2(300f, 100f);
			toolbarHeight = EditorStyles.toolbar.fixedHeight;
			scrollbarHeight = GUI.skin.horizontalScrollbar.fixedHeight;
			RefreshList();
			LoadSettings();
		}

		public void OnHierarchyChange()
		{
			RefreshList();
		}

		public void OnFocus()
		{
			RefreshList();
		}

		public void OnDisable()
		{
			TimelineControl timelineControl = this.timelineControl;
			timelineControl.TimelineClicked = (TimelineControl.TimelineClickedHandler)Delegate.Remove(timelineControl.TimelineClicked, new TimelineControl.TimelineClickedHandler(TimelineClicked));
			DebugFlow.LogEntrySelected = (DebugFlow.LogEntrySelectedHandler)Delegate.Remove(DebugFlow.LogEntrySelected, new DebugFlow.LogEntrySelectedHandler(LogEntrySelected));
			fsmList.Clear();
			SaveSettings();
		}

		public override void InitWindowTitle()
		{
			SetTitle(Strings.Label_Timeline);
		}

		protected override void DoUpdateHighlightIdentifiers()
		{
			HighlighterHelper.FromPosition(5f, toolbarHeight, position.width - 10f, position.height - toolbarHeight * 2f, "Visual Log");
			HighlighterHelper.FromPosition(5f, position.height - 12f, listWidth - 5f, 10f, "Refresh");
		}

		public override void DoGUI()
		{
			if (!FsmEditorSettings.EnableLogging)
			{
				DoDisabledGUI();
				return;
			}
			HandleKeyboardInput();
			DoSplitter();
			DoMainToolbar();
			DoListView();
			DoLogView();
			DrawDebugLine();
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

		private void DoSplitter()
		{
			if (draggingSplitter)
			{
				splitterRect.Set(0f, 0f, position.width, position.height);
			}
			else
			{
				splitterRect.Set(listWidth - 4f, toolbarHeight, 8f, position.height);
			}
			EditorGUIUtility.AddCursorRect(splitterRect, MouseCursor.ResizeHorizontal);
			if (splitterRect.Contains(currentEvent.mousePosition) && eventType == EventType.MouseDown)
			{
				draggingSplitter = true;
				currentEvent.Use();
			}
			if (draggingSplitter)
			{
				if (eventType == EventType.MouseDrag)
				{
					listWidth += currentEvent.delta.x;
					listWidth = Mathf.Clamp(listWidth, 100f, position.width - 200f);
					currentEvent.Use();
				}
				if (currentEvent.rawType == EventType.MouseUp)
				{
					draggingSplitter = false;
				}
				Repaint();
			}
		}

		private void DoMainToolbar()
		{
			filterRect.Set(0f, 0f, listWidth, toolbarHeight);
			GUI.Box(filterRect, GUIContent.none, FsmEditorStyles.Toolbar);
			if (GUI.Button(filterRect, fsmFilterLabels[(int)filterMode], EditorStyles.toolbarDropDown))
			{
				GenerateFilterMenu().DropDown(filterRect);
			}
			HighlighterHelper.FromRect(filterRect, "FSM Filter");
			timelineRect.Set(listWidth, 0f, position.width - listWidth, position.height);
			timelineControl.OnGUI(timelineRect);
			if (timelineControl.NeedsRepaint)
			{
				Repaint();
			}
			HighlighterHelper.FromPosition(timelineRect.x, timelineRect.y, timelineRect.width, toolbarHeight, "Timeline");
		}

		private void DoListView()
		{
			listArea.Set(0f, toolbarHeight, listWidth, position.height - toolbarHeight - scrollbarHeight);
			listItemArea.Set(0f, 0f, listWidth, 20f);
			if (autoScroll)
			{
				float num = (float)selectedIndex * 20f;
				if (num < scrollPosition.y)
				{
					scrollPosition.y = num;
				}
				else if (num > scrollPosition.y + listArea.height - 20f)
				{
					scrollPosition.y = (float)(selectedIndex + 1) * 20f - listArea.height;
				}
				autoScroll = false;
			}
			GUI.BeginGroup(listArea);
			if (FsmList.Count == 0)
			{
				GUILayout.Label(Strings.Label_None);
			}
			firstVisibleItem = Mathf.FloorToInt(scrollPosition.y / 20f);
			firstVisibleItem = Mathf.Clamp(firstVisibleItem, 0, FsmList.Count);
			lastVisibleItem = firstVisibleItem + Mathf.CeilToInt(listArea.height / 20f) + 1;
			lastVisibleItem = Mathf.Clamp(lastVisibleItem, 0, FsmList.Count);
			listItemArea.y = (float)firstVisibleItem * 20f - scrollPosition.y;
			for (int i = firstVisibleItem; i < lastVisibleItem; i++)
			{
				Fsm fsm = FsmList[i];
				bool flag = FsmEditor.SelectedFsm == fsm;
				if (flag)
				{
					if (eventType == EventType.Repaint)
					{
						GUI.DrawTexture(listItemArea, FsmEditorStyles.SelectedBG);
					}
					if (selectedIndex != i)
					{
						autoScroll = true;
					}
					selectedIndex = i;
				}
				if (GUI.Button(listItemArea, Labels.GetRuntimeFsmLabelToFit(fsm, listWidth, FsmEditorStyles.TableRowText), flag ? FsmEditorStyles.TableRowTextSelected : FsmEditorStyles.TableRowText))
				{
					SelectFsm(fsm);
				}
				listItemArea.y += 20f;
				line.SetColor(FsmEditorStyles.LabelTextColor);
				line.DrawLine(0.05f, 0f, listItemArea.y - 1f, listWidth, listItemArea.y - 1f);
			}
			GUI.EndGroup();
			if (listArea.Contains(currentEvent.mousePosition) && eventType == EventType.ScrollWheel)
			{
				scrollPosition.y += currentEvent.delta.y;
				Repaint();
			}
			listArea.Set(5f, position.height - scrollbarHeight - 4f, listWidth - 10f, scrollbarHeight);
			if (GUI.Button(listArea, Strings.Label_Refresh, EditorStyles.miniButton))
			{
				RefreshList();
			}
		}

		private void SelectPrevious()
		{
			if (FsmEditor.SelectedFsm != null)
			{
				if (selectedIndex > 0)
				{
					SelectFsm(FsmList[--selectedIndex]);
				}
				autoScroll = true;
			}
		}

		private void SelectNext()
		{
			if (FsmEditor.SelectedFsm != null)
			{
				if (selectedIndex < FsmList.Count - 1)
				{
					SelectFsm(FsmList[++selectedIndex]);
				}
				autoScroll = true;
			}
		}

		private void SelectFsm(Fsm fsm)
		{
			if (fsm != FsmEditor.SelectedFsm)
			{
				FsmEditor.SelectFsm(fsm);
				if (EditorApplication.isPaused)
				{
					DebugFlow.Refresh();
				}
			}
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

		private void LogEntrySelected(FsmLogEntry logEntry)
		{
			timelineControl.FrameTime(logEntry.Time, position.width / 4f);
		}

		private void DoLogView()
		{
			graphArea.Set(listWidth, toolbarHeight, position.width - listWidth, position.height - toolbarHeight);
			canvasArea.Set(0f, 0f, timelineControl.CanvasWidth, Mathf.Max((float)FsmList.Count * 20f, graphArea.height - scrollbarHeight));
			scrollPosition.x = timelineControl.CanvasOffset;
			scrollPosition = GUI.BeginScrollView(graphArea, scrollPosition, canvasArea, alwaysShowHorizontal: true, alwaysShowVertical: true);
			timelineControl.CanvasOffset = scrollPosition.x;
			GUIHelpers.BeginGuiColor(Color.white);
			listItemArea.Set(0f, (float)firstVisibleItem * 20f, canvasArea.width, 20f);
			for (int i = firstVisibleItem; i < lastVisibleItem; i++)
			{
				DoTimelineBar(FsmList[i], listItemArea);
				listItemArea.y += 20f;
			}
			GUIHelpers.EndGuiColor();
			GUI.EndScrollView();
		}

		private void DoTimelineBar(Fsm fsm, Rect area)
		{
			if (!Application.isPlaying || fsm == null)
			{
				return;
			}
			FsmLog myLog = fsm.MyLog;
			if (myLog == null || myLog.Entries == null)
			{
				return;
			}
			GUI.BeginGroup(area);
			float startTime = 0f;
			FsmState fsmState = null;
			for (int i = 0; i < myLog.Entries.Count; i++)
			{
				FsmLogEntry fsmLogEntry = myLog.Entries[i];
				if (fsmLogEntry.LogType == FsmLogType.ExitState)
				{
					if (fsmLogEntry.Time > timelineControl.VisibleRangeStart)
					{
						DrawTimelineBar(startTime, fsmLogEntry.Time, fsmState);
					}
					fsmState = null;
				}
				if (fsmLogEntry.LogType == FsmLogType.EnterState)
				{
					if (fsmLogEntry.Time > timelineControl.VisibleRangeEnd)
					{
						GUI.EndGroup();
						return;
					}
					fsmState = fsmLogEntry.State;
					startTime = fsmLogEntry.Time;
				}
				_ = fsmLogEntry.LogType;
				_ = fsmLogEntry.LogType;
			}
			if (fsmState != null)
			{
				DrawTimelineBar(startTime, FsmTime.RealtimeSinceStartup, fsmState);
			}
			GUI.EndGroup();
		}

		private void DrawTimelineBar(float startTime, float endTime, FsmState state)
		{
			if (state != null)
			{
				stateBox.Set(startTime * timeScale, 0f, (endTime - startTime) * timeScale, 20f);
				GUI.backgroundColor = PlayMakerPrefs.Colors[state.ColorIndex];
				GUI.Box(stateBox, new GUIContent("", state.Name), FsmEditorStyles.TimelineBar);
				GUI.backgroundColor = Color.white;
				GUIStyle style = FsmEditorStyles.TimelineBarText;
				if (startTime < timelineControl.VisibleRangeStart)
				{
					stateBox.x = timelineControl.VisibleRangeStart * timeScale;
					stateBox.width = (endTime - timelineControl.VisibleRangeStart) * timeScale;
					style = FsmEditorStyles.TimelineLabelLeft;
				}
				if (GUI.Button(stateBox, state.Name, style))
				{
					SelectFsm(state.Fsm);
					TimelineClicked(startTime);
				}
			}
		}

		private void DrawDebugLine()
		{
			if (Application.isPlaying && eventType == EventType.Repaint)
			{
				float time;
				if (EditorApplication.isPaused)
				{
					GUI.backgroundColor = Color.yellow;
					time = DebugFlow.CurrentDebugTime;
				}
				else
				{
					GUI.backgroundColor = Color.white;
					time = FsmTime.RealtimeSinceStartup;
				}
				timelineControl.DrawDebugLine(time);
			}
		}

		private void TimelineClicked(float time)
		{
			if (currentEvent.button == 0 && !Keyboard.AltAction())
			{
				SetDebugTime(time);
			}
		}

		private void SetDebugTime(float time)
		{
			if (FsmEditorSettings.LogPauseOnSelect && !EditorApplication.isPaused)
			{
				EditorApplication.isPaused = true;
			}
			timelineControl.FrameTime(time);
			DebugFlow.SetDebugTime(time);
			Repaint();
		}

		private GenericMenu GenerateFilterMenu()
		{
			GenericMenu genericMenu = new GenericMenu();
			genericMenu.AddItem(new GUIContent(Strings.FilterMenu_All_FSMs), on: false, SetFilterMode, FsmFilter.All);
			genericMenu.AddItem(new GUIContent(Strings.FilterMenu_FSMs_in_Scene), on: false, SetFilterMode, FsmFilter.InScene);
			genericMenu.AddItem(new GUIContent(Strings.FilterMenu_On_Selected_Objects), on: false, SetFilterMode, FsmFilter.OnSelectedObject);
			genericMenu.AddItem(new GUIContent(Strings.FilterMenu_Recently_Selected), on: false, SetFilterMode, FsmFilter.RecentlySelected);
			return genericMenu;
		}

		private void SetFilterMode(object userdata)
		{
			SetFilterMode((FsmFilter)userdata);
		}

		private void SetFilterMode(FsmFilter mode)
		{
			filterMode = mode;
			RefreshList();
		}

		public void OnSelectionChange()
		{
			RefreshList();
		}

		private void RefreshList()
		{
			fsmList.Clear();
			if (filterMode == FsmFilter.RecentlySelected)
			{
				fsmList.AddRange(FsmEditor.SelectionHistory.GetRecentlySelectedFSMs());
			}
			else
			{
				foreach (Fsm sortedFsm in FsmEditor.SortedFsmList)
				{
					switch (filterMode)
					{
					case FsmFilter.All:
						fsmList.Add(sortedFsm);
						break;
					case FsmFilter.OnSelectedObject:
						if (sortedFsm.GameObject != null && Selection.Contains(sortedFsm.GameObject))
						{
							fsmList.Add(sortedFsm);
						}
						break;
					case FsmFilter.WithErrors:
						if (sortedFsm.HasErrors)
						{
							fsmList.Add(sortedFsm);
						}
						break;
					case FsmFilter.InScene:
						if (!FsmPrefabs.IsPersistent(sortedFsm))
						{
							fsmList.Add(sortedFsm);
						}
						break;
					}
				}
			}
			Repaint();
		}

		protected void Update()
		{
			if (EditorApplication.isPaused)
			{
				if (Math.Abs(lastDebugTime - DebugFlow.CurrentDebugTime) > float.Epsilon)
				{
					lastDebugTime = DebugFlow.CurrentDebugTime;
					Repaint();
				}
			}
			else if (Application.isPlaying)
			{
				if (timelineControl != null)
				{
					timelineControl.SetLength(FsmTime.RealtimeSinceStartup);
				}
				Repaint();
			}
		}

		[Localizable(false)]
		private void SaveSettings()
		{
			EditorPrefs.SetFloat("PlayMaker.TimelineWindow.TimeScale", timelineControl.TimeScale);
			EditorPrefs.SetFloat("PlayMaker.TimelineWindow.Offset", timelineControl.Offset);
			EditorPrefs.SetInt("PlayMaker.TimelineWindow.FilterMode", (int)filterMode);
		}

		[Localizable(false)]
		private void LoadSettings()
		{
			timelineControl.TimeScale = EditorPrefs.GetFloat("PlayMaker.TimelineWindow.TimeScale", 100f);
			timelineControl.Offset = EditorPrefs.GetFloat("PlayMaker.TimelineWindow.Offset", 0f);
			filterMode = (FsmFilter)EditorPrefs.GetInt("PlayMaker.TimelineWindow.FilterMode", 4);
		}
	}
}
