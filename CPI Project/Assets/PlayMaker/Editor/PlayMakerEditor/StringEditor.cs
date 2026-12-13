using System.Collections.Generic;
using System.Reflection;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using HutongGames.PlayMakerEditor;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

public static class StringEditor
{
	private static FsmString editingVariable;

	private static object editingObject;

	private static FieldInfo editingField;

	private static void SetStringValue(object userdata)
	{
		Keyboard.ResetFocus();
		FsmEditor.RecordUndo("Edit Action");
		if (editingVariable != null)
		{
			editingVariable.Value = userdata as string;
		}
		else if (editingObject != null && editingField != null)
		{
			editingField.SetValue(editingObject, userdata as string);
		}
	}

	public static void AnimatorFloatPopup(GameObject go, FsmString variable, object obj = null, FieldInfo field = null)
	{
		DoAnimatorParameterPopup(go, UnityEngine.AnimatorControllerParameterType.Float, variable, obj, field);
	}

	public static void AnimatorIntPopup(GameObject go, FsmString variable, object obj = null, FieldInfo field = null)
	{
		DoAnimatorParameterPopup(go, UnityEngine.AnimatorControllerParameterType.Int, variable, obj, field);
	}

	public static void AnimatorBoolPopup(GameObject go, FsmString variable, object obj = null, FieldInfo field = null)
	{
		DoAnimatorParameterPopup(go, UnityEngine.AnimatorControllerParameterType.Bool, variable, obj, field);
	}

	public static void AnimatorTriggerPopup(GameObject go, FsmString variable, object obj = null, FieldInfo field = null)
	{
		DoAnimatorParameterPopup(go, UnityEngine.AnimatorControllerParameterType.Trigger, variable, obj, field);
	}

	private static void DoAnimatorParameterPopup(GameObject go, UnityEngine.AnimatorControllerParameterType parameterType, FsmString variable, object obj = null, FieldInfo field = null)
	{
		if (FsmEditorGUILayout.BrowseButton(go != null, string.Format(Strings.Tooltip_Browse_Animator_Parameters, parameterType)))
		{
			editingVariable = variable;
			editingObject = obj;
			editingField = field;
			DoAnimatorParameterMenu(go, parameterType);
		}
	}

	private static void DoAnimatorParameterMenu(GameObject go, UnityEngine.AnimatorControllerParameterType parameterType)
	{
		GenericMenu genericMenu = new GenericMenu();
		foreach (string animatorParameterName in GetAnimatorParameterNames(go, parameterType))
		{
			genericMenu.AddItem(new GUIContent(animatorParameterName), on: false, SetStringValue, animatorParameterName);
		}
		if (genericMenu.GetItemCount() == 0)
		{
			genericMenu.AddDisabledItem(new GUIContent(string.Format(Strings.Menu_No_Animator_Parameters, parameterType)));
		}
		genericMenu.ShowAsContext();
	}

	public static IEnumerable<string> GetAnimatorParameterNames(GameObject go, UnityEngine.AnimatorControllerParameterType ofType)
	{
		List<string> list = new List<string>();
		Animator component = go.GetComponent<Animator>();
		if (component == null)
		{
			return list;
		}
		UnityEditor.Animations.AnimatorController animatorController = (UnityEditor.Animations.AnimatorController)AssetDatabase.LoadAssetAtPath(AssetDatabase.GetAssetPath(component.runtimeAnimatorController), typeof(UnityEditor.Animations.AnimatorController));
		if (animatorController == null)
		{
			return list;
		}
		UnityEngine.AnimatorControllerParameter[] parameters = animatorController.parameters;
		foreach (UnityEngine.AnimatorControllerParameter animatorControllerParameter in parameters)
		{
			if (animatorControllerParameter.type == ofType)
			{
				list.Add(animatorControllerParameter.name);
			}
		}
		return list;
	}

	public static void AnimationNamePopup(GameObject go, FsmString variable, object obj = null, FieldInfo field = null)
	{
		if (FsmEditorGUILayout.BrowseButton(go != null, Strings.Tooltip_Browse_Animations_on_GameObject))
		{
			editingVariable = variable;
			editingObject = obj;
			editingField = field;
			DoAnimationNameMenu(go);
		}
	}

	private static void DoAnimationNameMenu(GameObject go)
	{
		GenericMenu genericMenu = new GenericMenu();
		AnimationClip[] animationClips = AnimationUtility.GetAnimationClips(go);
		foreach (AnimationClip animationClip in animationClips)
		{
			if (animationClip != null)
			{
				genericMenu.AddItem(new GUIContent(animationClip.name), on: false, SetStringValue, animationClip.name);
			}
		}
		if (genericMenu.GetItemCount() == 0)
		{
			genericMenu.AddDisabledItem(new GUIContent(Strings.Label_No_Animations_On_Object));
		}
		genericMenu.ShowAsContext();
	}

	public static void SortingLayerNamePopup(GUIContent label, FsmString variable, object obj = null, FieldInfo field = null)
	{
		EditorGUILayout.PrefixLabel(label, EditorStyles.popup);
		if (GUILayout.Button(variable.Value, EditorStyles.popup))
		{
			editingVariable = variable;
			editingObject = obj;
			editingField = field;
			DoSortingLayerMenu();
		}
	}

	public static void SortingLayerNameBrowseButton(FsmString variable, object obj = null, FieldInfo field = null)
	{
		if (FsmEditorGUILayout.BrowseButton(enabled: true, Strings.Label_Sorting_Layers))
		{
			editingVariable = variable;
			editingObject = obj;
			editingField = field;
			DoSortingLayerMenu();
		}
	}

