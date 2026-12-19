using System;
using System.Collections.Generic;
using System.ComponentModel;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	[Serializable]
	[Localizable(false)]
	public class FsmSelection
	{
		[SerializeField]
		private EntityId fsmComponentID;

		[NonSerialized]
		private PlayMakerFSM fsmComponent;

		[SerializeField]
		private FsmTemplate fsmTemplate;

		[SerializeField]
		private string stateName;

		[SerializeField]
		private List<string> stateNames;

		[SerializeField]
		private int transitionIndex;

		[SerializeField]
		private Vector2 scrollPosition;

		[SerializeField]
		private float zoom;

		[NonSerialized]
		private Fsm subFsm;

		[NonSerialized]
		private FsmState activeState;

		[NonSerialized]
		private List<FsmState> states;

		[NonSerialized]
		private FsmTransition activeTransition;

		public static FsmSelection None => new FsmSelection(null);

		private bool idIsValid => fsmComponentID.IsValid();

		public PlayMakerFSM FsmComponent
		{
			get
			{
				if (fsmComponent == null && idIsValid)
				{
					fsmComponent = EditorUtility.EntityIdToObject(fsmComponentID) as PlayMakerFSM;
				}
				return fsmComponent;
			}
		}

		public bool IsOrphaned
		{
			get
			{
				if (ActiveFsm != null)
				{
					if (!FsmEditor.FsmComponentList.Contains(ActiveFsmComponent))
					{
						return !ActiveFsm.UsedInTemplate;
					}
					return false;
				}
				return true;
			}
		}

		public bool IsGameObjectNull
		{
			get
			{
				if (ActiveFsm != null && ActiveFsmTemplate == null)
				{
					return ActiveFsmGameObject == null;
				}
				return false;
			}
		}

		public PlayMakerFSM ActiveFsmComponent => FsmComponent;

		public FsmTemplate ActiveFsmTemplate => fsmTemplate;

		public Fsm ActiveFsm
		{
			get
			{
				if (subFsm != null)
				{
					return subFsm;
				}
				if (FsmComponent != null)
				{
					return FsmComponent.Fsm;
				}
				if (!(fsmTemplate != null))
				{
					return null;
				}
				return fsmTemplate.fsm;
			}
			private set
			{
				subFsm = null;
				fsmTemplate = null;
				fsmComponent = null;
				if (value != null)
				{
					if (value.IsSubFsm)
					{
						subFsm = value;
					}
					if (value.UsedInTemplate != null)
					{
						fsmTemplate = value.UsedInTemplate;
					}
					else
					{
						fsmComponent = value.Owner as PlayMakerFSM;
						if (fsmComponent != null)
						{
							fsmComponentID = fsmComponent.GetEntityId();
						}
						else
						{
							ClearId();
						}
					}
				}
				activeState = ((ActiveFsm != null) ? ActiveFsm.GetState(stateName) : null);
				activeTransition = ((activeState != null) ? activeState.GetTransition(transitionIndex) : null);
			}
		}

		public FsmState ActiveState
		{
			get
			{
				if (ActiveFsm == null)
				{
					activeState = null;
				}
				else if (activeState == null && stateName != null)
				{
					activeState = ActiveFsm.GetState(stateName);
				}
				return activeState;
			}
			private set
			{
				if (ActiveFsm != null)
				{
					stateName = value?.Name;
					activeState = ActiveFsm.GetState(stateName);
				}
			}
		}

		public FsmTransition ActiveTransition
		{
			get
			{
				return activeTransition;
			}
			set
			{
				activeTransition = value;
				if (ActiveState != null)
				{
					transitionIndex = ActiveState.GetTransitionIndex(value);
				}
				else
				{
					transitionIndex = -1;
				}
			}
		}

		public List<string> StateNames => stateNames ?? (stateNames = new List<string>());

		public List<FsmState> States
		{
			get
			{
				if (states == null)
				{
					states = new List<FsmState>();
					if (ActiveFsm != null)
					{
						foreach (string stateName in StateNames)
						{
							states.Add(ActiveFsm.GetState(stateName));
						}
					}
				}
				return states;
			}
		}

		public string ActiveFsmName
		{
			get
			{
				if (ActiveFsm != null)
				{
					return ActiveFsm.Name;
				}
				return null;
			}
		}

		public MonoBehaviour ActiveFsmOwner
		{
			get
			{
				if (ActiveFsm != null)
				{
					return ActiveFsm.Owner;
				}
				return null;
			}
		}

		public GameObject ActiveFsmGameObject
		{
			get
			{
				if (ActiveFsm != null)
				{
					return ActiveFsm.GameObject;
				}
				return null;
			}
		}

		public string ActiveFsmGameObjectName
		{
			get
			{
				if (!(ActiveFsmGameObject == null))
				{
					return ActiveFsmGameObject.name;
				}
				return "None";
			}
		}

		public Vector2 ScrollPosition
		{
			get
			{
				return scrollPosition;
			}
			set
			{
				scrollPosition = value;
			}
		}

		public float Zoom
		{
			get
			{
				return zoom;
			}
			set
			{
				zoom = value;
			}
		}

		private void ClearId()
		{
			fsmComponentID = EntityId.None;
		}

		public void ClearCaches()
		{
			subFsm = null;
			activeState = null;
			states = null;
			activeTransition = null;
		}

		public FsmSelection(Fsm fsm)
		{
			ActiveFsm = fsm;
			Zoom = 1f;
			if (fsm != null)
			{
				FsmState fsmState = (ActiveState = fsm.GetState(fsm.StartState));
				states = new List<FsmState> { ActiveState };
				stateNames = new List<string> { fsm.StartState };
				ScrollPosition = ((fsmState != null) ? new Vector2(fsmState.Position.x - 100f, fsmState.Position.y - 175f) : Vector2.zero);
			}
		}

		public void Update()
		{
			if (activeState != null)
			{
				stateName = activeState.Name;
			}
			if (states == null)
			{
				return;
			}
			states.RemoveAll((FsmState x) => x == null);
			stateNames = new List<string>();
			foreach (FsmState state in states)
			{
				stateNames.Add(state.Name);
			}
		}

		public bool IsFor(Fsm testFsm)
		{
			if (testFsm == null)
			{
				return false;
			}
			if (testFsm.IsSubFsm)
			{
				return subFsm == testFsm;
			}
			if (!(fsmTemplate != null) || !(testFsm.UsedInTemplate == fsmTemplate))
			{
				if (FsmComponent != null)
				{
					return testFsm.Owner == FsmComponent;
				}
				return false;
			}
			return true;
		}

		public List<FsmState> SelectStates(List<FsmState> stateSelection, bool add = false, bool subtract = false)
		{
			if (ActiveFsm == null)
			{
				return null;
			}
			if (!add && !subtract)
			{
				DeselectAll();
			}
			foreach (FsmState item in stateSelection)
			{
				if (item == null)
				{
					continue;
				}
				FsmState state = ActiveFsm.GetState(item.Name);
				if (state != null)
				{
					if (!subtract)
					{
						AddState(state);
					}
					else
					{
						RemoveState(state);
					}
				}
			}
			ActiveTransition = null;
			return States;
		}

		public List<FsmState> SelectAllStates()
		{
			if (ActiveFsm == null)
			{
				return null;
			}
			DeselectStates();
			FsmState[] array = ActiveFsm.States;
			foreach (FsmState state in array)
			{
				AddState(state);
			}
			return States;
		}

		public FsmState SelectState(FsmState state, bool add = false, bool subtract = false)
		{
			if (ActiveFsm == null)
			{
				return null;
			}
			if (state == null)
			{
				if (!add && !subtract)
				{
					DeselectAll();
				}
				return null;
			}
			state = ActiveFsm.GetState(state.Name);
			if (state == null)
			{
				return null;
			}
			if (state.Fsm != ActiveFsm)
			{
				UnityEngine.Debug.LogError("state.Fsm != ActiveFsm");
				return null;
			}
			if (add)
			{
				AddState(state);
			}
			else if (subtract)
			{
				RemoveState(state);
			}
			else
			{
				if (!States.Contains(state))
				{
					DeselectAll();
				}
				AddState(state);
			}
			ActiveTransition = null;
			if (!Application.isPlaying && ActiveFsm != null)
			{
				ActiveFsm.EditState = state;
			}
			FsmEditor.Repaint();
			return state;
		}

		public void AddState(FsmState state)
		{
			if (state != null)
			{
				ActiveState = state;
				if (!States.Contains(state))
				{
					States.Add(state);
					StateNames.Add(state.Name);
				}
				FsmEditor.StateInspector.Reset();
				FsmEditor.StateInspector.ResetScrollPosition();
			}
		}

		public void RemoveState(FsmState state)
		{
			if (state != null)
			{
				States.Remove(state);
				StateNames.Remove(state.Name);
				ActiveState = null;
				ActiveTransition = null;
			}
		}

		public void DeselectAll()
		{
			DeselectStates();
		}

		public void DeselectStates()
		{
			ActiveState = null;
			ActiveTransition = null;
			States.Clear();
			StateNames.Clear();
			ActiveFsm.EditState = null;
			FsmEditor.InvalidatePixelCache();
		}

		public FsmTransition SelectTransition(FsmTransition transition)
		{
			if (ActiveState == null)
			{
				return null;
			}
			ActiveTransition = transition;
			return transition;
		}

		public void SelectActiveFsmGameObject()
		{
			if (!(ActiveFsmGameObject == null) && !(Selection.activeGameObject == ActiveFsmGameObject))
			{
				Selection.activeGameObject = ActiveFsmGameObject;
			}
		}

		public bool Contains(FsmState testState)
		{
			if (activeState != testState)
			{
				return States.Contains(testState);
			}
			return true;
		}

		public bool Contains(FsmTransition testTransition)
		{
			return ActiveTransition == testTransition;
		}

		public void SanityCheck()
		{
			if (fsmComponent != null && subFsm == null)
			{
				PlayMakerFSM[] components = fsmComponent.gameObject.GetComponents<PlayMakerFSM>();
				foreach (PlayMakerFSM playMakerFSM in components)
				{
					if (fsmComponent == playMakerFSM)
					{
						ActiveFsm = playMakerFSM.Fsm;
						fsmComponent = playMakerFSM;
						break;
					}
				}
			}
			else if (fsmTemplate != null)
			{
				ActiveFsm = fsmTemplate.fsm;
			}
			if (ActiveFsm != null)
			{
				FsmState[] array = ActiveFsm.States;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Fsm = ActiveFsm;
				}
				activeState = ActiveFsm.GetState(stateName);
				if (activeState == null)
				{
					stateName = null;
				}
				states = new List<FsmState>();
				foreach (string stateName in StateNames)
				{
					FsmState state = ActiveFsm.GetState(stateName);
					if (state != null)
					{
						states.Add(state);
					}
				}
			}
			else
			{
				activeState = null;
				states = new List<FsmState>();
			}
			activeTransition = ((activeState != null) ? activeState.GetTransition(transitionIndex) : null);
			if (!FsmEditor.FsmContainsState(ActiveFsm, activeState))
			{
				activeState = null;
			}
			if (!FsmEditor.StateContainsTransition(activeState, activeTransition))
			{
				activeTransition = null;
			}
		}

		public static Fsm FindFsmOnGameObject(GameObject go)
		{
			if (go == null)
			{
				return null;
			}
			PlayMakerFSM component = go.GetComponent<PlayMakerFSM>();
			if (!(component == null))
			{
				return component.Fsm;
			}
			return null;
		}

		public static PlayMakerFSM FindFsmComponentOnGameObject(GameObject go)
		{
			if (go == null)
			{
				return null;
			}
			return go.GetComponent<PlayMakerFSM>();
		}

		public static Fsm FindFsmOnGameObject(GameObject go, string name)
		{
			if (go == null)
			{
				return null;
			}
			if (string.IsNullOrEmpty(name))
			{
				name = "FSM";
			}
			PlayMakerFSM[] components = go.GetComponents<PlayMakerFSM>();
			foreach (PlayMakerFSM playMakerFSM in components)
			{
				if (playMakerFSM.name == name)
				{
					return playMakerFSM.Fsm;
				}
			}
			return null;
		}

		public static bool GameObjectHasFSM(GameObject go)
		{
			if (go == null)
			{
				return false;
			}
			for (int i = 0; i < FsmEditor.FsmComponentList.Count; i++)
			{
				PlayMakerFSM playMakerFSM = FsmEditor.FsmComponentList[i];
				if (playMakerFSM != null && playMakerFSM.gameObject == go)
				{
					return true;
				}
			}
			return false;
		}

		public static int GetFsmCount(GameObject go)
		{
			int num = 0;
			foreach (PlayMakerFSM fsmComponent in FsmEditor.FsmComponentList)
			{
				if (fsmComponent != null && fsmComponent.gameObject == go)
				{
					num++;
				}
			}
			return num;
		}
	}
}
