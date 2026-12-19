using System;
using System.Collections.Generic;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class VariableManager
	{
		private static NamedVariable delayedSelect;

		private static FsmClipboard _clipboard;

		public static bool testing;

		private FsmVariablesEditor _fsmVariablesEditor;

		private static FsmClipboard clipboard => _clipboard ?? (_clipboard = new FsmClipboard());

		public FsmVariablesEditor fsmVariablesEditor
		{
			get
			{
				if (_fsmVariablesEditor == null)
				{
					Reset();
				}
				return _fsmVariablesEditor;
			}
		}

		public static void SelectAfterOpening(NamedVariable variable)
		{
			delayedSelect = variable;
		}

		public static string GetClipboardDebugString()
		{
			if (_clipboard == null)
			{
				return "_clipboard = null";
			}
			return _clipboard.GetDebugString();
		}

		public void Reset()
		{
			_fsmVariablesEditor = new FsmVariablesEditor(FsmEditor.Window, FsmEditor.SelectedFsm);
			FsmVariablesEditor fsmVariablesEditor = _fsmVariablesEditor;
			fsmVariablesEditor.SettingsButtonClicked = (EditorApplication.CallbackFunction)Delegate.Combine(fsmVariablesEditor.SettingsButtonClicked, new EditorApplication.CallbackFunction(DoSettingsMenu));
			FsmVariablesEditor fsmVariablesEditor2 = _fsmVariablesEditor;
			fsmVariablesEditor2.VariableContextClicked = (FsmVariablesEditor.ContextClickVariable)Delegate.Combine(fsmVariablesEditor2.VariableContextClicked, new FsmVariablesEditor.ContextClickVariable(DoVariableContextMenu));
			UpdateRefreshButton();
			if (delayedSelect != null)
			{
				SelectVariable(delayedSelect);
				delayedSelect = null;
			}
		}

		private void UpdateRefreshButton()
		{
			_fsmVariablesEditor.RefreshButtonClicked = null;
			if (!FsmEditorSettings.AutoRefreshFsmInfo && FsmSearch.FsmUsesGlobalVariables(FsmEditor.SelectedFsm))
			{
				_fsmVariablesEditor.RefreshButtonClicked = () =>
				{
					FsmSearch.RefreshAll();
				};
			}
		}

		public void UpdateView()
		{
			fsmVariablesEditor.UpdateView();
		}

		public void OnGUI()
		{
			if (InspectorPanel.DoUsesTemplateUI())
			{
				GUILayout.FlexibleSpace();
				return;
			}
			fsmVariablesEditor.SetTarget(FsmEditor.SelectedFsm);
			fsmVariablesEditor.OnGUI();
		}

		private void DoSettingsMenu()
		{
			GenericMenu genericMenu = new GenericMenu();
			genericMenu.AddItem(new GUIContent("Group Inputs and Outputs"), FsmEditorSettings.GroupVariableInputOutputs, ToggleGroupInputOutput);
			genericMenu.AddItem(new GUIContent(Strings.Menu_Debug_Variables), FsmEditorSettings.DebugVariables, EditorCommands.ToggleDebugVariables);
			genericMenu.AddSeparator("");
			genericMenu.AddItem(new GUIContent(Strings.Menu_Global_Variables), on: false, FsmEditor.OpenGlobalVariablesWindow);
			genericMenu.AddItem(new GUIContent("Auto Refresh Global Used Counts"), FsmEditorSettings.AutoRefreshFsmInfo, () =>
			{
				EditorCommands.ToggleAutoRefreshFsmInfo();
				UpdateRefreshButton();
				if (FsmEditorSettings.AutoRefreshFsmInfo)
				{
					FsmSearch.RefreshAll();
				}
			});
			genericMenu.AddSeparator("");
			if (FsmEditor.SelectedFsm != null)
			{
				genericMenu.AddItem(new GUIContent(Strings.Menu_Copy_Variables), on: false, CopyVariables);
				if (clipboard.HasVariables)
				{
					genericMenu.AddItem(new GUIContent(Strings.Menu_Paste_Variables), on: false, PasteVariables);
					genericMenu.AddItem(new GUIContent(Strings.Menu_Paste_Variable_Values), on: false, PasteVariableValues);
				}
				else
				{
					genericMenu.AddDisabledItem(new GUIContent(Strings.Menu_Paste_Variables));
					genericMenu.AddDisabledItem(new GUIContent(Strings.Menu_Paste_Variable_Values));
				}
			}
			else
			{
				genericMenu.AddDisabledItem(new GUIContent(Strings.Menu_Copy_Variables));
				genericMenu.AddDisabledItem(new GUIContent(Strings.Menu_Paste_Variables));
			}
			genericMenu.AddSeparator("");
			genericMenu.AddItem(new GUIContent(Strings.Menu_Delete_Unused_Variables), on: false, DeleteUnusedVariables);
			genericMenu.AddSeparator("");
			genericMenu.AddItem(new GUIContent(Strings.Menu_Online_Help), on: false, OpenOnlineHelp);
			genericMenu.ShowAsContext();
		}

		private void ToggleGroupInputOutput()
		{
			FsmEditorSettings.GroupVariableInputOutputs = !FsmEditorSettings.GroupVariableInputOutputs;
			FsmEditorSettings.SaveSettings();
			Reset();
		}

		private void CopyVariables()
		{
			clipboard.CopyFsm(FsmEditor.SelectedFsm);
		}

		private void PasteVariables()
		{
			if (!FsmEditor.DisconnectCheck() || clipboard.IsEmpty)
			{
				return;
			}
			FsmEditor.RecordUndo(Strings.Menu_Paste_Variables);
			bool overwriteValues = false;
			List<string> list = clipboard.FindVariableNameConflicts(FsmEditor.SelectedFsm);
			if (list.Count > 0)
			{
				string text = "\n\n" + string.Join("\n", list.GetRange(0, (list.Count > 5) ? 5 : list.Count).ToArray());
				if (list.Count > 5)
				{
					text = text + "\n\n" + (list.Count - 5) + " More...\n\nCheck console for full list.";
					Debug.Log("PlayMaker Variable Name Conflicts:\n" + string.Join("\n", list.ToArray()));
				}
				switch (Dialogs.YesNoCancelDialog(Strings.Dialog_Paste_Variables, Strings.PasteVariables_Warning_Some_variables_already_exist__overwrite_values + text))
				{
				case 0:
					overwriteValues = true;
					break;
				}
			}
			clipboard.PasteVariables(FsmEditor.SelectedFsm, overwriteValues);
			FsmEditor.SetFsmDirty();
			fsmVariablesEditor.Reset();
		}

		private void PasteVariableValues()
		{
			if (!clipboard.IsEmpty)
			{
				FsmEditor.RecordUndo(Strings.Menu_Paste_Variable_Values);
				FsmEditor.SelectedFsm.Variables.ApplyVariableValuesCareful(clipboard.Variables);
				FsmEditor.SetFsmDirty();
				fsmVariablesEditor.Reset();
			}
		}

		public void DeleteUnusedVariables()
		{
			FsmSearch.Update(FsmEditor.SelectedFsm);
			List<FsmVariable> unusedVariables = FsmSearch.GetUnusedVariables(FsmEditor.SelectedFsm);
			if (!testing && unusedVariables.Count == 0)
			{
				EditorUtility.DisplayDialog(Strings.Command_Delete_Unused_Variables, Strings.Label_No_unused_variables, Strings.OK);
			}
			else
			{
				if (!testing && !Dialogs.YesNoDialog(Strings.Command_Delete_Unused_Variables, string.Format(Strings.Command_Delete_Variables_Are_you_sure, unusedVariables.Count)))
				{
					return;
				}
				FsmEditor.RecordUndo(Strings.Menu_Delete_Unused_Variables);
				foreach (FsmVariable item in new List<FsmVariable>(unusedVariables))
				{
					fsmVariablesEditor.DeleteVariable(item, undo: false, checkDialog: false);
				}
				Reset();
			}
		}

		private static void OpenOnlineHelp()
		{
			EditorCommands.OpenWikiPage(WikiPages.VariableManager);
		}

		private void DoVariableContextMenu(FsmVariable variable)
		{
			GenericMenu genericMenu = Menus.AddVariableUsedByItems(new GenericMenu(), variable.NamedVar);
			genericMenu.AddSeparator("");
			genericMenu.AddItem(new GUIContent(Strings.Menu_Move_To_Global_Variables), on: false, MoveToGlobals, variable);
			genericMenu.ShowAsContext();
		}

		private void MoveToGlobals(object userdata)
		{
			if (!(userdata is FsmVariable { NamedVar: not null } fsmVariable))
			{
				return;
			}
			if (FsmVariables.GlobalVariables.Contains(fsmVariable.Name))
			{
				if (FsmVariables.GlobalVariables.GetVariable(fsmVariable.Name).VariableType != fsmVariable.NamedVar.VariableType)
				{
					Dialogs.OkDialog(Strings.Dialog_Make_Global_Variable, Strings.VariableManager_MoveToGlobals_Warning);
				}
				else if (Dialogs.YesNoDialog(Strings.Dialog_Make_Global_Variable, Strings.VariableManager_MoveToGlobals_Confirm))
				{
					RemoveLocalVariable(fsmVariable);
				}
			}
			else if (Dialogs.AreYouSure(Strings.Dialog_Make_Global_Variable))
			{
				FsmVariables.GlobalVariables.AddVariable(fsmVariable.NamedVar.Clone());
				RemoveLocalVariable(fsmVariable);
			}
		}

		private void RemoveLocalVariable(FsmVariable variable)
		{
			fsmVariablesEditor.DeleteVariable(variable, undo: false, checkDialog: false);
			FsmEditor.SelectedFsm.Reload();
			FsmEditor.SetFsmDirty();
			Reset();
			GlobalVariablesWindow.ResetView();
		}

		public static void SortVariables(Fsm fsm)
		{
			if (fsm != null)
			{
				SortVariables(fsm.Variables);
			}
		}

		public static void SortVariables(FsmVariables fsmVariables)
		{
			if (fsmVariables != null)
			{
				fsmVariables.BoolVariables = ArrayUtility.Sort(fsmVariables.BoolVariables);
				fsmVariables.FloatVariables = ArrayUtility.Sort(fsmVariables.FloatVariables);
				fsmVariables.IntVariables = ArrayUtility.Sort(fsmVariables.IntVariables);
				fsmVariables.Vector2Variables = ArrayUtility.Sort(fsmVariables.Vector2Variables);
				fsmVariables.Vector3Variables = ArrayUtility.Sort(fsmVariables.Vector3Variables);
				fsmVariables.GameObjectVariables = ArrayUtility.Sort(fsmVariables.GameObjectVariables);
				fsmVariables.ObjectVariables = ArrayUtility.Sort(fsmVariables.ObjectVariables);
				fsmVariables.RectVariables = ArrayUtility.Sort(fsmVariables.RectVariables);
				fsmVariables.QuaternionVariables = ArrayUtility.Sort(fsmVariables.QuaternionVariables);
				fsmVariables.MaterialVariables = ArrayUtility.Sort(fsmVariables.MaterialVariables);
				fsmVariables.TextureVariables = ArrayUtility.Sort(fsmVariables.TextureVariables);
				fsmVariables.StringVariables = ArrayUtility.Sort(fsmVariables.StringVariables);
				fsmVariables.ColorVariables = ArrayUtility.Sort(fsmVariables.ColorVariables);
			}
		}

		public void SelectVariable(NamedVariable variable)
		{
			fsmVariablesEditor.SelectVariable(variable.Name);
		}
	}
}
