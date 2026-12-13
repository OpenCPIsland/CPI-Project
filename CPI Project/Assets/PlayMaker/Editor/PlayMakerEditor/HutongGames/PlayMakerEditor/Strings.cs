using System.Collections.Generic;
using System.Globalization;

namespace HutongGames.PlayMakerEditor
{
	public partial class Strings
	{
		private static CultureInfo resourceCulture;

		public static CultureInfo Culture
		{
			get
			{
				return resourceCulture;
			}
			set
			{
				resourceCulture = value;
			}
		}

		public static string AboutPlaymaker_Hutong_Games_Link => GetString("AboutPlaymaker_Hutong_Games_Link");

		public static string AboutPlaymaker_Release_Notes => GetString("AboutPlaymaker_Release_Notes");

		public static string AboutPlaymaker_Special_Thanks => GetString("AboutPlaymaker_Special_Thanks");

		public static string AboutPlaymaker_Special_Thanks_People => GetString("AboutPlaymaker_Special_Thanks_People");

		public static string AboutPlaymaker_Title => GetString("AboutPlaymaker_Title");

		public static string AboutPlaymaker_Version_Info => GetString("AboutPlaymaker_Version_Info");

		public static string Action_Enable_Logging => GetString("Action_Enable_Logging");

		public static string Action_Sequence => GetString("Action_Sequence");

		public static string ActionEditor_Add_Component_MeshRenderer => GetString("ActionEditor_Add_Component_MeshRenderer");

		public static string ActionEditor_Add_Component_XXX => GetString("ActionEditor_Add_Component_XXX");

		public static string ActionEditor_Cannot_Add_Component_Type_XXX => GetString("ActionEditor_Cannot_Add_Component_Type_XXX");

		public static string ActionEditor_Click_to_Add_Required_Component => GetString("ActionEditor_Click_to_Add_Required_Component");

		public static string ActionEditor_Click_to_Add_Transition_to_State => GetString("ActionEditor_Click_to_Add_Transition_to_State");

		public static string ActionEditor_Create_New_Template => GetString("ActionEditor_Create_New_Template");

		public static string ActionEditor_Edit_Template => GetString("ActionEditor_Edit_Template");

		public static string ActionEditor_EditArray_Element_XXX => GetString("ActionEditor_EditArray_Element_XXX");

		public static string ActionEditor_EditFsmEventTarget_Exclude_Self => GetString("ActionEditor_EditFsmEventTarget_Exclude_Self");

		public static string ActionEditor_EditFsmEventTarget_FSM_Component => GetString("ActionEditor_EditFsmEventTarget_FSM_Component");

		public static string ActionEditor_EditFsmEventTarget_FSM_Component_Tooltip => GetString("ActionEditor_EditFsmEventTarget_FSM_Component_Tooltip");

		public static string ActionEditor_EditFsmEventTarget_FSM_Name => GetString("ActionEditor_EditFsmEventTarget_FSM_Name");

		public static string ActionEditor_EditFsmEventTarget_FSM_Name_Tooltip => GetString("ActionEditor_EditFsmEventTarget_FSM_Name_Tooltip");

		public static string ActionEditor_EditFsmProperty_Object_Type => GetString("ActionEditor_EditFsmProperty_Object_Type");

		public static string ActionEditor_EditFsmProperty_Target_Object => GetString("ActionEditor_EditFsmProperty_Target_Object");

		public static string ActionEditor_EditFsmProperty_Target_Object_Tooltip => GetString("ActionEditor_EditFsmProperty_Target_Object_Tooltip");

		public static string ActionEditor_EditLayoutOption_Option => GetString("ActionEditor_EditLayoutOption_Option");

		public static string ActionEditor_Error_Unsupported_Type_XXX => GetString("ActionEditor_Error_Unsupported_Type_XXX");

		public static string ActionEditor_Event_Target => GetString("ActionEditor_Event_Target");

		public static string ActionEditor_Label_Input => GetString("ActionEditor_Label_Input");

		public static string ActionEditor_Method_Name => GetString("ActionEditor_Method_Name");

		public static string ActionEditor_Parameter => GetString("ActionEditor_Parameter");

		public static string ActionEditor_Required_Field_Warning => GetString("ActionEditor_Required_Field_Warning");

		public static string ActionEditor_Send_Event_to_FSM_on_GameObject_Tooltip => GetString("ActionEditor_Send_Event_to_FSM_on_GameObject_Tooltip");

		public static string ActionEditor_Send_To_Children => GetString("ActionEditor_Send_To_Children");

		public static string ActionEditor_Send_To_Children_Tooltip => GetString("ActionEditor_Send_To_Children_Tooltip");

		public static string ActionEditor_Set_Event_Target => GetString("ActionEditor_Set_Event_Target");

		public static string ActionEditor_Show_FSM => GetString("ActionEditor_Show_FSM");

		public static string ActionEditor_Store_Bool => GetString("ActionEditor_Store_Bool");

		public static string ActionEditor_Store_Color => GetString("ActionEditor_Store_Color");

		public static string ActionEditor_Store_Enum => GetString("ActionEditor_Store_Enum");

		public static string ActionEditor_Store_Float => GetString("ActionEditor_Store_Float");

		public static string ActionEditor_Store_GameObject => GetString("ActionEditor_Store_GameObject");

		public static string ActionEditor_Store_Int => GetString("ActionEditor_Store_Int");

		public static string ActionEditor_Store_Material => GetString("ActionEditor_Store_Material");

		public static string ActionEditor_Store_Object => GetString("ActionEditor_Store_Object");

		public static string ActionEditor_Store_Quaternion => GetString("ActionEditor_Store_Quaternion");

		public static string ActionEditor_Store_Rect => GetString("ActionEditor_Store_Rect");

		public static string ActionEditor_Store_String => GetString("ActionEditor_Store_String");

		public static string ActionEditor_Store_Texture => GetString("ActionEditor_Store_Texture");

		public static string ActionEditor_Store_Vector2 => GetString("ActionEditor_Store_Vector2");

		public static string ActionEditor_Store_Vector3 => GetString("ActionEditor_Store_Vector3");

		public static string ActionEditor_Tooltip_Parameter_XXX => GetString("ActionEditor_Tooltip_Parameter_XXX");

		public static string ActionEditor_Tooltip_Send_Event_to_GameObject => GetString("ActionEditor_Tooltip_Send_Event_to_GameObject");

		public static string ActionEditor_Undo_Resize_Array => GetString("ActionEditor_Undo_Resize_Array");

		public static string ActionEditor_Undo_Resize_Compound_Array => GetString("ActionEditor_Undo_Resize_Compound_Array");

		public static string ActionReportWindow_Action_Changes_Title => GetString("ActionReportWindow_Action_Changes_Title");

		public static string ActionReportWindow_Description => GetString("ActionReportWindow_Description");

		public static string ActionReportWindow_Effected_States_Title => GetString("ActionReportWindow_Effected_States_Title");

		public static string ActionReportWindow_No_warnings_or_errors___ => GetString("ActionReportWindow_No_warnings_or_errors___");

		public static string ActionReportWindow_Sort_By_Action => GetString("ActionReportWindow_Sort_By_Action");

		public static string ActionReportWindow_Sort_By_FSM => GetString("ActionReportWindow_Sort_By_FSM");

		public static string ActionReportWindow_Title => GetString("ActionReportWindow_Title");

		public static string ActionSelector_Add_Action_to_New_FSM => GetString("ActionSelector_Add_Action_to_New_FSM");

		public static string ActionSelector_Add_Action_to_New_FSM_Tooltip => GetString("ActionSelector_Add_Action_to_New_FSM_Tooltip");

		public static string ActionSelector_Add_Action_To_State => GetString("ActionSelector_Add_Action_To_State");

		public static string ActionSelector_Add_Action_To_State_Tooltip => GetString("ActionSelector_Add_Action_To_State_Tooltip");

		public static string ActionSelector_Count_Postfix => GetString("ActionSelector_Count_Postfix");

		public static string ActionSelector_Disabled_when_playing => GetString("ActionSelector_Disabled_when_playing");

		public static string ActionSelector_Enable_Action_Browser_When_Playing => GetString("ActionSelector_Enable_Action_Browser_When_Playing");

		public static string ActionSelector_Preview => GetString("ActionSelector_Preview");

		public static string ActionSelector_Title => GetString("ActionSelector_Title");

		public static string ActionUtility_Add_Animation_Clip_to_GameObject => GetString("ActionUtility_Add_Animation_Clip_to_GameObject");

		public static string ActionUtility_AddAction_Missing_Action => GetString("ActionUtility_AddAction_Missing_Action");

		public static string BugReportWindow_Bug_Description_Label => GetString("BugReportWindow_Bug_Description_Label");

		public static string BugReportWindow_Bug_Title_Label => GetString("BugReportWindow_Bug_Title_Label");

		public static string BugReportWindow_Copy_Tooltip => GetString("BugReportWindow_Copy_Tooltip");

		public static string BugReportWindow_Error => GetString("BugReportWindow_Error");

		public static string BugReportWindow_FrequencyChoices_Always => GetString("BugReportWindow_FrequencyChoices_Always");

		public static string BugReportWindow_FrequencyChoices_Sometimes__but_not_always => GetString("BugReportWindow_FrequencyChoices_Sometimes__but_not_always");

		public static string BugReportWindow_FrequencyChoices_This_is_the_first_time => GetString("BugReportWindow_FrequencyChoices_This_is_the_first_time");

		public static string BugReportWindow_How_can_we_reproduce_it => GetString("BugReportWindow_How_can_we_reproduce_it");

		public static string BugReportWindow_How_often_does_it_happen => GetString("BugReportWindow_How_often_does_it_happen");

		public static string BugReportWindow_MissingDescription => GetString("BugReportWindow_MissingDescription");

		public static string BugReportWindow_MissingEmail => GetString("BugReportWindow_MissingEmail");

		public static string BugReportWindow_MissingTitle => GetString("BugReportWindow_MissingTitle");

		public static string BugReportWindow_Progress => GetString("BugReportWindow_Progress");

		public static string BugReportWindow_Submit_Button => GetString("BugReportWindow_Submit_Button");

		public static string BugReportWindow_Success => GetString("BugReportWindow_Success");

		public static string BugReportWindow_Title => GetString("BugReportWindow_Title");

		public static string BugReportWindow_What_happened => GetString("BugReportWindow_What_happened");

		public static string BugReportWindow_Where_does_it_happen => GetString("BugReportWindow_Where_does_it_happen");

		public static string BugReportWindow_Your_E_mail => GetString("BugReportWindow_Your_E_mail");

		public static string BugReportWindow_Your_E_mail_Tooltip => GetString("BugReportWindow_Your_E_mail_Tooltip");

		public static string Category => GetString("Category");

		public static string Category_Tooltip => GetString("Category_Tooltip");

		public static string Command_Add_Action => GetString("Command_Add_Action");

		public static string Command_Add_Event => GetString("Command_Add_Event");

		public static string Command_Add_FSM_Component => GetString("Command_Add_FSM_Component");

		public static string Command_Add_FSM_to_Selected => GetString("Command_Add_FSM_to_Selected");

		public static string Command_Add_Global_Transition => GetString("Command_Add_Global_Transition");

		public static string Command_Add_Global_Variable => GetString("Command_Add_Global_Variable");

		public static string Command_Add_New_State => GetString("Command_Add_New_State");

		public static string Command_Add_Selected_Event_To_FSM => GetString("Command_Add_Selected_Event_To_FSM");

		public static string Command_Add_State => GetString("Command_Add_State");

		public static string Command_Add_Template_to_Selected => GetString("Command_Add_Template_to_Selected");

		public static string Command_Add_Transition => GetString("Command_Add_Transition");

		public static string Command_Add_Variable => GetString("Command_Add_Variable");

		public static string Command_Adjust_iTween_Path => GetString("Command_Adjust_iTween_Path");

		public static string Command_Browse => GetString("Command_Browse");

		public static string Command_Browse_Screenshots => GetString("Command_Browse_Screenshots");

		public static string Command_Cancel => GetString("Command_Cancel");

		public static string Command_Change_Global_Variable_Type => GetString("Command_Change_Global_Variable_Type");

		public static string Command_Clear_Breakpoints => GetString("Command_Clear_Breakpoints");

		public static string Command_Clear_Watermark => GetString("Command_Clear_Watermark");

		public static string Command_Console => GetString("Command_Console");

		public static string Command_Copy => GetString("Command_Copy");

		public static string Command_Delete => GetString("Command_Delete");

		public static string Command_Delete_Action => GetString("Command_Delete_Action");

		public static string Command_Delete_Actions => GetString("Command_Delete_Actions");

		public static string Command_Delete_All_Actions => GetString("Command_Delete_All_Actions");

		public static string Command_Delete_Event => GetString("Command_Delete_Event");

		public static string Command_Delete_Event_From_All_FSMs => GetString("Command_Delete_Event_From_All_FSMs");

		public static string Command_Delete_Global_Transition => GetString("Command_Delete_Global_Transition");

		public static string Command_Delete_State => GetString("Command_Delete_State");

		public static string Command_Delete_States => GetString("Command_Delete_States");

		public static string Command_Delete_Unused_Variables => GetString("Command_Delete_Unused_Variables");

		public static string Command_Delete_Variables_Are_you_sure => GetString("Command_Delete_Variables_Are_you_sure");

		public static string Command_DeleteTemplate => GetString("Command_DeleteTemplate");

		public static string Command_Edit => GetString("Command_Edit");

		public static string Command_Edit_Action => GetString("Command_Edit_Action");

		public static string Command_Edit_Event_Global_Setting => GetString("Command_Edit_Event_Global_Setting");

		public static string Command_Edit_Global_Variable => GetString("Command_Edit_Global_Variable");

		public static string Command_Enable_Action => GetString("Command_Enable_Action");

		public static string Command_Enable_All_Actions => GetString("Command_Enable_All_Actions");

		public static string Command_Enable_Watermarks => GetString("Command_Enable_Watermarks");

		public static string Command_Event_Browser => GetString("Command_Event_Browser");

		public static string Command_Export_Globals => GetString("Command_Export_Globals");

		public static string Command_Finished => GetString("Command_Finished");

		public static string Command_Global_Variables => GetString("Command_Global_Variables");

		public static string Command_Import_Globals => GetString("Command_Import_Globals");

		public static string Command_Insert_Action => GetString("Command_Insert_Action");

		public static string Command_Lock_Selected_FSM => GetString("Command_Lock_Selected_FSM");

		public static string Command_Move_Action_Down => GetString("Command_Move_Action_Down");

		public static string Command_Move_Action_Up => GetString("Command_Move_Action_Up");

		public static string Command_Move_Actions => GetString("Command_Move_Actions");

		public static string Command_Move_Down => GetString("Command_Move_Down");

		public static string Command_Move_State => GetString("Command_Move_State");

		public static string Command_Move_Up => GetString("Command_Move_Up");

		public static string Command_New => GetString("Command_New");

		public static string Command_New_Global_Event => GetString("Command_New_Global_Event");

		public static string Command_Open => GetString("Command_Open");

		public static string Command_Open_Screenshot => GetString("Command_Open_Screenshot");

