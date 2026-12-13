using System.Collections.Generic;
using HutongGames.PlayMaker;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public static class Events
	{
		public static Fsm GetFsmTarget(Fsm fsm, FsmEventTarget fsmEventTarget)
		{
			if (fsmEventTarget == null)
			{
				return fsm;
			}
			switch (fsmEventTarget.target)
			{
			case FsmEventTarget.EventTarget.Self:
				return fsm;
			case FsmEventTarget.EventTarget.GameObject:
				return null;
			case FsmEventTarget.EventTarget.GameObjectFSM:
				return null;
			case FsmEventTarget.EventTarget.FSMComponent:
				if (!(fsmEventTarget.fsmComponent != null))
				{
					return null;
				}
				return fsmEventTarget.fsmComponent.Fsm;
			case FsmEventTarget.EventTarget.BroadcastAll:
				return null;
			default:
				return null;
			}
		}

		public static bool FsmStateRespondsToEvent(FsmState state, FsmEvent fsmEvent)
		{
			if (FsmEvent.IsNullOrEmpty(fsmEvent))
			{
				return false;
			}
			FsmTransition[] globalTransitions = state.Fsm.GlobalTransitions;
			for (int i = 0; i < globalTransitions.Length; i++)
			{
				if (globalTransitions[i].EventName == fsmEvent.Name)
				{
					return true;
				}
			}
			globalTransitions = state.Transitions;
			for (int i = 0; i < globalTransitions.Length; i++)
			{
				if (globalTransitions[i].EventName == fsmEvent.Name)
				{
					return true;
				}
			}
			return false;
		}

		public static bool FsmRespondsToEvent(Fsm fsm, FsmEvent fsmEvent)
		{
			if (fsm == null || FsmEvent.IsNullOrEmpty(fsmEvent))
			{
				return false;
			}
			return FsmRespondsToEvent(fsm, fsmEvent.Name);
		}

		public static bool FsmRespondsToEvent(Fsm fsm, string fsmEventName)
		{
			if (fsm == null || string.IsNullOrEmpty(fsmEventName))
			{
				return false;
			}
			FsmTransition[] globalTransitions = fsm.GlobalTransitions;
			for (int i = 0; i < globalTransitions.Length; i++)
			{
				if (globalTransitions[i].EventName == fsmEventName)
				{
					return true;
				}
			}
			FsmState[] states = fsm.States;
			for (int i = 0; i < states.Length; i++)
			{
				globalTransitions = states[i].Transitions;
				for (int j = 0; j < globalTransitions.Length; j++)
				{
					if (globalTransitions[j].EventName == fsmEventName)
					{
						return true;
					}
				}
			}
			return false;
		}

		public static List<FsmEvent> GetGlobalEventList()
		{
			List<FsmEvent> list = new List<FsmEvent>();
			foreach (FsmEvent @event in FsmEvent.EventList)
			{
				if (@event.IsGlobal)
				{
					list.Add(@event);
				}
			}
			return list;
		}

		public static List<FsmEvent> GetGlobalEventList(Fsm fsm)
		{
			if (fsm == null)
			{
				return GetGlobalEventList();
			}
			List<FsmEvent> list = new List<FsmEvent>();
			FsmEvent[] events = fsm.Events;
			foreach (FsmEvent fsmEvent in events)
			{
				if (fsmEvent.IsGlobal)
				{
					list.Add(fsmEvent);
				}
			}
			return list;
		}

		public static List<FsmEvent> GetEventList(Fsm fsm)
		{
			if (fsm != null)
			{
				return GetGlobalEventList(fsm);
			}
			return GetGlobalEventList();
		}

		public static List<FsmEvent> GetEventList(PlayMakerFSM fsmComponent)
		{
			if (!(fsmComponent == null))
			{
				return GetGlobalEventList(fsmComponent.Fsm);
			}
			return GetGlobalEventList();
		}

		public static List<FsmEvent> GetEventList(GameObject go)
		{
			return GetGlobalEventList();
		}

		public static GUIContent[] GetEventNamesFromList(List<FsmEvent> eventList)
		{
			List<GUIContent> list = new List<GUIContent>
			{
				new GUIContent(Strings.Label_None)
			};
			foreach (FsmEvent @event in eventList)
			{
				list.Add(new GUIContent(@event.Name));
			}
			return list.ToArray();
		}

		public static bool EventListContainsEventName(List<FsmEvent> eventList, string fsmEventName)
		{
			foreach (FsmEvent @event in eventList)
			{
				if (@event.Name == fsmEventName)
				{
					return true;
				}
			}
			return false;
		}
	}
}
