using System;
using System.Collections.Generic;
using System.ComponentModel;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public static class EditorCommands
	{
		public static void OpenPreferences()
		{
			FsmEditor.Inspector.SetMode(InspectorMode.Preferences);
		}

		public static void OpenPreferences(object userdata)
		{
			FsmEditorSettings.Categories category = (FsmEditorSettings.Categories)userdata;
			FsmEditor.Inspector.SetMode(InspectorMode.Preferences);
			FsmEditorSettings.SetCategory(category);
		}

		public static void ToggleLogging()
		{
			FsmEditorSettings.EnableLogging = !FsmEditorSettings.EnableLogging;
			FsmLog.LoggingEnabled = FsmEditorSettings.EnableLogging;
			FsmEditorSettings.SaveSettings();
		}

		public static void Cancel()
		{
		}

		public static void SelectState(object userdata)
		{
			if (userdata is FsmState state)
			{
				if (FsmEditor.IsOpen)
				{
					FsmEditor.SelectState(state, frameState: true);
				}
				else
				{
					FsmEditor.Open(state);
				}
			}
		}

		public static void SelectFsm(object userdata)
		{
			FsmEditor.SelectFsm((Fsm)userdata);
		}

		public static FsmState AddState(Vector2 position)
		{
			if (!FsmEditor.DisconnectCheck())
			{
				return null;
			}
			return FsmEditor.GraphView.AddState(position);
		}

		public static bool RenameState(FsmState state, string newName)
		{
			if (state == null)
			{
				return false;
			}
			if (state.Name == newName)
			{
				return true;
			}
			string text = FsmEditor.SelectedFsm.ValidateNewStateName(state, newName);
			if (text != "")
			{
				EditorUtility.DisplayDialog(Strings.Error_Cannot_Rename_State, text, Strings.OK);
				return false;
			}
			FsmEditor.RecordUndo(Strings.Command_Rename_State);
			FsmEditor.SelectedFsm.RenameState(state, newName);
			FsmEditor.Selection.Update();
			FsmEditor.GraphView.UpdateStateSize(state);
			FsmEditor.SetFsmDirty(errorCheck: true);
			return true;
		}

		public static FsmStateAction AddAction(FsmState state, Type actionType)
		{
			if (!FsmEditor.DisconnectCheck())
			{
				return null;
			}
			FsmEditor.RecordUndo(Strings.Command_Add_Action);
			FsmStateAction fsmStateAction = state.AddAction(actionType);
			fsmStateAction.InitEditor(state.Fsm);
			ActionSelector.AddActionToRecent(actionType);
			FsmEditor.UpdateActionUsage();
			return fsmStateAction;
		}

		public static FsmStateAction AddRunFsmActionToState(FsmState state, FsmTemplate template)
		{
			if (!FsmEditor.DisconnectCheck())
			{
				return null;
			}
			FsmStateAction fsmStateAction = AddAction(state, Actions.GetRunFsmAction());
			Actions.SetRunFsmActionTemplate(fsmStateAction, template);
			FsmEditor.SelectState(state, frameState: false);
			return fsmStateAction;
		}

		public static FsmStateAction InsertAction(FsmState state, Type actionType, FsmStateAction beforeAction)
		{
			if (!FsmEditor.DisconnectCheck())
			{
				return null;
			}
			FsmEditor.RecordUndo(Strings.Command_Add_Action);
			FsmStateAction result = state.InsertAction(actionType, beforeAction);
			ActionSelector.AddActionToRecent(actionType);
			FsmEditor.UpdateActionUsage();
			return result;
		}

		public static void CutStateSelection()
		{
			if (FsmEditor.DisconnectCheck())
			{
				FsmEditor.Clipboard.CopyStates(FsmEditor.SelectedFsm, FsmEditor.SelectedStates);
				DeleteMultiSelection();
			}
		}

		public static void CopyStateSelection()
		{
			FsmEditor.Clipboard.CopyStates(FsmEditor.SelectedFsm, FsmEditor.SelectedStates);
		}

		public static void CopyFsm()
		{
			FsmEditor.Clipboard.CopyFsm(FsmEditor.SelectedFsm);
		}

		public static void PasteFsm()
		{
			FsmEditor.SelectFsm(FsmEditor.Clipboard.PasteFsmToSelected());
		}

		public static void SaveFsmAsTemplate()
		{
			FsmTemplate fsmTemplate = EditFsmTemplate.SaveFsmAsNewTemplate(FsmEditor.SelectedFsm);
			if (fsmTemplate != null && FsmEditor.SelectedFsmComponent != null && Dialogs.YesNoDialog(Strings.Dialog_Save_Template, Strings.Dialog_Use_Saved_Template_in_this_FSM))
			{
				FsmEditor.SelectedFsmComponent.UseTemplate(fsmTemplate);
				FsmEditor.Inspector.SetMode(InspectorMode.FsmInspector);
			}
		}

		public static void SaveSelectionAsTemplate()
		{
			EditFsmTemplate.SaveStatesAsNewTemplate(FsmEditor.SelectedFsm, FsmEditor.SelectedStates);
		}

		public static void AddTemplateToSelected(object userdata)
		{
			FsmEditor.SelectFsm(EditFsmTemplate.AddTemplateToSelected(userdata as FsmTemplate));
		}

		public static void AddFsmAndUseTemplateWithSelected(object userdata)
		{
			FsmBuilder.AddFsmToSelected(userdata as FsmTemplate);
		}

		public static void AddTemplate(object userdata)
		{
			FsmEditor.SelectFsm(EditFsmTemplate.AddTemplateToSelected(userdata as FsmTemplate));
		}

		public static void SelectAll()
		{
			SelectAllStates();
		}

		public static void SelectAllStates()
		{
			FsmEditor.Selection.SelectAllStates();
			FsmEditor.Repaint();
		}

		public static void PasteStates()
		{
			if (FsmEditor.DisconnectCheck())
			{
				PasteStates(FsmGraphView.GetViewCenter());
			}
		}

		public static void PasteStates(Vector2 position)
		{
			if (FsmEditor.Clipboard.CanPaste() && FsmEditor.DisconnectCheck())
			{
				FsmEditor.Selection.SelectStates(FsmEditor.Clipboard.PasteStates(FsmEditor.SelectedFsm, position));
				FsmEditor.Inspector.ResetView();
				FsmEditor.GraphView.UpdateGraphBounds();
			}
		}

		public static void PasteTemplate(Vector2 position)
		{
			if (FsmEditor.DisconnectCheck())
			{
				PasteTemplate(FsmEditor.SelectedTemplate, position);
			}
		}

		public static void PasteTemplate(FsmTemplate template, Vector2 position)
		{
			if (!(template == null) && FsmEditor.DisconnectCheck())
			{
				FsmEditor.Selection.SelectStates(FsmClipboard.PasteTemplate(FsmEditor.SelectedFsm, template, position));
				FsmEditor.UpdateViews();
			}
		}

		public static void PasteTemplate(object userdata)
		{
			FsmTemplate template = userdata as FsmTemplate;
			Vector2 viewCenter = FsmGraphView.GetViewCenter();
			viewCenter.x -= 100f;
			viewCenter.y -= 100f;
			PasteTemplate(template, viewCenter);
		}

		public static bool AddTransitionToSelectedState()
		{
			if (!FsmEditor.DisconnectCheck())
			{
				return false;
			}
			AddTransitionToState(FsmEditor.SelectedState);
			return true;
		}

		public static void AddTransitionToSelectedState(string eventName)
		{
			AddTransitionToState(FsmEditor.SelectedState, eventName);
		}

		public static void AddTransitionToState(FsmState state, string eventName = "")
		{
			if (FsmEditor.DisconnectCheck())
			{
				FsmEditor.RecordUndo(Strings.Command_Add_Transition);
				FsmTransition fsmTransition = state.AddTransition();
				fsmTransition.FsmEvent = FsmEvent.GetFsmEvent(eventName);
				FsmEditor.Selection.SelectTransition(fsmTransition);
				FsmEditor.GraphView.UpdateStateSize(FsmEditor.SelectedState);
				FsmEditor.UpdateFsmInfo();
				FsmEditor.SetFsmDirty(errorCheck: true);
			}
		}

		public static void MakeEventGlobal(string eventName)
		{
			EditPlayMakerGlobals.SetEventIsGlobal(FsmEvent.GetFsmEvent(eventName), isGlobal: true);
			FsmEditor.UpdateFsmInfo();
			FsmEditor.EventsManager.Reset();
		}

		public static FsmTransition AddGlobalTransitionToSelectedState()
		{
			if (!FsmEditor.DisconnectCheck())
			{
				return null;
			}
			return AddGlobalTransition(FsmEditor.SelectedState, null);
		}

		public static FsmTransition AddGlobalTransition(FsmState state, FsmEvent fsmEvent)
		{
			if (!FsmEditor.DisconnectCheck())
			{
				return null;
			}
			FsmEditor.RecordUndo(Strings.Command_Add_Global_Transition);
			FsmTransition result = state.AddGlobalTransition(fsmEvent);
			FsmEditor.GraphView.UpdateGraphBounds(keepViewPosition: true);
			FsmEditor.UpdateFsmInfo(state.Fsm);
			FsmEditor.SetFsmDirty(state.Fsm, errorCheck: true);
			return result;
		}

		public static void DeleteGlobalTransition(FsmTransition transition)
		{
			if (FsmEditor.DisconnectCheck())
			{
				FsmEditor.RecordUndo(Strings.Command_Delete_Global_Transition);
				FsmEditor.SelectedFsm.DeleteGlobalTransition(transition);
				FsmEditor.UpdateFsmInfo();
				FsmEditor.GraphView.UpdateStateSize(transition.ToState);
				FsmEditor.GraphView.UpdateGraphBounds(keepViewPosition: true);
				FsmEditor.SetFsmDirty(errorCheck: true);
				Keyboard.ResetFocus();
			}
		}

		public static void SetTransitionNewEvent(FsmTransition transition, string newEventName)
		{
			if (FsmEditor.DisconnectCheck())
			{
				FsmEvent fsmEvent = FsmEvent.GetFsmEvent(newEventName);
				FsmEditor.SelectedFsm.AddEvent(fsmEvent);
				FsmEditor.EventsManager.Reset();
				SetTransitionEvent(transition, fsmEvent);
			}
		}

		public static void SetTransitionEvent(FsmTransition transition, FsmEvent fsmEvent)
		{
			if (transition != null && FsmEditor.DisconnectCheck())
			{
				FsmEditor.RecordUndo(Strings.Command_Set_Transition_Event);
				transition.SetEvent(fsmEvent);
				FsmEditor.GraphView.UpdateStateSize(FsmEditor.SelectedState);
				FsmEditor.UpdateFsmInfo();
				FsmEditor.SetFsmDirty(errorCheck: true);
			}
		}

		public static void SetTransitionTarget(FsmTransition transition, string toState)
		{
			if (FsmEditor.DisconnectCheck())
			{
				FsmEditor.RecordUndo(Strings.Command_Set_Transition_Target);
				FsmEditor.SelectedFsm.SetTransitionTargetState(transition, toState);
				FsmEditor.UpdateFsmInfo();
				FsmEditor.SetFsmDirty(errorCheck: true);
			}
		}

		public static void DeleteSelectedTransition()
		{
			if (FsmEditor.DisconnectCheck())
			{
				DeleteTransition(FsmEditor.SelectedState, FsmEditor.SelectedTransition);
			}
		}

		public static void DeleteTransition(FsmState state, FsmTransition transition)
		{
			if (FsmEditor.DisconnectCheck() && state != null)
			{
				FsmEditor.RecordUndo(Strings.Menu_Delete_Transition);
				FsmEditor.SelectedState.DeleteTransition(transition);
				FsmEditor.GraphView.UpdateStateSize(state);
				FsmEditor.UpdateFsmInfo(state.Fsm);
				FsmEditor.SetFsmDirty(state.Fsm, errorCheck: true);
			}
		}

		public static void DeleteSelectedState()
		{
			if (Dialogs.AreYouSure(Strings.Command_Delete_State) && FsmEditor.DisconnectCheck())
			{
				FsmState selectedState = FsmEditor.SelectedState;
				FsmEditor.Selection.RemoveState(selectedState);
				FsmEditor.RecordUndo(Strings.Command_Delete_State);
				FsmEditor.SelectedFsm.DeleteState(selectedState);
				FsmEditor.GraphView.UpdateGraphSize();
				FsmEditor.UpdateActionUsage();
				FsmEditor.UpdateFsmInfo();
				FsmEditor.SetFsmDirty(errorCheck: true);
				FsmEditor.Selection.SelectState(null);
			}
		}

		public static void DeleteMultiSelection()
		{
			if (FsmEditor.DisconnectCheck())
			{
				FsmEditor.RecordUndo(Strings.Menu_GraphView_Delete_States);
				FsmEditor.SelectedFsm.DeleteStates(FsmEditor.SelectedStates);
				FsmEditor.Selection.DeselectAll();
				FsmEditor.GraphView.UpdateGraphSize();
				FsmEditor.UpdateActionUsage();
				FsmEditor.UpdateFsmInfo();
				FsmEditor.SetFsmDirty(errorCheck: true);
			}
		}

		public static void SetSelectedStateAsStartState()
		{
			if (FsmEditor.DisconnectCheck() && FsmEditor.SelectedState != null)
			{
				FsmEditor.RecordUndo(Strings.Command_Set_Start_State);
				FsmEditor.SelectedFsm.SetStartState(FsmEditor.SelectedState.Name);
				FsmEditor.SetFsmDirty(errorCheck: true);
			}
		}

		public static void SetStateColorIndex(object userdata)
		{
			if (FsmEditor.SelectedState != null)
			{
				FsmEditor.RecordUndo(Strings.Command_Set_State_Color);
				FsmEditor.SelectedState.SetColorIndex((int)userdata);
				FsmEditor.SetFsmDirty(errorCheck: false);
			}
		}

		public static void SetSelectedStatesColorIndex(object userdata)
		{
			FsmEditor.RecordUndo(Strings.Command_Set_Selected_States_Color);
			FsmEditor.SelectedFsm.SetStatesColorIndex(FsmEditor.SelectedStates, (int)userdata);
			FsmEditor.SetFsmDirty(errorCheck: false);
		}

		public static void SelectTransition(object userdata)
		{
			if (userdata is FsmTransition transition)
			{
				FsmEditor.Selection.SelectTransition(transition);
				FsmEditor.RepaintAll();
			}
		}

		public static void SetTransitionColorIndex(object userdata)
		{
			FsmEditor.RecordUndo(Strings.Command_Set_Transition_Color);
			FsmEditor.SelectedTransition.SetColorIndex((int)userdata);
			FsmEditor.SetFsmDirty(errorCheck: false);
		}

		public static void ToggleBreakpointOnSelectedState()
		{
			if (FsmEditor.SelectedState != null)
			{
				ToggleBreakpoint(FsmEditor.SelectedState);
			}
		}

		public static void SetTransitionLinkStyle(object userdata)
		{
			FsmGraphView.SetLinkStyle(FsmEditor.SelectedTransition, (FsmTransition.CustomLinkStyle)userdata);
		}

		public static void SetTransitionLinkConstraint(object userdata)
		{
			FsmGraphView.SetLinkConstraint(FsmEditor.SelectedTransition, (FsmTransition.CustomLinkConstraint)userdata);
		}

		public static void SetTransitionLinkTarget(object userdata)
		{
			FsmGraphView.SetLinkTarget(FsmEditor.SelectedTransition, (FsmTransition.CustomLinkTarget)userdata);
		}

		public static void MoveTransitionUp(object userdata)
		{
			if (userdata is FsmTransition transition && FsmEditor.DisconnectCheck())
			{
				FsmEditor.RecordUndo(Strings.Menu_Move_Transition_Up);
				FsmEditor.SelectedState.MoveTransitionUp(transition);
				FsmEditor.SetFsmDirty(errorCheck: true);
			}
		}

		public static void MoveTransitionDown(object userdata)
		{
			if (userdata is FsmTransition transition && FsmEditor.DisconnectCheck())
			{
				FsmEditor.RecordUndo(Strings.Menu_Move_Transition_Down);
				FsmEditor.SelectedState.MoveTransitionDown(transition);
				FsmEditor.SetFsmDirty(errorCheck: true);
			}
		}

		public static void AddExposedEvent(Fsm fsm, FsmEvent fsmEvent)
		{
			FsmEditor.RecordUndo("Set Inspector Flag");
			fsm.AddExposedEvent(fsmEvent);
			FsmEditor.SetFsmDirty(errorCheck: false);
		}

		public static void RemoveExposedEvent(Fsm fsm, FsmEvent fsmEvent)
		{
			FsmEditor.RecordUndo("Set Inspector Flag");
			fsm.RemoveExposedEvent(fsmEvent);
			FsmEditor.SetFsmDirty(errorCheck: false);
		}

		public static void AddOutputEvent(Fsm fsm, FsmEvent fsmEvent)
		{
			if (fsm != null && fsmEvent != null)
			{
				FsmEditor.RecordUndo("Event Is Output Setting");
				fsm.OutputEvents.Add(fsmEvent);
				FsmEditor.SetFsmDirty(errorCheck: true);
			}
		}

		public static void RemoveOutputEvent(Fsm fsm, FsmEvent fsmEvent)
		{
			if (fsm != null && fsmEvent != null)
			{
				FsmEditor.RecordUndo("Event Is Output Setting");
				fsm.OutputEvents.RemoveAll((FsmEvent e) => e.Name == fsmEvent.Name);
				FsmEditor.SetFsmDirty(errorCheck: true);
			}
		}

		public static FsmEvent AddEvent(string eventName)
		{
			if (!FsmEditor.DisconnectCheck())
			{
				return null;
			}
			FsmEditor.RecordUndo(Strings.Command_Add_Event);
			FsmEvent result = FsmEditor.SelectedFsm.AddEvent(eventName);
			FsmEditor.SetFsmDirty(errorCheck: true);
			GlobalEventsWindow.ResetView();
			return result;
		}

		public static void OpenWikiHelp()
		{
			OpenWikiPage(WikiPages.Home);
		}

		[Localizable(false)]
		public static void SearchWikiHelp(FsmStateAction action)
		{
			string text = Labels.NicifyVariableName(Labels.StripNamespace(action.ToString()));
			Application.OpenURL("https://hutonggames.fogbugz.com/default.asp?ixWiki=1&pg=pgSearchWiki&qWiki=title:" + text);
		}

		[Localizable(false)]
		public static void SearchWikiHelp(string topic)
		{
			Application.OpenURL("https://hutonggames.fogbugz.com/default.asp?ixWiki=1&pg=pgSearchWiki&qWiki=" + topic);
		}

		public static void OpenWikiPage(FsmStateAction action)
		{
			HelpUrlAttribute attribute = CustomAttributeHelpers.GetAttribute<HelpUrlAttribute>(action.GetType());
			if (attribute != null)
			{
				Application.OpenURL(attribute.Url);
			}
			else if (!OpenWikiPage(Labels.StripNamespace(action.ToString())))
			{
				SearchWikiHelp(action);
			}
		}

		public static bool OpenWikiPage(string topic)
		{
			int wikiPageNumber = DocHelpers.GetWikiPageNumber(topic);
			if (wikiPageNumber > 0)
			{
				OpenWikiPage(wikiPageNumber);
				return true;
			}
			return false;
		}

		[Localizable(false)]
		public static void OpenWikiPage(int page)
		{
			Application.OpenURL("https://hutonggames.fogbugz.com/default.asp?W" + page);
		}

		public static void OpenWikiPage(WikiPages page)
		{
			OpenWikiPage((int)page);
		}

		public static void OpenProductWebPage()
		{
			Application.OpenURL("http://hutonggames.com/");
		}

		public static void OpenOnlineStore()
		{
			Application.OpenURL("http://www.hutonggames.com/store.html");
		}

		public static void OpenAssetStorePage()
		{
			AssetStore.Open("http://u3d.as/content/hutong-games-llc/playmaker/1Az");
		}

		public static void RemoveFsmComponent()
		{
			if (!(FsmEditor.SelectedFsmComponent == null))
			{
				PlayMakerFSM selectedFsmComponent = FsmEditor.SelectedFsmComponent;
				FsmEditor.RemoveFromList(selectedFsmComponent);
				FsmEditor.SelectNone();
				Undo.SetCurrentGroupName("Remove FSM Component");
				Undo.DestroyObjectImmediate(selectedFsmComponent);
			}
		}

		public static void DeleteTemplate()
		{
			if (FsmEditor.SelectedTemplate != null && Dialogs.YesNoDialog(Strings.Command_DeleteTemplate))
			{
				AssetDatabase.DeleteAsset(AssetDatabase.GetAssetPath(FsmEditor.SelectedTemplate));
				Templates.InitList();
			}
		}

		public static void ToggleIsSequence(object userData)
		{
			ToggleIsSequence(userData as FsmState);
		}

		public static void ToggleIsSequence(FsmState state)
		{
			if (state != null && FsmEditor.DisconnectCheck())
			{
				FsmEditor.RecordUndo("Toggle Sequence");
				state.IsSequence = !state.IsSequence;
			}
		}

		public static void ToggleBreakpoint(FsmState state)
		{
			if (state != null)
			{
				FsmEditor.RecordUndo(Strings.Menu_GraphView_Toggle_Breakpoint);
				state.IsBreakpoint = !state.IsBreakpoint;
			}
		}

		public static void ClearBreakpoints()
		{
			FsmEditor.RecordUndo(Strings.Command_Clear_Breakpoints);
			FsmState[] states = FsmEditor.SelectedFsm.States;
			for (int i = 0; i < states.Length; i++)
			{
				states[i].IsBreakpoint = false;
			}
		}

		public static void ToggleAutoRefreshFsmInfo()
		{
			FsmEditorSettings.AutoRefreshFsmInfo = !FsmEditorSettings.AutoRefreshFsmInfo;
			FsmEditorSettings.SaveSettings();
		}

		public static void ToggleSelectNewVariables()
		{
			FsmEditorSettings.SelectNewVariables = !FsmEditorSettings.SelectNewVariables;
			FsmEditorSettings.SaveSettings();
		}

		public static void ToggleDebugVariables()
		{
			FsmEditorSettings.DebugVariables = !FsmEditorSettings.DebugVariables;
			FsmEditorSettings.SaveSettings();
		}

		public static void ChooseWatermark()
		{
			FsmEditor.Inspector.SetMode(InspectorMode.Watermarks);
		}

		public static void SaveScreenshot()
		{
			FsmEditor.GraphView.TakeScreenshot();
		}

		public static void ToggleShowHints()
		{
			FsmEditorSettings.ShowHints = !FsmEditorSettings.ShowHints;
			FsmEditorSettings.SaveSettings();
			FsmEditor.RepaintAll();
		}

		public static void UpdateGraphView()
		{
			FsmEditor.GraphView.UpdateStateSizes(FsmEditor.SelectedFsm);
			FsmEditor.GraphView.UpdateGraphBounds();
		}

		public static void AutoNameAction(FsmStateAction action)
		{
			if (action != null && FsmEditor.DisconnectCheck())
			{
				FsmEditor.RecordUndo("Auto Name Action");
				action.IsAutoNamed = !action.IsAutoNamed;
				action.Name = (action.IsAutoNamed ? action.AutoName() : null);
				FsmEditor.SaveActions();
				FsmEditor.SetFsmDirty();
			}
		}

		public static void OpenAction(FsmStateAction action, bool openState)
		{
			if (action != null)
			{
				action.IsOpen = openState;
				if (!Application.isPlaying)
				{
					FsmEditor.SaveActions(action.State, errorCheck: false, undo: false);
				}
			}
		}

		public static void OpenAllActions(FsmState state, bool openState)
		{
			FsmStateAction[] actions = state.Actions;
			for (int i = 0; i < actions.Length; i++)
			{
				actions[i].IsOpen = openState;
			}
			if (!Application.isPlaying)
			{
				FsmEditor.SaveActions(state, errorCheck: false);
			}
		}

		public static void EnableAction(FsmStateAction action, bool enabledState)
		{
			if (action != null)
			{
				FsmEditor.RecordUndo(Strings.Command_Enable_Action);
				action.Enabled = enabledState;
				FsmEditor.SaveActions(action.State);
			}
		}

		public static void EnableAllActions(FsmState state, bool enabledState)
		{
			FsmEditor.RecordUndo(Strings.Command_Enable_All_Actions);
			FsmStateAction[] actions = state.Actions;
			for (int i = 0; i < actions.Length; i++)
			{
				actions[i].Enabled = enabledState;
			}
			FsmEditor.SaveActions(state);
		}

		public static void ResetAction(FsmStateAction action)
		{
			if (action != null && FsmEditor.DisconnectCheck())
			{
				FsmEditor.RecordUndo(Strings.Command_Reset_Action);
				Keyboard.ResetFocus();
				action.BaseReset();
				action.Reset();
				FsmEditor.SaveActions(action.State);
				Actions.UpdateTooltip(action);
			}
		}

		public static void ResetActionName(FsmStateAction action)
		{
			if (action != null && FsmEditor.DisconnectCheck())
			{
				FsmEditor.RecordUndo(Strings.Command_Reset_Action_Name);
				action.Name = (action.IsAutoNamed ? action.AutoName() : null);
				FsmEditor.SaveActions(action.State, errorCheck: false);
				Actions.UpdateTooltip(action);
			}
		}

		public static void RenameAction(FsmStateAction action, string newName)
		{
			if (action != null && FsmEditor.DisconnectCheck())
			{
				FsmEditor.RecordUndo(Strings.Command_Rename_Action);
				action.Name = newName;
				FsmEditor.SaveActions(action.State, errorCheck: false);
				Actions.UpdateTooltip(action);
			}
		}

		public static void MoveActionUp(FsmState state, FsmStateAction action)
		{
			if (state != null && action != null && FsmEditor.DisconnectCheck())
			{
				List<FsmStateAction> list = new List<FsmStateAction>(state.Actions);
				int num = list.IndexOf(action);
				if (num != 0)
				{
					FsmEditor.RecordUndo(Strings.Command_Move_Action_Up);
					list.Remove(action);
					list.Insert(num - 1, action);
					state.Actions = list.ToArray();
					FsmEditor.SaveActions(action.State, errorCheck: false);
				}
			}
		}

		public static void MoveActionBefore(FsmState state, FsmStateAction action, FsmStateAction beforeAction)
		{
			if (state != null && action != null && beforeAction != null && FsmEditor.DisconnectCheck())
			{
				List<FsmStateAction> list = new List<FsmStateAction>(state.Actions);
				list.Remove(action);
				int index = Mathf.Clamp(list.IndexOf(beforeAction), 0, list.Count - 1);
				list.Insert(index, action);
				state.Actions = list.ToArray();
				FsmEditor.SaveActions(action.State, errorCheck: false);
			}
		}

		public static void MoveActionAfter(FsmState state, FsmStateAction action, FsmStateAction afterAction)
		{
			if (state != null && action != null && afterAction != null && FsmEditor.DisconnectCheck())
			{
				List<FsmStateAction> list = new List<FsmStateAction>(state.Actions);
				list.Remove(action);
				int index = Mathf.Clamp(list.IndexOf(afterAction) + 1, 0, list.Count);
				list.Insert(index, action);
				state.Actions = list.ToArray();
				FsmEditor.SaveActions(action.State, errorCheck: false);
			}
		}

		public static void MoveActionDown(FsmState state, FsmStateAction action)
		{
			if (state != null && action != null && FsmEditor.DisconnectCheck())
			{
				List<FsmStateAction> list = new List<FsmStateAction>(state.Actions);
				int num = list.IndexOf(action);
				if (num != state.Actions.Length - 1)
				{
					FsmEditor.RecordUndo(Strings.Command_Move_Action_Down);
					list.Remove(action);
					list.Insert(num + 1, action);
					state.Actions = list.ToArray();
					FsmEditor.SaveActions(action.State, errorCheck: false);
				}
			}
		}

		public static void MoveActionToTop(FsmState state, FsmStateAction action)
		{
			if (state != null && action != null && FsmEditor.DisconnectCheck())
			{
				List<FsmStateAction> list = new List<FsmStateAction>(state.Actions);
				if (list.IndexOf(action) != 0)
				{
					FsmEditor.RecordUndo(Strings.Menu_Move_Action_To_Top);
					list.Remove(action);
					list.Insert(0, action);
					state.Actions = list.ToArray();
					FsmEditor.SaveActions(action.State, errorCheck: false);
				}
			}
		}

		public static void MoveActionToBottom(FsmState state, FsmStateAction action)
		{
			if (state != null && action != null && FsmEditor.DisconnectCheck())
			{
				List<FsmStateAction> list = new List<FsmStateAction>(state.Actions);
				if (list.IndexOf(action) != state.Actions.Length - 1)
				{
					FsmEditor.RecordUndo(Strings.Menu_Move_Action_To_Bottom);
					list.Remove(action);
					list.Add(action);
					state.Actions = list.ToArray();
					FsmEditor.SaveActions(action.State, errorCheck: false);
				}
			}
		}

		public static void DeleteEvent(FsmEvent fsmEvent)
		{
			if (fsmEvent != null && FsmEditor.DisconnectCheck())
			{
				FsmEditor.RecordUndo(Strings.Command_Delete_Event);
				FsmEditor.SelectedFsm.DeleteEvent(fsmEvent);
				FsmEditor.GraphView.UpdateStateSizes(FsmEditor.SelectedFsm);
				FsmEditor.SaveActions(FsmEditor.SelectedFsm);
				GlobalEventsWindow.UpdateView(fsmEvent.Name);
				Keyboard.ResetFocus();
			}
		}

		public static void DeleteEventFromAll(FsmEvent fsmEvent)
		{
			if (!FsmEditor.DisconnectCheck())
			{
				return;
			}
			if (FsmEditorSettings.LoadAllPrefabs)
			{
				Files.LoadAllPlaymakerPrefabs();
			}
			foreach (Fsm fsm in FsmEditor.FsmList)
			{
				if (FsmPrefabs.ShouldModify(fsm))
				{
					Undo.RecordObject(fsm.OwnerObject, Strings.Command_Delete_Event_From_All_FSMs);
					fsm.DeleteEvent(fsmEvent);
					FsmEditor.SaveActions(fsm);
				}
			}
			FsmEditor.RepaintAll();
		}

		public static NamedVariable AddVariable(VariableType type, string name)
		{
			FsmEditor.RecordUndo(Strings.Command_Add_Variable);
			NamedVariable result = FsmEditor.SelectedFsm.AddVariable(type, name);
			FsmEditor.SetFsmDirty(errorCheck: true);
			return result;
		}

		public static void DeleteGlobalVariable(FsmVariable fsmVariable, bool undo = true, bool checkDialog = true)
		{
			if (!checkDialog || CheckDeleteGlobalVariable(Strings.Dialog_Delete_Variable))
			{
				if (undo)
				{
					FsmEditor.RecordGlobalsUndo(Strings.Dialog_Delete_Variable);
				}
				FsmBuilder.RemoveGlobalVariableUsage(fsmVariable.NamedVar);
			}
		}

		private static bool CheckDeleteVariable(Fsm fsm, string title, string warning, FsmVariable fsmVariable)
		{
			if (fsm != null)
			{
				if (!FsmSearch.GetUnusedVariables(fsm).Contains(fsmVariable))
				{
					return Dialogs.YesNoDialog(title, warning);
				}
				return true;
			}
			return true;
		}

		private static bool CheckDeleteGlobalVariable(string title)
		{
			return Dialogs.YesNoDialog(title, Strings.Label_Check_Edit_Global_Variable);
		}

		public static void ChangeVariableType(FsmVariable fsmVariable, VariableType newType, Type objectType)
		{
			if (FsmEditor.SelectedFsm != null)
			{
				if (fsmVariable.IsTemp)
				{
					fsmVariable.Type = newType;
					fsmVariable.ObjectType = objectType;
				}
				else if (FsmEditor.DisconnectCheck() && CheckDeleteVariable(FsmEditor.SelectedFsm, Strings.Dialog_Edit_Variable_Type, Strings.Dialog_Edit_Variable_Type_Are_you_sure, fsmVariable))
				{
					FsmEditor.RecordUndo(Strings.Label_Edit_Variable);
					string name = fsmVariable.Name;
					string tooltip = fsmVariable.Tooltip;
					bool showInInspector = fsmVariable.ShowInInspector;
					FsmEditor.SelectedFsm.DeleteVariable(fsmVariable.NamedVar);
					NamedVariable namedVariable = FsmEditor.SelectedFsm.AddVariable(newType, name);
					namedVariable.ObjectType = objectType;
					namedVariable.Tooltip = tooltip;
					namedVariable.ShowInInspector = showInInspector;
					fsmVariable.SetVariable(namedVariable);
				}
			}
		}

		public static void ChangeArrayType(FsmVariable fsmVariable, VariableType newType, Type objectType)
		{
			if (!(fsmVariable.NamedVar is FsmArray fsmArray))
			{
				Debug.LogWarning("Variable is not an array: " + fsmVariable.Name);
			}
			else if (fsmVariable.IsTemp)
			{
				fsmArray.SetType(newType);
				fsmArray.ObjectType = objectType;
				fsmVariable.SetVariable(fsmArray);
			}
			else if (FsmEditor.DisconnectCheck() && CheckDeleteVariable(FsmEditor.SelectedFsm, Strings.Dialog_Edit_Variable_Type, Strings.Dialog_Edit_Variable_Type_Are_you_sure, fsmVariable))
			{
				FsmEditor.RecordUndo(Strings.Label_Edit_Variable);
				if (fsmVariable.Fsm != null)
				{
					FsmBuilder.RemoveVariableUsage(fsmVariable.NamedVar);
				}
				else
				{
					FsmBuilder.RemoveGlobalVariableUsage(fsmVariable.NamedVar);
				}
				fsmArray.SetType(newType);
				fsmArray.ObjectType = objectType;
				fsmVariable.SetVariable(fsmArray);
			}
		}

		public static void ChangeVariableObjectType(FsmVariable fsmVariable, VariableType type, Type objectType)
		{
			if (fsmVariable.Type != type)
			{
				Debug.LogWarning("Variable is not of type: " + type);
			}
			else if (fsmVariable.IsTemp)
			{
				fsmVariable.NamedVar.ObjectType = objectType;
				fsmVariable.UpdateVariable();
			}
			else if (FsmEditor.DisconnectCheck() && CheckDeleteVariable(FsmEditor.SelectedFsm, Strings.Dialog_Edit_Variable_Type, Strings.Dialog_Edit_Variable_Type_Are_you_sure, fsmVariable))
			{
				FsmEditor.RecordUndo(Strings.Label_Edit_Variable);
				if (fsmVariable.Fsm != null)
				{
					FsmBuilder.RemoveVariableUsage(fsmVariable.NamedVar);
				}
				else
				{
					FsmBuilder.RemoveGlobalVariableUsage(fsmVariable.NamedVar);
				}
				fsmVariable.NamedVar.ObjectType = objectType;
				fsmVariable.UpdateVariable();
			}
		}

		public static UnityEngine.Component AddComponent(GameObject go, Type componentType)
		{
			if (go == null || componentType == null)
			{
				return null;
			}
			return Undo.AddComponent(go, componentType);
		}
	}
}
