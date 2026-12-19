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
	public class FsmEventManager
	{
		private class EventLine
		{
			public readonly FsmEvent fsmEvent;

			public readonly GUIContent label;

			public readonly int count;

			public readonly string countLabel;

			public readonly bool isOutput;

			public bool isSystemEvent => fsmEvent.IsSystemEvent;

			public bool isGlobal => fsmEvent.IsGlobal;

			public EventLine(FsmEvent fsmEvent)
			{
				this.fsmEvent = fsmEvent;
				label = new GUIContent(fsmEvent.Name, EventEditorData.GetEventTooltip(fsmEvent));
				count = FsmSearch.GetEventUseCount(FsmEditor.SelectedFsm, fsmEvent.Name);
				countLabel = ((count >= 0) ? count.ToString(CultureInfo.CurrentCulture) : "-");
				isOutput = IsOutputEvent(fsmEvent);
			}
		}

		private List<EventLine> eventList = new List<EventLine>();

		private ScrollView _scrollView;

		private FsmEvent selectedEvent;

		private string newEventName = "";

		private bool sortByUsageCount;

		private Rect globalCheckboxRect;

		private Rect eventNameRect;

		private Rect usedCountRect;

		private Rect deleteButtonRect;

		private string savedSelection;

		private ScrollView scrollView => _scrollView ?? (_scrollView = new ScrollView(FsmEditor.Window));

		public void Init()
		{
			FsmEvent.EventList.Sort();
			UpdateEventList();
		}

		public void Reset()
		{
			DeselectAll();
			UpdateEventList();
			FsmEditor.Repaint(instant: true);
			FsmEditor.RepaintAll();
		}

		public void DeselectAll()
		{
			Keyboard.ResetFocus();
			selectedEvent = null;
			newEventName = "";
			FsmEditor.Repaint(instant: true);
		}

		private void UpdateEventList()
		{
			foreach (Fsm fsm in FsmEditor.FsmList)
			{
				SanityCheckEventList(fsm);
			}
			if (FsmEditor.SelectedFsm != null)
			{
				FsmSearch.Update(FsmEditor.SelectedFsm);
				FsmEditor.SelectedFsm.InitEvents();
				SanityCheckEventList(FsmEditor.SelectedFsm);
				eventList = new List<EventLine>();
				FsmEvent[] events = FsmEditor.SelectedFsm.Events;
				foreach (FsmEvent fsmEvent in events)
				{
					eventList.Add(new EventLine(fsmEvent));
				}
				SortEvents();
			}
			else
			{
				eventList = new List<EventLine>();
			}
		}

		private GenericMenu GenerateEventManagerMenu()
		{
			GenericMenu genericMenu = new GenericMenu();
			genericMenu.AddItem(new GUIContent("Sort By/Event Name"), !sortByUsageCount, () =>
			{
				SortByUsedCount(state: false);
			});
			genericMenu.AddItem(new GUIContent("Sort By/Used Count"), sortByUsageCount, () =>
			{
				SortByUsedCount(state: true);
			});
			genericMenu.AddItem(new GUIContent(Strings.Menu_Remove_Unused_Events), on: false, DeleteUnusedEvents);
			genericMenu.AddSeparator("");
			genericMenu.AddItem(new GUIContent(Strings.Menu_Event_Browser), on: false, FsmEditor.OpenGlobalEventsWindow);
			genericMenu.AddSeparator("");
			genericMenu.AddItem(new GUIContent(Strings.Menu_Online_Help), on: false, OpenOnlineHelp);
			return genericMenu;
		}

		private void SortByUsedCount(bool state)
		{
			sortByUsageCount = state;
			UpdateEventList();
		}

		private static void OpenOnlineHelp()
		{
			EditorCommands.OpenWikiPage(WikiPages.EventManager);
		}

		private void DeleteUnusedEvents()
		{
			FsmSearch.Update(FsmEditor.SelectedFsm);
			List<string> unusedEvents = FsmSearch.GetUnusedEvents(FsmEditor.SelectedFsm);
			int count = unusedEvents.Count;
			if (count == 0)
			{
				EditorUtility.DisplayDialog(Strings.Dialog_Delete_Unused_Events, Strings.Dialog_No_unused_events, Strings.OK);
				return;
			}
			if (Dialogs.YesNoDialog(Strings.Dialog_Delete_Unused_Events, string.Format(Strings.Dialog_Delete_Unused_Events_Are_you_sure, count)))
			{
				FsmEditor.RecordUndo(Strings.Dialog_Delete_Unused_Events);
				foreach (string item in unusedEvents)
				{
					if (!FsmEvent.IsEventGlobal(item))
					{
						FsmEditor.SelectedFsm.DeleteEvent(item);
					}
				}
				Reset();
			}
			FsmEditor.SetFsmDirty(errorCheck: true);
		}

		private void SortEvents()
		{
			if (sortByUsageCount)
			{
				eventList.Sort(CompareEventsByUseCount);
			}
			else
			{
				eventList.Sort(CompareEventsByName);
			}
		}

		private static int CompareEventsByName(EventLine event1, EventLine event2)
		{
			return string.Compare(event1.fsmEvent.Name, event2.fsmEvent.Name, StringComparison.Ordinal);
		}

		private static int CompareEventsByUseCount(EventLine event1, EventLine event2)
		{
			if (event1 == null)
			{
				if (event2 == null)
				{
					return 0;
				}
				return -1;
			}
			if (event2 == null)
			{
				return 1;
			}
			int num = event2.count.CompareTo(event1.count);
			if (num == 0)
			{
				return string.Compare(event1.label.text, event2.label.text, StringComparison.CurrentCulture);
			}
			return num;
		}

		public void OnGUI()
		{
			if (FsmEditor.SelectedFsm == null)
			{
				GUILayout.FlexibleSpace();
				return;
			}
			if (InspectorPanel.DoUsesTemplateUI())
			{
				GUILayout.FlexibleSpace();
				return;
			}
			DoTableHeaders();
			DoEventTable();
			if (Event.current.type == EventType.ContextClick)
			{
				GenerateEventManagerMenu().ShowAsContext();
			}
			GUILayout.BeginVertical(FsmEditorStyles.BottomBarBG);
			DoEventEditor();
			GUILayout.Space(2f);
			if (GUILayout.Button(FsmEditorContent.EventBrowserButtonLabel))
			{
				FsmEditor.OpenGlobalEventsWindow();
				GUIUtility.ExitGUI();
			}
			if (FsmEditorSettings.ShowHints)
			{
				GUILayout.Box(Strings.Tooltip_Event_Browser_Button_in_Events_Tab, FsmEditorStyles.HintBox);
			}
			GUILayout.EndVertical();
		}

		private void DoTableHeaders()
		{
			GUILayout.BeginVertical(FsmEditorStyles.TopBarBG);
			EditorGUILayout.BeginHorizontal();
			EditorGUI.BeginChangeCheck();
			GUILayout.BeginHorizontal(FsmEditorStyles.TableRowBox);
			GUILayout.Space(-5f);
			GUILayout.Toggle(false, FsmEditorContent.EventBroadcastIcon, FsmEditorStyles.TableRowHeader, GUILayout.Width(18f), GUILayout.Height(16f));
			GUILayout.Space(3f);
			if (GUILayout.Button(FsmEditorContent.EventHeaderLabel, FsmEditorStyles.TableRowHeader, GUILayout.Width(FsmEditor.InspectorPanelWidth - 85f)))
			{
				sortByUsageCount = false;
			}
			if (GUILayout.Button(FsmEditorContent.EventUsedHeaderLabel, FsmEditorStyles.TableRowHeader))
			{
				sortByUsageCount = true;
			}
			if (FsmEditorGUILayout.SettingsButton())
			{
				GenerateEventManagerMenu().ShowAsContext();
			}
			GUILayout.EndHorizontal();
			if (EditorGUI.EndChangeCheck())
			{
				SortEvents();
			}
			EditorGUILayout.EndHorizontal();
			if (FsmEditorSettings.ShowHints)
			{
				GUILayout.Box(Strings.Hint_EventManager, FsmEditorStyles.HintBox);
			}
			GUILayout.EndVertical();
		}

		private void DoEventTable()
		{
			scrollView.Begin(enabled: true);
			if (eventList.Count == 0)
			{
				GUILayout.BeginHorizontal(FsmEditorStyles.TableRowBox);
				GUILayout.Label(Strings.Label_None_In_Table);
				GUILayout.EndHorizontal();
			}
			List<EventLine> list = new List<EventLine>();
			for (int i = 0; i < eventList.Count; i++)
			{
				EventLine eventLine = eventList[i];
				if (!eventLine.isOutput)
				{
					DoEventLine(eventLine);
				}
				else
				{
					list.Add(eventLine);
				}
			}
			if (list.Count > 0)
			{
				GUILayout.Space(5f);
				GUILayout.Box(FsmEditorContent.OutputsSection, FsmEditorStyles.SectionTitle);
				FsmEditorGUILayout.LightDivider();
				foreach (EventLine item in list)
				{
					DoEventLine(item);
				}
			}
			if (GUIHelpers.ClickableEmptySpace())
			{
				DeselectAll();
			}
			scrollView.End();
		}

		public static bool IsOutputEvent(string eventName)
		{
			if (FsmEditor.SelectedFsm == null)
			{
				return false;
			}
			return FsmEditor.SelectedFsm.OutputEvents.Find((FsmEvent x) => x.Name == eventName) != null;
		}

		public static bool IsOutputEvent(FsmEvent fsmEvent)
		{
			if (FsmEditor.SelectedFsm == null)
			{
				return false;
			}
			return FsmEditor.SelectedFsm.OutputEvents.Find((FsmEvent x) => x.Name == fsmEvent.Name) != null;
		}

		private void DoEventLine(EventLine eventLine)
		{
			bool flag = Event.current.type == EventType.Repaint;
			Rect rect = GUILayoutUtility.GetRect(GUIContent.none, FsmEditorStyles.TableRowBox);
			bool flag2 = selectedEvent != null && eventLine.label.text == selectedEvent.Name;
			if (flag)
			{
				if (flag2)
				{
					FsmEditorStyles.SelectedEventBox.Draw(rect);
				}
				else
				{
					FsmEditorStyles.TableRowBoxNoDivider.Draw(rect);
				}
			}
			GUIStyle gUIStyle;
			GUIStyle style;
			if (flag2)
			{
				gUIStyle = FsmEditorStyles.TableRowTextSelected;
				style = FsmEditorStyles.TableRowTextSelectedAlignRight;
			}
			else
			{
				gUIStyle = FsmEditorStyles.TableRowText;
				style = FsmEditorStyles.TableRowTextAlignRight;
			}
			globalCheckboxRect.Set(3f, rect.y + 2f, 15f, rect.height - 2f);
			eventNameRect.Set(globalCheckboxRect.xMax + (float)gUIStyle.margin.left, rect.y, rect.width - 75f - (float)gUIStyle.margin.horizontal, rect.height);
			usedCountRect.Set(eventNameRect.xMax, rect.y, 30f, rect.height);
			deleteButtonRect.Set(rect.xMax - 20f, rect.y + 3f, 20f, rect.height);
			EditorGUI.BeginDisabledGroup(eventLine.isSystemEvent);
			bool flag3 = GUI.Toggle(globalCheckboxRect, eventLine.isGlobal, FsmEditorContent.GlobalEventTooltipLabel, FsmEditorStyles.TableRowCheckBox);
			if (flag3 != eventLine.isGlobal)
			{
				EditPlayMakerGlobals.SetEventIsGlobal(eventLine.fsmEvent, flag3);
				GlobalEventsWindow.ResetView();
			}
			EditorGUI.EndDisabledGroup();
			if (GUI.Button(eventNameRect, eventLine.label, gUIStyle))
			{
				SelectEvent(eventLine.fsmEvent);
				GUIUtility.keyboardControl = 0;
				if (Event.current.button == 1 || EditorGUI.actionKey)
				{
					Menus.DoEventUsageContextMenu(FsmEditor.SelectedFsm, selectedEvent);
				}
			}
			GUI.Label(usedCountRect, eventLine.countLabel, style);
			if (FsmEditorGUI.DeleteButton(deleteButtonRect))
			{
				EditorCommands.DeleteEvent(eventLine.fsmEvent);
				Reset();
			}
			if (flag2)
			{
				scrollView.SetAutoScrollTarget(rect);
			}
		}

		private void DoEventEditor()
		{
			if (EditorWindow.focusedWindow != FsmEditor.Window)
			{
				return;
			}
			EditorGUIUtility.labelWidth = 86f;
			bool flag = !FsmEvent.IsNullOrEmpty(selectedEvent);
			if (flag && FsmEditorSettings.ShowHints)
			{
				GUILayout.Box(selectedEvent.IsSystemEvent ? Strings.Hint_System_Events_cannot_be_renamed : Strings.Hint_Use_Event_Browser_to_rename_globally, FsmEditorStyles.HintBox);
			}
			if (flag && selectedEvent.IsGlobal)
			{
				FsmEditorGUILayout.ReadonlyTextField(FsmEditorContent.GlobalEventName, newEventName);
			}
			else if (!flag || !selectedEvent.IsSystemEvent)
			{
				EditorGUILayout.BeginHorizontal();
				newEventName = EditorGUILayout.TextField(flag ? FsmEditorContent.EditEventNameLabel : FsmEditorContent.AddEventLabel, newEventName);
				string text = FsmEditorGUILayout.FsmEventListPopup();
				if (text != "")
				{
					AddEvent(text);
					return;
				}
				EditorGUILayout.EndHorizontal();
				if (!flag && FsmEditorSettings.ShowHints)
				{
					GUILayout.Box(Strings.Tooltip_EventManager_Add_Event, FsmEditorStyles.HintBox);
				}
			}
			if (flag)
			{
				bool flag2 = false;
				foreach (FsmEvent exposedEvent in FsmEditor.SelectedFsm.ExposedEvents)
				{
					if (exposedEvent.Name == selectedEvent.Name)
					{
						flag2 = true;
						break;
					}
				}
				bool flag3 = EditorGUILayout.Toggle(FsmEditorContent.EventInspectorLabel, flag2);
				if (flag2 != flag3)
				{
					if (!flag3)
					{
						EditorCommands.RemoveExposedEvent(FsmEditor.SelectedFsm, selectedEvent);
					}
					else
					{
						EditorCommands.AddExposedEvent(FsmEditor.SelectedFsm, selectedEvent);
					}
					FsmEditor.OnControlsChanged();
				}
				bool flag4 = IsOutputEvent(FsmEditor.SelectedFsm, selectedEvent);
				bool flag5 = EditorGUILayout.Toggle(FsmEditorContent.IsOutputEventLabel, flag4);
				if (flag4 != flag5)
				{
					if (!flag5)
					{
						EditorCommands.RemoveOutputEvent(FsmEditor.SelectedFsm, selectedEvent);
					}
					else
					{
						EditorCommands.AddOutputEvent(FsmEditor.SelectedFsm, selectedEvent);
					}
					UpdateEventList();
					FsmEditor.OnControlsChanged();
					GUIHelpers.SafeExitGUI();
				}
				if (FsmEditorSettings.ShowHints)
				{
					GUILayout.Box(Strings.Hint_EventManager_Expose_Events, FsmEditorStyles.HintBox);
				}
			}
			string text2 = ValidateEventName(flag);
			bool flag6 = string.IsNullOrEmpty(text2);
			if (!flag6)
			{
				GUILayout.Box(text2, FsmEditorStyles.ErrorBox);
			}
			if (!Event.current.isKey)
			{
				return;
			}
			if (flag6 && Keyboard.EnterKeyPressed())
			{
				if (!flag)
				{
					AddEvent(newEventName);
				}
				else
				{
					RenameEvent(selectedEvent, newEventName);
				}
				Event.current.Use();
				GUIUtility.ExitGUI();
			}
			else if (Event.current.keyCode == KeyCode.Escape)
			{
				Reset();
			}
		}

		private string ValidateEventName(bool editingEvent)
		{
			if (editingEvent && selectedEvent.IsSystemEvent)
			{
				return null;
			}
			if (!editingEvent)
			{
				return FsmEditor.SelectedFsm.ValidateAddEvent(newEventName);
			}
			return ValidateRenameEvent(selectedEvent, newEventName);
		}

		public void SelectEvent(FsmEvent fsmEvent, bool syncSelection = true)
		{
			if (syncSelection)
			{
				GlobalEventsWindow.SyncSelection(fsmEvent);
			}
			selectedEvent = fsmEvent;
			savedSelection = ((fsmEvent != null) ? fsmEvent.Name : "");
			if (FsmEvent.IsNullOrEmpty(fsmEvent))
			{
				newEventName = "";
				return;
			}
			newEventName = ((!fsmEvent.IsSystemEvent) ? fsmEvent.Name : "");
			scrollView.AutoScroll();
			FsmEditor.Repaint(instant: true);
		}

		[Localizable(false)]
		private void AddEvent(string eventName)
		{
			if (eventName.Replace(" ", "") == "")
			{
				EditorApplication.Beep();
				EditorUtility.DisplayDialog(Strings.Label_Add_Event, Strings.Error_Invalid_Name, Strings.OK);
			}
			else
			{
				EditorCommands.AddEvent(eventName);
				Reset();
			}
		}

		private void RenameEvent(FsmEvent fsmEvent, string newName)
		{
			Fsm selectedFsm = FsmEditor.SelectedFsm;
			if (selectedFsm == null || fsmEvent == null)
			{
				return;
			}
			if (!FsmEditor.DisconnectCheck())
			{
				SelectEvent(fsmEvent);
				return;
			}
			bool flag = IsOutputEvent(selectedFsm, fsmEvent);
			if (flag)
			{
				selectedFsm.OutputEvents.RemoveAll((FsmEvent e) => e.Name == fsmEvent.Name);
			}
			if (fsmEvent.IsGlobal)
			{
				Dialogs.OkDialog("Global Events cannot be renamed!");
			}
			else
			{
				FsmEditor.RecordUndo(Strings.Command_Rename_Event);
				string name = fsmEvent.Name;
				selectedFsm.RenameEvent(fsmEvent.Name, newName);
				GlobalEventsWindow.UpdateView(name);
				GlobalEventsWindow.UpdateView(newName);
			}
			if (flag)
			{
				selectedFsm.OutputEvents.Add(fsmEvent);
			}
			selectedFsm.Events = ArrayUtility.Sort(selectedFsm.Events);
			Reset();
			SelectEvent(FsmEditor.SelectedFsm.FindEvent(newName));
		}

		public static bool IsOutputEvent(Fsm fsm, FsmEvent fsmEvent)
		{
			if (FsmEvent.IsNullOrEmpty(fsmEvent))
			{
				return false;
			}
			foreach (FsmEvent outputEvent in fsm.OutputEvents)
			{
				if (outputEvent != null && outputEvent.Name == fsmEvent.Name)
				{
					return true;
				}
			}
			return false;
		}

		public static void SanityCheckEventList(Fsm fsm)
		{
			if (!fsm.Initialized || FsmPrefabs.IsPrefabInstance(fsm))
			{
				return;
			}
			bool flag = false;
			List<FsmEvent> list = new List<FsmEvent>(fsm.Events);
			List<string> list2 = list.Select((FsmEvent x) => x.Name).ToList();
			FsmState[] states = fsm.States;
			FsmTransition[] transitions;
			for (int num = 0; num < states.Length; num++)
			{
				transitions = states[num].Transitions;
				foreach (FsmTransition fsmTransition in transitions)
				{
					if (!string.IsNullOrEmpty(fsmTransition.EventName) && !list2.Contains(fsmTransition.EventName))
					{
						list.Add(FsmEvent.GetFsmEvent(fsmTransition.EventName));
						list2.Add(fsmTransition.EventName);
					}
				}
			}
			transitions = fsm.GlobalTransitions;
			foreach (FsmTransition fsmTransition2 in transitions)
			{
				if (!string.IsNullOrEmpty(fsmTransition2.EventName) && !list2.Contains(fsmTransition2.EventName))
				{
					list.Add(FsmEvent.GetFsmEvent(fsmTransition2.EventName));
					list2.Add(fsmTransition2.EventName);
				}
			}
			fsm.Events = list.ToArray();
			List<FsmEvent> list3 = new List<FsmEvent>();
			FsmEvent[] events = fsm.Events;
			foreach (FsmEvent fsmEvent in events)
			{
				if (!FsmEvent.EventListContainsEvent(list3, fsmEvent.Name))
				{
					list3.Add(fsmEvent);
					continue;
				}
				flag = true;
				UnityEngine.Debug.LogError(string.Format(Strings.Error_Duplicate_Event_Found__, fsmEvent.Name));
				UnityEngine.Debug.LogError(FsmUtility.GetFullFsmLabel(fsm));
			}
			List<FsmEvent> list4 = new List<FsmEvent>();
			foreach (FsmEvent outputEvent in fsm.OutputEvents)
			{
				if (outputEvent != null)
				{
					if (fsm.HasEvent(outputEvent.Name))
					{
						list4.Add(outputEvent);
					}
					else
					{
						flag = true;
					}
				}
			}
			fsm.OutputEvents = list4;
			if (flag)
			{
				fsm.Events = list3.ToArray();
				FsmEditor.SetFsmDirty(fsm, errorCheck: false);
			}
		}

		public static string ValidateRenameEvent(FsmEvent fsmEvent, string newEventName)
		{
			if (fsmEvent == null || newEventName == null)
			{
				return Strings.Error_Invalid_Name;
			}
			if (fsmEvent.Name == newEventName)
			{
				return "";
			}
			if (newEventName.Replace(" ", "") == "")
			{
				return Strings.Error_Invalid_Name;
			}
			return "";
		}

		public void AfterUndo()
		{
			if (FsmEditor.SelectedFsm != null)
			{
				Reset();
				FsmEvent fsmEvent = FsmEditor.SelectedFsm.FindEvent(savedSelection);
				if (fsmEvent != null)
				{
					SelectEvent(fsmEvent);
				}
			}
		}
	}
}
