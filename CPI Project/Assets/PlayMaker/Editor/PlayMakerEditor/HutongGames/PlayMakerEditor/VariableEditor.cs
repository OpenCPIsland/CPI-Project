using System;
using System.Globalization;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public static class VariableEditor
	{

		private static FsmEnum editingFsmEnumType;

		public static bool DebugVariables { get; set; }

		private static void RecordUndo(string edit = "Edit Action")
		{
			FsmEditor.RecordUndo(edit);
		}

		private static bool VariableToggle(bool useVariable)
		{
			GUILayout.Space(-2f);
			GUI.backgroundColor = Color.white;
			FsmEditorContent.VariableButton.tooltip = ((!DragAndDropManager.IsDragging) ? Strings.Tooltip_Use_Variable : null);
			return GUILayout.Toggle(useVariable, FsmEditorContent.VariableButton, FsmEditorStyles.MiniToggle);
		}

		private static NamedVariable VariableToggle(NamedVariable variable, string label)
		{
			bool flag = VariableToggle(variable.UseVariable);
			if (flag != variable.UseVariable)
			{
				Keyboard.ResetFocus();
				variable = variable.GetNewVariableOfSameType();
				if (flag)
				{
					variable.UseVariable = true;
					if (EditorGUI.actionKey && FsmEditor.DisconnectCheck())
					{
						string name = Labels.EnforceNamingConvention(label.Trim('*'));
						return EditorCommands.AddVariable(variable.GetVariableType(), name);
					}
				}
			}
			return variable;
		}

		public static void DebugVariableValue(INamedVariable variable)
		{
			if (variable == null)
			{
				return;
			}
			Rect rect = GUILayoutUtility.GetRect(GUIContent.none, EditorStyles.textField);
			if (FsmEditorStyles.UsingFlatStyle)
			{
				rect.y++;
			}
			switch (variable.VariableType)
			{
			case VariableType.Float:
			case VariableType.Int:
			case VariableType.Bool:
			case VariableType.String:
			case VariableType.Vector2:
			case VariableType.Vector3:
			case VariableType.Rect:
			case VariableType.Quaternion:
			case VariableType.Array:
			case VariableType.Enum:
				FsmEditorGUI.ReadonlyTextField(rect, variable.DebugString());
				break;
			case VariableType.GameObject:
				FsmEditorGUI.ReadonlyObjectField(rect, ((FsmGameObject)variable).Value, typeof(GameObject));
				break;
			case VariableType.Material:
				FsmEditorGUI.ReadonlyObjectField(rect, ((FsmMaterial)variable).Value, typeof(Material));
				break;
			case VariableType.Texture:
				FsmEditorGUI.ReadonlyObjectField(rect, ((FsmTexture)variable).Value, typeof(Texture));
				break;
			case VariableType.Object:
				FsmEditorGUI.ReadonlyObjectField(rect, ((FsmObject)variable).Value, variable.ObjectType);
				break;
			case VariableType.Color:
				FsmEditorGUI.ReadonlyTextField(rect, variable.ToString());
				if (Event.current.type == EventType.Repaint && variable.RawValue != null)
				{
					Color color = (Color)variable.RawValue;
					rect.x = rect.width - 37f;
					rect.width = 40f;
					rect.height = EditorGUIUtility.singleLineHeight;
					Color color2 = GUI.color;
					GUI.color = color;
					FsmEditorStyles.ColorSwatch.Draw(rect, GUIContent.none, 0);
					GUI.color = color2;
				}
				break;
			default:
				throw new ArgumentOutOfRangeException();
			case VariableType.Unknown:
				break;
			}
		}

		private static void EndVariableEditor(INamedVariable variable)
		{
			EditorGUILayout.EndHorizontal();
			if (variable != null && DebugVariables && variable.UseVariable && !string.IsNullOrEmpty(variable.Name))
			{
				DebugVariableValue(variable);
			}
		}

		public static bool IsReallyAssignableFrom(this Type t, Type other)
		{
			if (t.IsAssignableFrom(other))
			{
				return true;
			}
			return t.GetMethod("op_Implicit", new Type[1] { other }) != null;
		}

		private static FsmVar DoFsmVarPopup(GUIContent label, Fsm fsm, FsmVar fsmVar, VariableType typeConstraint, Type objectConstraint)
		{
			ActionEditor.DoVariableSelector(label, fsm, fsmVar.Type, fsmVar.NamedVar, typeConstraint, objectConstraint);
			fsmVar.useVariable = true;
			return fsmVar;
		}

		public static FsmVar FsmVarPopup(GUIContent label, Fsm fsm, FsmVar fsmVar, VariableType variableType = VariableType.Unknown, Type objectConstraint = null)
		{
			EditorGUILayout.BeginHorizontal();
			fsmVar = DoFsmVarPopup(label, fsm, fsmVar, variableType, objectConstraint);
			EndVariableEditor(fsmVar.NamedVar);
			return fsmVar;
		}

		private static FsmFloat DoFsmFloatPopup(GUIContent label, Fsm fsm, FsmFloat fsmFloat)
		{
			ActionEditor.DoVariableSelector(label, fsm, VariableType.Float, fsmFloat);
			fsmFloat.UseVariable = true;
			return fsmFloat;
		}

		public static FsmFloat FsmFloatPopup(GUIContent label, Fsm fsm, FsmFloat fsmFloat)
		{
			EditorGUILayout.BeginHorizontal();
			fsmFloat = DoFsmFloatPopup(label, fsm, fsmFloat);
			EndVariableEditor(fsmFloat);
			return fsmFloat;
		}

		public static FsmFloat FsmFloatField(GUIContent label, Fsm fsm, FsmFloat fsmFloat)
		{
			EditorGUILayout.BeginHorizontal();
			if (fsmFloat.UseVariable)
			{
				fsmFloat = DoFsmFloatPopup(label, fsm, fsmFloat);
			}
			else
			{
				EditorGUI.BeginChangeCheck();
				float value = EditorGUILayout.FloatField(label, fsmFloat.Value);
				if (EditorGUI.EndChangeCheck())
				{
					RecordUndo();
					fsmFloat.Value = value;
				}
			}
			fsmFloat = (FsmFloat)VariableToggle(fsmFloat, label.text);
			EndVariableEditor(fsmFloat);
			return fsmFloat;
		}

		public static FsmFloat FsmFloatSlider(GUIContent label, Fsm fsm, FsmFloat fsmFloat, float minSliderValue, float maxSliderValue)
		{
			EditorGUILayout.BeginHorizontal();
			if (fsmFloat.UseVariable)
			{
				fsmFloat = DoFsmFloatPopup(label, fsm, fsmFloat);
			}
			else
			{
				EditorGUI.BeginChangeCheck();
				float value = FsmEditorGUILayout.FloatSlider(label, fsmFloat.Value, minSliderValue, maxSliderValue);
				if (EditorGUI.EndChangeCheck())
				{
					RecordUndo();
					fsmFloat.Value = value;
				}
			}
			fsmFloat = (FsmFloat)VariableToggle(fsmFloat, label.text);
			EndVariableEditor(fsmFloat);
			return fsmFloat;
		}

		public static FsmInt FsmIntSlider(GUIContent label, Fsm fsm, FsmInt fsmInt, int minSliderValue, int maxSliderValue)
		{
			EditorGUILayout.BeginHorizontal();
			if (fsmInt.UseVariable)
			{
				fsmInt = DoFsmIntPopup(label, fsm, fsmInt);
			}
			else
			{
				EditorGUI.BeginChangeCheck();
				int value = FsmEditorGUILayout.IntSlider(label, fsmInt.Value, minSliderValue, maxSliderValue);
				if (EditorGUI.EndChangeCheck())
				{
					RecordUndo();
					fsmInt.Value = value;
				}
			}
			fsmInt = (FsmInt)VariableToggle(fsmInt, label.text);
			EndVariableEditor(fsmInt);
			return fsmInt;
		}

		private static FsmInt DoFsmIntPopup(GUIContent label, Fsm fsm, FsmInt fsmInt)
		{
			ActionEditor.DoVariableSelector(label, fsm, VariableType.Int, fsmInt);
			fsmInt.UseVariable = true;
			return fsmInt;
		}

		public static FsmInt FsmIntPopup(GUIContent label, Fsm fsm, FsmInt fsmInt)
		{
			EditorGUILayout.BeginHorizontal();
			fsmInt = DoFsmIntPopup(label, fsm, fsmInt);
			EndVariableEditor(fsmInt);
			return fsmInt;
		}

		public static FsmInt FsmIntField(GUIContent label, Fsm fsm, FsmInt fsmInt, object[] attributes)
		{
			EditorGUILayout.BeginHorizontal();
			if (fsmInt.UseVariable)
			{
				fsmInt = DoFsmIntPopup(label, fsm, fsmInt);
			}
			else
			{
				EditorGUI.BeginChangeCheck();
				int value = CustomAttributeHelpers.GetUIHint(attributes) switch
				{
					UIHint.Layer => EditorGUILayout.LayerField(label, Convert.ToInt32(fsmInt.Value, CultureInfo.CurrentCulture)), 
					UIHint.LayerMask => GUIHelpers.LayerMaskField(label, Convert.ToInt32(fsmInt.Value, CultureInfo.CurrentCulture)), 
					_ => EditorGUILayout.IntField(label, fsmInt.Value), 
				};
				if (EditorGUI.EndChangeCheck())
				{
					RecordUndo();
					fsmInt.Value = value;
				}
			}
			fsmInt = (FsmInt)VariableToggle(fsmInt, label.text);
			EndVariableEditor(fsmInt);
			return fsmInt;
		}

		private static FsmBool DoFsmBoolPopup(GUIContent label, Fsm fsm, FsmBool fsmBool)
		{
			ActionEditor.DoVariableSelector(label, fsm, VariableType.Bool, fsmBool);
			fsmBool.UseVariable = true;
			return fsmBool;
		}

		public static FsmBool FsmBoolPopup(GUIContent label, Fsm fsm, FsmBool fsmBool)
		{
			EditorGUILayout.BeginHorizontal();
			fsmBool = DoFsmBoolPopup(label, fsm, fsmBool);
			EndVariableEditor(fsmBool);
			return fsmBool;
		}

		public static FsmBool FsmBoolField(GUIContent label, Fsm fsm, FsmBool fsmBool)
		{
			EditorGUILayout.BeginHorizontal();
			if (fsmBool.UseVariable)
			{
				fsmBool = DoFsmBoolPopup(label, fsm, fsmBool);
			}
			else
			{
				EditorGUI.BeginChangeCheck();
				bool value = EditorGUILayout.Toggle(label, fsmBool.Value);
				if (EditorGUI.EndChangeCheck())
				{
					RecordUndo();
					fsmBool.Value = value;
				}
			}
			fsmBool = (FsmBool)VariableToggle(fsmBool, label.text);
			EndVariableEditor(fsmBool);
			return fsmBool;
		}

		private static FsmString DoFsmStringPopup(GUIContent label, Fsm fsm, FsmString fsmString)
		{
			ActionEditor.DoVariableSelector(label, fsm, VariableType.String, fsmString);
			fsmString.UseVariable = true;
			return fsmString;
		}

		public static FsmString FsmStringPopup(GUIContent label, Fsm fsm, FsmString fsmString)
		{
			EditorGUILayout.BeginHorizontal();
			fsmString = DoFsmStringPopup(label, fsm, fsmString);
			EndVariableEditor(fsmString);
			return fsmString;
		}

		public static FsmString FsmStringField(GUIContent label, Fsm fsm, FsmString fsmString, object[] attributes)
		{
			if (fsmString.UseVariable)
			{
				EditorGUILayout.BeginHorizontal();
				fsmString = DoFsmStringPopup(label, fsm, fsmString);
			}
			else
			{
				if (fsmString.Value == null)
				{
					fsmString.Value = string.Empty;
				}
				EditorGUILayout.BeginHorizontal();
				EditorGUI.BeginChangeCheck();
				string value = fsmString.Value;
				UIHint uIHint = CustomAttributeHelpers.GetUIHint(attributes);
				switch (uIHint)
				{
				case UIHint.AnimatorFloat:
					value = EditorGUILayout.TextField(label, fsmString.Value);
					ActionEditor.AnimatorFloatPopup(fsmString);
					break;
				case UIHint.AnimatorInt:
					value = EditorGUILayout.TextField(label, fsmString.Value);
					ActionEditor.AnimatorIntPopup(fsmString);
					break;
				case UIHint.AnimatorBool:
					value = EditorGUILayout.TextField(label, fsmString.Value);
					ActionEditor.AnimatorBoolPopup(fsmString);
					break;
				case UIHint.AnimatorTrigger:
					value = EditorGUILayout.TextField(label, fsmString.Value);
					ActionEditor.AnimatorTriggerPopup(fsmString);
					break;
				case UIHint.SortingLayer:
					StringEditor.SortingLayerNamePopup(label, fsmString);
					break;
				case UIHint.Tag:
					value = EditorGUILayout.TagField(label, fsmString.Value);
					break;
				case UIHint.TagMenu:
					StringEditor.TagPopup(label, fsmString);
					break;
				case UIHint.Layer:
					StringEditor.LayerNamePopup(label, fsmString);
					break;
				case UIHint.Animation:
					value = EditorGUILayout.TextField(label, fsmString.Value);
					ActionEditor.AnimationNamePopup(fsmString);
					break;
				case UIHint.Script:
					value = ActionEditor.EditComponentName(label, fsmString.Value, typeof(MonoBehaviour));
					ActionEditor.TrySetBehaviourContext(fsmString.Value);
					break;
				case UIHint.Method:
					value = ActionEditor.EditMethodName(label, fsmString.Value, coroutinesOnly: false);
					break;
				case UIHint.Behaviour:
					value = ActionEditor.EditComponentName(label, fsmString.Value, typeof(Behaviour));
					break;
				case UIHint.FsmName:
					value = EditorGUILayout.TextField(label, fsmString.Value);
					ActionEditor.FsmNamePopup(fsmString);
					break;
				case UIHint.FsmEvent:
					value = ActionEditor.EditFsmEvent(label, fsmString.Value);
					break;
				case UIHint.FsmFloat:
				case UIHint.FsmInt:
				case UIHint.FsmBool:
				case UIHint.FsmString:
				case UIHint.FsmVector3:
				case UIHint.FsmGameObject:
				case UIHint.FsmColor:
				case UIHint.FsmRect:
				case UIHint.FsmMaterial:
				case UIHint.FsmTexture:
				case UIHint.FsmQuaternion:
				case UIHint.FsmObject:
				case UIHint.FsmVector2:
				case UIHint.FsmEnum:
				case UIHint.FsmArray:
					value = EditorGUILayout.TextField(label, fsmString.Value);
					ActionEditor.VariablePopup(fsmString, uIHint);
					break;
				case UIHint.ScriptComponent:
					value = ActionEditor.EditScriptName(label, fsmString.Value);
					break;
				case UIHint.TextArea:
				{
					GUILayout.BeginVertical();
					GUILayout.Label(label);
					Rect rect = GUILayoutUtility.GetRect(FsmEditorContent.TempContent(fsmString.Value), FsmEditorStyles.TextArea, GUILayout.MinHeight(44f));
					rect.width = FsmEditor.InspectorPanelWidth - 10f;
					value = EditorGUI.TextArea(rect, fsmString.Value);
					GUILayout.EndVertical();
					break;
				}
				default:
					value = EditorGUILayout.TextField(label, fsmString.Value);
					break;
				}
				if (EditorGUI.EndChangeCheck())
				{
					RecordUndo();
					fsmString.Value = value;
				}
			}
			fsmString = (FsmString)VariableToggle(fsmString, label.text);
			EndVariableEditor(fsmString);
			return fsmString;
		}

		private static FsmRect DoFsmRectPopup(GUIContent label, Fsm fsm, FsmRect fsmRect)
		{
			ActionEditor.DoVariableSelector(label, fsm, VariableType.Rect, fsmRect);
			fsmRect.UseVariable = true;
			return fsmRect;
		}

		public static FsmRect FsmRectPopup(GUIContent label, Fsm fsm, FsmRect fsmRect)
		{
			EditorGUILayout.BeginHorizontal();
			fsmRect = DoFsmRectPopup(label, fsm, fsmRect);
			EndVariableEditor(fsmRect);
			return fsmRect;
		}

		public static FsmRect FsmRectField(GUIContent label, Fsm fsm, FsmRect fsmRect)
		{
			EditorGUILayout.BeginHorizontal();
			if (fsmRect.UseVariable)
			{
				fsmRect = DoFsmRectPopup(label, fsm, fsmRect);
			}
			else
			{
				EditorGUI.BeginChangeCheck();
				Rect value = EditorGUILayout.RectField(label.text, fsmRect.Value);
				if (EditorGUI.EndChangeCheck())
				{
					RecordUndo();
					fsmRect.Value = value;
				}
			}
			fsmRect = (FsmRect)VariableToggle(fsmRect, label.text);
			EndVariableEditor(fsmRect);
			return fsmRect;
		}

		private static FsmQuaternion DoFsmQuaternionPopup(GUIContent label, Fsm fsm, FsmQuaternion fsmQauternion)
		{
			ActionEditor.DoVariableSelector(label, fsm, VariableType.Quaternion, fsmQauternion);
			fsmQauternion.UseVariable = true;
			return fsmQauternion;
		}

		public static FsmQuaternion FsmQuaternionPopup(GUIContent label, Fsm fsm, FsmQuaternion fsmQauternion)
		{
			EditorGUILayout.BeginHorizontal();
			fsmQauternion = DoFsmQuaternionPopup(label, fsm, fsmQauternion);
			EndVariableEditor(fsmQauternion);
			return fsmQauternion;
		}

		public static FsmQuaternion FsmQuaternionField(GUIContent label, Fsm fsm, FsmQuaternion fsmQauternion)
		{
			EditorGUILayout.BeginHorizontal();
			if (fsmQauternion.UseVariable)
			{
				fsmQauternion = DoFsmQuaternionPopup(label, fsm, fsmQauternion);
			}
			else
			{
				Vector3 vector = EditorGUILayout.Vector3Field(label.text, fsmQauternion.Value.eulerAngles);
				if (vector != fsmQauternion.Value.eulerAngles)
				{
					RecordUndo();
					fsmQauternion.Value = Quaternion.Euler(vector);
				}
			}
			fsmQauternion = (FsmQuaternion)VariableToggle(fsmQauternion, label.text);
			EndVariableEditor(fsmQauternion);
			return fsmQauternion;
		}

		private static FsmVector2 DoFsmVector2Popup(GUIContent label, Fsm fsm, FsmVector2 fsmVector2)
		{
			ActionEditor.DoVariableSelector(label, fsm, VariableType.Vector2, fsmVector2);
			fsmVector2.UseVariable = true;
			return fsmVector2;
		}

		public static FsmVector2 FsmVector2Popup(GUIContent label, Fsm fsm, FsmVector2 fsmVector2)
		{
			EditorGUILayout.BeginHorizontal();
			fsmVector2 = DoFsmVector2Popup(label, fsm, fsmVector2);
			EndVariableEditor(fsmVector2);
			return fsmVector2;
		}

		public static FsmVector2 FsmVector2Field(GUIContent label, Fsm fsm, FsmVector2 fsmVector2)
		{
			EditorGUILayout.BeginHorizontal();
			if (fsmVector2.UseVariable)
			{
				fsmVector2 = DoFsmVector2Popup(label, fsm, fsmVector2);
			}
			else
			{
				EditorGUI.BeginChangeCheck();
				Vector2 value = EditorGUILayout.Vector2Field(label.text, fsmVector2.Value);
				if (EditorGUI.EndChangeCheck())
				{
					RecordUndo();
					fsmVector2.Value = value;
				}
			}
			fsmVector2 = (FsmVector2)VariableToggle(fsmVector2, label.text);
			EndVariableEditor(fsmVector2);
			return fsmVector2;
		}

		private static FsmVector3 DoFsmVector3Popup(GUIContent label, Fsm fsm, FsmVector3 fsmVector3)
		{
			ActionEditor.DoVariableSelector(label, fsm, VariableType.Vector3, fsmVector3);
			fsmVector3.UseVariable = true;
			return fsmVector3;
		}

		public static FsmVector3 FsmVector3Popup(GUIContent label, Fsm fsm, FsmVector3 fsmVector3)
		{
			EditorGUILayout.BeginHorizontal();
			fsmVector3 = DoFsmVector3Popup(label, fsm, fsmVector3);
			EndVariableEditor(fsmVector3);
			return fsmVector3;
		}

		public static FsmVector3 FsmVector3Field(GUIContent label, Fsm fsm, FsmVector3 fsmVector3)
		{
			EditorGUILayout.BeginHorizontal();
			if (fsmVector3.UseVariable)
			{
				fsmVector3 = DoFsmVector3Popup(label, fsm, fsmVector3);
			}
			else
			{
				EditorGUI.BeginChangeCheck();
				Vector3 value = EditorGUILayout.Vector3Field(label.text, fsmVector3.Value);
				if (EditorGUI.EndChangeCheck())
				{
					RecordUndo();
					fsmVector3.Value = value;
				}
			}
			fsmVector3 = (FsmVector3)VariableToggle(fsmVector3, label.text);
			EndVariableEditor(fsmVector3);
			return fsmVector3;
		}

		private static FsmColor DoFsmColorPopup(GUIContent label, Fsm fsm, FsmColor fsmColor)
		{
			ActionEditor.DoVariableSelector(label, fsm, VariableType.Color, fsmColor);
			fsmColor.UseVariable = true;
			return fsmColor;
		}

		public static FsmColor FsmColorPopup(GUIContent label, Fsm fsm, FsmColor fsmColor)
		{
			EditorGUILayout.BeginHorizontal();
			fsmColor = DoFsmColorPopup(label, fsm, fsmColor);
			EndVariableEditor(fsmColor);
			return fsmColor;
		}

		public static FsmColor FsmColorField(GUIContent label, Fsm fsm, FsmColor fsmColor)
		{
			EditorGUILayout.BeginHorizontal();
			if (fsmColor.UseVariable)
			{
				fsmColor = DoFsmColorPopup(label, fsm, fsmColor);
			}
			else
			{
				EditorGUI.BeginChangeCheck();
				Color value = EditorGUILayout.ColorField(label, fsmColor.Value);
				if (EditorGUI.EndChangeCheck())
				{
					RecordUndo();
					fsmColor.Value = value;
				}
			}
			fsmColor = (FsmColor)VariableToggle(fsmColor, label.text);
			EndVariableEditor(fsmColor);
			return fsmColor;
		}

		private static FsmGameObject DoFsmGameObjectPopup(GUIContent label, Fsm fsm, FsmGameObject fsmGameObject)
		{
			ActionEditor.DoVariableSelector(label, fsm, VariableType.GameObject, fsmGameObject);
			fsmGameObject.UseVariable = true;
			return fsmGameObject;
		}

		public static FsmGameObject FsmGameObjectPopup(GUIContent label, Fsm fsm, FsmGameObject fsmGameObject)
		{
			EditorGUILayout.BeginHorizontal();
			fsmGameObject = DoFsmGameObjectPopup(label, fsm, fsmGameObject);
			EndVariableEditor(fsmGameObject);
			return fsmGameObject;
		}

		public static FsmGameObject FsmGameObjectField(GUIContent label, Fsm fsm, FsmGameObject fsmGameObject)
		{
			if (label == null)
			{
				label = GUIContent.none;
			}
			EditorGUILayout.BeginHorizontal();
			if (fsmGameObject.UseVariable)
			{
				fsmGameObject = DoFsmGameObjectPopup(label, fsm, fsmGameObject);
			}
			else
			{
				EditorGUI.BeginChangeCheck();
				GameObject value = (GameObject)EditorGUILayout.ObjectField(label, fsmGameObject.Value, typeof(GameObject), !FsmEditor.SelectedFsmIsPersistent());
				if (EditorGUI.EndChangeCheck())
				{
					RecordUndo();
					fsmGameObject.Value = value;
				}
			}
			fsmGameObject = (FsmGameObject)VariableToggle(fsmGameObject, label.text);
			EndVariableEditor(fsmGameObject);
			return fsmGameObject;
		}

		private static FsmObject DoFsmObjectPopup(GUIContent label, Fsm fsm, FsmObject fsmObject, Type objectType)
		{
			ActionEditor.DoVariableSelector(label, fsm, VariableType.Object, fsmObject, VariableType.Object, objectType);
			fsmObject.UseVariable = true;
			return fsmObject;
		}

		public static FsmObject FsmObjectPopup(GUIContent label, Fsm fsm, FsmObject fsmObject, Type objectType)
		{
			EditorGUILayout.BeginHorizontal();
			fsmObject = DoFsmObjectPopup(label, fsm, fsmObject, objectType);
			EndVariableEditor(fsmObject);
			return fsmObject;
		}

		public static FsmObject FsmObjectField(GUIContent label, Fsm fsm, FsmObject fsmObject, Type objectTypeConstraint, object[] attributes)
		{
			if (label == null)
			{
				label = GUIContent.none;
			}
			if (fsmObject == null)
			{
				fsmObject = new FsmObject
				{
					ObjectType = objectTypeConstraint
				};
			}
			EditorGUILayout.BeginHorizontal();
			if (!objectTypeConstraint.IsAssignableFrom(fsmObject.ObjectType))
			{
				fsmObject.ObjectType = objectTypeConstraint;
			}
			if (fsmObject.UseVariable)
			{
				fsmObject = DoFsmObjectPopup(label, fsm, fsmObject, objectTypeConstraint);
			}
			else
			{
				EditorGUI.BeginChangeCheck();
				ObjectPropertyDrawer objectPropertyDrawer = ObjectPropertyDrawers.GetObjectPropertyDrawer(fsmObject.ObjectType);
				UnityEngine.Object value = ((objectPropertyDrawer != null) ? objectPropertyDrawer.OnGUI(label, fsmObject.Value, !FsmEditor.SelectedFsmIsPersistent(), attributes) : EditorGUILayout.ObjectField(label, fsmObject.Value, fsmObject.ObjectType, !FsmEditor.SelectedFsmIsPersistent()));
				if (EditorGUI.EndChangeCheck())
				{
					RecordUndo();
					fsmObject.Value = value;
				}
			}
			fsmObject = (FsmObject)VariableToggle(fsmObject, label.text);
			EndVariableEditor(fsmObject);
			return fsmObject;
		}

		private static FsmMaterial DoFsmMaterialPopup(GUIContent label, Fsm fsm, FsmMaterial fsmObject)
		{
			ActionEditor.DoVariableSelector(label, fsm, VariableType.Material, fsmObject);
			fsmObject.UseVariable = true;
			return fsmObject;
		}

		public static FsmMaterial FsmMaterialPopup(GUIContent label, Fsm fsm, FsmMaterial fsmObject)
		{
			EditorGUILayout.BeginHorizontal();
			fsmObject = DoFsmMaterialPopup(label, fsm, fsmObject);
			EndVariableEditor(fsmObject);
			return fsmObject;
		}

		public static FsmMaterial FsmMaterialField(GUIContent label, Fsm fsm, FsmMaterial fsmObject)
		{
			if (label == null)
			{
				label = GUIContent.none;
			}
			EditorGUILayout.BeginHorizontal();
			if (fsmObject.UseVariable)
			{
				fsmObject = DoFsmMaterialPopup(label, fsm, fsmObject);
			}
			else
			{
				EditorGUI.BeginChangeCheck();
				Material value = (Material)EditorGUILayout.ObjectField(label, fsmObject.Value, typeof(Material), !FsmEditor.SelectedFsmIsPersistent());
				if (EditorGUI.EndChangeCheck())
				{
					RecordUndo();
					fsmObject.Value = value;
				}
			}
			fsmObject = (FsmMaterial)VariableToggle(fsmObject, label.text);
			EndVariableEditor(fsmObject);
			return fsmObject;
		}

		private static FsmTexture DoFsmTexturePopup(GUIContent label, Fsm fsm, FsmTexture fsmObject)
		{
			ActionEditor.DoVariableSelector(label, fsm, VariableType.Texture, fsmObject);
			fsmObject.UseVariable = true;
			return fsmObject;
		}

		public static FsmTexture FsmTexturePopup(GUIContent label, Fsm fsm, FsmTexture fsmObject)
		{
			EditorGUILayout.BeginHorizontal();
			fsmObject = DoFsmTexturePopup(label, fsm, fsmObject);
			EndVariableEditor(fsmObject);
			return fsmObject;
		}

		public static FsmTexture FsmTextureField(GUIContent label, Fsm fsm, FsmTexture fsmObject)
		{
			if (label == null)
			{
				label = GUIContent.none;
			}
			EditorGUILayout.BeginHorizontal();
			if (fsmObject.UseVariable)
			{
				fsmObject = DoFsmTexturePopup(label, fsm, fsmObject);
			}
			else
			{
				EditorGUILayout.PrefixLabel(label);
				EditorGUI.BeginChangeCheck();
				Texture value = (Texture)EditorGUILayout.ObjectField(fsmObject.Value, typeof(Texture), !FsmEditor.SelectedFsmIsPersistent(), GUILayout.Width(80f), GUILayout.Height(80f));
				if (EditorGUI.EndChangeCheck())
				{
					RecordUndo();
					fsmObject.Value = value;
				}
				GUILayout.FlexibleSpace();
			}
			fsmObject = (FsmTexture)VariableToggle(fsmObject, label.text);
			EndVariableEditor(fsmObject);
			return fsmObject;
		}

		private static FsmArray DoFsmArrayPopup(GUIContent label, Fsm fsm, FsmArray fsmArray, VariableType typeConstraint)
		{
			ActionEditor.DoVariableSelector(label, fsm, VariableType.Array, fsmArray, typeConstraint, fsmArray.ObjectType);
			fsmArray.UseVariable = true;
			return fsmArray;
		}

		public static FsmArray FsmArrayPopup(GUIContent label, Fsm fsm, FsmArray fsmArray, VariableType typeConstraint)
		{
			EditorGUILayout.BeginHorizontal();
			fsmArray = DoFsmArrayPopup(label, fsm, fsmArray, typeConstraint);
			EndVariableEditor(fsmArray);
			return fsmArray;
		}

		public static FsmArray FsmArrayField(GUIContent label, Fsm fsm, FsmArray fsmArray, VariableType typeConstraint)
		{
			EditorGUILayout.BeginHorizontal();
			if (fsmArray.UseVariable)
			{
				fsmArray = DoFsmArrayPopup(label, fsm, fsmArray, typeConstraint);
			}
			else
			{
				fsmArray.SetType(typeConstraint);
				GUILayout.Label(label);
			}
			fsmArray = (FsmArray)VariableToggle(fsmArray, label.text);
			EndVariableEditor(fsmArray);
			return fsmArray;
		}

		public static void EnumTypeSelector(FsmEnum fsmEnum)
		{
			GUILayout.BeginHorizontal();
			FsmEditorGUILayout.PrefixLabel(Strings.Label_Enum_Type);
			Rect rect = GUILayoutUtility.GetRect(GUIContent.none, EditorStyles.popup);
			if (GUI.Button(rect, FsmEditorContent.TempContent(Labels.GetShortTypeName(fsmEnum.EnumType), fsmEnum.EnumName), EditorStyles.popup))
			{
				if (FsmEditorSettings.UseAdvancedDropdowns)
				{
					DoFsmEnumTypeDropdown(rect, fsmEnum);
				}
				else
				{
					DoFsmEnumTypeMenu(fsmEnum);
				}
			}
			GUILayout.EndHorizontal();
		}

		public static GenericMenu DoFsmEnumTypeMenu(FsmEnum fsmEnum)
		{
			editingFsmEnumType = fsmEnum;
			GenericMenu genericMenu = new GenericMenu();
			foreach (Type enumType in TypeHelpers.EnumTypeList)
			{
				string fullName = enumType.FullName;
				string text = fullName.Replace('.', '/');
				genericMenu.AddItem(new GUIContent(text), fullName == fsmEnum.EnumName, SetFsmEnumType, fullName);
			}
			genericMenu.ShowAsContext();
			return genericMenu;
		}

		public static void DoFsmEnumTypeDropdown(Rect rect, FsmEnum fsmEnum)
		{
			editingFsmEnumType = fsmEnum;
			VariableTypeDropdown.ShowEnumsTypeDropdown(rect, SetFsmEnumTypeDropdown);
		}

		private static void SetFsmEnumTypeDropdown(object userdata)
		{
			if (editingFsmEnumType != null)
			{
				Type enumType = userdata as Type;
				editingFsmEnumType.EnumType = enumType;
				FsmEditor.SaveActions();
			}
		}

		private static void SetFsmEnumType(object userdata)
		{
			if (editingFsmEnumType != null)
			{
				string typeName = userdata as string;
				editingFsmEnumType.EnumType = ReflectionUtils.GetGlobalType(typeName);
			}
		}

		private static FsmEnum DoFsmEnumPopup(GUIContent label, Fsm fsm, FsmEnum fsmEnum, Type objectType)
		{
			ActionEditor.DoVariableSelector(label, fsm, VariableType.Enum, fsmEnum, VariableType.Enum, objectType);
			fsmEnum.UseVariable = true;
			return fsmEnum;
		}

		public static FsmEnum FsmEnumPopup(GUIContent label, Fsm fsm, FsmEnum fsmEnum, Type objectType)
		{
			EditorGUILayout.BeginHorizontal();
			fsmEnum = DoFsmEnumPopup(label, fsm, fsmEnum, objectType);
			EndVariableEditor(fsmEnum);
			return fsmEnum;
		}

		public static FsmEnum FsmEnumField(GUIContent label, Fsm fsm, FsmEnum fsmEnum, Type objectType)
		{
			fsmEnum.EnumType = objectType;
			EditorGUILayout.BeginHorizontal();
			if (fsmEnum.UseVariable)
			{
				fsmEnum = DoFsmEnumPopup(label, fsm, fsmEnum, objectType);
			}
			else
			{
				EditorGUI.BeginChangeCheck();
				Enum value = EditFsmEnum(label, fsmEnum);
				if (EditorGUI.EndChangeCheck())
				{
					RecordUndo();
					fsmEnum.Value = value;
				}
			}
			fsmEnum = (FsmEnum)VariableToggle(fsmEnum, label.text);
			EndVariableEditor(fsmEnum);
			return fsmEnum;
		}

		public static Enum EditFsmEnum(GUIContent label, FsmEnum fsmEnum)
		{
			if (!FsmEditorSettings.UseAdvancedDropdowns)
			{
				return EditorGUILayout.EnumPopup(label, fsmEnum.Value);
			}
			EnumData enumData = EnumDataUtility.GetCachedEnumData(fsmEnum.EnumType);
			if (enumData.displayNames.Length < 6)
			{
				return EditorGUILayout.EnumPopup(label, fsmEnum.Value);
			}
			GUILayout.BeginHorizontal();
			FsmEditorGUILayout.PrefixLabel(label);
			Rect rect = GUILayoutUtility.GetRect(GUIContent.none, EditorStyles.popup);
			int num = Array.IndexOf(enumData.values, fsmEnum.Value);
			if (GUI.Button(rect, enumData.displayNames[num], EditorStyles.popup))
			{
				Action<int> onSelectionMade = (int i) =>
				{
					fsmEnum.Value = enumData.values[i];
					FsmEditor.SaveActions();
				};
				EnumDropdown.ShowEnumDropdown(rect, fsmEnum.EnumType, onSelectionMade);
			}
			GUILayout.EndHorizontal();
			return fsmEnum.Value;
		}
	}
}
