using System;
using System.Collections.Generic;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using JetBrains.Annotations;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HutongGames.PlayMakerEditor
{
	public class FsmSelector : BaseEditorWindow
	{
		public enum FsmFilter
		{
			All,
			OnSelectedObject,
			RecentlySelected,
			WithErrors
		}

		private class FsmListItem
		{
			public readonly Fsm fsm;

			public readonly GUIContent nameLabel = new GUIContent();

			public readonly GUIContent fullPathLabel = new GUIContent();

			public readonly GUIContent stateLabel = new GUIContent();

			public readonly int sceneIndex;

			public readonly bool isSceneHeader;

			private int hierarchyOrder;

			public FsmListItem(int sceneIndex)
			{
				isSceneHeader = true;
				this.sceneIndex = sceneIndex;
				string name = SceneManager.GetSceneAt(sceneIndex).name;
				nameLabel.text = name;
				nameLabel.image = EditorGUIUtility.ObjectContent(null, typeof(SceneAsset)).image;
			}

			public FsmListItem(Fsm fsm)
			{
				this.fsm = fsm;
				string fullFsmLabel = Labels.GetFullFsmLabel(fsm);
				fullPathLabel.text = fullFsmLabel;
				fullPathLabel.tooltip = fullFsmLabel;
				nameLabel.text = Labels.GetFsmLabel(fsm);
				nameLabel.tooltip = fullFsmLabel;
				Scene scene = fsm.GameObject.scene;
				for (int i = 0; i < SceneManager.sceneCount; i++)
				{
					if (SceneManager.GetSceneAt(i) == scene)
					{
						sceneIndex = i;
					}
				}
				GameObject gameObject = fsm.GameObject;
				hierarchyOrder = 0;
				if (scene.IsValid())
				{
					GameObject[] rootGameObjects = scene.GetRootGameObjects();
					foreach (GameObject parentGameObject in rootGameObjects)
					{
						if (DepthSearch(parentGameObject, gameObject))
						{
							break;
						}
					}
				}
				UpdateStateLabel();
			}

			public void UpdateStateLabel()
			{
				if (GameStateTracker.CurrentState == GameState.Stopped)
				{
					stateLabel.text = ((fsm.Template != null) ? fsm.Template.fsm.StartState : fsm.StartState);
				}
				else
				{
					stateLabel.text = ((fsm.ActiveState == null) ? Strings.FsmSelector_no_active_state : fsm.ActiveState.Name);
				}
				stateLabel.tooltip = stateLabel.text;
			}

			public static int CompareByHierarchyOrder(FsmListItem a, FsmListItem b)
			{
				int num = a.sceneIndex.CompareTo(b.sceneIndex);
				if (num == 0)
				{
					return a.hierarchyOrder.CompareTo(b.hierarchyOrder);
				}
				return num;
			}

			public static int CompareNamesAlphabetical(FsmListItem a, FsmListItem b)
			{
				int num = a.sceneIndex.CompareTo(b.sceneIndex);
				if (num == 0)
				{
					return string.Compare(a.nameLabel.text, b.nameLabel.text, StringComparison.Ordinal);
				}
				return num;
			}

			public static int CompareFullPathAlphabetical(FsmListItem a, FsmListItem b)
			{
				int num = a.sceneIndex.CompareTo(b.sceneIndex);
				if (num == 0)
				{
					return string.Compare(a.fullPathLabel.text, b.fullPathLabel.text, StringComparison.Ordinal);
				}
				return num;
			}

			private bool DepthSearch(GameObject parentGameObject, GameObject find)
			{
				hierarchyOrder++;
				if (parentGameObject == find)
				{
					return true;
				}
				foreach (Transform item in parentGameObject.transform)
				{
					GameObject gameObject = item.gameObject;
					if (DepthSearch(gameObject, find))
					{
						return true;
					}
				}
				return false;
			}
		}

		private static FsmSelector instance;

		private FsmFilter fsmFilter;

		private float fsmColumnWidth;

		private bool showFullPath;

		private Fsm lastSelectedFsm;

		private Vector2 scrollPosition;

		private float scrollViewHeight;

		private static Rect selectedRect;

		private static bool autoScroll;

		private bool scrollbarsVisible;

		private readonly List<FsmListItem> fsmList = new List<FsmListItem>();

		public static void RefreshView()
		{
			if (!(instance == null))
			{
				instance.BuildFsmList();
			}
		}

		public override void InitWindowTitle()
		{
			SetTitle("FSMs");
		}

		public override void Initialize()
		{
			isToolWindow = true;
			if (instance == null)
			{
				instance = this;
			}
			minSize = new Vector2(200f, 100f);
			BuildFsmList();
		}

		[UsedImplicitly]
		private void OnFocus()
		{
			if (Initialized)
			{
				BuildFsmList();
			}
		}

		[UsedImplicitly]
		private void OnDisable()
		{
			if (instance == this)
			{
				instance = null;
			}
			fsmList.Clear();
		}

		public override void DoGUI()
		{
			if (Event.current.type == EventType.MouseDown && Event.current.button == 0 && GUIUtility.hotControl == 0)
			{
				GUIUtility.keyboardControl = 0;
			}
			float num = position.width - 18f;
			if (FsmEditorSettings.FsmBrowserShowEnabledCheckboxes)
			{
				num -= 19f;
			}
			fsmColumnWidth = num * 0.6f + 1f;
			HandleKeyboardInput();
			DoToolbar();
			if (FsmEditorSettings.ShowHints)
			{
				GUILayout.Box(Strings.Hint_FsmSelector, FsmEditorStyles.HintBox);
			}
			DoTableHeader();
			GUILayout.BeginVertical();
			scrollPosition = GUILayout.BeginScrollView(scrollPosition);
			if (fsmList.Count == 0)
			{
				GUILayout.BeginHorizontal(FsmEditorStyles.TableRowBox);
				FsmEditorGUILayout.DisabledLabel("     " + Strings.Label_None);
				GUILayout.EndHorizontal();
			}
			int num2 = (int)(scrollViewHeight / 18f);
			int value = (int)(scrollPosition.y / 18f) - 2;
			value = Mathf.Clamp(value, 0, Mathf.Max(0, fsmList.Count - num2));
			int num3 = Mathf.Min(fsmList.Count, value + num2 + 1);
			GUILayout.Space((float)value * 18f);
			for (int i = value; i < num3; i++)
			{
				DoTableRow(fsmList[i]);
			}
			GUILayout.Space(Mathf.Max(0f, (float)(fsmList.Count - value - num2) * 18f));
			GUILayout.EndScrollView();
			if (Event.current.type == EventType.Repaint)
			{
				scrollViewHeight = GUILayoutUtility.GetLastRect().height;
			}
			scrollbarsVisible = (float)fsmList.Count * 18f > scrollViewHeight;
			DoAutoScroll();
			GUILayout.FlexibleSpace();
			HighlighterHelper.EndVertical("FSM List");
			DoBottomPanel();
			if (Event.current.type == EventType.MouseDown)
			{
				FsmEditor.SelectNone();
			}
		}

		private void DoBottomPanel()
		{
			GUILayout.BeginVertical(FsmEditorStyles.BottomBarBG);
			if (FsmEditor.SelectedFsm != null)
			{
				FsmEditor.SelectedFsm.Description = EditorGUILayout.TextArea(FsmEditor.SelectedFsm.Description, FsmEditorStyles.TextArea, GUILayout.MinHeight(44f));
				FsmEditorGUILayout.DrawHintText(FsmEditor.SelectedFsm.Description, Strings.Label_Description);
				HighlighterHelper.FromGUILayout("Description");
				EditorGUILayout.BeginHorizontal();
				FsmEditor.SelectedFsm.DocUrl = EditorGUILayout.TextField(FsmEditor.SelectedFsm.DocUrl);
				FsmEditorGUILayout.DrawHintText(FsmEditor.SelectedFsm.DocUrl, Strings.Label_Help_Url);
				if (string.IsNullOrEmpty(FsmEditor.SelectedFsm.DocUrl))
				{
					GUI.enabled = false;
				}
				if (FsmEditorGUILayout.HelpButton())
				{
					Application.OpenURL(FsmEditor.SelectedFsm.DocUrl);
				}
				HighlighterHelper.EndHorizontal("Help Url");
			}
			else
			{
				GUI.enabled = false;
				GUILayout.TextArea("", GUILayout.MinHeight(44f));
				HighlighterHelper.FromGUILayout("Description");
				EditorGUILayout.BeginHorizontal();
				GUILayout.TextField("");
				FsmEditorGUILayout.HelpButton();
				HighlighterHelper.EndHorizontal("Help Url");
			}
			GUI.enabled = true;
			GUILayout.EndVertical();
		}

		[UsedImplicitly]
		private void Update()
		{
			if (!FsmEditorSettings.DisableEditorWhenPlaying && lastSelectedFsm != FsmEditor.SelectedFsm)
			{
				lastSelectedFsm = FsmEditor.SelectedFsm;
				autoScroll = true;
				Repaint();
			}
		}

		private void DoAutoScroll()
		{
			if (FsmEditor.SelectedFsm != null && Event.current.type == EventType.Repaint && autoScroll)
			{
				if (selectedRect.y < 0f)
				{
					scrollPosition.y += selectedRect.y;
					Repaint();
				}
				else if (selectedRect.y + selectedRect.height > scrollViewHeight)
				{
					scrollPosition.y += selectedRect.y + selectedRect.height - scrollViewHeight;
					Repaint();
				}
				autoScroll = false;
			}
		}

		private void DoToolbar()
		{
			GUILayout.BeginHorizontal(FsmEditorStyles.Toolbar);
			GUILayout.Space(4f);
			FsmFilter fsmFilter = (FsmFilter)(object)EditorGUILayout.EnumPopup(this.fsmFilter, EditorStyles.toolbarPopup, GUILayout.Width(150f));
			if (this.fsmFilter != fsmFilter)
			{
				SetFilterMode(fsmFilter);
			}
			HighlighterHelper.FromGUILayout("FSM Filter");
			GUILayout.FlexibleSpace();
			if (FsmEditorGUILayout.ToolbarSettingsButton())
			{
				GenerateSettingsMenu().ShowAsContext();
			}
			GUILayout.EndHorizontal();
		}

		private void SetFilterMode(FsmFilter mode)
		{
			fsmFilter = mode;
			BuildFsmList();
		}

		private void DoTableHeader()
		{
			GUILayout.BeginHorizontal(FsmEditorStyles.TopBarBG, GUILayout.Height(18f));
			if (FsmEditorSettings.FsmBrowserShowEnabledCheckboxes)
			{
				GUILayout.Box(new GUIContent("", Strings.Label_Enabled), FsmEditorStyles.TableRowHeader, GUILayout.Width(19f));
			}
			GUILayout.Space(18f);
			GUILayout.Box(new GUIContent(Strings.FSM, ""), FsmEditorStyles.TableRowHeader, GUILayout.Width(fsmColumnWidth - (float)(scrollbarsVisible ? 10 : 0)));
			GUILayout.Box(new GUIContent(Strings.Label_State, Strings.FsmSelector_Tootlip_State), FsmEditorStyles.TableRowHeader);
			GUILayout.EndHorizontal();
		}

		private void DoTableRow(FsmListItem item)
		{
			if (item.isSceneHeader)
			{
				EditorGUIUtility.SetIconSize(FsmEditorStyles.IconSize);
				GUILayout.BeginHorizontal(FsmEditorStyles.TopBarBG, GUILayout.Height(18f));
				GUILayout.Label(item.nameLabel, FsmEditorStyles.TableSectionHeader);
				GUILayout.EndHorizontal();
				EditorGUIUtility.SetIconSize(Vector2.zero);
				return;
			}
			Fsm fsm = item.fsm;
			if (fsm != null && !(fsm.Owner == null))
			{
				GUILayout.BeginHorizontal(GUILayout.Height(18f));
				if (FsmEditorSettings.FsmBrowserShowEnabledCheckboxes)
				{
					GUILayout.Space(2f);
					fsm.Owner.enabled = GUILayout.Toggle(fsm.Owner.enabled, new GUIContent("", Strings.Label_Enabled), FsmEditorStyles.TableRowCheckBox, GUILayout.Width(17f));
				}
				GUIContent gUIContent = ((FsmEditorSettings.FsmBrowserShowFullPath && showFullPath) ? item.fullPathLabel : item.nameLabel);
				if (GameStateTracker.CurrentState != GameState.Stopped)
				{
					item.UpdateStateLabel();
				}
				EditorGUI.BeginDisabledGroup(!fsm.Owner.enabled);
				int num = FsmEditorGUILayout.TableRow(new GUIContent[2] { gUIContent, item.stateLabel }, new float[2] { 0.6f, 0.4f }, FsmEditor.SelectedFsm == fsm, fsm.HasErrors);
				EditorGUI.EndDisabledGroup();
				switch (num)
				{
				case 0:
					FsmEditor.SelectFsm(fsm);
					GUIUtility.ExitGUI();
					break;
				case 1:
					FsmEditor.SelectFsm(fsm);
					FsmEditor.SelectStateByName(item.stateLabel.text);
					GUIUtility.ExitGUI();
					break;
				}
				GUILayout.EndHorizontal();
				if (fsm == FsmEditor.SelectedFsm && Event.current.type == EventType.Repaint)
				{
					selectedRect = GUILayoutUtility.GetLastRect();
					selectedRect.y -= scrollPosition.y;
				}
			}
		}

		private void SelectPrevious()
		{
			if (FsmEditor.SelectedFsm == null)
			{
				return;
			}
			int num = fsmList.FindIndex((FsmListItem x) => x.fsm == FsmEditor.SelectedFsm);
			if (num > 0)
			{
				Fsm fsm = fsmList[num - 1].fsm;
				if (fsm == null && num > 1)
				{
					fsm = fsmList[num - 2].fsm;
					if (fsm == null)
					{
						return;
					}
				}
				FsmEditor.SelectFsm(fsm);
			}
			autoScroll = true;
		}

		private void SelectNext()
		{
			if (FsmEditor.SelectedFsm == null)
			{
				return;
			}
			int num = fsmList.FindIndex((FsmListItem x) => x.fsm == FsmEditor.SelectedFsm);
			if (num < fsmList.Count - 1)
			{
				Fsm fsm = fsmList[num + 1].fsm;
				if (fsm == null)
				{
					fsm = fsmList[num + 2].fsm;
				}
				FsmEditor.SelectFsm(fsm);
			}
			autoScroll = true;
		}

		private void HandleKeyboardInput()
		{
			if (Keyboard.IsGuiEventKeyboardShortcut())
			{
				switch (Event.current.keyCode)
				{
				default:
					return;
				case KeyCode.UpArrow:
					SelectPrevious();
					break;
				case KeyCode.DownArrow:
					SelectNext();
					break;
				case KeyCode.Escape:
					FsmEditor.SelectNone();
					break;
				}
				Event.current.Use();
				GUIUtility.ExitGUI();
			}
		}

		private GenericMenu GenerateSettingsMenu()
		{
			GenericMenu genericMenu = new GenericMenu();
			genericMenu.AddItem(new GUIContent(Strings.Menu_Show_Full_FSM_Path), FsmEditorSettings.FsmBrowserShowFullPath, ToggleShowFullPath);
			genericMenu.AddItem(new GUIContent("Show Enabled Checkboxes"), FsmEditorSettings.FsmBrowserShowEnabledCheckboxes, ToggleShowEnabledCheckboxes);
			genericMenu.AddItem(new GUIContent(Strings.Menu_Show_Disabled_FSMs), FsmEditorSettings.FsmBrowserShowDisabled, ToggleShowDisabled);
			genericMenu.AddItem(new GUIContent(Strings.Menu_Show_FSMs_in_Prefabs), FsmEditorSettings.FsmBrowserShowPrefabs, ToggleShowPrefabs);
			genericMenu.AddItem(new GUIContent(Strings.Menu_Hide_Prefabs_When_Playing), FsmEditorSettings.FsmBrowserHidePrefabsWhenPlaying, ToggleHidePrefabsWhenPlaying);
			return genericMenu;
		}

		private void ToggleShowEnabledCheckboxes()
		{
			FsmEditorSettings.FsmBrowserShowEnabledCheckboxes = !FsmEditorSettings.FsmBrowserShowEnabledCheckboxes;
			FsmEditorSettings.SaveSettings();
			Repaint();
		}

		private void ToggleShowFullPath()
		{
			FsmEditorSettings.FsmBrowserShowFullPath = !FsmEditorSettings.FsmBrowserShowFullPath;
			FsmEditorSettings.SaveSettings();
			Repaint();
		}

		private void ToggleShowDisabled()
		{
			FsmEditorSettings.FsmBrowserShowDisabled = !FsmEditorSettings.FsmBrowserShowDisabled;
			FsmEditorSettings.SaveSettings();
			BuildFsmList();
			Repaint();
		}

		private void ToggleShowPrefabs()
		{
			FsmEditorSettings.FsmBrowserShowPrefabs = !FsmEditorSettings.FsmBrowserShowPrefabs;
			FsmEditorSettings.SaveSettings();
			BuildFsmList();
			Repaint();
		}

		private void ToggleHidePrefabsWhenPlaying()
		{
			FsmEditorSettings.FsmBrowserHidePrefabsWhenPlaying = !FsmEditorSettings.FsmBrowserHidePrefabsWhenPlaying;
			FsmEditorSettings.SaveSettings();
			BuildFsmList();
			Repaint();
		}

		private void BuildFsmList()
		{
			fsmList.Clear();
			showFullPath = true;
			if (fsmFilter == FsmFilter.RecentlySelected)
			{
				foreach (Fsm recentlySelectedFSM in FsmEditor.SelectionHistory.GetRecentlySelectedFSMs())
				{
					AddFsmListItem(recentlySelectedFSM);
				}
			}
			else
			{
				foreach (Fsm fsm in FsmEditor.FsmList)
				{
					if (fsm == null || fsm.UsedInTemplate != null)
					{
						continue;
					}
					switch (fsmFilter)
					{
					case FsmFilter.All:
						AddFsmListItem(fsm);
						break;
					case FsmFilter.OnSelectedObject:
						if (Selection.Contains(fsm.GameObject))
						{
							AddFsmListItem(fsm);
						}
						showFullPath = false;
						break;
					case FsmFilter.WithErrors:
						if (fsm.HasErrors)
						{
							AddFsmListItem(fsm);
						}
						break;
					}
				}
			}
			fsmList.Sort(FsmListItem.CompareByHierarchyOrder);
			if (SceneManager.sceneCount > 1)
			{
				InsertSceneHeaders();
			}
			Repaint();
		}

		private void InsertSceneHeaders()
		{
			int i;
			for (i = 0; i < SceneManager.sceneCount; i++)
			{
				int num = fsmList.FindIndex((FsmListItem x) => x.sceneIndex == i);
				if (num != -1)
				{
					fsmList.Insert(num, new FsmListItem(i));
				}
			}
		}

		private void AddFsmListItem(Fsm fsm)
		{
			if (fsm != null && !(fsm.Owner == null) && (FsmEditorSettings.FsmBrowserShowDisabled || fsm.Owner.enabled) && ((FsmEditorSettings.FsmBrowserShowPrefabs && (!EditorApplication.isPlaying || !FsmEditorSettings.FsmBrowserHidePrefabsWhenPlaying)) || !FsmPrefabs.IsPrefab(fsm)))
			{
				PrefabStage currentPrefabStage = PrefabStageUtility.GetCurrentPrefabStage();
				if (!(currentPrefabStage != null) || currentPrefabStage.IsPartOfPrefabContents(fsm.GameObject))
				{
					fsmList.Add(new FsmListItem(fsm));
				}
			}
		}
	}
}
