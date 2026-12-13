using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	[Serializable]
	public static class FsmEditorSettings
	{
		public enum Categories
		{
			General,
			GraphView,
			ErrorChecking,
			Debugging,
			Colors,
			Experimental
		}

		public enum InspectorPanelPosition
		{
			Right,
			Left
		}

		private static bool settingsLoaded;

		public static string ProductName = Strings.ProductName;

		public static string ProductCopyright = Strings.ProductCopyright;

		public const string ProductUrl = "http://hutonggames.com/";

		public const string OnlineStoreUrl = "http://www.hutonggames.com/store.html";

		public const string AssetStoreUrl = "http://u3d.as/content/hutong-games-llc/playmaker/1Az";

		public const int MaxStateNameLength = 100;

		private static readonly string[] themeNames = new string[2]
		{
			"Legacy",
			Strings.Themes_Flat
		};

		private static readonly string[] themeFileNames = new string[2] { "", "flat" };

		private static int selectedTheme;

		public static string SelectedThemeFileName;

		[Localizable(false)]
		private static readonly string[] supportedCultures = new string[11]
		{
			"en-US", "zh-CN", "zh-TW", "nl", "fr-FR", "de-DE", "it", "ja-JP", "pt-BR", "es-ES",
			"sv-SE"
		};

		[Localizable(false)]
		private static readonly string[] cultureNames = new string[11]
		{
			"English", "Chinese Simplified", "Chinese Traditional", "Dutch", "French", "German", "Italian", "Japanese", "Portuguese Brazilian", "Spanish",
			"Swedish"
		};

		private static int selectedCulture;

		private static string selectedCultureName;

		private static string selectedCultureTranslators;

		private static bool selectedCultureSupportedInMenus;

		private static Categories selectedCategory;

		public static bool EnableRealtimeErrorChecker;

		public static bool DisableErrorCheckerWhenPlaying;

		public static bool CheckForRequiredComponent;

		public static bool CheckForRequiredField;

		public static bool CheckForTransitionMissingEvent;

		public static bool CheckForTransitionMissingTarget;

		public static bool CheckForDuplicateTransitionEvent;

		public static bool CheckForTransitionHiddenByGlobalTransition;

		public static bool CheckForMouseEventErrors;

		public static bool CheckForCollisionEventErrors;

		public static bool CheckForEventNotUsed;

		public static bool CheckForPrefabRestrictions;

		public static bool CheckForObsoleteActions;

		public static bool CheckForMissingActions;

		public static bool CheckForNetworkSetupErrors;

		public const float GraphViewMinZoom = 0.3f;

		public const float GraphViewMaxZoom = 1f;

		private static Vector2 scrollPosition;

		public static bool UseTheme => selectedTheme > 0;

		public static StringHelper.NamingConvention VariableNamingConvention { get; set; }

		public static bool DebugPerformance { get; set; }

		public static bool UseAdvancedDropdowns { get; set; }

		public static bool InspectorOnLeft => InspectorPosition == InspectorPanelPosition.Left;

		public static InspectorPanelPosition InspectorPosition { get; set; }

		public static bool ShowFullFsmInspector { get; set; }

		public static bool FsmControlsShowEnabledCheckboxes { get; set; }

		public static bool FsmControlsShowEmptyFSMs { get; set; }

		public static bool GroupVariableInputOutputs { get; set; }

		public static int ErrorCheckTimeslice { get; set; }

		public static int ActionUsageTimeslice { get; set; }

		public static float InspectorColorsAlpha { get; set; }

		public static bool UseAlphaFeatures { get; set; }

		public static bool UsePixelCaching { get; set; }

		public static bool DebugPixelCaching { get; set; }

		public static bool LogFsmUpdatedMessages { get; set; }

		public static bool ModernUIStyle { get; set; }

		public static bool ShowFsmPasswordControls { get; set; }

		public static bool ShowExperimentalFsmSettings { get; set; }

		public static bool InspectorWideMode { get; set; }

		public static bool UseLegacyNetworking { get; set; }

		public static bool AutoSummarizeFoldedActions { get; set; }

		public static bool ShowNetworkSync { get; set; }

		public static bool PingOpenEditorWindows { get; set; }

		public static bool ShowSendEventsIconOnStates { get; set; }

		public static bool FadeLinksNotConnectedToSelectedStates { get; set; }

		public static bool AnimateUI { get; set; }

		public static bool DisconnectModifiedInstances { get; set; }

		public static bool DisconnectModifiedInstancesInScene { get; set; }

		public static int ActionBrowserRecentSize { get; set; }

		public static FsmDebugger.FsmStepMode DebuggerStepMode { get; set; }

		public static bool DisableUndoRedo { get; set; }

		public static bool DrawAssetThumbnail { get; set; }

		public static bool DrawLinksBehindStates { get; set; }

		public static bool DimFinishedActions { get; set; }

		public static bool AutoRefreshFsmInfo { get; set; }

		public static bool ConfirmEditingPrefabInstances { get; set; }

		public static bool DrawFrameAroundGraph { get; set; }

		public static bool GraphViewShowMinimap { get; set; }

		public static float GraphViewMinimapSize { get; set; }

		public static string ScreenshotsPath { get; set; }

		public static bool ShowSelectedGameObjectLabel { get; set; }

		public static bool ShowSelectedFsmLabel { get; set; }

		public static bool ShowStateDescription { get; set; }

		public static bool DebugActionParameters { get; set; }

		public static bool DebugVariables { get; set; }

		public static bool HideUnusedEvents { get; set; }

		public static bool ShowUsedActionsOnly { get; set; }

		public static bool ShowActionPreview { get; set; }

		public static bool ShowTemplatePreview { get; set; }

		public static int SelectedActionCategory { get; set; }

		public static int SelectedTemplateCategory { get; set; }

		public static bool SelectFSMInGameView { get; set; }

		public static bool HideUnusedParams { get; set; }

		public static bool AutoAddPlayMakerGUI { get; set; }

		public static bool DimUnusedActionParameters { get; set; }

		public static bool AddPrefabLabel { get; set; }

		public static bool UnloadPrefabs { get; set; }

		public static bool AutoLoadPrefabs { get; set; }

		public static int StateMaxWidth { get; set; }

		public static int StateMinWidth { get; set; }

		public static bool ShowScrollBars { get; set; }

		public static bool EnableWatermarks { get; set; }

		public static bool ShowGrid { get; set; }

		public static int SnapGridSize { get; set; }

		public static bool SnapToGrid { get; set; }

		public static bool EnableLogging { get; set; }

		public static bool ColorLinks { get; set; }

		public static bool HideObsoleteActions { get; set; }

		public static bool LockGraphView { get; set; }

		public static GraphViewLinkStyle GraphViewLinkStyle { get; private set; }

		public static string StartStateName { get; private set; }

		public static string NewStateName { get; private set; }

		public static int GameStateIconSize { get; private set; }

		public static bool AutoSelectGameObject { get; private set; }

		public static bool SelectStateOnActivated { get; private set; }

		public static bool JumpToBreakpoint { get; private set; }

		public static bool FrameSelectedState { get; private set; }

		public static bool SyncLogSelection { get; private set; }

		public static bool BreakpointsEnabled { get; set; }

		public static bool ShowFsmDescriptionInGraphView { get; set; }

		public static bool ShowCommentsInGraphView { get; set; }

		public static bool DrawPlaymakerGizmos { get; set; }

		public static bool DrawPlaymakerGizmoInHierarchy { get; set; }

		public static bool ShowEditWhileRunningWarning { get; set; }

		public static bool MirrorDebugLog { get; private set; }

		public static float EdgeScrollSpeed { get; set; }

		public static float EdgeScrollZone { get; set; }

		public static int MaxLoopCount { get; set; }

		public static FsmEditorStyles.ColorScheme ColorScheme { get; set; }

		public static bool ShowStateLabelsInGameView { get; set; }

		public static bool ShowStateLabelsInBuild { get; set; }

		public static bool DisableActionBrowerWhenPlaying { get; set; }

		public static bool DisableEventBrowserWhenPlaying { get; set; }

		public static bool DisableEditorWhenPlaying { get; set; }

		public static bool DisableInspectorWhenPlaying { get; set; }

		public static bool DisableToolWindowsWhenPlaying { get; set; }

		public static bool ShowHints { get; set; }

		public static bool CloseActionBrowserOnEnter { get; set; }

		public static bool AutoRefreshActionUsage { get; set; }

		public static bool LogPauseOnSelect { get; set; }

		public static bool LogShowSentBy { get; set; }

		public static bool LogShowExit { get; set; }

		public static bool LogShowTimecode { get; set; }

		public static bool EnableDebugFlow { get; set; }

		public static bool EnableTransitionEffects { get; set; }

		public static bool ShowStateLoopCounts { get; set; }

		public static int ConsoleActionReportSortOptionIndex { get; set; }

		public static bool LoadAllPrefabs { get; set; }

		public static bool LoadAllTemplates { get; set; }

		public static bool SelectNewVariables { get; set; }

		public static bool FsmBrowserShowFullPath { get; set; }

		public static bool FsmBrowserShowDisabled { get; set; }

		public static bool FsmBrowserShowPrefabs { get; set; }

		public static bool FsmBrowserHidePrefabsWhenPlaying { get; set; }

		public static bool FsmBrowserShowAllStates { get; set; }

		public static bool FsmBrowserShowEnabledCheckboxes { get; set; }

		public static bool HideUnusedPools { get; set; }

		public static bool DisablePoolBrowserWhenPlaying { get; set; }

		public static bool MouseWheelScrollsGraphView { get; set; }

		public static float GraphViewZoomSpeed { get; set; }

		public static void LoadCategory()
		{
			selectedCategory = (Categories)EditorPrefs.GetInt("PlayMaker.SettingsCategory", 0);
		}

		private static void SaveCategory(Categories category)
		{
			EditorPrefs.SetInt("PlayMaker.SettingsCategory", (int)category);
		}

		public static void SetCategory(Categories category)
		{
			selectedCategory = category;
			SaveCategory(selectedCategory);
		}

		public static void OnGUI(Rect area)
		{
			DoHeader(area);
			scrollPosition = GUILayout.BeginScrollView(scrollPosition);
			EditorGUIUtility.labelWidth = 180f;
			EditorGUI.BeginChangeCheck();
			switch (selectedCategory)
			{
			case Categories.General:
				DoGeneralSettings();
				break;
			case Categories.GraphView:
				DoGraphViewSettings();
				break;
			case Categories.ErrorChecking:
				DoErrorCheckSettings();
				break;
			case Categories.Debugging:
				DoDebuggingSettings();
				break;
			case Categories.Colors:
				DoColorSettings();
				break;
			case Categories.Experimental:
				DoExperimentalSettings();
				break;
			}
			EditorGUILayout.Space();
			if (EditorGUI.EndChangeCheck())
			{
				ValidateSettings();
				ApplySettings();
				SaveSettings();
			}
			GUILayout.EndScrollView();
			GUILayout.BeginVertical(FsmEditorStyles.BottomBarBG);
			EditorGUILayout.BeginHorizontal();
			if (FsmEditorGUILayout.CenteredButton(Strings.FsmEditorSettings_Restore_Default_Settings, 200f))
			{
				ResetDefaults();
				SaveSettings();
			}
			if (FsmEditorGUILayout.HelpButton())
			{
				EditorCommands.OpenWikiPage(WikiPages.Preferences);
			}
			GUILayout.EndHorizontal();
			EditorGUILayout.Space();
			GUILayout.EndVertical();
		}

		private static void DoHeader(Rect area)
		{
			Rect rect = GUILayoutUtility.GetRect(GUIContent.none, FsmEditorStyles.TopBarBG, GUILayout.Height(30f));
			Rect position = new Rect(rect.x + 4f, rect.y + 4f, rect.width, rect.height);
			Rect rect2 = new Rect(rect.xMax - 134f, rect.y + 8f, 130f, 20f);
			if (Event.current.type == EventType.Repaint)
			{
				FsmEditorStyles.TopBarBG.Draw(rect);
				GUI.Label(position, Strings.Command_Preferences, FsmEditorStyles.MediumTitleText);
			}
			EditorGUI.BeginChangeCheck();
			selectedCategory = (Categories)(object)EditorGUI.EnumPopup(rect2, selectedCategory);
			if (EditorGUI.EndChangeCheck())
			{
				SaveCategory(selectedCategory);
			}
			HighlighterHelper.FromRectInArea(area, rect2, "Preferences Category");
		}

		private static void DoColorSettings()
		{
			EditorGUIUtility.labelWidth = FsmEditor.InspectorPanelWidth * 0.5f - 10f;
			Section(Strings.Label_Scene_GUI_Colors);
			PlayMakerPrefs.TweenFromColor = EditorGUILayout.ColorField(new GUIContent(Strings.Label_Tween_From_Color, Strings.Label_Tween_From_Color_Tooltip), PlayMakerPrefs.TweenFromColor);
			PlayMakerPrefs.TweenToColor = EditorGUILayout.ColorField(new GUIContent(Strings.Label_Tween_To_Color, Strings.Label_Tween_To_Color_Tooltip), PlayMakerPrefs.TweenToColor);
			PlayMakerPrefs.ArrowColor = EditorGUILayout.ColorField(new GUIContent("Arrow Color", "Color used to draw arrows. E.g., velocity, force, direction..."), PlayMakerPrefs.ArrowColor);
			Section(Strings.FsmEditorSettings_Default_Colors);
			for (int i = 0; i < 8; i++)
			{
				GUILayout.BeginHorizontal();
				PlayMakerPrefs.ColorNames[i] = EditorGUILayout.TextField(PlayMakerPrefs.ColorNames[i]);
				PlayMakerPrefs.Colors[i] = EditorGUILayout.ColorField(PlayMakerPrefs.Colors[i]);
				GUILayout.EndHorizontal();
			}
			EditorGUILayout.Space();
			if (FsmEditorGUILayout.CenteredButton(Strings.FsmEditorSettings_Reset_Default_Colors, 200f))
			{
				PlayMakerPrefs.Instance.ResetDefaultColors();
				Keyboard.ResetFocus();
				GUI.changed = true;
			}
			Section(Strings.FsmEditorSettings_Custom_Colors);
			for (int j = 8; j < 24; j++)
			{
				GUILayout.BeginHorizontal();
				PlayMakerPrefs.ColorNames[j] = EditorGUILayout.TextField(PlayMakerPrefs.ColorNames[j]);
				PlayMakerPrefs.Colors[j] = EditorGUILayout.ColorField(PlayMakerPrefs.Colors[j]);
				GUILayout.EndHorizontal();
			}
			EditorGUILayout.HelpBox(Strings.FsmEditorSettings_Custom_Colors_Name_Hint, MessageType.Info);
			if (GUI.changed)
			{
				SavePlayMakerPrefs();
			}
		}

		private static void DoExperimentalSettings()
		{
			if (ShowHints)
			{
				GUILayout.Box("These settings control experimental features.\nNOTE: Experimental features might be changed or removed in future versions of PlayMaker.", FsmEditorStyles.HintBox);
			}
			Section("Experimental");
			UseAdvancedDropdowns = false;
			ShowFsmPasswordControls = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Show_FSM_Password_Controls, Strings.FsmEditorSettings_Show_FSM_Password_Controls_Tooltip), ShowFsmPasswordControls);
			ShowExperimentalFsmSettings = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Show_Experimental_Settings_in_FSM_Inspector), ShowExperimentalFsmSettings);
			AutoSummarizeFoldedActions = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Auto_Summarize_Folded_Actions, Strings.FsmEditorSettings_Auto_Summarize_Tooltip), AutoSummarizeFoldedActions);
			Section("Performance");
			DebugPerformance = FsmEditorGUILayout.RightAlignedToggle(new GUIContent("Debug Performance", "Log extra info to help debug performance problems"), DebugPerformance);
			UsePixelCaching = FsmEditorGUILayout.RightAlignedToggle(new GUIContent("Use Pixel Caching In Inspectors", "Optimizes Inspector panels by drawing a cached texture instead of the full UI when not interacting with it. "), UsePixelCaching);
			DebugPixelCaching = FsmEditorGUILayout.RightAlignedToggle(new GUIContent("Debug Pixel Caching", "For developer use. Draws a red X through the UI when it's being drawn from a texture. To help make sure this system is working as expected as we develop it!"), DebugPixelCaching);
			DisableUndoRedo = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Disable_Undo_Redo, Strings.FsmEditorSettings_Disable_Undo_Redo_Tooltip), DisableUndoRedo);
			EditorGUILayout.Space();
			EditorGUILayout.HelpBox("Expensive editor operations can be time-sliced to keep the editor responsive. These preferences set how many milliseconds an operation is allowed to run before yielding. \n\nLower = More responsive editor but operation takes longer to finish.\nHigher = Less responsive editor but operation finishes quicker.\n\nThese settings are exposed mainly so testers can find the best default values. Most of the time you should not need to change the default values.", MessageType.None);
			ErrorCheckTimeslice = EditorGUILayout.DelayedIntField(new GUIContent("Error Check Timeslice", "Milliseconds to spend error checking before yielding."), ErrorCheckTimeslice);
		}

		private static void Section(string title)
		{
			GUILayout.Space(10f);
			GUILayout.Label(title.ToUpper(), EditorStyles.boldLabel);
			FsmEditorGUILayout.LightDivider();
			GUILayout.Space(2f);
		}

		private static void SavePlayMakerPrefs()
		{
			PlayMakerPrefs.SaveChanges();
			EditorUtility.SetDirty(PlayMakerPrefs.Instance);
			if (!AssetDatabase.Contains(PlayMakerPrefs.Instance))
			{
				string path = Path.Combine(PlayMakerPaths.ResourcesPath, "PlayMakerPrefs.asset");
				FsmEditor.CreateAsset(PlayMakerPrefs.Instance, ref path);
				Debug.Log(Strings.FsmEditorSettings_Creating_PlayMakerPrefs_Asset + path);
			}
		}

		private static void DoDebuggingSettings()
		{
			if (ShowHints)
			{
				GUILayout.Box(Strings.Hint_Debugger_Settings, FsmEditorStyles.HintBox);
			}
			Section("Debugging");
			ShowStateLabelsInGameView = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Show_State_Labels_in_Game_View, Strings.FsmEditorSettings_DoDebuggingSettings_Show_State_Labels_Tooltip), ShowStateLabelsInGameView);
			ShowStateLabelsInBuild = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.Label_Enable_State_Labels_in_Builds, Strings.Tooltip_Show_State_Labels_in_Standalone_Builds), ShowStateLabelsInBuild);
			EnableLogging = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Enable_Logging, Strings.FsmEditorSettings_Enable_Logging_Tooltip), EnableLogging);
			EnableDebugFlow = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Enable_DebugFlow, Strings.FsmEditorSettings_Enable_DebugFlow_Tooltip), EnableDebugFlow);
			EnableTransitionEffects = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Enable_Transition_Effects, Strings.FsmEditorSettings_Enable_Transition_Effects_Tooltip), EnableTransitionEffects);
			JumpToBreakpoint = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Jump_to_Breakpoint_Error, Strings.FsmEditorSettings_Jump_to_Breakpoint_Error_Tooltip), JumpToBreakpoint);
			MirrorDebugLog = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Forward_Playmaker_Log_to_Unity_Log, Strings.FsmEditorSettings_Forward_Playmaker_Log_to_Unity_Log_Tooltip), MirrorDebugLog);
			EditorGUI.BeginChangeCheck();
			PlayMakerPrefs.ShowEventHandlerComponents = FsmEditorGUILayout.RightAlignedToggle(new GUIContent("Show PlayMaker Event Handler Components", "Show components automatically added to handle events. Normally these are hidden, but it can be useful to see them for debugging."), PlayMakerPrefs.ShowEventHandlerComponents);
			Section("Gizmos");
			PlayMakerPrefs.DebugLinesDuration = EditorGUILayout.FloatField(new GUIContent("Debug Lines Duration", "How long debug lines are visible for (in seconds)."), PlayMakerPrefs.DebugLinesDuration);
			if (EditorGUI.EndChangeCheck())
			{
				SavePlayMakerPrefs();
			}
		}

		private static void DoErrorCheckSettings()
		{
			if (ShowHints)
			{
				GUILayout.Box(Strings.Hint_Error_Checker_Settings, FsmEditorStyles.HintBox);
			}
			Section("Error Checking");
			EditorGUI.BeginChangeCheck();
			EnableRealtimeErrorChecker = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Enable_Real_Time_Error_Checker, Strings.FsmEditorSettings_Enable_Real_Time_Error_Checker_Tooltip), EnableRealtimeErrorChecker);
			DisableErrorCheckerWhenPlaying = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Disable_Error_Checker_When_Game_Is_Playing, Strings.FsmEditorSettings_Disable_Error_Checker_When_Game_Is_Playing_Tooltip), DisableErrorCheckerWhenPlaying);
			CheckForRequiredComponent = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Check_for_Required_Components, Strings.FsmEditorSettings_Check_for_Required_Components_Tooltip), CheckForRequiredComponent);
			CheckForRequiredField = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Check_for_Required_Action_Fields, Strings.FsmEditorSettings_Check_for_Required_Action_Fields_Tooltip), CheckForRequiredField);
			CheckForEventNotUsed = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Check_for_Events_Not_Used_by_Target_FSM, Strings.FsmEditorSettings_Check_for_Events_Not_Used_by_Target_FSM_Tooltip), CheckForEventNotUsed);
			CheckForTransitionMissingEvent = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Check_for_Transitions_Missing_Events, Strings.FsmEditorSettings_Check_for_Transitions_Missing_Events_Tooltip), CheckForTransitionMissingEvent);
			CheckForTransitionMissingTarget = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Check_for_Transitions_Missing_Targets, Strings.FsmEditorSettings_Check_for_Transitions_Missing_Targets_Tooltip), CheckForTransitionMissingTarget);
			CheckForDuplicateTransitionEvent = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Check_for_Duplicate_Transition_Events, Strings.FsmEditorSettings_Check_for_Duplicate_Transition_Events_Tooltip), CheckForDuplicateTransitionEvent);
			CheckForTransitionHiddenByGlobalTransition = FsmEditorGUILayout.RightAlignedToggle(new GUIContent("Check for Transitions Hidden By Global Transitions", "Local transitions that use the same event as a global transition will never be triggered. The global transition will always trigger first."), CheckForTransitionHiddenByGlobalTransition);
			CheckForMouseEventErrors = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Check_for_Setup_Errors_With_Mouse_Events, Strings.FsmEditorSettings_Check_for_Setup_Errors_With_Mouse_Events_Tooltip), CheckForMouseEventErrors);
			CheckForCollisionEventErrors = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Check_for_Setup_Errors_With_Collision_Events, Strings.FsmEditorSettings_Check_for_Setup_Errors_With_Collision_Events_Tooltip), CheckForCollisionEventErrors);
			CheckForPrefabRestrictions = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Check_for_Prefab_Restrictions, Strings.FsmEditorSettings_Check_for_Prefab_Restrictions_Tooltip), CheckForPrefabRestrictions);
			CheckForObsoleteActions = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Check_for_Obsolete_Actions, Strings.FsmEditorSettings_Check_for_Obsolete_Actions_Tooltip), CheckForObsoleteActions);
			CheckForMissingActions = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Check_for_Missing_Actions, Strings.FsmEditorSettings_Check_for_Missing_Actions_Tooltip), CheckForMissingActions);
			CheckForNetworkSetupErrors = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Check_for_Network_Setup_Errors, Strings.FsmEditorSettings_Check_for_Network_Setup_Errors_Tooltip), CheckForNetworkSetupErrors);
			if (EditorGUI.EndChangeCheck())
			{
				FsmErrorChecker.Refresh();
				FsmEditor.RepaintAll();
			}
		}

		private static void DoGeneralSettings()
		{
			if (ShowHints)
			{
				GUILayout.Box(Strings.FsmEditorHint_General_Settings, FsmEditorStyles.HintBox);
			}
			Section("General");
			int num = EditorGUILayout.Popup(Strings.Label_Language, selectedCulture, cultureNames);
			if (num != selectedCulture)
			{
				SetCulture(num);
			}
			if (selectedCultureTranslators != "")
			{
				EditorGUILayout.HelpBox(Strings.FsmEditorSettings_Translators + selectedCultureTranslators, MessageType.None);
			}
			if (!selectedCultureSupportedInMenus)
			{
				EditorGUILayout.HelpBox(Strings.FsmEditorSettings_Selected_language_not_yet_supported_in_menus, MessageType.None);
			}
			InspectorPosition = (InspectorPanelPosition)(object)EditorGUILayout.EnumPopup("Inspector Panel Position", InspectorPosition);
			VariableNamingConvention = (StringHelper.NamingConvention)(object)EditorGUILayout.EnumPopup(new GUIContent("Variable Naming Convention", "Naming convention to use when automatically making new variables.\n\nNOTE: It is not enforced on variables you name yourself."), VariableNamingConvention);
			PingOpenEditorWindows = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Ping_Open_Editor_Windows, Strings.FsmEditorSettings_Ping_Open_Editor_Windows_Tooltip), PingOpenEditorWindows);
			InspectorWideMode = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Inspector_Wide_Mode, Strings.FsmEditorSettings_Inspector_Wide_Mode_Tooltip), InspectorWideMode);
			AnimateUI = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Animate_UI, Strings.FsmEditorSettings_Animate_UI_Tooltip), AnimateUI);
			Section(Strings.FsmEditorSettings_Category_Components_and_Gizmos);
			AutoAddPlayMakerGUI = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Auto_Add_PlayMakerGUI_to_Scene, Strings.FsmEditorSettings_Auto_Add_PlayMakerGUI_to_Scene_Tooltip), AutoAddPlayMakerGUI);
			ShowStateLabelsInGameView = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Show_State_Labels_in_Game_View, Strings.FsmEditorSettings_DoDebuggingSettings_Show_State_Labels_Tooltip), ShowStateLabelsInGameView);
			bool flag = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Draw_Playmaker_Gizmos_in_Scene_View, Strings.FsmEditorSettings_Draw_Playmaker_Gizmos_in_Scene_View_Tooltip), DrawPlaymakerGizmos);
			if (flag != DrawPlaymakerGizmos)
			{
				DrawPlaymakerGizmos = flag;
				PlayMakerFSM.DrawGizmos = flag;
				GUI.changed = true;
			}
			flag = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Draw_Playmaker_Gizmos_in_Hierarchy, Strings.FsmEditorSettings_Draw_Playmaker_Gizmos_in_Hierarchy_Tooltip), DrawPlaymakerGizmoInHierarchy);
			if (flag != DrawPlaymakerGizmoInHierarchy)
			{
				Gizmos.EnableHierarchyItemGizmos = flag;
				DrawPlaymakerGizmoInHierarchy = flag;
				EditorApplication.RepaintHierarchyWindow();
			}
			LogFsmUpdatedMessages = FsmEditorGUILayout.RightAlignedToggle(new GUIContent("Log FSM Updated Messages", "Sometime when loading an FSM it needs to be updated, e.g., when some actions have changed since it was saved. Check this to log messages whenever an FSM is updated."), value: false);
			Section(Strings.FsmEditorSettings_Category_When_Game_Is_Playing);
			ShowEditWhileRunningWarning = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Show_Editing_While_Running_Warning, Strings.FsmEditorSettings_Show_Editing_While_Running_Warning_Tooltip), ShowEditWhileRunningWarning);
			DisableEditorWhenPlaying = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Disable_PlayMaker_Editor_When_Game_Is_Playing, Strings.FsmEditorSettings_Disable_PlayMaker_Editor_When_Game_Is_Playing_Tooltip), DisableEditorWhenPlaying);
			DisableInspectorWhenPlaying = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Disable_the_Inspector_Panel_When_Game_Is_Playing, Strings.FsmEditorSettings_Disable_the_Inspector_Panel_When_Game_Is_Playing_Tooltip), DisableInspectorWhenPlaying);
			DisableToolWindowsWhenPlaying = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Disable_Tool_Windows_When_Game_Is_Playing, Strings.FsmEditorSettings_Disable_Tool_Windows_When_Game_Is_Playing_Tooltip), DisableToolWindowsWhenPlaying);
			DisableErrorCheckerWhenPlaying = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Disable_Error_Checker_When_Game_Is_Playing, Strings.FsmEditorSettings_Disable_Error_Checker_When_Game_Is_Playing_Tooltip), DisableErrorCheckerWhenPlaying);
			DimFinishedActions = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Dim_Finished_Actions, Strings.FsmEditorSettings_Dim_Finished_Actions_Tooltip), DimFinishedActions);
			Section(Strings.FsmEditorSettings_Category_Selection);
			AutoSelectGameObject = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Select_GameObject_When_FSM_Selected, Strings.FsmEditorSettings_Select_GameObject_When_FSM_Selected_Tooltip), AutoSelectGameObject);
			SelectStateOnActivated = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Select_State_On_Activated, Strings.FsmEditorSettings_Select_State_On_Activated_Tooltip), SelectStateOnActivated);
			FrameSelectedState = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Auto_Frame_Selected_State, Strings.FsmEditorSettings_Auto_Frame_Selected_State_Tooltip), FrameSelectedState);
			SelectFSMInGameView = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Select_Game_Objects_With_FSMs_in_Game_View, Strings.FsmEditorSettings_Select_Game_Objects_With_FSMs_in_Game_View_Tooltip), SelectFSMInGameView);
			Section(Strings.FsmEditorSettings_Category_Prefabs);
			DisconnectModifiedInstances = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Disconnect_Modified_Prefab_Instances, Strings.FsmEditorSettings_Disconnect_Modified_Prefab_Instance_Tooltip), DisconnectModifiedInstances);
			DisconnectModifiedInstancesInScene = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Disconnect_All_Modified_Prefab_Instances_in_Scene, Strings.FsmEditorSettings_Disconnect_All_Modified_Prefab_Instances_in_Scene_Tooltip), DisconnectModifiedInstancesInScene);
			ConfirmEditingPrefabInstances = FsmEditorGUILayout.RightAlignedToggle(FsmEditorContent.ConfirmEditPrefabInstance, ConfirmEditingPrefabInstances);
			LoadAllPrefabs = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Load_All_PlayMakerFSM_Prefabs_When_Refactoring, Strings.FsmEditorSettings_Load_All_PlayMakerFSM_Prefabs_When_Refactoring_Tooltip), LoadAllPrefabs);
			AutoLoadPrefabs = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Auto_Load_Prefabs_in_Scene, Strings.FsmEditorSettings_Auto_Load_Prefabs_in_Scene_Tooltip), AutoLoadPrefabs);
			AddPrefabLabel = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Add_Prefab_Labels, Strings.FsmEditorSettings_Add_Prefab_Labels_Tooltip), AddPrefabLabel);
			Section(Strings.Label_Templates);
			LoadAllTemplates = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.Label_Load_All_Templates_on_Startup, Strings.Label_Load_All_Templates_on_Startup_Tooltip), LoadAllTemplates);
			Section(Strings.FsmEditorSettings_Cetegory_Paths);
			GUILayout.Label(new GUIContent(Strings.FsmEditorSettings_FSM_Screenshots_Directory, Strings.FsmEditorSettings_FSM_Screenshots_Directory_Tooltip));
			ScreenshotsPath = EditorGUILayout.TextField(ScreenshotsPath);
		}

		private static void SetTheme(int themeIndex)
		{
			if (themeIndex >= themeNames.Length)
			{
				themeIndex = 0;
			}
			selectedTheme = themeIndex;
			SelectedThemeFileName = themeFileNames[themeIndex];
		}

		[Localizable(false)]
		private static void SetCulture(int cultureIndex)
		{
			if (cultureIndex >= cultureNames.Length)
			{
				cultureIndex = 0;
			}
			selectedCulture = cultureIndex;
			selectedCultureName = cultureNames[cultureIndex];
			selectedCultureTranslators = GetTranslators(selectedCultureName);
			selectedCultureSupportedInMenus = true;
			Strings.Culture = new CultureInfo(supportedCultures[cultureIndex]);
			InspectorPanel.InitLabels();
			BugReportWindow.frequencyChoices = new string[3]
			{
				Strings.BugReportWindow_FrequencyChoices_Always,
				Strings.BugReportWindow_FrequencyChoices_Sometimes__but_not_always,
				Strings.BugReportWindow_FrequencyChoices_This_is_the_first_time
			};
			FsmEditorStyles.Reinitialize();
			FsmEditor.RepaintAll();
			SaveSettings();
			FsmEditor.ChangeLanguage();
		}

		[Localizable(false)]
		private static string GetTranslators(string cultureName)
		{
			return cultureName switch
			{
				"English" => "", 
				"Chinese Simplified" => "黄峻", 
				"Chinese Traditional" => "黄峻", 
				"Dutch" => "VisionaiR3D", 
				"French" => "Jean Fabre", 
				"German" => "Steven 'Nightreaver' Barthen, Marc 'Dreamora' Schaerer", 
				"Italian" => "Marcello Gavioli", 
				"Japanese" => "gamesonytablet", 
				"Spanish" => "Matias Ignacio, Eugenio 'Ryo567' Martínez", 
				"Swedish" => "Damiangto", 
				"Portuguese Brazilian" => "Nilton Felicio, Andre Dantas Lima", 
				_ => "", 
			};
		}

		private static void DoGraphViewSettings()
		{
			if (ShowHints)
			{
				GUILayout.Box(Strings.Hint_Graph_View_Settings, FsmEditorStyles.HintBox);
			}
			Section(Strings.FsmEditorSettings_Category_Graph_Styles);
			int num = EditorGUILayout.Popup(Strings.Label_Theme, selectedTheme, themeNames);
			if (num != selectedTheme)
			{
				SetTheme(num);
			}
			FsmEditorStyles.ColorScheme colorScheme = (FsmEditorStyles.ColorScheme)(object)EditorGUILayout.EnumPopup(new GUIContent(Strings.FsmEditorSettings_Color_Scheme, "Color scheme used with the selected Theme.\nDefault: Matches Unity editor skin."), ColorScheme);
			if (colorScheme != ColorScheme)
			{
				ColorScheme = colorScheme;
				FsmEditorStyles.Init();
			}
			GraphViewLinkStyle = (GraphViewLinkStyle)(object)EditorGUILayout.EnumPopup(new GUIContent(Strings.FsmEditorSettings_Link_Style, Strings.FsmEditorSettings_Link_Style_Tooltip), GraphViewLinkStyle);
			ColorLinks = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Color_Links_With_State_Color, Strings.FsmEditorSettings_Color_Links_With_State_Color_Tooltip), ColorLinks);
			DrawFrameAroundGraph = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Draw_Frame_Around_FSM), DrawFrameAroundGraph);
			DrawLinksBehindStates = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Draw_Links_Behind_States), DrawLinksBehindStates);
			FadeLinksNotConnectedToSelectedStates = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Fade_Links_Not_Connected_to_Selected_States), FadeLinksNotConnectedToSelectedStates);
			ShowSendEventsIconOnStates = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Show_Send_Events_Icons, Strings.FsmEditorSettings_Show_Send_Events_Icons_Tooltip), ShowSendEventsIconOnStates);
			EnableWatermarks = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Enable_Watermarks, Strings.FsmEditorSettings_Enable_Watermarks_Tooltip), EnableWatermarks);
			Section(Strings.FsmEditorSettings_Category_Labels);
			EditorGUI.BeginChangeCheck();
			ShowSelectedGameObjectLabel = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Show_Selected_GameObject_Label, ""), ShowSelectedGameObjectLabel);
			ShowSelectedFsmLabel = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Show_Selected_FSM_Label, ""), ShowSelectedFsmLabel);
			if (EditorGUI.EndChangeCheck())
			{
				FsmEditor.GraphView.UpdateGraphLabel();
				GUI.changed = true;
			}
			ShowFsmDescriptionInGraphView = FsmEditorGUILayout.RightAlignedToggle(new GUIContent("Show FSM Description", "Show the FSM's description in the Graph View."), ShowFsmDescriptionInGraphView);
			bool flag = FsmEditorGUILayout.RightAlignedToggle(new GUIContent("Show State Descriptions", "Show a State's description under the State in the Graph View."), ShowCommentsInGraphView);
			if (flag != ShowCommentsInGraphView)
			{
				ShowCommentsInGraphView = flag;
				FsmEditor.GraphView.UpdateAllStateSizes();
				GUI.changed = true;
			}
			Section(Strings.FsmEditorSettings_Scrolling);
			MouseWheelScrollsGraphView = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Mouse_Wheel_Scrolls_Graph_View, Strings.FsmEditorSettings_DoGraphViewSettings_Tooltip), MouseWheelScrollsGraphView);
			ShowScrollBars = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Show_Scrollbars_All_The_Time, Strings.FsmEditorSettings_Show_Scrollbars_All_The_Time_Tooltip), ShowScrollBars);
			EdgeScrollSpeed = EditorGUILayout.FloatField(new GUIContent(Strings.FsmEditorSettings_Edge_Scroll_Speed, Strings.FsmEditorSettings_Edge_Scroll_Speed_Tooltip), EdgeScrollSpeed);
			GraphViewZoomSpeed = EditorGUILayout.FloatField(new GUIContent(Strings.FsmEditorSettings_Zoom_Speed, Strings.FsmEditorSettings_DoGraphViewSettings_Zoom_Speed_Tooltip), GraphViewZoomSpeed);
			Section(Strings.FsmEditorSettings_Minimap);
			GraphViewShowMinimap = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Show_Minimap), GraphViewShowMinimap);
			GraphViewMinimapSize = EditorGUILayout.FloatField(new GUIContent(Strings.FsmEditorSettings_Minimap_Size, Strings.FsmEditorSettings_Minimap_Size_Tooltip), GraphViewMinimapSize);
			GraphViewMinimapSize = Mathf.Clamp(GraphViewMinimapSize, 50f, 1000f);
			Section(Strings.FsmEditorSettings_Category_Editing);
			NewStateName = EditorGUILayout.TextField(new GUIContent(Strings.FsmEditorSettings_New_State_Name, Strings.FsmEditorSettings_New_State_Name_Tooltip), NewStateName);
			int num2 = EditorGUILayout.DelayedIntField(new GUIContent(Strings.FsmEditorSettings_Max_State_Width, Strings.FsmEditorSettings_Max_State_Width_Tooltip), StateMaxWidth);
			if (num2 != StateMaxWidth)
			{
				StateMaxWidth = Mathf.Clamp(num2, 20, 1000);
				if (StateMaxWidth < StateMinWidth)
				{
					StateMinWidth = StateMaxWidth;
				}
				FsmEditor.GraphView.UpdateAllStateSizes();
			}
			int num3 = EditorGUILayout.DelayedIntField(new GUIContent("Min State Width", "Minimum width of a State."), StateMinWidth);
			if (num3 != StateMinWidth)
			{
				StateMinWidth = Mathf.Clamp(num3, 20, 1000);
				if (StateMinWidth > StateMaxWidth)
				{
					StateMaxWidth = StateMinWidth;
				}
				FsmEditor.GraphView.UpdateAllStateSizes();
			}
			SnapGridSize = EditorGUILayout.IntField(new GUIContent(Strings.FsmEditorSettings_Snap_Grid_Size, Strings.FsmEditorSettings_Snap_Grid_Size_Tooltip), SnapGridSize);
			SnapToGrid = FsmEditorGUILayout.RightAlignedToggle(new GUIContent(Strings.FsmEditorSettings_Snap_To_Grid), SnapToGrid);
		}

		private static void ResetDefaults()
		{
			selectedTheme = 1;
			ErrorCheckTimeslice = 100;
			ActionUsageTimeslice = 50;
			VariableNamingConvention = StringHelper.NamingConvention.CamelCase;
			DebugPerformance = false;
			InspectorPosition = InspectorPanelPosition.Right;
			ShowFullFsmInspector = false;
			FsmControlsShowEnabledCheckboxes = false;
			FsmControlsShowEmptyFSMs = false;
			GroupVariableInputOutputs = true;
			InspectorColorsAlpha = 0.5f;
			DebugPixelCaching = false;
			UsePixelCaching = false;
			LogFsmUpdatedMessages = false;
			UseAlphaFeatures = false;
			ModernUIStyle = false;
			ShowExperimentalFsmSettings = false;
			ShowFsmPasswordControls = false;
			AutoSummarizeFoldedActions = true;
			PingOpenEditorWindows = true;
			ShowSendEventsIconOnStates = true;
			FadeLinksNotConnectedToSelectedStates = true;
			AnimateUI = true;
			DisconnectModifiedInstances = true;
			DisconnectModifiedInstancesInScene = true;
			FsmEditor.InspectorPanelWidth = 350f;
			DisableUndoRedo = false;
			DrawAssetThumbnail = true;
			DrawLinksBehindStates = true;
			DimFinishedActions = true;
			ConfirmEditingPrefabInstances = true;
			ShowStateLoopCounts = false;
			GraphViewZoomSpeed = 0.01f;
			MouseWheelScrollsGraphView = false;
			GraphViewLinkStyle = GraphViewLinkStyle.BezierLinks;
			NewStateName = Strings.FsmEditorSettings_Default_State_Name;
			AutoSelectGameObject = true;
			SelectStateOnActivated = true;
			JumpToBreakpoint = true;
			MirrorDebugLog = false;
			ShowEditWhileRunningWarning = true;
			SelectFSMInGameView = true;
			ShowSelectedGameObjectLabel = true;
			ShowSelectedFsmLabel = true;
			ShowFsmDescriptionInGraphView = true;
			ShowCommentsInGraphView = true;
			DrawPlaymakerGizmos = true;
			DrawPlaymakerGizmoInHierarchy = true;
			AutoAddPlayMakerGUI = true;
			DimUnusedActionParameters = false;
			ShowHints = false;
			CloseActionBrowserOnEnter = false;
			SelectNewVariables = true;
			AddPrefabLabel = true;
			LoadAllPrefabs = true;
			AutoLoadPrefabs = true;
			UnloadPrefabs = true;
			LoadAllTemplates = true;
			StateMaxWidth = 400;
			StateMinWidth = 100;
			ShowScrollBars = true;
			EnableWatermarks = true;
			ColorLinks = true;
			SnapGridSize = 16;
			SnapToGrid = false;
			EnableLogging = true;
			HideUnusedEvents = false;
			EdgeScrollSpeed = 1f;
			EdgeScrollZone = 100f;
			EnableRealtimeErrorChecker = true;
			DisableErrorCheckerWhenPlaying = true;
			CheckForRequiredComponent = true;
			CheckForRequiredField = true;
			CheckForEventNotUsed = true;
			CheckForTransitionMissingEvent = true;
			CheckForTransitionMissingTarget = true;
			CheckForDuplicateTransitionEvent = true;
			CheckForTransitionHiddenByGlobalTransition = true;
			CheckForMouseEventErrors = true;
			CheckForCollisionEventErrors = true;
			CheckForPrefabRestrictions = true;
			CheckForObsoleteActions = true;
			CheckForMissingActions = true;
			CheckForNetworkSetupErrors = true;
			DisableEditorWhenPlaying = false;
			DisableInspectorWhenPlaying = false;
			DisableToolWindowsWhenPlaying = true;
			DisableActionBrowerWhenPlaying = false;
			DisableEventBrowserWhenPlaying = false;
			FsmBrowserShowAllStates = true;
			FsmBrowserShowEnabledCheckboxes = false;
			FsmBrowserHidePrefabsWhenPlaying = true;
			FsmBrowserShowFullPath = true;
			FsmBrowserShowDisabled = true;
			FsmBrowserShowPrefabs = true;
			ScreenshotsPath = Strings.FsmEditorSettings_Default_Screenshots_Path;
			EnableDebugFlow = true;
			ApplySettings();
		}

		public static void SaveSettingsIfGuiChanged()
		{
			if (GUI.changed)
			{
				SaveSettings();
			}
		}

		[Localizable(false)]
		public static void SaveSettings()
		{
			if (!settingsLoaded)
			{
				Debug.LogWarning("PlayMaker: Attempting to SaveSettings before LoadSettings.");
				return;
			}
			ValidateSettings();
			EditorPrefs.SetInt("PlayMaker.VariableNamingConvention", (int)VariableNamingConvention);
			EditorPrefs.SetBool("PlayMaker.DebugPerformance", DebugPerformance);
			EditorPrefs.SetInt("PlayMaker.InspectorPosition", (int)InspectorPosition);
			EditorPrefs.SetBool("PlayMaker.ShowFullFsmInspector", ShowFullFsmInspector);
			EditorPrefs.SetBool("PlayMaker.FsmControlsShowEnabledCheckboxes", FsmControlsShowEnabledCheckboxes);
			EditorPrefs.SetBool("PlayMaker.FsmControlsShowEmptyFSMs", FsmControlsShowEmptyFSMs);
			EditorPrefs.SetBool("PlayMaker.GroupVariableInputOutputs", GroupVariableInputOutputs);
			EditorPrefs.SetInt("PlayMaker.ErrorCheckTimeslice", ErrorCheckTimeslice);
			EditorPrefs.SetInt("PlayMaker.ActionUsageTimeslice", ActionUsageTimeslice);
			EditorPrefs.SetFloat("PlayMaker.InspectorColorsAlpha", InspectorColorsAlpha);
			EditorPrefs.SetBool("PlayMaker.UseAlphaFeatures", UseAlphaFeatures);
			EditorPrefs.SetBool("PlayMaker.UsePixelCaching", UsePixelCaching);
			EditorPrefs.SetBool("PlayMaker.DebugPixelCaching", DebugPixelCaching);
			EditorPrefs.SetBool("PlayMaker.LogFsmUpdatedMessages", LogFsmUpdatedMessages);
			EditorPrefs.SetBool("PlayMaker.ModernUIStyle", ModernUIStyle);
			EditorPrefs.SetBool("PlayMaker.ShowFsmLockControls", ShowFsmPasswordControls);
			EditorPrefs.SetBool("PlayMaker.ShowExperimentalFsmSettings", ShowExperimentalFsmSettings);
			EditorPrefs.SetBool("PlayMaker.InspectorWideMode", InspectorWideMode);
			EditorPrefs.SetBool("PlayMaker.AutoSummarizeFoldedActions", AutoSummarizeFoldedActions);
			EditorPrefs.SetBool("PlayMaker.PingOpenEditorWindows", PingOpenEditorWindows);
			EditorPrefs.SetBool("PlayMaker.ShowSendEventsIconOnStates_", ShowSendEventsIconOnStates);
			EditorPrefs.SetBool("PlayMaker.FadeLinksNotConnectedToSelectedStates_2", FadeLinksNotConnectedToSelectedStates);
			EditorPrefs.SetBool("PlayMaker.AnimateUI", AnimateUI);
			EditorPrefs.SetBool("PlayMaker.DisconnectModifiedInstances", DisconnectModifiedInstances);
			EditorPrefs.SetBool("PlayMaker.DisconnectModifiedInstancesInScene", DisconnectModifiedInstancesInScene);
			EditorPrefs.SetFloat("PlayMaker.InspectorPanelWidth", FsmEditor.InspectorPanelWidth);
			EditorPrefs.SetInt("PlayMaker.SelectedTheme_2", selectedTheme);
			EditorPrefs.SetInt("PlayMaker.ActionBrowserRecentSize", ActionBrowserRecentSize);
			EditorPrefs.SetInt("PlayMaker.DebuggerStepMode", (int)DebuggerStepMode);
			EditorPrefs.SetBool("PlayMaker.DisableUndoRedo", DisableUndoRedo);
			EditorPrefs.SetBool("PlayMaker.DrawAssetThumbnail", DrawAssetThumbnail);
			EditorPrefs.SetBool("PlayMaker.DrawLinksBehindStates", DrawLinksBehindStates);
			EditorPrefs.SetBool("PlayMaker.DimFinishedActions", DimFinishedActions);
			EditorPrefs.SetBool("PlayMaker.AutoRefreshFsmInfo", AutoRefreshFsmInfo);
			EditorPrefs.SetBool("PlayMaker.ConfirmEditingPrefabInstances", ConfirmEditingPrefabInstances);
			EditorPrefs.SetBool("PlayMaker.ShowStateLoopCounts", ShowStateLoopCounts);
			EditorPrefs.SetBool("PlayMaker.DrawFrameAroundGraph", DrawFrameAroundGraph);
			EditorPrefs.SetBool("PlayMaker.GraphViewShowMinimap", GraphViewShowMinimap);
			EditorPrefs.SetFloat("PlayMaker.GraphViewMinimapSize", GraphViewMinimapSize);
			EditorPrefs.SetFloat("PlayMaker.GraphViewZoomSpeed", GraphViewZoomSpeed);
			EditorPrefs.SetBool("PlayMaker.MouseWheelScrollsGraphView", MouseWheelScrollsGraphView);
			EditorPrefs.SetString("PlayMaker.Language", supportedCultures[selectedCulture]);
			EditorPrefs.SetString("PlayMaker.ScreenshotsPath", ScreenshotsPath);
			EditorPrefs.SetString("PlayMaker.StartStateName", StartStateName);
			EditorPrefs.SetString("PlayMaker.NewStateName", NewStateName);
			EditorPrefs.SetBool("PlayMaker.AutoSelectGameObject", AutoSelectGameObject);
			EditorPrefs.SetBool("PlayMaker.SelectStateOnActivated", SelectStateOnActivated);
			EditorPrefs.SetBool("PlayMaker.GotoBreakpoint", JumpToBreakpoint);
			EditorPrefs.SetInt("PlayMaker.GameStateIconSize", GameStateIconSize);
			EditorPrefs.SetBool("PlayMaker.FrameSelectedState", FrameSelectedState);
			EditorPrefs.SetBool("PlayMaker.SyncLogSelection", SyncLogSelection);
			EditorPrefs.SetBool("PlayMaker.BreakpointsEnabled", BreakpointsEnabled);
			EditorPrefs.SetBool("PlayMaker.MirrorDebugLog", MirrorDebugLog);
			EditorPrefs.SetBool("PlayMaker.LockGraphView", LockGraphView);
			EditorPrefs.SetInt("PlayMaker.GraphLinkStyle", (int)GraphViewLinkStyle);
			EditorPrefs.SetBool("PlayMaker.ShowFsmDescriptionInGraphView", ShowFsmDescriptionInGraphView);
			EditorPrefs.SetBool("PlayMaker.ShowCommentsInGraphView", ShowCommentsInGraphView);
			EditorPrefs.SetBool("PlayMaker.ShowStateLabelsInGameView", ShowStateLabelsInGameView);
			EditorPrefs.SetBool("PlayMaker.ShowStateLabelsInBuild", ShowStateLabelsInBuild);
			EditorPrefs.SetBool("PlayMaker.ShowSelectedGameObjectLabel", ShowSelectedGameObjectLabel);
			EditorPrefs.SetBool("PlayMaker.ShowSelectedFsmLabel", ShowSelectedFsmLabel);
			EditorPrefs.SetBool("PlayMaker.ShowStateDescription", ShowStateDescription);
			EditorPrefs.SetBool("PlayMaker.DebugActionParameters", DebugActionParameters);
			EditorPrefs.SetBool("PlayMaker.DrawPlaymakerGizmos", DrawPlaymakerGizmos);
			EditorPrefs.SetBool("PlayMaker.DrawPlaymakerGizmoInHierarchy", DrawPlaymakerGizmoInHierarchy);
			EditorPrefs.SetBool("PlayMaker.ShowEditWhileRunningWarning", ShowEditWhileRunningWarning);
			EditorPrefs.SetBool("PlayMaker.HideUnusedEvents", HideUnusedEvents);
			EditorPrefs.SetBool("PlayMaker.ShowActionPreview", ShowActionPreview);
			EditorPrefs.SetBool("PlayMaker.ShowTemplatePreview", ShowTemplatePreview);
			EditorPrefs.SetInt("PlayMaker.SelectedActionCategory", SelectedActionCategory);
			EditorPrefs.SetBool("PlayMaker.SelectFSMInGameView", SelectFSMInGameView);
			EditorPrefs.SetBool("PlayMaker.HideUnusedParams", HideUnusedParams);
			EditorPrefs.SetBool("PlayMaker.EnableRealtimeErrorChecker", EnableRealtimeErrorChecker);
			EditorPrefs.SetBool("PlayMaker.AutoAddPlayMakerGUI", AutoAddPlayMakerGUI);
			EditorPrefs.SetBool("PlayMaker.DimUnusedParameters", DimUnusedActionParameters);
			EditorPrefs.SetBool("PlayMaker.AddPrefabLabel", AddPrefabLabel);
			EditorPrefs.SetBool("PlayMaker.AutoLoadPrefabs", AutoLoadPrefabs);
			EditorPrefs.SetBool("PlayMaker.LoadAllPrefabs", LoadAllPrefabs);
			EditorPrefs.SetBool("PlayMaker.LoadAllTemplates", LoadAllTemplates);
			EditorPrefs.SetBool("PlayMaker.UnloadPrefabs", UnloadPrefabs);
			EditorPrefs.SetInt("PlayMaker.StateMaxWidth", StateMaxWidth);
			EditorPrefs.SetInt("PlayMaker.StateMinWidth", StateMinWidth);
			EditorPrefs.SetBool("PlayMaker.ShowScrollBars", ShowScrollBars);
			EditorPrefs.SetBool("PlayMaker.ShowWatermark", EnableWatermarks);
			EditorPrefs.SetBool("PlayMaker.ShowGrid", ShowGrid);
			EditorPrefs.SetInt("PlayMaker.SnapGridSize", SnapGridSize);
			EditorPrefs.SetBool("PlayMaker.SnapToGrid", SnapToGrid);
			EditorPrefs.SetBool("PlayMaker.EnableLogging", EnableLogging);
			EditorPrefs.SetBool("PlayMaker.DisableErrorCheckerWhenPlaying", DisableErrorCheckerWhenPlaying);
			EditorPrefs.SetBool("PlayMaker.ColorLinks_2", ColorLinks);
			EditorPrefs.SetBool("PlayMaker.HideObsoleteActions", HideObsoleteActions);
			EditorPrefs.SetFloat("PlayMaker.EdgeScrollSpeed", EdgeScrollSpeed);
			EditorPrefs.SetFloat("PlayMaker.AutoPanZone", EdgeScrollZone);
			EditorPrefs.SetBool("PlayMaker.CheckForRequiredComponent", CheckForRequiredComponent);
			EditorPrefs.SetBool("PlayMaker.CheckForRequiredField", CheckForRequiredField);
			EditorPrefs.SetBool("PlayMaker.CheckForTransitionMissingEvent", CheckForTransitionMissingEvent);
			EditorPrefs.SetBool("PlayMaker.CheckForTransitionMissingTarget", CheckForTransitionMissingTarget);
			EditorPrefs.SetBool("PlayMaker.CheckForDuplicateTransitionEvent", CheckForDuplicateTransitionEvent);
			EditorPrefs.SetBool("PlayMaker.CheckForTransitionHiddenByGlobalTransition", CheckForTransitionHiddenByGlobalTransition);
			EditorPrefs.SetBool("PlayMaker.CheckForMouseEventErrors", CheckForMouseEventErrors);
			EditorPrefs.SetBool("PlayMaker.CheckForCollisionEventErrors", CheckForCollisionEventErrors);
			EditorPrefs.SetBool("PlayMaker.CheckForEventNotUsed", CheckForEventNotUsed);
			EditorPrefs.SetBool("PlayMaker.CheckForPrefabRestrictions", CheckForPrefabRestrictions);
			EditorPrefs.SetBool("PlayMaker.CheckForObsoleteActions", CheckForObsoleteActions);
			EditorPrefs.SetBool("PlayMaker.CheckForMissingActions", CheckForMissingActions);
			EditorPrefs.SetBool("PlayMaker.CheckForNetworkSetupErrors", CheckForNetworkSetupErrors);
			EditorPrefs.SetInt("PlayMaker.ColorScheme", (int)ColorScheme);
			EditorPrefs.SetBool("PlayMaker.DisableEditorWhenPlaying", DisableEditorWhenPlaying);
			EditorPrefs.SetBool("PlayMaker.DisableInspectorWhenPlaying", DisableInspectorWhenPlaying);
			EditorPrefs.SetBool("PlayMaker.DisableToolWindowsWhenPlaying", DisableToolWindowsWhenPlaying);
			EditorPrefs.SetBool("PlayMaker.DisableActionBrowerWhenPlaying", DisableActionBrowerWhenPlaying);
			EditorPrefs.SetBool("PlayMaker.DisableEventBrowserWhenPlaying", DisableEventBrowserWhenPlaying);
			EditorPrefs.SetBool("PlayMaker.ShowHints_", ShowHints);
			EditorPrefs.SetBool("PlayMaker.CloseActionBrowserOnEnter", CloseActionBrowserOnEnter);
			EditorPrefs.SetBool("PlayMaker.LogPauseOnSelect", LogPauseOnSelect);
			EditorPrefs.SetBool("PlayMaker.LogShowSentBy", LogShowSentBy);
			EditorPrefs.SetBool("PlayMaker.LogShowExit", LogShowExit);
			EditorPrefs.SetBool("PlayMaker.LogShowTimecode", LogShowTimecode);
			EditorPrefs.SetBool("PlayMaker.EnableDebugFlow", EnableDebugFlow);
			EditorPrefs.SetBool("PlayMaker.EnableTransitionEffects", EnableTransitionEffects);
			EditorPrefs.SetInt("PlayMaker.ConsoleActionReportSortOptionIndex", ConsoleActionReportSortOptionIndex);
			EditorPrefs.SetBool("PlayMaker.DebugVariables", DebugVariables);
			EditorPrefs.SetBool("PlayMaker.SelectNewVariables", SelectNewVariables);
			EditorPrefs.SetBool("PlayMaker.FsmBrowserShowFullPath", FsmBrowserShowFullPath);
			EditorPrefs.SetBool("PlayMaker.FsmBrowserShowDisabled", FsmBrowserShowDisabled);
			EditorPrefs.SetBool("PlayMaker.FsmBrowserShowPrefabs", FsmBrowserShowPrefabs);
			EditorPrefs.SetBool("PlayMaker.FsmBrowserHidePrefabsWhenPlaying", FsmBrowserHidePrefabsWhenPlaying);
			EditorPrefs.SetBool("PlayMaker.FsmBrowserShowAllStates", FsmBrowserShowAllStates);
			EditorPrefs.SetBool("PlayMaker.FsmBrowserShowEnabledCheckboxes", FsmBrowserShowEnabledCheckboxes);
			EditorPrefs.SetBool("PlayMaker.AutoRefreshActionUsage", AutoRefreshActionUsage);
			EditorPrefs.SetBool("PlayMaker.ShowUsedActionsOnly", ShowUsedActionsOnly);
			EditorPrefs.SetBool("PlayMaker.HideUnusedPools", HideUnusedPools);
			EditorPrefs.SetBool("PlayMaker.DisablePoolBrowserWhenPlaying", DisablePoolBrowserWhenPlaying);
			FsmEditor.Repaint(instant: true);
		}

		[Localizable(false)]
		public static void LoadSettings()
		{
			if (settingsLoaded)
			{
				return;
			}
			settingsLoaded = true;
			UseAdvancedDropdowns = EditorPrefs.GetBool("PlayMaker.UseAdvancedDropdowns", defaultValue: false);
			UseLegacyNetworking = false;
			Type globalType = ReflectionUtils.GetGlobalType("HutongGames.PlayMakerEditor.EditorStartupPrefs");
			if (globalType != null)
			{
				PropertyInfo property = globalType.GetProperty("UseLegacyNetworking", BindingFlags.Public | BindingFlags.Static);
				if (property != null)
				{
					UseLegacyNetworking = (bool)property.GetValue(null, null);
				}
			}
			selectedTheme = EditorPrefs.GetInt("PlayMaker.SelectedTheme_2", 1);
			selectedCulture = 0;
			string text = EditorPrefs.GetString("PlayMaker.Language", "");
			for (int i = 0; i < supportedCultures.Length; i++)
			{
				if (supportedCultures[i] == text)
				{
					selectedCulture = i;
				}
			}
			VariableNamingConvention = (StringHelper.NamingConvention)EditorPrefs.GetInt("PlayMaker.VariableNamingConvention", 1);
			DebugPerformance = EditorPrefs.GetBool("PlayMaker.DebugPerformance", defaultValue: false);
			InspectorPosition = (InspectorPanelPosition)EditorPrefs.GetInt("PlayMaker.InspectorPosition", 0);
			ShowFullFsmInspector = EditorPrefs.GetBool("PlayMaker.ShowFullFsmInspector", defaultValue: false);
			FsmControlsShowEnabledCheckboxes = EditorPrefs.GetBool("PlayMaker.FsmControlsShowEnabledCheckboxes", defaultValue: false);
			FsmControlsShowEmptyFSMs = EditorPrefs.GetBool("PlayMaker.FsmControlsShowEmptyFSMs", defaultValue: false);
			GroupVariableInputOutputs = EditorPrefs.GetBool("PlayMaker.GroupVariableInputOutputs", defaultValue: true);
			ErrorCheckTimeslice = EditorPrefs.GetInt("PlayMaker.ErrorCheckTimeslice", 100);
			ActionUsageTimeslice = EditorPrefs.GetInt("PlayMaker.ActionUsageTimeslice", 50);
			InspectorColorsAlpha = EditorPrefs.GetFloat("PlayMaker.InspectorColorsAlpha", 0.5f);
			UseAlphaFeatures = EditorPrefs.GetBool("PlayMaker.UseAlphaFeatures", defaultValue: false);
			UsePixelCaching = false;
			DebugPixelCaching = EditorPrefs.GetBool("PlayMaker.DebugPixelCaching", defaultValue: false);
			LogFsmUpdatedMessages = EditorPrefs.GetBool("PlayMaker.LogFsmUpdatedMessages", defaultValue: false);
			ModernUIStyle = false;
			ShowFsmPasswordControls = EditorPrefs.GetBool("PlayMaker.ShowFsmLockControls", defaultValue: false);
			ShowExperimentalFsmSettings = EditorPrefs.GetBool("PlayMaker.ShowExperimentalFsmSettings", defaultValue: false);
			InspectorWideMode = EditorPrefs.GetBool("PlayMaker.InspectorWideMode", defaultValue: true);
			AutoSummarizeFoldedActions = EditorPrefs.GetBool("PlayMaker.AutoSummarizeFoldedActions", defaultValue: true);
			PingOpenEditorWindows = EditorPrefs.GetBool("PlayMaker.PingOpenEditorWindows", defaultValue: true);
			ShowSendEventsIconOnStates = EditorPrefs.GetBool("PlayMaker.ShowSendEventsIconOnStates_", defaultValue: true);
			FadeLinksNotConnectedToSelectedStates = EditorPrefs.GetBool("PlayMaker.FadeLinksNotConnectedToSelectedStates_2", defaultValue: true);
			AnimateUI = EditorPrefs.GetBool("PlayMaker.AnimateUI", defaultValue: true);
			DisconnectModifiedInstances = EditorPrefs.GetBool("PlayMaker.DisconnectModifiedInstances", defaultValue: true);
			DisconnectModifiedInstancesInScene = EditorPrefs.GetBool("PlayMaker.DisconnectModifiedInstancesInScene", defaultValue: true);
			FsmEditor.InspectorPanelWidth = EditorPrefs.GetFloat("PlayMaker.InspectorPanelWidth", 350f);
			ActionBrowserRecentSize = EditorPrefs.GetInt("PlayMaker.ActionBrowserRecentSize", 20);
			DebuggerStepMode = (FsmDebugger.FsmStepMode)EditorPrefs.GetInt("PlayMaker.DebuggerStepMode", 0);
			DisableUndoRedo = EditorPrefs.GetBool("PlayMaker.DisableUndoRedo", defaultValue: false);
			DrawAssetThumbnail = EditorPrefs.GetBool("PlayMaker.DrawAssetThumbnail", defaultValue: true);
			DrawLinksBehindStates = EditorPrefs.GetBool("PlayMaker.DrawLinksBehindStates", defaultValue: true);
			DimFinishedActions = EditorPrefs.GetBool("PlayMaker.DimFinishedActions", defaultValue: true);
			AutoRefreshFsmInfo = EditorPrefs.GetBool("PlayMaker.AutoRefreshFsmInfo", defaultValue: true);
			ConfirmEditingPrefabInstances = EditorPrefs.GetBool("PlayMaker.ConfirmEditingPrefabInstances", defaultValue: true);
			ShowStateLoopCounts = EditorPrefs.GetBool("PlayMaker.ShowStateLoopCounts", defaultValue: false);
			DrawFrameAroundGraph = EditorPrefs.GetBool("PlayMaker.DrawFrameAroundGraph", defaultValue: false);
			GraphViewShowMinimap = EditorPrefs.GetBool("PlayMaker.GraphViewShowMinimap", defaultValue: true);
			GraphViewMinimapSize = EditorPrefs.GetFloat("PlayMaker.GraphViewMinimapSize", 300f);
			GraphViewZoomSpeed = EditorPrefs.GetFloat("PlayMaker.GraphViewZoomSpeed", 0.01f);
			MouseWheelScrollsGraphView = EditorPrefs.GetBool("PlayMaker.MouseWheelScrollsGraphView", defaultValue: false);
			ScreenshotsPath = EditorPrefs.GetString("PlayMaker.ScreenshotsPath", "PlayMaker/Screenshots");
			DebugVariables = EditorPrefs.GetBool("PlayMaker.DebugVariables", defaultValue: false);
			ConsoleActionReportSortOptionIndex = EditorPrefs.GetInt("PlayMaker.ConsoleActionReportSortOptionIndex", 1);
			LogPauseOnSelect = EditorPrefs.GetBool("PlayMaker.LogPauseOnSelect", defaultValue: true);
			LogShowSentBy = EditorPrefs.GetBool("PlayMaker.LogShowSentBy", defaultValue: true);
			LogShowExit = EditorPrefs.GetBool("PlayMaker.LogShowExit", defaultValue: true);
			LogShowTimecode = EditorPrefs.GetBool("PlayMaker.LogShowTimecode", defaultValue: false);
			ShowHints = EditorPrefs.GetBool("PlayMaker.ShowHints_", defaultValue: false);
			CloseActionBrowserOnEnter = EditorPrefs.GetBool("PlayMaker.CloseActionBrowserOnEnter", defaultValue: false);
			DisableEditorWhenPlaying = EditorPrefs.GetBool("PlayMaker.DisableEditorWhenPlaying", defaultValue: false);
			DisableInspectorWhenPlaying = EditorPrefs.GetBool("PlayMaker.DisableInspectorWhenPlaying", defaultValue: false);
			DisableToolWindowsWhenPlaying = EditorPrefs.GetBool("PlayMaker.DisableToolWindowsWhenPlaying", defaultValue: true);
			DisableActionBrowerWhenPlaying = EditorPrefs.GetBool("PlayMaker.DisableActionBrowerWhenPlaying", defaultValue: false);
			DisableEventBrowserWhenPlaying = EditorPrefs.GetBool("PlayMaker.DisableEventBrowserWhenPlaying", defaultValue: false);
			ColorScheme = (FsmEditorStyles.ColorScheme)EditorPrefs.GetInt("PlayMaker.ColorScheme", 0);
			EnableRealtimeErrorChecker = EditorPrefs.GetBool("PlayMaker.EnableRealtimeErrorChecker", defaultValue: true);
			CheckForRequiredComponent = EditorPrefs.GetBool("PlayMaker.CheckForRequiredComponent", defaultValue: true);
			CheckForRequiredField = EditorPrefs.GetBool("PlayMaker.CheckForRequiredField", defaultValue: true);
			CheckForEventNotUsed = EditorPrefs.GetBool("PlayMaker.CheckForEventNotUsed", defaultValue: true);
			CheckForTransitionMissingEvent = EditorPrefs.GetBool("PlayMaker.CheckForTransitionMissingEvent", defaultValue: true);
			CheckForTransitionMissingTarget = EditorPrefs.GetBool("PlayMaker.CheckForTransitionMissingTarget", defaultValue: true);
			CheckForDuplicateTransitionEvent = EditorPrefs.GetBool("PlayMaker.CheckForDuplicateTransitionEvent", defaultValue: true);
			CheckForTransitionHiddenByGlobalTransition = EditorPrefs.GetBool("PlayMaker.CheckForTransitionHiddenByGlobalTransition", defaultValue: true);
			CheckForMouseEventErrors = EditorPrefs.GetBool("PlayMaker.CheckForMouseEventErrors", defaultValue: true);
			CheckForCollisionEventErrors = EditorPrefs.GetBool("PlayMaker.CheckForCollisionEventErrors", defaultValue: true);
			CheckForPrefabRestrictions = EditorPrefs.GetBool("PlayMaker.CheckForPrefabRestrictions", defaultValue: true);
			CheckForObsoleteActions = EditorPrefs.GetBool("PlayMaker.CheckForObsoleteActions", defaultValue: true);
			CheckForMissingActions = EditorPrefs.GetBool("PlayMaker.CheckForMissingActions", defaultValue: true);
			CheckForNetworkSetupErrors = EditorPrefs.GetBool("PlayMaker.CheckForNetworkSetupErrors", defaultValue: true);
			EdgeScrollZone = EditorPrefs.GetFloat("PlayMaker.AutoPanZone", 100f);
			EdgeScrollSpeed = EditorPrefs.GetFloat("PlayMaker.EdgeScrollSpeed", 1f);
			HideObsoleteActions = EditorPrefs.GetBool("PlayMaker.HideObsoleteActions", defaultValue: true);
			ColorLinks = EditorPrefs.GetBool("PlayMaker.ColorLinks_2", defaultValue: true);
			DisableErrorCheckerWhenPlaying = EditorPrefs.GetBool("PlayMaker.DisableErrorCheckerWhenPlaying", defaultValue: true);
			EnableLogging = EditorPrefs.GetBool("PlayMaker.EnableLogging", defaultValue: true);
			ShowGrid = EditorPrefs.GetBool("PlayMaker.ShowGrid", defaultValue: true);
			SnapGridSize = EditorPrefs.GetInt("PlayMaker.SnapGridSize", 16);
			SnapToGrid = EditorPrefs.GetBool("PlayMaker.SnapToGrid", defaultValue: false);
			ShowScrollBars = EditorPrefs.GetBool("PlayMaker.ShowScrollBars", defaultValue: true);
			EnableWatermarks = EditorPrefs.GetBool("PlayMaker.ShowWatermark", defaultValue: true);
			StateMaxWidth = EditorPrefs.GetInt("PlayMaker.StateMaxWidth", 400);
			StateMinWidth = EditorPrefs.GetInt("PlayMaker.StateMinWidth", 100);
			AddPrefabLabel = EditorPrefs.GetBool("PlayMaker.AddPrefabLabel", defaultValue: true);
			AutoLoadPrefabs = EditorPrefs.GetBool("PlayMaker.AutoLoadPrefabs", defaultValue: true);
			LoadAllPrefabs = EditorPrefs.GetBool("PlayMaker.LoadAllPrefabs", defaultValue: true);
			LoadAllTemplates = EditorPrefs.GetBool("PlayMaker.LoadAllTemplates", defaultValue: true);
			UnloadPrefabs = EditorPrefs.GetBool("PlayMaker.UnloadPrefabs", defaultValue: true);
			StartStateName = EditorPrefs.GetString("PlayMaker.StartStateName", "State 1");
			NewStateName = EditorPrefs.GetString("PlayMaker.NewStateName", Strings.FsmEditorSettings_Default_State_Name);
			AutoSelectGameObject = EditorPrefs.GetBool("PlayMaker.AutoSelectGameObject", defaultValue: true);
			SelectStateOnActivated = EditorPrefs.GetBool("PlayMaker.SelectStateOnActivated", defaultValue: true);
			JumpToBreakpoint = EditorPrefs.GetBool("PlayMaker.GotoBreakpoint", defaultValue: true);
			GameStateIconSize = EditorPrefs.GetInt("PlayMaker.GameStateIconSize", 32);
			FrameSelectedState = EditorPrefs.GetBool("PlayMaker.FrameSelectedState", defaultValue: false);
			SyncLogSelection = EditorPrefs.GetBool("PlayMaker.SyncLogSelection", defaultValue: true);
			BreakpointsEnabled = EditorPrefs.GetBool("PlayMaker.BreakpointsEnabled", defaultValue: true);
			MirrorDebugLog = EditorPrefs.GetBool("PlayMaker.MirrorDebugLog", defaultValue: false);
			LockGraphView = EditorPrefs.GetBool("PlayMaker.LockGraphView", defaultValue: false);
			GraphViewLinkStyle = (GraphViewLinkStyle)EditorPrefs.GetInt("PlayMaker.GraphLinkStyle", 0);
			ShowFsmDescriptionInGraphView = EditorPrefs.GetBool("PlayMaker.ShowFsmDescriptionInGraphView", defaultValue: true);
			ShowCommentsInGraphView = EditorPrefs.GetBool("PlayMaker.ShowCommentsInGraphView", defaultValue: true);
			ShowStateLabelsInGameView = EditorPrefs.GetBool(EditorPrefStrings.ShowStateLabelsInGameView, defaultValue: true);
			ShowStateLabelsInBuild = EditorPrefs.GetBool(EditorPrefStrings.ShowStateLabelsInBuild, defaultValue: false);
			DrawPlaymakerGizmos = EditorPrefs.GetBool("PlayMaker.DrawPlaymakerGizmos", defaultValue: true);
			DrawPlaymakerGizmoInHierarchy = EditorPrefs.GetBool("PlayMaker.DrawPlaymakerGizmoInHierarchy", defaultValue: true);
			ShowEditWhileRunningWarning = EditorPrefs.GetBool("PlayMaker.ShowEditWhileRunningWarning", defaultValue: true);
			ShowSelectedGameObjectLabel = EditorPrefs.GetBool("PlayMaker.ShowSelectedGameObjectLabel", defaultValue: true);
			ShowSelectedFsmLabel = EditorPrefs.GetBool("PlayMaker.ShowSelectedFsmLabel", defaultValue: true);
			ShowStateDescription = EditorPrefs.GetBool("PlayMaker.ShowStateDescription", defaultValue: true);
			DebugActionParameters = EditorPrefs.GetBool("PlayMaker.DebugActionParameters", defaultValue: false);
			HideUnusedEvents = EditorPrefs.GetBool("PlayMaker.HideUnusedEvents", defaultValue: false);
			ShowActionPreview = EditorPrefs.GetBool("PlayMaker.ShowActionPreview", defaultValue: true);
			ShowTemplatePreview = EditorPrefs.GetBool("PlayMaker.ShowTemplatePreview", defaultValue: true);
			SelectedActionCategory = EditorPrefs.GetInt("PlayMaker.SelectedActionCategory", 0);
			SelectedTemplateCategory = EditorPrefs.GetInt("PlayMaker.SelectedTemplateCategory", 0);
			SelectFSMInGameView = EditorPrefs.GetBool("PlayMaker.SelectFSMInGameView", defaultValue: true);
			HideUnusedParams = EditorPrefs.GetBool("PlayMaker.HideUnusedParams", defaultValue: false);
			AutoAddPlayMakerGUI = EditorPrefs.GetBool("PlayMaker.AutoAddPlayMakerGUI", defaultValue: true);
			DimUnusedActionParameters = EditorPrefs.GetBool("PlayMaker.DimUnusedParameters", defaultValue: false);
			SelectNewVariables = EditorPrefs.GetBool("PlayMaker.SelectNewVariables", defaultValue: true);
			FsmBrowserShowFullPath = EditorPrefs.GetBool("PlayMaker.FsmBrowserShowFullPath", defaultValue: true);
			FsmBrowserShowDisabled = EditorPrefs.GetBool("PlayMaker.FsmBrowserShowDisabled", defaultValue: true);
			FsmBrowserShowPrefabs = EditorPrefs.GetBool("PlayMaker.FsmBrowserShowPrefabs", defaultValue: true);
			FsmBrowserHidePrefabsWhenPlaying = EditorPrefs.GetBool("PlayMaker.FsmBrowserHidePrefabsWhenPlaying", defaultValue: true);
			FsmBrowserShowAllStates = EditorPrefs.GetBool("PlayMaker.FsmBrowserShowAllStates", defaultValue: true);
			FsmBrowserShowEnabledCheckboxes = EditorPrefs.GetBool("PlayMaker.FsmBrowserShowEnabledCheckboxes", defaultValue: false);
			EnableDebugFlow = EditorPrefs.GetBool("PlayMaker.EnableDebugFlow", defaultValue: true);
			EnableTransitionEffects = EditorPrefs.GetBool("PlayMaker.EnableTransitionEffects", defaultValue: true);
			AutoRefreshActionUsage = EditorPrefs.GetBool("PlayMaker.AutoRefreshActionUsage", defaultValue: true);
			ShowUsedActionsOnly = EditorPrefs.GetBool("PlayMaker.ShowUsedActionsOnly", defaultValue: false);
			HideUnusedPools = EditorPrefs.GetBool("PlayMaker.HideUnusedPools", defaultValue: false);
			DisablePoolBrowserWhenPlaying = EditorPrefs.GetBool("PlayMaker.DisablePoolBrowserWhenPlaying", defaultValue: false);
			ValidateSettings();
			ApplySettings();
			SaveSettings();
		}

		public static void EnableAllErrorChecks()
		{
			EnableRealtimeErrorChecker = true;
			DisableErrorCheckerWhenPlaying = true;
			CheckForRequiredComponent = true;
			CheckForRequiredField = true;
			CheckForTransitionMissingEvent = true;
			CheckForTransitionMissingTarget = true;
			CheckForDuplicateTransitionEvent = true;
			CheckForTransitionHiddenByGlobalTransition = true;
			CheckForMouseEventErrors = true;
			CheckForCollisionEventErrors = true;
			CheckForEventNotUsed = true;
			CheckForPrefabRestrictions = true;
			CheckForObsoleteActions = true;
			CheckForMissingActions = true;
			CheckForNetworkSetupErrors = true;
			SaveSettings();
		}

		private static void ValidateSettings()
		{
			if (string.IsNullOrEmpty(NewStateName) || StateMaxWidth == 0)
			{
				Debug.LogWarning(Strings.FsmEditorSettings_Preferences_Reset);
				ResetDefaults();
			}
			EdgeScrollSpeed = Mathf.Clamp(EdgeScrollSpeed, 0.1f, 10f);
			InspectorColorsAlpha = Mathf.Clamp(InspectorColorsAlpha, 0f, 1f);
			ErrorCheckTimeslice = Mathf.Clamp(ErrorCheckTimeslice, 1, 10000);
			ActionUsageTimeslice = Mathf.Clamp(ActionUsageTimeslice, 1, 10000);
		}

		public static void ApplySettings()
		{
			PixelCache.DebugArea = DebugPixelCaching;
			FsmDebugger.Instance.StepMode = DebuggerStepMode;
			FsmLog.MirrorDebugLog = MirrorDebugLog;
			FsmLog.LoggingEnabled = EnableLogging;
			FsmLog.EnableDebugFlow = EnableDebugFlow;
			Fsm.BreakpointsEnabled = BreakpointsEnabled;
			PlayMakerFSM.DrawGizmos = DrawPlaymakerGizmos;
			PlayMakerGUI.EnableStateLabels = ShowStateLabelsInGameView;
			PlayMakerGUI.EnableStateLabelsInBuild = ShowStateLabelsInBuild;
			SetCulture(selectedCulture);
			SetTheme(selectedTheme);
			if (FsmEditor.Instance != null)
			{
				FsmEditor.GraphView.ApplySettings();
				FsmEditor.RepaintAll();
			}
		}

		public static int PackColorIntoInt(Color color)
		{
			int num = (int)(color.r * 255f);
			int num2 = (int)(color.g * 255f);
			int num3 = (int)(color.b * 255f);
			return (num << 16) | (num2 << 8) | num3;
		}

		public static Color UnpackColorFromInt(int packedValue)
		{
			int num = packedValue >> 16;
			int num2 = (packedValue >> 8) & 0xFF;
			int num3 = packedValue & 0xFF;
			return new Color((float)num / 255f, (float)num2 / 255f, (float)num3 / 255f, 1f);
		}
	}
}
