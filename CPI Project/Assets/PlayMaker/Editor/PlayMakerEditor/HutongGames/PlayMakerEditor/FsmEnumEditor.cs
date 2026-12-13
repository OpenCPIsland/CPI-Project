using System;
using System.ComponentModel;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	[Localizable(false)]
	public class FsmEnumEditor : FsmVariableEditor
	{
		private readonly FsmEnum fsmEnum;

		public FsmEnumEditor(FsmVariable variable)
			: base(variable)
		{
			fsmEnum = variable.NamedVar as FsmEnum;
			valueProp = serializedOwner.FindProperty(variable.PropertyPath + ".intValue");
		}

		public override void DoValueField(GUIContent label, bool isAsset)
		{
			GUIHelpers.EnumFromIntPropertyField(valueProp, label, fsmEnum.EnumType);
		}

		public override void DoTypeSelector()
		{
			if (VariableTypeMenu.IsTypeAliased(fsmVariable.NamedVar.ObjectType))
			{
				return;
			}
			GUILayout.BeginHorizontal();
			FsmEditorGUILayout.PrefixLabel("Enum Type");
			Rect rect = GUILayoutUtility.GetRect(GUIContent.none, EditorStyles.popup);
			if (GUI.Button(rect, FsmEditorContent.TempContent(fsmVariable.TypeNameShort, fsmVariable.TypeName), EditorStyles.popup))
			{
				if (FsmEditorSettings.UseAdvancedDropdowns)
				{
					VariableTypeDropdown.ShowEnumsTypeDropdown(rect, SelectEnumTypeDropdown);
				}
				else
				{
					VariableTypeMenu.ShowEnumTypesMenu(fsmVariable, SelectEnumType);
				}
			}
			GUILayout.EndHorizontal();
		}

		private void SelectEnumTypeDropdown(object userdata)
		{
			Type objectType = (Type)userdata;
			EditorCommands.ChangeVariableObjectType(fsmVariable, VariableType.Enum, objectType);
			fsmEnum.Init();
		}

		private void SelectEnumType(object userdata)
		{
			VariableTypeMenu.MenuItemSelectionData menuItemSelectionData = (VariableTypeMenu.MenuItemSelectionData)userdata;
			EditorCommands.ChangeVariableObjectType(fsmVariable, menuItemSelectionData.variableType, menuItemSelectionData.objectType);
			fsmEnum.Init();
		}
	}
}
