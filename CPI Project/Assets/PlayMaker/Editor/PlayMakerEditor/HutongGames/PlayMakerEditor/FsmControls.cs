using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class FsmControls
	{
		public bool UnityInspectorMode;

		public Action OnReset;

		public int controlsCount;

		private Fsm fsm;

		private PlayMakerFSM fsmComponent;

		private float panelWidth = 200f;

		private bool needsReset;

		private List<FsmVariable> inputVariables = new List<FsmVariable>();

		private Owner owner;

		private Rect checkboxRect;

		private Rect fsmTitleRect;

		private static bool showEnableCheckBoxes
		{
			get
			{
				return FsmEditorSettings.FsmControlsShowEnabledCheckboxes;
			}
			set
			{
				FsmEditorSettings.FsmControlsShowEnabledCheckboxes = value;
				FsmEditorSettings.SaveSettings();
			}
		}

		private static bool showEmptyFSMs
		{
			get
			{
				return FsmEditorSettings.FsmControlsShowEmptyFSMs;
			}
			set
			{
				FsmEditorSettings.FsmControlsShowEmptyFSMs = value;
				FsmEditorSettings.SaveSettings();
			}
		}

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

		public FsmControls(Fsm targetFsm)
		{
			SetTarget(targetFsm);
		}

		~FsmControls()
		{
			FsmEditor.OnFsmControlsChanged = (Action<Fsm>)Delegate.Remove(FsmEditor.OnFsmControlsChanged, new Action<Fsm>(CheckIfResetIsNeeded));
		}

		private void SetTarget(Fsm targetFsm)
		{
			if (fsm != targetFsm)
			{
				fsm = targetFsm;
				Reset();
			}
		}

		[Localizable(false)]
		private void Init()
		{
			if (fsm != null)
			{
				owner = Owner.Create(fsm);
				fsmComponent = fsm.FsmComponent;
				BuildControls();
				FsmEditor.UpdateFsmInfo(fsm);
				FsmEditor.OnFsmControlsChanged = (Action<Fsm>)Delegate.Remove(FsmEditor.OnFsmControlsChanged, new Action<Fsm>(CheckIfResetIsNeeded));
				FsmEditor.OnFsmControlsChanged = (Action<Fsm>)Delegate.Combine(FsmEditor.OnFsmControlsChanged, new Action<Fsm>(CheckIfResetIsNeeded));
			}
		}

		public void Reset()
		{
			RefreshTemplate();
			Init();
			if (OnReset != null)
			{
				OnReset();
			}
		}

		private void CheckIfResetIsNeeded(Fsm changedFsm)
		{
			if (changedFsm == fsm || (fsmComponent != null && changedFsm.UsedInTemplate == fsmComponent.FsmTemplate))
			{
				needsReset = true;
			}
		}

		public static void AddSettingsMenuItems(GenericMenu menu)
		{
			menu.AddItem(new GUIContent("Show Enabled Checkboxes"), showEnableCheckBoxes, () =>
			{
				showEnableCheckBoxes = !showEnableCheckBoxes;
			});
			menu.AddItem(new GUIContent("Show FSMs With No Controls"), showEmptyFSMs, () =>
			{
				showEmptyFSMs = !showEmptyFSMs;
			});
		}

		public void OnGUI()
		{
			if (fsm == null)
			{
				GUILayout.FlexibleSpace();
				return;
			}
			if (needsReset)
			{
				Reset();
			}
			FsmEditorStyles.Init();
			panelWidth = EditorGUIUtility.currentViewWidth;
			EditorGUIUtility.labelWidth = panelWidth * 0.4f;
			EditorGUIUtility.hierarchyMode = UnityInspectorMode;
			FsmVariableEditor.UnityInspectorMode = UnityInspectorMode;
			owner.BeginEditing("Edit FSM");
			DoControlsGUI();
			if (owner.EndEditing())
			{
				UpdateExposedVariables();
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

		private void DoControlsGUI()
		{
			if (fsmComponent == null || (!showEmptyFSMs && controlsCount == 0))
			{
				return;
			}
			Rect rect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none, GUILayout.Height(26f));
			if (UnityInspectorMode)
			{
				rect.x -= 4f;
				rect.width += 4f;
			}
			if (Event.current.type == EventType.Repaint)
			{
				FsmEditorStyles.SectionHeader.Draw(rect);
			}
			if (showEnableCheckBoxes)
			{
				checkboxRect.Set(rect.x + 2f, rect.yMax - 24f, 16f, 16f);
				fsmComponent.enabled = GUI.Toggle(checkboxRect, fsmComponent.enabled, "");
			}
			int num = (showEnableCheckBoxes ? 18 : 4);
			fsmTitleRect.Set(rect.x + (float)num, rect.yMax - 23f, panelWidth - (float)num, 18f);
			if (GUI.Button(fsmTitleRect, new GUIContent(fsm.Name, fsm.Description), FsmEditorStyles.BoldLabel))
			{
				if (Event.current.button == 0)
				{
					FsmEditor.Open(fsmComponent);
				}
				else
				{
					GenericMenu genericMenu = new GenericMenu();
					AddSettingsMenuItems(genericMenu);
					genericMenu.ShowAsContext();
				}
			}
			EditorGUIUtility.AddCursorRect(rect, MouseCursor.Link);
			if (inputVariables.Count > 0)
			{
				FsmVariable.DoVariableListGUI(inputVariables);
			}
			DoEventButtons();
			GUILayout.Space(10f);
			if (GUI.changed)
			{
				FsmEditor.RepaintAll();
			}
		}

		private void DoEventButtons()
		{
			Fsm fsm;
			if (Application.isPlaying)
			{
				fsm = this.fsm;
			}
			else
			{
				fsm = ((this.fsm.Template != null) ? this.fsm.Template.fsm : this.fsm);
			}
			if (fsm != null && fsm.ExposedEvents.Count != 0)
			{
				FsmInspector.DoEventButtons(fsm);
			}
		}

		private void BuildControls()
		{
			if (fsm != null)
			{
				BuildFsmVariableList();
				controlsCount = inputVariables.Count + fsm.ExposedEvents.Count;
			}
			else
			{
				controlsCount = 0;
			}
		}

		[Localizable(false)]
		private void BuildFsmVariableList()
		{
			List<FsmVariable> fsmVariableList = FsmVariable.GetFsmVariableList(owner);
			foreach (FsmVariable item in fsmVariableList)
			{
				item.NamedVar.Init();
			}
			inputVariables = fsmVariableList.Where((FsmVariable x) => x.ShowInInspector).ToList();
		}

		private void RefreshTemplate()
		{
			if (!(fsmComponent == null) && !(SelectedTemplate == null))
			{
				FsmVariables source = new FsmVariables(fsm.Variables);
				fsmComponent.SetFsmTemplate(SelectedTemplate);
				fsm.Variables.OverrideVariableValues(source);
				BuildFsmVariableList();
				if (Event.current != null)
				{
					HandleUtility.Repaint();
				}
			}
		}
	}
}