		public static string Command_Paste => GetString("Command_Paste");

		public static string Command_Paste_FSM => GetString("Command_Paste_FSM");

		public static string Command_Paste_FSM_to_Selected => GetString("Command_Paste_FSM_to_Selected");

		public static string Command_Paste_States => GetString("Command_Paste_States");

		public static string Command_Paste_Template => GetString("Command_Paste_Template");

		public static string Command_Ping_Template_Asset => GetString("Command_Ping_Template_Asset");

		public static string Command_Preferences => GetString("Command_Preferences");

		public static string Command_Remove_FSM_Component => GetString("Command_Remove_FSM_Component");

		public static string Command_Rename => GetString("Command_Rename");

		public static string Command_Rename_Action => GetString("Command_Rename_Action");

		public static string Command_Rename_Event => GetString("Command_Rename_Event");

		public static string Command_Rename_State => GetString("Command_Rename_State");

		public static string Command_Reset => GetString("Command_Reset");

		public static string Command_Reset_Action => GetString("Command_Reset_Action");

		public static string Command_Reset_Action_Name => GetString("Command_Reset_Action_Name");

		public static string Command_Save_Selection_as_Template => GetString("Command_Save_Selection_as_Template");

		public static string Command_Select_GameObject => GetString("Command_Select_GameObject");

		public static string Command_Set_As_Start_State => GetString("Command_Set_As_Start_State");

		public static string Command_Set_Link_Constraint => GetString("Command_Set_Link_Constraint");

		public static string Command_Set_Link_Style => GetString("Command_Set_Link_Style");

		public static string Command_Set_Selected_States_Color => GetString("Command_Set_Selected_States_Color");

		public static string Command_Set_Start_State => GetString("Command_Set_Start_State");

		public static string Command_Set_State_Color => GetString("Command_Set_State_Color");

		public static string Command_Set_Transition_Color => GetString("Command_Set_Transition_Color");

		public static string Command_Set_Transition_Event => GetString("Command_Set_Transition_Event");

		public static string Command_Set_Transition_Target => GetString("Command_Set_Transition_Target");

		public static string Command_Settings => GetString("Command_Settings");

		public static string Command_Show => GetString("Command_Show");

		public static string Command_State_Browser => GetString("Command_State_Browser");

		public static string Command_Toggle_Breakpoint => GetString("Command_Toggle_Breakpoint");

		public static string Command_Toggle_Hints => GetString("Command_Toggle_Hints");

		public static string Could_not_find_PlayMaker_dll_ => GetString("Could_not_find_PlayMaker_dll_");

		public static string Could_not_load_resource => GetString("Could_not_load_resource");

		public static string CustomActionWizard_Action_Folder => GetString("CustomActionWizard_Action_Folder");

		public static string CustomActionWizard_Action_Name_contains_invalid_characters => GetString("CustomActionWizard_Action_Name_contains_invalid_characters");

		public static string CustomActionWizard_Add_Methods => GetString("CustomActionWizard_Add_Methods");

		public static string CustomActionWizard_Code_Preview => GetString("CustomActionWizard_Code_Preview");

		public static string CustomActionWizard_Copy_Code => GetString("CustomActionWizard_Copy_Code");

		public static string CustomActionWizard_Copy_Code_Tooltip => GetString("CustomActionWizard_Copy_Code_Tooltip");

		public static string CustomActionWizard_Custom_Category => GetString("CustomActionWizard_Custom_Category");

		public static string CustomActionWizard_Custom_Error_Checker => GetString("CustomActionWizard_Custom_Error_Checker");

		public static string CustomActionWizard_Error_Could_not_create_directory => GetString("CustomActionWizard_Error_Could_not_create_directory");

		public static string CustomActionWizard_Error_InvalidPath => GetString("CustomActionWizard_Error_InvalidPath");

		public static string CustomActionWizard_File_Path_Prefix => GetString("CustomActionWizard_File_Path_Prefix");

		public static string CustomActionWizard_FileExists_Error => GetString("CustomActionWizard_FileExists_Error");

		public static string CustomActionWizard_Find_File => GetString("CustomActionWizard_Find_File");

		public static string CustomActionWizard_Find_File_Tooltip => GetString("CustomActionWizard_Find_File_Tooltip");

		public static string CustomActionWizard_Full_Title => GetString("CustomActionWizard_Full_Title");

		public static string CustomActionWizard_Generated_Code_Folder => GetString("CustomActionWizard_Generated_Code_Folder");

		public static string CustomActionWizard_Group_Category => GetString("CustomActionWizard_Group_Category");

		public static string CustomActionWizard_Group_Name_and_Description => GetString("CustomActionWizard_Group_Name_and_Description");

		public static string CustomActionWizard_Invalid_Action_Name => GetString("CustomActionWizard_Invalid_Action_Name");

		public static string CustomActionWizard_Label_Action_Name => GetString("CustomActionWizard_Label_Action_Name");

		public static string CustomActionWizard_Label_Description => GetString("CustomActionWizard_Label_Description");

		public static string CustomActionWizard_Log_Creating_custom_action__ => GetString("CustomActionWizard_Log_Creating_custom_action__");

		public static string CustomActionWizard_Root_Folder => GetString("CustomActionWizard_Root_Folder");

		public static string CustomActionWizard_Same_as_Category => GetString("CustomActionWizard_Same_as_Category");

		public static string CustomActionWizard_Save_Button => GetString("CustomActionWizard_Save_Button");

		public static string CustomActionWizard_Select_Category => GetString("CustomActionWizard_Select_Category");

		public static string CustomActionWizard_Title => GetString("CustomActionWizard_Title");

		public static string DebugToolbar_Button_Next => GetString("DebugToolbar_Button_Next");

		public static string DebugToolbar_Button_Next_Tooltip => GetString("DebugToolbar_Button_Next_Tooltip");

		public static string DebugToolbar_Button_Open_Log => GetString("DebugToolbar_Button_Open_Log");

		public static string DebugToolbar_Button_Prev => GetString("DebugToolbar_Button_Prev");

		public static string DebugToolbar_Button_Prev_Toolrip => GetString("DebugToolbar_Button_Prev_Toolrip");

		public static string DebugToolbar_Error_Count_Tooltip => GetString("DebugToolbar_Error_Count_Tooltip");

		public static string DebugToolbar_Label_Debug => GetString("DebugToolbar_Label_Debug");

		public static string DebugToolbar_Label_Debug_Tooltip => GetString("DebugToolbar_Label_Debug_Tooltip");

		public static string DebugToolbar_Label_Error => GetString("DebugToolbar_Label_Error");

		public static string DebugToolbar_Label_Errors => GetString("DebugToolbar_Label_Errors");

		public static string DebugToolbar_No_errors => GetString("DebugToolbar_No_errors");

		public static string Dialog_Add_FSM => GetString("Dialog_Add_FSM");

		public static string Dialog_Add_FSM_Template => GetString("Dialog_Add_FSM_Template");

		public static string Dialog_Add_FSM_Template_to_multiple_objects_ => GetString("Dialog_Add_FSM_Template_to_multiple_objects_");

		public static string Dialog_Add_FSM_to_multiple_objects_ => GetString("Dialog_Add_FSM_to_multiple_objects_");

		public static string Dialog_Apply_Are_You_Sure => GetString("Dialog_Apply_Are_You_Sure");

		public static string Dialog_Are_you_sure => GetString("Dialog_Are_you_sure");

		public static string Dialog_Cannot_Delete_Start_State => GetString("Dialog_Cannot_Delete_Start_State");

		public static string Dialog_CreateTemplate_Errors => GetString("Dialog_CreateTemplate_Errors");

		public static string Dialog_Delete_Event => GetString("Dialog_Delete_Event");

		public static string Dialog_Delete_Event_Are_you_sure => GetString("Dialog_Delete_Event_Are_you_sure");

		public static string Dialog_Delete_Event_Used_By => GetString("Dialog_Delete_Event_Used_By");

		public static string Dialog_Delete_Extra_PlayMakerGUI_GameObject => GetString("Dialog_Delete_Extra_PlayMakerGUI_GameObject");

		public static string Dialog_Delete_Multiple_States => GetString("Dialog_Delete_Multiple_States");

		public static string Dialog_Delete_Template => GetString("Dialog_Delete_Template");

		public static string Dialog_Delete_Unused_Events => GetString("Dialog_Delete_Unused_Events");

		public static string Dialog_Delete_Unused_Events_Are_you_sure => GetString("Dialog_Delete_Unused_Events_Are_you_sure");

		public static string Dialog_Delete_Unused_Global_Variables => GetString("Dialog_Delete_Unused_Global_Variables");

		public static string Dialog_Delete_Unused_Global_Variables_Are_you_sure => GetString("Dialog_Delete_Unused_Global_Variables_Are_you_sure");

		public static string Dialog_Delete_Variable => GetString("Dialog_Delete_Variable");

		public static string Dialog_Delete_Variable_Are_you_sure => GetString("Dialog_Delete_Variable_Are_you_sure");

		public static string Dialog_Edit_Variable_Type => GetString("Dialog_Edit_Variable_Type");

		public static string Dialog_Edit_Variable_Type_Are_you_sure => GetString("Dialog_Edit_Variable_Type_Are_you_sure");

		public static string Dialog_Editing_FSM_while_game_is_running => GetString("Dialog_Editing_FSM_while_game_is_running");

		public static string Dialog_Editing_Prefab_while_game_is_running => GetString("Dialog_Editing_Prefab_while_game_is_running");

		public static string Dialog_Error_Variable_with_same_name_already_exists => GetString("Dialog_Error_Variable_with_same_name_already_exists");

		public static string Dialog_Export_Globals => GetString("Dialog_Export_Globals");

		public static string Dialog_Globals_Created => GetString("Dialog_Globals_Created");

		public static string Dialog_Import_Globals => GetString("Dialog_Import_Globals");

		public static string Dialog_Import_Globals_From => GetString("Dialog_Import_Globals_From");

		public static string Dialog_ImportGlobals_Error => GetString("Dialog_ImportGlobals_Error");

		public static string Dialog_ImportGlobals_Remove_extra_PlayMakerGlobals_ => GetString("Dialog_ImportGlobals_Remove_extra_PlayMakerGlobals_");

		public static string Dialog_Loading_FSM_Prefabs => GetString("Dialog_Loading_FSM_Prefabs");

		public static string Dialog_Make_Global_Variable => GetString("Dialog_Make_Global_Variable");

		public static string Dialog_Make_Local_Variable => GetString("Dialog_Make_Local_Variable");

		public static string Dialog_No_Globals_to_import => GetString("Dialog_No_Globals_to_import");

		public static string Dialog_No_unused_events => GetString("Dialog_No_unused_events");

		public static string Dialog_No_unused_variables___ => GetString("Dialog_No_unused_variables___");

		public static string Dialog_Option_Continue => GetString("Dialog_Option_Continue");

		public static string Dialog_Option_Select_Template => GetString("Dialog_Option_Select_Template");

		public static string Dialog_Paste_FSM_to_multiple_objects => GetString("Dialog_Paste_FSM_to_multiple_objects");

		public static string Dialog_Paste_Variables => GetString("Dialog_Paste_Variables");

		public static string Dialog_Rename_Event => GetString("Dialog_Rename_Event");

		public static string Dialog_Rename_Event_Are_you_sure => GetString("Dialog_Rename_Event_Are_you_sure");

		public static string Dialog_Replace_Start_State => GetString("Dialog_Replace_Start_State");

		public static string Dialog_Replace_Start_State_Description => GetString("Dialog_Replace_Start_State_Description");

		public static string Dialog_Revert_Are_You_Sure => GetString("Dialog_Revert_Are_You_Sure");

		public static string Dialog_Save_Template => GetString("Dialog_Save_Template");

		public static string Dialog_Saved_FSM_Screenshot => GetString("Dialog_Saved_FSM_Screenshot");

		public static string Dialog_Saved_Screenshot => GetString("Dialog_Saved_Screenshot");

		public static string Dialog_SaveGlobals_Created => GetString("Dialog_SaveGlobals_Created");

		public static string Dialog_Template_Missing_Start_State => GetString("Dialog_Template_Missing_Start_State");

		public static string Dialog_Templates_can_only_be_saved_in_the_Project_s_Assets_folder => GetString("Dialog_Templates_can_only_be_saved_in_the_Project_s_Assets_folder");

		public static string Dialog_UnlockFSM_Wrong_Password => GetString("Dialog_UnlockFSM_Wrong_Password");

		public static string Dialog_Use_Saved_Template_in_this_FSM => GetString("Dialog_Use_Saved_Template_in_this_FSM");

		public static string Dialogs_BreakPrefabInstance => GetString("Dialogs_BreakPrefabInstance");

		public static string Dialogs_BreakPrefabInstance_Message => GetString("Dialogs_BreakPrefabInstance_Message");

		public static string Dialogs_BreakPrefabInstance_Title => GetString("Dialogs_BreakPrefabInstance_Title");

		public static string Dialogs_Missing_Action => GetString("Dialogs_Missing_Action");

		public static string Dialogs_PREVIEW_VERSION => GetString("Dialogs_PREVIEW_VERSION");

		public static string Dialogs_PreviewVersion_Note => GetString("Dialogs_PreviewVersion_Note");

		public static string DragAndDrop_AddAction => GetString("DragAndDrop_AddAction");

		public static string EditFsmArray_Unknown_FsmArray_Type => GetString("EditFsmArray_Unknown_FsmArray_Type");

		public static string EditPrefab_Appy_or_Revert => GetString("EditPrefab_Appy_or_Revert");

		public static string EditPrefab_Disconnect_Info => GetString("EditPrefab_Disconnect_Info");

		public static string Error_Action_is_null_ => GetString("Error_Action_is_null_");

		public static string Error_Bad_screenshot_texture => GetString("Error_Bad_screenshot_texture");

		public static string Error_Cannot_Rename_State => GetString("Error_Cannot_Rename_State");

		public static string Error_Could_not_create_directory__ => GetString("Error_Could_not_create_directory__");

		public static string Error_Could_Not_Find_Action_Field => GetString("Error_Could_Not_Find_Action_Field");

		public static string Error_Could_not_find_property_ => GetString("Error_Could_not_find_property_");

		public static string Error_Could_not_load_watermarks => GetString("Error_Could_not_load_watermarks");

		public static string Error_Could_not_save_action_category => GetString("Error_Could_not_save_action_category");

		public static string Error_Could_Not_Set_Action_Field_Value => GetString("Error_Could_Not_Set_Action_Field_Value");

		public static string Error_Duplicate_Event_Found__ => GetString("Error_Duplicate_Event_Found__");

		public static string Error_Editing_Action => GetString("Error_Editing_Action");

		public static string Error_Event_already_used => GetString("Error_Event_already_used");

		public static string Error_Event_is_not_marked_Global => GetString("Error_Event_is_not_marked_Global");

		public static string Error_Failed_to_draw_inspector => GetString("Error_Failed_to_draw_inspector");

		public static string Error_Failed_to_load_Custom_Action_Editor => GetString("Error_Failed_to_load_Custom_Action_Editor");

