using System;
using System.Collections.Generic;
using System.Reflection;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class FsmInfo
	{
		public const int MAX_SEARCH_DEPTH = 7;

		public object targetObject;

		public GUIContent guiContent;

		public PlayMakerFSM fsmComponent { get; set; }

		public Fsm fsm { get; set; }

		public FsmState state { get; set; }

		public FsmTransition transition { get; set; }

		public FsmStateAction action { get; set; }

		public int actionIndex { get; set; }

		public object fieldInObject { get; set; }

		public FieldInfo field { get; set; }

		public string variableName { get; set; }

		public string eventName { get; set; }

		public FsmEventTarget eventTarget { get; set; }

		public Array fieldInArray { get; set; }

		public int arrayIndex { get; set; }

		public string stateName
		{
			get
			{
				if (state == null)
				{
					return "";
				}
				return state.Name;
			}
		}

		public FsmInfo()
		{
		}

		public FsmInfo(FsmInfo source)
		{
			fsmComponent = source.fsmComponent;
			fsm = source.fsm;
			state = source.state;
			transition = source.transition;
			action = source.action;
			actionIndex = source.actionIndex;
			variableName = source.variableName;
			field = source.field;
			fieldInObject = source.fieldInObject;
			eventName = source.eventName;
			eventTarget = source.eventTarget;
			targetObject = source.targetObject;
			fieldInArray = source.fieldInArray;
			arrayIndex = source.arrayIndex;
		}

		public bool IsValid()
		{
			if (fsm != null)
			{
				return fsm.OwnerObject != null;
			}
			return false;
		}

		public string AsMenuItemShort(bool includeField = false)
		{
			if (fsm == null && !string.IsNullOrEmpty(stateName))
			{
				return "";
			}
			Labels.UpdateAutoName(action);
			string text = stateName;
			if (action != null)
			{
				text = text + " : " + Labels.GetActionLabel(action);
				if (includeField && field != null)
				{
					text = text + " : " + field.Name;
				}
			}
			return text;
		}

		public string AsMenuItem(bool flat = false, bool includeField = true)
		{
			if (fsm == null)
			{
				return "";
			}
			Labels.UpdateAutoName(action);
			string text = GetFsmMenuRoot(fsm, flat);
			if (!string.IsNullOrEmpty(stateName))
			{
				if (text != "")
				{
					text += " : ";
				}
				text += stateName;
				if (action != null)
				{
					text = text + " : " + Labels.GetActionLabel(action);
					if (includeField && field != null)
					{
						text = text + " : " + field.Name;
					}
				}
			}
			return text;
		}

		public string AsMenuItemActionSelector()
		{
			Labels.UpdateAutoName(action);
			return Labels.GetFullStateLabel(state) + " : " + Labels.GetActionLabel(action);
		}

		private static string GetFsmMenuRoot(Fsm fsm, bool flat = false)
		{
			if (fsm == null)
			{
				return "";
			}
			string text = "/";
			if (flat)
			{
				text = " : ";
			}
			if (fsm.UsedInTemplate != null)
			{
				return fsm.UsedInTemplate.name + text + fsm.Name;
			}
			return fsm.OwnerName + text + fsm.Name;
		}

		public void DelayedSelect()
		{
			EditorApplication.update = (EditorApplication.CallbackFunction)Delegate.Remove(EditorApplication.update, new EditorApplication.CallbackFunction(DelayedSelect));
			Select();
		}

		public void Select()
		{
			if (fsm == null)
			{
				return;
			}
			if (FsmEditor.Instance == null)
			{
				FsmEditor.Open(this);
				return;
			}
			FsmEditor.SelectFsm(fsm);
			if (state != null)
			{
				FsmEditor.SelectState(state, frameState: true);
				if (action != null && actionIndex >= 0 && actionIndex < state.Actions.Length)
				{
					FsmEditor.SelectAction(state.Actions[actionIndex]);
					FsmEditor.InspectorHasFocus = true;
				}
			}
		}

		public static void SelectFsmInfo(object obj)
		{
			if (obj is FsmInfo fsmInfo)
			{
				fsmInfo.Select();
			}
		}

		public static List<FsmInfo> FindTransitionsUsingEvent(string eventName)
		{
			return FindTransitionsUsingEvent(FsmEditor.FsmList, eventName);
		}

		public static List<FsmInfo> FindTransitionsUsingEvent(List<Fsm> fsmSelection, string eventName)
		{
			List<FsmInfo> list = new List<FsmInfo>();
			foreach (Fsm item in fsmSelection)
			{
				list.AddRange(FindTransitionsUsingEvent(item, eventName));
			}
			return list;
		}

		public static List<FsmInfo> FindTransitionsUsingEvent(Fsm fsm, string eventName)
		{
			List<FsmInfo> list = new List<FsmInfo>();
			FsmState[] states = fsm.States;
			FsmTransition[] transitions;
			foreach (FsmState fsmState in states)
			{
				transitions = fsmState.Transitions;
				foreach (FsmTransition fsmTransition in transitions)
				{
					if (fsmTransition.EventName == eventName)
					{
						list.Add(new FsmInfo
						{
							fsm = fsm,
							state = fsmState,
							transition = fsmTransition
						});
					}
				}
			}
			transitions = fsm.GlobalTransitions;
			foreach (FsmTransition fsmTransition2 in transitions)
			{
				if (fsmTransition2.EventName == eventName)
				{
					list.Add(new FsmInfo
					{
						fsm = fsm,
						state = fsm.GetState(fsmTransition2.ToState),
						transition = fsmTransition2
					});
				}
			}
			return list;
		}

		public static bool DoesActionEventTargetLocalTransition(FsmInfo actionEvent, FsmState state)
		{
			if (actionEvent.fsm == state.Fsm && actionEvent.state != state)
			{
				return false;
			}
			FsmEventTarget fsmEventTarget = actionEvent.eventTarget ?? FsmEventTarget.TargetSelf;
			switch (fsmEventTarget.target)
			{
			case FsmEventTarget.EventTarget.Self:
				if (actionEvent.fsm == state.Fsm)
				{
					return actionEvent.state == state;
				}
				return false;
			case FsmEventTarget.EventTarget.GameObject:
				return actionEvent.fsm.GetOwnerDefaultTarget(fsmEventTarget.gameObject) == state.Fsm.GameObject;
			case FsmEventTarget.EventTarget.GameObjectFSM:
			{
				string value = actionEvent.eventTarget.fsmName.Value;
				if (actionEvent.fsm.GetOwnerDefaultTarget(fsmEventTarget.gameObject) == state.Fsm.GameObject)
				{
					if (!string.IsNullOrEmpty(value))
					{
						return value == state.Fsm.Name;
					}
					return true;
				}
				return false;
			}
			case FsmEventTarget.EventTarget.FSMComponent:
				return fsmEventTarget.fsmComponent == state.Fsm.Owner;
			case FsmEventTarget.EventTarget.BroadcastAll:
				if (fsmEventTarget.excludeSelf.Value)
				{
					return actionEvent.fsm != state.Fsm;
				}
				return true;
			default:
				return false;
			}
		}

		public static bool DoesActionEventTargetGlobalTransition(FsmInfo actionEvent, Fsm fsm)
		{
			FsmEventTarget fsmEventTarget = actionEvent.eventTarget ?? FsmEventTarget.TargetSelf;
			switch (fsmEventTarget.target)
			{
			case FsmEventTarget.EventTarget.Self:
				return actionEvent.fsm == fsm;
			case FsmEventTarget.EventTarget.GameObject:
				return actionEvent.fsm.GetOwnerDefaultTarget(fsmEventTarget.gameObject) == fsm.GameObject;
			case FsmEventTarget.EventTarget.GameObjectFSM:
			{
				string value = actionEvent.eventTarget.fsmName.Value;
				if (actionEvent.fsm.GetOwnerDefaultTarget(fsmEventTarget.gameObject) == fsm.GameObject)
				{
					if (!string.IsNullOrEmpty(value))
					{
						return value == fsm.Name;
					}
					return true;
				}
				return false;
			}
			case FsmEventTarget.EventTarget.FSMComponent:
				return fsmEventTarget.fsmComponent == fsm.Owner;
			case FsmEventTarget.EventTarget.BroadcastAll:
				if (fsmEventTarget.excludeSelf.Value)
				{
					return actionEvent.fsm != fsm;
				}
				return true;
			default:
				return false;
			}
		}

		public static List<Fsm> GetFsmList(List<FsmInfo> fsmInfoList)
		{
			List<Fsm> list = new List<Fsm>();
			foreach (FsmInfo fsmInfo in fsmInfoList)
			{
				if (fsmInfo.fsm != null && !list.Contains(fsmInfo.fsm))
				{
					list.Add(fsmInfo.fsm);
				}
			}
			return list;
		}

		public static List<FsmState> GetStateList(List<FsmInfo> fsmInfoList)
		{
			List<FsmState> list = new List<FsmState>();
			foreach (FsmInfo fsmInfo in fsmInfoList)
			{
				if (fsmInfo.state != null && !list.Contains(fsmInfo.state))
				{
					list.Add(fsmInfo.state);
				}
			}
			return list;
		}

		public static List<NamedVariable> GetVariableList(List<FsmInfo> fsmInfoList)
		{
			return new List<NamedVariable>();
		}

		public void DoLinkButton(GUIContent label, GUIStyle style)
		{
			Event current = Event.current;
			Color color = GUI.color;
			GUI.color = HtmlText.linkColor;
			GUILayout.Box(label, style);
			if (current.type == EventType.MouseDown && current.button == 0 && GUILayoutUtility.GetLastRect().Contains(current.mousePosition))
			{
				Select();
				current.Use();
			}
			GUI.color = color;
			if (Event.current.type == EventType.Repaint)
			{
				EditorGUIUtility.AddCursorRect(GUILayoutUtility.GetLastRect(), MouseCursor.Link);
			}
		}

		public override string ToString()
		{
			return Labels.GetFullFsmLabel(fsm) + " State: " + stateName + " Action: " + ((action != null) ? action.Name : "none") + " Field: " + ((field != null) ? field.Name : "none");
		}
	}
}