	private static void DoSortingLayerMenu()
	{
		GenericMenu genericMenu = new GenericMenu();
		string[] array = EditorHacks.UpdateSortingLayerNames();
		foreach (string text in array)
		{
			genericMenu.AddItem(new GUIContent(text), on: false, SetStringValue, text);
		}
		genericMenu.ShowAsContext();
	}

	public static void TagPopup(GUIContent label, FsmString variable, object obj = null, FieldInfo field = null)
	{
		FsmEditorGUILayout.PrefixLabel(label, EditorStyles.popup);
		if (GUILayout.Button(variable.Value, EditorStyles.popup))
		{
			editingVariable = variable;
			editingObject = obj;
			editingField = field;
			DoTagMenu();
		}
	}

	private static void DoTagMenu()
	{
		GenericMenu genericMenu = new GenericMenu();
		string value = editingVariable.Value;
		List<string> list = new List<string>();
		list.Add("<Any Tag>");
		list.AddRange(InternalEditorUtility.tags);
		foreach (string item in list)
		{
			genericMenu.AddItem(new GUIContent(item), item == value || (item == "<Any Tag>" && value == ""), SetStringValue, (item != "<Any Tag>") ? item : "");
		}
		genericMenu.ShowAsContext();
	}

	public static void LayerNamePopup(GUIContent label, FsmString variable, object obj = null, FieldInfo field = null)
	{
		EditorGUILayout.PrefixLabel(label, EditorStyles.popup);
		if (GUILayout.Button(variable.Value, EditorStyles.popup))
		{
			editingVariable = variable;
			editingObject = obj;
			editingField = field;
			DoLayerMenu();
		}
	}

	private static void DoLayerMenu()
	{
		GenericMenu genericMenu = new GenericMenu();
		for (int i = 0; i < 32; i++)
		{
			string text = LayerMask.LayerToName(i);
			if (!string.IsNullOrEmpty(text))
			{
				genericMenu.AddItem(new GUIContent(text), on: false, SetStringValue, text);
			}
		}
		genericMenu.ShowAsContext();
	}

	public static void FsmNamePopup(GameObject go, FsmString variable, object obj = null, FieldInfo field = null)
	{
		if (FsmEditorGUILayout.BrowseButton(go != null, Strings.Tooltip_Browse_FSMs_on_GameObject))
		{
			editingVariable = variable;
			editingObject = obj;
			editingField = field;
			DoFsmNameMenu(go);
		}
	}

	private static void DoFsmNameMenu(GameObject go)
	{
		GenericMenu genericMenu = new GenericMenu();
		foreach (Fsm fsm in FsmEditor.FsmList)
		{
			if (fsm.GameObject == go)
			{
				genericMenu.AddItem(new GUIContent(fsm.Name), on: false, SetStringValue, fsm.Name);
			}
		}
		if (genericMenu.GetItemCount() == 0)
		{
			genericMenu.AddDisabledItem(new GUIContent(Strings.Label_None));
		}
		genericMenu.ShowAsContext();
	}

	public static void VariablesPopup(GameObject go, string fsmName, UIHint hint, FsmString variable)
	{
		if (FsmEditorGUILayout.BrowseButton(go != null, Strings.Tooltip_Browse_variables_in_FSM))
		{
			editingVariable = variable;
			DoVariablesMenu(go, fsmName, hint);
		}
	}

	private static void DoVariablesMenu(GameObject go, string fsmName, UIHint hint)
	{
		GenericMenu genericMenu = new GenericMenu();
		foreach (Fsm fsm in FsmEditor.FsmList)
		{
			if (fsm.GameObject == go && fsm.Name == fsmName)
			{
				NamedVariable[] namedVariables = fsm.Variables.GetNamedVariables(GetVariableType(hint));
				foreach (NamedVariable namedVariable in namedVariables)
				{
					genericMenu.AddItem(Menus.FormatItem(namedVariable.Name), on: false, SetStringValue, namedVariable.Name);
				}
			}
		}
		if (genericMenu.GetItemCount() == 0)
		{
			genericMenu.AddDisabledItem(new GUIContent(Strings.Label_None));
		}
		genericMenu.ShowAsContext();
	}

	public static VariableType GetVariableType(UIHint hint)
	{
		switch (hint)
		{
		case UIHint.FsmFloat:
			return VariableType.Float;
		case UIHint.FsmInt:
			return VariableType.Int;
		case UIHint.FsmBool:
			return VariableType.Bool;
		case UIHint.FsmString:
			return VariableType.String;
		case UIHint.FsmVector2:
			return VariableType.Vector2;
		case UIHint.FsmVector3:
			return VariableType.Vector3;
		case UIHint.FsmGameObject:
			return VariableType.GameObject;
		case UIHint.FsmColor:
			return VariableType.Color;
		case UIHint.FsmMaterial:
			return VariableType.Material;
		case UIHint.FsmTexture:
			return VariableType.Texture;
		case UIHint.FsmQuaternion:
			return VariableType.Quaternion;
		case UIHint.FsmRect:
			return VariableType.Rect;
		case UIHint.FsmObject:
			return VariableType.Object;
		case UIHint.FsmEnum:
			return VariableType.Enum;
		case UIHint.FsmArray:
			return VariableType.Array;
		default:
			Debug.LogError(string.Format(Strings.Error_Unrecognized_variable_type__, hint));
			return VariableType.Unknown;
		}
	}
}