		public static string Error_Failed_to_load_Object_Property_Drawer => GetString("Error_Failed_to_load_Object_Property_Drawer");

		public static string Error_Failed_to_load_Property_Drawer => GetString("Error_Failed_to_load_Property_Drawer");

		public static string Error_Failed_to_load_texture__ => GetString("Error_Failed_to_load_texture__");

		public static string Error_Globals_Cannot_Be_Scene_Objects => GetString("Error_Globals_Cannot_Be_Scene_Objects");

		public static string Error_Invalid_Event_Name => GetString("Error_Invalid_Event_Name");

		public static string Error_Invalid_Name => GetString("Error_Invalid_Name");

		public static string Error_Invalid_path__ => GetString("Error_Invalid_path__");

		public static string Error_Missing_Action__Get_Property => GetString("Error_Missing_Action__Get_Property");

		public static string Error_Missing_Action__Set_Property => GetString("Error_Missing_Action__Set_Property");

		public static string Error_Missing_Animation_Component => GetString("Error_Missing_Animation_Component");

		public static string Error_Missing_PlayMaker_dll => GetString("Error_Missing_PlayMaker_dll");

		public static string Error_Missing_Script => GetString("Error_Missing_Script");

		public static string Error_Missing_Watermark_Texture => GetString("Error_Missing_Watermark_Texture");

		public static string Error_Multiple_PlayMakerGUI_components => GetString("Error_Multiple_PlayMakerGUI_components");

		public static string Error_Name_already_exists => GetString("Error_Name_already_exists");

		public static string Error_Name_already_used_in_this_FSM => GetString("Error_Name_already_used_in_this_FSM");

		public static string Error_Name_contains_illegal_character => GetString("Error_Name_contains_illegal_character");

		public static string Error_Name_is_empty => GetString("Error_Name_is_empty");

		public static string Error_Name_is_too_long => GetString("Error_Name_is_too_long");

		public static string Error_Some_actions_have_changed_since_FSMs_were_saved => GetString("Error_Some_actions_have_changed_since_FSMs_were_saved");

		public static string Error_Unknown_variable_type => GetString("Error_Unknown_variable_type");

		public static string Error_Unrecognized_variable_type__ => GetString("Error_Unrecognized_variable_type__");

		public static string Error_Variable_name_already_exists_and_is_of_different_type => GetString("Error_Variable_name_already_exists_and_is_of_different_type");

		public static string Error_Variable_Name_Taken => GetString("Error_Variable_Name_Taken");

		public static string Error_You_cannot_reference_Scene_Objects_in_Project_Assets => GetString("Error_You_cannot_reference_Scene_Objects_in_Project_Assets");

		public static string ErrorSelector_Filter_Selected_FSM => GetString("ErrorSelector_Filter_Selected_FSM");

		public static string ErrorSelector_Filter_Selected_FSM_Only => GetString("ErrorSelector_Filter_Selected_FSM_Only");

		public static string ErrorSelector_Refresh => GetString("ErrorSelector_Refresh");

		public static string ErrorSelector_Runtime_Errors => GetString("ErrorSelector_Runtime_Errors");

		public static string ErrorSelector_Setup_Errors => GetString("ErrorSelector_Setup_Errors");

		public static string ErrorSelector_Title => GetString("ErrorSelector_Title");

		public static string ErrorSelector_Total_Errors => GetString("ErrorSelector_Total_Errors");

		public static string Event => GetString("Event");

		public static string Event_Tooltip_Warning => GetString("Event_Tooltip_Warning");

		public static string EventMenu_Custom_Events => GetString("EventMenu_Custom_Events");

		public static string EventMenu_Global_Events => GetString("EventMenu_Global_Events");

		public static string EventsWindow_Disabled_When_Playing => GetString("EventsWindow_Disabled_When_Playing");

		public static string EventsWindow_Enable_When_Playing => GetString("EventsWindow_Enable_When_Playing");

		public static string EventsWindow_Title => GetString("EventsWindow_Title");

		public static string File_Failed_To_Create_Directory => GetString("File_Failed_To_Create_Directory");

		public static string File_Invalid_Path => GetString("File_Invalid_Path");

		public static string FilterMenu_All_FSMs => GetString("FilterMenu_All_FSMs");

		public static string FilterMenu_FSMs_in_Scene => GetString("FilterMenu_FSMs_in_Scene");

		public static string FilterMenu_FSMs_With_Errors => GetString("FilterMenu_FSMs_With_Errors");

		public static string FilterMenu_On_Selected_Objects => GetString("FilterMenu_On_Selected_Objects");

		public static string FilterMenu_Recently_Selected => GetString("FilterMenu_Recently_Selected");

		public static string Fixed_Graph_View_Bounds => GetString("Fixed_Graph_View_Bounds");

		public static string Found_Prefab_with_FSM => GetString("Found_Prefab_with_FSM");

		public static string FSM => GetString("FSM");

		public static string FsmBuilder_Postfix_Copy => GetString("FsmBuilder_Postfix_Copy");

		public static string FsmEditorHint_General_Settings => GetString("FsmEditorHint_General_Settings");

		public static string FsmEditorSettings_Add_Prefab_Labels => GetString("FsmEditorSettings_Add_Prefab_Labels");

		public static string FsmEditorSettings_Add_Prefab_Labels_Tooltip => GetString("FsmEditorSettings_Add_Prefab_Labels_Tooltip");

		public static string FsmEditorSettings_Animate_UI => GetString("FsmEditorSettings_Animate_UI");

		public static string FsmEditorSettings_Animate_UI_Tooltip => GetString("FsmEditorSettings_Animate_UI_Tooltip");

		public static string FsmEditorSettings_Auto_Add_PlayMakerGUI_to_Scene => GetString("FsmEditorSettings_Auto_Add_PlayMakerGUI_to_Scene");

		public static string FsmEditorSettings_Auto_Add_PlayMakerGUI_to_Scene_Tooltip => GetString("FsmEditorSettings_Auto_Add_PlayMakerGUI_to_Scene_Tooltip");

		public static string FsmEditorSettings_Auto_Frame_Selected_State => GetString("FsmEditorSettings_Auto_Frame_Selected_State");

		public static string FsmEditorSettings_Auto_Frame_Selected_State_Tooltip => GetString("FsmEditorSettings_Auto_Frame_Selected_State_Tooltip");

		public static string FsmEditorSettings_Auto_Load_Prefabs_in_Scene => GetString("FsmEditorSettings_Auto_Load_Prefabs_in_Scene");

		public static string FsmEditorSettings_Auto_Load_Prefabs_in_Scene_Tooltip => GetString("FsmEditorSettings_Auto_Load_Prefabs_in_Scene_Tooltip");

		public static string FsmEditorSettings_Auto_Summarize_Folded_Actions => GetString("FsmEditorSettings_Auto_Summarize_Folded_Actions");

		public static string FsmEditorSettings_Auto_Summarize_Tooltip => GetString("FsmEditorSettings_Auto_Summarize_Tooltip");

		public static string FsmEditorSettings_Category_Components_and_Gizmos => GetString("FsmEditorSettings_Category_Components_and_Gizmos");

		public static string FsmEditorSettings_Category_Editing => GetString("FsmEditorSettings_Category_Editing");

		public static string FsmEditorSettings_Category_Graph_Styles => GetString("FsmEditorSettings_Category_Graph_Styles");

		public static string FsmEditorSettings_Category_Labels => GetString("FsmEditorSettings_Category_Labels");

		public static string FsmEditorSettings_Category_Prefabs => GetString("FsmEditorSettings_Category_Prefabs");

		public static string FsmEditorSettings_Category_Selection => GetString("FsmEditorSettings_Category_Selection");

		public static string FsmEditorSettings_Category_When_Game_Is_Playing => GetString("FsmEditorSettings_Category_When_Game_Is_Playing");

		public static string FsmEditorSettings_Cetegory_Paths => GetString("FsmEditorSettings_Cetegory_Paths");

		public static string FsmEditorSettings_Check_for_Duplicate_Transition_Events => GetString("FsmEditorSettings_Check_for_Duplicate_Transition_Events");

		public static string FsmEditorSettings_Check_for_Duplicate_Transition_Events_Tooltip => GetString("FsmEditorSettings_Check_for_Duplicate_Transition_Events_Tooltip");

		public static string FsmEditorSettings_Check_for_Events_Not_Used_by_Target_FSM => GetString("FsmEditorSettings_Check_for_Events_Not_Used_by_Target_FSM");

		public static string FsmEditorSettings_Check_for_Events_Not_Used_by_Target_FSM_Tooltip => GetString("FsmEditorSettings_Check_for_Events_Not_Used_by_Target_FSM_Tooltip");

		public static string FsmEditorSettings_Check_for_Missing_Actions => GetString("FsmEditorSettings_Check_for_Missing_Actions");

		public static string FsmEditorSettings_Check_for_Missing_Actions_Tooltip => GetString("FsmEditorSettings_Check_for_Missing_Actions_Tooltip");

		public static string FsmEditorSettings_Check_for_Network_Setup_Errors => GetString("FsmEditorSettings_Check_for_Network_Setup_Errors");

		public static string FsmEditorSettings_Check_for_Network_Setup_Errors_Tooltip => GetString("FsmEditorSettings_Check_for_Network_Setup_Errors_Tooltip");

		public static string FsmEditorSettings_Check_for_Obsolete_Actions => GetString("FsmEditorSettings_Check_for_Obsolete_Actions");

		public static string FsmEditorSettings_Check_for_Obsolete_Actions_Tooltip => GetString("FsmEditorSettings_Check_for_Obsolete_Actions_Tooltip");

		public static string FsmEditorSettings_Check_for_Prefab_Restrictions => GetString("FsmEditorSettings_Check_for_Prefab_Restrictions");

		public static string FsmEditorSettings_Check_for_Prefab_Restrictions_Tooltip => GetString("FsmEditorSettings_Check_for_Prefab_Restrictions_Tooltip");

		public static string FsmEditorSettings_Check_for_Required_Action_Fields => GetString("FsmEditorSettings_Check_for_Required_Action_Fields");

		public static string FsmEditorSettings_Check_for_Required_Action_Fields_Tooltip => GetString("FsmEditorSettings_Check_for_Required_Action_Fields_Tooltip");

		public static string FsmEditorSettings_Check_for_Required_Components => GetString("FsmEditorSettings_Check_for_Required_Components");

		public static string FsmEditorSettings_Check_for_Required_Components_Tooltip => GetString("FsmEditorSettings_Check_for_Required_Components_Tooltip");

		public static string FsmEditorSettings_Check_for_Setup_Errors_With_Collision_Events => GetString("FsmEditorSettings_Check_for_Setup_Errors_With_Collision_Events");

		public static string FsmEditorSettings_Check_for_Setup_Errors_With_Collision_Events_Tooltip => GetString("FsmEditorSettings_Check_for_Setup_Errors_With_Collision_Events_Tooltip");

		public static string FsmEditorSettings_Check_for_Setup_Errors_With_Mouse_Events => GetString("FsmEditorSettings_Check_for_Setup_Errors_With_Mouse_Events");

		public static string FsmEditorSettings_Check_for_Setup_Errors_With_Mouse_Events_Tooltip => GetString("FsmEditorSettings_Check_for_Setup_Errors_With_Mouse_Events_Tooltip");

		public static string FsmEditorSettings_Check_for_Transitions_Missing_Events => GetString("FsmEditorSettings_Check_for_Transitions_Missing_Events");

		public static string FsmEditorSettings_Check_for_Transitions_Missing_Events_Tooltip => GetString("FsmEditorSettings_Check_for_Transitions_Missing_Events_Tooltip");

		public static string FsmEditorSettings_Check_for_Transitions_Missing_Targets => GetString("FsmEditorSettings_Check_for_Transitions_Missing_Targets");

		public static string FsmEditorSettings_Check_for_Transitions_Missing_Targets_Tooltip => GetString("FsmEditorSettings_Check_for_Transitions_Missing_Targets_Tooltip");

		public static string FsmEditorSettings_Color_Links_With_State_Color => GetString("FsmEditorSettings_Color_Links_With_State_Color");

		public static string FsmEditorSettings_Color_Links_With_State_Color_Tooltip => GetString("FsmEditorSettings_Color_Links_With_State_Color_Tooltip");

		public static string FsmEditorSettings_Color_Scheme => GetString("FsmEditorSettings_Color_Scheme");

		public static string FsmEditorSettings_Color_Scheme_Tooltip => GetString("FsmEditorSettings_Color_Scheme_Tooltip");

		public static string FsmEditorSettings_Creating_PlayMakerPrefs_Asset => GetString("FsmEditorSettings_Creating_PlayMakerPrefs_Asset");

		public static string FsmEditorSettings_Custom_Colors => GetString("FsmEditorSettings_Custom_Colors");

		public static string FsmEditorSettings_Custom_Colors_Name_Hint => GetString("FsmEditorSettings_Custom_Colors_Name_Hint");

		public static string FsmEditorSettings_Debug_Look_At_Color => GetString("FsmEditorSettings_Debug_Look_At_Color");

		public static string FsmEditorSettings_Debug_Raypick_Color => GetString("FsmEditorSettings_Debug_Raypick_Color");

		public static string FsmEditorSettings_Default_Colors => GetString("FsmEditorSettings_Default_Colors");

		public static string FsmEditorSettings_Default_Screenshots_Path => GetString("FsmEditorSettings_Default_Screenshots_Path");

		public static string FsmEditorSettings_Default_State_Name => GetString("FsmEditorSettings_Default_State_Name");

		public static string FsmEditorSettings_Dim_Finished_Actions => GetString("FsmEditorSettings_Dim_Finished_Actions");

		public static string FsmEditorSettings_Dim_Finished_Actions_Tooltip => GetString("FsmEditorSettings_Dim_Finished_Actions_Tooltip");

		public static string FsmEditorSettings_Disable_Error_Checker_When_Game_Is_Playing => GetString("FsmEditorSettings_Disable_Error_Checker_When_Game_Is_Playing");

		public static string FsmEditorSettings_Disable_Error_Checker_When_Game_Is_Playing_Tooltip => GetString("FsmEditorSettings_Disable_Error_Checker_When_Game_Is_Playing_Tooltip");

		public static string FsmEditorSettings_Disable_PlayMaker_Editor_When_Game_Is_Playing => GetString("FsmEditorSettings_Disable_PlayMaker_Editor_When_Game_Is_Playing");

		public static string FsmEditorSettings_Disable_PlayMaker_Editor_When_Game_Is_Playing_Tooltip => GetString("FsmEditorSettings_Disable_PlayMaker_Editor_When_Game_Is_Playing_Tooltip");

		public static string FsmEditorSettings_Disable_the_Inspector_Panel_When_Game_Is_Playing => GetString("FsmEditorSettings_Disable_the_Inspector_Panel_When_Game_Is_Playing");

		public static string FsmEditorSettings_Disable_the_Inspector_Panel_When_Game_Is_Playing_Tooltip => GetString("FsmEditorSettings_Disable_the_Inspector_Panel_When_Game_Is_Playing_Tooltip");

