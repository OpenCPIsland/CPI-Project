using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using HutongGames.PlayMakerEditorData;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class FsmInspector
	{
		public bool UnityInspectorMode;

		public Action OnEditButtonPressed;

		private Fsm fsm;

		private PlayMakerFSM fsmComponent;

		private FsmTemplate fsmTemplate;

		private bool isTemplate;

		private bool usesTemplate;

		private bool updateTemplate;

		private bool isPrefabOrPreview;

		private bool showNetworkSyncGUI;

		private Vector2 scrollViewPosition;

		private float panelWidth = 200f;

		private bool panelIsEmpty;

		private List<FsmVariable> fsmVariables = new List<FsmVariable>();

		private List<FsmVariable> inputVariables = new List<FsmVariable>();

		private List<FsmVariable> outputVariables = new List<FsmVariable>();

		private List<FsmVariable> syncVariables = new List<FsmVariable>();

		private List<FsmTemplate> templatesUsed = new List<FsmTemplate>();

		private List<GUIContent> unityEventsUsed = new List<GUIContent>();

		private List<GUIContent> globalEventsUsed = new List<GUIContent>();

		private List<FsmInfo> startsFSMs = new List<FsmInfo>();

		private List<FsmInfo> startedByFSMs = new List<FsmInfo>();

		private Owner owner;

		private SerializedProperty descriptionProp;

		private SerializedProperty docUrlProp;

		private SerializedProperty categoryProp;

		private SerializedProperty maxLoopCountOverrideProp;

		private SerializedProperty restartOnEnableProp;

		private SerializedProperty resetVariablesProp;

		private SerializedProperty showStateLabelProp;

		private SerializedProperty enableBreakpointsProp;

		private SerializedProperty enableDebugFlowProp;

		private SerializedProperty keepDelayedEventsProp;

		private SerializedProperty manualUpdateProp;

		private bool needsReset;

		private Rect scrollViewRect;

		private Rect foldoutRect;

		private Rect helpButtonRect;

		private Rect editButtonRect;

		private bool runtimeSectionIsExpanded;

		private readonly GUIContent stateLabel = new GUIContent();

		private static Rect sendButton;

		private static Rect sendIcon;

		private static Rect broadcastButton;

		private FsmTemplate SelectedTemplate
		{
			get
			{
				if (fsm == null)
				{
					return null;
				}
				return fsm.Template;
			}
		}

		public FsmInspector()
		{
		}

		public FsmInspector(Fsm targetFsm, bool unityInspectorMode)
		{
			UnityInspectorMode = unityInspectorMode;
			SetTarget(targetFsm);
		}

		public FsmInspector(Fsm targetFsm)
		{
			SetTarget(targetFsm);
		}

		~FsmInspector()
		{
			FsmEditor.OnFsmControlsChanged = (Action<Fsm>)Delegate.Remove(FsmEditor.OnFsmControlsChanged, new Action<Fsm>(CheckIfResetIsNeeded));
		}

		public void SetTarget(Fsm targetFsm)
		{
			if (fsm != targetFsm)
			{
				fsm = targetFsm;
				needsReset = true;
			}
		}

		[Localizable(false)]
		private void Init()
		{
			if (fsm == null)
			{
				return;
			}
			owner = Owner.Create(fsm);
			owner.OnChange = UpdateExposedVariables;
			fsmComponent = fsm.FsmComponent;
			fsmTemplate = fsm.UsedInTemplate;
			isTemplate = fsmTemplate != null;
			usesTemplate = fsm.Template != null;
			if (fsm.Template != null)
			{
				fsm.Template.fsm.Variables.Reinitialize();
			}
			else
			{
				fsm.Variables.Reinitialize();
			}
			isPrefabOrPreview = FsmPrefabs.IsPrefabOrPreview(fsm.OwnerObject);
			fsmComponent.OptimizeTemplateControls();
			BuildControls();
			UpdateExposedVariables();
			showNetworkSyncGUI = HasNetworkSyncVariables();
			if (owner.SerializedOwner != null)
			{
				descriptionProp = owner.FindProperty("fsm.description");
				docUrlProp = owner.FindProperty("fsm.docUrl");
				maxLoopCountOverrideProp = owner.FindProperty("fsm.maxLoopCount");
				restartOnEnableProp = owner.FindProperty("fsm.RestartOnEnable");
				resetVariablesProp = owner.FindProperty("fsm.ResetVariablesOnEnable");
				showStateLabelProp = owner.FindProperty("fsm.showStateLabel");
				enableBreakpointsProp = owner.FindProperty("fsm.EnableBreakpoints");
				enableDebugFlowProp = owner.FindProperty("fsm.EnableDebugFlow");
				keepDelayedEventsProp = owner.FindProperty("fsm.keepDelayedEventsOnStateExit");
				manualUpdateProp = owner.FindProperty("fsm.manualUpdate");
				if (isTemplate)
				{
					categoryProp = owner.FindProperty("category");
				}
				FsmEditor.OnFsmControlsChanged = (Action<Fsm>)Delegate.Remove(FsmEditor.OnFsmControlsChanged, new Action<Fsm>(CheckIfResetIsNeeded));
				FsmEditor.OnFsmControlsChanged = (Action<Fsm>)Delegate.Combine(FsmEditor.OnFsmControlsChanged, new Action<Fsm>(CheckIfResetIsNeeded));
				FsmSearch.OnUpdated = (Action)Delegate.Remove(FsmSearch.OnUpdated, new Action(BuildControls));
				FsmSearch.OnUpdated = (Action)Delegate.Combine(FsmSearch.OnUpdated, new Action(BuildControls));
			}
		}

		public void Reset()
		{
			Init();
			if (!EditorApplication.isPlayingOrWillChangePlaymode)
			{
				RefreshTemplate();
			}
		}

		private void CheckIfResetIsNeeded(Fsm changedFsm)
		{
			if (fsm == null)
			{
				FsmEditor.OnFsmChanged = (Action<Fsm>)Delegate.Remove(FsmEditor.OnFsmChanged, new Action<Fsm>(CheckIfResetIsNeeded));
			}
			else if ((UnityInspectorMode || FsmEditor.Inspector.Mode == InspectorMode.FsmInspector) && (changedFsm == fsm || (fsmComponent != null && changedFsm.UsedInTemplate == fsmComponent.FsmTemplate)))
			{
				needsReset = true;
			}
		}

		public void OnGUI(Fsm targetFsm)
		{
			SetTarget(targetFsm);
			OnGUI();
		}

		public void OnGUI()
		{
			if (needsReset)
			{
				needsReset = false;
				Reset();
			}
			if (fsm == null || descriptionProp == null)
			{
				GUILayout.FlexibleSpace();
				return;
			}
			FsmVariableEditor.UnityInspectorMode = UnityInspectorMode;
			bool flag = !UnityInspectorMode || FsmEditorSettings.ShowFullFsmInspector;
			panelIsEmpty = true;
			FsmEditorStyles.Init();
			panelWidth = GUILayoutUtility.GetRect(200f, 1000f, 0f, 0f).width;
			EditorGUIUtility.labelWidth = panelWidth * 0.4f;
			if (!UnityInspectorMode)
			{
				GUILayout.BeginVertical(FsmEditorStyles.TopBarBG);
			}
			DoPerformanceWarningGUI();
			DoEditNameGUI();
			if (UnityInspectorMode && !fsm.NameIsExpanded)
			{
				DoRuntimeGUI();
				return;
			}
			owner.BeginEditing("Edit FSM");
			DoTemplateSelectionGUI();
			DoDescriptionGUI();
			DoHelpUrlGUI();
			DoRuntimeGUI();
			EditorGUIUtility.hierarchyMode = UnityInspectorMode;
			if (!UnityInspectorMode)
			{
				GUILayout.Space(2f);
				GUILayout.EndVertical();
				scrollViewPosition = GUILayout.BeginScrollView(scrollViewPosition);
				HighlighterHelper.SetScrollPosition(scrollViewPosition);
			}
			if (flag)
			{
				GUILayout.BeginVertical();
				DoBasicSettingsGUI();
				GUILayout.EndVertical();
				if (HighlighterHelper.Enabled)
				{
					if (!UnityInspectorMode)
					{
						HighlighterHelper.StartArea(scrollViewRect);
					}
					HighlighterHelper.FromGUILayout("Settings");
				}
			}
			DoControlsGUI();
			if (flag)
			{
				DoNetworkSyncGUI();
				GUILayout.BeginVertical();
				DoDebugControlsGUI();
				HighlighterHelper.EndVertical("Debug");
				GUILayout.BeginVertical();
				DoInfoGUI();
				HighlighterHelper.EndVertical("Info");
				DoExperimentalSectionGUI();
				DoManualRefreshGUI();
			}
			if (!UnityInspectorMode)
			{
				GUILayout.EndScrollView();
				if (Event.current.type == EventType.Repaint)
				{
					scrollViewRect = GUILayoutUtility.GetLastRect();
				}
			}
			else if (!flag && panelIsEmpty)
			{
				FsmEditorGUILayout.DisabledLabel("Use Edit to add a description, controls, etc.");
			}
			DoDataVersionGUI();
			DoFsmPasswordGUI();
			DoClickOnNothing();
			owner.EndEditing();
			CheckUpdateTemplate();
			if (UnityInspectorMode)
			{
				GUILayout.Space(5f);
			}
		}

		private void UpdateExposedVariables()
		{
			foreach (FsmVariable inputVariable in inputVariables)
			{
				if (inputVariable.NamedVar != null)
				{
					inputVariable.NamedVar.Init();
				}
			}
		}

		private void CheckUpdateTemplate()
		{
			if (updateTemplate)
			{
				updateTemplate = false;
				Templates.InitList();
				FsmEditor.RepaintAll();
				FsmTemplateSelector.Refresh();
			}
		}

		private void DoPerformanceWarningGUI()
		{
			if (UnityInspectorMode && fsm.States.Length > 50)
			{
				EditorGUILayout.HelpBox(Strings.Label_Collapse_this_inspector_for_better_editor_performance__, MessageType.None);
			}
		}

		private void DoEditNameGUI()
		{
			bool flag = !string.IsNullOrEmpty(fsm.DocUrl);
			Rect rect = GUILayoutUtility.GetRect(GUIContent.none, EditorStyles.textField);
			foldoutRect.Set(rect.x, rect.y, 12f, rect.height);
			editButtonRect.Set(rect.x, rect.y, 45f, rect.height);
			helpButtonRect.Set(rect.x, rect.y, 16f, rect.height);
			if (!flag)
			{
				helpButtonRect.width = 0f;
			}
			if (UnityInspectorMode)
			{
				foldoutRect.x -= 14f;
				rect.width -= 48f + helpButtonRect.width;
				helpButtonRect.x = rect.xMax + 2f;
				editButtonRect.x = helpButtonRect.xMax + 2f;
			}
			else
			{
				foldoutRect.x -= 3f;
				rect.x += 12f;
				rect.width -= 12f;
			}
			fsm.NameIsExpanded = FsmEditorGUI.Foldout(foldoutRect, fsm.NameIsExpanded);
			EditorGUI.BeginChangeCheck();
			string newName = EditorGUI.DelayedTextField(rect, fsm.Name);
			if (EditorGUI.EndChangeCheck())
			{
				fsm.Rename(newName);
			}
			if (!UnityInspectorMode)
			{
				return;
			}
			if (flag && FsmEditorGUI.HelpButton(helpButtonRect, fsm.DocUrl))
			{
				Application.OpenURL(fsm.DocUrl);
			}
			if (GUI.Button(editButtonRect, FsmEditorContent.EditFsmButton))
			{
				if (OnEditButtonPressed != null)
				{
					OnEditButtonPressed();
				}
				GUIUtility.ExitGUI();
			}
		}

		private void DoTemplateSelectionGUI()
		{
			if ((FsmEditorSettings.ShowFullFsmInspector || !UnityInspectorMode || !(fsm.Template == null)) && !isTemplate && fsm.NameIsExpanded)
			{
				Rect rect = GUILayoutUtility.GetRect(GUIContent.none, EditorStyles.objectField);
				rect.width -= 29f;
				FsmTemplate fsmTemplate = (FsmTemplate)EditorGUI.ObjectField(rect, SelectedTemplate, typeof(FsmTemplate), allowSceneObjects: false);
				if (fsmTemplate != SelectedTemplate)
				{
					SelectTemplate(fsmTemplate);
				}
				rect.x = rect.xMax + 2f;
				rect.width = 27f;
				if (GUI.Button(rect, FsmEditorContent.BrowseTemplateButton))
				{
					Templates.DoSelectTemplateMenu(SelectedTemplate, ClearTemplate, SelectTemplate);
				}
			}
		}

		private void DoDescriptionGUI()
		{
			if (!fsm.NameIsExpanded)
			{
				return;
			}
			EditorGUI.BeginDisabledGroup(!Application.isPlaying && usesTemplate);
			if (isTemplate && categoryProp != null)
			{
				GUILayout.Space(-2f);
				GUILayout.BeginHorizontal();
				EditorGUI.BeginChangeCheck();
				EditorGUILayout.PropertyField(categoryProp, GUIContent.none);
				FsmEditorGUILayout.DrawHintText(categoryProp.stringValue, Strings.Label_Category___);
				if (FsmEditorGUILayout.HelpButton(Strings.Tooltip_Use_categories_to_organize_Templates))
				{
					EditorCommands.OpenWikiPage(WikiPages.TemplatesBrowser);
				}
				GUILayout.EndHorizontal();
				GUILayout.Space(2f);
				if (EditorGUI.EndChangeCheck())
				{
					updateTemplate = true;
				}
			}
			EditorGUI.BeginChangeCheck();
			if (usesTemplate)
			{
				string text = ((fsm.Template.fsm != null) ? fsm.Template.fsm.Description : "");
				if (!string.IsNullOrEmpty(text))
				{
					GUILayout.Label(text, FsmEditorStyles.LabelWithWordWrap);
					panelIsEmpty = false;
				}
			}
			else
			{
				if (!UnityInspectorMode || FsmEditorSettings.ShowFullFsmInspector)
				{
					GUILayout.Space(0f - EditorGUIUtility.singleLineHeight);
					EditorGUILayout.PropertyField(descriptionProp, GUIContent.none);
					FsmEditorGUILayout.DrawHintText(descriptionProp.stringValue, Strings.Label_Description___, EditorGUIUtility.singleLineHeight);
				}
				else if (!string.IsNullOrEmpty(descriptionProp.stringValue))
				{
					GUILayout.Label(descriptionProp.stringValue, FsmEditorStyles.LabelWithWordWrap);
					if (!string.IsNullOrEmpty(descriptionProp.stringValue))
					{
						panelIsEmpty = false;
					}
				}
				if (EditorGUI.EndChangeCheck())
				{
					FsmEditor.OnControlsChanged();
				}
			}
			EditorGUI.EndDisabledGroup();
		}

		private void DoHelpUrlGUI()
		{
			if (FsmEditorSettings.ShowFullFsmInspector || (fsm.NameIsExpanded && !UnityInspectorMode))
			{
				EditorGUI.BeginDisabledGroup(!Application.isPlaying && usesTemplate);
				EditorGUILayout.BeginHorizontal();
				Rect rect = GUILayoutUtility.GetRect(GUIContent.none, EditorStyles.textField);
				rect.width -= 18f;
				EditorGUI.PropertyField(rect, docUrlProp, GUIContent.none);
				FsmEditorGUILayout.DrawHintText(docUrlProp.stringValue, Strings.Tooltip_Documentation_Url);
				string docUrl = fsm.DocUrl;
				EditorGUI.BeginDisabledGroup(!string.IsNullOrEmpty(docUrl));
				rect.x = rect.xMax + 2f;
				rect.width = 18f;
				if (FsmEditorGUI.HelpButton(rect))
				{
					Application.OpenURL(docUrl);
				}
				EditorGUI.EndDisabledGroup();
				EditorGUILayout.EndHorizontal();
				EditorGUI.EndDisabledGroup();
			}
		}

		private bool ShowRuntimeGUI()
		{
			if (UnityInspectorMode && EditorApplication.isPlaying && !isPrefabOrPreview)
			{
				return !isTemplate;
			}
			return false;
		}

		private void DoRuntimeGUI()
		{
			if (!ShowRuntimeGUI())
			{
				return;
			}
			stateLabel.text = ((fsm.ActiveState == null) ? "[Disabled]" : fsm.ActiveState.Name);
			panelIsEmpty = false;
			Color color = PlayMakerPrefs.Colors[(fsm.ActiveState != null) ? fsm.ActiveState.ColorIndex : 0];
			runtimeSectionIsExpanded = FsmEditorGUILayout.LogLineFoldout(runtimeSectionIsExpanded, stateLabel, color, UnityInspectorMode);
			if (runtimeSectionIsExpanded)
			{
				if (fsm.ActiveState != null)
				{
					EditorGUILayout.LabelField("Transition Event", (fsm.LastTransition == null) ? "START" : fsm.LastTransition.EventName);
				}
				if (fsm.PreviousActiveState != null)
				{
					EditorGUILayout.LabelField("Previous State", fsm.PreviousActiveState.Name);
				}
			}
		}

		private void DoBasicSettingsGUI()
		{
			fsm.SettingsIsExpanded = FsmEditorGUILayout.SectionFoldout(fsm.SettingsIsExpanded, FsmEditorContent.SettingsSection, UnityInspectorMode);
			if (fsm.SettingsIsExpanded)
			{
				EditorGUI.BeginDisabledGroup(!Application.isPlaying && usesTemplate);
				float labelWidth = EditorGUIUtility.labelWidth;
				EditorGUIUtility.labelWidth = 150f;
				GUILayout.BeginHorizontal();
				EditorGUILayout.PropertyField(maxLoopCountOverrideProp, FsmEditorContent.MaxLoopOverrideLabel, GUILayout.MinWidth(221f));
				GUILayout.FlexibleSpace();
				GUILayout.EndHorizontal();
				EditorGUILayout.PropertyField(restartOnEnableProp, FsmEditorContent.ResetOnDisableLabel);
				EditorGUILayout.PropertyField(resetVariablesProp, FsmEditorContent.ResetVariablesOnDisableLabel);
				EditorGUIUtility.labelWidth = labelWidth;
				EditorGUI.EndDisabledGroup();
				Spacer();
			}
		}

		private void DoInfoGUI()
		{
			fsm.InfoIsExpanded = FsmEditorGUILayout.SectionFoldout(fsm.InfoIsExpanded, FsmEditorContent.FsmInfoLabel, UnityInspectorMode);
			if (!fsm.InfoIsExpanded)
			{
				return;
			}
			bool changed = GUI.changed;
			DoSectionTitle("System Events");
			foreach (GUIContent item in unityEventsUsed)
			{
				if (GUILayout.Button(item, FsmEditorStyles.InfoButton))
				{
					Menus.DoEventUsageContextMenu(fsm, FsmEvent.FindEvent(item.text));
				}
			}
			if (unityEventsUsed.Count == 0)
			{
				DoNoneLabel();
			}
			DoSectionTitle("Global Events");
			foreach (GUIContent item2 in globalEventsUsed)
			{
				if (GUILayout.Button(item2, FsmEditorStyles.InfoButton))
				{
					Menus.DoEventUsageContextMenu(fsm, FsmEvent.FindEvent(item2.text));
				}
			}
			if (globalEventsUsed.Count == 0)
			{
				DoNoneLabel();
			}
			DoSectionTitle("Templates Used");
			foreach (FsmTemplate item3 in templatesUsed)
			{
				if (GUILayout.Button(item3.name, FsmEditorStyles.InfoButton))
				{
					Menus.TemplateUsageInFsmMenu(fsm, item3).ShowAsContext();
				}
			}
			if (templatesUsed.Count == 0)
			{
				DoNoneLabel();
			}
			GUILayout.Space(4f);
			GUI.changed = changed;
		}

		private void DoNoneLabel()
		{
			EditorGUI.BeginDisabledGroup(disabled: true);
			GUILayout.Label("None", FsmEditorStyles.InfoButton);
			EditorGUI.EndDisabledGroup();
		}

		private void DoControlsGUI()
		{
			bool enabled = GUI.enabled;
			GUI.enabled = true;
			EditorGUI.BeginChangeCheck();
			if (inputVariables.Count > 0)
			{
				GUILayout.BeginVertical();
				fsm.InputsIsExpanded = FsmEditorGUILayout.SectionFoldout(fsm.InputsIsExpanded, FsmEditorContent.InputsSection, UnityInspectorMode);
				if (fsm.InputsIsExpanded)
				{
					DoVariablesListGUI(inputVariables);
					if (FsmEditorSettings.ShowHints && !UnityInspectorMode)
					{
						GUILayout.Box("Inputs can be used to set the value of variables in a Template. This lets FSMs configure templates before running them.", FsmEditorStyles.HintBox);
					}
				}
				HighlighterHelper.EndVertical("Inputs");
				panelIsEmpty = false;
			}
			if (outputVariables.Count > 0)
			{
				GUILayout.BeginVertical();
				fsm.OutputsIsExpanded = FsmEditorGUILayout.SectionFoldout(fsm.OutputsIsExpanded, FsmEditorContent.OutputsSection, UnityInspectorMode);
				if (fsm.OutputsIsExpanded)
				{
					DoVariablesListGUI(outputVariables);
					if (FsmEditorSettings.ShowHints && !UnityInspectorMode)
					{
						GUILayout.Box("Outputs can be used in RunFSM and other actions that use Templates. This lets the template set variable values in the parent FSM.", FsmEditorStyles.HintBox);
					}
				}
				HighlighterHelper.EndVertical("Outputs");
				panelIsEmpty = false;
			}
			DoExposedEventsGUI();
			if (EditorGUI.EndChangeCheck())
			{
				FsmEditor.RepaintAll();
			}
			GUI.enabled = enabled;
		}

		private void DoSectionTitle(string title, bool first = false)
		{
			Spacer(first ? 2 : 4);
			EditorGUILayout.LabelField(title, EditorStyles.largeLabel);
			LightDivider();
			Spacer();
		}

		private void DoVariablesListGUI(List<FsmVariable> list)
		{
			GUILayout.Space(2f);
			FsmVariable.DoVariableListGUI(list);
			Spacer();
		}

		private void DoExposedEventsGUI()
		{
			Fsm fsm;
			if (Application.isPlaying)
			{
				fsm = this.fsm;
			}
			else
			{
				fsm = (usesTemplate ? this.fsm.Template.fsm : this.fsm);
			}
			if (fsm == null || fsm.ExposedEvents.Count == 0)
			{
				return;
			}
			fsm.EventsIsExpanded = FsmEditorGUILayout.SectionFoldout(fsm.EventsIsExpanded, FsmEditorContent.EventsSection, UnityInspectorMode);
			if (fsm.EventsIsExpanded)
			{
				DoEventButtons(fsm);
				if (FsmEditorSettings.ShowHints && !UnityInspectorMode)
				{
					GUILayout.Box("Click an event button to send that event when playing in the editor. Use this to quickly test the behavior of FSMs.", FsmEditorStyles.HintBox);
				}
			}
			panelIsEmpty = false;
		}

		public static void DoEventButtons(Fsm targetFsm)
		{
			bool changed = GUI.changed;
			foreach (FsmEvent exposedEvent in targetFsm.ExposedEvents)
			{
				Rect rect = GUILayoutUtility.GetRect(GUIContent.none, FsmEditorStyles.EventButton);
				sendButton.Set(rect.x, rect.y, rect.width - 40f - 2f, rect.height);
				sendIcon.Set(sendButton.x + 4f, sendButton.y + 1f, 16f, sendButton.height - 2f);
				broadcastButton.Set(rect.xMax - 40f, rect.y, 40f, rect.height);
				FsmEditorContent.EventSendButton.text = exposedEvent.Name;
				if (GUI.Button(sendButton, FsmEditorContent.EventSendButton, FsmEditorStyles.EventButton))
				{
					targetFsm.Event(exposedEvent.Name);
				}
				if (Event.current.type == EventType.Repaint)
				{
					GUIStyle.none.Draw(sendIcon, FsmEditorStyles.SendEventIcon);
				}
				if (GUI.Button(broadcastButton, FsmEditorContent.EventBroadcastButton))
				{
					PlayMakerFSM.BroadcastEvent(exposedEvent.Name);
				}
			}
			GUILayout.Space(10f);
			GUI.changed = changed;
		}

		private void DoDebugControlsGUI()
		{
			float labelWidth = EditorGUIUtility.labelWidth;
			EditorGUIUtility.labelWidth = 150f;
			fsm.DebugIsExpanded = FsmEditorGUILayout.SectionFoldout(fsm.DebugIsExpanded, FsmEditorContent.DebugControlsLabel, UnityInspectorMode);
			if (fsm.DebugIsExpanded)
			{
				EditorGUILayout.PropertyField(showStateLabelProp, FsmEditorContent.ShowStateLabelsLabel);
				EditorGUILayout.PropertyField(enableBreakpointsProp, FsmEditorContent.EnableBreakpointsLabel);
				EditorGUI.BeginDisabledGroup(!FsmEditorSettings.EnableDebugFlow);
				EditorGUILayout.PropertyField(enableDebugFlowProp, FsmEditorContent.EnableDebugFlowInFsmLabel);
				EditorGUI.EndDisabledGroup();
				EditorGUIUtility.labelWidth = labelWidth;
				Spacer();
			}
		}

		private void DoExperimentalSectionGUI()
		{
			if (FsmEditorSettings.ShowExperimentalFsmSettings)
			{
				if (!UnityInspectorMode)
				{
					GUILayout.FlexibleSpace();
				}
				LightDivider(Strings.Label_Experimental, EditorStyles.boldLabel);
				EditorGUILayout.HelpBox(Strings.Help_Experimental_Warning, MessageType.None);
				EditorGUILayout.PropertyField(keepDelayedEventsProp, FsmEditorContent.KeepDelayedEvents);
				EditorGUILayout.PropertyField(manualUpdateProp, FsmEditorContent.ManualUpdate);
			}
		}

		private void DoFsmPasswordGUI()
		{
			if (FsmEditorSettings.ShowFsmPasswordControls)
			{
				FsmEditorGUILayout.LockFsmGUI(fsm);
				GUILayout.Space(5f);
			}
		}

		private void DoDataVersionGUI()
		{
			if (!UnityInspectorMode)
			{
				LightDivider();
				EditorGUI.BeginDisabledGroup(disabled: true);
				GUILayout.Label(Strings.Label_Data_Version + fsm.DataVersion, EditorStyles.miniLabel);
				EditorGUI.EndDisabledGroup();
			}
		}

		private bool HasNetworkSyncVariables()
		{
			return fsm.Variables.GetAllNamedVariables().Any((NamedVariable variable) => variable.NetworkSync);
		}

		private void DoNetworkSyncGUI()
		{
			if (!showNetworkSyncGUI)
			{
				return;
			}
			LightDivider(FsmEditorContent.NetworkSyncLabel, EditorStyles.boldLabel);
			int num = 0;
			foreach (FsmVariable syncVariable in syncVariables)
			{
				if (syncVariable.NamedVar.NetworkSync)
				{
					GUILayout.Label(syncVariable.Name);
					num++;
				}
			}
			if (num == 0)
			{
				FsmEditorGUILayout.DisabledLabel(Strings.Label_None_In_Table);
			}
			if (FsmEditorSettings.ShowHints && !UnityInspectorMode)
			{
				GUILayout.Box(Strings.Hint_Network_Sync_Variables, FsmEditorStyles.HintBox);
			}
		}

		private void DoManualRefreshGUI()
		{
			if (UnityInspectorMode)
			{
				Spacer();
				if (FsmEditorGUILayout.CenteredButton(Strings.Label_Refresh, 150f))
				{
					Reset();
				}
			}
		}

		private static void DoClickOnNothing()
		{
			if (Event.current.type == EventType.MouseDown)
			{
				GUIUtility.keyboardControl = 0;
			}
		}

		private void BuildControls()
		{
			if (fsm != null && !(fsm.OwnerObject == null))
			{
				BuildFsmVariableList();
				if (!UnityInspectorMode)
				{
					BuildStartsFSMsList();
					BuildStartedByList();
					BuildUsedTemplatesList();
					BuildUnityEventsUsedList();
					BuildGlobalEventsUsedList();
				}
			}
		}

		[Localizable(false)]
		private void BuildFsmVariableList()
		{
			if (fsm == null)
			{
				return;
			}
			fsmVariables = FsmVariable.GetFsmVariableList(fsm.OwnerObject);
			foreach (FsmVariable fsmVariable in fsmVariables)
			{
				fsmVariable.NamedVar.Init();
			}
			syncVariables = fsmVariables.Where((FsmVariable x) => x.NamedVar.NetworkSync).ToList();
			inputVariables = fsmVariables.Where((FsmVariable x) => x.ShowInInspector).ToList();
			outputVariables = fsmVariables.Where((FsmVariable x) => x.IsOutput).ToList();
		}

		private void BuildUsedTemplatesList()
		{
			templatesUsed = FsmSearch.GetSearch(fsm).GetUsedTemplates();
		}

		private void BuildStartsFSMsList()
		{
			startsFSMs = FsmSearch.GetSearch(fsm).GetStartsFSMsList() ?? new List<FsmInfo>();
			foreach (FsmInfo startsFSM in startsFSMs)
			{
				startsFSM.guiContent = new GUIContent(Labels.GetFullFsmLabel(startsFSM.targetObject as PlayMakerFSM));
			}
		}

		private void BuildStartedByList()
		{
			startedByFSMs = FsmSearch.GetSearch(fsm).GetStartedByList() ?? new List<FsmInfo>();
			foreach (FsmInfo startedByFSM in startedByFSMs)
			{
				startedByFSM.guiContent = new GUIContent(Labels.GetFullStateLabel(startedByFSM.state));
			}
		}

		private void BuildUnityEventsUsedList()
		{
			unityEventsUsed = new List<GUIContent>();
			FsmEvent[] events = fsm.Events;
			foreach (FsmEvent fsmEvent in events)
			{
				if (fsmEvent.IsUnityEvent)
				{
					unityEventsUsed.Add(new GUIContent(fsmEvent.Name, EventEditorData.GetEventTooltip(fsmEvent)));
				}
			}
		}

		private void BuildGlobalEventsUsedList()
		{
			globalEventsUsed = new List<GUIContent>();
			FsmEvent[] events = fsm.Events;
			foreach (FsmEvent fsmEvent in events)
			{
				if (fsmEvent.IsGlobal)
				{
					globalEventsUsed.Add(new GUIContent(fsmEvent.Name, EventEditorData.GetEventTooltip(fsmEvent)));
				}
			}
		}

		private void SelectTemplate(object userdata)
		{
			SelectTemplate(userdata as FsmTemplate);
		}

		private void SelectTemplate(FsmTemplate template)
		{
			if (template == SelectedTemplate || !FsmEditor.DisconnectCheck())
			{
				return;
			}
			if (template != null)
			{
				UndoUtility.RecordObject(fsm.OwnerObject, "Set FSM Template");
				if (fsmComponent != null)
				{
					fsmComponent.UseTemplate(template);
				}
				FsmEditor.SetFsmDirty(fsm, errorCheck: true);
				FsmEditor.OnControlsChanged(fsm);
				Reset();
			}
			else
			{
				ClearTemplate();
			}
		}

		private void ClearTemplate()
		{
			if (FsmEditor.DisconnectCheck())
			{
				if (fsmComponent != null)
				{
					UndoUtility.RecordObject(fsm.OwnerObject, "Clear FSM Template");
					fsmComponent.Reset();
					fsmComponent.UseTemplate(null);
					FsmEditor.SetFsmDirty(fsm, errorCheck: true);
				}
				Reset();
			}
		}

		private void RefreshTemplate()
		{
			if (fsmComponent == null || SelectedTemplate == null)
			{
				return;
			}
			BuildControls();
			bool flag = false;
			List<FsmVariable> list = (from x in FsmVariable.GetFsmVariableList(SelectedTemplate)
				where x.IsInput || x.IsOutput
				select x).ToList();
			List<string> list2 = new List<string>();
			foreach (FsmVariable variable in fsmVariables)
			{
				if (variable != null && list.Find((FsmVariable x) => x.Name == variable.Name && !x.IsCompatible(variable)) != null)
				{
					fsm.DeleteVariable(variable.Name);
					list2.Add(variable.Name);
					flag = true;
				}
			}
			if (flag)
			{
				foreach (string removeVariable in list2)
				{
					fsmVariables.RemoveAll((FsmVariable x) => x.Name == removeVariable);
				}
			}
			foreach (FsmVariable variable2 in fsmVariables)
			{
				FsmVariable fsmVariable = list.Find((FsmVariable x) => x.Name == variable2.Name);
				if (fsmVariable == null)
				{
					fsm.DeleteVariable(variable2.Name);
					flag = true;
					continue;
				}
				if (variable2.IsInput != fsmVariable.IsInput)
				{
					variable2.NamedVar.ShowInInspector = fsmVariable.IsInput;
					flag = true;
				}
				if (variable2.IsOutput != fsmVariable.IsOutput)
				{
					fsm.SetVariableIsOutput(variable2.NamedVar, fsmVariable.IsOutput);
					flag = true;
				}
			}
			foreach (FsmVariable templateVariable in list)
			{
				if (fsmVariables.Find((FsmVariable x) => x.Name == templateVariable.Name) == null)
				{
					NamedVariable variable3 = fsm.AddVariable(templateVariable.NamedVar.Copy());
					flag = true;
					if (templateVariable.IsOutput)
					{
						fsm.SetVariableIsOutput(variable3, isOutput: true);
					}
				}
			}
			if (flag)
			{
				BuildFsmVariableList();
			}
		}

		private static void Spacer(int num = 1)
		{
			FsmEditorGUILayout.Spacer(num);
		}

		private static void LightDivider()
		{
			FsmEditorGUILayout.LightDivider();
		}

		private static void LightDivider(string label, GUIStyle style = null)
		{
			FsmEditorGUILayout.LightDivider(label, style);
		}

		private static void LightDivider(GUIContent label, GUIStyle style = null)
		{
			FsmEditorGUILayout.LightDivider(label, style);
		}
	}
}
