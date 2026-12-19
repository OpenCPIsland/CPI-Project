using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.UI;

namespace HutongGames.PlayMakerEditor
{
	public class ActionEditor
	{
		private class CachedData
		{
			public readonly string realActionName;

			public readonly string actionNote;

			public readonly List<CompoundArrayAttribute> compoundArrayList = new List<CompoundArrayAttribute>();

			public readonly List<FieldInfo> compoundArrayParent = new List<FieldInfo>();

			public readonly List<FieldInfo> compoundArrayChild = new List<FieldInfo>();

			private readonly bool openParent;

			public readonly FieldInfo[] fields;

			private readonly Dictionary<FieldInfo, Func<object, bool>> hideIfTests = new Dictionary<FieldInfo, Func<object, bool>>();

			private readonly Dictionary<FieldInfo, Action<object, object>> previewMethod = new Dictionary<FieldInfo, Action<object, object>>();

			private readonly bool hasDynamicUI;

			[Localizable(false)]
			public CachedData(FsmStateAction action)
			{
				Type type = action.GetType();
				realActionName = Labels.GetActionLabel(action);
				actionNote = CustomAttributeHelpers.GetNote(CustomAttributeHelpers.GetCustomAttributes(type));
				fields = ActionData.GetFields(type);
				for (int i = 0; i < fields.Length; i++)
				{
					FieldInfo fieldInfo = fields[i];
					object[] customAttributes = CustomAttributeHelpers.GetCustomAttributes(fieldInfo);
					PreviewFieldAttribute attribute = CustomAttributeHelpers.GetAttribute<PreviewFieldAttribute>(customAttributes);
					if (attribute != null)
					{
						MethodInfo method = type.GetMethod(attribute.MethodName, BindingFlags.Instance | BindingFlags.Public);
						if (method != null && method.ReturnType == typeof(void) && method.GetParameters().Length == 1)
						{
							ParameterExpression parameterExpression = Expression.Parameter(typeof(object), "input");
							ParameterExpression[] array = new ParameterExpression[1] { Expression.Parameter(typeof(object), "field") };
							ParameterExpression[] parameters = new ParameterExpression[2]
							{
								parameterExpression,
								array[0]
							};
							UnaryExpression instance = Expression.Convert(parameterExpression, type);
							Expression[] arguments = array;
							Action<object, object> value = Expression.Lambda<Action<object, object>>(Expression.Call(instance, method, arguments), parameters).Compile();
							previewMethod.Add(fieldInfo, value);
							hasDynamicUI = true;
						}
						else
						{
							Debug.LogWarning("Could not find Preview method: " + attribute.MethodName);
						}
					}
					HideIfAttribute attribute2 = CustomAttributeHelpers.GetAttribute<HideIfAttribute>(customAttributes);
					if (attribute2 != null)
					{
						MethodInfo method2 = type.GetMethod(attribute2.Test, BindingFlags.Instance | BindingFlags.Public);
						if (method2 != null && method2.ReturnType == typeof(bool) && method2.GetParameters().Length == 0)
						{
							ParameterExpression parameterExpression2 = Expression.Parameter(typeof(object), "input");
							Func<object, bool> value2 = Expression.Lambda<Func<object, bool>>(Expression.Call(Expression.Convert(parameterExpression2, type), method2), new ParameterExpression[1] { parameterExpression2 }).Compile();
							hideIfTests.Add(fieldInfo, value2);
							hasDynamicUI = true;
						}
						else
						{
							Debug.LogWarning("Could not find HideIf method: " + attribute2.Test);
						}
					}
					if (openParent)
					{
						compoundArrayChild.Add(fieldInfo);
						openParent = false;
					}
					CompoundArrayAttribute attribute3 = CustomAttributeHelpers.GetAttribute<CompoundArrayAttribute>(customAttributes);
					if (attribute3 != null)
					{
						compoundArrayList.Add(attribute3);
						compoundArrayParent.Add(fieldInfo);
						openParent = true;
					}
					DisplayOrderAttribute attribute4 = CustomAttributeHelpers.GetAttribute<DisplayOrderAttribute>(customAttributes);
					if (attribute4 != null)
					{
						fields = ArrayUtility.MoveItem(fields, i, Mathf.Clamp(attribute4.Index, 0, fields.Length - 1));
					}
				}
				for (int num = fields.Length - 1; num >= 0; num--)
				{
					if (CustomAttributeHelpers.GetAttribute<HideInInspector>(CustomAttributeHelpers.GetCustomAttributes(fields[num])) != null)
					{
						fields = ArrayUtility.RemoveAt(fields, num);
					}
				}
			}

			public bool IsVisible(FsmStateAction action, FieldInfo field)
			{
				if (!hasDynamicUI)
				{
					return true;
				}
				if (!hideIfTests.TryGetValue(field, out var value))
				{
					return true;
				}
				return !value(action);
			}

			public void DrawPreview(FsmStateAction action, FieldInfo field)
			{
				if (hasDynamicUI && previewMethod.TryGetValue(field, out var value))
				{
					value(action, field.GetValue(action));
				}
			}
		}

		public static GameObject GameObjectContext;

		private static string fsmNameContext;

		private static MonoBehaviour behaviourContext;

		private static FsmEventTarget fsmEventTargetContext;

		public static FsmEventTarget FSMEventTargetContextGlobal;

		public static bool PreviewMode;

		private static FsmStateAction editingAction;

		private static FieldInfo editingField;

		private static string editingFieldName;

		private static object editingObject;

		private static Array editingArray;

		private static FsmArray editingFsmArray;

		private static Type editingType;

		private static VariableType editingTypeConstraint;

		private static int editingIndex;

		private static NamedVariable editingVariable;

		private static VariableType editingVariableType;

		private bool actionIsDirty;

		private static object contextMenuObject;

		private static FieldInfo contextMenuField;

		private static string contextMenuFieldName;

		private static int contextMenuIndex;

		private static VariableType contextVariableType;

		private static FsmArray contextFsmArray;

		private static VariableType contextTypeConstraint;

		private static Type contextType;

		private static NamedVariable contextVariable;

		private static bool exitGUI;

		private bool showRequiredFieldFootnote;

		private readonly Dictionary<Type, CachedData> cachedActionData = new Dictionary<Type, CachedData>();

		private CachedData cachedData;

		private static FieldInfo FsmEventTargetFsmNameField;

		private static FieldInfo FsmEventTargetExcludeSelfField;

		private static FieldInfo FsmEventTargetSendToChildrenField;

		private static FieldInfo FsmOwnerDefaultGameObjectField;

		private GameObject addComponentTarget;

		private readonly GUIContent compoundArrayLabel = new GUIContent();

		private FieldInfo editingEnumField;

		public ActionEditor()
		{
			FsmEventTargetFsmNameField = typeof(FsmEventTarget).GetField("fsmName", BindingFlags.Instance | BindingFlags.Public);
			FsmEventTargetExcludeSelfField = typeof(FsmEventTarget).GetField("excludeSelf", BindingFlags.Instance | BindingFlags.Public);
			FsmEventTargetSendToChildrenField = typeof(FsmEventTarget).GetField("sendToChildren", BindingFlags.Instance | BindingFlags.Public);
			FsmOwnerDefaultGameObjectField = typeof(FsmOwnerDefault).GetField("gameObject", BindingFlags.Instance | BindingFlags.NonPublic);
		}

		public void Reset()
		{
			showRequiredFieldFootnote = false;
		}

		public static void SetVariableSelectionContext(object obj, FieldInfo field)
		{
			contextMenuObject = obj;
			contextMenuField = field;
		}

		public static void SetEditingContext(object obj, Type type, int index = -1)
		{
			editingObject = obj;
			editingType = type;
			editingIndex = index;
		}

		public bool OnGUI(FsmStateAction action)
		{
			if (exitGUI)
			{
				FsmEditor.Repaint(instant: true);
				GUIUtility.ExitGUI();
			}
			if (action == null)
			{
				return false;
			}
			editingAction = action;
			actionIsDirty = false;
			GameObjectContext = null;
			behaviourContext = null;
			fsmEventTargetContext = null;
			UpdateCachedData(action);
			if (CustomActionEditors.HasCustomEditor(action.GetType()))
			{
				CustomActionEditor customEditor = CustomActionEditors.GetCustomEditor(action);
				if (customEditor != null)
				{
					return customEditor.OnGUI();
				}
				EditorGUILayout.HelpBox(Strings.Error_Failed_to_draw_inspector, MessageType.Error);
				return false;
			}
			return DrawDefaultInspector(action);
		}

		private void UpdateCachedData(FsmStateAction action)
		{
			Type type = action.GetType();
			cachedData = null;
			if (!cachedActionData.TryGetValue(type, out cachedData))
			{
				cachedData = new CachedData(action);
				cachedActionData.Add(type, cachedData);
			}
		}

		public bool DrawDefaultInspector(FsmStateAction action)
		{
			if (action == null)
			{
				return false;
			}
			VariableEditor.DebugVariables = FsmEditorSettings.DebugActionParameters && !PreviewMode;
			if (cachedData.actionNote != null)
			{
				GUILayout.Label(cachedData.actionNote, FsmEditorStyles.LabelWithWordWrap);
				GUILayout.Space(2f);
			}
			FieldInfo[] fields = cachedData.fields;
			foreach (FieldInfo field in fields)
			{
				if (cachedData.IsVisible(action, field))
				{
					EditField(action, field);
				}
			}
			return actionIsDirty;
		}

		public FieldInfo FindField(string fieldName)
		{
			FieldInfo[] fields = cachedData.fields;
			foreach (FieldInfo fieldInfo in fields)
			{
				if (fieldInfo.Name == fieldName)
				{
					return fieldInfo;
				}
			}
			return null;
		}

		public void EditField(FsmStateAction action, string fieldName)
		{
			FieldInfo fieldInfo = FindField(fieldName);
			if (fieldInfo != null)
			{
				EditField(action, fieldInfo);
			}
			else
			{
				EditorGUILayout.HelpBox(Strings.Label_Could_Not_Find_Field + fieldName, MessageType.Error);
			}
		}

		public void EditField(FsmStateAction action, FieldInfo field, string label = null, object[] attributes = null)
		{
			VariableEditor.DebugVariables = FsmEditorSettings.DebugActionParameters && !PreviewMode;
			EditorGUI.BeginChangeCheck();
			editingField = field;
			Type fieldType = field.FieldType;
			object value = field.GetValue(action);
			if (attributes == null)
			{
				attributes = CustomAttributeHelpers.GetCustomAttributes(field);
			}
			string labelText = ((label == null) ? Labels.NicifyVariableName(field.Name) : label);
			bool flag = false;
			List<FsmError> parameterErrors = FsmErrorChecker.GetParameterErrors(action, field.Name);
			foreach (FsmError item in parameterErrors)
			{
				if (item.Type == FsmError.ErrorType.requiredField)
				{
					GUIHelpers.BeginGuiBackgroundColor(FsmEditorStyles.GuiBackgroundErrorColor);
					showRequiredFieldFootnote = true;
					flag = true;
					break;
				}
			}
			string actionSection = CustomAttributeHelpers.GetActionSection(attributes);
			if (actionSection != null)
			{
				GUILayout.Space(5f);
				if (actionSection != string.Empty)
				{
					GUILayout.Label(actionSection, EditorStyles.boldLabel);
				}
				FsmEditorGUILayout.LightDivider();
			}
			bool flag2 = !PreviewMode && (FsmEditor.SelectedState.HideUnused || FsmEditorSettings.DimUnusedActionParameters) && HideField(fieldType, value, attributes);
			if (flag2 && FsmEditor.SelectedState.HideUnused)
			{
				return;
			}
			if (flag2 && FsmEditorSettings.DimUnusedActionParameters)
			{
				GUIHelpers.BeginGuiColorFaded(0.3f);
			}
			else
			{
				GUIHelpers.BeginGuiColor();
			}
			if (fieldType.IsArray)
			{
				if (!cachedData.compoundArrayParent.Contains(field))
				{
					if (cachedData.compoundArrayChild.Contains(field))
					{
						EditCompoundArray(action, cachedData.compoundArrayChild.IndexOf(field));
					}
					else
					{
						EditField(action, field, labelText, fieldType, value, attributes);
					}
				}
			}
			else
			{
				EditField(action, field, labelText, fieldType, value, attributes);
			}
			foreach (FsmError item2 in parameterErrors)
			{
				if (item2.Type == FsmError.ErrorType.requiredField)
				{
					continue;
				}
				if (item2.Type == FsmError.ErrorType.missingRequiredComponent)
				{
					if (CanAutoAddComponent(item2))
					{
						if (GUILayout.Button(item2.ErrorString + Environment.NewLine + Strings.ActionEditor_Click_to_Add_Required_Component, FsmEditorStyles.ActionErrorBox))
						{
							AutoAddComponent(item2);
						}
					}
					else
					{
						GUILayout.Box(item2.ErrorString, FsmEditorStyles.ActionErrorBox);
					}
				}
				else if (item2.Type == FsmError.ErrorType.missingTransitionEvent)
				{
					if (GUILayout.Button(item2.ErrorString + Environment.NewLine + Strings.ActionEditor_Click_to_Add_Transition_to_State, FsmEditorStyles.ActionErrorBox))
					{
						EditorCommands.AddTransitionToSelectedState(item2.info);
					}
				}
				else if (item2.Type == FsmError.ErrorType.eventNotGlobal)
				{
					if (GUILayout.Button(item2.ErrorString + Environment.NewLine + Strings.Label_Click_to_Make_Global, FsmEditorStyles.ActionErrorBox))
					{
						EditorCommands.MakeEventGlobal(item2.info);
						FsmErrorChecker.Update();
					}
				}
				else
				{
					GUILayout.Box(item2.ErrorString, FsmEditorStyles.ActionErrorBox);
				}
			}
			if (EditorGUI.EndChangeCheck())
			{
				actionIsDirty = true;
			}
			if (flag)
			{
				GUIHelpers.EndGuiBackgroundColor();
			}
			GUIHelpers.EndGuiColor();
			cachedData.DrawPreview(action, field);
		}

		private bool CanAutoAddComponent(FsmError error)
		{
			if (error == null || error.GameObject == null || error.ObjectType == null)
			{
				return false;
			}
			if (error.ObjectType == typeof(Collider))
			{
				return true;
			}
			if (error.ObjectType == typeof(Renderer))
			{
				return true;
			}
			if (error.ObjectType.IsSubclassOf(typeof(UnityEngine.Component)) && !error.ObjectType.IsAbstract && error.ObjectType != typeof(Graphic))
			{
				return true;
			}
			return false;
		}