		public static string FsmEditorSettings_Disable_Tool_Windows_When_Game_Is_Playing => GetString("FsmEditorSettings_Disable_Tool_Windows_When_Game_Is_Playing");

		public static string FsmEditorSettings_Disable_Tool_Windows_When_Game_Is_Playing_Tooltip => GetString("FsmEditorSettings_Disable_Tool_Windows_When_Game_Is_Playing_Tooltip");

		public static string FsmEditorSettings_Disable_Undo_Redo => GetString("FsmEditorSettings_Disable_Undo_Redo");

		public static string FsmEditorSettings_Disable_Undo_Redo_Tooltip => GetString("FsmEditorSettings_Disable_Undo_Redo_Tooltip");

		public static string FsmEditorSettings_Disconnect_All_Modified_Prefab_Instances_in_Scene => GetString("FsmEditorSettings_Disconnect_All_Modified_Prefab_Instances_in_Scene");

		public static string FsmEditorSettings_Disconnect_All_Modified_Prefab_Instances_in_Scene_Tooltip => GetString("FsmEditorSettings_Disconnect_All_Modified_Prefab_Instances_in_Scene_Tooltip");

		public static string FsmEditorSettings_Disconnect_Modified_Prefab_Instance_Tooltip => GetString("FsmEditorSettings_Disconnect_Modified_Prefab_Instance_Tooltip");

		public static string FsmEditorSettings_Disconnect_Modified_Prefab_Instances => GetString("FsmEditorSettings_Disconnect_Modified_Prefab_Instances");

		public static string FsmEditorSettings_DoDebuggingSettings_Infinite_Loop_Threshold_Tooltip => GetString("FsmEditorSettings_DoDebuggingSettings_Infinite_Loop_Threshold_Tooltip");

		public static string FsmEditorSettings_DoDebuggingSettings_Show_State_Labels_Tooltip => GetString("FsmEditorSettings_DoDebuggingSettings_Show_State_Labels_Tooltip");

		public static string FsmEditorSettings_DoGraphViewSettings_Tooltip => GetString("FsmEditorSettings_DoGraphViewSettings_Tooltip");

		public static string FsmEditorSettings_DoGraphViewSettings_Zoom_Speed_Tooltip => GetString("FsmEditorSettings_DoGraphViewSettings_Zoom_Speed_Tooltip");

		public static string FsmEditorSettings_Draw_Frame_Around_FSM => GetString("FsmEditorSettings_Draw_Frame_Around_FSM");

		public static string FsmEditorSettings_Draw_Links_Behind_States => GetString("FsmEditorSettings_Draw_Links_Behind_States");

		public static string FsmEditorSettings_Draw_Playmaker_Gizmos_in_Hierarchy => GetString("FsmEditorSettings_Draw_Playmaker_Gizmos_in_Hierarchy");

		public static string FsmEditorSettings_Draw_Playmaker_Gizmos_in_Hierarchy_Tooltip => GetString("FsmEditorSettings_Draw_Playmaker_Gizmos_in_Hierarchy_Tooltip");

		public static string FsmEditorSettings_Draw_Playmaker_Gizmos_in_Scene_View => GetString("FsmEditorSettings_Draw_Playmaker_Gizmos_in_Scene_View");

		public static string FsmEditorSettings_Draw_Playmaker_Gizmos_in_Scene_View_Tooltip => GetString("FsmEditorSettings_Draw_Playmaker_Gizmos_in_Scene_View_Tooltip");

		public static string FsmEditorSettings_Edge_Scroll_Speed => GetString("FsmEditorSettings_Edge_Scroll_Speed");

		public static string FsmEditorSettings_Edge_Scroll_Speed_Tooltip => GetString("FsmEditorSettings_Edge_Scroll_Speed_Tooltip");

		public static string FsmEditorSettings_Enable_DebugFlow => GetString("FsmEditorSettings_Enable_DebugFlow");

		public static string FsmEditorSettings_Enable_DebugFlow_Tooltip => GetString("FsmEditorSettings_Enable_DebugFlow_Tooltip");

		public static string FsmEditorSettings_Enable_DebugFlowInFSM => GetString("FsmEditorSettings_Enable_DebugFlowInFSM");

		public static string FsmEditorSettings_Enable_Logging => GetString("FsmEditorSettings_Enable_Logging");

		public static string FsmEditorSettings_Enable_Logging_Tooltip => GetString("FsmEditorSettings_Enable_Logging_Tooltip");

		public static string FsmEditorSettings_Enable_Real_Time_Error_Checker => GetString("FsmEditorSettings_Enable_Real_Time_Error_Checker");

		public static string FsmEditorSettings_Enable_Real_Time_Error_Checker_Tooltip => GetString("FsmEditorSettings_Enable_Real_Time_Error_Checker_Tooltip");

		public static string FsmEditorSettings_Enable_Transition_Effects => GetString("FsmEditorSettings_Enable_Transition_Effects");

		public static string FsmEditorSettings_Enable_Transition_Effects_Tooltip => GetString("FsmEditorSettings_Enable_Transition_Effects_Tooltip");

		public static string FsmEditorSettings_Enable_Watermarks => GetString("FsmEditorSettings_Enable_Watermarks");

		public static string FsmEditorSettings_Enable_Watermarks_Tooltip => GetString("FsmEditorSettings_Enable_Watermarks_Tooltip");

		public static string FsmEditorSettings_Experimental => GetString("FsmEditorSettings_Experimental");

		public static string FsmEditorSettings_Fade_Links_Not_Connected_to_Selected_States => GetString("FsmEditorSettings_Fade_Links_Not_Connected_to_Selected_States");

		public static string FsmEditorSettings_Forward_Playmaker_Log_to_Unity_Log => GetString("FsmEditorSettings_Forward_Playmaker_Log_to_Unity_Log");

		public static string FsmEditorSettings_Forward_Playmaker_Log_to_Unity_Log_Tooltip => GetString("FsmEditorSettings_Forward_Playmaker_Log_to_Unity_Log_Tooltip");

		public static string FsmEditorSettings_FSM_Screenshots_Directory => GetString("FsmEditorSettings_FSM_Screenshots_Directory");

		public static string FsmEditorSettings_FSM_Screenshots_Directory_Tooltip => GetString("FsmEditorSettings_FSM_Screenshots_Directory_Tooltip");

		public static string FsmEditorSettings_Infinite_Loop_Threshold => GetString("FsmEditorSettings_Infinite_Loop_Threshold");

		public static string FsmEditorSettings_Inspector_Panel_Width => GetString("FsmEditorSettings_Inspector_Panel_Width");

		public static string FsmEditorSettings_Inspector_Wide_Mode => GetString("FsmEditorSettings_Inspector_Wide_Mode");

		public static string FsmEditorSettings_Inspector_Wide_Mode_Tooltip => GetString("FsmEditorSettings_Inspector_Wide_Mode_Tooltip");

		public static string FsmEditorSettings_Jump_to_Breakpoint_Error => GetString("FsmEditorSettings_Jump_to_Breakpoint_Error");

		public static string FsmEditorSettings_Jump_to_Breakpoint_Error_Tooltip => GetString("FsmEditorSettings_Jump_to_Breakpoint_Error_Tooltip");

		public static string FsmEditorSettings_Link_Style => GetString("FsmEditorSettings_Link_Style");

		public static string FsmEditorSettings_Link_Style_Tooltip => GetString("FsmEditorSettings_Link_Style_Tooltip");

		public static string FsmEditorSettings_Load_All_PlayMakerFSM_Prefabs_When_Refactoring => GetString("FsmEditorSettings_Load_All_PlayMakerFSM_Prefabs_When_Refactoring");

		public static string FsmEditorSettings_Load_All_PlayMakerFSM_Prefabs_When_Refactoring_Tooltip => GetString("FsmEditorSettings_Load_All_PlayMakerFSM_Prefabs_When_Refactoring_Tooltip");

		public static string FsmEditorSettings_Max_State_Width => GetString("FsmEditorSettings_Max_State_Width");

		public static string FsmEditorSettings_Max_State_Width_Tooltip => GetString("FsmEditorSettings_Max_State_Width_Tooltip");

		public static string FsmEditorSettings_Maximize_File_Compatibility => GetString("FsmEditorSettings_Maximize_File_Compatibility");

		public static string FsmEditorSettings_Maximize_File_Compatibility_Tooltip => GetString("FsmEditorSettings_Maximize_File_Compatibility_Tooltip");

		public static string FsmEditorSettings_Minimap => GetString("FsmEditorSettings_Minimap");

		public static string FsmEditorSettings_Minimap_Size => GetString("FsmEditorSettings_Minimap_Size");

		public static string FsmEditorSettings_Minimap_Size_Tooltip => GetString("FsmEditorSettings_Minimap_Size_Tooltip");

		public static string FsmEditorSettings_Mouse_Wheel_Scrolls_Graph_View => GetString("FsmEditorSettings_Mouse_Wheel_Scrolls_Graph_View");

		public static string FsmEditorSettings_New_State_Name => GetString("FsmEditorSettings_New_State_Name");

		public static string FsmEditorSettings_New_State_Name_Tooltip => GetString("FsmEditorSettings_New_State_Name_Tooltip");

		public static string FsmEditorSettings_Ping_Open_Editor_Windows => GetString("FsmEditorSettings_Ping_Open_Editor_Windows");

		public static string FsmEditorSettings_Ping_Open_Editor_Windows_Tooltip => GetString("FsmEditorSettings_Ping_Open_Editor_Windows_Tooltip");

		public static string FsmEditorSettings_Preferences_Reset => GetString("FsmEditorSettings_Preferences_Reset");

		public static string FsmEditorSettings_Reset_Default_Colors => GetString("FsmEditorSettings_Reset_Default_Colors");

		public static string FsmEditorSettings_Restore_Default_Settings => GetString("FsmEditorSettings_Restore_Default_Settings");

		public static string FsmEditorSettings_Scrolling => GetString("FsmEditorSettings_Scrolling");

		public static string FsmEditorSettings_Select_Game_Objects_With_FSMs_in_Game_View => GetString("FsmEditorSettings_Select_Game_Objects_With_FSMs_in_Game_View");

		public static string FsmEditorSettings_Select_Game_Objects_With_FSMs_in_Game_View_Tooltip => GetString("FsmEditorSettings_Select_Game_Objects_With_FSMs_in_Game_View_Tooltip");

		public static string FsmEditorSettings_Select_GameObject_When_FSM_Selected => GetString("FsmEditorSettings_Select_GameObject_When_FSM_Selected");

		public static string FsmEditorSettings_Select_GameObject_When_FSM_Selected_Tooltip => GetString("FsmEditorSettings_Select_GameObject_When_FSM_Selected_Tooltip");

		public static string FsmEditorSettings_Select_State_On_Activated => GetString("FsmEditorSettings_Select_State_On_Activated");

		public static string FsmEditorSettings_Select_State_On_Activated_Tooltip => GetString("FsmEditorSettings_Select_State_On_Activated_Tooltip");

		public static string FsmEditorSettings_Selected_language_not_yet_supported_in_menus => GetString("FsmEditorSettings_Selected_language_not_yet_supported_in_menus");

		public static string FsmEditorSettings_Show_Comments_in_Graph_View => GetString("FsmEditorSettings_Show_Comments_in_Graph_View");

		public static string FsmEditorSettings_Show_Comments_in_Graph_View_Tooltip => GetString("FsmEditorSettings_Show_Comments_in_Graph_View_Tooltip");

		public static string FsmEditorSettings_Show_Editing_While_Running_Warning => GetString("FsmEditorSettings_Show_Editing_While_Running_Warning");

		public static string FsmEditorSettings_Show_Editing_While_Running_Warning_Tooltip => GetString("FsmEditorSettings_Show_Editing_While_Running_Warning_Tooltip");

		public static string FsmEditorSettings_Show_Experimental_Settings_in_FSM_Inspector => GetString("FsmEditorSettings_Show_Experimental_Settings_in_FSM_Inspector");

		public static string FsmEditorSettings_Show_FSM_Description_in_Graph_View => GetString("FsmEditorSettings_Show_FSM_Description_in_Graph_View");

		public static string FsmEditorSettings_Show_FSM_Password_Controls => GetString("FsmEditorSettings_Show_FSM_Password_Controls");

		public static string FsmEditorSettings_Show_FSM_Password_Controls_Tooltip => GetString("FsmEditorSettings_Show_FSM_Password_Controls_Tooltip");

		public static string FsmEditorSettings_Show_Minimap => GetString("FsmEditorSettings_Show_Minimap");

		public static string FsmEditorSettings_Show_Scrollbars_All_The_Time => GetString("FsmEditorSettings_Show_Scrollbars_All_The_Time");

		public static string FsmEditorSettings_Show_Scrollbars_All_The_Time_Tooltip => GetString("FsmEditorSettings_Show_Scrollbars_All_The_Time_Tooltip");

		public static string FsmEditorSettings_Show_Selected_FSM_Label => GetString("FsmEditorSettings_Show_Selected_FSM_Label");

		public static string FsmEditorSettings_Show_Selected_GameObject_Label => GetString("FsmEditorSettings_Show_Selected_GameObject_Label");

		public static string FsmEditorSettings_Show_Send_Events_Icons => GetString("FsmEditorSettings_Show_Send_Events_Icons");

		public static string FsmEditorSettings_Show_Send_Events_Icons_Tooltip => GetString("FsmEditorSettings_Show_Send_Events_Icons_Tooltip");

		public static string FsmEditorSettings_Show_State_Labels_in_Game_View => GetString("FsmEditorSettings_Show_State_Labels_in_Game_View");

		public static string FsmEditorSettings_Snap_Grid_Size => GetString("FsmEditorSettings_Snap_Grid_Size");

		public static string FsmEditorSettings_Snap_Grid_Size_Tooltip => GetString("FsmEditorSettings_Snap_Grid_Size_Tooltip");

		public static string FsmEditorSettings_Snap_To_Grid => GetString("FsmEditorSettings_Snap_To_Grid");

		public static string FsmEditorSettings_Translators => GetString("FsmEditorSettings_Translators");

		public static string FsmEditorSettings_Zoom_Range => GetString("FsmEditorSettings_Zoom_Range");

		public static string FsmEditorSettings_Zoom_Speed => GetString("FsmEditorSettings_Zoom_Speed");

		public static string FsmEditorSettings_Zooming => GetString("FsmEditorSettings_Zooming");

		public static string FsmErrorChecker_CollisionEventsNeedCollider => GetString("FsmErrorChecker_CollisionEventsNeedCollider");

		public static string FsmErrorChecker_CollisionEventsNeedCollider2D => GetString("FsmErrorChecker_CollisionEventsNeedCollider2D");

		public static string FsmErrorChecker_ControllerCollisionEventsNeedController => GetString("FsmErrorChecker_ControllerCollisionEventsNeedController");

		public static string FsmErrorChecker_DuplicateTransitionEventError => GetString("FsmErrorChecker_DuplicateTransitionEventError");

		public static string FsmErrorChecker_InvalidEventError => GetString("FsmErrorChecker_InvalidEventError");

		public static string FsmErrorChecker_MissingActionError => GetString("FsmErrorChecker_MissingActionError");

