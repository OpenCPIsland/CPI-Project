using HutongGames.Editor;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public static class FsmEditorContent
	{
		private static readonly GUIContent tempContent = new GUIContent();

		public static GUIContent RefreshVariablesList { get; private set; }

		public static GUIContent RefreshEventList { get; private set; }

		public static GUIContent ActionPreview { get; private set; }

		public static GUIContent DebugActions { get; private set; }

		public static GUIContent HideUnused { get; private set; }

		public static GUIContent RuntimeSection { get; private set; }

		public static GUIContent SettingsSection { get; private set; }

		public static GUIContent InputsSection { get; private set; }

		public static GUIContent OutputsSection { get; private set; }

		public static GUIContent EventsSection { get; private set; }

		public static GUIContent EditorLogButton { get; private set; }

		public static GUIContent RefreshActionUsage { get; private set; }

		public static GUIContent AddActionToState { get; private set; }

		public static GUIContent AddActionToNewFsm { get; private set; }

		public static GUIContent IsInputLabel { get; private set; }

		public static GUIContent IsOutputLabel { get; private set; }

		public static GUIContent IsOutputEventLabel { get; private set; }

		public static GUIContent SceneGizmoIcon { get; private set; }

		public static GUIContent PrefabWarning { get; private set; }

		public static GUIContent ModifiedPrefabLabel { get; private set; }

		public static GUIContent AddedComponentOverrideLabel { get; private set; }

		public static GUIContent FavoritesLabel { get; private set; }

		public static GUIContent ManualUpdate { get; private set; }

		public static GUIContent KeepDelayedEvents { get; private set; }

		public static GUIContent LockFsmButton { get; private set; }

		public static GUIContent MenuGraphViewCopyStates { get; private set; }

		public static GUIContent MenuGraphViewPasteStates { get; private set; }

		public static GUIContent GroupStates { get; private set; }

		public static GUIContent MenuSelectAllActions { get; private set; }

		public static GUIContent MenuCopySelectedActions { get; private set; }

		public static GUIContent MenuPasteActions { get; private set; }

		public static GUIContent EditCategoryLabel { get; private set; }

		public static GUIContent GlobalVariableName { get; set; }

		public static GUIContent GlobalEventName { get; set; }

		public static GUIContent FsmBrowserButton { get; private set; }

		public static GUIContent RecentButton { get; private set; }

		public static GUIContent BackButton { get; private set; }

		public static GUIContent ForwardButton { get; private set; }

		public static GUIContent StateBrowserButton { get; private set; }

		public static GUIContent BrowseButton { get; private set; }

		public static GUIContent HelpButton { get; private set; }

		public static GUIContent DeleteButton { get; private set; }

		public static GUIContent ResetButton { get; private set; }

		public static GUIContent UpButton { get; private set; }

		public static GUIContent DownButton { get; private set; }

		public static GUIContent VariableButton { get; private set; }

		public static GUIContent SettingsButton { get; private set; }

		public static GUIContent PopupButton { get; private set; }

		public static GUIContent Play { get; private set; }

		public static GUIContent Pause { get; private set; }

		public static GUIContent Step { get; private set; }

		public static GUIContent MainToolbarSelectedGO { get; private set; }

		public static GUIContent MainToolbarSelectedFSM { get; private set; }

		public static GUIContent MainToolbarLock { get; private set; }

		public static GUIContent MainToolbarPrefabTypeNone { get; private set; }

		public static GUIContent MainToolbarSelectTemplateUsage { get; private set; }

		public static GUIContent MainToolbarShowMinimap { get; private set; }

		public static GUIContent NewVariableLabel { get; private set; }

		public static GUIContent EditVariableLabel { get; private set; }

		public static GUIContent GlobalVariablesLabel { get; private set; }

		public static GUIContent VariableNameLabel { get; private set; }

		public static GUIContent VariableTypeLabel { get; private set; }

		public static GUIContent VariableValueLabel { get; private set; }

		public static GUIContent GlobalsLabel { get; private set; }

		public static GUIContent VariableUseCountLabel { get; private set; }

		public static GUIContent TooltipLabel { get; private set; }

		public static GUIContent TypeLabel { get; private set; }

		public static GUIContent InspectorLabel { get; private set; }

		public static GUIContent NetworkSyncNotSupportedLabel { get; private set; }

		public static GUIContent EditVariableTypeLabel { get; private set; }

		public static GUIContent AddLabel { get; private set; }

		public static GUIContent GlobalVariablesNameLabel { get; private set; }

		public static GUIContent GlobalVariablesTypeLabel { get; private set; }

		public static GUIContent AddGlobalVariableLabel { get; private set; }

		public static GUIContent GlobalVariableUseCountLabel { get; private set; }

		public static GUIContent SystemEventNameLabel { get; private set; }

		public static GUIContent EditEventNameLabel { get; private set; }

		public static GUIContent AddEventLabel { get; private set; }

		public static GUIContent EventInspectorLabel { get; private set; }

		public static GUIContent EventBrowserButtonLabel { get; private set; }

		public static GUIContent EventBroadcastIcon { get; private set; }

		public static GUIContent EventBroadcastButton { get; private set; }

		public static GUIContent EventSendButton { get; private set; }

		public static GUIContent EventSendGlobalButton { get; private set; }

		public static GUIContent EventHeaderLabel { get; private set; }

		public static GUIContent EventUsedHeaderLabel { get; private set; }

		public static GUIContent GlobalEventTooltipLabel { get; private set; }

		public static GUIContent DebugToolbarErrorCount { get; private set; }

		public static GUIContent DebugToolbarDebug { get; private set; }

		public static GUIContent DebugToolbarPrev { get; private set; }

		public static GUIContent DebugToolbarNext { get; private set; }

		public static GUIContent ErrorIcon { get; private set; }

		public static GUIContent StateTitleBox { get; private set; }

		public static GUIContent StateDescription { get; private set; }

		public static GUIContent FsmDescription { get; private set; }

		public static GUIContent EventLabel { get; private set; }

		public static GUIContent HintGettingStarted { get; private set; }

		public static GUIContent HintGraphShortcuts { get; private set; }

		public static GUIContent HintGraphCommands { get; private set; }

		public static Vector2 HintGettingStartedSize { get; private set; }

		public static Vector2 HintGraphShortcutsSize { get; private set; }

		public static Vector2 HintGraphCommandsSize { get; private set; }

		public static GUIContent BrowseTemplateButton { get; private set; }

		public static GUIContent MaxLoopOverrideLabel { get; private set; }

		public static GUIContent ShowStateLabelsLabel { get; private set; }

		public static GUIContent EnableBreakpointsLabel { get; private set; }

		public static GUIContent EnableDebugFlowLabel { get; private set; }

		public static GUIContent EnableDebugFlowInFsmLabel { get; private set; }

		public static GUIContent ResetOnDisableLabel { get; private set; }

		public static GUIContent ResetVariablesOnDisableLabel { get; private set; }

		public static GUIContent FsmControlsLabel { get; private set; }

		public static GUIContent DebugControlsLabel { get; private set; }

		public static GUIContent FsmInfoLabel { get; private set; }

		public static GUIContent NetworkSyncLabel { get; private set; }

		public static GUIContent UseTemplateLabel { get; private set; }

		public static GUIContent RefreshTemplateLabel { get; private set; }

		public static GUIContent EditFsmButton { get; private set; }

		public static GUIContent ConfirmEditPrefabInstance { get; set; }

		public static GUIContent SortUpButton { get; private set; }

		public static GUIContent SortDownButton { get; private set; }

		public static void Init(bool usingProSkin)
		{
			PrefabWarning = new GUIContent($"<b>{Strings.Label_Prefab_Instance}</b>\r\n{Strings.EditPrefab_Disconnect_Info}", EditorGUIUtility.FindTexture("Prefab Icon"));
			ModifiedPrefabLabel = new GUIContent($"<b>{Strings.Label_Prefab_Instance_Modified}</b>\r\n{Strings.EditPrefab_Disconnect_Info}", EditorGUIUtility.FindTexture("Prefab Icon"));
			AddedComponentOverrideLabel = new GUIContent(string.Format("<b>{0}</b>\r\n{1}", "Prefab Override", "This FSM has been added as an override to a Prefab Instance."), EditorGUIUtility.FindTexture("Prefab Icon"));
			RefreshVariablesList = new GUIContent("Refresh", "Update Global Variables Used Counts.\n\nNOTE: This only counts variables used in currently loaded FSMs. Variables might also be used in other scenes or prefabs.");
			RefreshEventList = new GUIContent("Refresh", "Refresh Event List");
			ActionPreview = new GUIContent(Strings.ActionSelector_Preview, "Show action preview.");
			DebugActions = new GUIContent(Strings.Label_Debug, Strings.Tooltip_Variables_Debug);
			HideUnused = new GUIContent(Strings.Label_Hide_Unused, Strings.Tooltip_Hide_Unused);
			RuntimeSection = new GUIContent("Runtime");
			SettingsSection = new GUIContent("Settings");
			InputsSection = new GUIContent("Inputs");
			OutputsSection = new GUIContent("Outputs");
			EventsSection = new GUIContent("Events");
			EditorLogButton = new GUIContent(FsmEditorStyles.LogIcon, "Open the Editor Log");
			RefreshActionUsage = new GUIContent("Refresh", Strings.Label_Refresh_Action_Usage_Tooltip);
			AddActionToState = new GUIContent(Strings.ActionSelector_Add_Action_To_State, Strings.ActionSelector_Add_Action_To_State_Tooltip);
			AddActionToNewFsm = new GUIContent(Strings.ActionSelector_Add_Action_to_New_FSM, Strings.ActionSelector_Add_Action_to_New_FSM_Tooltip);
			IsInputLabel = new GUIContent(Strings.Label_Input, Strings.Label_Variable_Input_Tooltip);
			IsOutputLabel = new GUIContent(Strings.Label_Output, Strings.Label_Variable_Output_Tooltip);
			IsOutputEventLabel = new GUIContent(Strings.Label_Output, "Expose event in Template Inspectors.\nFor example, in Run FSM Action.");
			SceneGizmoIcon = new GUIContent(Files.LoadTexture("sceneGizmo", 14, 14));
			FavoritesLabel = new GUIContent(Strings.Label_Favorites, Strings.Tooltip_Favorites);
			ManualUpdate = new GUIContent(Strings.Label_Manual_Update, Strings.Tooltip_ManualUpdate);
			KeepDelayedEvents = new GUIContent(Strings.Label_KeepDelayedEvents, Strings.Tooltip_KeepDelayedEvents);
			LockFsmButton = new GUIContent(Strings.Label_Lock, Strings.Tooltip_Lock_and_password_protect_FSM);
			ConfirmEditPrefabInstance = new GUIContent(Strings.Label_Confirm_Editing_Prefab_Instances, Strings.Tooltip_Disable_editing_of_prefab_intances);
			EditFsmButton = new GUIContent(Strings.Label_Edit, Strings.Tooltip_Edit_in_the_PlayMaker_Editor);
			RefreshTemplateLabel = new GUIContent(Strings.Label_Refresh_Template, Strings.Tooltip_Refresh_Template);
			UseTemplateLabel = new GUIContent(Strings.Label_Use_Template, Strings.Tooltip_Use_Template);
			BrowseTemplateButton = new GUIContent(Strings.Label_Browse, Strings.Tooltip_Browse_Templates);
			MaxLoopOverrideLabel = new GUIContent(Strings.Label_Max_Loop_Override, Strings.Tooltip_Max_Loop_Override);
			ShowStateLabelsLabel = new GUIContent(Strings.Label_Show_State_Labels, Strings.Tooltip_Show_State_Label);
			EnableBreakpointsLabel = new GUIContent(Strings.Label_Enable_Breakpoints, Strings.Tooltip_Enable_Breakpoints);
			EnableDebugFlowLabel = new GUIContent(Strings.FsmEditorSettings_Enable_DebugFlow, Strings.FsmEditorSettings_Enable_DebugFlow_Tooltip);
			EnableDebugFlowInFsmLabel = new GUIContent(Strings.FsmEditorSettings_Enable_DebugFlow, Strings.FsmEditorSettings_Enable_DebugFlowInFSM);
			ResetOnDisableLabel = new GUIContent(Strings.Label_Reset_On_Disable, Strings.Tooltip_Reset_On_Disable);
			ResetVariablesOnDisableLabel = new GUIContent(Strings.Label_Reset_Variables, Strings.Label_Reset_Variables_Tooltip);
			FsmControlsLabel = new GUIContent(Strings.Label_Controls, Strings.Tooltip_Controls);
			DebugControlsLabel = new GUIContent(Strings.Label_Debug, Strings.Label_Debug_Tooltip);
			FsmInfoLabel = new GUIContent(Strings.Label_Info, "Summary info:\nEvents used, templates used...");
			NetworkSyncLabel = new GUIContent(Strings.Label_Network_Sync, Strings.Tooltip_Variables_Set_To_Network_Sync);
			GroupStates = new GUIContent("Group");
			MenuGraphViewCopyStates = new GUIContent(Strings.Menu_GraphView_Copy_States + " %c");
			MenuGraphViewPasteStates = new GUIContent(Strings.Menu_GraphView_Paste_States + " %v");
			MenuSelectAllActions = new GUIContent(Strings.Menu_Select_All_Actions + " %a");
			MenuPasteActions = new GUIContent(Strings.Menu_Paste_Actions + " %v");
			MenuCopySelectedActions = new GUIContent(Strings.Menu_Copy_Selected_Actions + " %c");
			EditCategoryLabel = new GUIContent(Strings.Category, Strings.Category_Tooltip);
			GlobalVariableName = new GUIContent(Strings.Variable, Strings.Variable_Tooltip_Warning);
			GlobalEventName = new GUIContent(Strings.Label_Global_Event, Strings.Event_Tooltip_Warning);
			StateBrowserButton = new GUIContent(Files.LoadEmbeddedTexture("browserIcon", 14, 14), Strings.Command_State_Browser);
			HelpButton = new GUIContent(GUIHelpers.GetBuiltinIcon("_Help"), Strings.Tooltip_Doc_Button);
			Play = new GUIContent(Files.LoadEmbeddedTexture("playButton", 17, 17));
			Pause = new GUIContent(Files.LoadEmbeddedTexture("pauseButton", 17, 17));
			Step = new GUIContent(Files.LoadEmbeddedTexture("stepButton", 17, 17));
			NewVariableLabel = new GUIContent(Strings.Label_New_Variable, Strings.Tooltip_New_Variable);
			EditVariableLabel = new GUIContent(Strings.Label_Name);
			GlobalVariablesLabel = new GUIContent(Strings.Label_Global_Variables, Strings.Tooltip_Global_Variables);
			VariableNameLabel = new GUIContent(Strings.Label_Name, Strings.Tooltip_Variable_Name);
			VariableTypeLabel = new GUIContent(Strings.Label_Type, Strings.Tooltip_Variable_Type);
			VariableValueLabel = new GUIContent(Strings.Label_Value);
			GlobalsLabel = new GUIContent(Strings.Label_Globals, Strings.Tooltip_Globals);
			VariableUseCountLabel = new GUIContent(Strings.Label_Used, Strings.Tooltip_Variable_Used_Count);
			TooltipLabel = new GUIContent(Strings.Label_Tooltip, "Tooltip visible when rolling over the variable.");
			TypeLabel = new GUIContent(Strings.Label_Type, Strings.Label_Variable_Type_Tooltip);
			InspectorLabel = new GUIContent(Strings.Label_Inspector, Strings.Tooltip_Inspector);
			NetworkSyncLabel = new GUIContent(Strings.Label_Network_Sync, Strings.Tooltip_Network_Sync);
			NetworkSyncNotSupportedLabel = new GUIContent(Strings.Label_Network_Sync, Strings.Tooltip_Network_Sync_Not_Supported);
			EditVariableTypeLabel = new GUIContent(Strings.Label_Variable_Type, Strings.Tooltip_Edit_Variable_Type);
			AddLabel = new GUIContent(Strings.Label_Add);
			GlobalVariablesNameLabel = new GUIContent(Strings.Label_Name, Strings.Tooltip_Global_Variables_Header);
			GlobalVariablesTypeLabel = new GUIContent(Strings.Label_Type, Strings.Tooltip_Global_Variables_Type);
			AddGlobalVariableLabel = new GUIContent(Strings.Label_New_Variable, Strings.Tooltip_Add_Global_Variable);
			GlobalVariableUseCountLabel = new GUIContent(Strings.Label_Used, Strings.Tooltip_Global_Variables_Used_Count);
			SystemEventNameLabel = new GUIContent(Strings.Label_System_Event, Strings.Label_System_Event_Tooltip);
			EditEventNameLabel = new GUIContent(Strings.Label_Event_Name, Strings.Tooltip_EventManager_Edit_Event);
			AddEventLabel = new GUIContent(Strings.Label_Add_Event, Strings.Tooltip_EventManager_Add_Event);
			EventInspectorLabel = new GUIContent(Strings.Label_Inspector, Strings.Tooltip_EventManager_Inspector_Checkbox);
			EventBrowserButtonLabel = new GUIContent(Strings.Command_Event_Browser, Strings.Tooltip_Event_Browser_Button_in_Events_Tab);
			EventBroadcastIcon = new GUIContent(FsmEditorStyles.BroadcastIcon, Strings.Tooltip_Global_Event_Flag);
			EventBroadcastButton = new GUIContent(FsmEditorStyles.BroadcastIcon, "Press to broadcast the event.");
			EventSendButton = new GUIContent("", "Press to send the event.");
			EventSendGlobalButton = new GUIContent("", "Press to broadcast the event.");
			EventHeaderLabel = new GUIContent(Strings.Label_Event, "Hint: Right-click event to see usage.");
			EventUsedHeaderLabel = new GUIContent(Strings.Label_Used, Strings.Tooltip_Events_Used_By_States);
			GlobalEventTooltipLabel = new GUIContent("", Strings.Label_Global);
			SettingsButton = new GUIContent(GUIHelpers.GetBuiltinIcon("_Popup"), Strings.Command_Settings);
			MainToolbarShowMinimap = GetIconContent("minimapIcon", 14, 14, Strings.Tooltip_Toggle_Minimap);
			BackButton = GetIconContent("backIcon", 11, 14, Strings.Tooltip_Select_Previous_FSM);
			ForwardButton = GetIconContent("forwardIcon", 11, 14, Strings.Tooltip_Select_Next_FSM);
			RecentButton = GetIconContent("recentListIcon", 10, 14, Strings.MainToolbar_Recent);
			if (usingProSkin)
			{
				FsmBrowserButton = new GUIContent(Files.LoadEmbeddedTexture("browserIcon", 14, 14), Strings.Tooltip_Editor_Windows);
				DeleteButton = new GUIContent(Files.LoadEmbeddedTexture("deleteIcon", 17, 14), Strings.Command_Delete);
				ResetButton = new GUIContent(Files.LoadEmbeddedTexture("deleteIcon", 17, 14), Strings.Command_Reset);
				UpButton = new GUIContent(Files.LoadEmbeddedTexture("upIcon", 17, 14), Strings.Command_Move_Up);
				DownButton = new GUIContent(Files.LoadEmbeddedTexture("downIcon", 17, 14), Strings.Command_Move_Down);
				VariableButton = new GUIContent(Files.LoadEmbeddedTexture("variableIcon", 17, 14), Strings.Option_Use_Variable);
				BrowseButton = new GUIContent(Files.LoadEmbeddedTexture("browseIcon", 17, 14), Strings.Command_Browse);
				PopupButton = new GUIContent(Files.LoadEmbeddedTexture("browseIcon", 17, 14), "");
				SortUpButton = new GUIContent(Files.LoadEmbeddedTexture("SortOrderUp", 8, 16), "");
				SortDownButton = new GUIContent(Files.LoadEmbeddedTexture("SortOrderDown", 8, 16), "");
			}
			else
			{
				FsmBrowserButton = new GUIContent(Files.LoadEmbeddedTexture("browserIcon_indie", 14, 14), Strings.Tooltip_Editor_Windows);
				DeleteButton = new GUIContent(Files.LoadEmbeddedTexture("deleteIcon_indie", 17, 14), Strings.Command_Delete);
				ResetButton = new GUIContent(Files.LoadEmbeddedTexture("deleteIcon_indie", 17, 14), Strings.Command_Reset);
				UpButton = new GUIContent(Files.LoadEmbeddedTexture("upIcon_indie", 17, 14), Strings.Command_Move_Up);
				DownButton = new GUIContent(Files.LoadEmbeddedTexture("downIcon_indie", 17, 14), Strings.Command_Move_Down);
				VariableButton = new GUIContent(Files.LoadEmbeddedTexture("variableIcon_indie", 17, 14), Strings.Option_Use_Variable);
				BrowseButton = new GUIContent(Files.LoadEmbeddedTexture("browseIcon_indie", 17, 14), Strings.Command_Browse);
				PopupButton = new GUIContent(Files.LoadEmbeddedTexture("browseIcon_indie", 17, 14), "");
				SortUpButton = new GUIContent(Files.LoadEmbeddedTexture("SortOrderUp_indie", 8, 16), "");
				SortDownButton = new GUIContent(Files.LoadEmbeddedTexture("SortOrderDown_indie", 8, 16), "");
			}
			DebugToolbarErrorCount = new GUIContent("", Strings.DebugToolbar_Error_Count_Tooltip);
			DebugToolbarDebug = new GUIContent(Strings.DebugToolbar_Label_Debug, Strings.DebugToolbar_Label_Debug_Tooltip);
			DebugToolbarPrev = new GUIContent(Strings.DebugToolbar_Button_Prev, Strings.DebugToolbar_Button_Prev_Toolrip);
			DebugToolbarNext = new GUIContent(Strings.DebugToolbar_Button_Next, Strings.DebugToolbar_Button_Next_Tooltip);
			ErrorIcon = new GUIContent(FsmEditorStyles.StateErrorIcon, "Has Errors!");
			StateTitleBox = new GUIContent();
			StateDescription = new GUIContent();
			FsmDescription = new GUIContent();
			EventLabel = new GUIContent();
			MainToolbarSelectedGO = new GUIContent();
			MainToolbarSelectedFSM = new GUIContent();
			MainToolbarLock = new GUIContent(Strings.Command_Lock_Selected_FSM, Strings.Tooltip_Lock_Selected_FSM);
			MainToolbarPrefabTypeNone = new GUIContent(Strings.Label_Select, Strings.Command_Select_GameObject);
			MainToolbarSelectTemplateUsage = new GUIContent(Strings.Label_Select, Strings.Label_Find_Template_Usages_Tooltip);
			HintGettingStarted = new GUIContent(Strings.Hint_GraphView_Getting_Started);
			HintGraphCommands = new GUIContent("Toggle Hints:\nAdd State:\nAdd FINISHED Event:\nAdd Transition State:\nQuick Delete:\nOverride Grid Snap:\nConstrain Drag:\nSelect Start State:\nFollow Transition:\nLock Link Direction:\nMove Selected Transition:");
			string text = "F1\nCtrl Click Canvas\nCtrl Click State\nCtrl Drag Transition\nCtrl Shift Click\nCtrl Drag States\nShift Drag States\nHome\nAlt Click Transition\nCtrl Left/Right\nCtrl Up/Down";
			if (Application.platform == RuntimePlatform.OSXEditor)
			{
				text = text.Replace("Ctrl", "Cmd");
			}
			HintGraphShortcuts = new GUIContent(text);
			HintGettingStartedSize = CalcLineWrappedContentSize(HintGettingStarted, FsmEditorStyles.HintBox);
			HintGraphShortcutsSize = CalcLineWrappedContentSize(HintGraphShortcuts, FsmEditorStyles.HintBox);
			HintGraphCommandsSize = CalcLineWrappedContentSize(HintGraphCommands, FsmEditorStyles.HintBox);
		}

		public static GUIContent GetIconContent(string resourceName, int width, int height, string tooltip)
		{
			if (FsmEditorStyles.UsingProSkin())
			{
				resourceName = "d_" + resourceName;
			}
			if (EditorGUIUtility.pixelsPerPoint > 1f)
			{
				resourceName += "@2x";
				width *= 2;
				height *= 2;
			}
			return new GUIContent(Files.LoadEmbeddedTexture(resourceName, width, height), tooltip);
		}

		public static GUIContent TempContent(string text, string tooltip = "")
		{
			tempContent.text = text;
			tempContent.image = null;
			tempContent.tooltip = tooltip;
			return tempContent;
		}

		public static GUIContent TempContent(Texture texture, string tooltip = "")
		{
			tempContent.text = "";
			tempContent.image = texture;
			tempContent.tooltip = tooltip;
			return tempContent;
		}

		public static GUIContent TempContent(string text, Texture texture, string tooltip = "")
		{
			tempContent.text = text;
			tempContent.image = texture;
			tempContent.tooltip = tooltip;
			return tempContent;
		}

		private static Vector2 CalcLineWrappedContentSize(GUIContent content, GUIStyle guiStyle)
		{
			guiStyle.CalcMinMaxWidth(content, out var _, out var maxWidth);
			return new Vector2(maxWidth, guiStyle.CalcHeight(content, maxWidth));
		}
	}
}
