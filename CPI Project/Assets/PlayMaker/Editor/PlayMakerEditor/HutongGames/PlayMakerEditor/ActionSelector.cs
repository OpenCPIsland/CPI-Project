using System;
using System.Collections.Generic;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class ActionSelector : BaseEditorWindow
	{
		public const string FavoritesCategory = "Favorites";

		public const string RecentCategory = "Recent";

		private static ActionSelector instance;

		private Vector2 mousePos;

		private Type mouseOverAction;

		private Type mouseDownAction;

		private bool addingAction;

		private Vector2 scrollPosition;

		private float scrollViewHeight;

		private float descriptionHeight;

		private Rect selectedRect;

		private bool autoScroll;

		private float previewScrollViewHeight;

		private Vector2 previewScrollPosition;

		private float previewActionGUIHeight;

		private Type selectedAction;

		private Type prevAction;

		private Type beforeSelected;

		private Type afterSelected;

		private string selectedActionCategory;

		private string prevActionCategory;

		private string beforeSelectedCategory;

		private string afterSelectedCategory;

		private string obsoleteWarning;

		private bool prevActionWasSelected;

		private FsmStateAction previewAction;

		private SearchBox searchBox;

		private string searchString = "";

		private readonly GUIContent countLabel = new GUIContent();

		public override void Initialize()
		{
			if (instance == null)
			{
				instance = this;
			}
			minSize = new Vector2(200f, 200f);
			wantsMouseMove = true;
			isToolWindow = true;
			if (FsmEditorSettings.AutoRefreshActionUsage && !EditorApplication.isPlayingOrWillChangePlaymode)
			{
				RefreshActionUsage();
			}
			InitSearchBox();
			Actions.BuildListIfNeeded();
			FilterActionList();
			RestoreSelectedAction();
			Repaint();
			FsmSearch.OnUpdated = (Action)Delegate.Remove(FsmSearch.OnUpdated, new Action(UpdateActionUsage));
			FsmSearch.OnUpdated = (Action)Delegate.Combine(FsmSearch.OnUpdated, new Action(UpdateActionUsage));
			EditorApplication.delayCall = (EditorApplication.CallbackFunction)Delegate.Combine(EditorApplication.delayCall, new EditorApplication.CallbackFunction(UpdateActionUsage));
			EditorApplication.playModeStateChanged += OnPlayModeChanged;
		}

		private void InitSearchBox()
		{
			if (this.searchBox == null)
			{
				this.searchBox = new SearchBox(this)
				{
					SearchModes = new string[2] { "Name", "Description" },
					HasPopupSearchModes = true
				};
				SearchBox searchBox = this.searchBox;
				searchBox.SearchChanged = (EditorApplication.CallbackFunction)Delegate.Combine(searchBox.SearchChanged, new EditorApplication.CallbackFunction(UpdateSearchResults));
				this.searchBox.Focus();
			}
		}

		public override void InitWindowTitle()
		{
			SetTitle(Strings.ActionSelector_Title);
		}

		public static void FindAction(Type actionType)
		{
			Debug.Log("FindActionType: " + actionType);
			FsmEditor.Open();
			FsmEditor.OpenActionWindow();
			EditorApplication.delayCall = (EditorApplication.CallbackFunction)Delegate.Combine(EditorApplication.delayCall, (EditorApplication.CallbackFunction)(() =>
			{
				DoFindAction(actionType);
			}));
		}

		private static void DoFindAction(Type actionType)
		{
			if (instance == null)
			{
				EditorApplication.delayCall = (EditorApplication.CallbackFunction)Delegate.Combine(EditorApplication.delayCall, (EditorApplication.CallbackFunction)(() =>
				{
					DoFindAction(actionType);
				}));
			}
			else
			{
				instance.ClearSearch();
				instance.SelectAction(actionType, Actions.GetActionCategory(actionType));
			}
		}

		private void OnFocus()
		{
			if (Initialized && (!EditorApplication.isPlaying || !FsmEditorSettings.DisableActionBrowerWhenPlaying))
			{
				InitSearchBox();
				searchBox.Focus();
				FilterActionList();
				Repaint();
				mouseDownAction = null;
			}
		}

		public override void DoGUI()
		{
			if (FsmEditorSettings.AutoRefreshActionUsage && !EditorApplication.isPlayingOrWillChangePlaymode && FsmSearch.UpdateAllIfNeeded())
			{
				Actions.UpdateNumActionsUsedInCategory();
			}
			EditorGUIUtility.wideMode = true;
			if (EditorApplication.isPlaying && FsmEditorSettings.DisableActionBrowerWhenPlaying)
			{
				GUILayout.Label(Strings.ActionSelector_Disabled_when_playing);
				FsmEditorSettings.DisableActionBrowerWhenPlaying = !GUILayout.Toggle(!FsmEditorSettings.DisableActionBrowerWhenPlaying, Strings.ActionSelector_Enable_Action_Browser_When_Playing);
				if (GUI.changed)
				{
					FsmEditorSettings.SaveSettings();
				}
			}
			else
			{
				HandleKeyboardInput();
				DoMainToolbar();
				DoActionList();
				HandleDragAndDrop();
				DoBottomPanel();
			}
		}

		private void OnPlayModeChanged(PlayModeStateChange playMode)
		{
			if (FsmEditorSettings.AutoRefreshActionUsage && playMode == PlayModeStateChange.EnteredEditMode)
			{
				RefreshActionUsage();
			}
		}

		public static void UpdateActionUsage()
		{
			FsmSearch.UpdateActionUsageCount();
			Actions.UpdateNumActionsUsedInCategory();
		}

		private void RefreshActionUsage()
		{
			if (FsmSearch.RefreshAll())
			{
				UpdateActionUsage();
			}
		}

		private void OnDisable()
		{
			HighlighterHelper.Reset(GetType());
			string value = ((selectedAction != null) ? selectedAction.FullName : "");
			EditorPrefs.SetString("PlayMaker.ActionSelector.SelectedAction", value);
			EditorPrefs.SetString("PlayMaker.ActionSelector.SelectedActionCategory", selectedActionCategory);
			FsmSearch.OnUpdated = (Action)Delegate.Remove(FsmSearch.OnUpdated, new Action(UpdateActionUsage));
			EditorApplication.playModeStateChanged -= OnPlayModeChanged;
			if (instance == this)
			{
				instance = null;
			}
		}

		private void RestoreSelectedAction()
		{
			string text = EditorPrefs.GetString("PlayMaker.ActionSelector.SelectedAction", "");
			string category = EditorPrefs.GetString("PlayMaker.ActionSelector.SelectedActionCategory", "");
			if (!string.IsNullOrEmpty(text))
			{
				Type globalType = ReflectionUtils.GetGlobalType(text);
				if (globalType != null)
				{
					SelectAction(globalType, category);
				}
			}
		}

		private void HandleDragAndDrop()
		{
			if (!addingAction && eventType == EventType.MouseDrag && mouseDownAction != null)
			{
				StartDragAction(selectedAction, selectedActionCategory);
				GUIUtility.ExitGUI();
				return;
			}
			if (eventType == EventType.MouseUp)
			{
				DragAndDropManager.Reset();
				mouseDownAction = null;
				addingAction = false;
			}
			if (eventType != EventType.DragUpdated && eventType != EventType.DragPerform)
			{
				return;
			}
			if (DragAndDropManager.MoveActions != null)
			{
				DragAndDrop.visualMode = DragAndDropVisualMode.Move;
				if (eventType == EventType.DragPerform)
				{
					DragAndDrop.AcceptDrag();
					FsmEditor.StateInspector.DeleteSelectedActions();
				}
			}
			if (DragAndDropManager.AddAction != null)
			{
				DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
				if (eventType == EventType.DragPerform)
				{
					DragAndDropManager.Reset();
					mouseDownAction = null;
				}
			}
			Event.current.Use();
		}

		private void DoMainToolbar()
		{
			EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
			GUILayout.Space(4f);
			searchBox.OnGUI();
			if (GUILayout.Button(FsmEditorContent.RefreshActionUsage, EditorStyles.toolbarButton, GUILayout.Width(60f)))
			{
				RefreshActionUsage();
			}
			if (FsmEditorGUILayout.ToolbarSettingsButton())
			{
				GenerateSettingsMenu().ShowAsContext();
			}
			EditorGUILayout.EndHorizontal();
		}

		private void UpdateSearchResults()
		{
			searchString = searchBox.SearchString;
			if (!string.IsNullOrEmpty(searchString))
			{
				FilterActionList();
				SelectFirstMatchingAction();
			}
			else
			{
				FsmEditorSettings.SelectedActionCategory = Actions.GetCategoryIndex(selectedActionCategory);
				FsmEditorSettings.SaveSettings();
				Actions.BuildList();
				autoScroll = true;
			}
			SanityCheckSelection();
		}

		private void SanityCheckSelection()
		{
			if (!(selectedAction == null) && !Actions.IsVisible(selectedAction))
			{
				SelectNone();
			}
		}

		private void DoActionList()
		{
			scrollPosition = GUILayout.BeginScrollView(scrollPosition, false, true);
			mouseOverAction = null;
			if (Event.current.isMouse)
			{
				mousePos = Event.current.mousePosition;
			}
			if (string.IsNullOrEmpty(searchString) && !FsmEditorSettings.ShowUsedActionsOnly)
			{
				DoFullActionList();
			}
			else
			{
				DoFilteredActionList();
			}
			HighlighterHelper.EndScrollView("Action List");
			DoAutoScroll();
		}

		public static void AddToFavorites(object actionType)
		{
			Actions.AddActionToCategory("Favorites", actionType as Type);
			RefreshFilteredList();
		}

		public static void RemoveFromFavorites(object actionType)
		{
			Actions.RemoveActionFromCategory("Favorites", actionType as Type);
			RefreshFilteredList();
		}

		private void DoFilteredActionList()
		{
			if (Actions.FilteredCategoryIDs.Count == 0)
			{
				if (FsmEditorSettings.ShowUsedActionsOnly)
				{
					GUILayout.Label("No actions used in this project.");
					if (GUILayout.Button("Turn Off: " + Strings.Menu_Show_Used_Actions_Only))
					{
						FsmEditorSettings.ShowUsedActionsOnly = false;
						FsmEditorSettings.SaveSettings();
						RefreshFilteredList();
					}
				}
				else
				{
					GUILayout.Label(Strings.Label_No_search_results_for__ + searchString);
				}
				return;
			}
			foreach (int filteredCategoryID in Actions.FilteredCategoryIDs)
			{
				EditorGUI.BeginChangeCheck();
				DoCategoryButton(filteredCategoryID);
				if (EditorGUI.EndChangeCheck())
				{
					ClearSearch();
					OpenCategory(filteredCategoryID);
					break;
				}
				string text = Actions.Categories[filteredCategoryID];
				List<Type> actionsInCategoryFiltered = Actions.GetActionsInCategoryFiltered(text);
				for (int i = 0; i < actionsInCategoryFiltered.Count; i++)
				{
					DoActionButton(text, actionsInCategoryFiltered[i]);
				}
			}
		}

		private void DoFullActionList()
		{
			foreach (int filteredCategoryID in Actions.FilteredCategoryIDs)
			{
				if (DoCategoryButton(filteredCategoryID))
				{
					OpenCategory(filteredCategoryID);
				}
				else
				{
					CloseCategory(filteredCategoryID);
				}
				string text = Actions.Categories[filteredCategoryID];
				if (FsmEditorSettings.SelectedActionCategory == filteredCategoryID)
				{
					List<Type> actionsInCategory = Actions.GetActionsInCategory(text);
					DoActionList(text, actionsInCategory);
				}
			}
		}

		private static bool DoCategoryButton(int categoryIndex)
		{
			string text = Actions.Categories[categoryIndex];
			Texture categoryIcon = Actions.GetCategoryIcon(text);
			GUIContent content = FsmEditorContent.TempContent(text);
			Rect rect = GUILayoutUtility.GetRect(content, FsmEditorStyles.ActionCategory);
			bool result = GUI.Toggle(rect, FsmEditorSettings.SelectedActionCategory == categoryIndex, content, FsmEditorStyles.ActionCategory);
			if (Event.current.type == EventType.Repaint)
			{
				Rect rect2 = new Rect(rect);
				rect2.x += 6f;
				rect2.y += 3f;
				float width = (rect2.height = 16f);
				rect2.width = width;
				GUIStyle.none.Draw(rect2, categoryIcon);
				int numActionUsedInCategory = Actions.GetNumActionUsedInCategory(text);
				if (numActionUsedInCategory > 0)
				{
					FsmEditorStyles.ActionCategoryCount.Draw(rect, "[" + numActionUsedInCategory + "]");
				}
			}
			return result;
		}

		private void OpenCategory(int i)
		{
			if (FsmEditorSettings.SelectedActionCategory != i)
			{
				FsmEditorSettings.SelectedActionCategory = i;
				string text = Actions.Categories[i];
				List<Type> actionsInCategory = Actions.GetActionsInCategory(text);
				if (actionsInCategory.Count > 0)
				{
					SelectAction(actionsInCategory[0], text);
				}
				FsmEditorSettings.SaveSettings();
				Repaint();
			}
		}

		private void CloseCategory(int i)
		{
			if (FsmEditorSettings.SelectedActionCategory == i)
			{
				FsmEditorSettings.SelectedActionCategory = -1;
				FsmEditorSettings.SaveSettings();
				selectedAction = null;
				Repaint();
			}
		}

		private void DoAutoScroll()
		{
			if (Event.current.type != EventType.Repaint)
			{
				return;
			}
			scrollViewHeight = GUILayoutUtility.GetLastRect().height;
			if (autoScroll)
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

		private void DoActionList(string category, List<Type> actions)
		{
			if (actions != null)
			{
				GUILayout.Space(3f);
				for (int i = 0; i < actions.Count; i++)
				{
					DoActionButton(category, actions[i]);
				}
				GUILayout.Space(3f);
			}
		}

		private void DoActionButton(string category, Type actionType)
		{
			int usageCount = FsmSearch.GetUsageCount(actionType);
			if (usageCount == 0 && FsmEditorSettings.HideObsoleteActions && CustomAttributeHelpers.IsObsolete(actionType))
			{
				return;
			}
			string actionLabel = Labels.GetActionLabel(actionType);
			bool flag = actionType == selectedAction && category == selectedActionCategory;
			GUIStyle style = (flag ? FsmEditorStyles.ActionItemSelected : FsmEditorStyles.ActionItem);
			GUIStyle gUIStyle = (flag ? FsmEditorStyles.ActionLabelSelected : FsmEditorStyles.ActionLabel);
			GUILayout.BeginHorizontal(style);
			string text = ((usageCount > 0) ? string.Format(Strings.ActionSelector_Count_Postfix, usageCount) : "");
			float num = position.width - 42f;
			if (usageCount > 0)
			{
				countLabel.text = text;
				num -= gUIStyle.CalcSize(countLabel).x + 3f;
			}
			GUILayout.Label(actionLabel, gUIStyle, GUILayout.MaxWidth(num));
			if (usageCount > 0)
			{
				GUILayout.FlexibleSpace();
				GUILayout.Label(text, gUIStyle);
			}
			GUILayout.EndHorizontal();
			Rect lastRect = GUILayoutUtility.GetLastRect();
			if (mousePos.y > scrollPosition.y && mousePos.y < scrollPosition.y + scrollViewHeight && lastRect.Contains(mousePos))
			{
				mouseOverAction = actionType;
			}
			if (mouseOverAction == actionType && eventType == EventType.MouseDown)
			{
				mouseDownAction = actionType;
				SelectAction(actionType, category);
				if (Event.current.button == 1 || EditorGUI.actionKey)
				{
					GenerateActionContextMenu().ShowAsContext();
				}
				if (Event.current.clickCount > 1)
				{
					AddAction();
				}
				GUIUtility.ExitGUI();
				return;
			}
			if (flag)
			{
				beforeSelected = prevAction;
				beforeSelectedCategory = prevActionCategory;
				if (Event.current.type == EventType.Repaint)
				{
					selectedRect = GUILayoutUtility.GetLastRect();
					selectedRect.y -= scrollPosition.y + 20f;
					selectedRect.height += 20f;
				}
			}
			if (prevActionWasSelected)
			{
				afterSelected = actionType;
				afterSelectedCategory = category;
			}
			prevAction = actionType;
			prevActionCategory = category;
			prevActionWasSelected = flag;
		}

		private void AddAction()
		{
			if (!FsmGraphView.EditingDisable)
			{
				if (FsmEditor.SelectedFsm == null)
				{
					AddSelectedActionToNewFSM();
					return;
				}
				AddSelectedActionToState();
				addingAction = true;
			}
		}

		private void DoBottomPanel()
		{
			GUILayout.BeginVertical(FsmEditorStyles.BottomBarBG);
			if (selectedAction != null)
			{
				GUILayout.BeginVertical();
				GUILayout.Space(4f);
				GUILayout.BeginHorizontal();
				GUILayout.Label(Labels.GetActionLabel(selectedAction), FsmEditorStyles.ActionPreviewTitle, GUILayout.MaxWidth(position.width - 30f));
				GUILayout.FlexibleSpace();
				if (Actions.ActionHasSceneGUI(selectedAction))
				{
					GUILayout.BeginVertical();
					GUILayout.Space(2f);
					FsmEditorGUILayout.SceneGizmoIcon(Strings.Tooltip_Uses_scene_gizmos);
					GUILayout.EndVertical();
				}
				if (FsmEditorGUILayout.HelpButton())
				{
					EditorCommands.OpenWikiPage(previewAction);
				}
				GUILayout.EndHorizontal();
				GUILayout.Box(Actions.GetTooltip(selectedAction), FsmEditorStyles.LabelWithWordWrap);
				if (Event.current.type == EventType.Repaint)
				{
					descriptionHeight = GUILayoutUtility.GetLastRect().height;
				}
				HighlighterHelper.EndVertical("Action Description");
				if (!string.IsNullOrEmpty(obsoleteWarning))
				{
					EditorGUILayout.HelpBox(obsoleteWarning, MessageType.Warning);
				}
				ActionEditor.PreviewMode = true;
				GUILayout.Space(5f);
				if (FsmEditorSettings.ShowActionPreview)
				{
					DoSelectedActionPreview();
				}
				ActionEditor.PreviewMode = false;
			}
			GUILayout.EndVertical();
			GUILayout.BeginHorizontal(FsmEditorStyles.ToolbarBottom);
			GUILayout.Space(6f);
			bool flag = GUILayout.Toggle(FsmEditorSettings.ShowActionPreview, FsmEditorContent.ActionPreview, FsmEditorStyles.ToolbarCheckbox);
			if (flag != FsmEditorSettings.ShowActionPreview)
			{
				FsmEditorSettings.ShowActionPreview = flag;
				FsmEditorSettings.SaveSettings();
			}
			HighlighterHelper.FromGUILayout("Preview Toggle");
			if (FsmEditor.SelectedFsm == null)
			{
				EditorGUI.BeginDisabledGroup(Selection.activeGameObject == null);
				if (GUILayout.Button(FsmEditorContent.AddActionToNewFsm, EditorStyles.toolbarButton))
				{
					AddSelectedActionToNewFSM();
				}
			}
			else
			{
				EditorGUI.BeginDisabledGroup(FsmEditor.SelectedState == null || selectedAction == null || FsmGraphView.EditingDisable);
				if (GUILayout.Button(FsmEditorContent.AddActionToState, EditorStyles.toolbarButton))
				{
					AddSelectedActionToState();
				}
			}
			HighlighterHelper.EndDisabledGroup("Add Action");
			GUILayout.EndHorizontal();
		}

		private void DoSelectedActionPreview()
		{
			FsmEditorGUILayout.AutoLabelWidth(position.width);
			previewScrollViewHeight = Mathf.Min(position.height - 150f - descriptionHeight, previewActionGUIHeight);
			previewScrollPosition = EditorGUILayout.BeginScrollView(previewScrollPosition, GUILayout.Height(previewScrollViewHeight));
			GUILayout.BeginVertical(FsmEditorStyles.BottomBarBG);
			GUILayout.Space(5f);
			bool enabled = GUI.enabled;
			GUI.enabled = false;
			FsmEditor.ActionEditor.OnGUI(previewAction);
			GUI.enabled = enabled;
			GUILayout.EndVertical();
			if (Event.current.type == EventType.Repaint)
			{
				float num = previewActionGUIHeight;
				previewActionGUIHeight = GUILayoutUtility.GetLastRect().height;
				if (Math.Abs(previewActionGUIHeight - num) > 1f)
				{
					Repaint();
					autoScroll = true;
				}
			}
			HighlighterHelper.EndScrollView("Action Preview");
		}

		private void HandleKeyboardInput()
		{
			prevAction = null;
			int controlID = GUIUtility.GetControlID(FocusType.Keyboard);
			if (Event.current.GetTypeForControl(controlID) != EventType.KeyDown)
			{
				return;
			}
			switch (Event.current.keyCode)
			{
			case KeyCode.Return:
			case KeyCode.KeypadEnter:
				AddAction();
				break;
			case KeyCode.UpArrow:
				Event.current.Use();
				SelectPreviousAction();
				GUIUtility.ExitGUI();
				break;
			case KeyCode.DownArrow:
				Event.current.Use();
				SelectNextAction();
				GUIUtility.ExitGUI();
				break;
			case KeyCode.Escape:
				if (FsmEditorSettings.CloseActionBrowserOnEnter && string.IsNullOrEmpty(searchString) && !EditorHacks.IsDocked(this))
				{
					Close();
					GUIUtility.ExitGUI();
				}
				break;
			}
		}

		public static void RefreshFilteredList()
		{
			if (!(instance == null))
			{
				instance.FilterActionList();
			}
		}

		private void FilterActionList()
		{
			Actions.FilterActions(searchString, searchBox.SearchMode);
			SanityCheckSelection();
		}

		private void SelectFirstMatchingAction()
		{
			if (Actions.FilteredCategoryIDs.Count != 0)
			{
				int index = Actions.FilteredCategoryIDs[0];
				string text = Actions.Categories[index];
				List<Type> actionsInCategoryFiltered = Actions.GetActionsInCategoryFiltered(text);
				SelectAction(actionsInCategoryFiltered[0], text);
			}
		}

		private void SelectAction(Type actionType, string category)
		{
			if (!(actionType == null) && actionType.IsSubclassOf(typeof(FsmStateAction)))
			{
				autoScroll = true;
				Repaint();
				if (!(actionType == selectedAction) || !(category == selectedActionCategory))
				{
					selectedAction = actionType;
					selectedActionCategory = category;
					obsoleteWarning = CustomAttributeHelpers.GetObsoleteMessage(selectedAction);
					previewAction = (FsmStateAction)Activator.CreateInstance(actionType);
					previewAction.Reset();
					FsmEditorSettings.SelectedActionCategory = Actions.GetCategoryIndex(category);
					FsmEditorSettings.SaveSettings();
				}
			}
		}

		private void StartDragAction(Type actionType, string category)
		{
			DragAndDropManager.StartAddAction(actionType);
			SelectAction(actionType, category);
		}

		private void SelectPreviousAction()
		{
			if (!(selectedAction == null) && !(beforeSelected == null))
			{
				SelectAction(beforeSelected, beforeSelectedCategory);
			}
		}

		private void SelectNextAction()
		{
			if (!(selectedAction == null) && !(afterSelected == null))
			{
				SelectAction(afterSelected, afterSelectedCategory);
			}
		}

		public void ClearSearch()
		{
			searchBox.Clear();
			searchString = "";
			UpdateSearchResults();
			Repaint();
		}

		public void SelectNone()
		{
			previewAction = null;
			selectedAction = null;
			selectedActionCategory = "";
			obsoleteWarning = "";
			Repaint();
		}

		private GenericMenu GenerateActionContextMenu()
		{
			GenericMenu genericMenu = new GenericMenu();
			if (selectedAction == null)
			{
				genericMenu.AddDisabledItem(new GUIContent("Select an Action"));
				return genericMenu;
			}
			if (FsmSearch.GetUsageCount(selectedAction) == 0)
			{
				genericMenu.AddDisabledItem(new GUIContent(Strings.Menu_Find_Action));
			}
			else
			{
				foreach (FsmInfo item in FsmSearch.GetUsage(selectedAction))
				{
					genericMenu.AddItem(new GUIContent($"{Strings.Menu_Find_Action}/{item.AsMenuItemActionSelector()}"), on: false, FsmInfo.SelectFsmInfo, item);
				}
			}
			if (FsmEditor.SelectedFsm == null || FsmEditor.SelectedState == null)
			{
				genericMenu.AddDisabledItem(new GUIContent(Strings.Menu_Select_a_State_to_add_Actions));
			}
			else
			{
				genericMenu.AddSeparator("");
				genericMenu.AddItem(new GUIContent(Strings.Menu_Add_to_Top_of_Action_List), on: false, AddSelectedActionToTop);
				if (FsmEditor.StateInspector.SelectedAction == null)
				{
					genericMenu.AddDisabledItem(new GUIContent(Strings.Menu_Add_Before_Selected_Action));
					genericMenu.AddDisabledItem(new GUIContent(Strings.Menu_Add_After_Selected_Action));
				}
				else
				{
					genericMenu.AddItem(new GUIContent(Strings.Menu_Add_Before_Selected_Action), on: false, AddSelectedActionBefore);
					genericMenu.AddItem(new GUIContent(Strings.Menu_Add_After_Selected_Action), on: false, AddSelectedActionAfter);
				}
				genericMenu.AddItem(new GUIContent(Strings.Menu_Add_to_End_of_Action_List), on: false, AddSelectedActionToEnd);
			}
			genericMenu.AddSeparator("");
			genericMenu.AddItem(new GUIContent(Strings.Menu_Find_Script), on: false, ActionScripts.PingAssetByType, selectedAction);
			genericMenu.AddItem(new GUIContent(Strings.Menu_Select_Script), on: false, ActionScripts.SelectAssetByType, selectedAction);
			genericMenu.AddItem(new GUIContent(Strings.Menu_Edit_Script), on: false, ActionScripts.EditAssetByType, selectedAction);
			genericMenu.AddSeparator("");
			if (Actions.CategoryContainsAction("Favorites", selectedAction))
			{
				genericMenu.AddItem(new GUIContent(Strings.Menu_Remove_From_Favorrites), on: false, RemoveFromFavorites, selectedAction);
			}
			else
			{
				genericMenu.AddItem(new GUIContent(Strings.Menu_Add_To_Favorites), on: false, AddToFavorites, selectedAction);
			}
			if (Actions.CategoryContainsAction("Recent", selectedAction))
			{
				genericMenu.AddItem(new GUIContent("Remove from Recent List"), on: false, () =>
				{
					Actions.RemoveActionFromCategory("Recent", selectedAction);
				});
			}
			return genericMenu;
		}

		public void FinishAddAction()
		{
			if (!(instance == null))
			{
				AddActionToRecent(instance.selectedAction);
				if (FsmEditorSettings.CloseActionBrowserOnEnter && !EditorHacks.IsDocked(this))
				{
					instance.Close();
				}
				GUIHelpers.SafeExitGUI();
				Repaint();
			}
		}

		public static void AddActionToRecent(Type actionType)
		{
			Actions.InsertActionAtTopOfCategory("Recent", actionType);
			EnforceRecentCategorySize();
			RefreshFilteredList();
		}

		private void AddSelectedActionToState()
		{
			if (!(selectedAction == null) && FsmEditor.SelectedState != null)
			{
				FsmEditor.StateInspector.AddAction(selectedAction);
				FinishAddAction();
			}
		}

		private void AddSelectedActionToTop()
		{
			if (!(selectedAction == null) && FsmEditor.SelectedState != null)
			{
				FsmEditor.StateInspector.AddActionToTop(selectedAction);
				FinishAddAction();
			}
		}

		private void AddSelectedActionToEnd()
		{
			if (!(selectedAction == null) && FsmEditor.SelectedState != null)
			{
				FsmEditor.StateInspector.AddActionToEnd(selectedAction);
				FinishAddAction();
			}
		}

		private void AddSelectedActionBefore()
		{
			if (!(selectedAction == null) && FsmEditor.SelectedState != null)
			{
				FsmEditor.StateInspector.AddActionBeforeSelectedAction(selectedAction);
				FinishAddAction();
			}
		}

		private void AddSelectedActionAfter()
		{
			if (!(selectedAction == null) && FsmEditor.SelectedState != null)
			{
				FsmEditor.StateInspector.AddActionAfterSelectedAction(selectedAction);
				FinishAddAction();
			}
		}

		private void AddSelectedActionToNewFSM()
		{
			if (!(selectedAction == null) && !(Selection.activeGameObject == null))
			{
				FsmEditor.AddFsm();
				FsmEditor.StateInspector.AddAction(selectedAction);
				FinishAddAction();
			}
		}

		private GenericMenu GenerateSettingsMenu()
		{
			GenericMenu genericMenu = new GenericMenu();
			genericMenu.AddItem(new GUIContent(Strings.Menu_Show_Preview), FsmEditorSettings.ShowActionPreview, ToggleShowActionPreview);
			genericMenu.AddItem(new GUIContent(Strings.Menu_Hide_Obsolete_Actions), FsmEditorSettings.HideObsoleteActions, ToggleHideObsoleteActions);
			genericMenu.AddItem(new GUIContent(Strings.Menu_Show_Used_Actions_Only), FsmEditorSettings.ShowUsedActionsOnly, ToggleShowUsedActionsOnly);
			genericMenu.AddItem(new GUIContent(Strings.Menu_Auto_Refresh_Action_Usage), FsmEditorSettings.AutoRefreshActionUsage, () =>
			{
				ToggleAutoRefreshActionUsage();
				if (FsmEditorSettings.AutoRefreshActionUsage)
				{
					RefreshActionUsage();
				}
			});
			genericMenu.AddItem(new GUIContent(Strings.Menu_Close_Window_After_Adding_Action), FsmEditorSettings.CloseActionBrowserOnEnter, ToggleCloseActionBrowser);
			genericMenu.AddSeparator("");
			genericMenu.AddItem(new GUIContent(Strings.Menu_Tools_Custom_Action_Wizard), on: false, OpenCustomActionWizard);
			genericMenu.AddItem(new GUIContent(Strings.Menu_Tools_Select_Used_Actions_in_Project_View), on: false, ActionScripts.SelectUsedActions);
			genericMenu.AddItem(new GUIContent(Strings.Menu_Tools_Select_Filtered_Actions_in_Project_View), on: false, ActionScripts.SelectFilteredActions);
			string text = Strings.Menu_Recent_Category_Size + "/";
			genericMenu.AddItem(new GUIContent(text + "10"), FsmEditorSettings.ActionBrowserRecentSize == 10, SetRecentSize, 10);
			genericMenu.AddItem(new GUIContent(text + "20"), FsmEditorSettings.ActionBrowserRecentSize == 20, SetRecentSize, 20);
			genericMenu.AddItem(new GUIContent(text + "50"), FsmEditorSettings.ActionBrowserRecentSize == 50, SetRecentSize, 50);
			genericMenu.AddItem(new GUIContent(text + "100"), FsmEditorSettings.ActionBrowserRecentSize == 100, SetRecentSize, 100);
			genericMenu.AddSeparator(text);
			genericMenu.AddItem(new GUIContent(text + Strings.Menu_Clear_List), on: false, ClearRecentCategory);
			genericMenu.AddSeparator("");
			genericMenu.AddItem(new GUIContent(Strings.Menu_Disable_Window_When_Playing), FsmEditorSettings.DisableActionBrowerWhenPlaying, ToggleDisableWhenPlayingSetting);
			return genericMenu;
		}

		public static void OpenCustomActionWizard()
		{
			EditorWindow.GetWindow<CustomActionWizard>(utility: true);
		}

		private static void ClearRecentCategory()
		{
			List<Type> actionsInCategory = Actions.GetActionsInCategory("Recent");
			if (actionsInCategory != null)
			{
				actionsInCategory.Clear();
				RefreshFilteredList();
			}
		}

		private static void SetRecentSize(object userdata)
		{
			FsmEditorSettings.ActionBrowserRecentSize = (int)userdata;
			FsmEditorSettings.SaveSettings();
			EnforceRecentCategorySize();
		}

		private static void EnforceRecentCategorySize()
		{
			int actionBrowserRecentSize = FsmEditorSettings.ActionBrowserRecentSize;
			List<Type> actionsInCategory = Actions.GetActionsInCategory("Recent");
			if (actionsInCategory.Count > actionBrowserRecentSize)
			{
				actionsInCategory.RemoveRange(actionBrowserRecentSize, actionsInCategory.Count - actionBrowserRecentSize);
			}
		}

		private void ToggleShowUsedActionsOnly()
		{
			FsmEditorSettings.ShowUsedActionsOnly = !FsmEditorSettings.ShowUsedActionsOnly;
			FsmEditorSettings.SaveSettings();
			FilterActionList();
			Repaint();
		}

		private void ToggleShowActionPreview()
		{
			FsmEditorSettings.ShowActionPreview = !FsmEditorSettings.ShowActionPreview;
			FsmEditorSettings.SaveSettings();
			Repaint();
		}

		private void ToggleHideObsoleteActions()
		{
			FsmEditorSettings.HideObsoleteActions = !FsmEditorSettings.HideObsoleteActions;
			FsmEditorSettings.SaveSettings();
			Actions.BuildList();
			FilterActionList();
			Repaint();
		}

		private static void ToggleCloseActionBrowser()
		{
			FsmEditorSettings.CloseActionBrowserOnEnter = !FsmEditorSettings.CloseActionBrowserOnEnter;
			FsmEditorSettings.SaveSettings();
		}

		private static void ToggleAutoRefreshActionUsage()
		{
			FsmEditorSettings.AutoRefreshActionUsage = !FsmEditorSettings.AutoRefreshActionUsage;
			FsmEditorSettings.SaveSettings();
		}

		private static void ToggleDisableWhenPlayingSetting()
		{
			FsmEditorSettings.DisableActionBrowerWhenPlaying = !FsmEditorSettings.DisableActionBrowerWhenPlaying;
			FsmEditorSettings.SaveSettings();
		}
	}
}