		private void AutoAddComponent(FsmError error)
		{
			if (!(error.GameObject == null))
			{
				if (error.ObjectType == typeof(Collider))
				{
					DoAddComponentMenu(error.GameObject, typeof(BoxCollider), typeof(SphereCollider), typeof(CapsuleCollider), typeof(MeshCollider), typeof(WheelCollider), typeof(TerrainCollider));
				}
				else if (error.ObjectType == typeof(Renderer))
				{
					EditorCommands.AddComponent(error.GameObject, typeof(MeshRenderer));
				}
				else if (error.ObjectType.IsSubclassOf(typeof(UnityEngine.Component)) && !error.ObjectType.IsAbstract && error.ObjectType != typeof(Graphic))
				{
					EditorCommands.AddComponent(error.GameObject, error.ObjectType);
				}
				else
				{
					Debug.LogError(string.Format(Strings.ActionEditor_Cannot_Add_Component_Type_XXX, error.ObjectType.Name));
				}
			}
		}

		private void DoAddComponentMenu(GameObject go, params Type[] componentTypes)
		{
			addComponentTarget = go;
			GenericMenu genericMenu = new GenericMenu();
			foreach (Type type in componentTypes)
			{
				genericMenu.AddItem(new GUIContent(Labels.StripUnityEngineNamespace(type.FullName)), on: false, DoAddComponent, type);
			}
			genericMenu.ShowAsContext();
		}

		private void DoAddComponent(object userdata)
		{
			Type type = userdata as Type;
			if (type != null)
			{
				EditorCommands.AddComponent(addComponentTarget, type);
			}
		}

		public void EditField(string fieldName, string labelText, object fieldValue, object[] attributes)
		{
			FieldInfo field = editingObject.GetType().GetField(fieldName);
			EditField(editingObject, field, labelText, field.FieldType, fieldValue, attributes);
		}

		public void EditField(object obj, FieldInfo field, string labelText, object fieldValue, object[] attributes)
		{
			EditField(obj, field, labelText, field.FieldType, fieldValue, attributes);
		}

		[Localizable(false)]
		private void EditField(object obj, FieldInfo field, string labelText, Type fieldType, object fieldValue, object[] attributes)
		{
			try
			{
				editingObject = obj;
				editingField = field;
				object obj2 = GUIForFieldTypes(labelText, fieldType, fieldValue, attributes);
				if (fieldValue != obj2)
				{
					field.SetValue(obj, obj2);
				}
			}
			catch (Exception ex)
			{
				if (ex is ExitGUIException)
				{
					throw;
				}
				EditorGUILayout.HelpBox($"Error editing field: {labelText}\n{ex.Message}", MessageType.Error);
				GUILayout.BeginHorizontal();
				if (GUILayout.Button("Show More Info..."))
				{
					EditorUtility.DisplayDialog("Action Error", ex.ToString(), "OK");
				}
				if (GUILayout.Button("Copy To Clipboard"))
				{
					EditorGUIUtility.systemCopyBuffer = ex.ToString();
				}
				GUILayout.EndHorizontal();
			}
		}

		[Localizable(false)]
		private void EditCompoundArray(FsmStateAction action, int compoundArrayIndex)
		{
			compoundArrayLabel.text = cachedData.compoundArrayList[compoundArrayIndex].Name;
			FieldInfo fieldInfo = cachedData.compoundArrayParent[compoundArrayIndex];
			Type fieldType = fieldInfo.FieldType;
			object value = fieldInfo.GetValue(action);
			Type elementType = fieldType.GetElementType();
			object[] customAttributes = CustomAttributeHelpers.GetCustomAttributes(fieldInfo);
			string firstArrayName = cachedData.compoundArrayList[compoundArrayIndex].FirstArrayName;
			if (elementType == null)
			{
				return;
			}
			Array array;
			if (value != null)
			{
				array = (Array)value;
			}
			else
			{
				array = Array.CreateInstance(elementType, 0);
				fieldInfo.SetValue(editingAction, array);
			}
			FieldInfo fieldInfo2 = cachedData.compoundArrayChild[compoundArrayIndex];
			Type fieldType2 = fieldInfo2.FieldType;
			object value2 = fieldInfo2.GetValue(action);
			Type elementType2 = fieldType2.GetElementType();
			object[] customAttributes2 = CustomAttributeHelpers.GetCustomAttributes(fieldInfo2);
			string secondArrayName = cachedData.compoundArrayList[compoundArrayIndex].SecondArrayName;
			if (elementType2 == null)
			{
				return;
			}
			Array array2;
			if (value2 != null)
			{
				array2 = (Array)value2;
			}
			else
			{
				array2 = Array.CreateInstance(elementType2, 0);
				fieldInfo2.SetValue(editingAction, array2);
			}
			if (array2.Length != array.Length)
			{
				array2 = ResizeArray(array2, array.Length);
			}
			int num = EditorGUILayout.DelayedIntField(compoundArrayLabel, array.Length);
			if (num != array.Length)
			{
				fieldInfo.SetValue(editingAction, ResizeArray(array, num));
				fieldInfo2.SetValue(editingAction, ResizeArray(array2, num));
				actionIsDirty = true;
				return;
			}
			if (array.Length > 0)
			{
				FsmEditorGUILayout.LightDivider();
			}
			for (int i = 0; i < array2.Length; i++)
			{
				try
				{
					editingObject = array;
					editingIndex = i;
					array.SetValue(GUIForFieldTypes(" " + firstArrayName, elementType, array.GetValue(i), customAttributes), i);
				}
				catch
				{
					FsmEditor.Repaint(instant: true);
					GUIUtility.ExitGUI();
					return;
				}
				editingObject = array2;
				editingIndex = i;
				array2.SetValue(GUIForFieldTypes(" " + secondArrayName, elementType2, array2.GetValue(i), customAttributes2), i);
				FsmEditorGUILayout.LightDivider();
			}
			if (GUI.changed)
			{
				fieldInfo.SetValue(action, array);
				fieldInfo2.SetValue(action, array2);
				actionIsDirty = true;
			}
		}

		private static bool HideField(Type type, object fieldValue, object[] attributes)
		{
			if (type.IsEnum)
			{
				return false;
			}
			bool flag = false;
			for (int i = 0; i < attributes.Length; i++)
			{
				Attribute attribute = (Attribute)attributes[i];
				if (attribute is RequiredFieldAttribute)
				{
					return false;
				}
				if (attribute is UIHintAttribute)
				{
					flag = (attribute as UIHintAttribute).Hint == UIHint.Variable;
				}
			}
			if (type.IsSubclassOf(typeof(NamedVariable)))
			{
				NamedVariable namedVariable = (NamedVariable)fieldValue;
				if (namedVariable == null)
				{
					return true;
				}
				if (namedVariable.UseVariable | flag)
				{
					return string.IsNullOrEmpty(namedVariable.Name);
				}
				if (type == typeof(FsmGameObject))
				{
					return ((FsmGameObject)fieldValue).Value == null;
				}
				if (type == typeof(FsmString))
				{
					return string.IsNullOrEmpty(((FsmString)fieldValue).Value);
				}
				if (type == typeof(FsmTexture))
				{
					return ((FsmTexture)fieldValue).Value == null;
				}
				if (type == typeof(FsmMaterial))
				{
					return ((FsmMaterial)fieldValue).Value == null;
				}
				if (type == typeof(FsmObject))
				{
					return ((FsmObject)fieldValue).Value == null;
				}
			}
			else
			{
				if (type == typeof(FsmEvent))
				{
					return FsmEvent.IsNullOrEmpty((FsmEvent)fieldValue);
				}
				if (type.IsArray)
				{
					if (!(fieldValue is Array array))
					{
						return true;
					}
					return array.Length == 0;
				}
			}
			return false;
		}

		public object EditField(string labelText, Type type, object fieldValue, object[] attributes)
		{
			object obj = GUIForFieldTypes(labelText, type, fieldValue, attributes);
			if (obj != fieldValue)
			{
				FsmEditor.RecordUndo("Edit Action Parameter");
			}
			return obj;
		}

		public object EditField(Type type, object fieldValue)
		{
			object obj = GUIForFieldTypes("", type, fieldValue, new object[0]);
			if (obj != fieldValue)
			{
				FsmEditor.RecordUndo("Edit Action Parameter");
			}
			return obj;
		}

		private object GUIForFieldTypes(string labelText, Type type, object fieldValue, object[] attributes)
		{
			if (type == null)
			{
				EditorGUI.BeginDisabledGroup(disabled: true);
				EditorGUILayout.BeginHorizontal();
				EditorGUILayout.EnumPopup(labelText, None.None);
				GUILayout.Toggle(false, FsmEditorContent.VariableButton, FsmEditorStyles.MiniToggle);
				EditorGUILayout.EndHorizontal();
				EditorGUI.EndDisabledGroup();
				return fieldValue;
			}
			string title = CustomAttributeHelpers.GetTitle(attributes);
			if (title != null)
			{
				labelText = title;
			}
			GUIContent tooltipLabelContent = FsmEditorGUILayout.GetTooltipLabelContent(labelText, CustomAttributeHelpers.GetTooltip(type, attributes));
			if (type == typeof(int))
			{
				return EditIntValue(tooltipLabelContent, fieldValue, attributes);
			}
			if (type == typeof(float))
			{
				return EditFloatValue(tooltipLabelContent, fieldValue, attributes);
			}
			if (type == typeof(bool))
			{
				return EditorGUILayout.Toggle(tooltipLabelContent, (bool)fieldValue);
			}
			if (type == typeof(string))
			{
				return EditStringValue(tooltipLabelContent, fieldValue, attributes);
			}
			if (type == typeof(Vector2))
			{
				return EditorGUILayout.Vector2Field(labelText, (Vector2)fieldValue);
			}
			if (type == typeof(Vector3))
			{
				return EditorGUILayout.Vector3Field(labelText, (Vector3)fieldValue);
			}
			if (type == typeof(Vector4))
			{
				return EditorGUILayout.Vector4Field(labelText, (Vector4)fieldValue);
			}
			if (type == typeof(Rect))
			{
				return EditorGUILayout.RectField(labelText, (Rect)fieldValue);
			}
			if (type == typeof(FunctionCall))
			{
				return EditFunctionCall(fieldValue, attributes);
			}
			if (type == typeof(FsmTemplateControl))
			{
				return EditFsmTemplateControl(fieldValue);
			}
			if (type == typeof(FsmVar))
			{
				return EditFsmVar(tooltipLabelContent, fieldValue, attributes);
			}
			if (type == typeof(FsmEventTarget))
			{
				return EditFsmEventTarget(fieldValue);
			}
			if (type == typeof(LayoutOption))
			{
				return EditLayoutOption(fieldValue);
			}
			if (type == typeof(FsmFloat))
			{
				return EditFsmFloat(tooltipLabelContent, fieldValue, attributes);
			}
			if (type == typeof(FsmInt))
			{
				return EditFsmInt(tooltipLabelContent, fieldValue, attributes);
			}
			if (type == typeof(FsmBool))
			{
				return EditFsmBool(tooltipLabelContent, fieldValue, attributes);
			}
			if (type == typeof(FsmVector2))
			{
				return EditFsmVector2(tooltipLabelContent, fieldValue, attributes);
			}
			if (type == typeof(FsmVector3))
			{
				return EditFsmVector3(tooltipLabelContent, fieldValue, attributes);
			}
			if (type == typeof(FsmRect))
			{
				return EditFsmRect(tooltipLabelContent, fieldValue, attributes);
			}
			if (type == typeof(FsmQuaternion))
			{
				return EditFsmQuaternion(tooltipLabelContent, fieldValue, attributes);
			}
			if (type == typeof(FsmObject))
			{
				return EditFsmObject(tooltipLabelContent, fieldValue, attributes);
			}
			if (type == typeof(FsmMaterial))
			{
				return EditFsmMaterial(tooltipLabelContent, fieldValue, attributes);
			}
			if (type == typeof(FsmTexture))
			{
				return EditFsmTexture(tooltipLabelContent, fieldValue, attributes);
			}
			if (type == typeof(FsmColor))
			{
				return EditFsmColor(tooltipLabelContent, fieldValue, attributes);
			}
			if (type == typeof(FsmGameObject))
			{
				FsmGameObject fsmGameObject = EditFsmGameObject(tooltipLabelContent, fieldValue, attributes);
				if (fsmGameObject.Value != null)
				{
					GameObjectContext = fsmGameObject.Value;
				}
				return fsmGameObject;
			}
			if (type == typeof(FsmOwnerDefault))
			{
				return EditFsmOwnerDefault(tooltipLabelContent, fieldValue);
			}
			if (type == typeof(FsmEvent))
			{
				EventTargetAttribute attribute = CustomAttributeHelpers.GetAttribute<EventTargetAttribute>(attributes);
				if (attribute != null)
				{
					if (fsmEventTargetContext == null)
					{
						fsmEventTargetContext = new FsmEventTarget();
					}
					fsmEventTargetContext.target = attribute.Target;
				}
				EventSelector(tooltipLabelContent, fieldValue as FsmEvent, fsmEventTargetContext ?? FSMEventTargetContextGlobal);
				return fieldValue;
			}
			if (type == typeof(FsmString))
			{
				return EditFsmString(tooltipLabelContent, fieldValue, attributes);
			}
			if (type == typeof(AnimationState))
			{
				return FsmEditorGUILayout.AnimationStatePopup(tooltipLabelContent, (AnimationState)fieldValue, GameObjectContext);
			}
			if (type == typeof(Behaviour))
			{
				return FsmEditorGUILayout.BehaviorPopup(tooltipLabelContent, (Behaviour)fieldValue, GameObjectContext);
			}
			if (type == typeof(MonoBehaviour))
			{
				return FsmEditorGUILayout.BehaviorPopup(tooltipLabelContent, (MonoBehaviour)fieldValue, GameObjectContext);
			}
			if (type == typeof(Color))
			{
				return EditorGUILayout.ColorField(tooltipLabelContent, (Color)fieldValue);
			}
			if (type == typeof(FsmAnimationCurve))
			{
				FsmAnimationCurve fsmAnimationCurve = ((FsmAnimationCurve)fieldValue) ?? new FsmAnimationCurve();
				GUILayout.BeginHorizontal();
				EditorGUI.BeginChangeCheck();
				AnimationCurve curve = EditorGUILayout.CurveField(labelText, fsmAnimationCurve.curve);
				if (EditorGUI.EndChangeCheck())
				{
					FsmEditor.RecordUndo("Edit Animation Curve");
					fsmAnimationCurve.curve = curve;
				}
				if (FsmEditorGUILayout.DeleteButton())
				{
					fsmAnimationCurve = new FsmAnimationCurve();
				}
				GUILayout.EndHorizontal();
				return fsmAnimationCurve;
			}
			if (type == typeof(GameObject))
			{
				GameObject gameObject = GameObjectField(tooltipLabelContent, fieldValue);
				if (gameObject != null)
				{
					GameObjectContext = gameObject;
				}
				return gameObject;
			}
			if (type.IsArray)
			{
				return EditArray(tooltipLabelContent, type.GetElementType(), fieldValue, attributes);
			}
			if (type == typeof(FsmArray))
			{
				return EditFsmArray(tooltipLabelContent, fieldValue, attributes);
			}
			if (type == typeof(FsmEnum))
			{
				return EditFsmEnum(tooltipLabelContent, fieldValue, attributes);
			}
			if (fieldValue is Enum fieldEnum)
			{
				return EditEnum(tooltipLabelContent, type, fieldEnum);
			}
			if (type.IsSubclassOf(typeof(UnityEngine.Object)) || type == typeof(UnityEngine.Object))
			{
				return EditorGUILayout.ObjectField(tooltipLabelContent.text, (UnityEngine.Object)fieldValue, type, !FsmEditor.SelectedFsmIsPersistent());
			}
			if (type == typeof(FsmProperty))
			{
				return EditFsmProperty(fieldValue, attributes);
			}
			if (type.IsClass)
			{
				return EditCustomType(tooltipLabelContent, type, fieldValue, attributes);
			}
			GUILayout.Label(string.Format(Strings.ActionEditor_Error_Unsupported_Type_XXX, type), FsmEditorStyles.ErrorBox);
			return fieldValue;
		}

