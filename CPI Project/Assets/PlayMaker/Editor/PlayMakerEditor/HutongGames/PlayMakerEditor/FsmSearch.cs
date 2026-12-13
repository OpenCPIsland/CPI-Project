#define ENABLE_PROFILER
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HutongGames.PlayMaker;
using UnityEngine.Profiling;

namespace HutongGames.PlayMakerEditor
{
	public class FsmSearch
	{
		public static Action OnUpdated;

		private static readonly Dictionary<Fsm, FsmSearch> fsmSearches = new Dictionary<Fsm, FsmSearch>();

		private static readonly Dictionary<Fsm, List<FsmInfo>> startsFSMs = new Dictionary<Fsm, List<FsmInfo>>();

		private static readonly Dictionary<NamedVariable, List<FsmInfo>> globalVariablesUsage = new Dictionary<NamedVariable, List<FsmInfo>>();

		private static readonly Dictionary<Type, List<FsmInfo>> actionUsageLookup = new Dictionary<Type, List<FsmInfo>>(1200);

		private static readonly Dictionary<Type, int> actionUsageCount = new Dictionary<Type, int>(1200);

		private static readonly Dictionary<FsmTemplate, List<FsmInfo>> templateAllUsage = new Dictionary<FsmTemplate, List<FsmInfo>>();

		private static FsmSearch lastFsmSearch;

		private static FsmInfo currentInfo;

		private readonly Fsm fsm;

		private readonly List<string> unusedEvents = new List<string>();

		private List<FsmVariable> fsmVariables = new List<FsmVariable>();

		private readonly Dictionary<FsmState, bool> stateSendsEvents = new Dictionary<FsmState, bool>();

		private readonly List<FsmInfo> eventsSent = new List<FsmInfo>();

		private readonly List<FsmVariable> unusedVariables = new List<FsmVariable>();

		private readonly Dictionary<string, List<FsmInfo>> eventUsage = new Dictionary<string, List<FsmInfo>>();

		private readonly Dictionary<string, List<FsmInfo>> eventSentBy = new Dictionary<string, List<FsmInfo>>();

		private readonly Dictionary<string, List<FsmInfo>> variableUsage = new Dictionary<string, List<FsmInfo>>();

		private readonly List<NamedVariable> globalVariablesUsed = new List<NamedVariable>();

		private readonly List<FsmTemplate> templatesUsed = new List<FsmTemplate>();

		private List<FsmInfo> startedBy;

		public static FsmSearch GetSearch(Fsm fsm, bool update = false)
		{
			if (lastFsmSearch != null && fsm == lastFsmSearch.fsm)
			{
				if (update)
				{
					lastFsmSearch.Update();
				}
				return lastFsmSearch;
			}
			fsmSearches.TryGetValue(fsm, out var value);
			if (value == null)
			{
				value = new FsmSearch(fsm);
				fsmSearches.Add(fsm, value);
				if (OnUpdated != null)
				{
					OnUpdated();
				}
			}
			else if (update)
			{
				value.Update();
				if (OnUpdated != null)
				{
					OnUpdated();
				}
			}
			lastFsmSearch = value;
			return value;
		}

		public static void Init()
		{
			Invalidate();
		}

		public static void Invalidate()
		{
			actionUsageLookup.Clear();
			actionUsageCount.Clear();
			globalVariablesUsage.Clear();
			templateAllUsage.Clear();
			fsmSearches.Clear();
		}

		public static bool UpdateAllIfNeeded()
		{
			if (fsmSearches.Count == 0)
			{
				UpdateAll();
				return true;
			}
			return false;
		}

