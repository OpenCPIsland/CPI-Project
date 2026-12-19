using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	internal static class FsmErrorChecker
	{
		public static Action OnChanged;

		private static GameObject gameObject;

		private static Fsm checkingFsm;

		private static FsmState checkingState;

		private static FsmStateAction checkingAction;

		private static string checkingParameter;

		private static bool ownerIsAsset;

		private static object[] attributes;

		private static readonly List<FsmError> FsmErrorList = new List<FsmError>();

		private static FsmEventTarget fsmEventTargetContext;

		private static FsmEventTarget fsmEventTargetContextGlobal;

		private static bool checkForErrors;

		private static Fsm checkFsm;

		private static readonly Dictionary<FsmState, string> stateTransitionErrors = new Dictionary<FsmState, string>();

		private static readonly Dictionary<FsmState, string> stateErrors = new Dictionary<FsmState, string>();

		private static readonly Dictionary<FsmStateAction, string> actionErrors = new Dictionary<FsmStateAction, string>();

		private static EditorCoroutine routine;

		public static bool CheckingForErrors { get; private set; }

		public static float CheckingForErrorsProgress { get; private set; }

		private static FsmError AddError(FsmError error)
		{
			foreach (FsmError fsmError in FsmErrorList)
			{
				if (fsmError.SameAs(error))
				{
					return error;
				}
			}
			FsmErrorList.Add(error);
			return error;
		}

		private static FsmError AddError(FsmState state, FsmStateAction action, string parameter, string error)
		{
			return AddError(new FsmError(state, action, parameter, error));
		}

		private static FsmError AddError(FsmState state, FsmTransition transition, string error)
		{
			return AddError(new FsmError(state, transition, error));
		}

		private static FsmError AddParameterError(string error)
		{
			return AddError(checkingState, checkingAction, checkingParameter, error);
		}

		private static FsmError AddRequiredFieldError()
		{
			FsmError fsmError = AddError(checkingState, checkingAction, checkingParameter, "Required Field: " + checkingParameter);
			fsmError.Type = FsmError.ErrorType.requiredField;
			return fsmError;
		}

		public static FsmError AddRuntimeError(string error)
		{
			return AddError(new FsmError
			{
				Fsm = FsmExecutionStack.ExecutingFsm,
				State = FsmExecutionStack.ExecutingState,
				Action = FsmExecutionStack.ExecutingAction,
				ErrorString = error,
				RuntimeError = true
			});
		}

		public static void Init()
		{
			ClearErrors();
			CheckForErrors();
		}

		public static void ClearErrors(bool deleteRuntimeErrors = true)
		{
			if (!Application.isPlaying && !deleteRuntimeErrors)
			{
				FsmErrorList.RemoveAll((FsmError x) => !x.RuntimeError);
			}
			else
			{
				FsmErrorList.Clear();
			}
			gameObject = null;
			checkingFsm = null;
			checkingState = null;
			checkingAction = null;
			checkingParameter = null;
			attributes = null;
			checkForErrors = false;
			checkFsm = null;
			fsmEventTargetContext = null;
			fsmEventTargetContextGlobal = null;
			ClearErrorStringCaches();
		}

		public static void Refresh()
		{
			CheckForErrors();
		}

		public static void CheckForErrors()
		{
			checkForErrors = true;
		}

		public static void CheckFsmForErrors(Fsm fsm, bool immediate = false)
		{
			if (fsm != null)
			{
				if (immediate)
				{
					ClearFsmErrors(fsm);
					DoCheckFsmForErrors(fsm);
				}
				else
				{
					checkFsm = fsm;
				}
			}
		}

		public static void Update()
		{
			if (SkipErrorCheck() || FsmEditor.NeedRepaint)
			{
				return;
			}
			if (checkForErrors)
			{
				if (routine != null)
				{
					routine.Stop();
				}
				CheckingForErrors = true;
				routine = EditorCoroutine.Start(DoCheckForErrors());
				FsmSelector.RefreshView();
			}
			else if (checkFsm != null)
			{
				ClearFsmErrors(checkFsm);
				DoCheckFsmForErrors(checkFsm);
				FsmSelector.RefreshView();
			}
			checkForErrors = false;
			checkFsm = null;
		}

		private static bool SkipErrorCheck()
		{
			if (FsmEditorSettings.EnableRealtimeErrorChecker && !PlayMakerFSM.ApplicationIsQuitting)
			{
				if (FsmEditorSettings.DisableErrorCheckerWhenPlaying)
				{
					return Application.isPlaying;
				}
				return false;
			}
			return true;
		}

		private static IEnumerator DoCheckForErrors()
		{
			int timeslice = FsmEditorSettings.ErrorCheckTimeslice;
			Stopwatch timer = Stopwatch.StartNew();
			long totalTime = 0L;
			int slices = 0;
			ClearErrors(deleteRuntimeErrors: false);
			int fsmCount = FsmEditor.FsmList.Count;
			int count = Templates.List.Count;
			float totalCount = (float)fsmCount + (float)count;
			for (int i = 0; i < FsmEditor.FsmList.Count; i++)
			{
				Fsm fsm = FsmEditor.FsmList[i];
				CheckingForErrorsProgress = (float)i / totalCount;
				DoCheckFsmForErrors(fsm);
				if (timer.ElapsedMilliseconds > timeslice)
				{
					timer = Stopwatch.StartNew();
					totalTime += timeslice;
					slices++;
					yield return null;
				}
			}
			for (int i = 0; i < Templates.List.Count; i++)
			{
				FsmTemplate fsmTemplate = Templates.List[i];
				if (!fsmTemplate.IsHidden())
				{
					CheckingForErrorsProgress = (float)(fsmCount + i) / totalCount;
					DoCheckFsmForErrors(fsmTemplate.fsm);
					if (timer.ElapsedMilliseconds > timeslice)
					{
						timer = Stopwatch.StartNew();
						totalTime += timeslice;
						slices++;
						yield return null;
					}
				}
			}
			_ = totalTime + timer.ElapsedMilliseconds;
			if (OnChanged != null)
			{
				OnChanged();
			}
			CheckingForErrors = false;
			FsmEditor.RepaintAll();
		}

		private static void DoCheckFsmForErrors(Fsm fsm)
		{
			if (fsm == null || fsm.OwnerObject == null)
			{
				return;
			}
			PlayMakerFSM playMakerFSM = fsm.Owner as PlayMakerFSM;
			if ((playMakerFSM != null && playMakerFSM.UsesTemplate) || !fsm.Initialized)
			{
				return;
			}
			try
			{
				checkingFsm = fsm;
				HashSet<string> hashSet = new HashSet<string>();
				FsmTransition[] globalTransitions = fsm.GlobalTransitions;
				foreach (FsmTransition fsmTransition in globalTransitions)
				{
					hashSet.Add(fsmTransition.EventName);
				}
				if (FsmEditorSettings.CheckForDuplicateTransitionEvent)
				{
					CheckForDuplicateGlobalTransitions(fsm);
				}
				FsmState[] states = fsm.States;
				foreach (FsmState fsmState in states)
				{
					fsmState.Fsm = fsm;
					fsmEventTargetContextGlobal = null;
					FsmStateAction[] actions = fsmState.Actions;
					foreach (FsmStateAction fsmStateAction in actions)
					{
						if (fsmStateAction.Enabled)
						{
							CheckActionForErrors(fsmState, fsmStateAction);
						}
					}
					CheckTransitionsForErrors(fsmState, hashSet);
					fsmState.HasErrors = StateHasErrors(fsmState);
				}
				fsm.HasErrors = FsmHasErrors(fsm);
				CheckActionReportForErrors();
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError(ex.ToString());
				throw;
			}
			FsmEditor.RepaintAll();
		}

		private static void ClearFsmErrors(Fsm fsm)
		{
			if (fsm.HasErrors)
			{
				FsmErrorList.RemoveAll((FsmError x) => x.Fsm == fsm);
				ClearErrorStringCaches();
				fsm.HasErrors = false;
			}
		}

		private static void ClearErrorStringCaches()
		{
			stateTransitionErrors.Clear();
			stateErrors.Clear();
			actionErrors.Clear();
		}

		[Localizable(false)]
		private static void CheckActionForErrors(FsmState state, FsmStateAction action)
		{
			if (action == null)
			{
				AddError(new FsmError(state, (FsmStateAction)null, Strings.FsmErrorChecker_MissingActionError));
				return;
			}
			action.Init(state);
			fsmEventTargetContext = null;
			string actionLabel = Labels.GetActionLabel(action);
			if (FsmEditorSettings.CheckForMissingActions && action is MissingAction)
			{
				AddError(new FsmError(state, action, Strings.FsmErrorChecker_StateHasMissingActionError));
				return;
			}
			if (FsmEditorSettings.CheckForObsoleteActions)
			{
				string obsoleteMessage = CustomAttributeHelpers.GetObsoleteMessage(action.GetType());
				if (!string.IsNullOrEmpty(obsoleteMessage))
				{
					AddError(new FsmError(state, action, "Obsolete: " + obsoleteMessage));
				}
			}
			Type type = action.GetType();
			FieldInfo[] fields = ActionData.GetFields(type);
			foreach (FieldInfo fieldInfo in fields)
			{
				if (CustomAttributeHelpers.HasAttribute<NoErrorCheckAttribute>(fieldInfo))
				{
					continue;
				}
				Type fieldType = fieldInfo.FieldType;
				object value = fieldInfo.GetValue(action);
				if (fieldType == typeof(FsmEventTarget))
				{
					FsmEventTarget fsmEventTarget = (FsmEventTarget)value;
					if (actionLabel == "Set Event Target")
					{
						fsmEventTargetContextGlobal = fsmEventTarget;
					}
					else
					{
						fsmEventTargetContext = fsmEventTarget;
					}
				}
				CheckActionParameter(state, action, fieldInfo);
			}
			string text = "";
			try
			{
				text = action.ErrorCheck();
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.Log("Bad ErrorCheck: " + type?.ToString() + "\n" + ex);
			}
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			if (!text.StartsWith("@"))
			{
				AddError(new FsmError(state, action, text));
				return;
			}
			int num = text.IndexOf(':');
			if (num > 1)
			{
				string parameter = text.Substring(1, num - 1);
				AddError(new FsmError(state, action, parameter, text.Substring(num + 1)));
			}
			else
			{
				AddError(new FsmError(state, action, text));
			}
		}

		private static void CheckActionParameter(FsmState state, FsmStateAction action, FieldInfo field)
		{
			if (state != null && action != null && !(field == null) && state.Fsm != null)
			{
				ownerIsAsset = FsmPrefabs.IsPersistent(state.Fsm.OwnerObject);
				gameObject = state.Fsm.GameObject;
				checkingFsm = state.Fsm;
				checkingState = state;
				checkingAction = action;
				checkingParameter = field.Name;
				Type fieldType = field.FieldType;
				object value = field.GetValue(action);
				attributes = CustomAttributeHelpers.GetCustomAttributes(field);
				CheckParameterType(fieldType, value);
			}
		}

		private static void CheckParameterType(Type type, object fieldValue)
		{
			if (type == null)
			{
				return;
			}
			if (type == typeof(FsmGameObject))
			{
				CheckFsmGameObjectParameter((FsmGameObject)fieldValue);
			}
			else if (type == typeof(FsmOwnerDefault))
			{
				CheckOwnerDefaultParameter((FsmOwnerDefault)fieldValue);
			}
			else if (type == typeof(GameObject))
			{
				CheckGameObjectParameter((GameObject)fieldValue);
			}
			else if (type == typeof(FsmEvent))
			{
				CheckFsmEventParameter((FsmEvent)fieldValue);
			}
			else if (type == typeof(FsmString))
			{
				CheckFsmStringParameter((FsmString)fieldValue);
			}
			else if (type == typeof(string))
			{
				CheckStringParameter((string)fieldValue);
			}
			else if (type.IsArray)
			{
				Array array = (Array)fieldValue;
				if (array != null)
				{
					Type elementType = type.GetElementType();
					for (int i = 0; i < array.Length; i++)
					{
						CheckParameterType(elementType, array.GetValue(i));
					}
				}
			}
			else
			{
				UnityEngine.Object obj = fieldValue as UnityEngine.Object;
				if (obj != null)
				{
					CheckObjectParameter(obj);
				}
			}
			if (type.IsSubclassOf(typeof(NamedVariable)))
			{
				if (!FsmEditorSettings.CheckForRequiredField || !IsRequiredField())
				{
					return;
				}
				if (fieldValue == null)
				{
					AddRequiredFieldError();
					return;
				}
				NamedVariable namedVariable = (NamedVariable)fieldValue;
				if ((namedVariable.UseVariable || IsVariableField()) && string.IsNullOrEmpty(namedVariable.Name))
				{
					AddRequiredFieldError();
				}
			}
			else if (type == typeof(FsmVar) && FsmEditorSettings.CheckForRequiredField && IsRequiredField())
			{
				FsmVar fsmVar = (FsmVar)fieldValue;
				if (fsmVar != null && fsmVar.useVariable && (fsmVar.NamedVar == null || fsmVar.NamedVar.IsNone))
				{
					AddRequiredFieldError();
				}
			}
		}

		private static void CheckFsmStringParameter(FsmString fsmString)
		{
			if (fsmString != null && !fsmString.UseVariable)
			{
				CheckStringParameter(fsmString.Value);
			}
		}

		private static void CheckStringParameter(string text)
		{
			if (FsmEditorSettings.CheckForRequiredField && string.IsNullOrEmpty(text) && IsRequiredField())
			{
				AddRequiredFieldError();
			}
		}

		private static void CheckFsmEventParameter(FsmEvent fsmEvent)
		{
			if (FsmEditorSettings.CheckForRequiredField && fsmEvent == null && IsRequiredField())
			{
				AddRequiredFieldError();
			}
			else if (FsmEditorSettings.CheckForEventNotUsed && !CustomAttributeHelpers.HasAttribute<EventNotSentAttribute>(attributes))
			{
				CheckForEventErrors(fsmEvent);
			}
		}

		private static void CheckForEventErrors(FsmEvent fsmEvent)
		{
			if (FsmEvent.IsNullOrEmpty(fsmEvent))
			{
				return;
			}
			FsmEventTarget fsmEventTarget = fsmEventTargetContextGlobal;
			if (fsmEventTargetContext != null)
			{
				fsmEventTarget = fsmEventTargetContext;
			}
			if (fsmEventTarget == null)
			{
				fsmEventTarget = new FsmEventTarget();
			}
			Fsm fsmTarget = Events.GetFsmTarget(checkingFsm, fsmEventTarget);
			switch (fsmEventTarget.target)
			{
			case FsmEventTarget.EventTarget.Self:
				if (checkingState != null && !Events.FsmStateRespondsToEvent(checkingState, fsmEvent))
				{
					FsmError fsmError = AddParameterError(Strings.FsmErrorChecker_InvalidEventError);
					fsmError.Type = FsmError.ErrorType.missingTransitionEvent;
					fsmError.info = fsmEvent.Name;
				}
				break;
			case FsmEventTarget.EventTarget.GameObject:
				break;
			case FsmEventTarget.EventTarget.GameObjectFSM:
				break;
			case FsmEventTarget.EventTarget.FSMComponent:
				if (fsmTarget != null && !Events.FsmRespondsToEvent(fsmTarget, fsmEvent))
				{
					AddParameterError(Strings.FsmErrorChecker_TargetFsmMissingEventError);
				}
				break;
			case FsmEventTarget.EventTarget.BroadcastAll:
				CheckGlobalEvent(fsmEvent);
				break;
			}
		}

		private static void CheckGlobalEvent(FsmEvent fsmEvent)
		{
			if (!FsmEvent.IsEventGlobal(fsmEvent.Name))
			{
				FsmEvent.SetEventIsGlobal(fsmEvent.Name);
			}
		}

		private static void CheckOwnerDefaultParameter(FsmOwnerDefault ownerDefault)
		{
			if (ownerDefault == null)
			{
				ownerDefault = new FsmOwnerDefault();
			}
			if (ownerDefault.OwnerOption == OwnerDefaultOption.UseOwner)
			{
				CheckBaseGameObject(gameObject);
			}
			else
			{
				CheckFsmGameObjectParameter(ownerDefault.GameObject);
			}
		}

		private static void CheckFsmGameObjectParameter(FsmGameObject fsmGameObject)
		{
			if (fsmGameObject == null)
			{
				fsmGameObject = new FsmGameObject(string.Empty);
			}
			if (fsmGameObject.UseVariable)
			{
				if (FsmEditorSettings.CheckForRequiredField && string.IsNullOrEmpty(fsmGameObject.Name) && IsRequiredField())
				{
					AddRequiredFieldError();
				}
				else
				{
					CheckBaseGameObject(fsmGameObject.Value);
				}
			}
			else if (FsmEditorSettings.CheckForRequiredField && fsmGameObject.Value == null && IsRequiredField())
			{
				AddRequiredFieldError();
			}
			else
			{
				CheckBaseGameObject(fsmGameObject.Value);
			}
		}

		private static void CheckPrefabRestrictions(GameObject go)
		{
			if (!(go == null) && ownerIsAsset && !EditorUtility.IsPersistent(go))
			{
				AddParameterError(Strings.FsmErrorChecker_PrefabReferencingSceneObjectError);
			}
		}

		private static void CheckGameObjectParameter(GameObject go)
		{
			if (go == null)
			{
				if (FsmEditorSettings.CheckForRequiredField && IsRequiredField())
				{
					AddRequiredFieldError();
				}
			}
			else
			{
				CheckBaseGameObject(go);
			}
		}

		private static void CheckBaseGameObject(GameObject go)
		{
			if (!(go == null))
			{
				if (FsmEditorSettings.CheckForRequiredComponent)
				{
					CheckForRequiredComponents(go);
				}
				if (FsmEditorSettings.CheckForPrefabRestrictions)
				{
					CheckPrefabRestrictions(go);
				}
			}
		}

		private static void CheckForRequiredComponents(GameObject go)
		{
			if (!FsmEditorSettings.CheckForRequiredComponent || go == null)
			{
				return;
			}
			object[] array = attributes;
			for (int i = 0; i < array.Length; i++)
			{
				if ((Attribute)array[i] is CheckForComponentAttribute checkForComponentAttribute)
				{
					CheckGameObjectHasComponent(go, checkForComponentAttribute.Type0);
					CheckGameObjectHasComponent(go, checkForComponentAttribute.Type1);
					CheckGameObjectHasComponent(go, checkForComponentAttribute.Type2);
				}
			}
		}

		private static void CheckGameObjectHasComponent(GameObject go, Type component)
		{
			if (!(go == null) && !(component == null) && go.GetComponent(component) == null)
			{
				FsmError fsmError = AddParameterError(Strings.FsmErrorChecker_RequiresComponentError + Labels.StripUnityEngineNamespace(component.ToString()) + " Component!");
				fsmError.Type = FsmError.ErrorType.missingRequiredComponent;
				fsmError.GameObject = go;
				fsmError.ObjectType = component;
			}
		}

		private static void CheckObjectParameter(UnityEngine.Object unityObject)
		{
		}

		private static bool IsRequiredField()
		{
			object[] array = attributes;
			for (int i = 0; i < array.Length; i++)
			{
				if (((Attribute)array[i]) is RequiredFieldAttribute)
				{
					return true;
				}
			}
			return false;
		}

		private static bool IsVariableField()
		{
			object[] array = attributes;
			for (int i = 0; i < array.Length; i++)
			{
				if ((Attribute)array[i] is UIHintAttribute { Hint: UIHint.Variable })
				{
					return true;
				}
			}
			return false;
		}

		private static void CheckForDuplicateGlobalTransitions(Fsm fsm)
		{
			List<string> list = new List<string>();
			FsmTransition[] globalTransitions = fsm.GlobalTransitions;
			foreach (FsmTransition fsmTransition in globalTransitions)
			{
				if (list.Contains(fsmTransition.EventName))
				{
					AddError(fsm.GetState(fsmTransition.ToState), fsmTransition, "Duplicate global transition: " + fsmTransition.EventName + "\nThe duplicate transition will never be triggered.");
				}
				list.Add(fsmTransition.EventName);
			}
		}

		private static void CheckTransitionsForErrors(FsmState state, HashSet<string> globalEvents)
		{
			List<string> list = new List<string>();
			FsmTransition[] transitions = state.Transitions;
			foreach (FsmTransition fsmTransition in transitions)
			{
				if (FsmEditorSettings.CheckForTransitionHiddenByGlobalTransition && globalEvents.Contains(fsmTransition.EventName))
				{
					AddError(state, fsmTransition, "A state transition uses the same event as a global transition: " + fsmTransition.EventName + "\nThe state transition will never be triggered.");
				}
				if (FsmEditorSettings.CheckForTransitionMissingEvent && string.IsNullOrEmpty(fsmTransition.EventName))
				{
					AddError(state, fsmTransition, Strings.FsmErrorChecker_TransitionMissingEventError);
				}
				if (FsmEditorSettings.CheckForDuplicateTransitionEvent && list.Contains(fsmTransition.EventName))
				{
					AddError(state, fsmTransition, "The state has duplicate transition events: " + fsmTransition.EventName + "\nThe first transition will be triggered, the others will never be triggered.");
				}
				if (!string.IsNullOrEmpty(fsmTransition.EventName))
				{
					list.Add(fsmTransition.EventName);
				}
				if (FsmEditorSettings.CheckForTransitionMissingTarget && string.IsNullOrEmpty(fsmTransition.ToState) && !FsmEventManager.IsOutputEvent(state.Fsm, fsmTransition.FsmEvent))
				{
					AddError(state, fsmTransition, "Transition missing target state: " + fsmTransition.EventName);
				}
				if (state.Fsm != null)
				{
					FsmEvent fsmEvent = fsmTransition.FsmEvent;
					if (fsmEvent != null && fsmEvent.IsSystemEvent)
					{
						CheckSystemEventsForErrors(state, fsmTransition, fsmEvent);
					}
				}
			}
		}

		[Localizable(false)]
		private static void CheckSystemEventsForErrors(FsmState state, FsmTransition transition, FsmEvent fsmEvent)
		{
			GameObject gameObject = state.Fsm.GameObject;
			if (gameObject == null)
			{
				return;
			}
			if (FsmEditorSettings.CheckForMouseEventErrors && fsmEvent.Name.Contains("MOUSE") && gameObject.GetComponent<Collider>() == null && gameObject.GetComponent<Collider2D>() == null)
			{
				AddError(state, transition, Strings.FsmErrorChecker_MouseEventsNeedCollider);
			}
			if ((FsmEditorSettings.CheckForCollisionEventErrors && fsmEvent.Name.Contains("COLLISION")) || fsmEvent.Name.Contains("TRIGGER"))
			{
				if (fsmEvent.Name.Contains("2D"))
				{
					if (gameObject.GetComponent<Collider2D>() == null && gameObject.GetComponent<Rigidbody2D>() == null)
					{
						AddError(state, transition, Strings.FsmErrorChecker_CollisionEventsNeedCollider2D);
					}
				}
				else if (gameObject.GetComponent<Collider>() == null && gameObject.GetComponent<Rigidbody>() == null)
				{
					AddError(state, transition, Strings.FsmErrorChecker_CollisionEventsNeedCollider);
				}
			}
			if (FsmEditorSettings.CheckForCollisionEventErrors && fsmEvent.Name.Contains("CONTROLLER COLLIDER") && gameObject.GetComponent<CharacterController>() == null)
			{
				AddError(state, transition, Strings.FsmErrorChecker_ControllerCollisionEventsNeedController);
			}
		}

		private static void CheckActionReportForErrors()
		{
			foreach (ActionReport actionReport in ActionReport.ActionReportList)
			{
				if (actionReport.isError && actionReport.actionIndex < actionReport.state.Actions.Length)
				{
					AddError(actionReport.state, actionReport.state.Actions[actionReport.actionIndex], actionReport.parameter, actionReport.logText);
				}
			}
		}

		public static List<FsmError> GetErrors()
		{
			SanityCheckErrorList();
			return FsmErrorList;
		}

		public static FsmError FindError(FsmError error)
		{
			foreach (FsmError fsmError in FsmErrorList)
			{
				if (fsmError.SameAs(error))
				{
					return fsmError;
				}
			}
			return null;
		}

		public static int CountAllErrors()
		{
			return FsmErrorList.Count;
		}

		public static int CountSetupErrors()
		{
			int num = 0;
			foreach (FsmError fsmError in FsmErrorList)
			{
				if (!fsmError.RuntimeError)
				{
					num++;
				}
			}
			return num;
		}

		public static int CountRuntimeErrors()
		{
			int num = 0;
			foreach (FsmError fsmError in FsmErrorList)
			{
				if (fsmError.RuntimeError)
				{
					num++;
				}
			}
			return num;
		}

		public static int CountFsmErrors(Fsm fsm)
		{
			int num = 0;
			foreach (FsmError fsmError in FsmErrorList)
			{
				if (fsmError.Fsm == fsm)
				{
					num++;
				}
			}
			return num;
		}

		public static int CountStateErrors(FsmState state)
		{
			int num = 0;
			foreach (FsmError fsmError in FsmErrorList)
			{
				if (fsmError.State == state)
				{
					num++;
				}
			}
			return num;
		}

		public static int CountActionErrors(FsmStateAction action)
		{
			int num = 0;
			foreach (FsmError fsmError in FsmErrorList)
			{
				if (fsmError.Action == action)
				{
					num++;
				}
			}
			return num;
		}

		public static List<FsmError> GetParameterErrors(FsmStateAction action, string parameter)
		{
			List<FsmError> list = new List<FsmError>();
			foreach (FsmError fsmError in FsmErrorList)
			{
				if (fsmError.Action == action && fsmError.Parameter == parameter)
				{
					list.Add(fsmError);
				}
			}
			return list;
		}

		public static string GetStateTransitionErrors(FsmState state)
		{
			if (!stateTransitionErrors.TryGetValue(state, out var value))
			{
				value = "State Has Errors:\n\n";
				foreach (FsmError fsmError in FsmErrorList)
				{
					if (fsmError.State == state && fsmError.Transition != null)
					{
						value = value + fsmError.ErrorString + "\n\n";
					}
				}
				value = value.TrimEnd();
				stateTransitionErrors.Add(state, value);
			}
			return value;
		}

		public static string GetStateErrors(FsmState state)
		{
			if (!stateErrors.TryGetValue(state, out var value))
			{
				value = "";
				FsmStateAction fsmStateAction = null;
				foreach (FsmError fsmError in FsmErrorList)
				{
					if (fsmError.State != state)
					{
						continue;
					}
					if (fsmStateAction != fsmError.Action)
					{
						if (fsmStateAction != null)
						{
							value += "\n";
						}
						fsmStateAction = fsmError.Action;
						value = value + Labels.GetActionLabel(fsmError.Action) + "\n";
					}
					value = value + fsmError.ErrorString + "\n";
				}
				value = value.TrimEnd();
				stateErrors.Add(state, value);
			}
			return value;
		}

		public static string GetActionErrors(FsmStateAction action)
		{
			if (!actionErrors.TryGetValue(action, out var value))
			{
				value = "";
				foreach (FsmError fsmError in FsmErrorList)
				{
					if (fsmError.Action == action)
					{
						value = value + fsmError.ErrorString + "\n";
					}
				}
				value = value.TrimEnd();
				actionErrors.Add(action, value);
			}
			return value;
		}

		public static List<string> GetRuntimeErrors(FsmStateAction action)
		{
			List<string> list = new List<string>();
			foreach (FsmError fsmError in FsmErrorList)
			{
				if (fsmError.RuntimeError && fsmError.Action == action)
				{
					list.Add(fsmError.ErrorString);
				}
			}
			return list;
		}

		public static bool FsmHasErrors(Fsm fsm)
		{
			foreach (FsmError fsmError in FsmErrorList)
			{
				if (fsmError.Fsm == fsm)
				{
					return true;
				}
			}
			return false;
		}

		public static bool StateHasErrors(FsmState state)
		{
			foreach (FsmError fsmError in FsmErrorList)
			{
				if (fsmError.State == state)
				{
					return true;
				}
			}
			return false;
		}

		public static bool StateHasActionErrors(FsmState state)
		{
			foreach (FsmError fsmError in FsmErrorList)
			{
				if (fsmError.State == state && fsmError.Action != null)
				{
					return true;
				}
			}
			return false;
		}

		public static bool ActionHasErrors(FsmStateAction action)
		{
			foreach (FsmError fsmError in FsmErrorList)
			{
				if (fsmError.Action == action)
				{
					return true;
				}
			}
			return false;
		}

		public static void SanityCheckErrorList()
		{
			FsmErrorList.RemoveAll((FsmError x) => x == null || x.Fsm == null || x.Fsm.OwnerObject == null);
		}
	}
}