		public static string FsmErrorChecker_MouseEventsNeedCollider => GetString("FsmErrorChecker_MouseEventsNeedCollider");

		public static string FsmErrorChecker_PrefabReferencingSceneObjectError => GetString("FsmErrorChecker_PrefabReferencingSceneObjectError");

		public static string FsmErrorChecker_RequiredFieldError => GetString("FsmErrorChecker_RequiredFieldError");

		public static string FsmErrorChecker_RequiresComponentError => GetString("FsmErrorChecker_RequiresComponentError");

		public static string FsmErrorChecker_StateHasMissingActionError => GetString("FsmErrorChecker_StateHasMissingActionError");

		public static string FsmErrorChecker_TargetFsmMissingEventError => GetString("FsmErrorChecker_TargetFsmMissingEventError");

		public static string FsmErrorChecker_TransitionMissingEventError => GetString("FsmErrorChecker_TransitionMissingEventError");

		public static string FsmErrorChecker_TransitionMissingTargetError => GetString("FsmErrorChecker_TransitionMissingTargetError");

		public static string FsmGraphView_Click_to_Edit_Template => GetString("FsmGraphView_Click_to_Edit_Template");

		public static string FsmLog_Clear => GetString("FsmLog_Clear");

		public static string FsmLog_Label_Sent_By => GetString("FsmLog_Label_Sent_By");

		public static string FsmLog_Label_Target => GetString("FsmLog_Label_Target");

		public static string FsmLogger_Title => GetString("FsmLogger_Title");

		public static string FsmSelector_Label_Url_to_docs => GetString("FsmSelector_Label_Url_to_docs");

		public static string FsmSelector_no_active_state => GetString("FsmSelector_no_active_state");

		public static string FsmSelector_Title => GetString("FsmSelector_Title");

		public static string FsmSelector_Tootlip_State => GetString("FsmSelector_Tootlip_State");

		public static string FsmTemplateEditor_Open_In_Editor => GetString("FsmTemplateEditor_Open_In_Editor");

		public static string FsmTimeline_Title => GetString("FsmTimeline_Title");

		public static string GlobalsWindow_Title => GetString("GlobalsWindow_Title");

		public static string GlobalVariablesWindow_Note_Asset_Location => GetString("GlobalVariablesWindow_Note_Asset_Location");

		public static string GlobalVariablesWindow_Refresh => GetString("GlobalVariablesWindow_Refresh");

		public static string GlobalVariablesWindow_Refresh_Tooltip => GetString("GlobalVariablesWindow_Refresh_Tooltip");

		public static string GlobalVariablesWindow_Refresh_Used_Count_In_This_Scene => GetString("GlobalVariablesWindow_Refresh_Used_Count_In_This_Scene");

		public static string Help_Experimental_Warning => GetString("Help_Experimental_Warning");

		public static string Hint_Action_Browser_Workflow => GetString("Hint_Action_Browser_Workflow");

		public static string Hint_Action_Shortcuts => GetString("Hint_Action_Shortcuts");

		public static string Hint_Action_Shortcuts_OSX => GetString("Hint_Action_Shortcuts_OSX");

		public static string Hint_Broadcast_Event => GetString("Hint_Broadcast_Event");

		public static string Hint_Context_Tools => GetString("Hint_Context_Tools");

		public static string Hint_DebugFlow => GetString("Hint_DebugFlow");

		public static string Hint_DebugFlow_Disabled => GetString("Hint_DebugFlow_Disabled");

		public static string Hint_Debugger_Settings => GetString("Hint_Debugger_Settings");

		public static string Hint_Enable_inspector_when_playing => GetString("Hint_Enable_inspector_when_playing");

		public static string Hint_Error_Checker_Settings => GetString("Hint_Error_Checker_Settings");

		public static string Hint_EventManager => GetString("Hint_EventManager");

		public static string Hint_EventManager_Expose_Events => GetString("Hint_EventManager_Expose_Events");

		public static string Hint_Events_Window => GetString("Hint_Events_Window");

		public static string Hint_Export_Globals_Notes => GetString("Hint_Export_Globals_Notes");

		public static string Hint_Exporting_Templates => GetString("Hint_Exporting_Templates");

		public static string Hint_Expose_Events_and_Variables => GetString("Hint_Expose_Events_and_Variables");

		public static string Hint_FsmLog => GetString("Hint_FsmLog");

		public static string Hint_FsmSelector => GetString("Hint_FsmSelector");

		public static string Hint_Global_Variables => GetString("Hint_Global_Variables");

		public static string Hint_Globals_Refresh => GetString("Hint_Globals_Refresh");

		public static string Hint_GlobalsInspector_Shows_DEFAULT_Values => GetString("Hint_GlobalsInspector_Shows_DEFAULT_Values");

		public static string Hint_Graph_View_Settings => GetString("Hint_Graph_View_Settings");

		public static string Hint_GraphView_Getting_Started => GetString("Hint_GraphView_Getting_Started");

		public static string Hint_GraphView_Shortcut_Description => GetString("Hint_GraphView_Shortcut_Description");

		public static string Hint_GraphView_Shortcuts => GetString("Hint_GraphView_Shortcuts");

		public static string Hint_GraphView_Shortcuts_OSX => GetString("Hint_GraphView_Shortcuts_OSX");

		public static string Hint_Inspector_disabled_when_playing => GetString("Hint_Inspector_disabled_when_playing");

		public static string Hint_Inspector_Usage => GetString("Hint_Inspector_Usage");

		public static string Hint_Network_Sync_Variables => GetString("Hint_Network_Sync_Variables");

		public static string Hint_Paste_Template => GetString("Hint_Paste_Template");

		public static string Hint_PlayMakerGUI_Notes => GetString("Hint_PlayMakerGUI_Notes");

		public static string Hint_Required_Fields => GetString("Hint_Required_Fields");

		public static string Hint_Right_Click_to_Add_FSM => GetString("Hint_Right_Click_to_Add_FSM");

		public static string Hint_Right_Click_to_Add_FSM_to_ => GetString("Hint_Right_Click_to_Add_FSM_to_");

		public static string Hint_Right_Click_to_Add_FSM_to_Selected_Objects_ => GetString("Hint_Right_Click_to_Add_FSM_to_Selected_Objects_");

		public static string Hint_Select_a_Game_Object___ => GetString("Hint_Select_a_Game_Object___");

		public static string Hint_Select_a_GameObject => GetString("Hint_Select_a_GameObject");

		public static string Hint_Select_FSM => GetString("Hint_Select_FSM");

		public static string Hint_Select_Game_Object => GetString("Hint_Select_Game_Object");

		public static string Hint_Send_Event_to_FSM_on_GameObject => GetString("Hint_Send_Event_to_FSM_on_GameObject");

		public static string Hint_Send_Event_to_FsmComponent => GetString("Hint_Send_Event_to_FsmComponent");

		public static string Hint_Send_Event_to_GameObject => GetString("Hint_Send_Event_to_GameObject");

		public static string Hint_Send_Event_To_Host => GetString("Hint_Send_Event_To_Host");

		public static string Hint_Send_Event_To_SubFSMs => GetString("Hint_Send_Event_To_SubFSMs");

		public static string Hint_Sequence_States => GetString("Hint_Sequence_States");

		public static string Hint_State_Inspector => GetString("Hint_State_Inspector");

		public static string Hint_State_Inspector_Workflow => GetString("Hint_State_Inspector_Workflow");

		public static string Hint_State_Selector => GetString("Hint_State_Selector");

		public static string Hint_System_Events_cannot_be_renamed => GetString("Hint_System_Events_cannot_be_renamed");

		public static string Hint_Template_Selector => GetString("Hint_Template_Selector");

		public static string Hint_Use_Action_Browser_To_Add_Actions => GetString("Hint_Use_Action_Browser_To_Add_Actions");

		public static string Hint_Use_Event_Browser_to_rename_globally => GetString("Hint_Use_Event_Browser_to_rename_globally");

		public static string Hint_Variable_Panel => GetString("Hint_Variable_Panel");

		public static string Hint_Variable_Usage => GetString("Hint_Variable_Usage");

		public static string Hint_Watermarks => GetString("Hint_Watermarks");

		public static string InspectorPanel_FSM_Uses_Template => GetString("InspectorPanel_FSM_Uses_Template");

		public static string iTween_Path_Editing_Label_Begin => GetString("iTween_Path_Editing_Label_Begin");

		public static string iTween_Path_Editing_Label_End => GetString("iTween_Path_Editing_Label_End");

		public static string Label => GetString("Label");

		public static string Label_Action_Browser => GetString("Label_Action_Browser");

		public static string Label_Add => GetString("Label_Add");

		public static string Label_Add_Event => GetString("Label_Add_Event");

		public static string Label_Added_Missing_Event => GetString("Label_Added_Missing_Event");

		public static string Label_Apply => GetString("Label_Apply");

		public static string Label_Blue => GetString("Label_Blue");

		public static string Label_Bool => GetString("Label_Bool");

		public static string Label_Browse => GetString("Label_Browse");

		public static string Label_Camera_Distance => GetString("Label_Camera_Distance");

		public static string Label_Category___ => GetString("Label_Category___");

		public static string Label_Check_Edit_Global_Variable => GetString("Label_Check_Edit_Global_Variable");

		public static string Label_Click_to_Make_Global => GetString("Label_Click_to_Make_Global");

		public static string Label_Collapse_this_inspector_for_better_editor_performance__ => GetString("Label_Collapse_this_inspector_for_better_editor_performance__");

		public static string Label_Color => GetString("Label_Color");

		public static string Label_Confirm_Editing_of_Prefab_Instance => GetString("Label_Confirm_Editing_of_Prefab_Instance");

		public static string Label_Confirm_Editing_Prefab_Instances => GetString("Label_Confirm_Editing_Prefab_Instances");

		public static string Label_Control_Mouse_Cursor => GetString("Label_Control_Mouse_Cursor");

		public static string Label_Controls => GetString("Label_Controls");

		public static string Label_Could_Not_Find_Field => GetString("Label_Could_Not_Find_Field");

		public static string Label_Create_Event => GetString("Label_Create_Event");

		public static string Label_Create_Variable => GetString("Label_Create_Variable");

		public static string Label_Cyan => GetString("Label_Cyan");

		public static string Label_Data_Version => GetString("Label_Data_Version");

		public static string Label_Debug => GetString("Label_Debug");

		public static string Label_Debug_Tooltip => GetString("Label_Debug_Tooltip");

		public static string Label_Debugging => GetString("Label_Debugging");

		public static string Label_Default => GetString("Label_Default");

		public static string Label_Description => GetString("Label_Description");

		public static string Label_Description___ => GetString("Label_Description___");

		public static string Label_DISABLED => GetString("Label_DISABLED");

		public static string Label_Disconnected_FSM_Instance => GetString("Label_Disconnected_FSM_Instance");

		public static string Label_Draw_Active_State_Labels => GetString("Label_Draw_Active_State_Labels");

		public static string Label_Edit => GetString("Label_Edit");

		public static string Label_Edit_Instance => GetString("Label_Edit_Instance");

		public static string Label_Edit_Prefab => GetString("Label_Edit_Prefab");

		public static string Label_Edit_Template_Category => GetString("Label_Edit_Template_Category");

		public static string Label_Edit_Variable => GetString("Label_Edit_Variable");

		public static string Label_Editing_of_Prefab_Instance_is_disabled => GetString("Label_Editing_of_Prefab_Instance_is_disabled");

		public static string Label_Editing_Prefab_Instance => GetString("Label_Editing_Prefab_Instance");

		public static string Label_Editor_disabled_when_playing => GetString("Label_Editor_disabled_when_playing");

		public static string Label_Enable_Breakpoints => GetString("Label_Enable_Breakpoints");

		public static string Label_Enable_Editor_When_Playing => GetString("Label_Enable_Editor_When_Playing");

		public static string Label_Enable_GUILayout => GetString("Label_Enable_GUILayout");

		public static string Label_Enable_State_Labels_in_Builds => GetString("Label_Enable_State_Labels_in_Builds");

		public static string Label_Enable_Tool_Windows_When_Playing => GetString("Label_Enable_Tool_Windows_When_Playing");

		public static string Label_Enabled => GetString("Label_Enabled");

		public static string Label_Enum => GetString("Label_Enum");

		public static string Label_Enum_Type => GetString("Label_Enum_Type");

		public static string Label_Enum_Value => GetString("Label_Enum_Value");

		public static string Label_Event => GetString("Label_Event");

		public static string Label_Event_Name => GetString("Label_Event_Name");

		public static string Label_Events => GetString("Label_Events");

		public static string Label_Events_Count => GetString("Label_Events_Count");

		public static string Label_Experimental => GetString("Label_Experimental");

		public static string Label_Favorites => GetString("Label_Favorites");

		public static string Label_Filter_State_Labels_With_Distance => GetString("Label_Filter_State_Labels_With_Distance");

		public static string Label_Find_Template_Usages_Tooltip => GetString("Label_Find_Template_Usages_Tooltip");

		public static string Label_FINISHED => GetString("Label_FINISHED");

		public static string Label_Fix_Missing_Network_Component => GetString("Label_Fix_Missing_Network_Component");

		public static string Label_Fix_Network_Observe_This_FSM => GetString("Label_Fix_Network_Observe_This_FSM");

		public static string Label_Float => GetString("Label_Float");

		public static string Label_Fsm_Info_Tooltip => GetString("Label_Fsm_Info_Tooltip");

		public static string Label_FSM_Uses_Template => GetString("Label_FSM_Uses_Template");

		public static string Label_GameObject => GetString("Label_GameObject");

		public static string Label_General => GetString("Label_General");

		public static string Label_Global => GetString("Label_Global");

		public static string Label_Global_Event => GetString("Label_Global_Event");

		public static string Label_Global_Events => GetString("Label_Global_Events");

		public static string Label_Global_postfix => GetString("Label_Global_postfix");

		public static string Label_Global_Variables => GetString("Label_Global_Variables");

		public static string Label_Globals => GetString("Label_Globals");

		public static string Label_Green => GetString("Label_Green");

		public static string Label_GUIText_State_Labels => GetString("Label_GUIText_State_Labels");

		public static string Label_GUITexture_State_Labels => GetString("Label_GUITexture_State_Labels");

		public static string Label_Help_Url => GetString("Label_Help_Url");

		public static string Label_Hide_Unused => GetString("Label_Hide_Unused");

		public static string Label_Importing_ => GetString("Label_Importing_");

		public static string Label_Importing_Globals_ => GetString("Label_Importing_Globals_");

		public static string Label_Info => GetString("Label_Info");

		public static string Label_Input => GetString("Label_Input");

		public static string Label_Inputs => GetString("Label_Inputs");

		public static string Label_Inspector => GetString("Label_Inspector");

		public static string Label_Inspector_Colors => GetString("Label_Inspector_Colors");

		public static string Label_Int => GetString("Label_Int");

		public static string Label_KeepDelayedEvents => GetString("Label_KeepDelayedEvents");

		public static string Label_Language => GetString("Label_Language");

		public static string Label_Load_All_Templates => GetString("Label_Load_All_Templates");

