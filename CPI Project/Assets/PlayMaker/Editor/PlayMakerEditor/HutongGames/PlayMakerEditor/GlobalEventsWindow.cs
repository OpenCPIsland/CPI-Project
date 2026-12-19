using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using HutongGames.PlayMakerEditorData;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class GlobalEventsWindow : BaseEditorWindow
	{
		private class EventLine
		{
			public readonly FsmEvent fsmEvent;

			public readonly GUIContent label;

			public readonly int count;

			public readonly string countLabel;

			public EventLine(FsmEvent fsmEvent)
			{
				this.fsmEvent = fsmEvent;
				label = new GUIContent(fsmEvent.Name, EventEditorData.GetEventTooltip(fsmEvent));
				count = 0;
				usageCount.TryGetValue(fsmEvent, out count);
				countLabel = ((count > 0) ? count.ToString(CultureInfo.CurrentCulture) : "-");
			}
		}

		private static GlobalEventsWindow instance;

		private ScrollView _scrollView;

		private FsmEvent selectedEvent;

		private SearchBox searchBox;

		private string searchString = "";

		private double clickTime;

		private List<EventLine> eventList = new List<EventLine>();

		private static readonly Dictionary<FsmEvent, int> usageCount = new Dictionary<FsmEvent, int>();

		private bool sortByUsageCount;

		private bool updateEventList;

		private ScrollView scrollView => _scrollView ?? (_scrollView = new ScrollView(FsmEditor.Window));

		public override void Initialize()
		{
			isToolWindow = true;
			if (instance == null)
			{
				instance = this;
			}
			minSize = new Vector2(200f, 200f);
			searchString = "";
			selectedEvent = null;
			InitSearchBox();
			BuildFilteredList();
		}

		public override void InitWindowTitle()
		{
			SetTitle(Strings.EventsWindow_Title);
		}

		private void InitSearchBox()
		{
			if (this.searchBox == null)
			{
				this.searchBox = new SearchBox(this)
				{
					SearchModes = new string[4] { "All", "Global", "Local", "System" },
					HasPopupSearchModes = true
				};
				SearchBox searchBox = this.searchBox;
				searchBox.SearchChanged = (EditorApplication.CallbackFunction)Delegate.Combine(searchBox.SearchChanged, new EditorApplication.CallbackFunction(UpdateSearchResults));
				this.searchBox.Focus();
			}
		}

		public void OnDisable()
		{
			if (instance == this)
			{
				instance = null;
			}
		}

		public static void DeselectAll()
		{
			if (instance != null)
			{
				instance.selectedEvent = null;
				instance.Repaint();
			}
		}

		public static void ResetView()
		{
			if (!(instance == null))
			{
				instance.selectedEvent = null;
				instance.BuildFilteredList();
				instance.Repaint();
			}
		}

		public static void UpdateView(string eventName)
		{
			if (!(instance == null))
			{
				instance.UpdateUseCount(eventName);
				instance.Repaint();
			}
		}

		protected override void DoUpdateHighlightIdentifiers()
		{
			HighlighterHelper.FromPosition(0f, 14f, position.width, position.height - 40f, "Event List");
		}

		public override void DoGUI()
		{
			if (updateEventList)
			{
				BuildFilteredList();
				updateEventList = false;
			}
			if (EditorApplication.isPlaying && FsmEditorSettings.DisableEventBrowserWhenPlaying)
			{
				GUILayout.Label(Strings.EventsWindow_Disabled_When_Playing);
				FsmEditorSettings.DisableEventBrowserWhenPlaying = !GUILayout.Toggle(!FsmEditorSettings.DisableEventBrowserWhenPlaying, Strings.EventsWindow_Enable_When_Playing);
				if (GUI.changed)
				{
					FsmEditorSettings.SaveSettings();
				}
				return;
			}
			DoToolbar();
			DoTableHeaders();
			DoEventTable();
			if (Event.current.type == EventType.ContextClick)
			{
				GenerateEventManagerMenu().ShowAsContext();
			}
			DoBottomPanel();
			if (Event.current.type == EventType.MouseUp && Event.current.button == 0 && GUIUtility.hotControl == 0)
			{
				GUIUtility.keyboardControl = 0;
			}
			if (Event.current.type == EventType.MouseDown && GUIUtility.keyboardControl == 0)
			{
				selectedEvent = null;
				Repaint();
			}
		}

		private void DoToolbar()
		{
			EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
			GUILayout.Space(4f);
			searchBox.OnGUI();
			if (GUILayout.Button(FsmEditorContent.RefreshEventList, EditorStyles.toolbarButton, GUILayout.Width(60f)))
			{
				ResetView();
			}
			HighlighterHelper.FromGUILayout("Refresh");
			if (FsmEditorGUILayout.ToolbarSettingsButton())
			{
				GenerateEventManagerMenu().ShowAsContext();
			}
			EditorGUILayout.EndHorizontal();
		}

		private void UpdateSearchResults()
		{
			searchString = searchBox.SearchString;
			BuildFilteredList();
		}

		private void BuildFilteredList()
		{
			FsmEvent.SanityCheckEventList();
			UpdateUseCount();
			List<FsmEvent> list = searchBox.SearchMode switch
			{
				0 => new List<FsmEvent>(FsmEvent.EventList), 
				1 => FsmEvent.EventList.Where((FsmEvent p) => p.IsGlobal).ToList(), 
				2 => FsmEvent.EventList.Where((FsmEvent p) => !p.IsGlobal).ToList(), 
				3 => FsmEvent.EventList.Where((FsmEvent p) => p.IsSystemEvent).ToList(), 
				_ => new List<FsmEvent>(FsmEvent.EventList), 
			};
			if (string.IsNullOrEmpty(searchString))
			{
				eventList = new List<EventLine>();
				foreach (FsmEvent item in list)
				{
					eventList.Add(new EventLine(item));
				}
				eventList.Sort(CompareEventsByName);
				return;
			}
			eventList.Clear();
			string value = searchString.ToUpper();
			foreach (FsmEvent item2 in list)
			{
				if (item2.Name.ToUpper().Contains(value))
				{
					eventList.Add(new EventLine(item2));
				}
			}
			eventList.Sort(CompareEventsByName);
		}

		private static int CompareEventsByName(EventLine event1, EventLine event2)
		{
			if (event1.fsmEvent.IsSystemEvent && !event2.fsmEvent.IsSystemEvent)
			{
				return -1;
			}
			if (!event1.fsmEvent.IsSystemEvent && event2.fsmEvent.IsSystemEvent)
			{
				return 1;
			}
			return string.Compare(event1.fsmEvent.Name, event2.fsmEvent.Name, StringComparison.Ordinal);
		}

		private void DoTableHeaders()
		{
			EditorGUILayout.BeginHorizontal();
			bool changed = GUI.changed;
			GUI.changed = false;
			GUILayout.BeginHorizontal(FsmEditorStyles.TopBarBG);
			GUILayout.Label(new GUIContent(FsmEditorStyles.BroadcastIcon, Strings.Tooltip_Global_Event_Flag), GUILayout.Width(18f), GUILayout.Height(18f));
			GUILayout.Space(2f);
			sortByUsageCount = !GUILayout.Toggle(!sortByUsageCount, new GUIContent(Strings.Label_Event, Strings.Tooltip_Event_GUI), FsmEditorStyles.TableRowHeader);
			GUILayout.FlexibleSpace();
			sortByUsageCount = GUILayout.Toggle(sortByUsageCount, new GUIContent(Strings.Label_Used, Strings.Tooltip_Events_Used), FsmEditorStyles.TableRowHeader, GUILayout.MaxWidth(40f));
			GUILayout.Space(20f);
			GUILayout.EndHorizontal();
			if (!GUI.changed)
			{
				GUI.changed = changed;
			}
			EditorGUILayout.EndHorizontal();
			if (FsmEditorSettings.ShowHints)
			{
				GUILayout.Box(Strings.Hint_Events_Window, FsmEditorStyles.HintBox);
			}
		}

		private void DoEventTable()
		{
			scrollView.Begin(enabled: true);
			foreach (EventLine @event in eventList)
			{
				DoEventLine(@event);
			}
			GUILayout.Space(20f);
			scrollView.End();
			GUILayout.FlexibleSpace();
		}

		[Localizable(false)]
		private void DoEventLine(EventLine eventLine)
		{
			int count = eventLine.count;
			if (count == 0 && FsmEditorSettings.HideUnusedEvents)
			{
				return;
			}
			GUILayout.BeginHorizontal((selectedEvent != null && eventLine.fsmEvent.Name == selectedEvent.Name) ? FsmEditorStyles.SelectedEventBox : FsmEditorStyles.TableRowBox);
			EditorGUI.BeginDisabledGroup(eventLine.fsmEvent.IsSystemEvent);
			bool flag = GUILayout.Toggle(eventLine.fsmEvent.IsGlobal, new GUIContent("", Strings.Label_Global), FsmEditorStyles.TableRowCheckBox, GUILayout.MaxWidth(17f), GUILayout.MinWidth(17f));
			if (flag != eventLine.fsmEvent.IsGlobal)
			{
				EditPlayMakerGlobals.SetEventIsGlobal(eventLine.fsmEvent, flag);
			}
			EditorGUI.EndDisabledGroup();
			GUIStyle style = ((selectedEvent != null && eventLine.fsmEvent.Name == selectedEvent.Name) ? FsmEditorStyles.TableRowTextSelected : FsmEditorStyles.TableRowText);
			if (GUILayout.Button(eventLine.label, style, GUILayout.MinWidth(position.width - 100f)))
			{
				SelectEvent(eventLine.fsmEvent);
				if (Event.current.button == 1 || EditorGUI.actionKey)
				{
					GenerateUsageContextMenu(selectedEvent).ShowAsContext();
				}
				if (EditorApplication.timeSinceStartup - clickTime < 0.3)
				{
					AddSelectedEventToState();
				}
				clickTime = EditorApplication.timeSinceStartup;
			}
			GUILayout.FlexibleSpace();
			GUILayout.Label(eventLine.countLabel, style);
			GUILayout.Space(10f);
			EditorGUI.BeginDisabledGroup(eventLine.fsmEvent.IsSystemEvent);
			if (FsmEditorGUILayout.DeleteButton() && Dialogs.YesNoDialog(Strings.Dialog_Delete_Event, string.Format(Strings.Dialog_Delete_Event_Are_you_sure, (count > 0) ? ("\n\n" + Strings.Dialog_Delete_Event_Used_By + count + ((count > 1) ? Strings.Label_Postfix_FSMs_Plural : Strings.Label_Postfix_FSM)) : "")))
			{
				EditorCommands.DeleteEventFromAll(eventLine.fsmEvent);
				FsmEditor.EventsManager.Reset();
				FsmEvent.RemoveEventFromEventList(eventLine.fsmEvent);
				if (eventLine.fsmEvent.IsGlobal)
				{
					PlayMakerGlobals.RemoveGlobalEvent(eventLine.fsmEvent.Name);
					FsmEditor.SaveGlobals();
				}
				BuildFilteredList();
				Repaint();
			}
			EditorGUI.EndDisabledGroup();
			GUILayout.EndHorizontal();
			if (eventLine.fsmEvent == selectedEvent)
			{
				scrollView.SetAutoScrollTarget(GUILayoutUtility.GetLastRect());
			}
		}

		public void UpdateUseCount()
		{
			if (EditorApplication.isPlayingOrWillChangePlaymode)
			{
				return;
			}
			usageCount.Clear();
			foreach (FsmEvent @event in FsmEvent.EventList)
			{
				int value = CountEventUsage(@event);
				usageCount.Add(@event, value);
			}
			updateEventList = true;
		}

		public void UpdateUseCount(string eventName)
		{
			if (!EditorApplication.isPlayingOrWillChangePlaymode)
			{
				FsmEvent fsmEvent = FsmEvent.EventList.Find((FsmEvent x) => x.Name == eventName);
				if (fsmEvent != null)
				{
					usageCount.Remove(fsmEvent);
					int value = CountEventUsage(fsmEvent);
					usageCount.Add(fsmEvent, value);
					updateEventList = true;
				}
			}
		}

		private static int CountEventUsage(FsmEvent fsmEvent)
		{
			if (fsmEvent == null)
			{
				return 0;
			}
			int num = 0;
			foreach (Fsm fsm in FsmEditor.FsmList)
			{
				FsmEvent[] events = fsm.Events;
				foreach (FsmEvent fsmEvent2 in events)
				{
					if (fsmEvent.Name == fsmEvent2.Name)
					{
						num++;
						break;
					}
				}
			}
			return num;
		}

		private GenericMenu GenerateUsageContextMenu(FsmEvent fsmEvent)
		{
			UpdateUseCount();
			GenericMenu genericMenu = new GenericMenu();
			usageCount.TryGetValue(fsmEvent, out var value);
			if (value == 0)
			{
				genericMenu.AddDisabledItem(new GUIContent(Strings.Menu_No_FSMs_Use_This_Event));
				genericMenu.AddSeparator("");
				if (FsmEditor.SelectedFsm == null || FsmEditor.SelectedFsm.HasEvent(selectedEvent.Name))
				{
					genericMenu.AddDisabledItem(new GUIContent(Strings.Menu_Add_Event_to_FSM));
				}
				else
				{
					genericMenu.AddItem(new GUIContent(Strings.Menu_Add_Event_to_FSM), on: false, AddSelectedEventToState);
				}
				return genericMenu;
			}
			List<string> list = new List<string>();
			foreach (Fsm fsm in FsmEditor.FsmList)
			{
				if (fsm == null || !(fsm.OwnerObject != null))
				{
					continue;
				}
				FsmEvent[] events = fsm.Events;
				for (int i = 0; i < events.Length; i++)
				{
					if (events[i].Name == fsmEvent.Name)
					{
						string text = Labels.GenerateUniqueLabel(list, Labels.GetFullFsmLabel(fsm));
						genericMenu.AddItem(new GUIContent(text), FsmEditor.SelectedFsm == fsm, EditorCommands.SelectFsm, fsm);
						list.Add(text);
					}
				}
			}
			genericMenu.AddSeparator("");
			if (FsmEditor.SelectedFsm == null || FsmEditor.SelectedFsm.HasEvent(selectedEvent.Name))
			{
				genericMenu.AddDisabledItem(new GUIContent(Strings.Menu_Add_Event_to_FSM));
			}
			else
			{
				genericMenu.AddItem(new GUIContent(Strings.Menu_Add_Event_to_FSM), on: false, AddSelectedEventToState);
			}
			return genericMenu;
		}

		public static void SyncSelection(FsmEvent fsmEvent)
		{
			if (instance != null)
			{
				instance.SelectEvent(fsmEvent);
				instance.Repaint();
			}
		}

		private void SelectEvent(FsmEvent fsmEvent)
		{
			if (fsmEvent != null)
			{
				if (Event.current != null)
				{
					GUIUtility.keyboardControl = 0;
				}
				selectedEvent = fsmEvent;
				FsmEditor.EventsManager.SelectEvent(fsmEvent, syncSelection: false);
				scrollView.AutoScroll();
			}
		}

		private void AddSelectedEventToState()
		{
			if (selectedEvent != null && FsmEditor.SelectedFsm != null && !FsmEditor.SelectedFsm.HasEvent(selectedEvent.Name))
			{
				EditorCommands.AddEvent(selectedEvent.Name);
				FsmEditor.Inspector.ResetView();
				GUIHelpers.SafeExitGUI();
			}
		}

		private void DoBottomPanel()
		{
			GUILayout.BeginVertical(FsmEditorStyles.BottomBarBG);
			GUILayout.BeginHorizontal();
			bool enabled = GUI.enabled;
			if (FsmEditor.SelectedFsm == null || selectedEvent == null || FsmEditor.SelectedFsm.HasEvent(selectedEvent.Name))
			{
				GUI.enabled = false;
			}
			if (GUILayout.Button(Strings.Command_Add_Selected_Event_To_FSM))
			{
				AddSelectedEventToState();
			}
			GUI.enabled = enabled;
			if (FsmEditorGUILayout.HelpButton())
			{
				EditorCommands.OpenWikiPage(WikiPages.EventBrowser);
			}
			GUILayout.EndHorizontal();
			GUILayout.EndVertical();
		}

		private static GenericMenu GenerateEventManagerMenu()
		{
			GenericMenu genericMenu = new GenericMenu();
			genericMenu.AddItem(new GUIContent(Strings.Menu_Hide_Unused_Events), FsmEditorSettings.HideUnusedEvents, ToggleHideUnusedEvents);
			genericMenu.AddItem(new GUIContent(Strings.Menu_Disable_Window_When_Playing), FsmEditorSettings.DisableEventBrowserWhenPlaying, ToggleDisableWindow);
			return genericMenu;
		}

		private static void ToggleHideUnusedEvents()
		{
			FsmEditorSettings.HideUnusedEvents = !FsmEditorSettings.HideUnusedEvents;
			FsmEditorSettings.SaveSettings();
		}

		private static void ToggleDisableWindow()
		{
			FsmEditorSettings.DisableEventBrowserWhenPlaying = !FsmEditorSettings.DisableEventBrowserWhenPlaying;
			FsmEditorSettings.SaveSettings();
		}
	}
}
