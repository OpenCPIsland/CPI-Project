using System;
using System.Collections.Generic;
using System.Reflection;
using HutongGames.PlayMaker;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public static class EditFsmState
	{
		public static void LoadActionData(this FsmState state)
		{
			state.ActionData.InitEditorData(state);
		}

		public static bool IsStartState(this FsmState state)
		{
			if (state.Fsm == null)
			{
				Debug.LogError("State.Fsm == null!");
				return false;
			}
			return state.Fsm.StartState == state.Name;
		}

		public static FsmTransition AddTransition(this FsmState state)
		{
			return state.AddTransition(string.Empty, null);
		}

		public static FsmTransition AddTransition(this FsmState state, string toState, FsmEvent fsmEvent)
		{
			FsmTransition fsmTransition = new FsmTransition
			{
				ToState = toState,
				FsmEvent = fsmEvent
			};
			state.Transitions = ArrayUtility.Add(state.Transitions, fsmTransition);
			return fsmTransition;
		}

		public static FsmTransition AddGlobalTransition(this FsmState state, FsmEvent fsmEvent)
		{
			if (state.Fsm == null)
			{
				Debug.LogError("State.Fsm == null!");
				return null;
			}
			return state.Fsm.AddGlobalTransitionToState(state, fsmEvent);
		}

		public static void MoveTransitionUp(this FsmState state, FsmTransition transition)
		{
			int transitionIndex = GetTransitionIndex(state, transition);
			if (transitionIndex > 0)
			{
				state.Transitions = ArrayUtility.MoveItem(state.Transitions, transitionIndex, transitionIndex - 1);
			}
		}

		public static void MoveTransitionDown(this FsmState state, FsmTransition transition)
		{
			int transitionIndex = GetTransitionIndex(state, transition);
			if (transitionIndex < state.Transitions.Length - 1)
			{
				state.Transitions = ArrayUtility.MoveItem(state.Transitions, transitionIndex, transitionIndex + 1);
			}
		}

		public static int GetTransitionIndex(this FsmState state, FsmTransition transition)
		{
			int num = 0;
			FsmTransition[] transitions = state.Transitions;
			for (int i = 0; i < transitions.Length; i++)
			{
				if (transitions[i] == transition)
				{
					return num;
				}
				num++;
			}
			return -1;
		}

		public static void DeleteTransition(this FsmState state, FsmTransition transition)
		{
			state.Transitions = ArrayUtility.Remove(state.Transitions, transition);
		}

		public static T AddAction<T>(this FsmState state) where T : FsmStateAction
		{
			FsmEditor.RecordUndo(Strings.Command_Add_Action);
			T val = Activator.CreateInstance<T>();
			state.Actions = ArrayUtility.Add(state.Actions, val);
			val.Init(state);
			val.Reset();
			FsmEditor.SaveActions(val.State);
			return val;
		}

		public static FsmStateAction AddAction(this FsmState state, Type actionType)
		{
			FsmEditor.RecordUndo(Strings.Command_Add_Action);
			FsmStateAction fsmStateAction = (FsmStateAction)Activator.CreateInstance(actionType);
			state.Actions = ArrayUtility.Add(state.Actions, fsmStateAction);
			fsmStateAction.Init(state);
			fsmStateAction.Reset();
			FsmEditor.SaveActions(fsmStateAction.State);
			return fsmStateAction;
		}

		public static FsmStateAction InsertAction(this FsmState state, Type actionType, FsmStateAction beforeAction)
		{
			if (state == null)
			{
				return null;
			}
			if (beforeAction == null)
			{
				return state.AddAction(actionType);
			}
			FsmEditor.RecordUndo(Strings.Command_Insert_Action);
			FsmStateAction fsmStateAction = (FsmStateAction)Activator.CreateInstance(actionType);
			int actionIndex = Actions.GetActionIndex(state, beforeAction);
			if (actionIndex == -1)
			{
				return state.AddAction(actionType);
			}
			List<FsmStateAction> list = new List<FsmStateAction>(state.Actions);
			list.Insert(actionIndex, fsmStateAction);
			state.Actions = list.ToArray();
			fsmStateAction.Init(state);
			fsmStateAction.Reset();
			FsmEditor.SaveActions(fsmStateAction.State);
			FsmEditor.UpdateActionUsage();
			return fsmStateAction;
		}

		public static void DeleteAction(this FsmState state, FsmStateAction action)
		{
			if (state != null && action != null)
			{
				FsmEditor.RecordUndo(Strings.Command_Delete_Action);
				state.Actions = ArrayUtility.Remove(state.Actions, action);
				Keyboard.ResetFocus();
				FsmEditor.SaveActions(state);
				FsmEditor.UpdateActionUsage();
				FsmEditor.UpdateFsmInfo();
			}
		}

		public static void DeleteActions(this FsmState state, IEnumerable<FsmStateAction> actions, bool undo = true)
		{
			if (state == null || actions == null)
			{
				return;
			}
			if (undo)
			{
				FsmEditor.RecordUndo(Strings.Command_Delete_Actions);
			}
			foreach (FsmStateAction action in actions)
			{
				state.Actions = ArrayUtility.Remove(state.Actions, action);
			}
			Keyboard.ResetFocus();
			FsmEditor.SaveActions(state);
			FsmEditor.UpdateActionUsage();
			FsmEditor.UpdateFsmInfo();
		}

		public static void DeleteEvent(this FsmState state, FsmStateAction action, string fsmEventName)
		{
			if (state != null && action != null && !string.IsNullOrEmpty(fsmEventName))
			{
				DeleteEvent(action, fsmEventName);
			}
		}

		public static void DeleteEvent(object obj, string fsmEventName)
		{
			if (obj == null || string.IsNullOrEmpty(fsmEventName))
			{
				return;
			}
			FieldInfo[] fields = ActionData.GetFields(obj.GetType());
			foreach (FieldInfo fieldInfo in fields)
			{
				Type fieldType = fieldInfo.FieldType;
				object value = fieldInfo.GetValue(obj);
				if (value != null && fieldType == typeof(FsmEvent) && ((FsmEvent)value).Name == fsmEventName)
				{
					fieldInfo.SetValue(obj, null);
				}
			}
		}

		public static void SetColorIndex(this FsmState state, int colorIndex)
		{
			colorIndex = Mathf.Clamp(colorIndex, 0, PlayMakerPrefs.Colors.Length - 1);
			state.ColorIndex = colorIndex;
		}
	}
}
