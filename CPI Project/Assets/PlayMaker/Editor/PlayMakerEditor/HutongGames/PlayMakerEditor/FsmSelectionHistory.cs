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
	public class FsmSelectionHistory
	{
		[Serializable]
		public class HistoryItem
		{
			[SerializeField]
			private EntityId fsmComponentID;

			[SerializeField]
			private PlayMakerFSM fsmComponent;

			[SerializeField]
			private FsmTemplate fsmTemplate;

			[NonSerialized]
			private Fsm subFsm;

			public GameObject GameObject
			{
				get
				{
					if (fsm == null)
					{
						return null;
					}
					return fsm.GameObject;
				}
			}

			public PlayMakerFSM FsmComponent
			{
				get
				{
					if (fsmComponent == null && fsmComponentID != EntityId.None)
					{
						fsmComponent = EditorUtility.EntityIdToObject(fsmComponentID) as PlayMakerFSM;
					}
					return fsmComponent;
				}
			}

			public Fsm fsm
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
			}

			public HistoryItem(Fsm fsm)
			{
				if (fsm == null)
				{
					return;
				}
				if (fsm.IsSubFsm)
				{
					subFsm = fsm;
					return;
				}
				fsmTemplate = fsm.UsedInTemplate;
				fsmComponent = fsm.Owner as PlayMakerFSM;
				if (fsmComponent != null)
				{
					fsmComponentID = fsmComponent.GetEntityId();
				}
				else
				{
					ClearId();
				}
			}

			private void ClearId()
			{
				fsmComponentID = EntityId.None;
			}

			public bool IsFor(Fsm testFsm)
			{
				if (testFsm == null)
				{
					return false;
				}
				if (testFsm.IsSubFsm)
				{
					return testFsm == subFsm;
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
		}

		[SerializeField]
		private List<HistoryItem> backList = new List<HistoryItem>();

		[SerializeField]
		private List<HistoryItem> forwardList = new List<HistoryItem>();

		[SerializeField]
		private List<FsmSelection> selectionCache = new List<FsmSelection>();

		[SerializeField]
		private List<HistoryItem> recentlySelectedList = new List<HistoryItem>();

		public int RecentlySelectedCount => recentlySelectedList.Count;

		public Fsm GetLastSelectedFSM()
		{
			if (recentlySelectedList.Count > 0)
			{
				return recentlySelectedList[0].fsm;
			}
			return null;
		}

		public List<Fsm> GetRecentlySelectedFSMs()
		{
			List<Fsm> list = new List<Fsm>();
			foreach (HistoryItem recentlySelected in recentlySelectedList)
			{
				list.Add(recentlySelected.fsm);
			}
			return list;
		}

		public Fsm GetFsmSelection(GameObject go)
		{
			if (go == null)
			{
				return null;
			}
			foreach (HistoryItem recentlySelected in recentlySelectedList)
			{
				if (recentlySelected.fsm != null && recentlySelected.fsm.GameObject == go)
				{
					return recentlySelected.fsm;
				}
			}
			PlayMakerFSM playMakerFSM = FsmSelection.FindFsmComponentOnGameObject(go);
			if (!(playMakerFSM != null))
			{
				return null;
			}
			return playMakerFSM.Fsm;
		}

		public FsmSelection SelectFsm(Fsm fsm)
		{
			AddHistoryItem(fsm);
			return GetSelection(fsm);
		}

		public bool CanMoveBack()
		{
			return backList.Count > 1;
		}

		public bool CanMoveForward()
		{
			return forwardList.Count > 0;
		}

		public Fsm MoveBack()
		{
			HistoryItem item = backList[0];
			backList.RemoveAt(0);
			forwardList.Insert(0, item);
			return backList[0].fsm;
		}

		public Fsm MoveForward()
		{
			HistoryItem historyItem = forwardList[0];
			forwardList.RemoveAt(0);
			backList.Insert(0, historyItem);
			return historyItem.fsm;
		}

		public void SanityCheck()
		{
			foreach (FsmSelection item in selectionCache)
			{
				item.SanityCheck();
			}
			selectionCache.RemoveAll((FsmSelection r) => r.IsOrphaned);
			backList.RemoveAll((HistoryItem r) => r.fsm == null);
			forwardList.RemoveAll((HistoryItem r) => r.fsm == null);
			recentlySelectedList.RemoveAll((HistoryItem r) => r.fsm == null);
		}

		public void Clear()
		{
			backList.Clear();
			forwardList.Clear();
			selectionCache.Clear();
			recentlySelectedList.Clear();
		}

		public void DebugGUI()
		{
			GUILayout.Label("Back List: ", EditorStyles.boldLabel);
			foreach (HistoryItem back in backList)
			{
				GUILayout.Label(Labels.GetFullFsmLabelWithInstanceID(back.fsm));
			}
			GUILayout.Label("Forward List: ", EditorStyles.boldLabel);
			foreach (HistoryItem forward in forwardList)
			{
				GUILayout.Label(Labels.GetFullFsmLabelWithInstanceID(forward.fsm));
			}
			GUILayout.Label("RecentlySelectedList: ", EditorStyles.boldLabel);
			foreach (HistoryItem recentlySelected in recentlySelectedList)
			{
				GUILayout.Label(Labels.GetFullFsmLabelWithInstanceID(recentlySelected.fsm));
			}
			GUILayout.Label("SelectionCache: ", EditorStyles.boldLabel);
			foreach (FsmSelection item in selectionCache)
			{
				GUILayout.Label(Labels.GetFullFsmLabelWithInstanceID(item.ActiveFsm));
			}
		}

		private FsmSelection GetSelection(Fsm fsm)
		{
			if (fsm == null)
			{
				return FsmSelection.None;
			}
			foreach (FsmSelection item in selectionCache)
			{
				if (item.IsFor(fsm))
				{
					return item;
				}
			}
			FsmSelection fsmSelection = new FsmSelection(fsm);
			selectionCache.Add(fsmSelection);
			return fsmSelection;
		}

		private void AddHistoryItem(Fsm fsm)
		{
			if (fsm != null && (backList.Count <= 0 || !backList[0].IsFor(fsm)))
			{
				forwardList.Clear();
				backList.RemoveAll((HistoryItem r) => r.IsFor(fsm));
				backList.Insert(0, new HistoryItem(fsm));
				recentlySelectedList.RemoveAll((HistoryItem r) => r.IsFor(fsm));
				recentlySelectedList.Insert(0, new HistoryItem(fsm));
			}
		}

		public void DebugHistory()
		{
			string text = "recentlySelectedList: " + recentlySelectedList.Count;
			foreach (HistoryItem recentlySelected in recentlySelectedList)
			{
				text = text + "\n" + Labels.GetFullFsmLabelWithInstanceID(recentlySelected.fsm);
			}
		}
	}
}
