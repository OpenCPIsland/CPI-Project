using System;
using System.ComponentModel;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	[Localizable(false)]
	public class FsmArrayEditor : FsmVariableEditor
	{
		private readonly FsmArray fsmArray;

		private string sourceArrayPath;

		private SerializedProperty sourceArrayProp;

		private SerializedProperty arraySizeProp;

		private VariableTypeMenu _typeMenu;

		private Vector2 scrollPos;

		private Rect tempRectValue;

		private Quaternion tempQuatValue;

		private VariableTypeMenu typeMenu => _typeMenu ?? (_typeMenu = new VariableTypeMenu());

		public FsmArrayEditor(FsmVariable variable)
			: base(variable)
		{
			fsmArray = variable.NamedVar as FsmArray;
			valueProp = serializedOwner.FindProperty(variable.PropertyPath);
			Init();
		}

		private void Init()
		{
			sourceArrayPath = GetSourceArrayPropertyPath() + ".Array";
			sourceArrayProp = FindProperty(sourceArrayPath);
			arraySizeProp = FindProperty(sourceArrayPath + ".size");
			RefreshHeight();
		}

		private void RefreshHeight()
		{
			if (sourceArrayProp != null)
			{
				bool isExpanded = sourceArrayProp.isExpanded;
				sourceArrayProp.isExpanded = true;
				sourceArrayProp.isExpanded = isExpanded;
			}
		}

		private string GetSourceArrayPropertyPath()
		{
			switch (fsmArray.ElementType)
			{
			case VariableType.Float:
				return "floatValues";
			case VariableType.Int:
			case VariableType.Enum:
				return "intValues";
			case VariableType.Bool:
				return "boolValues";
			case VariableType.GameObject:
			case VariableType.Material:
			case VariableType.Texture:
			case VariableType.Object:
				return "objectReferences";
			case VariableType.String:
				return "stringValues";
			case VariableType.Vector2:
			case VariableType.Vector3:
			case VariableType.Color:
			case VariableType.Rect:
			case VariableType.Quaternion:
				return "vector4Values";
			case VariableType.Unknown:
				return null;
			case VariableType.Array:
				return null;
			default:
				Debug.LogError(fsmArray.VariableType);
				throw new ArgumentOutOfRangeException();
			}
		}

		public override void DoValueField(GUIContent label, bool isAsset)
		{
			bool flag = label != null;
			if (sourceArrayProp == null)
			{
				return;
			}
			sourceArrayProp.isExpanded = !flag || EditorGUILayout.Foldout(sourceArrayProp.isExpanded, label);
			if (sourceArrayProp.isExpanded)
			{
				if (flag)
				{
					EditorGUI.indentLevel++;
				}
				EditorGUI.BeginChangeCheck();
				EditorGUILayout.PropertyField(arraySizeProp);
				if (!FsmVariableEditor.UnityInspectorMode)
				{
					scrollPos = EditorGUILayout.BeginScrollView(scrollPos, GUILayout.ExpandHeight(expand: false));
				}
				EditArrayItems(isAsset);
				if (!FsmVariableEditor.UnityInspectorMode)
				{
					EditorGUILayout.EndScrollView();
				}
				if (flag)
				{
					EditorGUI.indentLevel--;
				}
				if (EditorGUI.EndChangeCheck())
				{
					RefreshHeight();
				}
			}
		}

		private void EditArrayItems(bool isAsset)
		{
			for (int i = 0; i < arraySizeProp.intValue; i++)
			{
				GUIContent label = FsmEditorContent.TempContent("Element " + i);
				SerializedProperty serializedProperty = sourceArrayProp.FindPropertyRelative("data[" + i + "]");
				switch (fsmArray.ElementType)
				{
				case VariableType.Float:
				case VariableType.Int:
				case VariableType.Bool:
				case VariableType.String:
					EditorGUILayout.PropertyField(serializedProperty, label);
					break;
				case VariableType.GameObject:
				case VariableType.Material:
				case VariableType.Texture:
				case VariableType.Object:
					GUIHelpers.ObjectPropertyField(serializedProperty, label, serializedProperty.objectReferenceValue, fsmArray.ObjectType ?? typeof(UnityEngine.Object), !isAsset);
					break;
				case VariableType.Enum:
					GUIHelpers.EnumFromIntPropertyField(serializedProperty, label, fsmArray.ObjectType ?? typeof(None));
					break;
				case VariableType.Vector2:
				{
					Rect vectorRect = GUIHelpers.GetVectorRect();
					EditorGUI.BeginProperty(vectorRect, label, serializedProperty);
					serializedProperty.vector4Value = EditorGUI.Vector2Field(vectorRect, label, serializedProperty.vector4Value);
					EditorGUI.EndProperty();
					break;
				}
				case VariableType.Vector3:
				{
					Rect vectorRect = GUIHelpers.GetVectorRect();
					EditorGUI.BeginProperty(vectorRect, label, serializedProperty);
					serializedProperty.vector4Value = EditorGUI.Vector3Field(vectorRect, label, serializedProperty.vector4Value);
					EditorGUI.EndProperty();
					break;
				}
				case VariableType.Color:
				{
					Rect vectorRect = GUIHelpers.GetSingleLineRect();
					EditorGUI.BeginProperty(vectorRect, label, serializedProperty);
					serializedProperty.vector4Value = EditorGUI.ColorField(vectorRect, label, serializedProperty.vector4Value);
					EditorGUI.EndProperty();
					break;
				}
				case VariableType.Rect:
				{
					Rect vectorRect = GUIHelpers.GetVector4Rect();
					EditorGUI.BeginProperty(vectorRect, label, serializedProperty);
					tempRectValue.Set(serializedProperty.vector4Value.x, serializedProperty.vector4Value.y, serializedProperty.vector4Value.z, serializedProperty.vector4Value.w);
					tempRectValue = EditorGUI.RectField(vectorRect, label, tempRectValue);
					serializedProperty.vector4Value = new Vector4(tempRectValue.x, tempRectValue.y, tempRectValue.width, tempRectValue.height);
					EditorGUI.EndProperty();
					break;
				}
				case VariableType.Quaternion:
				{
					Rect vectorRect = GUIHelpers.GetVectorRect();
					tempQuatValue.Set(serializedProperty.vector4Value.x, serializedProperty.vector4Value.y, serializedProperty.vector4Value.z, serializedProperty.vector4Value.w);
					Vector3 eulerAngles = tempQuatValue.eulerAngles;
					EditorGUI.BeginProperty(vectorRect, label, serializedProperty);
					EditorGUI.BeginChangeCheck();
					eulerAngles = EditorGUI.Vector3Field(vectorRect, label, eulerAngles);
					if (EditorGUI.EndChangeCheck())
					{
						tempQuatValue = Quaternion.Euler(eulerAngles);
						serializedProperty.vector4Value = new Vector4(tempQuatValue.x, tempQuatValue.y, tempQuatValue.z, tempQuatValue.w);
					}
					EditorGUI.EndProperty();
					break;
				}
				default:
					throw new ArgumentOutOfRangeException();
				case VariableType.Unknown:
				case VariableType.Array:
					break;
				}
			}
		}

		public override void DoTypeSelector()
		{
			string text = fsmArray.ElementType.ToString();
			GUILayout.BeginHorizontal();
			EditorGUILayout.PrefixLabel("Array Type");
			if (GUILayout.Button(text, EditorStyles.popup))
			{
				typeMenu.ShowArrayTypeMenu(fsmVariable, SelectArrayType);
			}
			GUILayout.EndHorizontal();
			if (fsmArray.ElementType == VariableType.Object)
			{
				GUILayout.BeginHorizontal();
				EditorGUILayout.PrefixLabel("Object Type");
				if (GUILayout.Button(FsmEditorContent.TempContent(fsmVariable.TypeNameShort, fsmVariable.TypeName), EditorStyles.popup))
				{
					VariableTypeMenu.ShowObjectTypesMenu(fsmVariable, SelectArrayType);
				}
				GUILayout.EndHorizontal();
			}
			else if (fsmArray.ElementType == VariableType.Enum)
			{
				GUILayout.BeginHorizontal();
				GUILayout.Label("Enum Type", GUILayout.Width(96f));
				if (GUILayout.Button(FsmEditorContent.TempContent(fsmVariable.TypeNameShort, fsmVariable.TypeName), EditorStyles.popup))
				{
					VariableTypeMenu.ShowEnumTypesMenu(fsmVariable, SelectArrayType);
				}
				GUILayout.EndHorizontal();
			}
			else if (fsmArray.ElementType == VariableType.Array)
			{
				EditorGUILayout.HelpBox("Nested Arrays are not supported yet!", MessageType.Error);
				fsmArray.Resize(0);
			}
		}

		private void SelectArrayType(object userdata)
		{
			VariableTypeMenu.MenuItemSelectionData menuItemSelectionData = (VariableTypeMenu.MenuItemSelectionData)userdata;
			EditorCommands.ChangeArrayType(fsmVariable, menuItemSelectionData.variableType, menuItemSelectionData.objectType);
			Keyboard.ResetFocus();
			Init();
		}
	}
}
