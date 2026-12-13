using System;
using System.ComponentModel;
using System.Reflection;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public static class FsmEditorMacros
	{
		private static Fsm droppedOnFsm;

		private static FsmState droppedOnState;

		private static FsmStateAction droppedOnAction;

		private static UnityEngine.Object droppedObject;

		private static Vector2 droppedPosition;

		[Localizable(false)]
		public static void DropObjectOnStateInspector(FsmState state, UnityEngine.Object obj, FsmStateAction action)
		{
			bool flag = AssetDatabase.Contains(obj);
			droppedOnFsm = state.Fsm;
			droppedOnState = state;
			droppedOnAction = action;
			droppedObject = obj;
			GenericMenu genericMenu = new GenericMenu();
			if (flag)
			{
				if (droppedObject is AnimationClip)
				{
					genericMenu.AddItem(new GUIContent(Strings.Menu_Play_Animation), on: false, AddPlayAnimationAction);
				}
				else if (droppedObject is AudioClip)
				{
					genericMenu.AddItem(new GUIContent(Strings.Menu_Play_Sound), on: false, AddPlaySoundAction);
				}
				else if (droppedObject is GameObject)
				{
					genericMenu.AddItem(new GUIContent(Strings.Menu_Create_Object), on: false, AddCreateObjectAction);
				}
				else
				{
					genericMenu.AddDisabledItem(new GUIContent(Strings.Menu_No_Drag_and_Drop_Actions_Found_For_This_Asset_Type));
					Debug.Log(droppedObject.GetType().FullName);
				}
			}
			else
			{
				genericMenu.AddItem(new GUIContent("Get Property"), on: false, AddGetPropertyAction);
				genericMenu.AddItem(new GUIContent("Set Property"), on: false, AddSetPropertyAction);
				if (droppedObject is GameObject)
				{
					genericMenu.AddSeparator("");
					genericMenu.AddItem(new GUIContent("Send Message"), on: false, AddSendMessageAction);
				}
			}
			genericMenu.AddSeparator("");
			genericMenu.AddItem(new GUIContent(Strings.Menu_Cancel), on: false, EditorCommands.Cancel);
			genericMenu.ShowAsContext();
		}

		[Localizable(false)]
		private static void AddGetPropertyAction()
		{
			Type actionType = ActionData.GetActionType("HutongGames.PlayMaker.Actions.GetProperty");
			if (actionType == null)
			{
				Dialogs.MissingAction("Get Property");
				return;
			}
			FsmStateAction obj = droppedOnState.InsertAction(actionType, droppedOnAction);
			FieldInfo field = actionType.GetField("targetProperty", BindingFlags.Instance | BindingFlags.Public);
			if (field != null)
			{
				field.SetValue(obj, new FsmProperty
				{
					TargetObject = new FsmObject
					{
						Value = droppedObject
					}
				});
			}
			FsmEditor.SetFsmDirty(droppedOnFsm, errorCheck: true);
			FsmEditor.SaveActions(droppedOnFsm);
		}

		[Localizable(false)]
		private static void AddSetPropertyAction()
		{
			Type actionType = ActionData.GetActionType("HutongGames.PlayMaker.Actions.SetProperty");
			if (actionType == null)
			{
				Dialogs.MissingAction("Set Property");
				return;
			}
			FsmStateAction obj = droppedOnState.InsertAction(actionType, droppedOnAction);
			FieldInfo field = actionType.GetField("targetProperty", BindingFlags.Instance | BindingFlags.Public);
			if (field != null)
			{
				field.SetValue(obj, new FsmProperty
				{
					TargetObject = new FsmObject
					{
						Value = droppedObject
					},
					setProperty = true
				});
			}
			FsmEditor.SetFsmDirty(droppedOnFsm, errorCheck: true);
			FsmEditor.SaveActions(droppedOnFsm);
		}

		[Localizable(false)]
		private static void AddSendMessageAction()
		{
			FsmStateAction fsmStateAction = ActionUtility.AddAction(FsmEditor.SelectedState, "HutongGames.PlayMaker.Actions.SendMessage", droppedOnAction);
			if (fsmStateAction == null)
			{
				Dialogs.MissingAction("Send Message");
				return;
			}
			ActionUtility.SetOwnerDefault(droppedOnFsm, fsmStateAction, droppedObject as GameObject);
			FsmEditor.SetFsmDirty(droppedOnFsm, errorCheck: true);
			FsmEditor.SaveActions(droppedOnFsm);
		}

		[Localizable(false)]
		private static void AddCreateObjectAction()
		{
			ActionUtility.SetActionFieldValue(ActionUtility.AddAction(FsmEditor.SelectedState, "HutongGames.PlayMaker.Actions.CreateObject", droppedOnAction), "gameObject", new FsmGameObject
			{
				Value = (droppedObject as GameObject)
			});
			FsmEditor.SetFsmDirty(droppedOnFsm, errorCheck: true);
			FsmEditor.SaveActions(droppedOnFsm);
		}

		private static void AddPlayAnimationAction()
		{
			ActionUtility.AddPlayAnimationAction(droppedOnFsm, FsmEditor.SelectedState, droppedObject as AnimationClip, droppedOnAction);
		}

		private static void AddPlaySoundAction()
		{
			ActionUtility.AddPlaySoundAction(droppedOnFsm, FsmEditor.SelectedState, droppedObject as AudioClip, droppedOnAction);
		}

		public static void DropObjectOnGraphView(Fsm targetFsm, UnityEngine.Object obj, Vector2 position = default(Vector2))
		{
			droppedOnFsm = targetFsm;
			droppedObject = obj;
			droppedPosition = position;
			if (targetFsm == null)
			{
				GameObject obj2 = obj as GameObject;
				PlayMakerFSM fsmComponent = FsmBuilder.AddFsmToGameObject(obj2, undo: true);
				Selection.activeGameObject = obj2;
				FsmEditor.SelectFsm(fsmComponent);
			}
			else if (obj is AnimationClip)
			{
				DropAnimationClipOntoGraphView(FsmEditor.SelectedFsm, obj as AnimationClip, position);
			}
			else if (obj is Animation)
			{
				DropAnimationComponentOntoGraphView(FsmEditor.SelectedFsm, obj as Animation, position);
			}
		}

		public static void DropAnimationComponentOntoGraphView(Fsm targetFsm, Animation animationComponent, Vector2 position = default(Vector2))
		{
			droppedOnFsm = targetFsm;
			droppedObject = animationComponent;
			droppedPosition = position;
			GenericMenu genericMenu = new GenericMenu();
			genericMenu.AddItem(new GUIContent(Strings.Menu_Make_Animation_States), on: false, MakeAnimationStatesFromComponent);
			genericMenu.AddItem(new GUIContent(Strings.Menu_With_Global_Transitions), on: false, MakeAnimationStatesWithGlobalTransitions);
			genericMenu.AddItem(new GUIContent(Strings.Menu_Cancel), on: false, EditorCommands.Cancel);
			genericMenu.ShowAsContext();
		}

		public static void DropAnimationClipOntoGraphView(Fsm targetFsm, AnimationClip animationClip, Vector2 position = default(Vector2))
		{
			droppedOnFsm = targetFsm;
			droppedObject = animationClip;
			droppedPosition = position;
			GenericMenu genericMenu = new GenericMenu();
			genericMenu.AddItem(new GUIContent(Strings.Menu_Make_Animation_State), on: false, MakeAnimationStateFromClip);
			genericMenu.AddItem(new GUIContent(Strings.Menu_With_Global_Transition), on: false, MakeAnimationStateWithGlobalTransitions);
			genericMenu.AddItem(new GUIContent(Strings.Menu_Cancel), on: false, EditorCommands.Cancel);
			genericMenu.ShowAsContext();
		}

		private static void MakeAnimationStateFromClip()
		{
			DoMakeAnimationState(addGlobalTransition: false);
		}

		private static void MakeAnimationStateWithGlobalTransitions()
		{
			DoMakeAnimationState(addGlobalTransition: true);
		}

		private static void MakeAnimationStatesFromComponent()
		{
			DoMakeAnimationStates(addGlobalTransition: false);
		}

		private static void MakeAnimationStatesWithGlobalTransitions()
		{
			DoMakeAnimationStates(addGlobalTransition: true);
		}

		private static void DoMakeAnimationState(bool addGlobalTransition)
		{
			Fsm fsm = droppedOnFsm;
			AnimationClip animationClip = droppedObject as AnimationClip;
			Vector2 position = droppedPosition;
			if (fsm != null && !(animationClip == null))
			{
				FsmEditor.RecordUndo(fsm, "Drag and Drop");
				AddAnimationState(fsm, animationClip, position, addGlobalTransition);
				FsmEditor.SetFsmDirty(fsm, errorCheck: true);
			}
		}

		private static void DoMakeAnimationStates(bool addGlobalTransition)
		{
			Fsm fsm = droppedOnFsm;
			Animation animation = droppedObject as Animation;
			Vector2 position = droppedPosition;
			if (fsm == null || animation == null)
			{
				return;
			}
			FsmEditor.RecordUndo(fsm, "Drag and Drop");
			AnimationClip[] animationClips = AnimationUtility.GetAnimationClips(animation.gameObject);
			foreach (AnimationClip animationClip in animationClips)
			{
				if (animationClip != null)
				{
					AddAnimationState(fsm, animationClip, position, addGlobalTransition);
					position = new Vector2(position.x + 200f, position.y);
				}
			}
			FsmEditor.SetFsmDirty(fsm, errorCheck: true);
		}

		public static FsmState AddAnimationState(Fsm targetFsm, AnimationClip anim, Vector2 position, bool addGlobalTransition)
		{
			if (targetFsm == null || anim == null || string.IsNullOrEmpty(anim.name))
			{
				return null;
			}
			FsmState fsmState = FsmEditor.GraphView.AddState(position, anim.name);
			if (fsmState == null)
			{
				return null;
			}
			FsmEditor.GraphView.UpdateStateSize(fsmState);
			ActionUtility.AddPlayAnimationAction(targetFsm, fsmState, anim);
			if (addGlobalTransition)
			{
				FsmEvent fsmEvent = FsmEditor.SelectedFsm.AddEvent(anim.name);
				targetFsm.AddGlobalTransitionToState(fsmState, fsmEvent);
			}
			return fsmState;
		}
	}
}