		private object EditEnum(GUIContent label, Type enumType, Enum fieldEnum)
		{
			if (!FsmEditorSettings.UseAdvancedDropdowns)
			{
				return EditorGUILayout.EnumPopup(label, fieldEnum);
			}
			EnumData enumData = EnumDataUtility.GetCachedEnumData(enumType);
			if (enumData.displayNames.Length < 6)
			{
				return EditorGUILayout.EnumPopup(label, fieldEnum);
			}
			editingEnumField = editingField;
			GUILayout.BeginHorizontal();
			FsmEditorGUILayout.PrefixLabel(label);
			Rect rect = GUILayoutUtility.GetRect(GUIContent.none, EditorStyles.popup);
			int num = Array.IndexOf(enumData.values, fieldEnum);
			if (GUI.Button(rect, enumData.displayNames[num], EditorStyles.popup))
			{
				Action<int> onSelectionMade = (int i) =>
				{
					editingEnumField.SetValue(editingObject, enumData.values[i]);
					FsmEditor.SaveActions();
				};
				EnumDropdown.ShowEnumDropdown(rect, enumType, onSelectionMade);
			}
			GUILayout.EndHorizontal();
			return fieldEnum;
		}

		private object EditCustomType(GUIContent label, Type customType, object fieldValue, object[] attributes)
		{
			if (fieldValue == null)
			{
				fieldValue = Activator.CreateInstance(customType);
			}
			editingObject = fieldValue;
			if (label != null && !string.IsNullOrEmpty(label.text))
			{
				GUILayout.Label(label);
			}
			PropertyDrawer propertyDrawer = PropertyDrawers.GetPropertyDrawer(customType);
			if (propertyDrawer != null)
			{
				return propertyDrawer.OnGUI(label, fieldValue, !FsmEditor.SelectedFsmIsPersistent(), attributes);
			}
			FieldInfo[] fields = ActionData.GetFields(customType);
			foreach (FieldInfo fieldInfo in fields)
			{
				string labelText = Labels.NicifyVariableName(fieldInfo.Name);
				editingField = fieldInfo;
				attributes = CustomAttributeHelpers.GetCustomAttributes(fieldInfo);
				EditField(fieldValue, fieldInfo, labelText, fieldInfo.FieldType, fieldInfo.GetValue(fieldValue), attributes);
			}
			FsmEditorGUILayout.LightDivider();
			return fieldValue;
		}

		private Array EditArray(GUIContent label, Type elementType, object fieldValue, object[] attributes)
		{
			Array array = ((fieldValue == null) ? Array.CreateInstance(elementType, 0) : ((Array)fieldValue));
			return EditArray(label, elementType, array, attributes);
		}

		[Localizable(false)]
		private Array EditArray(GUIContent label, Type elementType, Array array, object[] attributes)
		{
			ArrayEditorAttribute arrayEditorAttribute = CustomAttributeHelpers.GetAttribute<ArrayEditorAttribute>(attributes) ?? new ArrayEditorAttribute(VariableType.Unknown);
			bool changed = GUI.changed;
			if (arrayEditorAttribute.Resizable)
			{
				if (editingArray == array)
				{
					int num = EditorGUILayout.DelayedIntField(label, array.Length);
					if (num != array.Length)
					{
						num = Mathf.Clamp(num, arrayEditorAttribute.MinSize, arrayEditorAttribute.MaxSize);
						return ResizeArray(num);
					}
				}
				else
				{
					int num2 = EditorGUILayout.DelayedIntField(label, array.Length);
					if (num2 != array.Length)
					{
						editingArray = array;
						return ResizeArray(Mathf.Clamp(num2, arrayEditorAttribute.MinSize, arrayEditorAttribute.MaxSize));
					}
				}
			}
			else if (array.Length != arrayEditorAttribute.FixedSize)
			{
				editingArray = array;
				return ResizeArray(arrayEditorAttribute.FixedSize);
			}
			if (array.Length < arrayEditorAttribute.MinSize)
			{
				editingArray = array;
				return ResizeArray(arrayEditorAttribute.MinSize);
			}
			if (array.Length > arrayEditorAttribute.MaxSize)
			{
				editingArray = array;
				return ResizeArray(arrayEditorAttribute.MaxSize);
			}
			GUI.changed = changed;
			EditorGUI.indentLevel++;
			string text = "Element ";
			if (!string.IsNullOrEmpty(arrayEditorAttribute.ElementName))
			{
				text = arrayEditorAttribute.ElementName + " ";
			}
			for (int i = 0; i < array.Length; i++)
			{
				editingObject = array;
				editingIndex = i;
				if (elementType == typeof(FsmVar) && array.GetValue(i) is FsmVar fsmVar)
				{
					editingType = fsmVar.ObjectType;
				}
				array.SetValue(GUIForFieldTypes(text + i, elementType, array.GetValue(i), attributes), i);
			}
			FsmEditorGUILayout.LightDivider();
			EditorGUI.indentLevel--;
			if (GUI.changed)
			{
				actionIsDirty = true;
			}
			editingFsmArray = null;
			return array;
		}

		public bool Update()
		{
			exitGUI = false;
			UpdateHelpBoxes();
			return false;
		}

		private void UpdateHelpBoxes()
		{
			StateInspector.ShowRequiredFieldFootnote = showRequiredFieldFootnote;
		}

		private Array ResizeArray(int newSize)
		{
			Array array = ResizeArray(editingArray, newSize);
			if (editingFsmArray != null && editingArray == null)
			{
				editingFsmArray.Values = (object[])array;
				editingFsmArray.SaveChanges();
			}
			editingArray = null;
			editingFsmArray = null;
			actionIsDirty = true;
			return array;
		}

		private Array ResizeArray(Array array, int newSize)
		{
			if (newSize < 0)
			{
				newSize = 0;
			}
			if (array != null && newSize != array.Length)
			{
				FsmEditor.RecordUndo(Strings.ActionEditor_Undo_Resize_Array);
				Array array2 = Array.CreateInstance(array.GetType().GetElementType(), newSize);
				Array.Copy(array, array2, Math.Min(array.Length, newSize));
				return array2;
			}
			return array;
		}

		public static object GetDefault(Type type)
		{
			if (!type.IsValueType)
			{
				return null;
			}
			return Activator.CreateInstance(type);
		}

		private static GameObject GameObjectField(GUIContent label, object fieldValue)
		{
			return (GameObject)EditorGUILayout.ObjectField(label, (GameObject)fieldValue, typeof(GameObject), !FsmEditor.SelectedFsmIsPersistent());
		}

		private static LayoutOption EditLayoutOption(object fieldValue)
		{
			LayoutOption layoutOption = ((LayoutOption)fieldValue) ?? new LayoutOption();
			layoutOption.option = (LayoutOption.LayoutOptionType)(object)EditorGUILayout.EnumPopup(Strings.ActionEditor_EditLayoutOption_Option, layoutOption.option);
			switch (layoutOption.option)
			{
			case LayoutOption.LayoutOptionType.Width:
			case LayoutOption.LayoutOptionType.Height:
			case LayoutOption.LayoutOptionType.MinWidth:
			case LayoutOption.LayoutOptionType.MaxWidth:
			case LayoutOption.LayoutOptionType.MinHeight:
			case LayoutOption.LayoutOptionType.MaxHeight:
				layoutOption.floatParam = VariableEditor.FsmFloatField(GUIContent.none, FsmEditor.SelectedFsm, layoutOption.floatParam);
				break;
			case LayoutOption.LayoutOptionType.ExpandWidth:
			case LayoutOption.LayoutOptionType.ExpandHeight:
				layoutOption.boolParam = VariableEditor.FsmBoolField(GUIContent.none, FsmEditor.SelectedFsm, layoutOption.boolParam);
				break;
			}
			return layoutOption;
		}

