using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class FsmTemplateSelector : BaseEditorWindow
	{
		private static FsmTemplateSelector instance;

		private SearchBox searchBox;

		private string searchString = "";

		private Vector2 scrollPosition;

		private FsmTemplate selectedTemplate;

		private FsmTemplate prevTemplate;

		private FsmTemplate beforeSelected;

		private FsmTemplate afterSelected;

		private string selectedTemplateCategory;

		private float scrollViewHeight;

		private float descriptionHeight;

		private Rect selectedRect;

		private bool autoScroll;

		private Vector2 mousePos;

		private FsmTemplate mouseOverTemplate;

		private FsmTemplate mouseDownTemplate;

		private string mouseOverCategory;

		private int selectedCategory = -1;

		private string selectedCategoryName;

		private List<FsmVariable> inputVariables = new List<FsmVariable>();

		private List<FsmVariable> outputVariables = new List<FsmVariable>();

		private float previewScrollViewHeight;

		private Vector2 previewScrollPosition;

		private float previewTemplateGUIHeight;

		private readonly List<FsmTemplate> filteredTemplates = new List<FsmTemplate>();

		private readonly List<string> filteredCategoryLookup = new List<string>();

		private readonly List<string> filteredCategories = new List<string>();

		private readonly List<int> filteredCategoryIDs = new List<int>();

		private static FsmTemplate delayedSelectTemplate;

		private readonly GUIContent countLabel = new GUIContent();

		public static void Refresh()
		{
			if (!(instance == null))
			{
				instance.ResetView();
			}
		}

		public static void FindTemplateInBrowser(FsmTemplate template)
		{
			EditorApplication.ExecuteMenuItem("PlayMaker/Editor Windows/Templates Browser");
			Refresh();
			delayedSelectTemplate = template;
			EditorApplication.update = (EditorApplication.CallbackFunction)Delegate.Combine(EditorApplication.update, new EditorApplication.CallbackFunction(DelayedSelectTemplate));
		}

		private static void DelayedSelectTemplate()
		{
			if (!(instance == null))
			{
				instance.SelectTemplate(delayedSelectTemplate);
				EditorApplication.update = (EditorApplication.CallbackFunction)Delegate.Remove(EditorApplication.update, new EditorApplication.CallbackFunction(DelayedSelectTemplate));
			}
		}

		public override void Initialize()
		{
			if (instance == null)
			{
				instance = this;
			}
			isToolWindow = true;
			minSize = new Vector2(200f, 250f);
			wantsMouseMove = true;
			InitSearchBox();
			SelectTemplate(null);
			BuildFilteredList();
			OpenCategory(FsmEditorSettings.SelectedTemplateCategory);
			Undo.undoRedoPerformed = (Undo.UndoRedoCallback)Delegate.Combine(Undo.undoRedoPerformed, new Undo.UndoRedoCallback(UndoRedoPerformed));
			FsmEditor.OnFsmControlsChanged = (Action<Fsm>)Delegate.Combine(FsmEditor.OnFsmControlsChanged, new Action<Fsm>(RebuildControls));
		}

		public void OnFocus()
		{
			mouseDownTemplate = null;
		}

		public override void InitWindowTitle()
		{
			SetTitle(Strings.TemplateSelector_Title);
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

		private void OnDisable()
		{
			if (instance == this)
			{
				instance = null;
			}
			Undo.undoRedoPerformed = (Undo.UndoRedoCallback)Delegate.Remove(Undo.undoRedoPerformed, new Undo.UndoRedoCallback(UndoRedoPerformed));
			FsmEditor.OnFsmControlsChanged = (Action<Fsm>)Delegate.Remove(FsmEditor.OnFsmControlsChanged, new Action<Fsm>(RebuildControls));
		}

		public override void DoGUI()
		{
			HandleKeyboardInput();
			DoToolbar();
			DoHints();
			DoTemplateList();
			DoBottomPanel();
			HandleDragAndDrop();
		}

		private void HandleDragAndDrop()
		{
			if (eventType == EventType.DragUpdated || eventType == EventType.DragPerform)
			{
				DragAndDrop.visualMode = DragAndDropVisualMode.Move;
				if (mouseOverCategory != null && mouseOverCategory != selectedTemplateCategory && eventType == EventType.DragPerform)
				{
					Templates.SetCategory(selectedTemplate, mouseOverCategory);
					SelectTemplate(selectedTemplate);
					ResetView();
					GUIHelpers.SafeExitGUI();
				}
				if (eventType == EventType.DragPerform)
				{
					ResetDragAndDrop();
				}
				Event.current.Use();
			}
		}

		private void ResetDragAndDrop()
		{
			DragAndDropManager.Reset();
			mouseDownTemplate = null;
		}

		private void DoHints()
		{
			if (FsmEditorSettings.ShowHints)
			{
				GUILayout.Box(Strings.Hint_Template_Selector, FsmEditorStyles.HintBox);
			}
		}

		private void DoToolbar()
		{
			GUILayout.BeginHorizontal(EditorStyles.toolbar);
			GUILayout.Space(4f);
			searchBox.OnGUI();
			GUILayout.Space(10f);
			GUILayout.EndHorizontal();
		}

		private void FixCategorySelection()
		{
			if (!(selectedTemplate == null) && !(selectedTemplate.Category == selectedCategoryName))
			{
				if (string.IsNullOrEmpty(selectedTemplate.Category))
				{
					selectedCategory = 0;
				}
				else
				{
					selectedCategory = Templates.Categories.IndexOf(selectedTemplate.Category);
				}
			}
		}

		private void DoTemplateList()
		{
			if (isRepaint)
			{
				mouseOverCategory = null;
			}
			scrollPosition = GUILayout.BeginScrollView(scrollPosition, false, false);
			mouseOverTemplate = null;
			if (Event.current.isMouse)
			{
				mousePos = Event.current.mousePosition;
			}
			FixCategorySelection();
			if (string.IsNullOrEmpty(searchString))
			{
				DoFullTemplateList();
			}
			else
			{
				DoFilteredTemplateList();
			}
			if (GUIHelpers.ClickableEmptySpace())
			{
				Deselect();
			}
			HighlighterHelper.EndScrollView("Templates List");
			DoAutoScroll();
		}

		private void DoFilteredTemplateList()
		{
			foreach (int filteredCategoryID in filteredCategoryIDs)
			{
				GUILayout.BeginVertical();
				DoCategoryButton(filteredCategoryID);
				string text = Templates.Categories[filteredCategoryID];
				for (int i = 0; i < filteredTemplates.Count; i++)
				{
					if (filteredCategoryLookup[i] == text)
					{
						DoTemplateGUI(filteredTemplates[i]);
					}
				}
				GUILayout.EndVertical();
				if (isRepaint && GUILayoutUtility.GetLastRect().Contains(Event.current.mousePosition))
				{
					mouseOverCategory = text;
				}
			}
		}

		private void DoFullTemplateList()
		{
			foreach (int filteredCategoryID in filteredCategoryIDs)
			{
				if (DoCategoryButton(filteredCategoryID))
				{
					OpenCategory(filteredCategoryID);
				}
				else
				{
					CloseCategory(filteredCategoryID);
				}
				if (selectedCategory == filteredCategoryID)
				{
					DoTemplateCategory(selectedCategoryName);
				}
			}
		}

		private bool DoCategoryButton(int categoryIndex)
		{
			string text = Templates.Categories[categoryIndex];
			Texture categoryIcon = Actions.GetCategoryIcon(text);
			GUIContent content = FsmEditorContent.TempContent(text);
			Rect rect = GUILayoutUtility.GetRect(content, FsmEditorStyles.ActionCategory);
			bool result = GUI.Toggle(rect, FsmEditorSettings.SelectedTemplateCategory == categoryIndex, content, FsmEditorStyles.ActionCategory);
			if (isRepaint)
			{
				Rect rect2 = new Rect(rect);
				rect2.x += 6f;
				rect2.y += 3f;
				float width = (rect2.height = 16f);
				rect2.width = width;
				GUIStyle.none.Draw(rect2, categoryIcon);
				int numTemplatesInCategory = Templates.GetNumTemplatesInCategory(text);
				if (numTemplatesInCategory > 0)
				{
					FsmEditorStyles.ActionCategoryCount.Draw(rect, "[" + numTemplatesInCategory + "]");
				}
				if (GUILayoutUtility.GetLastRect().Contains(Event.current.mousePosition))
				{
					mouseOverCategory = text;
				}
			}
			return result;
		}

		private void OpenCategory(int i, bool force = false)
		{
			if (selectedCategory != i || force)
			{
				selectedCategory = i;
				selectedCategoryName = Templates.Categories[i];
				FsmEditorSettings.SelectedTemplateCategory = i;
				FsmEditorSettings.SaveSettings();
				Repaint();
			}
		}

		private void CloseCategory(int i)
		{
			if (FsmEditorSettings.SelectedTemplateCategory == i)
			{
				selectedCategory = -1;
				selectedCategoryName = "";
				selectedTemplate = null;
				FsmEditorSettings.SelectedTemplateCategory = -1;
				FsmEditorSettings.SaveSettings();
				Repaint();
			}
		}

		private void DoTemplateCategory(string category)
		{
			if (string.IsNullOrEmpty(category))
			{
				return;
			}
			foreach (FsmTemplate item in Templates.GetTemplatesInCategory(category))
			{
				DoTemplateGUI(item);
			}
		}

		private void DoTemplateGUI(FsmTemplate template)
		{
			if (template == null)
			{
				return;
			}
			bool flag = template == selectedTemplate;
			GUIStyle style = (flag ? FsmEditorStyles.ActionItemSelected : FsmEditorStyles.ActionItem);
			GUIStyle gUIStyle = (flag ? FsmEditorStyles.ActionLabelSelected : FsmEditorStyles.ActionLabel);
			GUILayout.BeginHorizontal(style);
			int count = FsmSearch.GetTemplateAllUsageList(template).Count;
			string text = ((count > 0) ? string.Format(Strings.ActionSelector_Count_Postfix, count) : "");
			float num = position.width - 42f;
			if (count > 0)
			{
				countLabel.text = text;
				num -= gUIStyle.CalcSize(countLabel).x + 3f;
			}
			GUILayout.Label(template.name, gUIStyle, GUILayout.MaxWidth(num));
			if (count > 0)
			{
				GUILayout.FlexibleSpace();
				GUILayout.Label(text, gUIStyle);
			}
			GUILayout.EndHorizontal();
			Rect lastRect = GUILayoutUtility.GetLastRect();
			if (mousePos.y > scrollPosition.y && mousePos.y < scrollPosition.y + scrollViewHeight && lastRect.Contains(mousePos))
			{
				mouseOverTemplate = template;
			}
			if (mouseOverTemplate == template)
			{
				if (eventType == EventType.MouseDown)
				{
					mouseDownTemplate = template;
					if (Event.current.button == 1 || EditorGUI.actionKey)
					{
						TemplateContextMenu(template);
					}
				}
				if (eventType == EventType.MouseUp)
				{
					if (template == mouseDownTemplate)
					{
						ResetDragAndDrop();
						SelectTemplate(template);
						GUIUtility.ExitGUI();
					}
					ResetDragAndDrop();
					return;
				}
				if (eventType == EventType.MouseDrag && mouseDownTemplate != null)
				{
					DragAndDropManager.StartAddTemplate(mouseDownTemplate);
					return;
				}
			}
			if (isRepaint && template.fsm.HasErrors)
			{
				Rect rect = new Rect(GUILayoutUtility.GetLastRect());
				rect.width = 14f;
				rect.height = 14f;
				GUI.DrawTexture(rect, FsmEditorStyles.Errors);
			}
			if (template == selectedTemplate)
			{
				beforeSelected = prevTemplate;
				if (isRepaint)
				{
					selectedRect = GUILayoutUtility.GetLastRect();
					selectedRect.y -= scrollPosition.y;
				}
			}
			if (prevTemplate == selectedTemplate)
			{
				afterSelected = template;
			}
			prevTemplate = template;
		}

		private void SelectTemplate(FsmTemplate template)
		{
			autoScroll = true;
			Repaint();
			selectedTemplate = template;
			if (selectedTemplate != null)
			{
				selectedTemplateCategory = Templates.GetCategory(selectedTemplate);
				OpenCategory(Templates.GetCategoryIndex(selectedTemplateCategory));
				selectedTemplate = template;
				if (!searchBox.HasFocus)
				{
					Keyboard.ResetFocus();
				}
				if (!FsmEditorSettings.LockGraphView)
				{
					FsmEditor.SelectFsm(template.fsm);
				}
				BuildControls();
			}
		}

		private void RebuildControls(Fsm fsm)
		{
			if (!(fsm.OwnerObject != selectedTemplate))
			{
				BuildControls();
				Repaint();
			}
		}

		private void BuildControls()
		{
			List<FsmVariable> fsmVariableList = FsmVariable.GetFsmVariableList(selectedTemplate);
			inputVariables = fsmVariableList.Where((FsmVariable x) => x.ShowInInspector).ToList();
			outputVariables = fsmVariableList.Where((FsmVariable x) => x.IsOutput).ToList();
		}

		private void ResetView()
		{
			Templates.InitList();
			BuildFilteredList();
			if (selectedTemplate != null)
			{
				SelectTemplate(selectedTemplate);
			}
			else
			{
				OpenCategory(selectedCategory, force: true);
			}
			ResetDragAndDrop();
			Repaint();
		}

		private void UndoRedoPerformed()
		{
			searchBox.Focus();
			Templates.InitList();
			ResetView();
		}

		private void SelectPrevious()
		{
			if (!(selectedTemplate == null) && !(beforeSelected == null))
			{
				SelectTemplate(beforeSelected);
			}
		}

		private void SelectNext()
		{
			if (!(selectedTemplate == null) && !(afterSelected == null))
			{
				SelectTemplate(afterSelected);
			}
		}

		private void DoAutoScroll()
		{
			if (isRepaint && autoScroll)
			{
				scrollViewHeight = GUILayoutUtility.GetLastRect().height;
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

		private void Deselect()
		{
			selectedTemplate = null;
			FsmEditor.Instance.OnSelectionChange();
			Keyboard.ResetFocus();
			Repaint();
			GUIHelpers.SafeExitGUI();
		}

		private void DoBottomPanel()
		{
			if (selectedTemplate != null)
			{
				GUILayout.BeginVertical(FsmEditorStyles.BottomBarBG);
				GUILayout.BeginVertical();
				GUILayout.Space(4f);
				GUILayout.BeginHorizontal();
				GUILayout.Label(selectedTemplate.name, FsmEditorStyles.ActionPreviewTitle, GUILayout.MaxWidth(position.width - 30f));
				GUILayout.FlexibleSpace();
				if (FsmEditorGUILayout.HelpButton())
				{
					if (!string.IsNullOrEmpty(selectedTemplate.fsm.DocUrl))
					{
						Application.OpenURL(selectedTemplate.fsm.DocUrl);
					}
					else
					{
						EditorCommands.OpenWikiPage(WikiPages.TemplatesBrowser);
					}
				}
				GUILayout.EndHorizontal();
				string text = selectedTemplate.fsm.Description;
				bool flag = !string.IsNullOrEmpty(text);
				if (!flag)
				{
					text = Strings.Label_No_Description;
				}
				EditorGUI.BeginDisabledGroup(!flag);
				GUILayout.Box(text, FsmEditorStyles.LabelWithWordWrap);
				EditorGUI.EndDisabledGroup();
				if (isRepaint)
				{
					descriptionHeight = GUILayoutUtility.GetLastRect().height;
				}
				HighlighterHelper.EndVertical("Template Description");
				ActionEditor.PreviewMode = true;
				GUILayout.Space(5f);
				if (FsmEditorSettings.ShowTemplatePreview)
				{
					DoTemplatePreview();
				}
				ActionEditor.PreviewMode = false;
				GUILayout.EndVertical();
			}
			GUILayout.BeginHorizontal(FsmEditorStyles.ToolbarBottom);
			GUILayout.Space(6f);
			bool flag2 = GUILayout.Toggle(FsmEditorSettings.ShowTemplatePreview, Strings.ActionSelector_Preview, FsmEditorStyles.ToolbarCheckbox);
			if (flag2 != FsmEditorSettings.ShowTemplatePreview)
			{
				FsmEditorSettings.ShowTemplatePreview = flag2;
				FsmEditorSettings.SaveSettings();
			}
			HighlighterHelper.FromGUILayout("Preview");
			GUILayout.FlexibleSpace();
			GUILayout.EndHorizontal();
		}

		private void DoTemplatePreview()
		{
			EditorGUIUtility.wideMode = true;
			FsmEditorGUILayout.AutoLabelWidth(position.width);
			int num = ((inputVariables != null) ? inputVariables.Count : 0);
			int num2 = ((outputVariables != null) ? outputVariables.Count : 0);
			bool flag = num + num2 > 0;
			if (flag)
			{
				FsmEditorGUILayout.Divider();
			}
			previewScrollViewHeight = Mathf.Min(position.height - 150f - descriptionHeight, previewTemplateGUIHeight);
			previewScrollPosition = EditorGUILayout.BeginScrollView(previewScrollPosition, GUILayout.Height(previewScrollViewHeight));
			GUILayout.BeginVertical();
			EditorGUI.BeginDisabledGroup(disabled: true);
			if (num > 0)
			{
				GUILayout.Space(4f);
				GUILayout.Label(Strings.Label_Inputs, EditorStyles.boldLabel);
				FsmVariable.DoVariableListGUI(inputVariables);
			}
			if (num2 > 0)
			{
				GUILayout.Space(4f);
				GUILayout.Label(Strings.Label_Outputs, EditorStyles.boldLabel);
				FsmVariable.DoVariableListGUI(outputVariables);
			}
			EditorGUI.EndDisabledGroup();
			GUILayout.EndVertical();
			if (isRepaint)
			{
				float num3 = previewTemplateGUIHeight;
				previewTemplateGUIHeight = GUILayoutUtility.GetLastRect().height + (float)(flag ? 5 : 0);
				if (Math.Abs(previewTemplateGUIHeight - num3) > 1f)
				{
					Repaint();
					autoScroll = true;
				}
			}
			HighlighterHelper.EndScrollView("Template Preview");
		}

		private void HandleKeyboardInput()
		{
			int controlID = GUIUtility.GetControlID(FocusType.Keyboard);
			if (currentEvent.GetTypeForControl(controlID) == EventType.KeyDown)
			{
				switch (currentEvent.keyCode)
				{
				case KeyCode.UpArrow:
					currentEvent.Use();
					SelectPrevious();
					GUIUtility.ExitGUI();
					break;
				case KeyCode.DownArrow:
					currentEvent.Use();
					SelectNext();
					GUIUtility.ExitGUI();
					break;
				case KeyCode.Escape:
					currentEvent.Use();
					Deselect();
					GUIUtility.ExitGUI();
					break;
				}
			}
		}

		private void UpdateSearchResults()
		{
			searchString = searchBox.SearchString;
			if (!string.IsNullOrEmpty(searchString))
			{
				BuildFilteredList();
				SelectFirstMatchingTemplate();
			}
		}

		[Localizable(false)]
		private void BuildFilteredList()
		{
			Templates.Init();
			filteredTemplates.Clear();
			filteredCategories.Clear();
			filteredCategoryLookup.Clear();
			filteredCategoryIDs.Clear();
			string[] filter = searchString.ToUpper().Split(' ');
			foreach (FsmTemplate item in Templates.List)
			{
				if (!(item == null) && (string.IsNullOrEmpty(searchString) || TemplateMatchesFilter(item, filter)) && item.name != null)
				{
					filteredTemplates.Add(item);
					string category = Templates.GetCategory(item);
					int categoryIndex = Templates.GetCategoryIndex(category);
					filteredCategoryLookup.Add(category);
					if (!filteredCategories.Contains(category))
					{
						filteredCategories.Add(category);
					}
					if (!filteredCategoryIDs.Contains(categoryIndex))
					{
						filteredCategoryIDs.Add(categoryIndex);
					}
				}
			}
		}

		private bool TemplateMatchesFilter(FsmTemplate template, IEnumerable<string> filter)
		{
			List<string> filter2 = filter.ToList();
			bool flag = TemplateNameMatchesFilter(template, filter2);
			if (flag || searchBox.SearchMode == 0)
			{
				return flag;
			}
			return TemplateDescriptionMatchesFilter(template, filter2);
		}

		[Localizable(false)]
		private static bool TemplateNameMatchesFilter(FsmTemplate template, IEnumerable<string> filter)
		{
			if (template == null)
			{
				return false;
			}
			string text = template.name.ToUpper().Replace(" ", "");
			foreach (string item in filter)
			{
				if (!text.Contains(item))
				{
					return false;
				}
			}
			return true;
		}

		private static bool TemplateDescriptionMatchesFilter(FsmTemplate template, IEnumerable<string> filter)
		{
			string text = template.fsm.Description.ToUpper();
			foreach (string item in filter)
			{
				if (!text.Contains(item))
				{
					return false;
				}
			}
			return true;
		}

		private void SelectFirstMatchingTemplate()
		{
			if (filteredCategories.Count == 0)
			{
				return;
			}
			string text = filteredCategories[0];
			for (int i = 0; i < filteredTemplates.Count; i++)
			{
				if (filteredCategoryLookup[i] == text)
				{
					SelectTemplate(filteredTemplates[i]);
					break;
				}
			}
		}

		private void TemplateContextMenu(FsmTemplate template)
		{
			GenericMenu genericMenu = Menus.TemplateUsageMenu(template, findInBrowser: false);
			genericMenu.AddSeparator("");
			genericMenu.AddItem(new GUIContent(Strings.Command_Ping_Template_Asset), on: false, PingTemplate, template);
			genericMenu.AddSeparator("");
			genericMenu.AddItem(new GUIContent(Strings.Command_Delete), on: false, DeleteTemplate, template);
			genericMenu.ShowAsContext();
		}

		private void PingTemplate(object userdata)
		{
			FsmTemplate fsmTemplate = userdata as FsmTemplate;
			if (fsmTemplate != null)
			{
				EditorGUIUtility.PingObject(fsmTemplate);
			}
		}

		private void DeleteTemplate(object userdata)
		{
			if (!Dialogs.AreYouSure(Strings.Dialog_Delete_Template, Strings.Label_You_cannot_undo_this_action))
			{
				return;
			}
			FsmTemplate fsmTemplate = userdata as FsmTemplate;
			if (fsmTemplate != null)
			{
				if (FsmEditor.SelectedTemplate == fsmTemplate)
				{
					FsmEditor.Instance.OnSelectionChange();
				}
				AssetDatabase.DeleteAsset(AssetDatabase.GetAssetPath(fsmTemplate));
			}
		}
	}
}