		public static string Label_Load_All_Templates_on_Startup => GetString("Label_Load_All_Templates_on_Startup");

		public static string Label_Load_All_Templates_on_Startup_Tooltip => GetString("Label_Load_All_Templates_on_Startup_Tooltip");

		public static string Label_Loading_Watermark_Textures___ => GetString("Label_Loading_Watermark_Textures___");

		public static string Label_Lock => GetString("Label_Lock");

		public static string Label_Logging_is_disabled_in_Preferences => GetString("Label_Logging_is_disabled_in_Preferences");

		public static string Label_Manual_Update => GetString("Label_Manual_Update");

		public static string Label_Material => GetString("Label_Material");

		public static string Label_Max_Loop_Override => GetString("Label_Max_Loop_Override");

		public static string Label_Minimap_Short => GetString("Label_Minimap_Short");

		public static string Label_Misc => GetString("Label_Misc");

		public static string Label_Missing_Dll_resource__ => GetString("Label_Missing_Dll_resource__");

		public static string Label_Model_Prefab => GetString("Label_Model_Prefab");

		public static string Label_Model_Prefab_Instance => GetString("Label_Model_Prefab_Instance");

		public static string Label_Model_Prefab_Instance_disconnected => GetString("Label_Model_Prefab_Instance_disconnected");

		public static string Label_Modified_postfix => GetString("Label_Modified_postfix");

		public static string Label_Name => GetString("Label_Name");

		public static string Label_Network_Sync => GetString("Label_Network_Sync");

		public static string Label_New_Template => GetString("Label_New_Template");

		public static string Label_New_Variable => GetString("Label_New_Variable");

		public static string Label_No_Animations_On_Object => GetString("Label_No_Animations_On_Object");

		public static string Label_No_Description => GetString("Label_No_Description");

		public static string Label_No_search_results_for__ => GetString("Label_No_search_results_for__");

		public static string Label_No_unused_variables => GetString("Label_No_unused_variables");

		public static string Label_None => GetString("Label_None");

		public static string Label_None_Action => GetString("Label_None_Action");

		public static string Label_None_In_Table => GetString("Label_None_In_Table");

		public static string Label_Note_disable_in_preferences => GetString("Label_Note_disable_in_preferences");

		public static string Label_NOTES => GetString("Label_NOTES");

		public static string Label_Object => GetString("Label_Object");

		public static string Label_Object_Type => GetString("Label_Object_Type");

		public static string Label_OK => GetString("Label_OK");

		public static string Label_Orange => GetString("Label_Orange");

		public static string Label_Output => GetString("Label_Output");

		public static string Label_Outputs => GetString("Label_Outputs");

		public static string Label_Password => GetString("Label_Password");

		public static string Label_PlayMaker_Supported_Languages => GetString("Label_PlayMaker_Supported_Languages");

		public static string Label_Postfix_FSM => GetString("Label_Postfix_FSM");

		public static string Label_Postfix_FSMs_Plural => GetString("Label_Postfix_FSMs_Plural");

		public static string Label_Prefab => GetString("Label_Prefab");

		public static string Label_Prefab_Instance => GetString("Label_Prefab_Instance");

		public static string Label_Prefab_Instance_disconnected => GetString("Label_Prefab_Instance_disconnected");

		public static string Label_Prefab_Instance_Modified => GetString("Label_Prefab_Instance_Modified");

		public static string Label_Prefab_postfix => GetString("Label_Prefab_postfix");

		public static string Label_Preview_GUI_Actions_While_Editing => GetString("Label_Preview_GUI_Actions_While_Editing");

		public static string Label_PREVIEW_VERSION => GetString("Label_PREVIEW_VERSION");

		public static string Label_Property => GetString("Label_Property");

		public static string Label_Property_Tooltip => GetString("Label_Property_Tooltip");

		public static string Label_Purple => GetString("Label_Purple");

		public static string Label_Quaternion => GetString("Label_Quaternion");

		public static string Label_Rect => GetString("Label_Rect");

		public static string Label_Red => GetString("Label_Red");

		public static string Label_Refresh => GetString("Label_Refresh");

		public static string Label_Refresh_Action_Usage_Tooltip => GetString("Label_Refresh_Action_Usage_Tooltip");

		public static string Label_Refresh_Template => GetString("Label_Refresh_Template");

		public static string Label_Rename_Variable => GetString("Label_Rename_Variable");

		public static string Label_Rename_Variable_Category => GetString("Label_Rename_Variable_Category");

		public static string Label_Reset_On_Disable => GetString("Label_Reset_On_Disable");

		public static string Label_Reset_Variables => GetString("Label_Reset_Variables");

		public static string Label_Reset_Variables_Tooltip => GetString("Label_Reset_Variables_Tooltip");

		public static string Label_Revert => GetString("Label_Revert");

		public static string Label_Scene_GUI_Colors => GetString("Label_Scene_GUI_Colors");

		public static string Label_Select => GetString("Label_Select");

		public static string Label_Select_A_Watermark => GetString("Label_Select_A_Watermark");

		public static string Label_Select_GameObject => GetString("Label_Select_GameObject");

		public static string Label_Selected_Template => GetString("Label_Selected_Template");

		public static string Label_Set_Value => GetString("Label_Set_Value");

		public static string Label_Set_Variable_Category => GetString("Label_Set_Variable_Category");

		public static string Label_Show_State_Label => GetString("Label_Show_State_Label");

		public static string Label_Show_State_Labels => GetString("Label_Show_State_Labels");

		public static string Label_Size => GetString("Label_Size");

		public static string Label_Sorting_Layers => GetString("Label_Sorting_Layers");

		public static string Label_State => GetString("Label_State");

		public static string Label_State_Label_Scale => GetString("Label_State_Label_Scale");

		public static string Label_States_Count => GetString("Label_States_Count");

		public static string Label_String => GetString("Label_String");

		public static string Label_System_Event => GetString("Label_System_Event");

		public static string Label_System_Event_Tooltip => GetString("Label_System_Event_Tooltip");

		public static string Label_Templates => GetString("Label_Templates");

		public static string Label_Templates_Used => GetString("Label_Templates_Used");

		public static string Label_Texture => GetString("Label_Texture");

		public static string Label_Theme => GetString("Label_Theme");

		public static string Label_This_FSM_is_Locked => GetString("Label_This_FSM_is_Locked");

		public static string Label_Timeline => GetString("Label_Timeline");

		public static string Label_Tool_Windows_disabled_when_playing => GetString("Label_Tool_Windows_disabled_when_playing");

		public static string Label_Tooltip => GetString("Label_Tooltip");

		public static string Label_Tween_From_Color => GetString("Label_Tween_From_Color");

		public static string Label_Tween_From_Color_Tooltip => GetString("Label_Tween_From_Color_Tooltip");

		public static string Label_Tween_To_Color => GetString("Label_Tween_To_Color");

		public static string Label_Tween_To_Color_Tooltip => GetString("Label_Tween_To_Color_Tooltip");

		public static string Label_Type => GetString("Label_Type");

		public static string Label_Unlock => GetString("Label_Unlock");

		public static string Label_Updating_Usages => GetString("Label_Updating_Usages");

		public static string Label_Use_Template => GetString("Label_Use_Template");

		public static string Label_Used => GetString("Label_Used");

		public static string Label_Used_By => GetString("Label_Used_By");

		public static string Label_Value => GetString("Label_Value");

		public static string Label_Variable => GetString("Label_Variable");

		public static string Label_Variable_Input_Tooltip => GetString("Label_Variable_Input_Tooltip");

		public static string Label_Variable_Output_Tooltip => GetString("Label_Variable_Output_Tooltip");

		public static string Label_Variable_Type => GetString("Label_Variable_Type");

		public static string Label_Variable_Type_Tooltip => GetString("Label_Variable_Type_Tooltip");

		public static string Label_Variables => GetString("Label_Variables");

		public static string Label_Variables_and_Events_with_Inspector_checked_ => GetString("Label_Variables_and_Events_with_Inspector_checked_");

		public static string Label_Variables_Count => GetString("Label_Variables_Count");

		public static string Label_Vector2 => GetString("Label_Vector2");

		public static string Label_Vector3 => GetString("Label_Vector3");

		public static string Label_Watermarks_Are_Disabled => GetString("Label_Watermarks_Are_Disabled");

		public static string Label_Yellow => GetString("Label_Yellow");

		public static string Label_You_cannot_undo_this_action => GetString("Label_You_cannot_undo_this_action");

		public static string Labels_Use_Import_Globals_ => GetString("Labels_Use_Import_Globals_");

		public static string Lable_States => GetString("Lable_States");

		public static string LOG_Auto_Added_Playmaker_GUI => GetString("LOG_Auto_Added_Playmaker_GUI");

		public static string Log_Loading_all_FSMs => GetString("Log_Loading_all_FSMs");

		public static string Log_No_Transition_To_State => GetString("Log_No_Transition_To_State");

		public static string Log_Saving_FSM_Screenshot__ => GetString("Log_Saving_FSM_Screenshot__");

		public static string MainMenu_PlayMaker_Editor => GetString("MainMenu_PlayMaker_Editor");

		public static string MainToolbar_Recent => GetString("MainToolbar_Recent");

		public static string Menu_Action_Browser => GetString("Menu_Action_Browser");

		public static string Menu_Add_After_Selected_Action => GetString("Menu_Add_After_Selected_Action");

		public static string Menu_Add_Before_Selected_Action => GetString("Menu_Add_Before_Selected_Action");

		public static string Menu_Add_Event_to_FSM => GetString("Menu_Add_Event_to_FSM");

		public static string Menu_Add_FSM => GetString("Menu_Add_FSM");

		public static string Menu_Add_FSM_to__ => GetString("Menu_Add_FSM_to__");

		public static string Menu_Add_Template => GetString("Menu_Add_Template");

		public static string Menu_Add_to_End_of_Action_List => GetString("Menu_Add_to_End_of_Action_List");

		public static string Menu_Add_To_Favorites => GetString("Menu_Add_To_Favorites");

		public static string Menu_Add_to_Top_of_Action_List => GetString("Menu_Add_to_Top_of_Action_List");

		public static string Menu_Auto_Name => GetString("Menu_Auto_Name");

		public static string Menu_Auto_Refresh_Action_Usage => GetString("Menu_Auto_Refresh_Action_Usage");

		public static string Menu_Auto_Refresh_Globals => GetString("Menu_Auto_Refresh_Globals");

		public static string Menu_Buy_Playmaker => GetString("Menu_Buy_Playmaker");

		public static string Menu_Cancel => GetString("Menu_Cancel");

		public static string Menu_Check_for_Duplicate_Transition_Events => GetString("Menu_Check_for_Duplicate_Transition_Events");

		public static string Menu_Check_for_Events_Not_Used_by_Target_FSM => GetString("Menu_Check_for_Events_Not_Used_by_Target_FSM");

		public static string Menu_Check_for_Missing_Actions => GetString("Menu_Check_for_Missing_Actions");

		public static string Menu_Check_for_Obsolete_Actions => GetString("Menu_Check_for_Obsolete_Actions");

		public static string Menu_Check_for_Prefab_Restrictions => GetString("Menu_Check_for_Prefab_Restrictions");

		public static string Menu_Check_for_Required_Action_Fields => GetString("Menu_Check_for_Required_Action_Fields");

		public static string Menu_Check_for_Required_Components => GetString("Menu_Check_for_Required_Components");

		public static string Menu_Check_for_Setup_Errors_With_Collision_Events => GetString("Menu_Check_for_Setup_Errors_With_Collision_Events");

		public static string Menu_Check_for_Setup_Errors_With_Mouse_Events => GetString("Menu_Check_for_Setup_Errors_With_Mouse_Events");

		public static string Menu_Check_for_Transitions_Missing_Events => GetString("Menu_Check_for_Transitions_Missing_Events");

		public static string Menu_Check_for_Transitions_Missing_Targets => GetString("Menu_Check_for_Transitions_Missing_Targets");

		public static string Menu_Clear_Breakpoints => GetString("Menu_Clear_Breakpoints");

		public static string Menu_Clear_List => GetString("Menu_Clear_List");

		public static string Menu_Clear_Transition_Event => GetString("Menu_Clear_Transition_Event");

		public static string Menu_Clear_Transition_Target => GetString("Menu_Clear_Transition_Target");

		public static string Menu_Close_Window_After_Adding_Action => GetString("Menu_Close_Window_After_Adding_Action");

		public static string Menu_Copy_Selected_Actions => GetString("Menu_Copy_Selected_Actions");

		public static string Menu_Copy_Value => GetString("Menu_Copy_Value");

		public static string Menu_Copy_Variables => GetString("Menu_Copy_Variables");

		public static string Menu_Create_Object => GetString("Menu_Create_Object");

		public static string Menu_Debug_Variable_Values => GetString("Menu_Debug_Variable_Values");

		public static string Menu_Debug_Variables => GetString("Menu_Debug_Variables");

		public static string Menu_Delete_All_Actions => GetString("Menu_Delete_All_Actions");

		public static string Menu_Delete_Category => GetString("Menu_Delete_Category");

		public static string Menu_Delete_Transition => GetString("Menu_Delete_Transition");

		public static string Menu_Delete_Unused_Variables => GetString("Menu_Delete_Unused_Variables");

		public static string Menu_Dim_Unused_Parameters => GetString("Menu_Dim_Unused_Parameters");

		public static string Menu_Disable_Error_Checker_When_Game_Is_Playing => GetString("Menu_Disable_Error_Checker_When_Game_Is_Playing");

		public static string Menu_Disable_Window_When_Playing => GetString("Menu_Disable_Window_When_Playing");

		public static string Menu_Disabled_Add_FSM_to_selected_object => GetString("Menu_Disabled_Add_FSM_to_selected_object");

		public static string Menu_Edit_Name => GetString("Menu_Edit_Name");

		public static string Menu_Edit_Script => GetString("Menu_Edit_Script");

		public static string Menu_Edit_Tool_Window => GetString("Menu_Edit_Tool_Window");

		public static string Menu_Enable_Breakpoints => GetString("Menu_Enable_Breakpoints");

		public static string Menu_Enable_Logging => GetString("Menu_Enable_Logging");

		public static string Menu_Enable_Real_Time_Error_Checker => GetString("Menu_Enable_Real_Time_Error_Checker");

		public static string Menu_Event_Browser => GetString("Menu_Event_Browser");

		public static string Menu_Find_Action => GetString("Menu_Find_Action");

		public static string Menu_Find_Action_In_Browser => GetString("Menu_Find_Action_In_Browser");

		public static string Menu_Find_in_Template_Browser => GetString("Menu_Find_in_Template_Browser");

		public static string Menu_Find_Script => GetString("Menu_Find_Script");

		public static string Menu_FSM_Browser => GetString("Menu_FSM_Browser");

		public static string Menu_FSM_Editor_Log => GetString("Menu_FSM_Editor_Log");

		public static string Menu_FsmLog_Show_Sent_By => GetString("Menu_FsmLog_Show_Sent_By");

		public static string Menu_FsmLog_Show_State_Exit => GetString("Menu_FsmLog_Show_State_Exit");