		[Localizable(false)]
		private FsmProperty EditFsmProperty(object fieldValue, object[] attributes)
		{
			FsmProperty fsmProperty = ((FsmProperty)fieldValue) ?? new FsmProperty();
			fsmProperty.CheckForReinitialize();
			bool changed = GUI.changed;
			GUI.changed = false;
			editingObject = fsmProperty;
			editingFieldName = "TargetObject";
			FsmObject targetObject = EditFsmObject(new GUIContent(Strings.ActionEditor_EditFsmProperty_Target_Object, Strings.ActionEditor_EditFsmProperty_Target_Object_Tooltip), fsmProperty.TargetObject, attributes);
			if (GUI.changed)
			{
				fsmProperty.TargetObject = targetObject;
				fsmProperty.TargetTypeName = ((fsmProperty.TargetObject.Value != null) ? fsmProperty.TargetObject.Value.GetType().ToString() : null);
				if (fsmProperty.TargetObject.Value == null)
				{
					fsmProperty.TargetTypeName = null;
				}
				fsmProperty.Init();
			}
			if (!GUI.changed)
			{
				GUI.changed = changed;
			}
			if ((fsmProperty.TargetObject.Value == null && !fsmProperty.TargetObject.UseVariable) || fsmProperty.TargetObject.IsNone)
			{
				FsmEditorGUILayout.LightDivider();
				return fsmProperty;
			}
			GUILayout.BeginHorizontal();
			FsmEditorGUILayout.PrefixLabel(Strings.ActionEditor_EditFsmProperty_Object_Type);
			FsmEditorGUILayout.ReadonlyTextField(fsmProperty.TargetTypeName);
			GUILayout.EndHorizontal();
			string text = Strings.Label_None;
			if (!string.IsNullOrEmpty(fsmProperty.PropertyName))
			{
				text = fsmProperty.PropertyName;
			}
			GUILayout.BeginHorizontal();
			FsmEditorGUILayout.PrefixLabel(FsmEditorContent.TempContent(Strings.Label_Property, Strings.Label_Property_Tooltip), EditorStyles.popup);
			Rect rect = GUILayoutUtility.GetRect(GUIContent.none, EditorStyles.popup);
			if (GUI.Button(rect, FsmEditorContent.TempContent(text, text), EditorStyles.popup))
			{
				if (FsmEditorSettings.UseAdvancedDropdowns)
				{
					PropertyDropdown.ShowPropertyDropdown(rect, fsmProperty);
				}
				else
				{
					TypeHelpers.GeneratePropertyMenu(fsmProperty).DropDown(rect);
				}
			}
			GUILayout.EndHorizontal();
			if (string.IsNullOrEmpty(fsmProperty.PropertyName))
			{
				FsmEditorGUILayout.LightDivider();
				return fsmProperty;
			}
			if (fsmProperty.PropertyType == null)
			{
				if (!string.IsNullOrEmpty(fsmProperty.PropertyName))
				{
					fsmProperty.SetPropertyName(fsmProperty.PropertyName);
				}
				if (fsmProperty.PropertyType == null)
				{
					FsmEditorGUILayout.LightDivider();
					return fsmProperty;
				}
			}
			string typeTooltip = Labels.GetTypeTooltip(fsmProperty.PropertyType);
			GUIContent label = FsmEditorContent.TempContent(Strings.Label_Set_Value, typeTooltip);
			editingFieldName = "SetVariable";
			if (fsmProperty.PropertyType.IsArray)
			{
				if (fsmProperty.ArrayParameter.ElementType == VariableType.Unknown)
				{
					Type elementType = fsmProperty.PropertyType.GetElementType();
					fsmProperty.ArrayParameter.ElementType = FsmVar.GetVariableType(elementType);
					fsmProperty.ArrayParameter.ObjectType = elementType;
				}
				editingType = fsmProperty.ArrayParameter.ObjectType;
			}
			if (fsmProperty.setProperty)
			{
				if (fsmProperty.PropertyType.IsAssignableFrom(typeof(bool)))
				{
					fsmProperty.BoolParameter = VariableEditor.FsmBoolField(label, FsmEditor.SelectedFsm, fsmProperty.BoolParameter);
				}
				else if (fsmProperty.PropertyType.IsAssignableFrom(typeof(float)))
				{
					fsmProperty.FloatParameter = VariableEditor.FsmFloatField(label, FsmEditor.SelectedFsm, fsmProperty.FloatParameter);
				}
				else if (fsmProperty.PropertyType.IsAssignableFrom(typeof(int)))
				{
					fsmProperty.IntParameter = VariableEditor.FsmIntField(label, FsmEditor.SelectedFsm, fsmProperty.IntParameter, null);
				}
				else if (fsmProperty.PropertyType.IsAssignableFrom(typeof(GameObject)))
				{
					fsmProperty.GameObjectParameter = VariableEditor.FsmGameObjectField(label, FsmEditor.SelectedFsm, fsmProperty.GameObjectParameter);
				}
				else if (fsmProperty.PropertyType.IsAssignableFrom(typeof(string)))
				{
					fsmProperty.StringParameter = VariableEditor.FsmStringField(label, FsmEditor.SelectedFsm, fsmProperty.StringParameter, null);
				}
				else if (fsmProperty.PropertyType.IsAssignableFrom(typeof(Vector2)))
				{
					fsmProperty.Vector2Parameter = VariableEditor.FsmVector2Field(label, FsmEditor.SelectedFsm, fsmProperty.Vector2Parameter);
				}
				else if (fsmProperty.PropertyType.IsAssignableFrom(typeof(Vector3)))
				{
					fsmProperty.Vector3Parameter = VariableEditor.FsmVector3Field(label, FsmEditor.SelectedFsm, fsmProperty.Vector3Parameter);
				}
				else if (fsmProperty.PropertyType.IsAssignableFrom(typeof(Rect)))
				{
					fsmProperty.RectParamater = VariableEditor.FsmRectField(label, FsmEditor.SelectedFsm, fsmProperty.RectParamater);
				}
				else if (fsmProperty.PropertyType.IsAssignableFrom(typeof(Material)))
				{
					fsmProperty.MaterialParameter = VariableEditor.FsmMaterialField(label, FsmEditor.SelectedFsm, fsmProperty.MaterialParameter);
				}
				else if (fsmProperty.PropertyType.IsAssignableFrom(typeof(Texture)))
				{
					fsmProperty.TextureParameter = VariableEditor.FsmTextureField(label, FsmEditor.SelectedFsm, fsmProperty.TextureParameter);
				}
				else if (fsmProperty.PropertyType.IsAssignableFrom(typeof(Color)))
				{
					fsmProperty.ColorParameter = VariableEditor.FsmColorField(label, FsmEditor.SelectedFsm, fsmProperty.ColorParameter);
				}
				else if (fsmProperty.PropertyType.IsAssignableFrom(typeof(Quaternion)))
				{
					fsmProperty.QuaternionParameter = VariableEditor.FsmQuaternionField(label, FsmEditor.SelectedFsm, fsmProperty.QuaternionParameter);
				}
				else if (fsmProperty.PropertyType.IsSubclassOf(typeof(UnityEngine.Object)))
				{
					fsmProperty.ObjectParameter = VariableEditor.FsmObjectField(label, FsmEditor.SelectedFsm, fsmProperty.ObjectParameter, fsmProperty.PropertyType, attributes);
				}
				else if (fsmProperty.PropertyType.IsEnum)
				{
					fsmProperty.EnumParameter = VariableEditor.FsmEnumField(label, FsmEditor.SelectedFsm, fsmProperty.EnumParameter, fsmProperty.PropertyType);
				}
				else if (fsmProperty.PropertyType.IsArray)
				{
					fsmProperty.ArrayParameter = EditFsmArray(label, fsmProperty.ArrayParameter, attributes);
				}
			}
			else if (fsmProperty.PropertyType.IsAssignableFrom(typeof(bool)))
			{
				fsmProperty.BoolParameter = VariableEditor.FsmBoolPopup(new GUIContent(Strings.ActionEditor_Store_Bool, typeTooltip), FsmEditor.SelectedFsm, fsmProperty.BoolParameter);
			}
			else if (fsmProperty.PropertyType.IsAssignableFrom(typeof(float)))
			{
				fsmProperty.FloatParameter = VariableEditor.FsmFloatPopup(new GUIContent(Strings.ActionEditor_Store_Float, typeTooltip), FsmEditor.SelectedFsm, fsmProperty.FloatParameter);
			}
			else if (fsmProperty.PropertyType.IsAssignableFrom(typeof(int)))
			{
				fsmProperty.IntParameter = VariableEditor.FsmIntPopup(new GUIContent(Strings.ActionEditor_Store_Int, typeTooltip), FsmEditor.SelectedFsm, fsmProperty.IntParameter);
			}
			else if (fsmProperty.PropertyType.IsAssignableFrom(typeof(GameObject)))
			{
				fsmProperty.GameObjectParameter = VariableEditor.FsmGameObjectPopup(new GUIContent(Strings.ActionEditor_Store_GameObject, typeTooltip), FsmEditor.SelectedFsm, fsmProperty.GameObjectParameter);
			}
			else if (fsmProperty.PropertyType.IsAssignableFrom(typeof(string)))
			{
				fsmProperty.StringParameter = VariableEditor.FsmStringPopup(new GUIContent(Strings.ActionEditor_Store_String, typeTooltip), FsmEditor.SelectedFsm, fsmProperty.StringParameter);
			}
			else if (fsmProperty.PropertyType.IsAssignableFrom(typeof(Vector2)))
			{
				fsmProperty.Vector2Parameter = VariableEditor.FsmVector2Popup(new GUIContent(Strings.ActionEditor_Store_Vector2, typeTooltip), FsmEditor.SelectedFsm, fsmProperty.Vector2Parameter);
			}
			else if (fsmProperty.PropertyType.IsAssignableFrom(typeof(Vector3)))
			{
				fsmProperty.Vector3Parameter = VariableEditor.FsmVector3Popup(new GUIContent(Strings.ActionEditor_Store_Vector3, typeTooltip), FsmEditor.SelectedFsm, fsmProperty.Vector3Parameter);
			}
			else if (fsmProperty.PropertyType.IsAssignableFrom(typeof(Rect)))
			{
				fsmProperty.RectParamater = VariableEditor.FsmRectPopup(new GUIContent(Strings.ActionEditor_Store_Rect, typeTooltip), FsmEditor.SelectedFsm, fsmProperty.RectParamater);
			}
			else if (fsmProperty.PropertyType.IsAssignableFrom(typeof(Material)))
			{
				fsmProperty.MaterialParameter = VariableEditor.FsmMaterialPopup(new GUIContent(Strings.ActionEditor_Store_Material, typeTooltip), FsmEditor.SelectedFsm, fsmProperty.MaterialParameter);
			}
			else if (fsmProperty.PropertyType.IsAssignableFrom(typeof(Texture)))
			{
				fsmProperty.TextureParameter = VariableEditor.FsmTexturePopup(new GUIContent(Strings.ActionEditor_Store_Texture, typeTooltip), FsmEditor.SelectedFsm, fsmProperty.TextureParameter);
			}
			else if (fsmProperty.PropertyType.IsAssignableFrom(typeof(Color)))
			{
				fsmProperty.ColorParameter = VariableEditor.FsmColorPopup(new GUIContent(Strings.ActionEditor_Store_Color, typeTooltip), FsmEditor.SelectedFsm, fsmProperty.ColorParameter);
			}
			else if (fsmProperty.PropertyType.IsAssignableFrom(typeof(Quaternion)))
			{
				fsmProperty.QuaternionParameter = VariableEditor.FsmQuaternionPopup(new GUIContent(Strings.ActionEditor_Store_Quaternion, typeTooltip), FsmEditor.SelectedFsm, fsmProperty.QuaternionParameter);
			}
			else if (fsmProperty.PropertyType.IsSubclassOf(typeof(UnityEngine.Object)))
			{
				fsmProperty.ObjectParameter = VariableEditor.FsmObjectPopup(new GUIContent(Strings.ActionEditor_Store_Object, typeTooltip), FsmEditor.SelectedFsm, fsmProperty.ObjectParameter, fsmProperty.PropertyType);
			}
			else if (fsmProperty.PropertyType.IsEnum)
			{
				fsmProperty.EnumParameter = VariableEditor.FsmEnumPopup(new GUIContent(Strings.ActionEditor_Store_Enum, typeTooltip), FsmEditor.SelectedFsm, fsmProperty.EnumParameter, fsmProperty.PropertyType);
			}
			else if (fsmProperty.PropertyType.IsArray)
			{
				fsmProperty.ArrayParameter = VariableEditor.FsmArrayPopup(new GUIContent("Store Array", typeTooltip), FsmEditor.SelectedFsm, fsmProperty.ArrayParameter, FsmVar.GetVariableType(fsmProperty.PropertyType.GetElementType()));
			}
			FsmEditorGUILayout.LightDivider();
			return fsmProperty;
		}

		public FsmVar EditFsmVar(GUIContent label, object fieldValue, object[] attributes)
		{
			FsmVar fsmVar = ((FsmVar)fieldValue) ?? new FsmVar();
			MatchElementTypeAttribute attribute = CustomAttributeHelpers.GetAttribute<MatchElementTypeAttribute>(attributes);
			if (attribute != null)
			{
				if (MatchElementType(fsmVar, attribute.FieldName))
				{
					if (fsmVar.Type != VariableType.Unknown)
					{
						fsmVar.NamedVar = fsmVar.NamedVar.ResetVariableReference();
					}
					exitGUI = true;
					return fsmVar;
				}
			}
			else if (!CustomAttributeHelpers.HasAttribute<HideTypeFilter>(attributes))
			{
				VariableType variableType = (VariableType)(object)EditorGUILayout.EnumPopup(new GUIContent(Strings.Label_Type), (VariableTypeNicified)fsmVar.Type);
				if (variableType != fsmVar.Type)
				{
					fsmVar.variableName = "";
					fsmVar.Type = variableType;
				}
				else if (fsmVar.Type == VariableType.Object)
				{
					GUILayout.BeginHorizontal();
					EditorGUILayout.PrefixLabel(Strings.Label_Object_Type);
					if (GUILayout.Button(FsmEditorContent.TempContent(fsmVar.ObjectType.Name, fsmVar.ObjectType.FullName), EditorStyles.popup))
					{
						contextMenuObject = fsmVar;
						GenericMenu genericMenu = new GenericMenu();
						foreach (Type objectType in TypeHelpers.ObjectTypeList)
						{
							string fullName = objectType.FullName;
							string text = fullName.Replace('.', '/');
							genericMenu.AddItem(new GUIContent(text), fullName == fsmVar.ObjectType.FullName, SetFsmVarObjectType, fullName);
						}
						genericMenu.ShowAsContext();
					}
					GUILayout.EndHorizontal();
				}
			}
			editingObject = fsmVar;
			editingVariableType = fsmVar.Type;
			editingType = fsmVar.ObjectType;
			if (CustomAttributeHelpers.GetUIHint(attributes) == UIHint.Variable)
			{
				if (fsmVar.Type == VariableType.Array)
				{
					VariableEditor.FsmVarPopup(label, FsmEditor.SelectedFsm, fsmVar, fsmVar.arrayValue.ElementType, fsmVar.arrayValue.ObjectType);
				}
				else
				{
					VariableEditor.FsmVarPopup(label, FsmEditor.SelectedFsm, fsmVar, (attribute != null) ? fsmVar.Type : VariableType.Unknown, fsmVar.RealType);
				}
			}
			else
			{
				fsmVar.NamedVar = (NamedVariable)GUIForFieldTypes(label.text, fsmVar.NamedVarType, fsmVar.NamedVar, attributes);
			}
			return fsmVar;
		}

		private void SetFsmVarObjectType(object userdata)
		{
			if (contextMenuObject is FsmVar fsmVar)
			{
				fsmVar.NamedVar = null;
				fsmVar.ObjectType = ReflectionUtils.GetGlobalType(userdata as string);
			}
		}

		private bool MatchElementType(FsmVar fsmVar, string fieldName)
		{
			bool flag = false;
			FieldInfo[] fields = editingAction.GetType().GetFields();
			foreach (FieldInfo fieldInfo in fields)
			{
				if (!(fieldInfo.Name == fieldName))
				{
					continue;
				}
				if (!(fieldInfo.FieldType == typeof(FsmArray)))
				{
					break;
				}
				FsmArray fsmArray = (FsmArray)fieldInfo.GetValue(editingAction);
				if (fsmVar.Type != fsmArray.ElementType)
				{
					fsmVar.Type = fsmArray.ElementType;
					flag = true;
				}
				if (fsmVar.Type == VariableType.Enum)
				{
					if (flag || (object)fsmVar.EnumType != fsmArray.ObjectType)
					{
						fsmVar.EnumType = fsmArray.ObjectType;
						flag = true;
					}
				}
				else if (fsmVar.Type == VariableType.Object && (flag || (object)fsmVar.ObjectType != fsmArray.ObjectType))
				{
					fsmVar.ObjectType = fsmArray.ObjectType;
					flag = true;
				}
				break;
			}
			return flag;
		}

		private void MatchFieldType(FsmEnum fsmEnum, string fieldName)
		{
			FieldInfo[] fields = editingAction.GetType().GetFields();
			foreach (FieldInfo fieldInfo in fields)
			{
				if (fieldInfo.Name == fieldName)
				{
					if (fieldInfo.FieldType == typeof(FsmEnum))
					{
						fsmEnum.EnumType = ((FsmEnum)fieldInfo.GetValue(editingAction)).EnumType;
					}
					else if (fieldInfo.FieldType.IsEnum)
					{
						fsmEnum.EnumType = fieldInfo.FieldType;
					}
				}
			}
		}

		private FsmTemplateControl EditFsmTemplateControl(object fieldValue)
		{
			FsmTemplateControl fsmTemplateControl = ((FsmTemplateControl)fieldValue) ?? new FsmTemplateControl();
			FsmTemplateControlEditor.GetEditor(fsmTemplateControl).OnGUI();
			return fsmTemplateControl;
		}

