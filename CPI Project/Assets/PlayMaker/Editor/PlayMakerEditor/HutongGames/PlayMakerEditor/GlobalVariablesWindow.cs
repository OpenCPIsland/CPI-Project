using System;
using System.Collections.Generic;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class GlobalVariablesWindow : BaseEditorWindow
	{
		private static NamedVariable delayedSelect;

		private static GlobalVariablesWindow instance;

		private FsmVariablesEditor fsmVariablesEditor;

		public static void SelectAfterOpening(NamedVariable variable)
		{
			delayedSelect = variable;
		}

		public override void InitWindowTitle()
		{
			SetTitle(Strings.GlobalsWindow_Title);
		}

		public override void Initialize()
		{
			isToolWindow = true;
			if (instance == null)
			{
				instance = this;
			}
			minSize = new Vector2(200f, 200f);
			this.fsmVariablesEditor = new FsmVariablesEditor(this, FsmVariables.GlobalsComponent);
			FsmVariablesEditor fsmVariablesEditor = this.fsmVariablesEditor;
			fsmVariablesEditor.SettingsButtonClicked = (EditorApplication.CallbackFunction)Delegate.Combine(fsmVariablesEditor.SettingsButtonClicked, new EditorApplication.CallbackFunction(DoSettingsMenu));
			FsmVariablesEditor fsmVariablesEditor2 = this.fsmVariablesEditor;
			fsmVariablesEditor2.VariableContextClicked = (FsmVariablesEditor.ContextClickVariable)Delegate.Combine(fsmVariablesEditor2.VariableContextClicked, new FsmVariablesEditor.ContextClickVariable(DoVariableContextMenu));
			FsmVariablesEditor fsmVariablesEditor3 = this.fsmVariablesEditor;
			fsmVariablesEditor3.RefreshButtonClicked = (Action)Delegate.Combine(fsmVariablesEditor3.RefreshButtonClicked, new Action(FsmSearch.UpdateAll));
			if (delayedSelect != null)
			{
				SelectVariable(delayedSelect);
				delayedSelect = null;
			}
		}

		public override void DoGUI()
		{
			EditorGUIUtility.wideMode = FsmEditorSettings.InspectorWideMode;
			fsmVariablesEditor.SetTarget(FsmVariables.GlobalsComponent);
			fsmVariablesEditor.OnGUI();
			GUILayout.BeginVertical(FsmEditorStyles.TopBarBG);
			EditorGUILayout.HelpBox(Strings.GlobalVariablesWindow_Note_Asset_Location, MessageType.Info);
			GUILayout.EndVertical();
		}

		public static void ResetView()
		{
			if (instance != null)
			{
				instance.fsmVariablesEditor.Reset();
			}
		}

		public static void UpdateView()
		{
			if (instance != null)
			{
				instance.fsmVariablesEditor.UpdateView();
			}
		}

		private void DoSettingsMenu()
		{
			GenericMenu genericMenu = new GenericMenu();
			genericMenu.AddItem(new GUIContent("Auto Refresh Used Counts"), FsmEditorSettings.AutoRefreshFsmInfo, EditorCommands.ToggleAutoRefreshFsmInfo);
			genericMenu.AddItem(new GUIContent(Strings.Menu_Debug_Variable_Values), FsmEditorSettings.DebugVariables, EditorCommands.ToggleDebugVariables);
			genericMenu.AddSeparator("");
			genericMenu.AddItem(new GUIContent(Strings.Menu_Select_Globals_Asset), on: false, () =>
			{
				Selection.activeObject = FsmVariables.GlobalsComponent;
			});
			genericMenu.AddSeparator("");
			genericMenu.AddItem(new GUIContent(Strings.Menu_Online_Help), on: false, OpenOnlineHelp);
			genericMenu.ShowAsContext();
		}

		private void OnFocus()
		{
			if (FsmEditorSettings.AutoRefreshFsmInfo && !EditorApplication.isPlayingOrWillChangePlaymode)
			{
				FsmSearch.RefreshAll();
				UpdateView();
			}
		}

		private static void OpenOnlineHelp()
		{
			EditorCommands.OpenWikiPage(WikiPages.VariableManager);
		}

		private void DoVariableContextMenu(FsmVariable variable)
		{
			GenericMenu genericMenu = new GenericMenu();
			List<FsmInfo> globalVariablesUsageList = FsmSearch.GetGlobalVariablesUsageList(variable.NamedVar);
			if (globalVariablesUsageList.Count == 0)
			{
				genericMenu.AddDisabledItem(new GUIContent(Strings.Menu_No_FSMs_use_this_variable));
			}
			else
			{
				foreach (FsmInfo item in globalVariablesUsageList)
				{
					genericMenu.AddItem(new GUIContent(Labels.GetFullFsmLabel(item.fsm)), FsmEditor.SelectedFsm == item.fsm, EditorCommands.SelectFsm, item.fsm);
				}
			}
			genericMenu.ShowAsContext();
		}

		public static void SelectVariable(NamedVariable variable)
		{
			if (!(instance == null))
			{
				instance.fsmVariablesEditor.SelectVariable(variable.Name);
			}
		}
	}
}
