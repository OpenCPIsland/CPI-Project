using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class FsmVariablesEditor
	{
		public delegate void ContextClickVariable(FsmVariable variable);

		private readonly EditorWindow window;

		private FsmVariables target;

		private Owner owner;

		private Fsm subFsm;

		private bool editingGlobalVariables;

		private bool editingAsset;

		private List<FsmVariable> fsmVariables = new List<FsmVariable>();

		private bool restoreSelection;

		private ScrollView scrollView;

		private Rect selectedRect;

		private FsmVariable selectedFsmVariable;

		private bool isVariableSelected;

		private int selectedIndex = -1;

		private Rect editArea;

		private TextField editNameTextField;

		private TextField addVariableTextField;

		private TextField categoryTextField;

		private readonly List<EditableLabel> categoryLabels = new List<EditableLabel>();

		private bool sortByVariableType;

		private VariableTypeMenu _typeMenu;

		private FsmVariable tempNewVariable;

		private bool draggingSplitter;

		private Rect splitterRect;

		private float fixedHeight;

		private List<FsmVariable> filteredVariables = new List<FsmVariable>();

		private string searchString;

		private SearchBox searchBox;

		private bool isRepaint;

		public ContextClickVariable VariableContextClicked;

		public EditorApplication.CallbackFunction SettingsButtonClicked;

		public Action RefreshButtonClicked;

		private bool needsReset;

		public FsmVariable SelectedVariable => selectedFsmVariable;

		private bool groupInputOutput
		{
			get
			{
				if (FsmEditorSettings.GroupVariableInputOutputs)
				{
					return !editingGlobalVariables;
				}
				return false;
			}
		}

		private VariableTypeMenu typeMenu => _typeMenu ?? (_typeMenu = new VariableTypeMenu());

		public FsmVariablesEditor(EditorWindow window, UnityEngine.Object owner)
		{
			this.window = window;
			SetTarget(owner);
		}

		public FsmVariablesEditor(EditorWindow window, Fsm fsm)
		{
			this.window = window;
			SetTarget(fsm);
		}

		public void SetTarget(UnityEngine.Object newOwner)
		{
			if (owner == null || !(newOwner == owner.Object))
			{
				owner = Owner.Create(newOwner);
				target = owner.FsmVariables;
				subFsm = null;
				Reset();
			}
		}

		public void SetTarget(Fsm fsm)
		{
			if (fsm == null)
			{
				target = null;
			}
			else if (target != fsm.Variables)
			{
				owner = Owner.Create(fsm);
				target = fsm.Variables;
				subFsm = fsm;
				Reset();
			}
		}

		public void Reset()
		{
			needsReset = false;
			editingGlobalVariables = owner.IsPlayMakerGlobals;
			editingAsset = owner.IsAsset;
			FsmEditor.ReloadFSM();
			if (!editingGlobalVariables && FsmEditorSettings.AutoRefreshFsmInfo && FsmSearch.FsmUsesGlobalVariables(owner.Fsm))
			{
				FsmSearch.RefreshAll();
			}
			BuildFsmVariableList();
			SanityCheckSelection();
			FsmEditor.Repaint(instant: true);
			FsmEditor.RepaintAll();
			restoreSelection = true;
			tempNewVariable = new FsmVariable(null, new FsmFloat());
		}

		private void InitControls()
		{
			FsmVariableEditor.UnityInspectorMode = false;
			if (this.searchBox == null)
			{
				this.searchBox = new SearchBox(window)
				{
					SearchModes = new string[1] { "Name" },
					HasPopupSearchModes = true
				};
				SearchBox searchBox = this.searchBox;
				searchBox.SearchChanged = (EditorApplication.CallbackFunction)Delegate.Combine(searchBox.SearchChanged, new EditorApplication.CallbackFunction(UpdateSearchResults));
			}
			if (categoryTextField == null)
			{
				categoryTextField = new TextField(window, FsmEditorContent.EditCategoryLabel)
				{
					EditCommited = SetVariableCategory,
					FocusLost = SetVariableCategory,
					AutoCompleteStrings = target.Categories
				};
				editNameTextField = new TextField(window, FsmEditorContent.EditVariableLabel)
				{
					EditCommited = SetVariableName,
					FocusLost = ResetVariableName,
					ValidateText = ValidateVariableName,
					ControlName = "EditName"
				};
				addVariableTextField = new TextField(window, FsmEditorContent.NewVariableLabel)
				{
					EditCommited = AddVariable,
					ValidateText = ValidateVariableName,
					ControlName = "EditName"
				};
			}
		}

		public void UpdateView()
		{
			BuildFsmVariableList();
			FsmEditor.Repaint();
		}

		private void UpdateSearchResults()
		{
			searchString = searchBox.SearchString;
			BuildFilteredList();
		}

		private void BuildFilteredList()
		{
			if (string.IsNullOrEmpty(searchString))
			{
				filteredVariables = new List<FsmVariable>(fsmVariables);
				return;
			}
			filteredVariables.Clear();
			string value = searchString.ToUpper();
			foreach (FsmVariable fsmVariable in fsmVariables)
			{
				if (fsmVariable.Name.ToUpper().Contains(value))
				{
					filteredVariables.Add(fsmVariable);
				}
				else if (selectedFsmVariable == fsmVariable)
				{
					Deselect();
					searchBox.Focus();
				}
			}
		}

		private void SanityCheckSelection()
		{
			if (selectedFsmVariable != null)
			{
				SelectVariable(selectedFsmVariable.Name);
			}
		}

		private void SelectVariable(int index)
		{
			if (index >= 0 && index <= fsmVariables.Count - 1)
			{
				SelectVariable(fsmVariables[index]);
			}
		}

		public void SelectVariable(string name)
		{
			SelectVariable(GetVariable(name));
		}

		public void SelectVariable(FsmVariable variable)
		{
			if (variable == null)
			{
				Deselect();
				return;
			}
			if (selectedFsmVariable != null)
			{
				Keyboard.ResetFocus();
			}
			isVariableSelected = true;
			selectedFsmVariable = variable;
			if (editNameTextField != null)
			{
				editNameTextField.Text = variable.Name;
			}
			if (categoryTextField != null)
			{
				categoryTextField.Text = variable.GetCategory();
			}
			if (scrollView != null)
			{
				scrollView.AutoScroll();
			}
			SaveSelection(variable.Name);
		}

		public void Deselect()
		{
			fixedHeight = 0f;
			isVariableSelected = false;
			selectedFsmVariable = null;
			selectedIndex = -1;
			if (tempNewVariable == null)
			{
				tempNewVariable = new FsmVariable(null, new FsmFloat());
			}
			else
			{
				tempNewVariable.Name = "";
			}
			if (addVariableTextField != null)
			{
				addVariableTextField.Text = "";
			}
			FsmEditor.RepaintAll();
			Keyboard.ResetFocus();
			if (searchBox != null)
			{
				searchBox.Focus();
			}
			SaveSelection("");
		}

		[Localizable(false)]
		private void SaveSelection(string variableName)
		{
			if (!(window == null))
			{
				EditorPrefs.SetString($"Playmaker.{window.titleContent.text}.SelectedVariable", variableName);
			}
		}

		[Localizable(false)]
		public void RestoreSelection()
		{
			string name = EditorPrefs.GetString($"Playmaker.{window.titleContent.text}.SelectedVariable", "");
			SelectVariable(name);
		}

		private void InitScrollView()
		{
			if (scrollView == null)
			{
				scrollView = new ScrollView(window);
			}
			scrollView.Animate = false;
		}

		public void OnGUI()
		{
			if (target == null || owner == null)
			{
				GUILayout.FlexibleSpace();
				return;
			}
			FsmEditorStyles.Init();
			InitScrollView();
			owner.BeginEditing("Edit Variable");
			InitControls();
			if (Event.current.type == EventType.Layout && restoreSelection)
			{
				RestoreSelection();
				restoreSelection = false;
			}
			isRepaint = Event.current.type == EventType.Repaint;
			DoToolbar();
			DoTableHeaders();
			DoVariableTable();
			if (Event.current.type == EventType.ContextClick && SettingsButtonClicked != null)
			{
				SettingsButtonClicked();
			}
			DoVariableEditor();
			DoSplitter();
			HandleKeyboardInput();
			Keyboard.Update();
			HandleDragAndDrop();
			owner.EndEditing();
		}

		private void DoSplitter()
		{
			if (selectedFsmVariable == null)
			{
				return;
			}
			Event current = Event.current;
			EventType type = Event.current.type;
			Rect position = window.position;
			if (draggingSplitter)
			{
				splitterRect.Set(0f, 0f, position.width, position.height);
			}
			else
			{
				splitterRect.Set(editArea.x, editArea.y - 4f, editArea.width, 6f);
			}
			EditorGUIUtility.AddCursorRect(splitterRect, MouseCursor.ResizeVertical);
			if (splitterRect.Contains(current.mousePosition) && type == EventType.MouseDown)
			{
				draggingSplitter = true;
				fixedHeight = editArea.height;
				current.Use();
			}
			if (draggingSplitter)
			{
				scrollView.AutoScroll();
				if (type == EventType.MouseDrag && Event.current.mousePosition.y > 150f)
				{
					fixedHeight -= current.delta.y;
					fixedHeight = Mathf.Min(fixedHeight, window.position.height - 150f);
					current.Use();
				}
				if (current.rawType == EventType.MouseUp)
				{
					draggingSplitter = false;
				}
			}
		}

		private void DoToolbar()
		{
			EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
			GUILayout.Space(4f);
			searchBox.OnGUI();
			if (RefreshButtonClicked != null)
			{
				if (GUILayout.Button(FsmEditorContent.RefreshVariablesList, EditorStyles.toolbarButton, GUILayout.Width(60f)))
				{
					RefreshButtonClicked();
				}
				HighlighterHelper.FromGUILayout("Refresh");
			}
			if (FsmEditorGUILayout.ToolbarSettingsButton() && SettingsButtonClicked != null)
			{
				SettingsButtonClicked();
			}
			EditorGUILayout.EndHorizontal();
		}

		private void DoTableHeaders()
		{
			EditorGUI.BeginChangeCheck();
			GUILayout.BeginVertical();
			EditorGUILayout.BeginHorizontal();
			GUILayout.BeginVertical(FsmEditorStyles.TopBarBG);
			GUILayout.BeginHorizontal(FsmEditorStyles.TableRowBox);
			sortByVariableType = !GUILayout.Toggle(!sortByVariableType, FsmEditorContent.VariableNameLabel, FsmEditorStyles.TableRowHeader);
			GUILayout.FlexibleSpace();
			GUILayout.Label(FsmEditorContent.VariableUseCountLabel);
			GUILayout.Space(5f);
			sortByVariableType = GUILayout.Toggle(sortByVariableType, FsmEditorContent.VariableTypeLabel, FsmEditorStyles.TableRowHeader);
			GUILayout.Space(123 - ((!scrollView.VerticalScrollbarVisible) ? FsmEditorStyles.ScrollBarWidth : 0));
			GUILayout.EndHorizontal();
			EditorGUILayout.EndHorizontal();
			GUILayout.EndVertical();
			if (EditorGUI.EndChangeCheck())
			{
				UpdateView();
			}
		}

		[Localizable(false)]
		private void DoVariableTable()
		{
			scrollView.Begin(enabled: true);
			if (FsmEditorSettings.ShowHints)
			{
				GUILayout.Box((owner.Fsm != null) ? Strings.Hint_Variable_Panel : Strings.Hint_Global_Variables, FsmEditorStyles.HintBox);
			}
			if (fsmVariables.Count == 0)
			{
				GUILayout.BeginHorizontal(FsmEditorStyles.TableRowBox);
				GUILayout.Label(Strings.Label_None_In_Table);
				GUILayout.EndHorizontal();
			}
			else if (filteredVariables.Count == 0)
			{
				GUILayout.Label("No search results for: " + searchString);
			}
			DoVariableListRows(filteredVariables);
			if (owner.Fsm != null)
			{
				DoGlobalVariablesTable();
			}
			if (GUILayout.Button("", GUIStyle.none) || GUILayout.Button("", GUIStyle.none, GUILayout.ExpandHeight(expand: true)))
			{
				Deselect();
				GUI.changed = false;
				GUIUtility.ExitGUI();
			}
			GUILayout.Space(4f);
			scrollView.End();
			GUILayout.EndVertical();
			HighlighterHelper.FromGUILayout("Variables List");
		}

		private void DoVariableListRows(List<FsmVariable> variables)
		{
			int num = 0;
			int num2 = 0;
			bool flag = false;
			bool flag2 = false;
			for (int i = 0; i < variables.Count; i++)
			{
				FsmVariable fsmVariable = variables[i];
				if (!flag && fsmVariable.InputSection)
				{
					GUILayout.Space(5f);
					GUILayout.Box(FsmEditorContent.InputsSection, FsmEditorStyles.SectionTitle);
					FsmEditorGUILayout.LightDivider();
					num = 0;
					num2 = 1;
					flag = true;
				}
				if (!flag2 && fsmVariable.OutputSection)
				{
					GUILayout.Space(5f);
					GUILayout.Box(FsmEditorContent.OutputsSection, FsmEditorStyles.SectionTitle);
					FsmEditorGUILayout.LightDivider();
					num = 0;
					num2 = 2;
					flag2 = true;
				}
				int categoryID = fsmVariable.CategoryID;
				if (categoryID > 0 && categoryID != num)
				{
					num = categoryID;
					int num3 = categoryID * 3 + num2;
					if (num3 >= categoryLabels.Count)
					{
						GUILayout.Label("ERROR: categoryID: " + num3 + " controls: " + categoryLabels.Count);
					}
					else
					{
						categoryLabels[num3].OnGUI();
					}
				}
				bool flag3 = fsmVariable == selectedFsmVariable;
				if (flag3)
				{
					selectedIndex = i;
				}
				DoVariableRow(fsmVariable, flag3);
			}
		}

		private void DoVariableRow(FsmVariable fsmVariable, bool isSelected)
		{
			Rect rect = GUILayoutUtility.GetRect(GUIContent.none, FsmEditorStyles.TableRowBox);
			if (isRepaint)
			{
				if (isSelected)
				{
					FsmEditorStyles.SelectedEventBox.Draw(rect);
				}
				else
				{
					FsmEditorStyles.TableRowBoxNoDivider.Draw(rect);
				}
			}
			GUIStyle gUIStyle;
			GUIStyle gUIStyle2;
			if (isSelected)
			{
				gUIStyle = FsmEditorStyles.TableRowTextSelected;
				gUIStyle2 = FsmEditorStyles.TableRowTextSelectedAlignRight;
			}
			else
			{
				gUIStyle = FsmEditorStyles.TableRowText;
				gUIStyle2 = FsmEditorStyles.TableRowTextAlignRight;
			}
			Rect rect2 = new Rect(rect);
			rect2.x = gUIStyle.margin.left;
			Rect rect3 = rect2;
			rect3.width = rect3.xMax - 184f - (float)gUIStyle.margin.right;
			GUI.Label(rect3, new GUIContent(fsmVariable.Name, fsmVariable.Tooltip), gUIStyle);
			int usedCount = GetUsedCount(fsmVariable.NamedVar);
			rect3.x = rect3.xMax + (float)gUIStyle.margin.right + (float)gUIStyle2.margin.left;
			rect3.width = 30 - gUIStyle2.margin.right;
			if (editingGlobalVariables)
			{
				GUI.Label(rect3, (usedCount > 0) ? usedCount.ToString(CultureInfo.CurrentCulture) : "-", gUIStyle2);
			}
			else
			{
				GUI.Label(rect3, (usedCount >= 0) ? usedCount.ToString(CultureInfo.CurrentCulture) : "-", gUIStyle2);
			}
			rect3.x = rect3.xMax + 5f;
			rect3.y += 3f;
			rect3.height = EditorStyles.popup.fixedHeight;
			rect3.width = 118f;
			DoVariableTypePopup(rect3, fsmVariable);
			rect3.x = rect3.xMax + 2f;
			if (FsmEditorGUI.DeleteButton(rect3))
			{
				DeleteVariable(fsmVariable);
				GUIUtility.ExitGUI();
				return;
			}
			if (FsmEditorSettings.DebugVariables)
			{
				VariableEditor.DebugVariableValue(fsmVariable.NamedVar);
			}
			if (Event.current.type == EventType.MouseDown && rect.Contains(Event.current.mousePosition))
			{
				SelectVariable(fsmVariable);
				if ((Event.current.button == 1 || EditorGUI.actionKey) && VariableContextClicked != null)
				{
					VariableContextClicked(fsmVariable);
				}
				Event.current.Use();
			}
			if (isSelected)
			{
				selectedRect = rect;
				scrollView.SetAutoScrollTarget(selectedRect);
			}
		}

		private void DoVariableTypePopup(Rect rect, FsmVariable fsmVariable)
		{
			if (GUI.Button(rect, fsmVariable.TypeLabel, EditorStyles.popup))
			{
				SelectVariable(fsmVariable);
				typeMenu.DropDown(rect, fsmVariable, SelectVariableType);
			}
		}

		private void SelectVariableType(object userdata)
		{
			VariableTypeMenu.MenuItemSelectionData menuItemSelectionData = (VariableTypeMenu.MenuItemSelectionData)userdata;
			ChangeVariableType(SelectedVariable, menuItemSelectionData.variableType, menuItemSelectionData.objectType);
		}

		private void SelectNewVariableType(object userdata)
		{
			VariableTypeMenu.MenuItemSelectionData menuItemSelectionData = (VariableTypeMenu.MenuItemSelectionData)userdata;
			tempNewVariable.Type = menuItemSelectionData.variableType;
			tempNewVariable.ObjectType = menuItemSelectionData.objectType;
			tempNewVariable.TypeLabel = VariableTypeMenu.GetTypeLabel(tempNewVariable);
		}

		private void DoGlobalVariablesTable()
		{
			if (FsmSearch.GetGlobalVariablesUsedCount(FsmEditor.SelectedFsm) == 0)
			{
				return;
			}
			GUILayout.Space(10f);
			FsmEditorGUILayout.LightDivider();
			GUILayout.BeginHorizontal(FsmEditorStyles.TableRowBox);
			GUILayout.Label(FsmEditorContent.GlobalsLabel);
			GUILayout.FlexibleSpace();
			GUILayout.Label(FsmEditorContent.VariableUseCountLabel);
			GUILayout.EndHorizontal();
			foreach (NamedVariable item in FsmSearch.GetGlobalVariablesUsed(FsmEditor.SelectedFsm))
			{
				GUILayout.BeginHorizontal(FsmEditorStyles.TableRowBox);
				GUIStyle tableRowText = FsmEditorStyles.TableRowText;
				if (GUILayout.Button(new GUIContent(item.Name, item.Tooltip), tableRowText))
				{
					Keyboard.ResetFocus();
					Deselect();
					if (Event.current.button == 1 || EditorGUI.actionKey)
					{
						DoGlobalVariableContextMenu(item);
					}
				}
				int globalVariablesUsageCount = FsmSearch.GetGlobalVariablesUsageCount(item);
				GUILayout.FlexibleSpace();
				GUILayout.Label(globalVariablesUsageCount.ToString(CultureInfo.CurrentCulture), tableRowText);
				GUILayout.Space(10f);
				GUILayout.EndHorizontal();
				if (FsmEditorSettings.DebugVariables)
				{
					FsmEditorGUILayout.ReadonlyTextField(item.ToString());
				}
			}
		}

		private static void DoGlobalVariableContextMenu(NamedVariable variable)
		{
			FsmSearch.RefreshAll();
			GenericMenu genericMenu = new GenericMenu();
			List<FsmInfo> globalVariablesUsageList = FsmSearch.GetGlobalVariablesUsageList(variable);
			if (globalVariablesUsageList.Count == 0)
			{
				genericMenu.AddDisabledItem(new GUIContent("No loaded FSMs use this variable..."));
			}
			else
			{
				foreach (FsmInfo item in globalVariablesUsageList)
				{
					if (item.fsm == FsmEditor.SelectedFsm)
					{
						genericMenu.AddItem(new GUIContent(item.AsMenuItemShort()), FsmEditor.SelectedState == item.state, FsmInfo.SelectFsmInfo, item);
					}
				}
				foreach (FsmInfo item2 in globalVariablesUsageList)
				{
					if (item2.fsm != FsmEditor.SelectedFsm)
					{
						genericMenu.AddItem(new GUIContent(Labels.GetFullFsmLabel(item2.fsm)), FsmEditor.SelectedFsm == item2.fsm, EditorCommands.SelectFsm, item2.fsm);
					}
				}
			}
			genericMenu.AddSeparator("");
			genericMenu.AddItem(new GUIContent(Strings.Menu_Make_Local_Variable), on: false, MoveToLocal, variable);
			genericMenu.ShowAsContext();
		}

		private static void MoveToLocal(object userdata)
		{
			if (userdata is NamedVariable namedVariable && FsmEditor.SelectedFsm != null)
			{
				if (FsmEditor.SelectedFsm.Variables.Contains(namedVariable.Name))
				{
					Dialogs.OkDialog(Strings.Dialog_Make_Local_Variable, Strings.Dialog_Error_Variable_with_same_name_already_exists);
					return;
				}
				FsmEditor.SelectedFsm.AddVariable(namedVariable.Clone());
				FsmEditor.SelectedFsm.Reload();
				FsmEditor.SetFsmDirty();
				FsmEditor.VariablesManager.Reset();
				FsmEditor.RepaintAll();
			}
		}

		[Localizable(false)]
		private int GetUsedCount(NamedVariable variable)
		{
			if (owner.Fsm != null)
			{
				return FsmSearch.GetVariableUseCount(owner.Fsm, variable);
			}
			if (owner.IsPlayMakerGlobals)
			{
				return FsmSearch.GetGlobalVariablesUsageCount(variable);
			}
			return -1;
		}

		private void HandleKeyboardInput()
		{
			if (Event.current.type == EventType.KeyUp && Event.current.keyCode == KeyCode.Escape)
			{
				Deselect();
				Event.current.Use();
				GUIUtility.ExitGUI();
			}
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
				}
				Event.current.Use();
				GUIUtility.ExitGUI();
			}
		}

		private void SelectPrevious()
		{
			if (selectedIndex == -1)
			{
				SelectFirst();
			}
			else
			{
				SelectVariable(selectedIndex - 1);
			}
		}

		private void SelectNext()
		{
			if (selectedIndex == -1)
			{
				SelectLast();
			}
			else
			{
				SelectVariable(selectedIndex + 1);
			}
		}

		private void SelectFirst()
		{
			SelectVariable(0);
		}

		private void SelectLast()
		{
			SelectVariable(fsmVariables.Count - 1);
		}

		private void DoVariableEditor()
		{
			EditorGUIUtility.labelWidth = 100f;
			if (fixedHeight > 0f)
			{
				GUILayout.BeginVertical(FsmEditorStyles.BottomBarBG, GUILayout.MinHeight(fixedHeight));
			}
			else
			{
				GUILayout.BeginVertical(FsmEditorStyles.BottomBarBG);
			}
			if (isVariableSelected)
			{
				selectedFsmVariable.BeginEditing();
				EditorGUI.BeginDisabledGroup(editingGlobalVariables);
				editNameTextField.OnGUI();
				EditorGUI.EndDisabledGroup();
				EditorGUI.BeginChangeCheck();
				EditVariableValue();
				categoryTextField.OnGUI();
				if (!editingGlobalVariables)
				{
					EditorGUI.BeginChangeCheck();
					selectedFsmVariable.DoIsInputField();
					selectedFsmVariable.DoIsOutputField();
					if (EditorGUI.EndChangeCheck())
					{
						NeedReset();
						UpdateControls();
					}
				}
				selectedFsmVariable.DoNetworkSyncField();
				if (EditorGUI.EndChangeCheck())
				{
					if (editingGlobalVariables)
					{
						FsmEditor.RecordGlobalsUndo("Edit Global Variable");
					}
					else
					{
						FsmEditor.RecordUndo("Edit Variable");
					}
					selectedFsmVariable.EndEditing();
					if (needsReset)
					{
						Reset();
					}
					GUI.changed = true;
					if (!editingGlobalVariables)
					{
						FsmEditor.SetFsmDirty();
					}
				}
				if (!editNameTextField.IsValid)
				{
					GUILayout.Box(Strings.Error_Variable_Name_Taken, FsmEditorStyles.ErrorBox);
				}
			}
			else
			{
				addVariableTextField.OnGUI();
				Rect rect = GUILayoutUtility.GetRect(GUIContent.none, EditorStyles.textField);
				Rect rect2 = new Rect(rect);
				rect2.width = 102f;
				Rect position = rect2;
				GUI.Label(position, FsmEditorContent.EditVariableTypeLabel);
				rect.width -= 139f;
				rect.x = position.xMax;
				GUIContent typeLabel = tempNewVariable.TypeLabel;
				if (FsmEditorGUI.ButtonNoGuiChanged(rect, typeLabel, EditorStyles.popup))
				{
					typeMenu.DropDown(rect, tempNewVariable, SelectNewVariableType);
				}
				rect.x = rect.xMax + 2f;
				rect.width = 35f;
				if (!FsmEditorStyles.UsingFlatStyle)
				{
					rect.height--;
				}
				EditorGUI.BeginDisabledGroup(!addVariableTextField.IsValid || addVariableTextField.Text.Length == 0);
				if (GUI.Button(rect, FsmEditorContent.AddLabel))
				{
					AddVariable(addVariableTextField);
				}
				EditorGUI.EndDisabledGroup();
				if (!addVariableTextField.IsValid)
				{
					GUILayout.Box(Strings.Error_Variable_Name_Taken, FsmEditorStyles.ErrorBox);
				}
			}
			HighlighterHelper.EndVertical("Variable Editor");
			if (isRepaint)
			{
				editArea = GUILayoutUtility.GetLastRect();
			}
			if (FsmEditorSettings.ShowHints)
			{
				GUILayout.Box((!string.IsNullOrEmpty(editNameTextField.Text)) ? Strings.Hint_Inspector_Usage : Strings.Hint_Variable_Usage, FsmEditorStyles.HintBox);
			}
		}

		private void EditVariableValue()
		{
			if (selectedFsmVariable != null)
			{
				GUIContent gUIContent = FsmEditorContent.VariableValueLabel;
				gUIContent.tooltip = selectedFsmVariable.Type.ToString();
				if (selectedFsmVariable.Type == VariableType.Array)
				{
					gUIContent = null;
				}
				selectedFsmVariable.DoSubTypeSelector();
				selectedFsmVariable.DoValuePropertyField(gUIContent, owner.IsAsset);
				EditorGUI.BeginChangeCheck();
				selectedFsmVariable.DoTooltipField(fixedHeight > 0f);
				if (EditorGUI.EndChangeCheck() && selectedFsmVariable.IsControl)
				{
					FsmEditor.OnControlsChanged();
				}
			}
		}

		private void NeedReset()
		{
			needsReset = true;
			GUI.changed = true;
		}

		private void SetVariableName(TextField textField)
		{
			if (textField.IsValid)
			{
				RenameVariable(selectedFsmVariable, textField.Text);
			}
			else
			{
				textField.CancelTextEdit();
			}
		}

		private void ResetVariableName(TextField textField)
		{
			textField.Text = SelectedVariable.Name;
		}

		private void AddVariable(TextField textField)
		{
			if (!string.IsNullOrEmpty(textField.Text))
			{
				FsmVariable variable = AddVariable(textField.Text);
				if (FsmEditorSettings.SelectNewVariables)
				{
					SelectVariable(variable);
				}
			}
		}

		private void SetVariableCategory(TextField textField)
		{
			owner.RecordObject(Strings.Label_Set_Variable_Category);
			selectedFsmVariable.SetCategory(textField.Text);
			RemoveUnusedCategories();
			BuildFsmVariableList();
			if (selectedFsmVariable.IsControl)
			{
				FsmEditor.OnControlsChanged();
			}
		}

		private void CategoryClicked(EditableLabel label)
		{
			Deselect();
			GUIHelpers.SafeExitGUI();
		}

		private void CommitCategoryEdit(EditableLabel label)
		{
			owner.RecordObject(Strings.Label_Rename_Variable_Category);
			target.Categories[label.ID] = label.Text;
			SetDirty();
			Reset();
		}

		public void DoCategoryContextMenu(EditableLabel label)
		{
			GenericMenu genericMenu = new GenericMenu();
			genericMenu.AddItem(new GUIContent(Strings.Menu_Rename_Category), on: false, RenameCategory, label);
			genericMenu.AddItem(new GUIContent(Strings.Menu_Delete_Category), on: false, DeleteCategory, label);
			genericMenu.ShowAsContext();
		}

		private void RenameCategory(object userdata)
		{
			((EditableLabel)userdata).StartEditing();
		}

		private void DeleteCategory(object userdata)
		{
			string text = ((EditableLabel)userdata).Text;
			foreach (FsmVariable fsmVariable in fsmVariables)
			{
				if (fsmVariable.Category == text)
				{
					fsmVariable.SetCategory("");
				}
			}
			RemoveUnusedCategories();
			BuildFsmVariableList();
		}

		private bool ValidateVariableName(string newName)
		{
			if (isVariableSelected)
			{
				return IsValidVariableRename(selectedFsmVariable.Name, newName);
			}
			return !VariableNameExists(newName);
		}

		private bool IsValidVariableRename(string currentName, string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return false;
			}
			foreach (FsmVariable fsmVariable in fsmVariables)
			{
				if (currentName != fsmVariable.Name && name == fsmVariable.Name)
				{
					return false;
				}
			}
			return true;
		}

		private bool VariableNameExists(string name)
		{
			foreach (FsmVariable fsmVariable in fsmVariables)
			{
				if (name == fsmVariable.Name)
				{
					return true;
				}
			}
			return false;
		}

		[Localizable(false)]
		public void BuildFsmVariableList(bool keepSelection = true)
		{
			if (target == null)
			{
				return;
			}
			FsmEditorStyles.Init();
			string name = "";
			if (selectedFsmVariable != null)
			{
				name = selectedFsmVariable.Name;
			}
			if (groupInputOutput)
			{
				fsmVariables = (from x in FsmVariable.GetUnsortedFsmVariableList(owner)
					where !x.IsOutput && !x.IsInput
					orderby x.GetCategory() + "_" + (sortByVariableType ? x.Type.ToString() : x.Name)
					select x).ToList();
				fsmVariables.AddRange((from x in FsmVariable.GetUnsortedInputVariablesList(owner)
					orderby x.GetCategory() + "_" + (sortByVariableType ? x.Type.ToString() : x.Name)
					select x).ToList());
				fsmVariables.AddRange((from x in FsmVariable.GetUnsortedOutputVariablesList(owner)
					orderby x.GetCategory() + "_" + (sortByVariableType ? x.Type.ToString() : x.Name)
					select x).ToList());
			}
			else
			{
				fsmVariables = (from x in FsmVariable.GetUnsortedFsmVariableList(owner.Object, subFsm)
					orderby x.GetCategory() + "_" + (sortByVariableType ? x.Type.ToString() : x.Name)
					select x).ToList();
			}
			foreach (FsmVariable fsmVariable in fsmVariables)
			{
				fsmVariable.NamedVar.Init();
			}
			BuildCategoryLabels();
			if (keepSelection && categoryTextField != null)
			{
				SelectVariable(name);
			}
			BuildFilteredList();
		}

		private void BuildCategoryLabels()
		{
			categoryLabels.Clear();
			for (int i = 0; i < target.Categories.Length; i++)
			{
				string text = target.Categories[i];
				for (int j = 0; j < 3; j++)
				{
					EditableLabel item = new EditableLabel(window, text)
					{
						ID = i,
						Click = CategoryClicked,
						EditCommited = CommitCategoryEdit,
						ContextClick = DoCategoryContextMenu,
						Style = EditorStyles.boldLabel,
						EditStyle = EditorStyles.textField
					};
					categoryLabels.Add(item);
				}
			}
		}

		private void ChangeVariableType(FsmVariable fsmVariable, VariableType newType, Type objectType)
		{
			if (fsmVariable == null)
			{
				return;
			}
			if (!editingGlobalVariables)
			{
				EditorCommands.ChangeVariableType(fsmVariable, newType, objectType);
			}
			else
			{
				if (!CheckDeleteVariable(Strings.Dialog_Edit_Variable_Type, Strings.Dialog_Edit_Variable_Type_Are_you_sure, fsmVariable))
				{
					return;
				}
				FsmBuilder.RemoveGlobalVariableUsage(fsmVariable.NamedVar);
				FsmVariables.GlobalVariables.DeleteVariable(fsmVariable.NamedVar);
				AddVariable(newType, fsmVariable.Name);
			}
			BuildFsmVariableList();
		}

		public FsmVariable AddVariable(string name, bool undo = true)
		{
			if (!FsmEditor.DisconnectCheck())
			{
				return null;
			}
			if (undo)
			{
				FsmEditor.RecordUndo("Add Variable");
			}
			if (owner.IsPlayMakerGlobals)
			{
				target.AddVariable(tempNewVariable.Type, name, tempNewVariable.ObjectType);
			}
			else
			{
				owner.Fsm.AddVariable(tempNewVariable.Type, name, tempNewVariable.ObjectType);
			}
			BuildFsmVariableList(keepSelection: false);
			SetDirty(checkAll: true);
			return GetVariable(name);
		}

		public FsmVariable AddVariable(VariableType type, string name, bool undo = true)
		{
			if (!FsmEditor.DisconnectCheck())
			{
				return null;
			}
			if (undo)
			{
				FsmEditor.RecordUndo("Add Variable");
			}
			if (owner.IsPlayMakerGlobals)
			{
				target.AddVariable(type, name);
			}
			else
			{
				owner.Fsm.AddVariable(type, name);
			}
			BuildFsmVariableList(keepSelection: false);
			SetDirty(checkAll: true);
			return GetVariable(name);
		}

		private void RenameVariable(FsmVariable fsmVariable, string newName)
		{
			if (fsmVariable == null)
			{
				return;
			}
			if (!FsmEditor.DisconnectCheck())
			{
				SelectVariable(fsmVariable);
				return;
			}
			if (!string.IsNullOrEmpty(newName))
			{
				FsmEditor.ReloadFSM();
				owner.RecordObject(Strings.Label_Edit_Variable);
				FsmEditor.SelectedFsm.RenameVariable(fsmVariable.NamedVar, newName);
				fsmVariable.Name = newName;
				BuildFsmVariableList(keepSelection: false);
			}
			Fsm fsm = owner.Fsm;
			if (fsm != null)
			{
				FsmEditor.SaveActions(fsm);
				SetDirty();
				UpdateFsmInfo();
				UpdateControls();
				fsm.InitData();
			}
			SelectVariable(newName);
		}

		private bool CheckDeleteVariable(string title, string warning, FsmVariable fsmVariable)
		{
			if (owner.IsPlayMakerGlobals)
			{
				return Dialogs.YesNoDialog(title, Strings.Label_Check_Edit_Global_Variable);
			}
			if (owner.Fsm != null)
			{
				if (!FsmSearch.GetUnusedVariables(owner.Fsm).Contains(fsmVariable))
				{
					return Dialogs.YesNoDialog(title, warning);
				}
				return true;
			}
			return true;
		}

		public void DeleteVariable(FsmVariable fsmVariable, bool undo = true, bool checkDialog = true)
		{
			if (FsmEditor.DisconnectCheck() && (!checkDialog || CheckDeleteVariable(Strings.Dialog_Delete_Variable, Strings.Dialog_Delete_Variable_Are_you_sure, fsmVariable)))
			{
				if (undo)
				{
					owner.RecordObject(Strings.Dialog_Delete_Variable);
				}
				if (!editingGlobalVariables)
				{
					FsmEditor.SelectedFsm.DeleteVariable(fsmVariable.NamedVar);
					UpdateControls();
				}
				else
				{
					FsmBuilder.RemoveGlobalVariableUsage(fsmVariable.NamedVar);
					FsmVariables.GlobalVariables.DeleteVariable(fsmVariable.NamedVar);
				}
				BuildFsmVariableList(keepSelection: false);
				SetDirty(checkAll: true);
				UpdateFsmInfo();
				Reset();
			}
		}

		public FsmVariable GetVariable(string name)
		{
			foreach (FsmVariable fsmVariable in fsmVariables)
			{
				if (fsmVariable.Name == name)
				{
					return fsmVariable;
				}
			}
			return null;
		}

		private void HandleDragAndDrop()
		{
			if (FsmEditor.MouseOverInspector && !(Event.current.mousePosition.y > editArea.y))
			{
				EventType type = Event.current.type;
				if (type == EventType.DragUpdated || type == EventType.DragPerform)
				{
					UpdateDragAndDrop();
				}
			}
		}

		private void UpdateDragAndDrop()
		{
			UnityEngine.Object[] objectReferences = DragAndDrop.objectReferences;
			if (objectReferences == null || objectReferences.Length == 0)
			{
				return;
			}
			UnityEngine.Object obj = objectReferences[0];
			if (!(obj == null))
			{
				DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
				if (Event.current.type == EventType.DragPerform)
				{
					PerformDrop(obj);
				}
			}
		}

		private string ValidateDrop(UnityEngine.Object obj)
		{
			if (editingAsset && !EditorUtility.IsPersistent(obj))
			{
				return Strings.Error_You_cannot_reference_Scene_Objects_in_Project_Assets;
			}
			return "";
		}

		private void PerformDrop(UnityEngine.Object obj)
		{
			string text = ValidateDrop(obj);
			if (!string.IsNullOrEmpty(text))
			{
				Dialogs.OkDialog(text);
				return;
			}
			string name = MakeVariableNameUnique(obj.name);
			FsmVariable fsmVariable = AddVariable(VariableType.Object, name);
			if (fsmVariable != null)
			{
				fsmVariable.TypeName = obj.GetType().ToString();
				fsmVariable.ObjectType = obj.GetType();
				fsmVariable.ObjectValue = obj;
				fsmVariable.UpdateVariableValue();
				SetDirty(checkAll: true);
				BuildFsmVariableList(keepSelection: false);
				SelectVariable(name);
				GUIUtility.ExitGUI();
			}
		}

		[Localizable(false)]
		private string MakeVariableNameUnique(string name)
		{
			if (!VariableNameExists(name))
			{
				return name;
			}
			int num = 1;
			string text = $"{name} {num}";
			while (VariableNameExists(text))
			{
				num++;
				text = $"{name} {num}";
			}
			return text;
		}

		protected void UpdateFsmInfo()
		{
			Fsm fsm = owner.Fsm;
			if (fsm != null)
			{
				FsmEditor.UpdateFsmInfo(fsm);
			}
		}

		protected void UpdateControls()
		{
			Fsm fsm = owner.Fsm;
			if (fsm != null)
			{
				FsmEditor.OnControlsChanged(fsm);
			}
		}

		protected void SetDirty(bool checkAll = false)
		{
			Fsm fsm = owner.Fsm;
			if (fsm != null)
			{
				if (!EditorApplication.isPlayingOrWillChangePlaymode && fsm.HasErrors)
				{
					ActionReport.Remove(fsm);
					FsmErrorChecker.CheckFsmForErrors(fsm);
				}
				FsmEditor.SetFsmDirty(fsm, checkAll);
			}
			if (owner.IsPlayMakerGlobals)
			{
				EditorUtility.SetDirty(owner.Object);
				if (!EditorApplication.isPlayingOrWillChangePlaymode && FsmEditor.SelectedFsmComponent != null && FsmEditor.SelectedFsm.HasErrors)
				{
					ActionReport.Remove(FsmEditor.SelectedFsm);
					FsmEditor.CheckFsmForErrors();
				}
			}
		}

		private void RemoveUnusedCategories()
		{
			RemoveUnusedCategories(target, fsmVariables);
			categoryTextField.AutoCompleteStrings = target.Categories;
		}

		private void RemoveUnusedCategories(FsmVariables variables, List<FsmVariable> _fsmVariables)
		{
			List<string> usedVariableCategories = GetUsedVariableCategories(_fsmVariables);
			usedVariableCategories.Add("");
			List<string> list = new List<string>(variables.Categories);
			list.Sort();
			variables.Categories = list.Where(usedVariableCategories.Contains).ToArray();
			FsmVariable.RemapVariableCategories(variables, _fsmVariables);
		}

		private static List<string> GetUsedVariableCategories(IEnumerable<FsmVariable> fsmVariables)
		{
			List<string> list = new List<string>();
			foreach (FsmVariable fsmVariable in fsmVariables)
			{
				list.Add(fsmVariable.Category);
			}
			return list;
		}
	}
}