		public static bool RefreshAll()
		{
			if (FsmEditorSettings.DebugPerformance)
			{
				UnityEngine.Debug.Log("PlayMaker: FsmSearch.RefreshAll()\nTurn this logging off in Preferences > Experimental > DebugPerformance.");
			}
			if (fsmSearches.Count == 0)
			{
				UpdateAll();
				return true;
			}
			bool flag = false;
			foreach (Fsm item in new List<Fsm>(fsmSearches.Keys))
			{
				if (!FsmEditor.FsmList.Contains(item))
				{
					flag = true;
					Remove(item);
				}
			}
			foreach (Fsm fsm in FsmEditor.FsmList)
			{
				if (!fsmSearches.TryGetValue(fsm, out var value))
				{
					value = new FsmSearch(fsm);
					fsmSearches.Add(fsm, value);
					flag = true;
				}
			}
			if (flag && OnUpdated != null)
			{
				OnUpdated();
			}
			return flag;
		}

		public static void UpdateAll()
		{
			if (FsmEditorSettings.DebugPerformance)
			{
				UnityEngine.Debug.Log("PlayMaker: FsmSearch.UpdateAll()\nTurn this logging off in Preferences > Experimental > DebugPerformance.");
			}
			fsmSearches.Clear();
			startsFSMs.Clear();
			actionUsageLookup.Clear();
			actionUsageCount.Clear();
			templateAllUsage.Clear();
			globalVariablesUsage.Clear();
			foreach (Fsm fsm in FsmEditor.FsmList)
			{
				Update(fsm);
			}
			UpdateActionUsageCount();
			if (OnUpdated != null)
			{
				OnUpdated();
			}
		}

		public static void UpdateActionUsageCount()
		{
			if (actionUsageLookup == null)
			{
				return;
			}
			foreach (Type key in actionUsageLookup.Keys)
			{
				actionUsageCount[key] = actionUsageLookup[key].Count;
			}
		}

		public static void Update(Fsm fsm)
		{
			if (fsm != null && !(fsm.OwnerObject == null))
			{
				GetSearch(fsm, update: true);
			}
		}

		public static void Remove(Fsm fsm)
		{
			if (fsm != null)
			{
				if (fsmSearches.TryGetValue(fsm, out var value))
				{
					value.Reset();
					fsmSearches.Remove(fsm);
				}
				if (lastFsmSearch != null && lastFsmSearch.fsm == fsm)
				{
					lastFsmSearch = null;
				}
			}
		}

		public static void Invalidate(Fsm fsm)
		{
			Remove(fsm);
		}

		public static bool IsValid(Fsm fsm)
		{
			return fsmSearches.ContainsKey(fsm);
		}

		public static List<FsmInfo> GetEventUsageList(Fsm fsm, string eventName)
		{
			return GetSearch(fsm).GetEventUsageList(eventName);
		}

		public static int GetEventUseCount(Fsm fsm, string eventName)
		{
			FsmSearch search = GetSearch(fsm);
			int eventUseCount = search.GetEventUseCount(eventName);
			int sentByCount = search.GetSentByCount(eventName);
			return eventUseCount + sentByCount;
		}

		public static List<string> GetUnusedEvents(Fsm fsm)
		{
			return GetSearch(fsm).GetUnusedEvents();
		}

		public static List<FsmInfo> FindEventsSentByStates(Fsm fsm, IEnumerable<FsmState> states)
		{
			return GetSearch(fsm).FindEventsSentByStates(states);
		}

		public static List<FsmInfo> GetVariableUsageList(Fsm fsm, NamedVariable variable)
		{
			if (fsm == null || variable == null)
			{
				return new List<FsmInfo>();
			}
			return GetSearch(fsm).GetVariableUsageList(variable.Name);
		}

		public static List<FsmInfo> GetGlobalVariablesUsageList(NamedVariable variable)
		{
			globalVariablesUsage.TryGetValue(variable, out var value);
			if (value == null)
			{
				value = new List<FsmInfo>();
				globalVariablesUsage.Add(variable, value);
			}
			return value;
		}

		public static int GetGlobalVariablesUsageCount(string variableName)
		{
			NamedVariable namedVariable = FsmVariables.GlobalVariables.FindVariable(variableName);
			if (namedVariable == null)
			{
				return 0;
			}
			return GetGlobalVariablesUsageCount(namedVariable);
		}

