using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class ErrorSelector : BaseEditorWindow
	{
		[SerializeField]
		private bool filterByFsm;

		private List<FsmError> allErrors;

		private Vector2 scrollPosition;

		private FsmError selectedError;

		public override void Initialize()
		{
			isToolWindow = true;
			minSize = new Vector2(200f, 100f);
			Refresh();
			FsmErrorChecker.OnChanged = (Action)Delegate.Combine(FsmErrorChecker.OnChanged, new Action(Refresh));
		}

		[UsedImplicitly]
		private void OnDisable()
		{
			FsmErrorChecker.OnChanged = (Action)Delegate.Remove(FsmErrorChecker.OnChanged, new Action(Refresh));
		}

		public override void InitWindowTitle()
		{
			SetTitle(Strings.ErrorSelector_Title);
		}

		public void Refresh()
		{
			allErrors = new List<FsmError>(FsmErrorChecker.GetErrors());
			allErrors.Sort();
		}

		public void OnHierarchyChange()
		{
			Refresh();
		}

		public override void DoGUI()
		{
			DoToolbar();
			DoErrorHierarchyGUI();
			DoBottomPanel();
		}

		private void DoToolbar()
		{
			EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
			if (GUILayout.Button(Strings.ErrorSelector_Refresh, EditorStyles.toolbarButton))
			{
				FsmErrorChecker.Refresh();
			}
			GUILayout.FlexibleSpace();
			filterByFsm = GUILayout.Toggle(filterByFsm, new GUIContent(Strings.ErrorSelector_Filter_Selected_FSM_Only, Strings.ErrorSelector_Filter_Selected_FSM), EditorStyles.toolbarButton);
			GUILayout.Space(5f);
			if (FsmEditorGUILayout.ToolbarSettingsButton())
			{
				GenerateSettingsMenu().ShowAsContext();
			}
			EditorGUILayout.EndHorizontal();
		}

		private void DoErrorHierarchyGUI()
		{
			if (allErrors == null)
			{
				GUILayout.FlexibleSpace();
				return;
			}
			scrollPosition = GUILayout.BeginScrollView(scrollPosition);
			GUILayout.BeginVertical();
			foreach (FsmError allError in allErrors)
			{
				if (allError != null && allError.Fsm != null && !(allError.Fsm.OwnerObject == null) && (!filterByFsm || allError.Fsm == FsmEditor.SelectedFsm))
				{
					GUIStyle style = FsmEditorStyles.ErrorTitle;
					GUIStyle style2 = FsmEditorStyles.ErrorLine;
					if (selectedError == allError)
					{
						style = FsmEditorStyles.ErrorTitleSelected;
						style2 = FsmEditorStyles.ErrorLineSelected;
					}
					FsmEditorGUILayout.LightDivider();
					if (GUILayout.Button(allError.GetPath(), style) || GUILayout.Button(allError.ErrorString, style2))
					{
						selectedError = allError;
						GotoError(selectedError);
					}
				}
			}
			GUILayout.EndVertical();
			EditorGUIUtility.AddCursorRect(GUILayoutUtility.GetLastRect(), MouseCursor.Link);
			GUILayout.EndScrollView();
		}

		private static void DoBottomPanel()
		{
			GUILayout.BeginHorizontal(FsmEditorStyles.ToolbarBottom);
			string text = string.Format(Strings.ErrorSelector_Setup_Errors, FsmErrorChecker.CountSetupErrors());
			if (FsmErrorChecker.CheckingForErrors)
			{
				EditorGUI.ProgressBar(GUILayoutUtility.GetRect(GUIContent.none, EditorStyles.label, GUILayout.Width(150f)), FsmErrorChecker.CheckingForErrorsProgress, text);
			}
			else
			{
				GUILayout.Label(text, GUILayout.Width(150f));
			}
			GUILayout.Space(20f);
			GUILayout.Label(string.Format(Strings.ErrorSelector_Runtime_Errors, FsmErrorChecker.CountRuntimeErrors()));
			GUILayout.FlexibleSpace();
			GUILayout.Label(string.Format(Strings.ErrorSelector_Total_Errors, FsmErrorChecker.CountAllErrors()));
			GUILayout.EndHorizontal();
		}

		private static void GotoError(FsmError error)
		{
			if (error == null || error.Fsm == null)
			{
				return;
			}
			FsmEditor.SelectFsm(error.Fsm);
			if (error.State != null)
			{
				FsmEditor.SelectState(error.State, frameState: true);
				if (error.Action != null)
				{
					FsmEditor.SelectAction(error.Action);
					FsmEditor.Repaint(instant: true);
				}
			}
		}

		private static GenericMenu GenerateSettingsMenu()
		{
			GenericMenu genericMenu = new GenericMenu();
			genericMenu.AddItem(new GUIContent(Strings.Menu_Enable_Real_Time_Error_Checker), FsmEditorSettings.EnableRealtimeErrorChecker, () =>
			{
				ToggleSetting(ref FsmEditorSettings.EnableRealtimeErrorChecker);
			});
			genericMenu.AddItem(new GUIContent(Strings.Menu_Disable_Error_Checker_When_Game_Is_Playing), FsmEditorSettings.DisableErrorCheckerWhenPlaying, () =>
			{
				ToggleSetting(ref FsmEditorSettings.DisableErrorCheckerWhenPlaying);
			});
			genericMenu.AddSeparator("");
			genericMenu.AddItem(new GUIContent(Strings.Menu_Check_for_Required_Components), FsmEditorSettings.CheckForRequiredComponent, () =>
			{
				ToggleSetting(ref FsmEditorSettings.CheckForRequiredComponent);
			});
			genericMenu.AddItem(new GUIContent(Strings.Menu_Check_for_Required_Action_Fields), FsmEditorSettings.CheckForRequiredField, () =>
			{
				ToggleSetting(ref FsmEditorSettings.CheckForRequiredField);
			});
			genericMenu.AddItem(new GUIContent(Strings.Menu_Check_for_Events_Not_Used_by_Target_FSM), FsmEditorSettings.CheckForEventNotUsed, () =>
			{
				ToggleSetting(ref FsmEditorSettings.CheckForEventNotUsed);
			});
			genericMenu.AddItem(new GUIContent(Strings.Menu_Check_for_Transitions_Missing_Events), FsmEditorSettings.CheckForTransitionMissingEvent, () =>
			{
				ToggleSetting(ref FsmEditorSettings.CheckForTransitionMissingEvent);
			});
			genericMenu.AddItem(new GUIContent(Strings.Menu_Check_for_Transitions_Missing_Targets), FsmEditorSettings.CheckForTransitionMissingTarget, () =>
			{
				ToggleSetting(ref FsmEditorSettings.CheckForTransitionMissingTarget);
			});
			genericMenu.AddItem(new GUIContent(Strings.Menu_Check_for_Duplicate_Transition_Events), FsmEditorSettings.CheckForDuplicateTransitionEvent, () =>
			{
				ToggleSetting(ref FsmEditorSettings.CheckForDuplicateTransitionEvent);
			});
			genericMenu.AddItem(new GUIContent("Check for Local Transitions Hidden By Global Transitions."), FsmEditorSettings.CheckForTransitionHiddenByGlobalTransition, () =>
			{
				ToggleSetting(ref FsmEditorSettings.CheckForTransitionHiddenByGlobalTransition);
			});
			genericMenu.AddItem(new GUIContent(Strings.Menu_Check_for_Setup_Errors_With_Mouse_Events), FsmEditorSettings.CheckForMouseEventErrors, () =>
			{
				ToggleSetting(ref FsmEditorSettings.CheckForMouseEventErrors);
			});
			genericMenu.AddItem(new GUIContent(Strings.Menu_Check_for_Setup_Errors_With_Collision_Events), FsmEditorSettings.CheckForCollisionEventErrors, () =>
			{
				ToggleSetting(ref FsmEditorSettings.CheckForCollisionEventErrors);
			});
			genericMenu.AddItem(new GUIContent(Strings.Menu_Check_for_Prefab_Restrictions), FsmEditorSettings.CheckForPrefabRestrictions, () =>
			{
				ToggleSetting(ref FsmEditorSettings.CheckForPrefabRestrictions);
			});
			genericMenu.AddItem(new GUIContent(Strings.Menu_Check_for_Obsolete_Actions), FsmEditorSettings.CheckForObsoleteActions, () =>
			{
				ToggleSetting(ref FsmEditorSettings.CheckForObsoleteActions);
			});
			genericMenu.AddItem(new GUIContent(Strings.Menu_Check_for_Missing_Actions), FsmEditorSettings.CheckForMissingActions, () =>
			{
				ToggleSetting(ref FsmEditorSettings.CheckForMissingActions);
			});
			genericMenu.AddSeparator("");
			genericMenu.AddItem(new GUIContent("Enable All Checks"), on: false, FsmEditorSettings.EnableAllErrorChecks);
			return genericMenu;
		}

		private static void ToggleSetting(ref bool setting)
		{
			setting = !setting;
			SaveSettings();
		}

		private static void SaveSettings()
		{
			FsmEditorSettings.SaveSettings();
			FsmErrorChecker.Refresh();
		}
	}
}
