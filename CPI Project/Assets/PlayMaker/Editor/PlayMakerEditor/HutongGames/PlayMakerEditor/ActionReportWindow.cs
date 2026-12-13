using System;
using System.Collections.Generic;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class ActionReportWindow : BaseEditorWindow
	{

		private Fsm currentFSM;

		private FsmState currentState;

		private FsmStateAction currentAction;

		private readonly string[] sortOptions = new string[2]
		{
			Strings.ActionReportWindow_Sort_By_FSM,
			Strings.ActionReportWindow_Sort_By_Action
		};

		private Vector2 scrollPosition;

		private readonly GUIContent label = new GUIContent();

		public override void Initialize()
		{
			needsMainEditor = true;
		}

		public override void InitWindowTitle()
		{
			SetTitle(Strings.ActionReportWindow_Title);
		}

		public override void DoGUI()
		{
			if (EditorApplication.isCompiling)
			{
				GUI.enabled = false;
			}
			FsmEditorStyles.Init();
			DoToolbar();
			scrollPosition = GUILayout.BeginScrollView(scrollPosition);
			if (FsmEditorSettings.ShowHints)
			{
				GUILayout.Box(Strings.ActionReportWindow_Description, FsmEditorStyles.HintBox);
			}
			switch (FsmEditorSettings.ConsoleActionReportSortOptionIndex)
			{
			case 0:
				DoSortedByFSM();
				break;
			case 1:
				DoSortedByAction();
				break;
			}
			if (ActionReport.ActionReportList.Count == 0)
			{
				GUILayout.Label(Strings.ActionReportWindow_No_warnings_or_errors___);
			}
			Spacer();
			Spacer();
			FsmEditorGUILayout.LightDivider();
			GUILayout.FlexibleSpace();
			EditorGUILayout.HelpBox("NOTE: This window shows reports after loading a scene. Reload the scene to show the report again. Saving the scene saves any changes made while loading, so, most of the time, you will not see the same report when re-loading after you saved the scene. If anything in the report is unexpected or needs further investigation do not save the scene!", MessageType.Info);
			GUILayout.EndScrollView();
		}

		private void DoToolbar()
		{
			GUILayout.BeginHorizontal(EditorStyles.toolbar);
			EditorGUI.BeginChangeCheck();
			FsmEditorSettings.ConsoleActionReportSortOptionIndex = EditorGUILayout.Popup(FsmEditorSettings.ConsoleActionReportSortOptionIndex, sortOptions, EditorStyles.toolbarPopup);
			if (EditorGUI.EndChangeCheck())
			{
				FsmEditorSettings.SaveSettings();
			}
			GUILayout.FlexibleSpace();
			GUILayout.EndHorizontal();
		}

		private void DoSortedByFSM()
		{
			currentFSM = null;
			currentState = null;
			currentAction = null;
			foreach (ActionReport actionReport in ActionReport.ActionReportList)
			{
				if (actionReport.fsm == null || actionReport.state == null || actionReport.action == null)
				{
					continue;
				}
				if (actionReport.fsm != currentFSM)
				{
					currentFSM = actionReport.fsm;
					FsmEditorGUILayout.Divider();
					label.text = Labels.GetFullFsmLabel(actionReport.fsm);
					label.tooltip = "Select: " + label.text;
					if (GUILayout.Button(label, EditorStyles.boldLabel))
					{
						SelectReport(actionReport);
						break;
					}
					EditorGUIUtility.AddCursorRect(GUILayoutUtility.GetLastRect(), MouseCursor.Link);
				}
				if (actionReport.state != currentState)
				{
					currentState = actionReport.state;
					Spacer();
					label.text = "  " + actionReport.state.Name;
					label.tooltip = "Select State: " + actionReport.state.Name;
					if (GUILayout.Button(label, EditorStyles.boldLabel))
					{
						SelectReport(actionReport);
						break;
					}
					EditorGUIUtility.AddCursorRect(GUILayoutUtility.GetLastRect(), MouseCursor.Link);
				}
				if (actionReport.action != currentAction)
				{
					currentAction = actionReport.action;
					Spacer();
					string actionLabel = Labels.GetActionLabel(actionReport.action);
					label.text = "    " + actionLabel;
					label.tooltip = "Select Action: " + actionLabel;
					if (GUILayout.Button(label, EditorStyles.boldLabel))
					{
						SelectReport(actionReport);
						break;
					}
					EditorGUIUtility.AddCursorRect(GUILayoutUtility.GetLastRect(), MouseCursor.Link);
				}
				DoReportLine("    ", actionReport);
			}
		}

		private void DoSortedByAction()
		{
			List<Type> list = new List<Type>();
			foreach (ActionReport actionReport in ActionReport.ActionReportList)
			{
				Type type = actionReport.action.GetType();
				if (!list.Contains(type))
				{
					list.Add(type);
				}
			}
			currentAction = null;
			foreach (Type item in list)
			{
				FsmEditorGUILayout.LightDivider();
				GUILayout.Label(Labels.GetActionLabel(item), EditorStyles.boldLabel);
				currentFSM = null;
				currentState = null;
				List<FsmState> list2 = new List<FsmState>();
				List<ActionReport> list3 = new List<ActionReport>();
				List<string> list4 = new List<string>();
				Spacer();
				GUILayout.Label("  Action Changes", EditorStyles.boldLabel);
				foreach (ActionReport actionReport2 in ActionReport.ActionReportList)
				{
					if (actionReport2.action.GetType() == item)
					{
						if (!list2.Contains(actionReport2.state))
						{
							list3.Add(actionReport2);
							list2.Add(actionReport2.state);
						}
						if (!list4.Contains(actionReport2.logText))
						{
							DoReportLine("  ", actionReport2);
							list4.Add(actionReport2.logText);
						}
					}
				}
				Spacer();
				GUILayout.Label("  Used In States", EditorStyles.boldLabel);
				foreach (ActionReport item2 in list3)
				{
					if (item2.state != null && item2.fsm != null)
					{
						if (GUILayout.Button("  " + Labels.GetFullStateLabel(item2.state), EditorStyles.label))
						{
							SelectReport(item2);
							return;
						}
						EditorGUIUtility.AddCursorRect(GUILayoutUtility.GetLastRect(), MouseCursor.Link);
					}
				}
			}
		}

		private static void DoReportLine(string prefix, ActionReport report)
		{
			if (report.isError)
			{
				GUILayout.Box(prefix + report.logText, FsmEditorStyles.ErrorBox);
			}
			else
			{
				GUILayout.Label(prefix + report.logText);
			}
		}

		private static void SelectReport(ActionReport report)
		{
			FsmEditor.SelectFsm(report.fsm);
			FsmEditor.SelectState(report.state, frameState: true);
			FsmEditor.SelectAction(report.state, report.actionIndex);
		}

		private void Spacer()
		{
			GUILayout.Space(5f);
		}
	}
}
