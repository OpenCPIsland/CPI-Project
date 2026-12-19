using System.ComponentModel;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	internal static class DebugToolbar
	{
		public static void OnGUI(Rect area)
		{
			GUILayout.BeginArea(area);
			GUILayout.BeginHorizontal(FsmEditorStyles.ToolbarBottom);
			DoDebugControls(area);
			GUILayout.Space(10f);
			DoPlaybackControls(area);
			GUILayout.Space(10f);
			DoDebugFlowControls();
			GUILayout.EndHorizontal();
			GUILayout.EndArea();
		}

		[Localizable(false)]
		private static void DoDebugControls(Rect area)
		{
			int num = FsmErrorChecker.CountAllErrors();
			string text = Strings.DebugToolbar_No_errors;
			if (num > 0)
			{
				text = $"{num} {((num > 1) ? Strings.DebugToolbar_Label_Errors : Strings.DebugToolbar_Label_Error)}";
			}
			FsmEditorContent.DebugToolbarErrorCount.text = text;
			if (GUILayout.Button(FsmEditorContent.DebugToolbarErrorCount, FsmEditorStyles.ErrorCount))
			{
				FsmEditor.OpenErrorWindow();
				GUIUtility.ExitGUI();
			}
			if (Event.current.type == EventType.Repaint)
			{
				Rect lastRect = GUILayoutUtility.GetLastRect();
				HighlighterHelper.FromRectInArea(area, lastRect, "Error Count");
				lastRect.x += 4f;
				lastRect.y += (FsmEditorStyles.UsingFlatStyle ? 3 : 2);
				float width = (lastRect.height = 14f);
				lastRect.width = width;
				GUIHelpers.DrawTexture(lastRect, (num > 0) ? FsmEditorStyles.Errors : FsmEditorStyles.NoErrors, Color.white);
			}
			if (ActionReport.InfoCount > 0 && GUILayout.Button(FsmEditorContent.EditorLogButton, EditorStyles.toolbarButton))
			{
				FsmEditor.OpenReportWindow();
			}
			GUILayout.Space(10f);
			if (GUILayout.Button(FsmEditorContent.DebugToolbarDebug, EditorStyles.toolbarDropDown))
			{
				DoDebugMenu();
			}
			HighlighterHelper.FromGUILayoutInArea(area, "Debug Menu");
		}

		private static void DoPlaybackControls(Rect area)
		{
			GUIHelpers.BeginGuiContentColor((!FsmEditorStyles.UsingProSkin()) ? Color.black : EditorStyles.label.normal.textColor);
			GUILayout.BeginHorizontal();
			EditorGUI.BeginChangeCheck();
			bool isPlaying = GUILayout.Toggle(EditorApplication.isPlayingOrWillChangePlaymode, FsmEditorContent.Play, EditorStyles.toolbarButton, GUILayout.MaxWidth(40f));
			if (EditorGUI.EndChangeCheck())
			{
				EditorApplication.isPlaying = isPlaying;
			}
			EditorGUI.BeginChangeCheck();
			bool isPaused = GUILayout.Toggle(EditorApplication.isPaused, FsmEditorContent.Pause, EditorStyles.toolbarButton, GUILayout.MaxWidth(40f));
			if (EditorGUI.EndChangeCheck())
			{
				EditorApplication.isPaused = isPaused;
			}
			if (GUILayout.Button(FsmEditorContent.Step, EditorStyles.toolbarButton, GUILayout.MaxWidth(40f)))
			{
				FsmDebugger.Instance.Step();
				GUIUtility.ExitGUI();
			}
			GUILayout.EndHorizontal();
			HighlighterHelper.FromGUILayoutInArea(area, "Play Controls");
			GUIHelpers.EndGuiContentColor();
		}

		private static void DoDebugFlowControls()
		{
			if (GameStateTracker.CurrentState == GameState.Stopped)
			{
				GUILayout.FlexibleSpace();
			}
			else if (DebugFlow.Active)
			{
				GUIHelpers.BeginGuiContentColor(Color.yellow);
				GUILayout.Label(Labels.FormatTime(DebugFlow.CurrentDebugTime), EditorStyles.toolbarButton);
				GUIHelpers.EndGuiContentColor();
				GUILayout.Space(10f);
				if (GUILayout.Button(FsmEditorContent.DebugToolbarPrev, EditorStyles.toolbarButton))
				{
					DebugFlow.SelectPrevTransition();
				}
				if (GUILayout.Button(FsmEditorContent.DebugToolbarNext, EditorStyles.toolbarButton))
				{
					DebugFlow.SelectNextTransition();
				}
				GUILayout.FlexibleSpace();
				if (GUILayout.Button(Strings.DebugToolbar_Button_Open_Log, EditorStyles.toolbarButton))
				{
					FsmEditor.OpenFsmLogWindow();
					GUIUtility.ExitGUI();
				}
			}
			else
			{
				GUILayout.FlexibleSpace();
				if (GUILayout.Button(Strings.DebugToolbar_Button_Open_Log, EditorStyles.toolbarButton))
				{
					FsmEditor.OpenFsmLogWindow();
					GUIUtility.ExitGUI();
				}
			}
		}

		private static void DoDebugMenu()
		{
			GenericMenu genericMenu = new GenericMenu();
			genericMenu.AddItem(new GUIContent(Strings.Menu_Enable_Breakpoints), FsmEditorSettings.BreakpointsEnabled, ToggleEnableBreakpoints);
			genericMenu.AddItem(new GUIContent(Strings.Menu_Clear_Breakpoints), on: false, EditorCommands.ClearBreakpoints);
			genericMenu.AddSeparator("");
			genericMenu.AddItem(new GUIContent(Strings.Menu_Show_State_Labels_in_Game_View), FsmEditorSettings.ShowStateLabelsInGameView, ToggleShowStateLabels);
			genericMenu.AddItem(new GUIContent(Strings.Menu_Show_State_Loop_Counts), FsmEditorSettings.ShowStateLoopCounts, ToggleShowStateLoopCounts);
			genericMenu.AddSeparator("");
			genericMenu.AddItem(new GUIContent(Strings.Menu_Step_Single_Frame), FsmDebugger.Instance.StepMode == FsmDebugger.FsmStepMode.StepFrame, SetDebuggerStepFrame);
			genericMenu.AddItem(new GUIContent(Strings.Menu_Step_To_Next_State_Change_in_this_FSM), FsmDebugger.Instance.StepMode == FsmDebugger.FsmStepMode.StepToStateChange, SetDebuggerStepToStateChange);
			genericMenu.AddItem(new GUIContent(Strings.Menu_Step_To_Next_State_Change_in_any_FSM), FsmDebugger.Instance.StepMode == FsmDebugger.FsmStepMode.StepToAnyStateChange, SetDebuggerStepToAnyStateChange);
			genericMenu.AddSeparator("");
			genericMenu.AddItem(new GUIContent(Strings.Menu_Open_Log_Window), on: false, FsmEditor.OpenFsmLogWindow);
			genericMenu.AddItem(new GUIContent(Strings.Menu_Enable_Logging), FsmLog.LoggingEnabled, EditorCommands.ToggleLogging);
			genericMenu.ShowAsContext();
		}

		private static void ToggleShowStateLoopCounts()
		{
			FsmEditorSettings.ShowStateLoopCounts = !FsmEditorSettings.ShowStateLoopCounts;
			FsmEditorSettings.SaveSettings();
		}

		private static void ToggleEnableBreakpoints()
		{
			FsmEditorSettings.BreakpointsEnabled = !FsmEditorSettings.BreakpointsEnabled;
			Fsm.BreakpointsEnabled = FsmEditorSettings.BreakpointsEnabled;
			FsmEditorSettings.SaveSettings();
		}

		private static void ToggleShowStateLabels()
		{
			FsmEditorSettings.ShowStateLabelsInGameView = !FsmEditorSettings.ShowStateLabelsInGameView;
			FsmEditorSettings.ApplySettings();
			FsmEditorSettings.SaveSettings();
		}

		private static void SaveStepMode()
		{
			FsmEditorSettings.DebuggerStepMode = FsmDebugger.Instance.StepMode;
			FsmEditorSettings.SaveSettings();
		}

		private static void SetDebuggerStepFrame()
		{
			FsmDebugger.Instance.StepMode = FsmDebugger.FsmStepMode.StepFrame;
			SaveStepMode();
		}

		private static void SetDebuggerStepToStateChange()
		{
			FsmDebugger.Instance.StepMode = FsmDebugger.FsmStepMode.StepToStateChange;
			SaveStepMode();
		}

		private static void SetDebuggerStepToAnyStateChange()
		{
			FsmDebugger.Instance.StepMode = FsmDebugger.FsmStepMode.StepToAnyStateChange;
			SaveStepMode();
		}
	}
}
