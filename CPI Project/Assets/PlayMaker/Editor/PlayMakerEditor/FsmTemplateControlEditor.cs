using System.Collections.Generic;
using System.Linq;
using HutongGames.PlayMaker;
using HutongGames.PlayMakerEditor;
using UnityEditor;
using UnityEngine;

public class FsmTemplateControlEditor
{
	private class Parameter
	{
		public readonly FsmVarOverride var;

		public readonly string category;

		public Parameter(FsmVariables variables, FsmVarOverride var)
		{
			this.var = var;
			category = variables.GetCategory(var.variable);
		}
	}

	private static readonly Dictionary<FsmTemplateControl, FsmTemplateControlEditor> editorLookup = new Dictionary<FsmTemplateControl, FsmTemplateControlEditor>();

	private readonly FsmTemplateControl target;

	private List<Parameter> inputs;

	private List<Parameter> outputs;

	private readonly object[] outputAttributes;

	private readonly object[] inputAttributes;

	public static void ClearCache()
	{
		editorLookup.Clear();
	}

	public static FsmTemplateControlEditor GetEditor(FsmTemplateControl fsmTemplateControl)
	{
		if (!editorLookup.TryGetValue(fsmTemplateControl, out var value))
		{
			value = new FsmTemplateControlEditor(fsmTemplateControl);
			editorLookup.Add(fsmTemplateControl, value);
		}
		return value;
	}

	public FsmTemplateControlEditor(FsmTemplateControl fsmTemplateControl)
	{
		target = fsmTemplateControl;
		inputAttributes = new object[1]
		{
			new HideTypeFilter()
		};
		outputAttributes = new object[2]
		{
			new HideTypeFilter(),
			new UIHintAttribute(UIHint.Variable)
		};
		Init();
	}

	private void Init()
	{
		target.Init();
		inputs = new List<Parameter>();
		FsmVarOverride[] inputVariables = target.inputVariables;
		foreach (FsmVarOverride var in inputVariables)
		{
			inputs.Add(new Parameter(target.fsmVariables, var));
		}
		outputs = new List<Parameter>();
		inputVariables = target.outputVariables;
		foreach (FsmVarOverride var2 in inputVariables)
		{
			outputs.Add(new Parameter(target.fsmVariables, var2));
		}
		inputs = inputs.OrderBy((Parameter x) => x.category + "_" + x.var.Name).ToList();
		outputs = outputs.OrderBy((Parameter x) => x.category + "_" + x.var.Name).ToList();
	}

	public void OnGUI()
	{
		GUILayout.Space(2f);
		switch (target.targetType)
		{
		case FsmTemplateControl.TargetType.FsmTemplate:
			DoTemplateSelection();
			break;
		case FsmTemplateControl.TargetType.PlayMakerFSM:
			DoFsmComponentSelection();
			break;
		}
		if (target.target != null)
		{
			if (target.ShowInputs)
			{
				DoInputs();
			}
			if (target.ShowOutputs)
			{
				DoOutputs();
			}
			if (target.ShowEvents)
			{
				DoEvents();
			}
		}
	}

	private void DoTemplateSelection()
	{
		GUILayout.BeginHorizontal();
		FsmTemplate fsmTemplate = (FsmTemplate)EditorGUILayout.ObjectField(target.fsmTemplate, typeof(FsmTemplate), false);
		if (GUILayout.Button(new GUIContent(Strings.Label_Browse, Strings.Tooltip_Browse_Templates), FsmEditorStyles.InlineButton, GUILayout.MaxWidth(30f)))
		{
			Templates.DoSelectTemplateMenu(target.fsmTemplate, ClearTemplate, SelectTemplate);
			GUIUtility.ExitGUI();
		}
		if (fsmTemplate != null)
		{
			if (!Application.isPlaying)
			{
				if (GUILayout.Button(Strings.Command_Edit, FsmEditorStyles.InlineButton, GUILayout.Width(45f)))
				{
					FsmEditor.SelectTemplateDelayed(fsmTemplate);
					Keyboard.ResetFocus(immediate: true);
				}
			}
			else if (FsmEditorGUILayout.ButtonNoGuiChanged(Strings.Command_Show, FsmEditorStyles.InlineButton, GUILayout.Width(45f)))
			{
				FsmEditor.SelectFsmDelayed(target.RunFsm);
				Keyboard.ResetFocus(immediate: true);
			}
		}
		else if (GUILayout.Button(Strings.Command_New, FsmEditorStyles.InlineButton, GUILayout.Width(45f)))
		{
			FsmTemplate fsmTemplate2 = EditFsmTemplate.CreateTemplateAsset();
			if (fsmTemplate2 != null)
			{
				fsmTemplate = fsmTemplate2;
			}
		}
		GUILayout.EndHorizontal();
		if (fsmTemplate != null && !string.IsNullOrEmpty(fsmTemplate.Description))
		{
			GUILayout.Label(fsmTemplate.Description, FsmEditorStyles.LabelWithWordWrap);
		}
		if (fsmTemplate != target.fsmTemplate)
		{
			SelectTemplate(fsmTemplate);
			GUIUtility.ExitGUI();
		}
	}

