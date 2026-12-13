using HutongGames.Editor;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class ToolWindow : BaseEditorWindow, IHasCustomMenu
	{
		private enum LockLink : byte
		{
			Auto,
			LockToLeft,
			LockToRight
		}

		private static ToolWindow instance;

		private static FsmTransition editingTransition;

		private static bool showButtonTooltips;

		private static Vector2 scrollPosition;

		private static GUIStyle buttonStyle;

		private static readonly GUIContent buttonLabel = new GUIContent();

		private static FsmTransition selectedGlobalTransition;

		public static void UpdateView()
		{
			if (instance != null)
			{
				instance.Repaint();
			}
		}

		public override void Initialize()
		{
			if (instance == null)
			{
				instance = this;
			}
			isToolWindow = true;
			minSize = new Vector2(200f, 100f);
			showButtonTooltips = EditorPrefs.GetBool("PlayMaker.ToolWindow.ShowButtonTooltips", defaultValue: true);
			buttonStyle = "Button";
		}

		public void OnDisable()
		{
			if (instance == this)
			{
				instance = null;
			}
		}

		void IHasCustomMenu.AddItemsToMenu(GenericMenu menu)
		{
			menu.AddItem(new GUIContent("Show button tooltips."), showButtonTooltips, ToggleButtonTooltips);
		}

		private static void ToggleButtonTooltips()
		{
			showButtonTooltips = !showButtonTooltips;
			EditorPrefs.SetBool("PlayMaker.ToolWindow.ShowButtonTooltips", showButtonTooltips);
		}

		public override void InitWindowTitle()
		{
			SetTitle(Strings.ToolWindow_Title);
		}

		public override void DoGUI()
		{
			if (FsmEditorSettings.ShowHints)
			{
				GUILayout.Box(Strings.Hint_Context_Tools, FsmEditorStyles.HintBox);
			}
			if (FsmEditor.SelectedFsm == null)
			{
				if (Selection.activeGameObject == null)
				{
					EditorGUILayout.HelpBox(Strings.Hint_Select_a_GameObject, MessageType.Info);
				}
				else
				{
					EditGameObject();
				}
				return;
			}
			scrollPosition = GUILayout.BeginScrollView(scrollPosition);
			if (FsmEditor.SelectedTransition != null)
			{
				EditTransition();
			}
			else if (FsmEditor.SelectedState != null)
			{
				EditState();
			}
			else if (FsmEditor.SelectedFsm != null)
			{
				EditFsm();
			}
			GUILayout.EndScrollView();
		}

		private static void EditGameObject()
		{
			Header("Edit GameObject");
			BeginButtonPanel();
			if (Button(Strings.Menu_Add_FSM))
			{
				FsmBuilder.AddFsmToSelected();
			}
			EditorGUI.BeginDisabledGroup(!FsmEditor.Clipboard.CanPaste());
			if (Button(Strings.Menu_Paste_FSM))
			{
				EditorCommands.PasteFsm();
			}
			EditorGUI.EndDisabledGroup();
			Section("Templates");
			if (FsmEditorSettings.ShowHints)
			{
				GUILayout.Box("Templates are re-usable FSMs.\nPasted Templates are independent of the original.\nSelect Use Template if you want to reference the Template instead.", FsmEditorStyles.HintBox);
			}
			if (Button(Strings.Command_Paste_Template))
			{
				GenericMenu genericMenu = new GenericMenu();
				Menus.AddTemplateItems(genericMenu, "", EditorCommands.AddTemplateToSelected);
				genericMenu.ShowAsContext();
			}
			if (Button("Use Template"))
			{
				GenericMenu genericMenu2 = new GenericMenu();
				Menus.AddTemplateItems(genericMenu2, "", EditorCommands.AddFsmAndUseTemplateWithSelected);
				genericMenu2.ShowAsContext();
			}
			EndButtonPanel();
		}

		private static void EditFsm()
		{
			Header("Edit FSM");
			BeginButtonPanel();
			if (Button(Strings.Command_Add_State, "Add a new empty state."))
			{
				AddState();
			}
			EditorGUI.BeginDisabledGroup(!FsmEditor.Clipboard.CanPaste());
			if (Button(Strings.Command_Paste_States, "Paste previously copied States."))
			{
				EditorCommands.PasteStates(FsmGraphView.GetViewCenter());
				FsmEditor.RepaintAll();
			}
			EditorGUI.EndDisabledGroup();
			if (Button(Strings.Command_Paste_Template, "Paste a Template into this FSM.\nNOTE: Pasted states are independent of the original Template. Use Run FSM action if you want to reference the Template instead."))
			{
				GenericMenu genericMenu = new GenericMenu();
				Menus.AddTemplateItems(genericMenu, "", EditorCommands.PasteTemplate);
				genericMenu.ShowAsContext();
			}
			if (Button(Strings.Command_Add_Global_Transition, "Add a new Global Transition and target State."))
			{
				GenericMenu genericMenu2 = new GenericMenu();
				FsmEvent[] events = FsmEditor.SelectedFsm.Events;
				foreach (FsmEvent fsmEvent in events)
				{
					genericMenu2.AddItem(Menus.FormatItem(fsmEvent.Name), on: false, AddGlobalTransition, fsmEvent);
				}
				FsmEvent fsmEvent2 = FsmEvent.GetFsmEvent("FINISHED");
				genericMenu2.AddItem(new GUIContent("FINISHED"), on: false, AddGlobalTransition, fsmEvent2);
				genericMenu2 = ActionEditor.AddCommonEventMenus(genericMenu2, "", null, AddGlobalTransition);
				genericMenu2.ShowAsContext();
			}
			Spacer();
			if (Button(Strings.Menu_GraphView_Copy_FSM, "Copy the FSM to the clipboard."))
			{
				EditorCommands.CopyFsm();
			}
			if (Button(Strings.Menu_GraphView_Save_Template, "Save the FSM as a Template that can be re-used."))
			{
				EditorCommands.SaveFsmAsTemplate();
			}
			Spacer();
			if (Button(Strings.Menu_GraphView_Set_Watermark, "Set the watermark used on the Graph View canvas."))
			{
				EditorCommands.ChooseWatermark();
			}
			if (Button(Strings.Menu_GraphView_Save_Screenshot, "Save a screenshot of the FSM."))
			{
				EditorCommands.SaveScreenshot();
			}
			if (FsmEditor.SelectedTemplate == null)
			{
				Spacer();
				if (Button(Strings.Menu_Add_FSM, "Add another FSM component to this GameObject."))
				{
					Menus.ShowAddFsmContextMenu();
				}
				if (Button("Delete FSM", "Remove this FSM component from the GameObject."))
				{
					EditorCommands.RemoveFsmComponent();
				}
			}
			else
			{
				Section("Template");
				if (FsmEditorSettings.ShowHints)
				{
					GUILayout.Box("The selected FSM is a Template that can be re-used.", FsmEditorStyles.HintBox);
				}
				if (Button(Strings.Menu_GraphView_Add_To_Selected, "Add this Template to selected GameObject"))
				{
					EditorCommands.AddTemplateToSelected(FsmEditor.SelectedTemplate);
				}
				if (Button(Strings.Menu_GraphView_Delete_Template, "Delete this Template asset."))
				{
					EditorCommands.DeleteTemplate();
				}
			}
			EndButtonPanel();
		}

		private static void AddState()
		{
			FsmEditor.GraphView.AddState(FsmGraphView.GetViewCenter());
			FsmEditor.RepaintAll();
		}

		private static void AddGlobalTransition(object userdata)
		{
			if (FsmEditor.SelectedState == null)
			{
				AddState();
			}
			selectedGlobalTransition = EditorCommands.AddGlobalTransitionToSelectedState();
			if (selectedGlobalTransition != null)
			{
				SelectGlobalEvent(userdata);
			}
		}

		private static void SelectGlobalEvent(object userdata)
		{
			FsmEvent fsmEvent = (FsmEvent)userdata;
			FsmEditor.SelectedFsm.AddEvent(fsmEvent);
			EditorCommands.SetTransitionEvent(selectedGlobalTransition, fsmEvent);
			FsmEditor.EventsManager.Reset();
			FsmEditor.EventsManager.SelectEvent(fsmEvent);
			selectedGlobalTransition = null;
		}

		private void EditState()
		{
			Header("Edit State");
			BeginButtonPanel();
			if (Button(Strings.Command_Set_As_Start_State))
			{
				EditorCommands.SetSelectedStateAsStartState();
				FsmEditor.RepaintAll();
			}
			if (Button(Strings.Command_Toggle_Breakpoint))
			{
				EditorCommands.ToggleBreakpointOnSelectedState();
				FsmEditor.RepaintAll();
			}
			if (Button("Save As Template"))
			{
				EditorCommands.SaveSelectionAsTemplate();
			}
			Spacer();
			if (Button(Strings.Command_Copy))
			{
				EditorCommands.CopyStateSelection();
			}
			EditorGUI.BeginDisabledGroup(!FsmEditor.Clipboard.CanPaste());
			if (Button(Strings.Command_Paste))
			{
				EditorCommands.PasteStates(FsmGraphView.GetViewCenter());
				FsmEditor.RepaintAll();
			}
			EditorGUI.EndDisabledGroup();
			if (Button(Strings.Command_Delete))
			{
				FsmEditor.RepaintAll();
				EditorCommands.DeleteMultiSelection();
			}
			Section("Edit Transitions");
			if (FsmEditorSettings.ShowHints)
			{
				GUILayout.Box("Transitions define events that trigger transitions to and from this state.", FsmEditorStyles.HintBox);
			}
			if (Button(Strings.Command_Add_Transition))
			{
				EditorCommands.AddTransitionToSelectedState();
				FsmEditor.RepaintAll();
			}
			if (Button(Strings.Command_Add_Global_Transition))
			{
				EditorCommands.AddGlobalTransitionToSelectedState();
				FsmEditor.RepaintAll();
			}
			EndButtonPanel();
			if (!FsmEditor.SelectedFsm.IsGlobalTransitionToState(FsmEditor.SelectedState))
			{
				return;
			}
			Section("Global Transitions");
			if (FsmEditorSettings.ShowHints)
			{
				GUILayout.Box("Global transitions define events that always trigger a transition to this state.", FsmEditorStyles.HintBox);
			}
			FsmState selectedState = FsmEditor.SelectedState;
			FsmTransition[] globalTransitions = FsmEditor.SelectedFsm.GlobalTransitions;
			foreach (FsmTransition fsmTransition in globalTransitions)
			{
				if (!(fsmTransition.ToState != selectedState.Name))
				{
					GUILayout.BeginHorizontal();
					Rect rect = GUILayoutUtility.GetRect(GUIContent.none, EditorStyles.popup);
					if (GUI.Button(rect, Labels.GetEventLabel(fsmTransition), EditorStyles.popup))
					{
						Menus.ShowTransitionEventSelectionMenu(this, FsmEditor.SelectedFsm, fsmTransition, rect);
					}
					if (FsmEditorGUILayout.DeleteButton())
					{
						EditorCommands.DeleteGlobalTransition(fsmTransition);
						FsmEditor.RepaintAll();
					}
					GUILayout.EndHorizontal();
				}
			}
		}

		private void EditTransition()
		{
			Header("Edit Transition");
			float labelWidth = EditorGUIUtility.labelWidth;
			EditorGUIUtility.labelWidth = 65f;
			FsmState selectedState = FsmEditor.SelectedState;
			FsmTransition selectedTransition = FsmEditor.SelectedTransition;
			GUILayout.BeginHorizontal();
			GUILayout.Label(Strings.Label_Event, GUILayout.MaxWidth(65f));
			Rect rect = GUILayoutUtility.GetRect(GUIContent.none, EditorStyles.popup);
			if (GUI.Button(rect, Labels.GetEventLabel(selectedTransition), EditorStyles.popup))
			{
				Menus.ShowTransitionEventSelectionMenu(this, FsmEditor.SelectedFsm, selectedTransition, rect);
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("To State", GUILayout.MaxWidth(65f));
			if (GUILayout.Button(Labels.GetStateLabel(selectedTransition.ToState), EditorStyles.popup))
			{
				editingTransition = selectedTransition;
				FsmEditorGUILayout.GenerateStateSelectionMenu(FsmEditor.SelectedFsm, selectedTransition.ToState, SelectToState).ShowAsContext();
			}
			GUILayout.EndHorizontal();
			Spacer();
			Spacer();
			BeginButtonPanel();
			EditorGUIUtility.labelWidth = 80f;
			EditorGUILayout.BeginHorizontal();
			EditorGUILayout.PrefixLabel("Link Color");
			GUIHelpers.BeginGuiColor(PlayMakerPrefs.Colors[selectedTransition.ColorIndex]);
			if (GUILayout.Button(GUIContent.none, FsmEditorStyles.ColorSwatch, GUILayout.ExpandWidth(expand: true), GUILayout.Height(16f)))
			{
				Menus.AddColorMenu(new GenericMenu(), "", selectedState.ColorIndex, EditorCommands.SetTransitionColorIndex).ShowAsContext();
			}
			GUIHelpers.EndGuiColor();
			EditorGUILayout.EndHorizontal();
			FsmTransition.CustomLinkStyle customLinkStyle = (FsmTransition.CustomLinkStyle)(object)EditorGUILayout.EnumPopup("Link Style", selectedTransition.LinkStyle);
			if (customLinkStyle != selectedTransition.LinkStyle)
			{
				EditorCommands.SetTransitionLinkStyle(customLinkStyle);
			}
			FsmTransition.CustomLinkConstraint customLinkConstraint = (FsmTransition.CustomLinkConstraint)(object)EditorGUILayout.EnumPopup("Link Start", (LockLink)selectedTransition.LinkConstraint);
			if (customLinkConstraint != selectedTransition.LinkConstraint)
			{
				EditorCommands.SetTransitionLinkConstraint(customLinkConstraint);
			}
			FsmTransition.CustomLinkTarget customLinkTarget = (FsmTransition.CustomLinkTarget)(object)EditorGUILayout.EnumPopup("Link End", (LockLink)selectedTransition.LinkTarget);
			if (customLinkTarget != selectedTransition.LinkTarget)
			{
				EditorCommands.SetTransitionLinkTarget(customLinkTarget);
			}
			Spacer();
			Spacer();
			if (Button("Move Up"))
			{
				EditorCommands.MoveTransitionUp(selectedTransition);
			}
			if (Button("Move Down"))
			{
				EditorCommands.MoveTransitionDown(selectedTransition);
			}
			Spacer();
			if (Button("Delete Transition"))
			{
				EditorCommands.DeleteTransition(selectedState, selectedTransition);
				FsmEditor.Selection.SelectTransition(null);
				FsmEditor.RepaintAll();
			}
			EndButtonPanel();
			EditorGUIUtility.labelWidth = labelWidth;
		}

		private static void SelectToState(object userdata)
		{
			string toState = userdata as string;
			EditorCommands.SetTransitionTarget(editingTransition, toState);
			FsmEditor.RepaintAll();
		}

		private static void Header(string label)
		{
			Spacer();
			GUILayout.Label(label, FsmEditorStyles.CenteredLabel);
			Spacer();
		}

		private static void Section(string label)
		{
			Spacer();
			GUILayout.Label(label, FsmEditorStyles.CenteredLabel);
			Spacer();
		}

		private static void BeginButtonPanel()
		{
			GUILayout.BeginHorizontal();
			GUILayout.Space(20f);
			GUILayout.BeginVertical();
		}

		private static void EndButtonPanel()
		{
			GUILayout.EndVertical();
			GUILayout.Space(20f);
			GUILayout.EndHorizontal();
		}

		private static bool Button(string label)
		{
			return GUILayout.Button(label, buttonStyle);
		}

		private static bool Button(string label, string tooltip)
		{
			buttonLabel.text = label;
			buttonLabel.tooltip = tooltip;
			return GUILayout.Button(buttonLabel, buttonStyle);
		}

		private static void Spacer()
		{
			GUILayout.Space(10f);
		}
	}
}
