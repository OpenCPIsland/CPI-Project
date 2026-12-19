using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public static class EditFsm
	{
		public static void UseTemplate(this PlayMakerFSM fsmComponent, FsmTemplate template)
		{
			fsmComponent.SetFsmTemplate(template);
			fsmComponent.OptimizeTemplateControls();
		}

		public static void OptimizeTemplateControls(this PlayMakerFSM fsmComponent)
		{
		}

		public static bool IsPrefab(this Fsm fsm)
		{
			return FsmPrefabs.IsPrefabOrPreview(fsm.OwnerObject);
		}

		public static void Reload(this Fsm fsm)
		{
			if (fsm != null)
			{
				fsm.Reinitialize();
				fsm.InitEditorData();
			}
		}

		public static void InitEditorData(this Fsm fsm)
		{
			FsmState[] states = fsm.States;
			foreach (FsmState fsmState in states)
			{
				fsmState.ActionData.InitEditorData(fsmState);
			}
		}

		public static void Rename(this Fsm fsm, string newName)
		{
			if (fsm != null && !(fsm.Name == newName))
			{
				UndoUtility.RecordObject(fsm.OwnerObject, "Edit FSM Name");
				fsm.Name = newName;
				FsmEditor.UpdateEditors(fsm);
				FsmEditor.OnChanged(fsm);
			}
		}

		public static string GetLabelWithPath(this Fsm fsm)
		{
			if (fsm == null)
			{
				return "None (FSM)";
			}
			if (fsm.UsedInTemplate != null)
			{
				return "Template: " + fsm.UsedInTemplate.name;
			}
			if (fsm.Owner == null)
			{
				return "FSM Missing Owner";
			}
			return fsm.OwnerName + " : " + Labels.GetFsmLabel(fsm);
		}

		public static string[] GetStateNames(this Fsm fsm)
		{
			return fsm.States.Select((FsmState x) => x.Name).ToArray();
		}

		public static FsmState AddState(this Fsm fsm)
		{
			return fsm.AddState(Vector2.zero);
		}

		public static FsmState AddState(this Fsm fsm, string stateName)
		{
			return fsm.AddState(Vector2.zero, stateName);
		}

		public static FsmState AddState(this Fsm fsm, Vector2 position, string newStateName = "")
		{
			newStateName = ((newStateName == "") ? fsm.GetUniqueStateName(FsmEditorSettings.NewStateName) : fsm.VerifyNewStateName(newStateName));
			FsmState fsmState = new FsmState(fsm)
			{
				Name = newStateName
			};
			fsmState.Position = new Rect(fsmState.Position)
			{
				x = position.x,
				y = position.y
			};
			fsm.States = ArrayUtility.Add(fsm.States, fsmState);
			if (fsm.States.Length == 1)
			{
				fsm.SetStartState(newStateName);
			}
			return fsmState;
		}

		public static void RenameState(this Fsm fsm, FsmState state, string newName)
		{
			FsmState[] states = fsm.States;
			FsmTransition[] transitions;
			for (int i = 0; i < states.Length; i++)
			{
				transitions = states[i].Transitions;
				foreach (FsmTransition fsmTransition in transitions)
				{
					if (fsmTransition.ToState == state.Name)
					{
						fsmTransition.ToState = newName;
					}
				}
			}
			transitions = fsm.GlobalTransitions;
			foreach (FsmTransition fsmTransition2 in transitions)
			{
				if (fsmTransition2.ToState == state.Name)
				{
					fsmTransition2.ToState = newName;
				}
			}
			if (fsm.StartState == state.Name)
			{
				fsm.StartState = newName;
			}
			state.Name = newName;
		}

		public static void DeleteStates(this Fsm fsm, List<FsmState> states, bool dialog = true)
		{
			foreach (FsmState state in states)
			{
				fsm.DeleteState(state);
			}
			if (!(fsm.StartState == ""))
			{
				return;
			}
			if (fsm.States.Length == 0)
			{
				fsm.StartState = fsm.AddState(new Vector2(100f, 100f)).Name;
				if (dialog)
				{
					Dialogs.OkDialog("Start State was deleted!\n\nNew Start State created:\n" + fsm.StartState);
				}
			}
			else
			{
				fsm.StartState = fsm.States[0].Name;
				if (dialog)
				{
					Dialogs.OkDialog("Start State was deleted!\n\nNew Start State:\n" + fsm.StartState);
				}
			}
		}

		public static void DeleteState(this Fsm fsm, FsmState state)
		{
			if (state == null)
			{
				return;
			}
			FsmState[] states = fsm.States;
			FsmTransition[] transitions;
			for (int i = 0; i < states.Length; i++)
			{
				transitions = states[i].Transitions;
				foreach (FsmTransition fsmTransition in transitions)
				{
					if (fsmTransition.ToState == state.Name)
					{
						fsmTransition.ToState = "";
						fsmTransition.ToFsmState = null;
					}
				}
			}
			transitions = fsm.GlobalTransitions;
			foreach (FsmTransition fsmTransition2 in transitions)
			{
				if (fsmTransition2.ToState == state.Name)
				{
					fsm.DeleteGlobalTransition(fsmTransition2);
				}
			}
			if (fsm.StartState == state.Name)
			{
				fsm.StartState = "";
			}
			transitions = state.Transitions;
			foreach (FsmTransition transition in transitions)
			{
				state.DeleteTransition(transition);
			}
			fsm.States = ArrayUtility.Remove(fsm.States, state);
		}

		public static void AddStates(this Fsm fsm, IEnumerable<FsmState> states)
		{
			List<FsmState> list = new List<FsmState>(fsm.States);
			list.AddRange(states);
			fsm.States = list.ToArray();
		}

		public static void UpdateStateSizes(this Fsm fsm)
		{
			FsmState[] states = fsm.States;
			foreach (FsmState state in states)
			{
				FsmEditor.GraphView.UpdateStateSize(state);
			}
		}

		public static bool HasStartState(this Fsm fsm)
		{
			if (string.IsNullOrEmpty(fsm.StartState))
			{
				return false;
			}
			return fsm.States.First((FsmState state) => state.Name == fsm.StartState) != null;
		}

		public static bool HasState(this Fsm fsm, string stateName)
		{
			return fsm.States.First((FsmState state) => state.Name == stateName) != null;
		}

		public static void CheckStartState(this Fsm fsm, bool confirmFix = false)
		{
			if (!fsm.HasStartState() && (!confirmFix || EditorUtility.DisplayDialog(Strings.Command_Set_Start_State, Strings.Dialog_Template_Missing_Start_State, Strings.OK)))
			{
				fsm.StartState = fsm.States[0].Name;
			}
		}

		public static void SetStartState(this Fsm fsm, string stateName)
		{
			if (string.IsNullOrEmpty(stateName))
			{
				Debug.LogError("StartState name cannot be empty!");
			}
			else
			{
				fsm.StartState = stateName;
			}
		}

		public static FsmState GetStartState(this Fsm fsm)
		{
			return fsm.GetState(fsm.StartState);
		}

		public static void SetStatesColorIndex(this Fsm fsm, IEnumerable<FsmState> states, int colorIndex)
		{
			foreach (FsmState state in states)
			{
				state.SetColorIndex(colorIndex);
			}
		}

		public static string VerifyNewStateName(this Fsm fsm, string desiredName)
		{
			if (!fsm.HasState(desiredName))
			{
				return desiredName;
			}
			return fsm.GetUniqueStateName(desiredName);
		}

		public static string GetUniqueStateName(this Fsm fsm, string desiredName)
		{
			int num = 1;
			string text = desiredName + " " + num.ToString(CultureInfo.InvariantCulture);
			while (fsm.HasState(text))
			{
				text = desiredName + " " + (num++).ToString(CultureInfo.InvariantCulture);
			}
			return text;
		}

		public static string ValidateNewStateName(this Fsm fsm, FsmState state, string newName)
		{
			if (string.IsNullOrEmpty(newName))
			{
				return Strings.Error_Name_is_empty;
			}
			FsmState[] states = fsm.States;
			foreach (FsmState fsmState in states)
			{
				if (fsmState != state && fsmState.Name == newName)
				{
					return Strings.Error_Name_already_used_in_this_FSM;
				}
			}
			if (newName.Length > 100)
			{
				return Strings.Error_Name_is_too_long;
			}
			if (!newName.Contains("\\"))
			{
				return "";
			}
			return Strings.Error_Name_contains_illegal_character;
		}

		public static FsmTransition FindTransitionToStateFromActiveState(this Fsm fsm, FsmState toState)
		{
			if (toState == null)
			{
				return null;
			}
			FsmTransition[] globalTransitions = fsm.GlobalTransitions;
			foreach (FsmTransition fsmTransition in globalTransitions)
			{
				if (fsmTransition.ToState == toState.Name)
				{
					return fsmTransition;
				}
			}
			if (fsm.ActiveState == null)
			{
				return null;
			}
			globalTransitions = fsm.ActiveState.Transitions;
			foreach (FsmTransition fsmTransition2 in globalTransitions)
			{
				if (fsmTransition2.ToState == toState.Name)
				{
					return fsmTransition2;
				}
			}
			return null;
		}

		public static FsmTransition AddGlobalTransitionToState(this Fsm fsm, FsmState toState, FsmEvent fsmEvent)
		{
			FsmTransition fsmTransition = new FsmTransition
			{
				ToState = toState.Name,
				FsmEvent = fsmEvent
			};
			fsm.GlobalTransitions = ArrayUtility.Add(fsm.GlobalTransitions, fsmTransition);
			return fsmTransition;
		}

		public static void AddGlobalTransitions(this Fsm fsm, IEnumerable<FsmTransition> globalTransitions)
		{
			List<FsmTransition> list = new List<FsmTransition>(fsm.GlobalTransitions);
			list.AddRange(globalTransitions);
			fsm.GlobalTransitions = list.ToArray();
		}

		public static List<FsmTransition> GetGlobalTransitionsToState(this Fsm fsm, FsmState state)
		{
			List<FsmTransition> list = new List<FsmTransition>();
			FsmTransition[] globalTransitions = fsm.GlobalTransitions;
			foreach (FsmTransition fsmTransition in globalTransitions)
			{
				if (fsmTransition.ToState == state.Name)
				{
					list.Add(fsmTransition);
				}
			}
			return list;
		}

		public static bool IsGlobalTransitionToState(this Fsm fsm, FsmState state)
		{
			FsmTransition[] globalTransitions = fsm.GlobalTransitions;
			for (int i = 0; i < globalTransitions.Length; i++)
			{
				if (globalTransitions[i].ToState == state.Name)
				{
					return true;
				}
			}
			return false;
		}

		public static void DeleteGlobalTransition(this Fsm fsm, FsmTransition transition)
		{
			fsm.GlobalTransitions = ArrayUtility.Remove(fsm.GlobalTransitions, transition);
		}

		public static void SetTransitionTargetState(this Fsm fsm, FsmTransition transition, string toState)
		{
			transition.ToState = toState;
			transition.ToFsmState = fsm.GetState(toState);
		}

		public static FsmState GetTransitionTargetState(this Fsm fsm, FsmTransition transition)
		{
			if (transition == null)
			{
				return null;
			}
			FsmTransition[] globalTransitions = fsm.GlobalTransitions;
			foreach (FsmTransition fsmTransition in globalTransitions)
			{
				if (fsmTransition == transition)
				{
					return fsm.GetState(fsmTransition.ToState);
				}
			}
			FsmState[] states = fsm.States;
			foreach (FsmState fsmState in states)
			{
				globalTransitions = fsmState.Transitions;
				for (int j = 0; j < globalTransitions.Length; j++)
				{
					if (globalTransitions[j] == transition)
					{
						return fsmState;
					}
				}
			}
			return null;
		}

		public static bool HasVariable(this Fsm fsm, string name)
		{
			if (fsm == null || string.IsNullOrEmpty(name))
			{
				return false;
			}
			return fsm.Variables.Contains(name);
		}

		public static NamedVariable AddVariable(this Fsm fsm, VariableType type, string name, Type objectType = null, VariableType typeConstraint = VariableType.Float)
		{
			if (fsm.HasVariable(name))
			{
				Debug.LogWarning("Trying to add variable with name that already exists: " + name);
				return null;
			}
			string[] outputVariableNames = fsm.GetOutputVariableNames();
			fsm.Variables.AddVariable(type, name, objectType, typeConstraint);
			fsm.SetOutputVariables(outputVariableNames);
			return fsm.Variables.FindVariable(name);
		}

		public static NamedVariable AddVariable(this Fsm fsm, NamedVariable variable)
		{
			if (fsm.HasVariable(variable.Name))
			{
				Debug.LogWarning("Trying to add variable with name that already exists: " + variable.Name);
				return null;
			}
			string[] outputVariables = (from x in fsm.GetOutputVariables()
				select x.Name).ToArray();
			fsm.Variables.AddVariable(variable);
			fsm.SetOutputVariables(outputVariables);
			return variable;
		}

		public static void SetVariableIsOutput(this Fsm fsm, NamedVariable variable, bool isOutput)
		{
			if (fsm == null || variable == null)
			{
				return;
			}
			List<string> list = (from x in fsm.GetOutputVariables()
				where x != null
				select x.Name).ToList();
			if (isOutput)
			{
				if (!list.Contains(variable.Name))
				{
					list.Add(variable.Name);
				}
			}
			else
			{
				list.RemoveAll((string x) => x == variable.Name);
			}
			fsm.SetOutputVariables(list.ToArray());
		}

		public static bool GetVariableIsOutput(this Fsm fsm, NamedVariable variable)
		{
			if (variable == null)
			{
				return false;
			}
			return new List<NamedVariable>(fsm.GetOutputVariables()).Contains(variable);
		}

		public static void DeleteVariable(this Fsm fsm, string variableName)
		{
			if (fsm != null && !string.IsNullOrEmpty(variableName))
			{
				fsm.DeleteVariable(fsm.Variables.GetVariable(variableName));
			}
		}

		public static void DeleteVariable(this Fsm fsm, NamedVariable variable)
		{
			if (fsm == null || variable == null)
			{
				return;
			}
			string name = variable.Name;
			int variableIndex = fsm.Variables.GetVariableIndex(variable);
			if (variableIndex != -1)
			{
				List<string> list = new List<string>(fsm.GetOutputVariableNames());
				fsm.Variables.CategoryIDs[variableIndex] = 0;
				fsm.Variables.CategoryIDs = ArrayUtility.RemoveAt(fsm.Variables.CategoryIDs, variableIndex);
				list.RemoveAll((string x) => x == variable.Name);
				FsmBuilder.RemoveVariableUsage(fsm, variable);
				fsm.Variables.DeleteVariable(variable, fsm.IsPrefab());
				fsm.SetOutputVariables(list.ToArray());
				if (fsm.HasVariable(name))
				{
					Debug.LogWarning("Deleted variable, but duplicate still exists! " + name);
				}
			}
		}

		public static void RenameVariable(this Fsm fsm, NamedVariable variable, string newName)
		{
			bool variableIsOutput = fsm.GetVariableIsOutput(variable);
			List<string> list = new List<string>(fsm.GetOutputVariableNames());
			list.Remove(variable.Name);
			FsmSearch.Update(fsm);
			foreach (FsmInfo variableUsage in FsmSearch.GetVariableUsageList(fsm, variable))
			{
				FsmBuilder.RenameVariableInField(variableUsage.fieldInObject, variableUsage.field, variable, newName, 0);
			}
			fsm.Variables.RenameVariable(variable, newName);
			if (variableIsOutput)
			{
				list.Add(newName);
			}
			fsm.SetOutputVariables(list.ToArray());
			FsmEditor.SaveActions(fsm);
		}

		public static FsmEvent AddEvent(this Fsm fsm, string name)
		{
			return fsm.AddEvent(FsmEvent.GetFsmEvent(name));
		}

		public static FsmEvent AddEvent(this Fsm fsm, FsmEvent fsmEvent)
		{
			if (fsmEvent == null)
			{
				return null;
			}
			if (fsm.FindEvent(fsmEvent.Name) != null)
			{
				return fsmEvent;
			}
			fsm.Events = ArrayUtility.Add(fsm.Events, fsmEvent);
			return fsmEvent;
		}

		public static FsmEvent FindEvent(this Fsm fsm, string eventName)
		{
			FsmEvent[] events = fsm.Events;
			foreach (FsmEvent fsmEvent in events)
			{
				if (fsmEvent.Name == eventName)
				{
					return fsmEvent;
				}
			}
			return null;
		}

		public static void RenameEvent(this Fsm fsm, string oldEventName, string newEventName)
		{
			if (fsm == null || newEventName == oldEventName)
			{
				return;
			}
			foreach (FsmInfo eventSentBy in FsmSearch.GetSearch(fsm).GetEventSentByList(oldEventName))
			{
				if (eventSentBy.fieldInArray != null)
				{
					eventSentBy.fieldInArray.SetValue(new FsmEvent(newEventName), eventSentBy.arrayIndex);
				}
				else
				{
					eventSentBy.field.SetValue(eventSentBy.fieldInObject, new FsmEvent(newEventName));
				}
			}
			fsm.SaveActions();
			foreach (FsmInfo item in FsmInfo.FindTransitionsUsingEvent(fsm, oldEventName))
			{
				item.transition.FsmEvent.Name = newEventName;
			}
			FsmEvent[] events = fsm.Events;
			foreach (FsmEvent fsmEvent in events)
			{
				if (fsmEvent.Name == oldEventName)
				{
					fsmEvent.Name = newEventName;
				}
			}
			foreach (FsmEvent exposedEvent in fsm.ExposedEvents)
			{
				if (exposedEvent.Name == oldEventName)
				{
					exposedEvent.Name = newEventName;
				}
			}
			if (FsmEditor.GraphView != null)
			{
				FsmEditor.GraphView.UpdateStateSizes(fsm);
			}
			FsmEditor.SetFsmDirty(fsm, errorCheck: true);
			FsmEditor.UpdateFsmInfo(fsm);
		}

		public static void AddExposedEvent(this Fsm fsm, FsmEvent fsmEvent)
		{
			fsm?.ExposedEvents.Add(fsmEvent);
		}

		public static void RemoveExposedEvent(this Fsm fsm, FsmEvent fsmEvent)
		{
			fsm?.RemoveExposedEvent(fsmEvent.Name);
		}

		public static void RemoveExposedEvent(this Fsm fsm, string eventName)
		{
			fsm?.ExposedEvents.RemoveAll((FsmEvent x) => x.Name == eventName);
		}

		public static void DeleteEvent(this Fsm fsm, string fsmEventName)
		{
			if (fsm == null || string.IsNullOrEmpty(fsmEventName))
			{
				return;
			}
			List<FsmEvent> list = new List<FsmEvent>(fsm.Events);
			list.RemoveAll((FsmEvent x) => x.Name == fsmEventName);
			fsm.Events = list.ToArray();
			fsm.RemoveExposedEvent(fsmEventName);
			FsmTransition[] globalTransitions = fsm.GlobalTransitions;
			foreach (FsmTransition fsmTransition in globalTransitions)
			{
				if (fsmTransition.EventName == fsmEventName)
				{
					fsmTransition.FsmEvent = null;
				}
			}
			FsmState[] states = fsm.States;
			foreach (FsmState fsmState in states)
			{
				globalTransitions = fsmState.Transitions;
				foreach (FsmTransition fsmTransition2 in globalTransitions)
				{
					if (fsmTransition2.EventName == fsmEventName)
					{
						fsmTransition2.FsmEvent = null;
					}
				}
				FsmStateAction[] actions = fsmState.Actions;
				foreach (FsmStateAction action in actions)
				{
					fsmState.DeleteEvent(action, fsmEventName);
				}
			}
		}

		public static void DeleteEvent(this Fsm fsm, FsmEvent fsmEvent)
		{
			if (fsm != null && !FsmEvent.IsNullOrEmpty(fsmEvent))
			{
				fsm.DeleteEvent(fsmEvent.Name);
			}
		}

		public static string ValidateAddEvent(this Fsm fsm, string newEventName)
		{
			if (string.IsNullOrEmpty(newEventName))
			{
				return "";
			}
			if (newEventName.Replace(" ", "") == "")
			{
				return Strings.Error_Invalid_Name;
			}
			FsmEvent[] events = fsm.Events;
			for (int i = 0; i < events.Length; i++)
			{
				if (events[i].Name == newEventName)
				{
					return Strings.Error_Event_already_used;
				}
			}
			return "";
		}

		public static string SanityCheckExposedEvents(this Fsm fsm)
		{
			if (fsm == null)
			{
				return "";
			}
			int count = fsm.ExposedEvents.Count;
			fsm.ExposedEvents.RemoveAll((FsmEvent x) => !Array.Exists(fsm.Events, (FsmEvent fsmEvent) => fsmEvent.Name == x.Name));
			List<FsmEvent> list = new List<FsmEvent>();
			foreach (FsmEvent exposedEvent in fsm.ExposedEvents)
			{
				if (list.Find((FsmEvent x) => x.Name == exposedEvent.Name) == null)
				{
					list.Add(exposedEvent);
				}
			}
			fsm.ExposedEvents = list;
			if (fsm.ExposedEvents.Count == count)
			{
				return "";
			}
			return "\nFixed ExposedEvents";
		}

		public static string SanityCheckStatePositions(this Fsm fsm)
		{
			if (fsm == null)
			{
				return "";
			}
			bool flag = false;
			for (int i = 0; i < fsm.States.Length; i++)
			{
				FsmState fsmState = fsm.States[i];
				if (!IsValidFloat(fsmState.Position.x) || !IsValidFloat(fsmState.Position.y))
				{
					fsmState.Position = new Rect(100f, 50 + 100 * i, fsmState.Position.width, fsmState.Position.height);
					flag = true;
				}
			}
			if (!flag)
			{
				return "";
			}
			return "\nFixed StatePosition IsNaN";
		}

		public static string SanityCheckStartState(this Fsm fsm)
		{
			if (string.IsNullOrEmpty(fsm.StartState))
			{
				if (string.IsNullOrEmpty(fsm.States[0].Name))
				{
					fsm.States[0].Name = fsm.GetUniqueStateName("State");
				}
				fsm.StartState = fsm.States[0].Name;
				Debug.Log("PlayMaker: Fixed missing Start State in " + FsmUtility.GetFullFsmLabel(fsm), fsm.OwnerObject);
				return "\nMissing StartState (fixed).";
			}
			return "";
		}

		private static bool IsValidFloat(float f)
		{
			if (float.IsNaN(f))
			{
				return false;
			}
			if (float.IsInfinity(f))
			{
				return false;
			}
			return true;
		}
	}
}