	private void DoFsmComponentSelection()
	{
		GUILayout.BeginHorizontal();
		PlayMakerFSM playMakerFSM = (PlayMakerFSM)EditorGUILayout.ObjectField(target.fsmComponent, typeof(PlayMakerFSM), true);
		if (playMakerFSM != null && GUILayout.Button(Strings.Command_Edit, FsmEditorStyles.InlineButton, GUILayout.Width(45f)))
		{
			FsmEditor.SelectFsmDelayed(playMakerFSM.Fsm);
		}
		GUILayout.EndHorizontal();
		if (playMakerFSM == null)
		{
			EditorGUILayout.HelpBox("Select a PlayMakerFSM in the scene.", MessageType.None);
		}
		else if (!string.IsNullOrEmpty(playMakerFSM.FsmDescription))
		{
			GUILayout.Label(playMakerFSM.FsmDescription, FsmEditorStyles.LabelWithWordWrap);
		}
		if (playMakerFSM != target.fsmComponent)
		{
			SelectComponent(playMakerFSM);
			GUIUtility.ExitGUI();
		}
	}

	private void DoInputs()
	{
		if (inputs.Count == 0)
		{
			return;
		}
		GUILayout.Label("INPUTS", EditorStyles.boldLabel);
		FsmEditorGUILayout.LightDivider();
		string text = "";
		foreach (Parameter input in inputs)
		{
			if (input != null)
			{
				if (!string.IsNullOrEmpty(input.category) && input.category != text)
				{
					GUILayout.Label(input.category, EditorStyles.boldLabel);
					text = input.category;
				}
				NamedVariable namedVar = input.var.fsmVar.NamedVar;
				ActionEditor.SetEditingContext(input.var.fsmVar, namedVar.ObjectType);
				input.var.fsmVar.NamedVar = (NamedVariable)FsmEditor.ActionEditor.EditField(input.var.variable.Name, namedVar.GetType(), namedVar, inputAttributes);
			}
		}
	}

	private void DoOutputs()
	{
		if (outputs.Count == 0)
		{
			return;
		}
		GUILayout.Space(5f);
		GUILayout.Label("OUTPUTS", EditorStyles.boldLabel);
		FsmEditorGUILayout.LightDivider();
		string text = "";
		foreach (Parameter output in outputs)
		{
			if (output != null)
			{
				if (!string.IsNullOrEmpty(output.category) && output.category != text)
				{
					GUILayout.Label(output.category, EditorStyles.boldLabel);
					text = output.category;
				}
				NamedVariable namedVar = output.var.fsmVar.NamedVar;
				ActionEditor.SetEditingContext(output.var.fsmVar, namedVar.ObjectType);
				output.var.fsmVar.NamedVar = (NamedVariable)FsmEditor.ActionEditor.EditField(output.var.variable.Name, namedVar.GetType(), namedVar, outputAttributes);
			}
		}
	}

	private void DoEvents()
	{
		GUILayout.Space(5f);
		GUILayout.Label("EVENTS", EditorStyles.boldLabel);
		FsmEditorGUILayout.LightDivider();
		for (int i = 0; i < target.outputEvents.Length; i++)
		{
			FsmEventMapping fsmEventMapping = target.outputEvents[i];
			ActionEditor.SetEditingContext(target.outputEvents, typeof(FsmEventMapping), i);
			ActionEditor.EventSelector(new GUIContent(fsmEventMapping.fromEvent.Name), fsmEventMapping.toEvent);
		}
	}

	private void ClearTemplate()
	{
		FsmEditor.RecordUndo("Clear Template");
		target.SetFsmTemplate(null);
	}

	private void SelectTemplate(object userdata)
	{
		FsmEditor.RecordUndo("Select Template");
		target.SetFsmTemplate((FsmTemplate)userdata);
		Init();
	}

	private void SelectComponent(object userdata)
	{
		FsmEditor.RecordUndo("Select PlayMakerFSM");
		target.SetFsmComponent((PlayMakerFSM)userdata);
		Init();
	}
}