		private FunctionCall EditFunctionCall(object fieldValue, object[] attributes)
		{
			FunctionCall functionCall = (FunctionCall)(editingObject = ((FunctionCall)fieldValue) ?? new FunctionCall());
			bool coroutinesOnly = CustomAttributeHelpers.GetUIHint(attributes) == UIHint.Coroutine;
			functionCall.FunctionName = EditMethodName(new GUIContent(Strings.ActionEditor_Method_Name), functionCall.FunctionName, coroutinesOnly);
			string text = FsmEditorGUILayout.ParameterTypePopup(Strings.ActionEditor_Parameter, functionCall.ParameterType);
			if (text != functionCall.ParameterType)
			{
				functionCall.ParameterType = text;
				functionCall.ResetParameters();
			}
			switch (functionCall.ParameterType)
			{
			case "int":
				functionCall.IntParameter = VariableEditor.FsmIntField(new GUIContent(Strings.Label_Int), FsmEditor.SelectedFsm, functionCall.IntParameter, attributes);
				break;
			case "float":
				functionCall.FloatParameter = VariableEditor.FsmFloatField(new GUIContent(Strings.Label_Float), FsmEditor.SelectedFsm, functionCall.FloatParameter);
				break;
			case "string":
				functionCall.StringParameter = VariableEditor.FsmStringField(new GUIContent(Strings.Label_String), FsmEditor.SelectedFsm, functionCall.StringParameter, attributes);
				break;
			case "Vector2":
				functionCall.Vector2Parameter = VariableEditor.FsmVector2Field(new GUIContent(Strings.Label_Vector2), FsmEditor.SelectedFsm, functionCall.Vector2Parameter);
				break;
			case "Vector3":
				functionCall.Vector3Parameter = VariableEditor.FsmVector3Field(new GUIContent(Strings.Label_Vector3), FsmEditor.SelectedFsm, functionCall.Vector3Parameter);
				break;
			case "Rect":
				functionCall.RectParamater = VariableEditor.FsmRectField(new GUIContent(Strings.Label_Rect), FsmEditor.SelectedFsm, functionCall.RectParamater);
				break;
			case "bool":
				functionCall.BoolParameter = VariableEditor.FsmBoolField(new GUIContent(Strings.Label_Bool), FsmEditor.SelectedFsm, functionCall.BoolParameter);
				break;
			case "GameObject":
				functionCall.GameObjectParameter = VariableEditor.FsmGameObjectField(new GUIContent(Strings.Label_GameObject), FsmEditor.SelectedFsm, functionCall.GameObjectParameter);
				break;
			case "Material":
				functionCall.MaterialParameter = VariableEditor.FsmMaterialField(new GUIContent(Strings.Label_Material), FsmEditor.SelectedFsm, functionCall.MaterialParameter);
				break;
			case "Texture":
				functionCall.TextureParameter = VariableEditor.FsmTextureField(new GUIContent(Strings.Label_Texture), FsmEditor.SelectedFsm, functionCall.TextureParameter);
				break;
			case "Color":
				functionCall.ColorParameter = VariableEditor.FsmColorField(new GUIContent(Strings.Label_Color), FsmEditor.SelectedFsm, functionCall.ColorParameter);
				break;
			case "Quaternion":
				functionCall.QuaternionParameter = VariableEditor.FsmQuaternionField(new GUIContent(Strings.Label_Quaternion), FsmEditor.SelectedFsm, functionCall.QuaternionParameter);
				break;
			case "Object":
				editingType = functionCall.ObjectParameter.ObjectType;
				functionCall.ObjectParameter = VariableEditor.FsmObjectField(new GUIContent(Strings.Label_Object), FsmEditor.SelectedFsm, functionCall.ObjectParameter, typeof(UnityEngine.Object), attributes);
				break;
			case "Enum":
				GUILayout.BeginHorizontal();
				EditorGUILayout.PrefixLabel(Strings.Label_Enum_Type);
				if (GUILayout.Button(FsmEditorContent.TempContent(functionCall.EnumParameter.EnumType.Name, functionCall.EnumParameter.EnumType.FullName), EditorStyles.popup))
				{
					contextMenuObject = functionCall;
					GenericMenu genericMenu = new GenericMenu();
					foreach (Type enumType in TypeHelpers.EnumTypeList)
					{
						string fullName = enumType.FullName;
						string text2 = fullName.Replace('.', '/');
						genericMenu.AddItem(new GUIContent(text2), fullName == functionCall.EnumParameter.EnumType.FullName, SetFunctionCallEnumType, fullName);
					}
					genericMenu.ShowAsContext();
				}
				GUILayout.EndHorizontal();
				editingType = functionCall.EnumParameter.EnumType;
				functionCall.EnumParameter = VariableEditor.FsmEnumField(new GUIContent(Strings.Label_Enum_Value), FsmEditor.SelectedFsm, functionCall.EnumParameter, functionCall.EnumParameter.EnumType);
				break;
			case "Array":
				contextFsmArray = functionCall.ArrayParameter;
				contextTypeConstraint = VariableType.String;
				functionCall.ArrayParameter.SetType(VariableType.String);
				functionCall.ArrayParameter = VariableEditor.FsmArrayField(new GUIContent("Array"), FsmEditor.SelectedFsm, functionCall.ArrayParameter, functionCall.ArrayParameter.TypeConstraint);
				break;
			}
			return functionCall;
		}

		private static void SetFunctionCallEnumType(object userdata)
		{
			if (contextMenuObject is FunctionCall functionCall)
			{
				functionCall.EnumParameter.EnumType = ReflectionUtils.GetGlobalType(userdata as string);
			}
		}

		private FsmEventTarget EditFsmEventTarget(object fieldValue)
		{
			FsmEventTarget fsmEventTarget = (FsmEventTarget)(editingObject = ((FsmEventTarget)fieldValue) ?? new FsmEventTarget());
			FsmEventTarget.EventTarget eventTarget = (FsmEventTarget.EventTarget)(object)EditorGUILayout.EnumPopup(Strings.ActionEditor_Event_Target, fsmEventTarget.target);
			if (eventTarget != fsmEventTarget.target)
			{
				fsmEventTarget.target = eventTarget;
				fsmEventTarget.ResetParameters();
			}
			if (cachedData.realActionName == Strings.ActionEditor_Set_Event_Target)
			{
				FSMEventTargetContextGlobal = fsmEventTarget;
			}
			else
			{
				fsmEventTargetContext = fsmEventTarget;
			}
			switch (fsmEventTarget.target)
			{
			case FsmEventTarget.EventTarget.GameObject:
				if (FsmEditorSettings.ShowHints)
				{
					GUILayout.Box(Strings.Hint_Send_Event_to_GameObject, FsmEditorStyles.HintBox);
				}
				fsmEventTarget.gameObject = EditFsmOwnerDefault(new GUIContent(Strings.Label_GameObject, Strings.ActionEditor_Tooltip_Send_Event_to_GameObject), fsmEventTarget.gameObject);
				editingObject = fsmEventTarget;
				editingField = FsmEventTargetSendToChildrenField;
				fsmEventTarget.sendToChildren = VariableEditor.FsmBoolField(new GUIContent(Strings.ActionEditor_Send_To_Children, Strings.ActionEditor_Send_To_Children_Tooltip), FsmEditor.SelectedFsm, fsmEventTarget.sendToChildren);
				break;
			case FsmEventTarget.EventTarget.GameObjectFSM:
				if (FsmEditorSettings.ShowHints)
				{
					GUILayout.Box(Strings.Hint_Send_Event_to_FSM_on_GameObject, FsmEditorStyles.HintBox);
				}
				fsmEventTarget.gameObject = EditFsmOwnerDefault(new GUIContent(Strings.Label_GameObject, Strings.ActionEditor_Send_Event_to_FSM_on_GameObject_Tooltip), fsmEventTarget.gameObject);
				editingObject = fsmEventTarget;
				editingField = FsmEventTargetFsmNameField;
				fsmEventTarget.fsmName = VariableEditor.FsmStringField(new GUIContent(Strings.ActionEditor_EditFsmEventTarget_FSM_Name, Strings.ActionEditor_EditFsmEventTarget_FSM_Name_Tooltip), FsmEditor.SelectedFsm, fsmEventTarget.fsmName, new object[1]
				{
					new UIHintAttribute(UIHint.FsmName)
				});
				break;
			case FsmEventTarget.EventTarget.FSMComponent:
				if (FsmEditorSettings.ShowHints)
				{
					GUILayout.Box(Strings.Hint_Send_Event_to_FsmComponent, FsmEditorStyles.HintBox);
				}
				fsmEventTarget.fsmComponent = (PlayMakerFSM)EditorGUILayout.ObjectField(new GUIContent(Strings.ActionEditor_EditFsmEventTarget_FSM_Component, Strings.ActionEditor_EditFsmEventTarget_FSM_Component_Tooltip), fsmEventTarget.fsmComponent, typeof(PlayMakerFSM), !FsmEditor.SelectedFsmIsPersistent());
				FsmEditorGUILayout.ReadonlyTextField((fsmEventTarget.fsmComponent == null) ? "" : fsmEventTarget.fsmComponent.Fsm.Name);
				break;
			case FsmEventTarget.EventTarget.BroadcastAll:
				if (FsmEditorSettings.ShowHints)
				{
					GUILayout.Box(Strings.Hint_Broadcast_Event, FsmEditorStyles.HintBox);
				}
				editingField = FsmEventTargetExcludeSelfField;
				fsmEventTarget.excludeSelf = VariableEditor.FsmBoolField(new GUIContent(Strings.ActionEditor_EditFsmEventTarget_Exclude_Self), FsmEditor.SelectedFsm, fsmEventTarget.excludeSelf);
				break;
			case FsmEventTarget.EventTarget.HostFSM:
				if (FsmEditorSettings.ShowHints)
				{
					GUILayout.Box(Strings.Hint_Send_Event_To_Host, FsmEditorStyles.HintBox);
				}
				break;
			case FsmEventTarget.EventTarget.SubFSMs:
				if (FsmEditorSettings.ShowHints)
				{
					GUILayout.Box(Strings.Hint_Send_Event_To_SubFSMs, FsmEditorStyles.HintBox);
				}
				break;
			}
			return fsmEventTarget;
		}

		private static string EditStringValue(GUIContent label, object fieldValue, object[] attributes)
		{
			string text = ((string)fieldValue) ?? string.Empty;
			switch (CustomAttributeHelpers.GetUIHint(attributes))
			{
			case UIHint.AnimatorFloat:
				GUILayout.BeginHorizontal();
				text = EditorGUILayout.TextField(label, text);
				StringEditor.AnimatorFloatPopup(GameObjectContext, null, editingAction, editingField);
				GUILayout.EndHorizontal();
				return text;
			case UIHint.AnimatorInt:
				GUILayout.BeginHorizontal();
				text = EditorGUILayout.TextField(label, text);
				StringEditor.AnimatorIntPopup(GameObjectContext, null, editingAction, editingField);
				GUILayout.EndHorizontal();
				return text;
			case UIHint.AnimatorBool:
				GUILayout.BeginHorizontal();
				text = EditorGUILayout.TextField(label, text);
				StringEditor.AnimatorBoolPopup(GameObjectContext, null, editingAction, editingField);
				GUILayout.EndHorizontal();
				return text;
			case UIHint.AnimatorTrigger:
				GUILayout.BeginHorizontal();
				text = EditorGUILayout.TextField(label, text);
				StringEditor.AnimatorTriggerPopup(GameObjectContext, null, editingAction, editingField);
				GUILayout.EndHorizontal();
				return text;
			case UIHint.Comment:
				return EditorGUILayout.TextArea(text, FsmEditorStyles.TextArea, GUILayout.ExpandHeight(!PreviewMode));
			case UIHint.TextArea:
				GUILayout.Label(label);
				return EditorGUILayout.TextArea(text, FsmEditorStyles.TextArea, GUILayout.MinHeight(44f));
			case UIHint.Tag:
				return EditorGUILayout.TagField(label, text);
			case UIHint.TagMenu:
				return EditTag(label, text);
			case UIHint.Description:
				GUILayout.Box(text, FsmEditorStyles.InfoBox);
				return text;
			case UIHint.Animation:
				GUILayout.BeginHorizontal();
				text = EditorGUILayout.TextField(label, text);
				StringEditor.AnimationNamePopup(GameObjectContext, null, editingAction, editingField);
				GUILayout.EndHorizontal();
				return text;
			case UIHint.Behaviour:
				return EditComponentName(label, text, typeof(Behaviour));
			case UIHint.Script:
				text = EditComponentName(label, text, typeof(MonoBehaviour));
				TrySetBehaviourContext(text);
				return text;
			case UIHint.Method:
				return EditMethodName(label, text, coroutinesOnly: false);
			case UIHint.ScriptComponent:
				return EditScriptName(label, text);
			default:
				return EditorGUILayout.TextField(label, text);
			}
		}

		public static string EditTag(GUIContent label, string tag)
		{
			List<string> list = new List<string> { "<Any Tag>" };
			list.AddRange(InternalEditorUtility.tags);
			int selectedIndex = 0;
			if (tag != "")
			{
				for (int i = 1; i < list.Count; i++)
				{
					if (!(list[i] != tag))
					{
						selectedIndex = i;
						break;
					}
				}
			}
			selectedIndex = EditorGUILayout.Popup(label.text, selectedIndex, list.ToArray());
			tag = ((selectedIndex == 0) ? "" : list[selectedIndex]);
			return tag;
		}

		public static string EditScriptName(GUIContent label, string name)
		{
			GUILayout.BeginHorizontal();
			name = EditorGUILayout.TextField(label, name);
			bool changed = GUI.changed;
			GUI.changed = false;
			string text = FsmEditorGUILayout.ScriptListPopup();
			if (GUI.changed)
			{
				name = text;
			}
			else
			{
				GUI.changed = changed;
			}
			GUILayout.EndHorizontal();
			return name;
		}

		public static string EditComponentName(GUIContent label, string name, Type componentType)
		{
			GUILayout.BeginHorizontal();
			name = EditorGUILayout.TextField(label, name);
			bool changed = GUI.changed;
			GUI.changed = false;
			string text = FsmEditorGUILayout.ComponentNamePopup(GameObjectContext, componentType);
			if (GUI.changed)
			{
				name = text;
			}
			else
			{
				GUI.changed = changed;
			}
			GUILayout.EndHorizontal();
			return name;
		}

		public static string EditFsmEvent(GUIContent label, string name)
		{
			GUILayout.BeginHorizontal();
			name = EditorGUILayout.TextField(label, name);
			bool changed = GUI.changed;
			GUI.changed = false;
			string text = FsmEditorGUILayout.FsmEventPopup(GameObjectContext, fsmNameContext);
			if (GUI.changed)
			{
				name = text;
			}
			else
			{
				GUI.changed = changed;
			}
			GUILayout.EndHorizontal();
			return name;
		}

		public static void AnimatorFloatPopup(FsmString fsmString)
		{
			StringEditor.AnimatorFloatPopup(GameObjectContext, fsmString);
		}

		public static void AnimatorIntPopup(FsmString fsmString)
		{
			StringEditor.AnimatorIntPopup(GameObjectContext, fsmString);
		}

		public static void AnimatorBoolPopup(FsmString fsmString)
		{
			StringEditor.AnimatorBoolPopup(GameObjectContext, fsmString);
		}

		public static void AnimatorTriggerPopup(FsmString fsmString)
		{
			StringEditor.AnimatorTriggerPopup(GameObjectContext, fsmString);
		}

		public static void AnimationNamePopup(FsmString fsmString)
		{
			StringEditor.AnimationNamePopup(GameObjectContext, fsmString);
		}

