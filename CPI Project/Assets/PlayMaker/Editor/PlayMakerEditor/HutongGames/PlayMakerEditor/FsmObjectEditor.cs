using System;
using System.ComponentModel;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	[Localizable(false)]
	public class FsmObjectEditor : FsmVariableEditor
	{
		public FsmObjectEditor(FsmVariable variable)
			: base(variable)
		{
		}

		public override void DoValueField(GUIContent label, bool isAsset)
		{
			if (valueProp != null)
			{
				GUIHelpers.ObjectPropertyField(valueProp, label, fsmVariable.ObjectValue, fsmVariable.NamedVar.ObjectType, !isAsset);
			}
			else
			{
				fsmVariable.DoInspectorGUI(label, isAsset);
			}
		}

		public override void DoTypeSelector()
		{
			if (fsmVariable.NamedVar.GetType() != typeof(FsmObject) || VariableTypeMenu.IsTypeAliased(fsmVariable.NamedVar.ObjectType))
			{
				return;
			}
			GUILayout.BeginHorizontal();
			FsmEditorGUILayout.PrefixLabel("Object Type");
			Rect rect = GUILayoutUtility.GetRect(GUIContent.none, EditorStyles.popup);
			if (GUI.Button(rect, FsmEditorContent.TempContent(fsmVariable.TypeNameShort, fsmVariable.TypeName), EditorStyles.popup))
			{
				if (FsmEditorSettings.UseAdvancedDropdowns)
				{
					VariableTypeDropdown.ShowObjectTypeDropdown(rect, SelectObjectTypeDropdown);
				}
				else
				{
					VariableTypeMenu.ShowObjectTypesMenu(fsmVariable, SelectObjectType);
				}
			}
			GUILayout.EndHorizontal();
		}

		private void SelectObjectTypeDropdown(object userdata)
		{
			Type objectType = (Type)userdata;
			EditorCommands.ChangeVariableObjectType(fsmVariable, VariableType.Object, objectType);
		}

		private void SelectObjectType(object userdata)
		{
			VariableTypeMenu.MenuItemSelectionData menuItemSelectionData = (VariableTypeMenu.MenuItemSelectionData)userdata;
			EditorCommands.ChangeVariableObjectType(fsmVariable, menuItemSelectionData.variableType, menuItemSelectionData.objectType);
		}
	}
}