		public static int GetGlobalVariablesUsageCount(NamedVariable variable)
		{
			globalVariablesUsage.TryGetValue(variable, out var value);
			return value?.Count ?? 0;
		}

		public static List<NamedVariable> GetGlobalVariablesUsed(Fsm fsm)
		{
			if (fsm == null)
			{
				return new List<NamedVariable>();
			}
			return GetSearch(fsm).globalVariablesUsed;
		}

		public static int GetGlobalVariablesUsedCount(Fsm fsm)
		{
			if (fsm == null)
			{
				return 0;
			}
			return GetSearch(fsm).globalVariablesUsed.Count;
		}

		public static bool FsmUsesGlobalVariables(Fsm fsm)
		{
			if (fsm == null)
			{
				return false;
			}
			return GetGlobalVariablesUsedCount(fsm) > 0;
		}

		public static int GetVariableUseCount(Fsm fsm, NamedVariable variable)
		{
			if (fsm == null || variable == null)
			{
				return 0;
			}
			return GetSearch(fsm).GetVariableUseCount(variable.Name);
		}

		public static int GetVariableUseCount(Fsm fsm, string variableName)
		{
			if (fsm == null || string.IsNullOrEmpty(variableName))
			{
				return 0;
			}
			return GetSearch(fsm).GetVariableUseCount(variableName);
		}

		public static int GetUsedCount(Owner owner, NamedVariable variable)
		{
			if (owner == null || variable == null)
			{
				return 0;
			}
			return GetUsedCount(owner, variable.Name);
		}

		public static int GetUsedCount(Owner owner, string variableName)
		{
			if (owner.Fsm != null)
			{
				return GetVariableUseCount(owner.Fsm, variableName);
			}
			if (owner.PlayMakerGlobals != null)
			{
				return GetGlobalVariablesUsageCount(variableName);
			}
			return -1;
		}

		public static List<FsmVariable> GetUnusedVariables(Fsm fsm)
		{
			Update(fsm);
			return GetSearch(fsm).GetUnusedVariables();
		}

		public static List<string> FindVariablesUsedByStates(Fsm fsm, IEnumerable<FsmState> states)
		{
			if (fsm == null)
			{
				return new List<string>();
			}
			return GetSearch(fsm).FindVariablesUsedByStates(states);
		}

		public static List<string> FindVariablesUsedByActions(Fsm fsm, IEnumerable<FsmStateAction> actions)
		{
			if (fsm == null)
			{
				return new List<string>();
			}
			return GetSearch(fsm).FindVariablesUsedByActions(actions);
		}

		public static List<FsmInfo> GetTemplateAllUsageList(FsmTemplate template)
		{
			if (!templateAllUsage.TryGetValue(template, out var value))
			{
				value = new List<FsmInfo>();
				templateAllUsage.Add(template, value);
			}
			return value;
		}

		public static List<FsmInfo> GetTemplateUsageList(Fsm fsm, FsmTemplate template)
		{
			return GetSearch(fsm).GetTemplateUsageList(template);
		}

		public static List<FsmInfo> GetUsage(Type actionType)
		{
			actionUsageLookup.TryGetValue(actionType, out var value);
			return value;
		}

		public static int GetUsageCount(Type actionType)
		{
			actionUsageCount.TryGetValue(actionType, out var value);
			return value;
		}

		public FsmSearch(Fsm fsm)
		{
			this.fsm = fsm;
			Update();
		}

		public void Update()
		{
			DoSearch();
		}

		public bool DoesStateSendEvents(FsmState state)
		{
			stateSendsEvents.TryGetValue(state, out var value);
			return value;
		}

		public List<FsmInfo> GetEventUsageList(string eventName)
		{
			if (!eventUsage.TryGetValue(eventName, out var value))
			{
				value = new List<FsmInfo>();
				eventUsage.Add(eventName, value);
			}
			return value;
		}

		public List<FsmInfo> GetEventSentByList(FsmEvent fsmEvent)
		{
			if (fsmEvent == null)
			{
				return new List<FsmInfo>();
			}
			return GetEventSentByList(fsmEvent.Name);
		}

