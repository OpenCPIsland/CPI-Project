using HutongGames.Editor;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class MainToolbar
	{
		private static Rect toolbarRect;

		public void OnGUI(Rect area)
		{
			toolbarRect = area;
			GUILayout.BeginArea(toolbarRect);
			EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
			if (FsmEditorStyles.UsingFlatStyle)
			{
				GUILayout.Space(4f);
			}
			DoFsmSelectorGUI();
			DoPrefabTypeGUI();
			GUILayout.FlexibleSpace();
			DoMinimapButtonGUI();
			if (FsmEditorStyles.UsingFlatStyle)
			{
				GUILayout.Box(GUIContent.none, EditorStyles.toolbarButton, GUILayout.Width(10f));
			}
			HighlighterHelper.EndHorizontal("Selection Toolbar", 1);
			GUILayout.EndArea();
		}

		private static void DoFsmSelectorGUI()
		{
			if (FsmEditor.SelectedTemplate != null)
			{
				FsmEditorContent.MainToolbarSelectedGO.text = FsmEditor.SelectedTemplate.name;
			}
			else
			{
				FsmEditorContent.MainToolbarSelectedGO.text = ((FsmEditor.SelectedFsmGameObject == null) ? Strings.Label_None : FsmEditor.SelectedFsmGameObject.name);
			}
			FsmEditorContent.MainToolbarSelectedGO.tooltip = Strings.Hint_Select_Game_Object;
			EditorGUI.BeginDisabledGroup(!FsmEditor.SelectionHistory.CanMoveBack());
			if (FsmEditorGUILayout.ToolbarIconButton(FsmEditorContent.BackButton))
			{
				FsmEditor.SelectFsm(FsmEditor.SelectionHistory.MoveBack());
			}
			HighlighterHelper.EndDisabledGroup("Back");
			EditorGUI.BeginDisabledGroup(!FsmEditor.SelectionHistory.CanMoveForward());
			if (FsmEditorGUILayout.ToolbarIconButton(FsmEditorContent.ForwardButton))
			{
				FsmEditor.SelectFsm(FsmEditor.SelectionHistory.MoveForward());
			}
			HighlighterHelper.EndDisabledGroup("Forward");
			EditorGUI.BeginDisabledGroup(FsmEditor.SelectionHistory.RecentlySelectedCount <= 0);
			if (FsmEditorGUILayout.ToolbarIconButton(FsmEditorContent.RecentButton))
			{
				GenericMenu genericMenu = new GenericMenu();
				foreach (Fsm recentlySelectedFSM in FsmEditor.SelectionHistory.GetRecentlySelectedFSMs())
				{
					genericMenu.AddItem(new GUIContent(Labels.GetFullFsmLabel(recentlySelectedFSM)), recentlySelectedFSM == FsmEditor.SelectedFsm, FsmEditor.SelectFsm, recentlySelectedFSM);
				}
				genericMenu.ShowAsContext();
				return;
			}
			HighlighterHelper.EndDisabledGroup("History");
			Rect rect = GUILayoutUtility.GetRect(FsmEditorContent.MainToolbarSelectedGO, EditorStyles.toolbarDropDown, GUILayout.MinWidth(100f));
			if (GUI.Button(rect, FsmEditorContent.MainToolbarSelectedGO, EditorStyles.toolbarDropDown))
			{
				Menus.ShowFsmOwnerSelectionDropdownMenu(rect);
			}
			HighlighterHelper.FromGUILayoutInArea(toolbarRect, "Selected GameObject");
			FsmEditorContent.MainToolbarSelectedFSM.text = ((FsmEditor.SelectedFsm == null) ? "" : FsmEditor.SelectedFsm.Name);
			FsmEditorContent.MainToolbarSelectedFSM.tooltip = Strings.Tooltip_Select_FSM;
			rect = GUILayoutUtility.GetRect(FsmEditorContent.MainToolbarSelectedFSM, EditorStyles.toolbarDropDown, GUILayout.MinWidth(100f));
			if (GUI.Button(rect, FsmEditorContent.MainToolbarSelectedFSM, EditorStyles.toolbarDropDown))
			{
				Menus.ShowGameObjectFsmSelectionDropdownMenu(rect);
			}
			HighlighterHelper.FromGUILayoutInArea(toolbarRect, "Selected FSM");
			EditorGUI.BeginChangeCheck();
			FsmEditorSettings.LockGraphView = GUILayout.Toggle(FsmEditorSettings.LockGraphView, FsmEditorContent.MainToolbarLock, EditorStyles.toolbarButton);
			if (EditorGUI.EndChangeCheck())
			{
				FsmEditor.UpdateLockSelection();
			}
			HighlighterHelper.FromGUILayoutInArea(toolbarRect, "Lock Selection");
			if (GUI.changed)
			{
				FsmEditorSettings.SaveSettings();
			}
		}

		private static void DoPrefabTypeGUI()
		{
			if (FsmEditor.SelectedFsmGameObject == null || FsmEditor.SelectedTemplate != null)
			{
				return;
			}
			Fsm selectedFsm = FsmEditor.SelectedFsm;
			if (selectedFsm == null)
			{
				return;
			}
			if (!PrefabUtility.IsPartOfAnyPrefab(selectedFsm.Owner) && !FsmPrefabs.IsPrefabPreview(selectedFsm))
			{
				if (PrefabUtility.IsAddedComponentOverride(selectedFsm.Owner))
				{
					if (GUILayout.Button("Prefab Override", EditorStyles.toolbarDropDown))
					{
						GenericMenu genericMenu = new GenericMenu();
						genericMenu.AddItem(new GUIContent(Strings.Menu_Select_GameObject), on: false, FsmEditor.SelectFsmGameObject);
						genericMenu.AddItem(new GUIContent("Revert Added Component"), on: false, FsmPrefabs.RevertAddedComponent);
						genericMenu.AddItem(new GUIContent("Apply Added Component"), on: false, FsmPrefabs.ApplyAddedComponent);
						genericMenu.ShowAsContext();
					}
				}
				else if (GUILayout.Button(FsmEditorContent.MainToolbarPrefabTypeNone, EditorStyles.toolbarButton))
				{
					FsmEditor.SelectFsmGameObject();
				}
			}
			else if (PrefabUtility.IsPartOfPrefabInstance(selectedFsm.Owner))
			{
				bool isModifiedPrefabInstance = selectedFsm.IsModifiedPrefabInstance;
				string text = "";
				if (isModifiedPrefabInstance)
				{
					text = Strings.Label_Modified_postfix;
				}
				string text2 = Strings.Label_Prefab_Instance + text;
				Rect rect = GUILayoutUtility.GetRect(FsmEditorContent.TempContent(text2), EditorStyles.toolbarDropDown);
				if (GUI.Button(rect, FsmEditorContent.TempContent(text2), EditorStyles.toolbarDropDown))
				{
					GenericMenu genericMenu2 = new GenericMenu();
					genericMenu2.AddItem(new GUIContent(Strings.Menu_Select_GameObject), on: false, FsmEditor.SelectFsmGameObject);
					genericMenu2.AddItem(new GUIContent(Strings.Menu_Select_Prefab), on: false, FsmEditor.SelectPrefabParent);
					genericMenu2.AddItem(new GUIContent("Open Prefab"), on: false, FsmEditor.OpenPrefabParent);
					if (isModifiedPrefabInstance)
					{
						genericMenu2.AddItem(new GUIContent("Overrides/Revert All"), on: false, FsmPrefabs.Revert);
						genericMenu2.AddItem(new GUIContent("Overrides/Apply All"), on: false, FsmPrefabs.Apply);
					}
					else
					{
						genericMenu2.AddDisabledItem(new GUIContent("Overrides/Revert All"));
						genericMenu2.AddDisabledItem(new GUIContent("Overrides/Apply All"));
					}
					genericMenu2.DropDown(rect);
				}
			}
			else if (PrefabUtility.IsPartOfPrefabAsset(selectedFsm.Owner) || FsmPrefabs.IsPrefabPreview(selectedFsm))
			{
				GUILayout.Button(Strings.Label_Prefab, EditorStyles.toolbarButton);
			}
			HighlighterHelper.FromGUILayoutInArea(toolbarRect, "Select Owner");
		}

		private static void DoMinimapButtonGUI()
		{
			bool flag = FsmEditorGUILayout.ToolbarIconToggle(FsmEditorSettings.GraphViewShowMinimap, FsmEditorContent.MainToolbarShowMinimap);
			if (flag != FsmEditorSettings.GraphViewShowMinimap)
			{
				if (Event.current.button == 1)
				{
					Menus.ShowStateSelectionContextMenu();
				}
				else
				{
					FsmEditorSettings.GraphViewShowMinimap = flag;
					FsmEditorSettings.SaveSettings();
				}
			}
			HighlighterHelper.FromGUILayoutInArea(toolbarRect, "Minimap Toggle");
		}
	}
}
