using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public static class ActionUtility
	{
		public class ActionCreationParams
		{
			public Fsm fsm;

			public FsmState state;

			public Type actionType;

			public ActionTarget actionTarget;

			public UnityEngine.Object parameter;

			public FsmStateAction beforeAction;

			public Vector2 position;

			public ActionCreationParams()
			{
			}

			public ActionCreationParams(ActionCreationParams source)
			{
				fsm = source.fsm;
				state = source.state;
				actionType = source.actionType;
				actionTarget = source.actionTarget;
				parameter = source.parameter;
				beforeAction = source.beforeAction;
				position = source.position;
			}
		}

		public static void ShowObjectContextMenu(Fsm fsm, FsmState state, UnityEngine.Object obj, FsmStateAction beforeAction = null)
		{
			if (obj == null)
			{
				return;
			}
			Actions.BuildListIfNeeded();
			ActionCreationParams actionCreationParams = new ActionCreationParams
			{
				state = state,
				parameter = obj,
				beforeAction = beforeAction
			};
			GenericMenu menu = new GenericMenu();
			GameObject gameObject = obj as GameObject;
			if (gameObject != null)
			{
				if (EditorUtility.IsPersistent(gameObject))
				{
					AddMenuTitle(ref menu, Strings.Menu_Prefab_Actions);
					AddPrefabMenuItems(ref menu, actionCreationParams);
				}
				else
				{
					AddMenuTitle(ref menu, Strings.Menu_GameObject_Actions);
					AddTopLevelGameObjectMenuItems(ref menu, actionCreationParams);
					AddObjectMenuItems(ref menu, actionCreationParams, isSubMenu: true);
					UnityEngine.Component[] components = gameObject.GetComponents<UnityEngine.Component>();
					foreach (UnityEngine.Component parameter in components)
					{
						actionCreationParams.parameter = parameter;
						AddObjectMenuItems(ref menu, actionCreationParams, isSubMenu: true);
					}
				}
			}
			else
			{
				AddMenuTitle(ref menu, string.Format(Strings.Menu_Type_Actions, obj.GetType().Name));
				AddObjectMenuItems(ref menu, actionCreationParams);
			}
			if (menu.GetItemCount() == 2)
			{
				menu.AddDisabledItem(new GUIContent(Strings.Menu_No_Context_Actions_Found));
			}
			menu.ShowAsContext();
		}

		private static void AddMenuTitle(ref GenericMenu menu, string title)
		{
			menu.AddDisabledItem(new GUIContent(title));
			menu.AddSeparator("");
		}

		private static void AddPrefabMenuItems(ref GenericMenu menu, ActionCreationParams actionParams)
		{
			Type type = actionParams.parameter.GetType();
			foreach (Type item in ActionTargets.GetActionsSortedByCategory())
			{
				ActionCreationParams actionCreationParams = new ActionCreationParams(actionParams);
				foreach (ActionTarget actionTarget in ActionTargets.GetActionTargets(item))
				{
					if (actionTarget.AllowPrefabs && actionTarget.ObjectType.IsAssignableFrom(type))
					{
						actionCreationParams.actionType = item;
						actionCreationParams.actionTarget = actionTarget;
						menu.AddItem(new GUIContent(Labels.GetActionLabel(item)), on: false, AddAction, actionCreationParams);
					}
				}
			}
		}

		private static void AddTopLevelGameObjectMenuItems(ref GenericMenu menu, ActionCreationParams actionParams)
		{
			GameObject gameObject = actionParams.parameter as GameObject;
			if (!(gameObject == null))
			{
				PlayMakerFSM component = gameObject.GetComponent<PlayMakerFSM>();
				if (component != null)
				{
					ActionCreationParams userData = new ActionCreationParams(actionParams)
					{
						parameter = component,
						actionType = Actions.FindByName("StartFSM")
					};
					menu.AddItem(new GUIContent("Start FSM"), on: false, AddAction, userData);
				}
			}
		}

		private static void AddObjectMenuItems(ref GenericMenu menu, ActionCreationParams actionParams, bool isSubMenu = false)
		{
			Type type = actionParams.parameter.GetType();
			string text = (isSubMenu ? (Labels.StripNamespace(type.FullName) + "/") : "");
			List<Type> actionsSortedByCategory = ActionTargets.GetActionsSortedByCategory();
			foreach (Type item in actionsSortedByCategory)
			{
				ActionCreationParams actionCreationParams = new ActionCreationParams(actionParams);
				foreach (ActionTarget actionTarget in ActionTargets.GetActionTargets(item))
				{
					if (PinToTopOfMenu(item) && actionTarget.ObjectType.IsAssignableFrom(type))
					{
						actionCreationParams.actionType = item;
						actionCreationParams.actionTarget = actionTarget;
						menu.AddItem(new GUIContent(text + Labels.GetActionLabel(item)), on: false, AddAction, actionCreationParams);
					}
				}
			}
			if (menu.GetItemCount() > 2)
			{
				menu.AddSeparator(text);
			}
			foreach (Type item2 in actionsSortedByCategory)
			{
				ActionCreationParams actionCreationParams2 = new ActionCreationParams(actionParams);
				foreach (ActionTarget actionTarget2 in ActionTargets.GetActionTargets(item2))
				{
					if (!PinToTopOfMenu(item2) && actionTarget2.ObjectType.IsAssignableFrom(type))
					{
						actionCreationParams2.actionType = item2;
						actionCreationParams2.actionTarget = actionTarget2;
						string actionLabel = Labels.GetActionLabel(item2);
						string text2 = Actions.GetActionCategory(item2) + "/";
						menu.AddItem(new GUIContent(text + text2 + actionLabel), on: false, AddAction, actionCreationParams2);
					}
				}
			}
		}

		[Localizable(false)]
		private static bool PinToTopOfMenu(Type actionType)
		{
			List<string> list = new List<string> { "GetProperty", "SetProperty", "StartFSM", "ActivateGameObject" };
			string name = actionType.Name;
			return list.Contains(name);
		}

		private static void AddAction(object userdata)
		{
			ActionCreationParams actionCreationParams = (ActionCreationParams)userdata;
			FsmEditor.SelectAction(AddAction(actionCreationParams.state, actionCreationParams.actionType, actionCreationParams.actionTarget, actionCreationParams.parameter, actionCreationParams.beforeAction));
		}

		public static FsmStateAction AddAction(FsmState state, Type actionType, ActionTarget actionTarget, UnityEngine.Object targetObject = null, FsmStateAction beforeAction = null)
		{
			FsmStateAction fsmStateAction = state.InsertAction(actionType, beforeAction);
			if (actionTarget != null && !string.IsNullOrEmpty(actionTarget.FieldName))
			{
				string[] array = actionTarget.FieldName.Split(',');
				foreach (string text in array)
				{
					SetActionFieldValue(fsmStateAction, text.Trim(), targetObject);
				}
			}
			fsmStateAction.OnActionTargetInvoked(targetObject);
			FsmEditor.SaveActions(state);
			return fsmStateAction;
		}

		public static FsmStateAction AddAction(FsmState state, string actionTypeName, FsmStateAction beforeAction = null)
		{
			Type actionType = ActionData.GetActionType(actionTypeName);
			if (actionType == null)
			{
				Debug.LogError(string.Format(Strings.ActionUtility_AddAction_Missing_Action, actionTypeName));
				return null;
			}
			return state.InsertAction(actionType, beforeAction);
		}

		public static void SetOwnerDefault(Fsm fsm, FsmStateAction action, UnityEngine.Component component, string fieldName = "gameObject")
		{
			if (!(component == null))
			{
				SetOwnerDefault(fsm, action, component.gameObject, fieldName);
			}
		}

		public static void SetOwnerDefault(Fsm fsm, FsmStateAction action, GameObject targetGO, string fieldName = "gameObject")
		{
			FieldInfo field = action.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.Public);
			if (field != null && fsm.GameObject != targetGO)
			{
				field.SetValue(action, new FsmOwnerDefault
				{
					OwnerOption = OwnerDefaultOption.SpecifyGameObject,
					GameObject = targetGO
				});
			}
		}

		public static void SetActionFieldValue(FsmStateAction action, string fieldName, object value)
		{
			if (action == null)
			{
				Debug.LogError(Strings.Error_Action_is_null_);
				return;
			}
			FieldInfo field = action.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.Public);
			if (field != null)
			{
				if (field.FieldType.IsInstanceOfType(value))
				{
					field.SetValue(action, value);
				}
				else if (!TrySetValue(action, field, value))
				{
					Debug.LogError(string.Format(Strings.Error_Could_Not_Set_Action_Field_Value, fieldName));
				}
			}
			else
			{
				Debug.LogError(string.Format(Strings.Error_Could_Not_Find_Action_Field, fieldName));
			}
		}

		private static bool TrySetValue(FsmStateAction action, FieldInfo fieldInfo, object value)
		{
			object value2 = fieldInfo.GetValue(action);
			if (fieldInfo.FieldType.IsArray)
			{
				Type elementType = fieldInfo.FieldType.GetElementType();
				if (elementType == null)
				{
					return false;
				}
				value = TryConvertValue(elementType, value2, value);
				if (elementType.IsInstanceOfType(value))
				{
					Array array = Array.CreateInstance(elementType, 1);
					array.SetValue(value, 0);
					fieldInfo.SetValue(action, array);
					return true;
				}
				return false;
			}
			value = TryConvertValue(fieldInfo.FieldType, value2, value);
			if (fieldInfo.FieldType.IsInstanceOfType(value))
			{
				fieldInfo.SetValue(action, value);
				return true;
			}
			return false;
		}

		private static object TryConvertValue(Type fieldType, object currentValue, object value)
		{
			if (value == null)
			{
				return null;
			}
			Type type = value.GetType();
			if (fieldType == typeof(GameObject))
			{
				if (type.IsSubclassOf(typeof(UnityEngine.Component)))
				{
					return ((UnityEngine.Component)value).gameObject;
				}
			}
			else if (fieldType == typeof(FsmGameObject))
			{
				if (type == typeof(GameObject))
				{
					return new FsmGameObject(value as GameObject);
				}
				if (type.IsSubclassOf(typeof(UnityEngine.Component)))
				{
					return new FsmGameObject(((UnityEngine.Component)value).gameObject);
				}
			}
			else if (fieldType == typeof(FsmOwnerDefault))
			{
				if (type == typeof(GameObject))
				{
					return new FsmOwnerDefault
					{
						OwnerOption = OwnerDefaultOption.SpecifyGameObject,
						GameObject = (value as GameObject)
					};
				}
				if (type.IsSubclassOf(typeof(UnityEngine.Component)))
				{
					GameObject gameObject = ((UnityEngine.Component)value).gameObject;
					if (gameObject != FsmEditor.SelectedFsmGameObject)
					{
						return new FsmOwnerDefault
						{
							OwnerOption = OwnerDefaultOption.SpecifyGameObject,
							GameObject = gameObject
						};
					}
					return new FsmOwnerDefault();
				}
			}
			else
			{
				if (fieldType == typeof(FsmProperty))
				{
					FsmProperty fsmProperty = currentValue as FsmProperty;
					return new FsmProperty
					{
						TargetObject = new FsmObject
						{
							Value = (value as UnityEngine.Object)
						},
						setProperty = (fsmProperty?.setProperty ?? false)
					};
				}
				if (fieldType == typeof(FsmObject))
				{
					return new FsmObject
					{
						Value = (value as UnityEngine.Object)
					};
				}
				if (fieldType == typeof(FsmMaterial))
				{
					return new FsmMaterial
					{
						Value = (value as Material)
					};
				}
				if (fieldType == typeof(FsmTexture))
				{
					return new FsmTexture
					{
						Value = (value as Texture)
					};
				}
				if (fieldType == typeof(FsmEventTarget))
				{
					if (type == typeof(PlayMakerFSM))
					{
						return new FsmEventTarget
						{
							target = FsmEventTarget.EventTarget.FSMComponent,
							fsmComponent = (value as PlayMakerFSM)
						};
					}
					if (type == typeof(GameObject))
					{
						return new FsmEventTarget
						{
							target = FsmEventTarget.EventTarget.GameObject,
							gameObject = new FsmOwnerDefault
							{
								OwnerOption = OwnerDefaultOption.SpecifyGameObject,
								GameObject = (value as GameObject)
							}
						};
					}
				}
				else if (fieldType == typeof(FsmString))
				{
					if (type == typeof(PlayMakerFSM))
					{
						return new FsmString
						{
							Value = ((PlayMakerFSM)value).FsmName
						};
					}
					if (type == typeof(AnimationClip))
					{
						return new FsmString
						{
							Value = ((AnimationClip)value).name
						};
					}
				}
			}
			return value;
		}

		public static FsmStateAction AddPlayAnimationAction(Fsm targetFsm, FsmState state, AnimationClip anim, FsmStateAction beforeAction = null)
		{
			FsmStateAction fsmStateAction = AddAction(state, "HutongGames.PlayMaker.Actions.PlayAnimation", beforeAction);
			if (fsmStateAction == null)
			{
				return null;
			}
			if (!GameObjectHasAnimationClip(targetFsm.GameObject, anim.name) && Dialogs.YesNoDialog(Strings.ActionUtility_Add_Animation_Clip_to_GameObject))
			{
				AddAnimationClip(targetFsm.GameObject, anim);
			}
			FieldInfo field = fsmStateAction.GetType().GetField("animName", BindingFlags.Instance | BindingFlags.Public);
			if (field != null)
			{
				field.SetValue(fsmStateAction, new FsmString
				{
					Value = anim.name
				});
			}
			FsmEditor.SetFsmDirty(targetFsm, errorCheck: true);
			FsmEditor.SaveActions(targetFsm);
			return fsmStateAction;
		}

		public static void AddAnimationClip(GameObject go, AnimationClip anim)
		{
			if (!(go == null) && !(anim == null))
			{
				(go.GetComponent<Animation>() ?? go.AddComponent<Animation>()).AddClip(anim, anim.name);
			}
		}

		public static bool GameObjectHasAnimationClip(GameObject go, string clipName)
		{
			if (go == null || string.IsNullOrEmpty(clipName))
			{
				return false;
			}
			if (go.GetComponent<Animation>() == null)
			{
				return false;
			}
			AnimationClip[] animationClips = AnimationUtility.GetAnimationClips(go);
			foreach (AnimationClip animationClip in animationClips)
			{
				if (!(animationClip == null) && animationClip.name == clipName)
				{
					return true;
				}
			}
			return false;
		}

		public static FsmStateAction AddPlaySoundAction(Fsm targetFsm, FsmState state, AudioClip audioClip, FsmStateAction beforeAction = null)
		{
			FsmStateAction fsmStateAction = AddAction(state, "HutongGames.PlayMaker.Actions.PlaySound", beforeAction);
			if (fsmStateAction == null)
			{
				return null;
			}
			FieldInfo field = fsmStateAction.GetType().GetField("clip", BindingFlags.Instance | BindingFlags.Public);
			if (field != null)
			{
				field.SetValue(fsmStateAction, new FsmObject
				{
					Value = audioClip
				});
			}
			FsmEditor.SetFsmDirty(targetFsm, errorCheck: true);
			FsmEditor.SaveActions(targetFsm);
			return fsmStateAction;
		}
	}
}