		public static void FsmNamePopup(FsmString fsmString)
		{
			fsmNameContext = fsmString.Value;
			StringEditor.FsmNamePopup(GameObjectContext, fsmString);
		}

		public static void VariablePopup(FsmString fsmString, UIHint hint)
		{
			StringEditor.VariablesPopup(GameObjectContext, fsmNameContext, hint, fsmString);
		}

		public static string EditMethodName(GUIContent label, string name, bool coroutinesOnly)
		{
			GUILayout.BeginHorizontal();
			name = EditorGUILayout.TextField(label, name);
			bool changed = GUI.changed;
			GUI.changed = false;
			string text = FsmEditorGUILayout.MethodNamePopup(GameObjectContext, behaviourContext, 1, coroutinesOnly);
			if (GUI.changed)
			{
				name = text;
			}
			else
			{
				GUI.changed = changed;
			}
			GUILayout.EndHorizontal();
			return name;
		}

		private static float EditFloatValue(GUIContent label, object fieldValue, IEnumerable<object> attributes)
		{
			HasFloatSliderAttribute attribute = CustomAttributeHelpers.GetAttribute<HasFloatSliderAttribute>(attributes);
			if (attribute == null)
			{
				return EditorGUILayout.FloatField(label, Convert.ToSingle(fieldValue));
			}
			return FsmEditorGUILayout.FloatSlider(label, (float)fieldValue, attribute.MinValue, attribute.MaxValue);
		}

		private static int EditIntValue(GUIContent label, object fieldValue, object[] attributes)
		{
			HasIntSliderAttribute attribute = CustomAttributeHelpers.GetAttribute<HasIntSliderAttribute>(attributes);
			if (attribute != null)
			{
				return FsmEditorGUILayout.IntSlider(label, (int)fieldValue, attribute.MinValue, attribute.MaxValue);
			}
			return CustomAttributeHelpers.GetUIHint(attributes) switch
			{
				UIHint.Layer => EditorGUILayout.LayerField(label, Convert.ToInt32(fieldValue, CultureInfo.InvariantCulture)), 
				UIHint.LayerMask => GUIHelpers.LayerMaskField(label, Convert.ToInt32(fieldValue, CultureInfo.InvariantCulture)), 
				_ => EditorGUILayout.IntField(label, Convert.ToInt32(fieldValue, CultureInfo.CurrentCulture)), 
			};
		}

		public static FsmFloat EditFsmFloat(GUIContent label, object fieldValue, object[] attributes)
		{
			FsmFloat fsmFloat = ((FsmFloat)fieldValue) ?? new FsmFloat(string.Empty);
			if (CustomAttributeHelpers.GetUIHint(attributes) == UIHint.Variable)
			{
				return VariableEditor.FsmFloatPopup(label, FsmEditor.SelectedFsm, fsmFloat);
			}
			HasFloatSliderAttribute attribute = CustomAttributeHelpers.GetAttribute<HasFloatSliderAttribute>(attributes);
			if (attribute == null)
			{
				return VariableEditor.FsmFloatField(label, FsmEditor.SelectedFsm, fsmFloat);
			}
			return VariableEditor.FsmFloatSlider(label, FsmEditor.SelectedFsm, fsmFloat, attribute.MinValue, attribute.MaxValue);
		}

		private static FsmInt EditFsmInt(GUIContent label, object fieldValue, object[] attributes)
		{
			FsmInt fsmInt = ((FsmInt)fieldValue) ?? new FsmInt("");
			if (CustomAttributeHelpers.GetUIHint(attributes) == UIHint.Variable)
			{
				return VariableEditor.FsmIntPopup(label, FsmEditor.SelectedFsm, fsmInt);
			}
			HasIntSliderAttribute attribute = CustomAttributeHelpers.GetAttribute<HasIntSliderAttribute>(attributes);
			if (attribute == null)
			{
				return VariableEditor.FsmIntField(label, FsmEditor.SelectedFsm, fsmInt, attributes);
			}
			return VariableEditor.FsmIntSlider(label, FsmEditor.SelectedFsm, fsmInt, attribute.MinValue, attribute.MaxValue);
		}

		private static FsmBool EditFsmBool(GUIContent label, object fieldValue, object[] attributes)
		{
			FsmBool fsmBool = ((FsmBool)fieldValue) ?? new FsmBool("");
			if (CustomAttributeHelpers.GetUIHint(attributes) != UIHint.Variable)
			{
				return VariableEditor.FsmBoolField(label, FsmEditor.SelectedFsm, fsmBool);
			}
			return VariableEditor.FsmBoolPopup(label, FsmEditor.SelectedFsm, fsmBool);
		}

		private static FsmString EditFsmString(GUIContent label, object fieldValue, object[] attributes)
		{
			FsmString fsmString = ((FsmString)fieldValue) ?? new FsmString();
			if (CustomAttributeHelpers.GetUIHint(attributes) != UIHint.Variable)
			{
				return VariableEditor.FsmStringField(label, FsmEditor.SelectedFsm, fsmString, attributes);
			}
			return VariableEditor.FsmStringPopup(label, FsmEditor.SelectedFsm, fsmString);
		}

		private static FsmVector2 EditFsmVector2(GUIContent label, object fieldValue, object[] attributes)
		{
			FsmVector2 fsmVector = ((FsmVector2)fieldValue) ?? new FsmVector2();
			if (CustomAttributeHelpers.GetUIHint(attributes) != UIHint.Variable)
			{
				return VariableEditor.FsmVector2Field(label, FsmEditor.SelectedFsm, fsmVector);
			}
			return VariableEditor.FsmVector2Popup(label, FsmEditor.SelectedFsm, fsmVector);
		}

		private static FsmVector3 EditFsmVector3(GUIContent label, object fieldValue, object[] attributes)
		{
			FsmVector3 fsmVector = ((FsmVector3)fieldValue) ?? new FsmVector3();
			if (CustomAttributeHelpers.GetUIHint(attributes) != UIHint.Variable)
			{
				return VariableEditor.FsmVector3Field(label, FsmEditor.SelectedFsm, fsmVector);
			}
			return VariableEditor.FsmVector3Popup(label, FsmEditor.SelectedFsm, fsmVector);
		}

		private static FsmRect EditFsmRect(GUIContent label, object fieldValue, object[] attributes)
		{
			FsmRect fsmRect = ((FsmRect)fieldValue) ?? new FsmRect();
			if (CustomAttributeHelpers.GetUIHint(attributes) != UIHint.Variable)
			{
				return VariableEditor.FsmRectField(label, FsmEditor.SelectedFsm, fsmRect);
			}
			return VariableEditor.FsmRectPopup(label, FsmEditor.SelectedFsm, fsmRect);
		}

		private static FsmQuaternion EditFsmQuaternion(GUIContent label, object fieldValue, object[] attributes)
		{
			FsmQuaternion fsmQauternion = ((FsmQuaternion)fieldValue) ?? new FsmQuaternion();
			if (CustomAttributeHelpers.GetUIHint(attributes) != UIHint.Variable)
			{
				return VariableEditor.FsmQuaternionField(label, FsmEditor.SelectedFsm, fsmQauternion);
			}
			return VariableEditor.FsmQuaternionPopup(label, FsmEditor.SelectedFsm, fsmQauternion);
		}

		private static FsmObject EditFsmObject(GUIContent label, object fieldValue, object[] attributes)
		{
			FsmObject fsmObject = ((FsmObject)fieldValue) ?? new FsmObject();
			if (CustomAttributeHelpers.GetUIHint(attributes) != UIHint.Variable)
			{
				return VariableEditor.FsmObjectField(label, FsmEditor.SelectedFsm, fsmObject, CustomAttributeHelpers.GetObjectType(attributes, fsmObject.ObjectType), attributes);
			}
			return VariableEditor.FsmObjectPopup(label, FsmEditor.SelectedFsm, fsmObject, CustomAttributeHelpers.GetObjectType(attributes));
		}

		private static FsmMaterial EditFsmMaterial(GUIContent label, object fieldValue, object[] attributes)
		{
			FsmMaterial fsmObject = ((FsmMaterial)fieldValue) ?? new FsmMaterial();
			if (CustomAttributeHelpers.GetUIHint(attributes) != UIHint.Variable)
			{
				return VariableEditor.FsmMaterialField(label, FsmEditor.SelectedFsm, fsmObject);
			}
			return VariableEditor.FsmMaterialPopup(label, FsmEditor.SelectedFsm, fsmObject);
		}

		private static FsmTexture EditFsmTexture(GUIContent label, object fieldValue, object[] attributes)
		{
			FsmTexture fsmObject = ((FsmTexture)fieldValue) ?? new FsmTexture();
			if (CustomAttributeHelpers.GetUIHint(attributes) != UIHint.Variable)
			{
				return VariableEditor.FsmTextureField(label, FsmEditor.SelectedFsm, fsmObject);
			}
			return VariableEditor.FsmTexturePopup(label, FsmEditor.SelectedFsm, fsmObject);
		}

		private static FsmColor EditFsmColor(GUIContent label, object fieldValue, object[] attributes)
		{
			FsmColor fsmColor = ((FsmColor)fieldValue) ?? new FsmColor();
			if (CustomAttributeHelpers.GetUIHint(attributes) != UIHint.Variable)
			{
				return VariableEditor.FsmColorField(label, FsmEditor.SelectedFsm, fsmColor);
			}
			return VariableEditor.FsmColorPopup(label, FsmEditor.SelectedFsm, fsmColor);
		}

		private static FsmGameObject EditFsmGameObject(GUIContent label, object fieldValue, object[] attributes)
		{
			FsmGameObject fsmGameObject = ((FsmGameObject)fieldValue) ?? new FsmGameObject(string.Empty);
			if (CustomAttributeHelpers.GetUIHint(attributes) == UIHint.Variable)
			{
				return VariableEditor.FsmGameObjectPopup(label, FsmEditor.SelectedFsm, fsmGameObject);
			}
			fsmGameObject = VariableEditor.FsmGameObjectField(label, FsmEditor.SelectedFsm, fsmGameObject);
			if (fsmGameObject.Value != null)
			{
				GameObjectContext = fsmGameObject.Value;
			}
			return fsmGameObject;
		}

		private FsmEnum EditFsmEnum(GUIContent label, object fieldValue, object[] attributes)
		{
			FsmEnum fsmEnum = ((FsmEnum)fieldValue) ?? new FsmEnum();
			Type type = null;
			ObjectTypeAttribute attribute = CustomAttributeHelpers.GetAttribute<ObjectTypeAttribute>(attributes);
			if (attribute != null)
			{
				type = (fsmEnum.EnumType = attribute.ObjectType);
			}
			MatchFieldTypeAttribute attribute2 = CustomAttributeHelpers.GetAttribute<MatchFieldTypeAttribute>(attributes);
			if (attribute2 != null)
			{
				MatchFieldType(fsmEnum, attribute2.FieldName);
				type = fsmEnum.EnumType;
			}
			if (type == null && !CustomAttributeHelpers.HasAttribute<HideTypeFilter>(attributes))
			{
				VariableEditor.EnumTypeSelector(fsmEnum);
			}
			if (CustomAttributeHelpers.GetUIHint(attributes) == UIHint.Variable)
			{
				return VariableEditor.FsmEnumPopup(label, FsmEditor.SelectedFsm, fsmEnum, type);
			}
			return VariableEditor.FsmEnumField(label, FsmEditor.SelectedFsm, fsmEnum, fsmEnum.EnumType);
		}

		private FsmArray EditFsmArray(GUIContent label, object fieldValue, object[] attributes)
		{
			FsmArray fsmArray = (editingFsmArray = ((FsmArray)fieldValue) ?? new FsmArray());
			bool flag = CustomAttributeHelpers.GetUIHint(attributes) == UIHint.Variable;
			ArrayEditorAttribute attribute = CustomAttributeHelpers.GetAttribute<ArrayEditorAttribute>(attributes);
			VariableType variableType;
			if (attribute != null)
			{
				variableType = attribute.VariableType;
				if (attribute.ObjectType != null)
				{
					fsmArray.ObjectType = attribute.ObjectType;
				}
			}
			else
			{
				variableType = fsmArray.ElementType;
			}
			if (flag)
			{
				editingTypeConstraint = variableType;
				return VariableEditor.FsmArrayPopup(label, FsmEditor.SelectedFsm, fsmArray, variableType);
			}
			if (variableType == VariableType.Unknown && fsmArray.ElementType == VariableType.Unknown)
			{
				throw new ArrayTypeMismatchException(Strings.EditFsmArray_Unknown_FsmArray_Type);
			}
			if (attribute == null)
			{
				variableType = fsmArray.ElementType;
			}
			fsmArray = VariableEditor.FsmArrayField(label, FsmEditor.SelectedFsm, fsmArray, variableType);
			editingTypeConstraint = variableType;
			if (!fsmArray.UseVariable)
			{
				Type type = FsmUtility.GetVariableRealType(variableType);
				if (type == typeof(UnityEngine.Object))
				{
					type = fsmArray.ObjectType;
				}
				fsmArray.Values = (object[])EditArray(new GUIContent(Strings.Label_Size), type, fsmArray.Values, attributes);
				if (actionIsDirty)
				{
					fsmArray.SaveChanges();
				}
			}
			editingFsmArray = null;
			return fsmArray;
		}

		[Localizable(false)]
		private static FsmOwnerDefault EditFsmOwnerDefault(GUIContent label, object fieldValue)
		{
			FsmOwnerDefault fsmOwnerDefault = ((FsmOwnerDefault)fieldValue) ?? new FsmOwnerDefault();
			OwnerDefaultOption ownerDefaultOption = (OwnerDefaultOption)(object)EditorGUILayout.EnumPopup(label, fsmOwnerDefault.OwnerOption);
			if (ownerDefaultOption != fsmOwnerDefault.OwnerOption)
			{
				FsmEditor.RecordUndo("Select Variable");
				fsmOwnerDefault.OwnerOption = ownerDefaultOption;
				if (fsmOwnerDefault.OwnerOption == OwnerDefaultOption.UseOwner)
				{
					fsmOwnerDefault.GameObject = new FsmGameObject();
				}
			}
			if (fsmOwnerDefault.OwnerOption == OwnerDefaultOption.SpecifyGameObject)
			{
				editingObject = fsmOwnerDefault;
				editingField = FsmOwnerDefaultGameObjectField;
				fsmOwnerDefault.GameObject = VariableEditor.FsmGameObjectField(new GUIContent("  "), FsmEditor.SelectedFsm, fsmOwnerDefault.GameObject);
				if (fsmOwnerDefault.GameObject.Value != null)
				{
					GameObjectContext = fsmOwnerDefault.GameObject.Value;
				}
			}
			else
			{
				if (fsmOwnerDefault.GameObject.UseVariable || fsmOwnerDefault.GameObject.Value != null)
				{
					fsmOwnerDefault.GameObject = new FsmGameObject();
				}
				if (FsmEditor.SelectedFsm != null)
				{
					GameObjectContext = FsmEditor.SelectedFsm.GameObject;
				}
			}
			return fsmOwnerDefault;
		}

