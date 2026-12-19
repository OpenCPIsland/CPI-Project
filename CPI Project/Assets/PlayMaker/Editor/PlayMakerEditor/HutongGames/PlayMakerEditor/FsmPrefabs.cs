using System;
using System.Collections.Generic;
using System.ComponentModel;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	[Localizable(false)]
	public static class FsmPrefabs
	{
		private static readonly Dictionary<string, bool> assetHasPlayMakerFSMLookup = new Dictionary<string, bool>();

		public static void LoadUsedPrefabs()
		{
			foreach (Fsm fsm in FsmEditor.FsmList)
			{
				if (!(fsm.Owner == null) && PrefabUtility.GetPrefabAssetType(fsm.Owner) != PrefabAssetType.NotAPrefab)
				{
					PrefabUtility.GetCorrespondingObjectFromSource(fsm.Owner);
				}
			}
		}

		[Localizable(false)]
		public static bool IsModifiedPrefabInstance(Fsm fsm)
		{
			if (fsm == null || fsm.Owner == null)
			{
				return false;
			}
			if (!PrefabUtility.IsPartOfPrefabInstance(fsm.Owner))
			{
				return false;
			}
			return GUIHelpers.GetSerializedObject(fsm.Owner).FindProperty("fsm").prefabOverride;
		}

		public static void UpdateIsModifiedPrefabInstance(Fsm fsm)
		{
			if (fsm != null && !(fsm.Owner == null))
			{
				fsm.IsModifiedPrefabInstance = IsModifiedPrefabInstance(fsm);
			}
		}

		public static bool ShouldModify(Fsm fsm)
		{
			if (fsm == null || fsm.Owner == null)
			{
				return false;
			}
			if (!PrefabUtility.IsPartOfAnyPrefab(fsm.Owner))
			{
				return true;
			}
			return IsModifiedPrefabInstance(fsm);
		}

		public static bool IsPersistent(UnityEngine.Object obj)
		{
			if (obj != null)
			{
				return EditorUtility.IsPersistent(obj);
			}
			return false;
		}

		public static bool IsPartOfAnyPrefab(Fsm fsm)
		{
			if (fsm == null || fsm.Owner == null)
			{
				return false;
			}
			return PrefabUtility.IsPartOfAnyPrefab(fsm.Owner);
		}

		public static bool IsPrefab(Fsm fsm)
		{
			if (fsm != null)
			{
				return IsPrefab(fsm.Owner);
			}
			return false;
		}

		public static bool IsPrefabOrPreview(UnityEngine.Object obj)
		{
			if (IsPrefab(obj))
			{
				return true;
			}
			PlayMakerFSM playMakerFSM = obj as PlayMakerFSM;
			if (playMakerFSM == null)
			{
				return false;
			}
			return IsPrefabPreview(playMakerFSM.Fsm);
		}

		public static bool IsPrefab(UnityEngine.Object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (obj as FsmTemplate != null)
			{
				return false;
			}
			return PrefabUtility.IsPartOfPrefabAsset(obj);
		}

		public static bool IsAddedComponentOverride(Fsm fsm)
		{
			if (fsm == null || fsm.Owner == null)
			{
				return false;
			}
			return PrefabUtility.IsAddedComponentOverride(fsm.Owner);
		}

		public static bool IsPersistent(Fsm fsm)
		{
			if (fsm == null)
			{
				return false;
			}
			if (!fsm.UsedInTemplate)
			{
				return IsPrefab(fsm);
			}
			return true;
		}

		public static bool IsNonAssetPrefabInstance(Fsm fsm)
		{
			if (fsm == null || fsm.Owner == null)
			{
				return false;
			}
			return PrefabUtility.IsPartOfNonAssetPrefabInstance(fsm.Owner);
		}

		public static bool IsPrefabInstance(Fsm fsm)
		{
			if (fsm == null || fsm.Owner == null)
			{
				return false;
			}
			return PrefabUtility.IsPartOfPrefabInstance(fsm.Owner);
		}

		public static bool IsPrefabPreview(Fsm fsm)
		{
			if (fsm == null || fsm.Owner == null)
			{
				return false;
			}
			PrefabStage currentPrefabStage = PrefabStageUtility.GetCurrentPrefabStage();
			if (currentPrefabStage == null)
			{
				return false;
			}
			return currentPrefabStage.IsPartOfPrefabContents(fsm.GameObject);
		}

		public static bool IsFsmInstanceOfPrefab(Fsm fsm, Fsm prefab)
		{
			Debug.LogWarning("Obsolete!");
			return false;
		}

		public static void BuildAssetsWithPlayMakerFSMsList()
		{
			assetHasPlayMakerFSMLookup.Clear();
		}

		public static bool AssetHasPlayMakerFSM(string guid)
		{
			if (assetHasPlayMakerFSMLookup.TryGetValue(guid, out var value))
			{
				return value;
			}
			string text = AssetDatabase.GUIDToAssetPath(guid);
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			foreach (Fsm fsm in FsmEditor.FsmList)
			{
				if (string.Compare(AssetDatabase.GetAssetPath(fsm.OwnerObject), text, StringComparison.OrdinalIgnoreCase) == 0)
				{
					value = true;
					break;
				}
			}
			assetHasPlayMakerFSMLookup.Add(guid, value);
			return value;
		}

		public static bool StateExistsInPrefabParent(FsmState state)
		{
			Debug.LogWarning("Obsolete!");
			return false;
		}

		public static bool ShouldDisconnectPrefabInstance(Fsm fsm)
		{
			if (!FsmEditorSettings.DisconnectModifiedInstances)
			{
				return false;
			}
			if (fsm == null || fsm.Owner == null || !IsNonAssetPrefabInstance(fsm))
			{
				return false;
			}
			PlayMakerFSM playMakerFSM = fsm.Owner.GetPrefabDefinition() as PlayMakerFSM;
			if (playMakerFSM == null)
			{
				return false;
			}
			string text = "Disconnected Prefab Instance: " + Labels.GetFullFsmLabel(fsm) + "\n";
			if (playMakerFSM.UsesTemplate != fsm.FsmComponent.UsesTemplate)
			{
				if (playMakerFSM.UsesTemplate)
				{
					Debug.Log(text + "Prefab uses a template and Instance doesn't.");
					return true;
				}
				Debug.Log(text + "Instance uses a template and Prefab doesn't.");
				return true;
			}
			if (playMakerFSM.UsesTemplate && fsm.FsmComponent.UsesTemplate)
			{
				if (playMakerFSM.FsmTemplate != fsm.FsmComponent.FsmTemplate)
				{
					Debug.Log(text + "Prefab and Instance use different templates.");
					return true;
				}
				return false;
			}
			if (playMakerFSM.Fsm.States.Length != fsm.States.Length)
			{
				Debug.Log(text + "Prefab and Instance have different number of states.");
				return true;
			}
			if (playMakerFSM.Fsm.Events.Length != fsm.Events.Length)
			{
				Debug.Log(text + "Prefab and Instance have different number of events!");
				return true;
			}
			if (playMakerFSM.Fsm.GlobalTransitions.Length != fsm.GlobalTransitions.Length)
			{
				Debug.Log(text + "Prefab and Instance have different number of global transitions!");
				return true;
			}
			for (int i = 0; i < playMakerFSM.Fsm.GlobalTransitions.Length; i++)
			{
				FsmTransition fsmTransition = playMakerFSM.Fsm.GlobalTransitions[i];
				FsmTransition fsmTransition2 = fsm.GlobalTransitions[i];
				if (fsmTransition.EventName != fsmTransition2.EventName || fsmTransition.ToState != fsmTransition2.ToState)
				{
					Debug.Log(text + "Prefab and Instance have different global transitions.");
					return true;
				}
			}
			for (int j = 0; j < playMakerFSM.Fsm.States.Length; j++)
			{
				FsmState fsmState = playMakerFSM.Fsm.States[j];
				FsmState fsmState2 = fsm.States[j];
				if (fsmState.ActionData.ActionCount != fsmState2.ActionData.ActionCount)
				{
					Debug.Log(text + "Prefab and Instance have different actions.");
					return true;
				}
				if (fsmState.Transitions.Length != fsmState2.Transitions.Length)
				{
					Debug.Log(text + "Prefab and Instance have different transitions.");
					return true;
				}
			}
			for (int k = 0; k < playMakerFSM.Fsm.States.Length; k++)
			{
				FsmState fsmState3 = playMakerFSM.Fsm.States[k];
				FsmState fsmState4 = fsm.States[k];
				for (int l = 0; l < fsmState3.ActionData.ActionCount; l++)
				{
					if (fsmState4.ActionData.ActionNames[l] != fsmState3.ActionData.ActionNames[l])
					{
						Debug.Log(text + "Prefab and Instance have different action lists.");
						return true;
					}
				}
			}
			playMakerFSM.Fsm.Variables.Init();
			fsm.Variables.Init();
			NamedVariable[] allNamedVariables = playMakerFSM.Fsm.Variables.GetAllNamedVariables();
			NamedVariable[] allNamedVariables2 = fsm.Variables.GetAllNamedVariables();
			if (allNamedVariables.Length != allNamedVariables2.Length)
			{
				Debug.Log(text + "Prefab and Instance have different number of variables.");
				return true;
			}
			for (int m = 0; m < allNamedVariables.Length; m++)
			{
				NamedVariable namedVariable = allNamedVariables[m];
				NamedVariable namedVariable2 = allNamedVariables2[m];
				if (namedVariable.Name != namedVariable2.Name)
				{
					Debug.Log(text + "Prefab and Instance have different variable names.");
					return true;
				}
				if (namedVariable.GetType() != namedVariable2.GetType())
				{
					Debug.Log(text + "Prefab and Instance have different variable types.");
					return true;
				}
			}
			return false;
		}

		public static void DisconnectPrefabInstance(Fsm fsm)
		{
			if (IsPrefabInstance(fsm))
			{
				GameObject outermostPrefabInstanceRoot = PrefabUtility.GetOutermostPrefabInstanceRoot(fsm.GameObject);
				if (outermostPrefabInstanceRoot != null)
				{
					PrefabUtility.UnpackPrefabInstance(outermostPrefabInstanceRoot, PrefabUnpackMode.OutermostRoot, InteractionMode.UserAction);
				}
				UndoUtility.MarkSceneDirty();
			}
		}

		public static bool DisconnectIfModifiedInstance(Fsm fsm)
		{
			if (!IsNonAssetPrefabInstance(fsm))
			{
				return false;
			}
			if (!ShouldDisconnectPrefabInstance(fsm))
			{
				return false;
			}
			DisconnectPrefabInstance(fsm);
			return true;
		}

		public static void Apply()
		{
			Apply(FsmEditor.SelectedFsmComponent, confirm: true);
		}

		public static void Apply(MonoBehaviour target, bool confirm = false)
		{
			if (!(target == null) && (!confirm || Dialogs.AreYouSure("PlayMaker", Strings.Dialog_Apply_Are_You_Sure)))
			{
				string prefabAssetPathOfNearestInstanceRoot = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(target);
				if (!string.IsNullOrEmpty(prefabAssetPathOfNearestInstanceRoot))
				{
					PrefabUtility.ApplyObjectOverride(target, prefabAssetPathOfNearestInstanceRoot, InteractionMode.UserAction);
				}
				FsmEditor.RepaintAll();
			}
		}

		public static void Revert()
		{
			Revert(FsmEditor.SelectedFsmGameObject, FsmEditor.SelectedFsmOwner, confirm: true);
		}

		public static void Revert(GameObject go, UnityEngine.Object obj, bool confirm = false)
		{
			if (!(go == null) && !(obj == null) && (!confirm || Dialogs.AreYouSure("PlayMaker", Strings.Dialog_Revert_Are_You_Sure)))
			{
				PrefabUtility.RevertObjectOverride(FsmEditor.SelectedFsmOwner, InteractionMode.UserAction);
				FsmEditor.StopEditingPrefabInstance();
				FsmEditor.SelectedFsm.Reload();
				FsmEditor.RepaintAll();
			}
		}

		public static int GetPrefabComponentIndex(UnityEngine.Component component)
		{
			List<UnityEngine.Component> list = new List<UnityEngine.Component>(component.gameObject.GetComponents(component.GetType()));
			list.RemoveAll(PrefabUtility.IsAddedComponentOverride);
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] == component)
				{
					return i;
				}
			}
			return -1;
		}

		public static void ApplyAddedComponent()
		{
			ApplyAddedComponent(FsmEditor.SelectedFsmComponent, confirm: true);
		}

		public static void ApplyAddedComponent(UnityEngine.Component component, bool confirm = false)
		{
			if (!confirm || Dialogs.AreYouSure("PlayMaker", "Are you sure you want to add this FSM Component to the Prefab? \n\nAll Instances of the Prefab will have this new FSM!"))
			{
				string prefabAssetPathOfNearestInstanceRoot = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(component.gameObject);
				PrefabUtility.ApplyAddedComponent(component, prefabAssetPathOfNearestInstanceRoot, InteractionMode.UserAction);
			}
		}

		public static void RevertAddedComponent()
		{
			RevertAddedComponent(FsmEditor.SelectedFsmComponent, confirm: true);
		}

		public static void RevertAddedComponent(UnityEngine.Component component, bool confirm = false)
		{
			if (!confirm || Dialogs.AreYouSure("PlayMaker", "Are you sure you want to revert to the Prefab? \n\nThis FSM Component will be deleted!"))
			{
				if (component == FsmEditor.SelectedFsmComponent)
				{
					FsmEditor.SelectNone();
				}
				PrefabUtility.RevertAddedComponent(component, InteractionMode.UserAction);
			}
		}

		public static void DebugPropertyModifications(UnityEngine.Object prefabInstance)
		{
			PropertyModification[] propertyModifications = PrefabUtility.GetPropertyModifications(prefabInstance);
			if (propertyModifications == null)
			{
				Debug.Log("No PropertyModifications.");
				return;
			}
			string text = "PropertyModifications: " + propertyModifications.Length + "\n";
			PropertyModification[] array = propertyModifications;
			foreach (PropertyModification propertyModification in array)
			{
				text = text + propertyModification.propertyPath + "\n";
			}
			Debug.Log(text);
		}

		public static List<GameObject> FindAllPrefabInstances(UnityEngine.Object myPrefab)
		{
			List<GameObject> result = new List<GameObject>();
			GameObject[] array = Resources.FindObjectsOfTypeAll<GameObject>();
			foreach (GameObject componentOrGameObject in array)
			{
				if (PrefabUtility.IsPartOfAnyPrefab(componentOrGameObject))
				{
					PrefabUtility.IsPartOfPrefabInstance(componentOrGameObject);
				}
			}
			return result;
		}
	}
}