		public List<FsmInfo> GetEventSentByList(string eventName)
		{
			if (string.IsNullOrEmpty(eventName))
			{
				return new List<FsmInfo>();
			}
			eventSentBy.TryGetValue(eventName, out var value);
			if (value == null)
			{
				value = new List<FsmInfo>();
				eventSentBy.Add(eventName, value);
			}
			return value;
		}

		public int GetSentByCount(string eventName)
		{
			return Enumerable.Count(eventsSent, (FsmInfo eventSent) => eventSent.eventName == eventName);
		}

		public int GetEventUseCount(string eventName)
		{
			return GetEventUsageList(eventName).Count;
		}

		public List<string> GetUnusedEvents()
		{
			return unusedEvents;
		}

		public List<FsmInfo> FindEventsSentByStates(IEnumerable<FsmState> states)
		{
			List<FsmInfo> list = new List<FsmInfo>();
			foreach (FsmState state in states)
			{
				list.AddRange(FindEventsSentByState(state));
			}
			return list;
		}

		public List<FsmInfo> FindEventsSentByState(FsmState state)
		{
			List<FsmInfo> list = new List<FsmInfo>();
			foreach (FsmInfo item in eventsSent)
			{
				if (item.state == state)
				{
					list.Add(item);
				}
			}
			return list;
		}

		public void UpdateVariableList()
		{
			fsmVariables = ((currentInfo.fsm != null) ? FsmVariable.GetFsmVariableList(currentInfo.fsm.OwnerObject) : new List<FsmVariable>());
		}

		public List<FsmInfo> GetVariableUsageList(NamedVariable variable)
		{
			if (variable == null)
			{
				return new List<FsmInfo>();
			}
			return GetVariableUsageList(variable.Name);
		}

		public List<FsmInfo> GetVariableUsageList(string variableName)
		{
			variableUsage.TryGetValue(variableName, out var value);
			if (value == null)
			{
				value = new List<FsmInfo>();
				variableUsage.Add(variableName, value);
			}
			return value;
		}

		public int GetVariableUseCount(string variableName)
		{
			return GetVariableUsageList(variableName).Count;
		}

		public List<FsmVariable> GetUnusedVariables()
		{
			return unusedVariables;
		}