		public static void TrySetBehaviourContext(string behaviourName)
		{
			if (!(GameObjectContext == null) && !string.IsNullOrEmpty(behaviourName))
			{
				Type globalType = ReflectionUtils.GetGlobalType(behaviourName);
				if (globalType != null)
				{
					behaviourContext = (MonoBehaviour)GameObjectContext.GetComponent(globalType);
				}
			}
		}

		private static bool CanConvert(NamedVariable from, NamedVariable to)
		{
			if (from == null || to == null)
			{
				return false;
			}
			VariableType variableType = from.VariableType;
			VariableType variableType2 = to.VariableType;
			if (variableType == variableType2)
			{
				return false;
			}
			if (variableType2 == VariableType.String)
			{
				return true;
			}
			switch (variableType)
			{
			case VariableType.Float:
				if (variableType2 == VariableType.Int)
				{
					return true;
				}
				break;
			case VariableType.Int:
				if (variableType2 == VariableType.Float || variableType2 == VariableType.Bool)
				{
					return true;
				}
				break;
			case VariableType.Bool:
				if (variableType2 == VariableType.Int)
				{
					return true;
				}
				break;
			case VariableType.String:
				if (variableType2 == VariableType.Int || variableType2 == VariableType.Float)
				{
					return true;
				}
				break;
			case VariableType.Vector2:
				if (variableType2 == VariableType.Vector3)
				{
					return true;
				}
				break;
			case VariableType.Enum:
				if (variableType2 == VariableType.Int)
				{
					return true;
				}
				break;
			case VariableType.Object:
				if ((variableType2 == VariableType.GameObject && from.ObjectType == typeof(GameObject)) || (variableType2 == VariableType.Material && from.ObjectType == typeof(Material)) || (variableType2 == VariableType.Texture && from.ObjectType == typeof(Texture)))
				{
					return true;
				}
				break;
			case VariableType.GameObject:
				if (variableType2 == VariableType.Object && to.ObjectType == typeof(GameObject))
				{
					return true;
				}
				break;
			case VariableType.Material:
				if (variableType2 == VariableType.Object && to.ObjectType == typeof(Material))
				{
					return true;
				}
				break;
			case VariableType.Texture:
				if (variableType2 == VariableType.Object && to.ObjectType == typeof(Texture))
				{
					return true;
				}
				break;
			default:
				throw new ArgumentOutOfRangeException();
			case VariableType.Unknown:
			case VariableType.Vector3:
			case VariableType.Color:
			case VariableType.Rect:
			case VariableType.Quaternion:
			case VariableType.Array:
				break;
			}
			return false;
		}

		[Localizable(false)]
		public static void DoVariableSelector(GUIContent label, Fsm fsm, VariableType variableType, NamedVariable selected, VariableType typeConstraint = VariableType.Unknown, Type objectConstraint = null)
		{
			editingVariable = selected;
			editingVariableType = variableType;
			editingTypeConstraint = typeConstraint;
			editingType = objectConstraint;
			if (selected != null && variableType != VariableType.Unknown && (selected.VariableType != variableType || !selected.TestTypeConstraint(typeConstraint, objectConstraint)))
			{
				if (selected.UsesVariable)
				{
					editingField.SetValue(editingObject, selected.ResetVariableReference());
					exitGUI = true;
					return;
				}
				selected = null;
			}
			string text = ((selected != null) ? selected.GetDisplayName() : Strings.Label_None);
			FsmEditorGUILayout.PrefixLabel(label);
			Rect rect = GUILayoutUtility.GetRect(label, EditorStyles.popup);
			bool changed = GUI.changed;
			if (!GUI.Button(rect, text, EditorStyles.popup))
			{
				return;
			}
			if (!changed)
			{
				GUI.changed = false;
			}
			if (Event.current.button == 1)
			{
				DoVariableButtonContextMenu(rect, selected);
				return;
			}
			SaveEditingContext();
			if (Event.current.control)
			{
				if (CanAddNewVariable(variableType, typeConstraint, objectConstraint))
				{
					if (editingObject is FsmProperty fsmProperty)
					{
						DoNewVariableDropdown(rect, Labels.EnforceNamingConvention(fsmProperty.PropertyName));
					}
					else
					{
						DoNewVariableDropdown(rect, Labels.EnforceNamingConvention(label.text));
					}
				}
				return;
			}
			GenericMenu genericMenu = new GenericMenu();
			genericMenu.AddItem(new GUIContent(Strings.Label_None), selected?.IsNone ?? true, DoVariableSelection, null);
			bool flag = CustomAttributeHelpers.HasUIHint(editingField, UIHint.Variable) && !CustomAttributeHelpers.HasAttribute<ReadonlyAttribute>(editingField);
			NamedVariable[] namedVariablesSorted;
			if (fsm != null)
			{
				namedVariablesSorted = fsm.Variables.GetNamedVariablesSorted(variableType);
				foreach (NamedVariable namedVariable in namedVariablesSorted)
				{
					if (namedVariable.TestTypeConstraint(typeConstraint, objectConstraint))
					{
						genericMenu.AddItem(Menus.FormatItem(namedVariable.Name), selected == namedVariable, DoVariableSelection, namedVariable);
					}
				}
				if (!flag)
				{
					namedVariablesSorted = fsm.Variables.GetAllNamedVariablesSorted();
					foreach (NamedVariable namedVariable2 in namedVariablesSorted)
					{
						if (CanConvert(namedVariable2, editingVariable))
						{
							genericMenu.AddItem(Menus.FormatItem("Convert/" + namedVariable2.Name), selected != null && selected.Name == namedVariable2.Name, DoCastVariableSelection, namedVariable2);
						}
					}
				}
			}
			namedVariablesSorted = FsmVariables.GlobalVariables.GetNamedVariablesSorted(variableType);
			foreach (NamedVariable namedVariable3 in namedVariablesSorted)
			{
				if (namedVariable3.TestTypeConstraint(typeConstraint, objectConstraint))
				{
					genericMenu.AddItem(Menus.FormatItem(Strings.Menu_GlobalsRoot + namedVariable3.Name), selected == namedVariable3, DoVariableSelection, namedVariable3);
				}
			}
			if (!flag)
			{
				namedVariablesSorted = FsmVariables.GlobalVariables.GetAllNamedVariablesSorted();
				foreach (NamedVariable namedVariable4 in namedVariablesSorted)
				{
					if (CanConvert(namedVariable4, editingVariable))
					{
						genericMenu.AddItem(Menus.FormatItem("Globals/Convert/" + namedVariable4.Name), selected != null && selected.Name == namedVariable4.Name, DoCastVariableSelection, namedVariable4);
					}
				}
			}
			if (CanAddNewVariable(contextVariableType, typeConstraint, objectConstraint))
			{
				genericMenu.AddSeparator("");
				genericMenu.AddItem(new GUIContent(Strings.Menu_NewVariable), on: false, DoNewVariableDropdown, rect);
				genericMenu.AddItem(new GUIContent(Strings.Menu_NewGlobalVariable), on: false, DoNewGlobalVariableDropdown, rect);
			}
			genericMenu.DropDown(rect);
		}

		private static void DoVariableButtonContextMenu(Rect area, NamedVariable variable)
		{
			FsmSearch.Update(FsmEditor.SelectedFsm);
			GenericMenu genericMenu = new GenericMenu();
			if (variable.IsNone)
			{
				genericMenu.AddDisabledItem(new GUIContent(Strings.Label_Edit_Variable));
			}
			else if (FsmVariables.GlobalVariables.Contains(variable))
			{
				genericMenu.AddItem(new GUIContent(Strings.Command_Edit_Global_Variable), on: false, EditVariable, variable);
			}
			else
			{
				genericMenu.AddItem(new GUIContent(Strings.Label_Edit_Variable), on: false, EditVariable, variable);
				genericMenu = Menus.AddVariableUsedByItems(genericMenu, variable, Strings.Label_Used_By + "/");
			}
			genericMenu.DropDown(area);
		}

		private static void EditVariable(object userdata)
		{
			if (userdata is NamedVariable variable)
			{
				if (FsmVariables.GlobalVariables.Contains(variable))
				{
					FsmEditor.OpenGlobalVariablesWindow();
					GlobalVariablesWindow.SelectAfterOpening(variable);
				}
				else
				{
					VariableManager.SelectAfterOpening(variable);
					FsmEditor.Inspector.SetMode(InspectorMode.VariableManager);
				}
			}
		}

		private static bool CanAddNewVariable(VariableType variableType, VariableType typeConstraint, Type objectConstraint)
		{
			switch (variableType)
			{
			case VariableType.Array:
				return CanAddNewVariable(typeConstraint, typeConstraint, objectConstraint);
			case VariableType.Unknown:
				return false;
			case VariableType.Object:
			case VariableType.Enum:
				if (objectConstraint == typeof(MonoBehaviour))
				{
					return false;
				}
				if (objectConstraint == typeof(UnityEngine.Component))
				{
					return false;
				}
				if (objectConstraint == typeof(UnityEngine.Object))
				{
					return false;
				}
				if (objectConstraint == typeof(Enum))
				{
					return false;
				}
				if (objectConstraint != null && objectConstraint.IsAbstract)
				{
					return false;
				}
				break;
			}
			return true;
		}

		private static void DoNewVariableDropdown(object userdata)
		{
			DoNewVariableDropdown((Rect)userdata, "");
		}

		private static Rect ConvertToWindowPos(Rect localRect)
		{
			localRect.x += (FsmEditorSettings.InspectorOnLeft ? FsmEditor.Window.position.x : (FsmEditor.Window.position.xMax - FsmEditor.InspectorPanelWidth));
			localRect.y += FsmEditor.Window.position.y + StateInspector.ActionsPanelRect.y + 3f - StateInspector.ScrollPosition.y;
			return localRect;
		}

		private static void DoNewVariableDropdown(Rect buttonRect, string variableName)
		{
			NewVariableWindow newVariableWindow = NewVariableWindow.CreateDropdown(Strings.Title_NewVariable, ConvertToWindowPos(buttonRect), FsmEditor.SelectedFsm.Variables, variableName);
			newVariableWindow.EditCommited = (TextField.EditCommitedCallback)Delegate.Combine(newVariableWindow.EditCommited, new TextField.EditCommitedCallback(DoNewVariable));
		}

		private static void DoNewVariable(TextField textField)
		{
			if (FsmEditor.DisconnectCheck())
			{
				FsmEditor.RecordUndo(Strings.Command_Add_Variable);
				FsmEditor.SelectedFsm.AddVariable(contextVariableType, textField.Text, contextType, contextTypeConstraint);
				DoVariableSelection(FsmEditor.SelectedFsm.Variables.GetVariable(textField.Text), undo: false);
			}
		}

		private static void DoNewGlobalVariableDropdown(object userdata)
		{
			Rect localRect = (Rect)userdata;
			NewVariableWindow newVariableWindow = NewVariableWindow.CreateDropdown(Strings.Title_NewGlobalVariable, ConvertToWindowPos(localRect), FsmVariables.GlobalVariables, "");
			newVariableWindow.EditCommited = (TextField.EditCommitedCallback)Delegate.Combine(newVariableWindow.EditCommited, new TextField.EditCommitedCallback(DoNewGlobalVariable));
		}

		private static void DoNewGlobalVariable(TextField textField)
		{
			FsmEditor.RecordGlobalsUndo(Strings.Command_Add_Variable);
			FsmVariables.GlobalVariables.AddVariable(contextVariableType, textField.Text, contextType, contextTypeConstraint);
			NamedVariable variable = FsmVariables.GlobalVariables.LoadGlobalVariable(textField.Text);
			GlobalVariablesWindow.ResetView();
			DoVariableSelection(variable, undo: false);
		}

		private static void DoCastVariableSelection(object userdata)
		{
			if (userdata is NamedVariable namedVariable)
			{
				NamedVariable newVariableOfSameType = contextVariable.GetNewVariableOfSameType();
				newVariableOfSameType.UseVariable = true;
				newVariableOfSameType.SetName(namedVariable.Name);
				newVariableOfSameType.CastVariable = namedVariable;
				DoVariableSelection(newVariableOfSameType);
			}
		}

		private static void DoVariableSelection(object userdata)
		{
			DoVariableSelection(userdata as NamedVariable, undo: true);
		}

		[Localizable(false)]
		private static void DoVariableSelection(NamedVariable variable, bool undo)
		{
			if (undo)
			{
				Undo.IncrementCurrentGroup();
				FsmEditor.RecordUndo("Select Variable");
			}
			if (variable == null)
			{
				variable = contextVariable.GetNewVariableOfSameType();
				if (variable != null)
				{
					variable.UseVariable = true;
				}
			}
			else if (!EditorApplication.isPlaying)
			{
				variable = variable.Copy();
			}
			if (contextMenuObject is Array array)
			{
				array.SetValue(variable, contextMenuIndex);
			}
			else if (contextMenuObject is FsmVar)
			{
				((FsmVar)contextMenuObject).NamedVar = variable;
			}
			else if (contextMenuObject is FsmProperty)
			{
				FsmProperty fsmProperty = (FsmProperty)contextMenuObject;
				if (contextMenuFieldName == "TargetObject")
				{
					fsmProperty.TargetObject = variable as FsmObject;
				}
				else if (contextMenuFieldName == "SetVariable")
				{
					fsmProperty.SetVariable(variable);
					if (variable != null)
					{
						variable.ObjectType = (fsmProperty.PropertyType.IsArray ? fsmProperty.PropertyType.GetElementType() : fsmProperty.PropertyType);
					}
				}
			}
			else if (contextMenuObject is FunctionCall)
			{
				FunctionCall functionCall = (FunctionCall)contextMenuObject;
				switch (functionCall.ParameterType)
				{
				case "bool":
					functionCall.BoolParameter = variable as FsmBool;
					break;
				case "int":
					functionCall.IntParameter = variable as FsmInt;
					break;
				case "float":
					functionCall.FloatParameter = variable as FsmFloat;
					break;
				case "string":
					functionCall.StringParameter = variable as FsmString;
					break;
				case "Vector2":
					functionCall.Vector2Parameter = variable as FsmVector2;
					break;
				case "Vector3":
					functionCall.Vector3Parameter = variable as FsmVector3;
					break;
				case "Rect":
					functionCall.RectParamater = variable as FsmRect;
					break;
				case "GameObject":
					functionCall.GameObjectParameter = variable as FsmGameObject;
					break;
				case "Material":
					functionCall.MaterialParameter = variable as FsmMaterial;
					break;
				case "Texture":
					functionCall.TextureParameter = variable as FsmTexture;
					break;
				case "Color":
					functionCall.ColorParameter = variable as FsmColor;
					break;
				case "Quaternion":
					functionCall.QuaternionParameter = variable as FsmQuaternion;
					break;
				case "Object":
					functionCall.ObjectParameter = variable as FsmObject;
					break;
				case "Enum":
					functionCall.EnumParameter = variable as FsmEnum;
					break;
				case "Array":
					functionCall.ArrayParameter = variable as FsmArray;
					break;
				}
			}
			else
			{
				contextMenuField.SetValue(contextMenuObject, variable);
			}
			FsmEditor.SaveActions(undo: false);
			FsmEditor.SetFsmDirty();
			UpdateErrorChecks();
		}