		public static string Menu_FsmLog_Show_TimeCode => GetString("Menu_FsmLog_Show_TimeCode");

		public static string Menu_GameObject_Actions => GetString("Menu_GameObject_Actions");

		public static string Menu_Global_Variables => GetString("Menu_Global_Variables");

		public static string Menu_GlobalsRoot => GetString("Menu_GlobalsRoot");

		public static string Menu_GraphView_Add_FSM_Component => GetString("Menu_GraphView_Add_FSM_Component");

		public static string Menu_GraphView_Add_FSM_Component_Add_Template => GetString("Menu_GraphView_Add_FSM_Component_Add_Template");

		public static string Menu_GraphView_Add_FSM_Component_New_FSM => GetString("Menu_GraphView_Add_FSM_Component_New_FSM");

		public static string Menu_GraphView_Add_FSM_Component_Paste_FSM => GetString("Menu_GraphView_Add_FSM_Component_Paste_FSM");

		public static string Menu_GraphView_Add_FSM_Component_Use_Template => GetString("Menu_GraphView_Add_FSM_Component_Use_Template");

		public static string Menu_GraphView_Add_Global_Transition => GetString("Menu_GraphView_Add_Global_Transition");

		public static string Menu_GraphView_Add_State => GetString("Menu_GraphView_Add_State");

		public static string Menu_GraphView_Add_To_Selected => GetString("Menu_GraphView_Add_To_Selected");

		public static string Menu_GraphView_Add_Transition => GetString("Menu_GraphView_Add_Transition");

		public static string Menu_GraphView_Copy_FSM => GetString("Menu_GraphView_Copy_FSM");

		public static string Menu_GraphView_Copy_States => GetString("Menu_GraphView_Copy_States");

		public static string Menu_GraphView_CustomEvents => GetString("Menu_GraphView_CustomEvents");

		public static string Menu_GraphView_Delete_States => GetString("Menu_GraphView_Delete_States");

		public static string Menu_GraphView_Delete_Template => GetString("Menu_GraphView_Delete_Template");

		public static string Menu_GraphView_GlobalEvents => GetString("Menu_GraphView_GlobalEvents");

		public static string Menu_GraphView_Link_Color => GetString("Menu_GraphView_Link_Color");

		public static string Menu_GraphView_Link_Direction_Auto => GetString("Menu_GraphView_Link_Direction_Auto");

		public static string Menu_GraphView_Link_Direction_Left => GetString("Menu_GraphView_Link_Direction_Left");

		public static string Menu_GraphView_Link_Direction_Right => GetString("Menu_GraphView_Link_Direction_Right");

		public static string Menu_GraphView_Link_Style_Bezier => GetString("Menu_GraphView_Link_Style_Bezier");

		public static string Menu_GraphView_Link_Style_Circuit => GetString("Menu_GraphView_Link_Style_Circuit");

		public static string Menu_GraphView_Link_Style_Default => GetString("Menu_GraphView_Link_Style_Default");

		public static string Menu_GraphView_Link_Style_Direct => GetString("Menu_GraphView_Link_Style_Direct");

		public static string Menu_GraphView_Paste_States => GetString("Menu_GraphView_Paste_States");

		public static string Menu_GraphView_Paste_Template_None => GetString("Menu_GraphView_Paste_Template_None");

		public static string Menu_GraphView_Remove_FSM_Component => GetString("Menu_GraphView_Remove_FSM_Component");

		public static string Menu_GraphView_Save_Screenshot => GetString("Menu_GraphView_Save_Screenshot");

		public static string Menu_GraphView_Save_Template => GetString("Menu_GraphView_Save_Template");

		public static string Menu_GraphView_Sent_By => GetString("Menu_GraphView_Sent_By");

		public static string Menu_GraphView_Set_Color => GetString("Menu_GraphView_Set_Color");

		public static string Menu_GraphView_Set_Start_State => GetString("Menu_GraphView_Set_Start_State");

		public static string Menu_GraphView_Set_Watermark => GetString("Menu_GraphView_Set_Watermark");

		public static string Menu_GraphView_Toggle_Breakpoint => GetString("Menu_GraphView_Toggle_Breakpoint");

		public static string Menu_GraphView_Transition_Target => GetString("Menu_GraphView_Transition_Target");

		public static string Menu_Hide_Obsolete_Actions => GetString("Menu_Hide_Obsolete_Actions");

		public static string Menu_Hide_Prefabs_When_Playing => GetString("Menu_Hide_Prefabs_When_Playing");

		public static string Menu_Hide_Unused_Events => GetString("Menu_Hide_Unused_Events");

		public static string Menu_Inherited_Submenu => GetString("Menu_Inherited_Submenu");

		public static string Menu_Log_Window => GetString("Menu_Log_Window");

		public static string Menu_Make_Animation_State => GetString("Menu_Make_Animation_State");

		public static string Menu_Make_Animation_States => GetString("Menu_Make_Animation_States");

		public static string Menu_Make_Instance => GetString("Menu_Make_Instance");

		public static string Menu_Make_Local_Variable => GetString("Menu_Make_Local_Variable");

		public static string Menu_Move_Action_To_Bottom => GetString("Menu_Move_Action_To_Bottom");

		public static string Menu_Move_Action_To_Top => GetString("Menu_Move_Action_To_Top");

		public static string Menu_Move_To_Global_Variables => GetString("Menu_Move_To_Global_Variables");

		public static string Menu_Move_Transition_Down => GetString("Menu_Move_Transition_Down");

		public static string Menu_Move_Transition_Up => GetString("Menu_Move_Transition_Up");

		public static string Menu_New_Event => GetString("Menu_New_Event");

		public static string Menu_NewEvent => GetString("Menu_NewEvent");

		public static string Menu_NewGlobalEvent => GetString("Menu_NewGlobalEvent");

		public static string Menu_NewGlobalVariable => GetString("Menu_NewGlobalVariable");

		public static string Menu_NewVariable => GetString("Menu_NewVariable");

		public static string Menu_No_Animator_Parameters => GetString("Menu_No_Animator_Parameters");

		public static string Menu_No_Context_Actions_Found => GetString("Menu_No_Context_Actions_Found");

		public static string Menu_No_Drag_and_Drop_Actions_Found_For_This_Asset_Type => GetString("Menu_No_Drag_and_Drop_Actions_Found_For_This_Asset_Type");

		public static string Menu_No_FSMs_Use_This_Event => GetString("Menu_No_FSMs_Use_This_Event");

		public static string Menu_No_FSMs_use_this_variable => GetString("Menu_No_FSMs_use_this_variable");

		public static string Menu_None => GetString("Menu_None");

		public static string Menu_None_Event => GetString("Menu_None_Event");

		public static string Menu_None_FSM => GetString("Menu_None_FSM");

		public static string Menu_None_State => GetString("Menu_None_State");

		public static string Menu_Online_Help => GetString("Menu_Online_Help");

		public static string Menu_Open_Log_Window => GetString("Menu_Open_Log_Window");

		public static string Menu_Paste_Actions => GetString("Menu_Paste_Actions");

		public static string Menu_Paste_Actions_After => GetString("Menu_Paste_Actions_After");

		public static string Menu_Paste_Actions_Before => GetString("Menu_Paste_Actions_Before");

		public static string Menu_Paste_Actions_Replace => GetString("Menu_Paste_Actions_Replace");

		public static string Menu_Paste_FSM => GetString("Menu_Paste_FSM");

		public static string Menu_Paste_Template => GetString("Menu_Paste_Template");

		public static string Menu_Paste_Value => GetString("Menu_Paste_Value");

		public static string Menu_Paste_Variable_Values => GetString("Menu_Paste_Variable_Values");

		public static string Menu_Paste_Variables => GetString("Menu_Paste_Variables");

		public static string Menu_Play_Animation => GetString("Menu_Play_Animation");

		public static string Menu_Play_Sound => GetString("Menu_Play_Sound");

		public static string Menu_Prefab_Actions => GetString("Menu_Prefab_Actions");

		public static string Menu_Preview_Version => GetString("Menu_Preview_Version");

		public static string Menu_Received_By => GetString("Menu_Received_By");

		public static string Menu_Recent_Category_Size => GetString("Menu_Recent_Category_Size");

		public static string Menu_Reconnect_to_Prefab => GetString("Menu_Reconnect_to_Prefab");

		public static string Menu_Remove_Action => GetString("Menu_Remove_Action");

		public static string Menu_Remove_From_Favorrites => GetString("Menu_Remove_From_Favorrites");

		public static string Menu_Remove_Unused_Events => GetString("Menu_Remove_Unused_Events");

		public static string Menu_Rename_Category => GetString("Menu_Rename_Category");

		public static string Menu_Reset => GetString("Menu_Reset");

		public static string Menu_Revert_To_Prefab => GetString("Menu_Revert_To_Prefab");

		public static string Menu_Select_a_State_to_add_Actions => GetString("Menu_Select_a_State_to_add_Actions");

		public static string Menu_Select_All_Actions => GetString("Menu_Select_All_Actions");

		public static string Menu_Select_GameObject => GetString("Menu_Select_GameObject");

		public static string Menu_Select_Globals_Asset => GetString("Menu_Select_Globals_Asset");

		public static string Menu_Select_Next_FSM => GetString("Menu_Select_Next_FSM");

		public static string Menu_Select_Prefab => GetString("Menu_Select_Prefab");

		public static string Menu_Select_Prefab_Parent => GetString("Menu_Select_Prefab_Parent");

		public static string Menu_Select_Previous_FSM => GetString("Menu_Select_Previous_FSM");

		public static string Menu_Select_Script => GetString("Menu_Select_Script");

		public static string Menu_Select_Template => GetString("Menu_Select_Template");

		public static string Menu_Sent_By => GetString("Menu_Sent_By");

		public static string Menu_Set_State_Color => GetString("Menu_Set_State_Color");

		public static string Menu_Show_Action_Parameters => GetString("Menu_Show_Action_Parameters");

		public static string Menu_Show_Disabled_FSMs => GetString("Menu_Show_Disabled_FSMs");

		public static string Menu_Show_FSMs_in_Prefabs => GetString("Menu_Show_FSMs_in_Prefabs");

		public static string Menu_Show_Full_FSM_Path => GetString("Menu_Show_Full_FSM_Path");

		public static string Menu_Show_Preview => GetString("Menu_Show_Preview");

		public static string Menu_Show_State_Description => GetString("Menu_Show_State_Description");

		public static string Menu_Show_State_Labels_in_Game_View => GetString("Menu_Show_State_Labels_in_Game_View");

		public static string Menu_Show_State_Loop_Counts => GetString("Menu_Show_State_Loop_Counts");

		public static string Menu_Show_Used_Actions_Only => GetString("Menu_Show_Used_Actions_Only");

		public static string Menu_State_Browser => GetString("Menu_State_Browser");

		public static string Menu_Step_Single_Frame => GetString("Menu_Step_Single_Frame");

		public static string Menu_Step_To_Next_State_Change_in_any_FSM => GetString("Menu_Step_To_Next_State_Change_in_any_FSM");

		public static string Menu_Step_To_Next_State_Change_in_this_FSM => GetString("Menu_Step_To_Next_State_Change_in_this_FSM");

		public static string Menu_Template_Not_Used => GetString("Menu_Template_Not_Used");

		public static string Menu_Template_not_used_in_FSM => GetString("Menu_Template_not_used_in_FSM");

		public static string Menu_Templates_Browser => GetString("Menu_Templates_Browser");

		public static string Menu_Tools_Custom_Action_Wizard => GetString("Menu_Tools_Custom_Action_Wizard");

		public static string Menu_Tools_Select_Filtered_Actions_in_Project_View => GetString("Menu_Tools_Select_Filtered_Actions_in_Project_View");

		public static string Menu_Tools_Select_Used_Actions_in_Project_View => GetString("Menu_Tools_Select_Used_Actions_in_Project_View");

		public static string Menu_Transition_Event => GetString("Menu_Transition_Event");

		public static string Menu_Type_Actions => GetString("Menu_Type_Actions");

		public static string Menu_Unused_Event => GetString("Menu_Unused_Event");

		public static string Menu_Unused_Variable => GetString("Menu_Unused_Variable");

		public static string Menu_Use_Template => GetString("Menu_Use_Template");

		public static string Menu_With_Global_Transition => GetString("Menu_With_Global_Transition");

		public static string Menu_With_Global_Transitions => GetString("Menu_With_Global_Transitions");

		public static string Menus_TemplateUsageInFsmMenu_Find_in_Template_Browser => GetString("Menus_TemplateUsageInFsmMenu_Find_in_Template_Browser");

		public static string No => GetString("No");

		public static string OK => GetString("OK");

		public static string Option_Use_Variable => GetString("Option_Use_Variable");

		public static string PasteVariables_Warning_Some_variables_already_exist__overwrite_values => GetString("PasteVariables_Warning_Some_variables_already_exist__overwrite_values");

		public static string Path_PlayMakerGlobals_Asset => GetString("Path_PlayMakerGlobals_Asset");

		public static string Path_Resources_Folder => GetString("Path_Resources_Folder");

		public static string PlayMaker_installation_has_moved => GetString("PlayMaker_installation_has_moved");

		public static string ProductCopyright => GetString("ProductCopyright");

		public static string ProductName => GetString("ProductName");

		public static string SettingsButton_Tooltip => GetString("SettingsButton_Tooltip");

		public static string StateSelector_Title => GetString("StateSelector_Title");

		public static string SubMenu_More_ => GetString("SubMenu_More_");

		public static string Tab => GetString("Tab");

		public static string Tab2 => GetString("Tab2");

		public static string Tab3 => GetString("Tab3");

		public static string TemplateSelector_Title => GetString("TemplateSelector_Title");

		public static string Themes_Default => GetString("Themes_Default");

		public static string Themes_Flat => GetString("Themes_Flat");

		public static string Title_NewEvent => GetString("Title_NewEvent");

		public static string Title_NewGlobalVariable => GetString("Title_NewGlobalVariable");

		public static string Title_NewVariable => GetString("Title_NewVariable");

		public static string Title_Screenshots => GetString("Title_Screenshots");

		public static string Toggle => GetString("Toggle");

		public static string Tooltip_Action => GetString("Tooltip_Action");

		public static string Tooltip_Action_Browser => GetString("Tooltip_Action_Browser");

		public static string Tooltip_Add_Global_Variable => GetString("Tooltip_Add_Global_Variable");

		public static string Tooltip_Application_Focus => GetString("Tooltip_Application_Focus");

		public static string Tooltip_Application_Pause => GetString("Tooltip_Application_Pause");

		public static string Tooltip_Application_Quit => GetString("Tooltip_Application_Quit");

		public static string Tooltip_Browse_Animations_on_GameObject => GetString("Tooltip_Browse_Animations_on_GameObject");

		public static string Tooltip_Browse_Animator_Parameters => GetString("Tooltip_Browse_Animator_Parameters");

		public static string Tooltip_Browse_FSMs_on_GameObject => GetString("Tooltip_Browse_FSMs_on_GameObject");

		public static string Tooltip_Browse_Templates => GetString("Tooltip_Browse_Templates");