		public List<string> FindVariablesUsedByStates(IEnumerable<FsmState> states)
		{
			UpdateVariableList();
			Update();
			List<string> list = new List<string>();
			foreach (FsmState state in states)
			{
				foreach (string item in FindVariablesUsedByState(state))
				{
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
			return list;
		}

		public List<string> FindVariablesUsedByState(FsmState state)
		{
			List<string> list = new List<string>();
			foreach (FsmVariable fsmVariable in fsmVariables)
			{
				if (StateUsesVariable(state, fsmVariable.NamedVar.Name) && !list.Contains(fsmVariable.NamedVar.Name))
				{
					list.Add(fsmVariable.NamedVar.Name);
				}
			}
			return list;
		}

		public bool StateUsesVariable(FsmState state, NamedVariable variable)
		{
			if (state == null || variable == null)
			{
				return false;
			}
			return StateUsesVariable(state, variable.Name);
		}

		public bool StateUsesVariable(FsmState state, string variableName)
		{
			if (state == null || string.IsNullOrEmpty(variableName))
			{
				return false;
			}
			foreach (FsmInfo variableUsage in GetVariableUsageList(variableName))
			{
				if (variableUsage.stateName == state.Name)
				{
					return true;
				}
			}
			return false;
		}

		public List<string> FindVariablesUsedByActions(IEnumerable<FsmStateAction> actions)
		{
			UpdateVariableList();
			Update();
			List<string> list = new List<string>();
			foreach (FsmStateAction action in actions)
			{
				foreach (string item in FindVariablesUsedByAction(action))
				{
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
			return list;
		}

		public List<string> FindVariablesUsedByAction(FsmStateAction action)
		{
			List<string> list = new List<string>();
			foreach (FsmVariable fsmVariable in fsmVariables)
			{
				if (ActionUsesVariable(action, fsmVariable.NamedVar.Name) && !list.Contains(fsmVariable.NamedVar.Name))
				{
					list.Add(fsmVariable.NamedVar.Name);
				}
			}
			return list;
		}

		public bool ActionUsesVariable(FsmStateAction action, NamedVariable variable)
		{
			if (action == null || variable == null)
			{
				return false;
			}
			return ActionUsesVariable(action, variable.Name);
		}

		public bool ActionUsesVariable(FsmStateAction action, string variableName)
		{
			if (action == null || string.IsNullOrEmpty(variableName))
			{
				return false;
			}
			foreach (FsmInfo variableUsage in GetVariableUsageList(variableName))
			{
				if (variableUsage.action == action)
				{
					return true;
				}
			}
			return false;
		}

		public List<FsmTemplate> GetUsedTemplates()
		{
			return templatesUsed;
		}

		public List<FsmInfo> GetTemplateUsageList(FsmTemplate template)
		{
			List<FsmInfo> list = new List<FsmInfo>();
			foreach (FsmInfo templateAllUsage in GetTemplateAllUsageList(template))
			{
				if (templateAllUsage.fsm == fsm)
				{
					list.Add(templateAllUsage);
				}
			}
			return list;
		}

		public List<FsmInfo> GetStartsFSMsList()
		{
			startsFSMs.TryGetValue(fsm, out var value);
			return value;
		}

		public List<FsmInfo> GetStartedByList()
		{
			if (startedBy == null)
			{
				startedBy = new List<FsmInfo>();
				foreach (List<FsmInfo> value in startsFSMs.Values)
				{
					foreach (FsmInfo item in value)
					{
						PlayMakerFSM playMakerFSM = item.targetObject as PlayMakerFSM;
						if (playMakerFSM != null && playMakerFSM.Fsm == fsm)
						{
							startedBy.Add(new FsmInfo(item));
						}
					}
				}
			}
			return startedBy;
		}

		private void Reset()
		{
			foreach (KeyValuePair<Type, List<FsmInfo>> item in actionUsageLookup)
			{
				item.Value.RemoveAll((FsmInfo x) => x.fsm == fsm);
			}
			foreach (NamedVariable item2 in new List<NamedVariable>(globalVariablesUsage.Keys))
			{
				List<FsmInfo> globalVariablesUsageList = GetGlobalVariablesUsageList(item2);
				List<FsmInfo> list = new List<FsmInfo>(globalVariablesUsageList);
				foreach (FsmInfo item3 in globalVariablesUsageList)
				{
					if (item3.fsm == fsm)
					{
						list.Remove(item3);
					}
				}
				globalVariablesUsage[item2] = list;
			}
			foreach (FsmTemplate item4 in new List<FsmTemplate>(templateAllUsage.Keys))
			{
				List<FsmInfo> templateAllUsageList = GetTemplateAllUsageList(item4);
				List<FsmInfo> list2 = new List<FsmInfo>(templateAllUsageList);
				foreach (FsmInfo item5 in templateAllUsageList)
				{
					if (item5.fsm == fsm)
					{
						list2.Remove(item5);
					}
				}
				templateAllUsage[item4] = list2;
			}
			startsFSMs.Remove(fsm);
			stateSendsEvents.Clear();
			eventsSent.Clear();
			eventSentBy.Clear();
			eventUsage.Clear();
			variableUsage.Clear();
			globalVariablesUsed.Clear();
			templatesUsed.Clear();
			startedBy = null;
		}

		private void DoSearch()
		{
			Reset();
			currentInfo = new FsmInfo
			{
				fsm = fsm
			};
			if (fsm.Template != null)
			{
				AddTemplateUsage(fsm.Template);
				fsm.Template.fsm.Variables.Reinitialize();
			}
			UpdateVariableList();
			FindEventsInGlobalTransitions();
			for (int i = 0; i < fsm.States.Length; i++)
			{
				FsmState fsmState = fsm.States[i];
				fsmState.Fsm = fsm;
				stateSendsEvents[fsmState] = false;
				FindEventUsage(fsmState);
				for (int j = 0; j < fsmState.Actions.Length; j++)
				{
					SearchAction(fsmState, fsmState.Actions[j]);
				}
			}
			UpdateUnusedEvents();
			UpdateUnusedVariables();
			UpdateActionUsageCount();
		}

		private void SearchAction(FsmState state, FsmStateAction action)
		{
			currentInfo = new FsmInfo
			{
				fsm = fsm,
				state = state,
				action = action
			};
			Type type = action.GetType();
			if (actionUsageLookup.TryGetValue(type, out var value))
			{
				value.Add(new FsmInfo(currentInfo));
			}
			else
			{
				actionUsageLookup[type] = new List<FsmInfo>
				{
					new FsmInfo(currentInfo)
				};
			}
			FindEventsSentBy(action);
			FindVariableUsage(action);
		}

		private void AddStartsFsm(FsmTemplateControl fsmTemplateControl)
		{
			FsmInfo item = new FsmInfo(currentInfo)
			{
				targetObject = fsmTemplateControl.fsmComponent
			};
			if (startsFSMs.TryGetValue(currentInfo.fsm, out var value))
			{
				value.Add(item);
				return;
			}
			startsFSMs[currentInfo.fsm] = new List<FsmInfo> { item };
		}

		private void FindEventsInGlobalTransitions()
		{
			if (fsm == null)
			{
				return;
			}
			Profiler.BeginSample("FsmSearch.FindEventsInGlobalTransitions");
			FsmTransition[] globalTransitions = fsm.GlobalTransitions;
			foreach (FsmTransition fsmTransition in globalTransitions)
			{
				if (fsmTransition.EventName != string.Empty)
				{
					GetEventUsageList(fsmTransition.EventName).Add(new FsmInfo
					{
						fsm = fsm,
						state = fsm.GetState(fsmTransition.ToState),
						transition = fsmTransition
					});
				}
			}
			Profiler.EndSample();
		}

		private void FindEventsSentBy(object obj, int currentDepth = 0)
		{
			if (obj == null || currentDepth >= 7)
			{
				return;
			}
			if (obj is FsmStateAction fsmStateAction)
			{
				if (!fsmStateAction.Enabled)
				{
					return;
				}
				currentInfo.action = fsmStateAction;
				currentInfo.actionIndex = Actions.GetActionIndex(currentInfo.state, fsmStateAction);
				currentInfo.fieldInArray = null;
			}
			if (obj is FsmEventTarget eventTarget)
			{
				currentInfo.eventTarget = eventTarget;
				return;
			}
			if (obj is FsmEvent fsmEvent)
			{
				AddEventSentBy(fsmEvent);
				return;
			}
			if (obj.GetType().IsArray)
			{
				Array array = (Array)obj;
				if (array.Rank == 1)
				{
					currentInfo.fieldInArray = array;
					for (int i = 0; i < array.Length; i++)
					{
						currentInfo.arrayIndex = i;
						FindEventsSentBy(array.GetValue(i), currentDepth);
					}
				}
				return;
			}
			foreach (FieldInfo serializedField in TypeHelpers.GetSerializedFields(obj.GetType()))
			{
				if (!CustomAttributeHelpers.HasAttribute<EventNotSentAttribute>(serializedField))
				{
					currentInfo.fieldInObject = obj;
					currentInfo.fieldInArray = null;
					currentInfo.field = serializedField;
					FindEventsSentBy(serializedField.GetValue(obj), currentDepth + 1);
				}
			}
		}

		private void AddEventSentBy(FsmEvent fsmEvent)
		{
			if (fsmEvent != null)
			{
				currentInfo.eventName = fsmEvent.Name;
				GetEventSentByList(fsmEvent).Add(new FsmInfo(currentInfo));
				eventsSent.Add(new FsmInfo(currentInfo));
				stateSendsEvents[currentInfo.state] = true;
			}
		}

		private void FindEventUsage(FsmState state)
		{
			if (state == null)
			{
				return;
			}
			Profiler.BeginSample("FsmSearch.FindEventUsage");
			FsmTransition[] transitions = state.Transitions;
			foreach (FsmTransition fsmTransition in transitions)
			{
				if (fsmTransition.EventName != string.Empty)
				{
					GetEventUsageList(fsmTransition.EventName).Add(new FsmInfo
					{
						fsm = fsm,
						state = state,
						transition = fsmTransition
					});
				}
			}
			Profiler.EndSample();
		}

		private void UpdateUnusedEvents()
		{
			unusedEvents.Clear();
			FsmEvent[] events = fsm.Events;
			foreach (FsmEvent fsmEvent in events)
			{
				if (GetEventUseCount(fsmEvent.Name) == 0)
				{
					unusedEvents.Add(fsmEvent.Name);
				}
			}
		}

		private void FindVariableUsage(object obj, int currentDepth = 0)
		{
			if (obj == null || currentDepth >= 7)
			{
				return;
			}
			if (obj is NamedVariable { UsesVariable: not false } namedVariable)
			{
				AddVariableUsage((namedVariable.CastVariable != null) ? namedVariable.CastVariable.Name : namedVariable.Name);
				return;
			}
			if (obj is FsmVar fsmVar && !string.IsNullOrEmpty(fsmVar.variableName))
			{
				AddVariableUsage(fsmVar.variableName);
				return;
			}
			if (obj is FsmTemplateControl fsmTemplateControl)
			{
				AddTemplateUsage(fsmTemplateControl.fsmTemplate);
				if (fsmTemplateControl.fsmComponent != null)
				{
					AddStartsFsm(fsmTemplateControl);
				}
			}
			if (obj.GetType().IsArray)
			{
				Array array = (Array)obj;
				if (array.Rank == 1)
				{
					for (int i = 0; i < array.Length; i++)
					{
						FindVariableUsage(array.GetValue(i), currentDepth);
					}
				}
				return;
			}
			foreach (FieldInfo serializedField in TypeHelpers.GetSerializedFields(obj.GetType()))
			{
				currentInfo.fieldInObject = obj;
				currentInfo.field = serializedField;
				object value = serializedField.GetValue(obj);
				FindVariableUsage(value, currentDepth + 1);
			}
		}

		private void AddTemplateUsage(FsmTemplate template)
		{
			if (!(template == null))
			{
				Profiler.BeginSample("FsmSearch.AddTemplateUsage");
				GetTemplateAllUsageList(template).Add(new FsmInfo(currentInfo));
				if (!templatesUsed.Contains(template))
				{
					templatesUsed.Add(template);
				}
				Profiler.EndSample();
			}
		}

		private void AddVariableUsage(string variableName)
		{
			if (string.IsNullOrEmpty(variableName))
			{
				return;
			}
			if (!IsLocalVariable(variableName))
			{
				NamedVariable namedVariable = FsmVariables.GlobalVariables.FindVariable(variableName);
				if (namedVariable != null)
				{
					GetGlobalVariablesUsageList(namedVariable).Add(new FsmInfo(currentInfo));
					if (!globalVariablesUsed.Contains(namedVariable))
					{
						globalVariablesUsed.Add(namedVariable);
					}
				}
			}
			else
			{
				GetVariableUsageList(variableName).Add(new FsmInfo(currentInfo));
			}
		}

		private bool IsLocalVariable(string variableName)
		{
			return currentInfo.fsm.Variables.FindVariable(variableName) != null;
		}

		private void UpdateUnusedVariables()
		{
			unusedVariables.Clear();
			foreach (FsmVariable fsmVariable in fsmVariables)
			{
				if (GetVariableUseCount(fsmVariable.NamedVar.Name) == 0)
				{
					unusedVariables.Add(fsmVariable);
				}
			}
		}
	}
}