		private static void UpdateErrorChecks()
		{
			if (!EditorApplication.isPlayingOrWillChangePlaymode && FsmEditor.SelectedFsm.HasErrors)
			{
				ActionReport.Remove(FsmEditor.SelectedFsm);
				FsmEditor.CheckFsmForErrors();
			}
		}

		public static void EventSelector(GUIContent label, FsmEvent selected, FsmEventTarget eventTarget = null)
		{
			if (eventTarget == null)
			{
				eventTarget = fsmEventTargetContext ?? FSMEventTargetContextGlobal;
			}
			string text = ((selected != null) ? selected.Name : "");
			GUILayout.BeginHorizontal();
			FsmEditorGUILayout.PrefixLabel(label, EditorStyles.popup);
			Rect rect = GUILayoutUtility.GetRect(GUIContent.none, EditorStyles.popup);
			if (GUI.Button(rect, text, EditorStyles.popup))
			{
				SaveEditingContext();
				if (Event.current.control)
				{
					DoNewEvent(rect);
				}
				else
				{
					GenerateEventMenu(FsmEditor.SelectedFsm, selected, eventTarget, rect).DropDown(rect);
				}
			}
			GUILayout.EndHorizontal();
		}

		private static GenericMenu GenerateEventMenu(Fsm fsm, FsmEvent selected, FsmEventTarget eventTarget, Rect buttonRect)
		{
			GenericMenu genericMenu = new GenericMenu();
			genericMenu.AddItem(new GUIContent(Strings.Label_None), selected == null, DoEventSelection, null);
			if (eventTarget == null)
			{
				eventTarget = FsmEventTarget.TargetSelf;
			}
			switch (eventTarget.target)
			{
			case FsmEventTarget.EventTarget.Self:
				genericMenu = AddFsmEventsMenu(fsm, genericMenu, selected, DoEventSelection);
				genericMenu.AddSeparator("");
				genericMenu = AddCommonEventMenus(genericMenu, "", selected, DoEventSelection);
				return AddNewEvent(genericMenu, buttonRect);
			case FsmEventTarget.EventTarget.GameObjectFSM:
				if (fsm != null)
				{
					genericMenu = AddFsmGlobalEventsMenu(GetTargetFSM(fsm.GetOwnerDefaultTarget(eventTarget.gameObject), eventTarget.fsmName), genericMenu, selected, DoEventSelection);
					genericMenu = AddFsmGlobalEventsMenu(fsm, genericMenu, selected, DoEventSelection);
				}
				genericMenu.AddSeparator("");
				genericMenu = AddGlobalEventsMenus(genericMenu, "", selected, DoEventSelection);
				return AddNewGlobalEvent(genericMenu, buttonRect);
			case FsmEventTarget.EventTarget.FSMComponent:
				if (eventTarget.fsmComponent != null)
				{
					genericMenu = AddFsmGlobalEventsMenu(eventTarget.fsmComponent.Fsm, genericMenu, selected, DoEventSelection);
				}
				genericMenu = AddFsmGlobalEventsMenu(fsm, genericMenu, selected, DoEventSelection);
				genericMenu.AddSeparator("");
				genericMenu = AddGlobalEventsMenus(genericMenu, "", selected, DoEventSelection);
				return AddNewGlobalEvent(genericMenu, buttonRect);
			case FsmEventTarget.EventTarget.GameObject:
			case FsmEventTarget.EventTarget.BroadcastAll:
			case FsmEventTarget.EventTarget.SubFSMs:
				genericMenu = AddFsmGlobalEventsMenu(fsm, genericMenu, selected, DoEventSelection);
				genericMenu.AddSeparator("");
				genericMenu = AddGlobalEventsMenus(genericMenu, "", selected, DoEventSelection);
				return AddNewGlobalEvent(genericMenu, buttonRect);
			case FsmEventTarget.EventTarget.HostFSM:
				genericMenu.AddSeparator("");
				genericMenu = AddFinishedEvent(genericMenu, selected, DoEventSelection);
				genericMenu = AddCommonEventMenus(genericMenu, "", selected, DoEventSelection);
				return AddNewEvent(genericMenu, buttonRect);
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		[Localizable(false)]
		public static GenericMenu AddFinishedEvent(GenericMenu menu, FsmEvent selectedEvent, GenericMenu.MenuFunction2 menuFunction)
		{
			menu.AddItem(new GUIContent("FINISHED"), selectedEvent == FsmEvent.Finished, menuFunction, FsmEvent.Finished);
			return menu;
		}

		public static GenericMenu AddEventListMenu(GenericMenu menu, string menuRoot, IEnumerable<FsmEvent> eventList, FsmEvent selectedEvent, GenericMenu.MenuFunction2 menuFunction)
		{
			string text = ((selectedEvent != null) ? selectedEvent.Name : "");
			if (eventList != null)
			{
				foreach (FsmEvent @event in eventList)
				{
					menu.AddItem(Menus.FormatItem(@event.Name), text == @event.Name, menuFunction, @event);
				}
			}
			return menu;
		}

		public static GenericMenu AddFsmEventsMenu(Fsm fsm, GenericMenu menu, FsmEvent selectedEvent, GenericMenu.MenuFunction2 menuFunction)
		{
			menu = AddEventListMenu(menu, "", new List<FsmEvent>((fsm != null) ? fsm.Events : new FsmEvent[0]), selectedEvent, menuFunction);
			return menu;
		}

		public static GenericMenu AddCommonEventMenus(GenericMenu menu, string menuRoot, FsmEvent selectedEvent, GenericMenu.MenuFunction2 menuFunction)
		{
			menu = AddCustomEventsMenu(menu, menuRoot, selectedEvent, menuFunction);
			menu = AddSystemEventsMenu(menu, menuRoot, selectedEvent, menuFunction);
			return menu;
		}

		public static GenericMenu AddFsmGlobalEventsMenu(Fsm fsm, GenericMenu menu, FsmEvent selectedEvent, GenericMenu.MenuFunction2 menuFunction)
		{
			string text = ((selectedEvent != null) ? selectedEvent.Name : "");
			if (fsm != null)
			{
				FsmEvent[] events = fsm.Events;
				foreach (FsmEvent fsmEvent in events)
				{
					if (fsmEvent.IsGlobal)
					{
						menu.AddItem(Menus.FormatItem(fsmEvent.Name), text == fsmEvent.Name, DoEventSelection, fsmEvent);
					}
				}
			}
			return menu;
		}

		public static GenericMenu AddCustomEventsMenu(GenericMenu menu, string eventRoot, FsmEvent selectedEvent, GenericMenu.MenuFunction2 menuFunction)
		{
			string text = ((selectedEvent != null) ? selectedEvent.Name : "");
			string text2 = Menus.MakeMenuRoot(eventRoot + Strings.Menu_GraphView_CustomEvents);
			foreach (FsmEvent item in FsmEvent.EventList.OrderBy((FsmEvent o) => o.Name).ToList())
			{
				if (!item.IsSystemEvent)
				{
					menu.AddItem(Menus.FormatItem(text2 + item.Name), text == item.Name, menuFunction, item);
				}
			}
			return menu;
		}

		public static GenericMenu AddGlobalEventsMenus(GenericMenu menu, string eventRoot, FsmEvent selectedEvent, GenericMenu.MenuFunction2 menuFunction)
		{
			string text = ((selectedEvent != null) ? selectedEvent.Name : "");
			string text2 = Menus.MakeMenuRoot(eventRoot + Strings.Menu_GraphView_GlobalEvents);
			foreach (FsmEvent item in FsmEvent.EventList.OrderBy((FsmEvent o) => o.Name).ToList())
			{
				if (item.IsGlobal)
				{
					menu.AddItem(Menus.FormatItem(text2 + item.Name), text == item.Name, menuFunction, item);
				}
			}
			return menu;
		}

		public static GenericMenu AddSystemEventsMenu(GenericMenu menu, string eventRoot, FsmEvent selectedEvent, GenericMenu.MenuFunction2 menuFunction)
		{
			string text = ((selectedEvent != null) ? selectedEvent.Name : "");
			foreach (FsmEvent item in FsmEvent.EventList.OrderBy((FsmEvent o) => o.Name).ToList())
			{
				if (item.IsSystemEvent && item != FsmEvent.Finished && (FsmEditorSettings.UseLegacyNetworking || !item.IsLegacyNetworkEvent))
				{
					menu.AddItem(new GUIContent(eventRoot + item.Path + item.Name), text == item.Name, menuFunction, item);
				}
			}
			return menu;
		}

		public static GenericMenu AddNewEvent(GenericMenu menu, Rect buttonRect)
		{
			menu.AddSeparator("");
			menu.AddItem(new GUIContent(Strings.Menu_NewEvent), on: false, DoNewEvent, buttonRect);
			return menu;
		}

		public static GenericMenu AddNewGlobalEvent(GenericMenu menu, Rect buttonRect)
		{
			menu.AddSeparator("");
			menu.AddItem(new GUIContent(Strings.Menu_NewGlobalEvent), on: false, DoNewGlobalEvent, buttonRect);
			return menu;
		}

		private static void DoNewEvent(object userdata)
		{
			DoNewEvent((Rect)userdata, "");
		}

		private static void DoNewGlobalEvent(object userdata)
		{
			DoNewGlobalEvent((Rect)userdata, "");
		}

		private static void DoNewEvent(Rect buttonRect, string eventName)
		{
			NewEventWindow newEventWindow = NewEventWindow.CreateDropdown(Strings.Title_NewEvent, ConvertToWindowPos(buttonRect), eventName);
			newEventWindow.EditCommited = (TextField.EditCommitedCallback)Delegate.Combine(newEventWindow.EditCommited, new TextField.EditCommitedCallback(DoNewEvent));
		}

		private static void DoNewGlobalEvent(Rect buttonRect, string eventName)
		{
			NewEventWindow newEventWindow = NewEventWindow.CreateDropdown(Strings.Command_New_Global_Event, ConvertToWindowPos(buttonRect), eventName);
			newEventWindow.EditCommited = (TextField.EditCommitedCallback)Delegate.Combine(newEventWindow.EditCommited, new TextField.EditCommitedCallback(DoNewGlobalEvent));
		}

		private static void DoNewEvent(TextField textField)
		{
			DoEventSelection(FsmEvent.GetFsmEvent(textField.Text));
		}

		private static void DoNewGlobalEvent(TextField textField)
		{
			FsmEvent fsmEvent = FsmEvent.GetFsmEvent(textField.Text);
			fsmEvent.IsGlobal = true;
			EditorCommands.MakeEventGlobal(fsmEvent.Name);
			DoEventSelection(fsmEvent);
		}

		private static void DoEventSelection(object userdata)
		{
			FsmEvent fsmEvent = userdata as FsmEvent;
			if (contextMenuObject is Array array)
			{
				if (contextType == typeof(FsmEventMapping))
				{
					if (array.GetValue(contextMenuIndex) is FsmEventMapping fsmEventMapping)
					{
						array.SetValue(new FsmEventMapping(fsmEventMapping.fromEvent, fsmEvent), contextMenuIndex);
					}
				}
				else
				{
					array.SetValue(fsmEvent, contextMenuIndex);
				}
			}
			else
			{
				contextMenuField.SetValue(contextMenuObject, fsmEvent);
			}
			FsmEditor.SelectedFsm.AddEvent(fsmEvent);
			FsmEditor.SaveActions();
			FsmEditor.SetFsmDirty();
		}

		private static Fsm GetTargetFSM(FsmGameObject go, FsmString fsmName)
		{
			if (go.UseVariable || fsmName.UseVariable)
			{
				return null;
			}
			if (string.IsNullOrEmpty(fsmName.Value))
			{
				foreach (Fsm fsm in FsmEditor.FsmList)
				{
					if (fsm.GameObject == go.Value)
					{
						return fsm;
					}
				}
			}
			else
			{
				foreach (Fsm fsm2 in FsmEditor.FsmList)
				{
					if (fsm2.GameObject == go.Value && fsmName.Value == fsm2.Name)
					{
						return fsm2;
					}
				}
			}
			return null;
		}

		private static void SaveEditingContext()
		{
			contextVariable = editingVariable;
			contextMenuObject = editingObject;
			contextMenuField = editingField;
			contextMenuIndex = editingIndex;
			contextMenuFieldName = editingFieldName;
			contextVariableType = editingVariableType;
			contextFsmArray = editingFsmArray;
			contextType = editingType;
			contextTypeConstraint = editingTypeConstraint;
			if (contextFsmArray != null)
			{
				contextType = contextFsmArray.ObjectType;
			}
			if (editingVariable is FsmEnum fsmEnum)
			{
				contextType = fsmEnum.EnumType;
			}
		}

		[Localizable(false)]
		public static void DebugEditingContext()
		{
			Debug.Log("EditingContext");
			Debug.Log("editingObject: " + editingObject.GetType().FullName);
			Debug.Log("fieldInfo: " + editingField.Name);
			Debug.Log("fieldName: " + editingFieldName);
			Debug.Log("variableType: " + editingVariableType);
			Debug.Log("type: " + contextType);
			Debug.Log("typeConstraint: " + editingTypeConstraint);
		}
	}
}