		public static string Tooltip_Browse_variables_in_FSM => GetString("Tooltip_Browse_variables_in_FSM");

		public static string Tooltip_Camera_Distance => GetString("Tooltip_Camera_Distance");

		public static string Tooltip_Choose_Watermark => GetString("Tooltip_Choose_Watermark");

		public static string Tooltip_Collision_Enter => GetString("Tooltip_Collision_Enter");

		public static string Tooltip_Collision_Enter_2D => GetString("Tooltip_Collision_Enter_2D");

		public static string Tooltip_Collision_Exit => GetString("Tooltip_Collision_Exit");

		public static string Tooltip_Collision_Exit_2D => GetString("Tooltip_Collision_Exit_2D");

		public static string Tooltip_Collision_Stay => GetString("Tooltip_Collision_Stay");

		public static string Tooltip_Collision_Stay_2D => GetString("Tooltip_Collision_Stay_2D");

		public static string Tooltip_Control_Mouse_Cursor => GetString("Tooltip_Control_Mouse_Cursor");

		public static string Tooltip_Controller_Collider_Hit => GetString("Tooltip_Controller_Collider_Hit");

		public static string Tooltip_Controls => GetString("Tooltip_Controls");

		public static string Tooltip_Disable_editing_of_prefab_intances => GetString("Tooltip_Disable_editing_of_prefab_intances");

		public static string Tooltip_Doc_Button => GetString("Tooltip_Doc_Button");

		public static string Tooltip_Documentation_Url => GetString("Tooltip_Documentation_Url");

		public static string Tooltip_Draw_Active_State_Labels => GetString("Tooltip_Draw_Active_State_Labels");

		public static string Tooltip_Edit_in_the_PlayMaker_Editor => GetString("Tooltip_Edit_in_the_PlayMaker_Editor");

		public static string Tooltip_Edit_Variable => GetString("Tooltip_Edit_Variable");

		public static string Tooltip_Edit_Variable_Type => GetString("Tooltip_Edit_Variable_Type");

		public static string Tooltip_Editor_Windows => GetString("Tooltip_Editor_Windows");

		public static string Tooltip_Enable_Breakpoints => GetString("Tooltip_Enable_Breakpoints");

		public static string Tooltip_Enable_GUILayout => GetString("Tooltip_Enable_GUILayout");

		public static string Tooltip_Event_Browser_Button_in_Events_Tab => GetString("Tooltip_Event_Browser_Button_in_Events_Tab");

		public static string Tooltip_Event_GUI => GetString("Tooltip_Event_GUI");

		public static string Tooltip_EventManager_Add_Event => GetString("Tooltip_EventManager_Add_Event");

		public static string Tooltip_EventManager_Edit_Event => GetString("Tooltip_EventManager_Edit_Event");

		public static string Tooltip_EventManager_Inspector_Checkbox => GetString("Tooltip_EventManager_Inspector_Checkbox");

		public static string Tooltip_Events_Used => GetString("Tooltip_Events_Used");

		public static string Tooltip_Events_Used_By_States => GetString("Tooltip_Events_Used_By_States");

		public static string Tooltip_Favorites => GetString("Tooltip_Favorites");

		public static string Tooltip_Filter_State_Labels_With_Distance => GetString("Tooltip_Filter_State_Labels_With_Distance");

		public static string Tooltip_Fsm_Docs => GetString("Tooltip_Fsm_Docs");

		public static string Tooltip_Global_Event_Flag => GetString("Tooltip_Global_Event_Flag");

		public static string Tooltip_Global_Variables => GetString("Tooltip_Global_Variables");

		public static string Tooltip_Global_Variables_Header => GetString("Tooltip_Global_Variables_Header");

		public static string Tooltip_Global_Variables_Type => GetString("Tooltip_Global_Variables_Type");

		public static string Tooltip_Global_Variables_Used_Count => GetString("Tooltip_Global_Variables_Used_Count");

		public static string Tooltip_Globals => GetString("Tooltip_Globals");

		public static string Tooltip_GUIText_State_Labels => GetString("Tooltip_GUIText_State_Labels");

		public static string Tooltip_GUITexture_State_Labels => GetString("Tooltip_GUITexture_State_Labels");

		public static string Tooltip_Hide_Unused => GetString("Tooltip_Hide_Unused");

		public static string Tooltip_Inspector => GetString("Tooltip_Inspector");

		public static string Tooltip_Joint_Break => GetString("Tooltip_Joint_Break");

		public static string Tooltip_Joint_Break_2D => GetString("Tooltip_Joint_Break_2D");

		public static string Tooltip_KeepDelayedEvents => GetString("Tooltip_KeepDelayedEvents");

		public static string Tooltip_Lock_and_password_protect_FSM => GetString("Tooltip_Lock_and_password_protect_FSM");

		public static string Tooltip_Lock_Selected_FSM => GetString("Tooltip_Lock_Selected_FSM");

		public static string Tooltip_ManualUpdate => GetString("Tooltip_ManualUpdate");

		public static string Tooltip_Max_Loop_Override => GetString("Tooltip_Max_Loop_Override");

		public static string Tooltip_Mouse_Down => GetString("Tooltip_Mouse_Down");

		public static string Tooltip_Mouse_Drag => GetString("Tooltip_Mouse_Drag");

		public static string Tooltip_Mouse_Enter => GetString("Tooltip_Mouse_Enter");

		public static string Tooltip_Mouse_Exit => GetString("Tooltip_Mouse_Exit");

		public static string Tooltip_Mouse_Over => GetString("Tooltip_Mouse_Over");

		public static string Tooltip_Mouse_Up => GetString("Tooltip_Mouse_Up");

		public static string Tooltip_Mouse_Up_As_Button => GetString("Tooltip_Mouse_Up_As_Button");

		public static string Tooltip_Network_Sync => GetString("Tooltip_Network_Sync");

		public static string Tooltip_Network_Sync_Not_Supported => GetString("Tooltip_Network_Sync_Not_Supported");

		public static string Tooltip_New_Variable => GetString("Tooltip_New_Variable");

		public static string Tooltip_Particle_Collision => GetString("Tooltip_Particle_Collision");

		public static string Tooltip_Preview_GUI_Actions_While_Editing => GetString("Tooltip_Preview_GUI_Actions_While_Editing");

		public static string Tooltip_Refresh_Template => GetString("Tooltip_Refresh_Template");

		public static string Tooltip_Reset_On_Disable => GetString("Tooltip_Reset_On_Disable");

		public static string Tooltip_Select_FSM => GetString("Tooltip_Select_FSM");

		public static string Tooltip_Select_Next_FSM => GetString("Tooltip_Select_Next_FSM");

		public static string Tooltip_Select_Previous_FSM => GetString("Tooltip_Select_Previous_FSM");

		public static string Tooltip_Show_State_Label => GetString("Tooltip_Show_State_Label");

		public static string Tooltip_Show_State_Labels_in_Standalone_Builds => GetString("Tooltip_Show_State_Labels_in_Standalone_Builds");

		public static string Tooltip_State_Label_Scale => GetString("Tooltip_State_Label_Scale");

		public static string Tooltip_Toggle_Minimap => GetString("Tooltip_Toggle_Minimap");

		public static string Tooltip_Tooltip => GetString("Tooltip_Tooltip");

		public static string Tooltip_Trigger_Enter => GetString("Tooltip_Trigger_Enter");

		public static string Tooltip_Trigger_Enter_2D => GetString("Tooltip_Trigger_Enter_2D");

		public static string Tooltip_Trigger_Exit => GetString("Tooltip_Trigger_Exit");

		public static string Tooltip_Trigger_Exit_2D => GetString("Tooltip_Trigger_Exit_2D");

		public static string Tooltip_Trigger_Stay => GetString("Tooltip_Trigger_Stay");

		public static string Tooltip_Trigger_Stay_2D => GetString("Tooltip_Trigger_Stay_2D");

		public static string Tooltip_UI_Begin_Drag => GetString("Tooltip_UI_Begin_Drag");

		public static string Tooltip_UI_Bool_Value_Changed => GetString("Tooltip_UI_Bool_Value_Changed");

		public static string Tooltip_UI_Click => GetString("Tooltip_UI_Click");

		public static string Tooltip_UI_Drag => GetString("Tooltip_UI_Drag");

		public static string Tooltip_UI_Drop => GetString("Tooltip_UI_Drop");

		public static string Tooltip_UI_End_Drag => GetString("Tooltip_UI_End_Drag");

		public static string Tooltip_UI_End_Edit => GetString("Tooltip_UI_End_Edit");

		public static string Tooltip_UI_Float_Value_Changed => GetString("Tooltip_UI_Float_Value_Changed");

		public static string Tooltip_UI_Int_Value_Changed => GetString("Tooltip_UI_Int_Value_Changed");

		public static string Tooltip_UI_Pointer_Click => GetString("Tooltip_UI_Pointer_Click");

		public static string Tooltip_UI_Pointer_Down => GetString("Tooltip_UI_Pointer_Down");

		public static string Tooltip_UI_Pointer_Enter => GetString("Tooltip_UI_Pointer_Enter");

		public static string Tooltip_UI_Pointer_Exit => GetString("Tooltip_UI_Pointer_Exit");

		public static string Tooltip_UI_Pointer_Up => GetString("Tooltip_UI_Pointer_Up");

		public static string Tooltip_UI_Vector2_Value_Changed => GetString("Tooltip_UI_Vector2_Value_Changed");

		public static string Tooltip_Use_categories_to_organize_Templates => GetString("Tooltip_Use_categories_to_organize_Templates");

		public static string Tooltip_Use_Template => GetString("Tooltip_Use_Template");

		public static string Tooltip_Use_Variable => GetString("Tooltip_Use_Variable");

		public static string Tooltip_Uses_scene_gizmos => GetString("Tooltip_Uses_scene_gizmos");

		public static string Tooltip_Variable_Name => GetString("Tooltip_Variable_Name");

		public static string Tooltip_Variable_Type => GetString("Tooltip_Variable_Type");

		public static string Tooltip_Variable_Used_Count => GetString("Tooltip_Variable_Used_Count");

		public static string Tooltip_Variables_Debug => GetString("Tooltip_Variables_Debug");

		public static string Tooltip_Variables_Set_To_Network_Sync => GetString("Tooltip_Variables_Set_To_Network_Sync");

		public static string ToolWindow_Header_FSM_Tools => GetString("ToolWindow_Header_FSM_Tools");

		public static string ToolWindow_Header_Global_Transitions => GetString("ToolWindow_Header_Global_Transitions");

		public static string ToolWindow_Header_State_Tools => GetString("ToolWindow_Header_State_Tools");

		public static string ToolWindow_Header_Transition_Tools => GetString("ToolWindow_Header_Transition_Tools");

		public static string ToolWindow_Header_Transitions => GetString("ToolWindow_Header_Transitions");

		public static string ToolWindow_Title => GetString("ToolWindow_Title");

		public static string Tootlip_Action_Renamed => GetString("Tootlip_Action_Renamed");

		public static string Variable => GetString("Variable");

		public static string Variable_Tooltip_Warning => GetString("Variable_Tooltip_Warning");

		public static string VariableManager_MoveToGlobals_Confirm => GetString("VariableManager_MoveToGlobals_Confirm");

		public static string VariableManager_MoveToGlobals_Warning => GetString("VariableManager_MoveToGlobals_Warning");

		public static string VersionInfo_INDIE_VERSION => GetString("VersionInfo_INDIE_VERSION");

		public static string VersionInfo_Indie_Version_Notes => GetString("VersionInfo_Indie_Version_Notes");

		public static string VersionInfo_NACL_VERSION => GetString("VersionInfo_NACL_VERSION");

		public static string VersionInfo_NaCL_Version_Notes => GetString("VersionInfo_NaCL_Version_Notes");

		public static string VersionInfo_PREVIEW_VERSION => GetString("VersionInfo_PREVIEW_VERSION");

		public static string VersionInfo_Preview_Version_Notes => GetString("VersionInfo_Preview_Version_Notes");

		public static string VersionInfo_Student_Version_Notes => GetString("VersionInfo_Student_Version_Notes");

		public static string VersionInfo_TRIAL_VERSION => GetString("VersionInfo_TRIAL_VERSION");

		public static string VersionInfo_Trial_Version_Notes => GetString("VersionInfo_Trial_Version_Notes");

		public static string VersionInfol_STUDENT_VERSION => GetString("VersionInfol_STUDENT_VERSION");

		public static string Warning_Some_actions_have_changed_since_FSMs_were_saved => GetString("Warning_Some_actions_have_changed_since_FSMs_were_saved");

		public static string WelcomeWindow_Addons => GetString("WelcomeWindow_Addons");

		public static string WelcomeWindow_Addons_More => GetString("WelcomeWindow_Addons_More");

		public static string WelcomeWindow_Docs => GetString("WelcomeWindow_Docs");

		public static string WelcomeWindow_Docs_More => GetString("WelcomeWindow_Docs_More");

		public static string WelcomeWindow_Forums => GetString("WelcomeWindow_Forums");

		public static string WelcomeWindow_Forums_More => GetString("WelcomeWindow_Forums_More");

		public static string WelcomeWindow_Photon_Cloud => GetString("WelcomeWindow_Photon_Cloud");

		public static string WelcomeWindow_Photon_Cloud_More => GetString("WelcomeWindow_Photon_Cloud_More");

		public static string WelcomeWindow_Samples => GetString("WelcomeWindow_Samples");

		public static string WelcomeWindow_Samples_More => GetString("WelcomeWindow_Samples_More");

		public static string WelcomeWindow_Show_at_Startup => GetString("WelcomeWindow_Show_at_Startup");

		public static string WelcomeWindow_Title => GetString("WelcomeWindow_Title");

		public static string WelcomeWindow_Tutorials => GetString("WelcomeWindow_Tutorials");

		public static string WelcomeWindow_Tutorials_More => GetString("WelcomeWindow_Tutorials_More");

		public static string Yes => GetString("Yes");

		private static Dictionary<string, string> GetCultureTable(string cultureName)
		{
			switch (cultureName)
			{
				case "de":
					return Table_de;
				case "es-ES":
					return Table_es_ES;
				case "fr":
					return Table_fr;
				case "it":
					return Table_it;
				case "ja":
					return Table_ja;
				case "nl":
					return Table_nl;
				case "pt-BR":
					return Table_pt_BR;
				case "sv-SE":
					return Table_sv_SE;
				case "tr":
					return Table_tr;
				case "zh-CN":
					return Table_zh_CN;
				case "zh-TW":
					return Table_zh_TW;
				default:
					return null;
			}
		}

		public static string GetString(string name)
		{
			for (CultureInfo cultureInfo = resourceCulture ?? CultureInfo.CurrentUICulture; cultureInfo != null && !string.IsNullOrEmpty(cultureInfo.Name); cultureInfo = cultureInfo.Parent)
			{
				Dictionary<string, string> cultureTable = GetCultureTable(cultureInfo.Name);
				if (cultureTable != null && cultureTable.TryGetValue(name, out string value))
				{
					return value;
				}
			}
			Table.TryGetValue(name, out string neutralValue);
			return neutralValue;
		}
	}
}
