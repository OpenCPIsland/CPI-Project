using System;
using System.Collections.Generic;
using System.Reflection;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class FsmBuilder
	{

		public Fsm targetFsm { get; private set; }

		public FsmBuilder()
		{
		}

		public FsmBuilder(Fsm target)
		{
			SetTarget(target);
		}

		public void SetTarget(Fsm target)
		{
			targetFsm = target;
		}

		public static void RemoveGlobalVariableUsage(NamedVariable variable)
		{
			FsmSearch.UpdateAll();
			RemoveVariableUsage(FsmSearch.GetGlobalVariablesUsageList(variable), variable);
		}

		public static void RemoveVariableUsage(Fsm fsm, NamedVariable variable)
		{
			RemoveVariableUsage(FsmSearch.GetVariableUsageList(fsm, variable), variable);
		}

		public static void RemoveVariableUsage(NamedVariable variable)
		{
			RemoveVariableUsage(FsmSearch.GetVariableUsageList(FsmEditor.SelectedFsm, variable), variable);
		}

		public static void RemoveVariableUsage(List<FsmInfo> fsmInfoList, NamedVariable variable)
		{
			foreach (FsmInfo fsmInfo in fsmInfoList)
			{
				RemoveVariableUsageInField(fsmInfo.fieldInObject, fsmInfo.field, variable);
			}
			foreach (Fsm fsm in FsmInfo.GetFsmList(fsmInfoList))
			{
				FsmEditor.SaveActions(fsm);
			}
		}

		public static void RemoveVariableUsageInObject(object obj, NamedVariable variable)
		{
			if (obj == null)
			{
				return;
			}
			foreach (FieldInfo serializedField in TypeHelpers.GetSerializedFields(obj.GetType()))
			{
				RemoveVariableUsageInField(obj, serializedField, variable);
			}
		}

		public static void RemoveVariableUsageInField(object obj, FieldInfo field, NamedVariable variable)
		{
			object value = field.GetValue(obj);
			if (value == null)
			{
				return;
			}
			Type fieldType = field.FieldType;
			if (fieldType.IsSubclassOf(typeof(NamedVariable)))
			{
				NamedVariable namedVariable = (NamedVariable)value;
				if (namedVariable.UseVariable && namedVariable.Name == variable.Name)
				{
					NamedVariable namedVariable2 = (NamedVariable)Activator.CreateInstance(fieldType);
					namedVariable2.UseVariable = true;
					field.SetValue(obj, namedVariable2);
				}
			}
			else if (fieldType == typeof(FsmVar))
			{
				FsmVar fsmVar = (FsmVar)value;
				if (fsmVar.variableName == variable.Name)
				{
					fsmVar.NamedVar = fsmVar.NamedVar.GetNewVariableOfSameType();
				}
			}
			else if (fieldType.IsArray)
			{
				Array array = (Array)value;
				Type elementType = fieldType.GetElementType();
				for (int i = 0; i < array.Length; i++)
				{
					RemoveVariableUsageInArray(array, elementType, i, variable);
				}
			}
			else if (fieldType.IsClass)
			{
				RemoveVariableUsageInObject(value, variable);
			}
		}

		public static void RemoveVariableUsageInArray(Array array, Type type, int elementIndex, NamedVariable variable)
		{
			object value = array.GetValue(elementIndex);
			if (value == null)
			{
				return;
			}
			if (type.IsSubclassOf(typeof(NamedVariable)))
			{
				NamedVariable namedVariable = (NamedVariable)value;
				if (namedVariable.UseVariable && namedVariable == variable)
				{
					array.SetValue(null, elementIndex);
				}
			}
			else if (type == typeof(FsmVar))
			{
				if (((FsmVar)value).variableName == variable.Name)
				{
					array.SetValue(null, elementIndex);
				}
			}
			else if (type.IsClass)
			{
				RemoveVariableUsageInObject(value, variable);
			}
		}

		public static void RenameVariableInObject(object obj, NamedVariable variable, string newName, int currentDepth)
		{
			if (obj == null || currentDepth >= 7)
			{
				return;
			}
			foreach (FieldInfo serializedField in TypeHelpers.GetSerializedFields(obj.GetType()))
			{
				RenameVariableInField(obj, serializedField, variable, newName, currentDepth + 1);
			}
		}

		public static void RenameVariableInField(object obj, FieldInfo field, NamedVariable variable, string newName, int currentDepth)
		{
			object value = field.GetValue(obj);
			if (value == null)
			{
				return;
			}
			Type fieldType = field.FieldType;
			if (fieldType.IsSubclassOf(typeof(NamedVariable)))
			{
				NamedVariable namedVariable = (NamedVariable)value;
				if (namedVariable != variable && namedVariable.Name == variable.Name)
				{
					namedVariable.SetName(newName);
				}
			}
			else if (fieldType == typeof(FsmVar))
			{
				FsmVar fsmVar = (FsmVar)value;
				if (fsmVar.NamedVar.Name == variable.Name)
				{
					fsmVar.NamedVar = variable;
					fsmVar.variableName = newName;
				}
			}
			else if (fieldType.IsArray)
			{
				Array array = (Array)value;
				Type elementType = fieldType.GetElementType();
				for (int i = 0; i < array.Length; i++)
				{
					RenameVariableInArray(array, elementType, i, variable, newName, currentDepth);
				}
			}
			else if (fieldType.IsClass)
			{
				RenameVariableInObject(value, variable, newName, currentDepth);
			}
		}

		public static void RenameVariableInArray(Array array, Type type, int elementIndex, NamedVariable variable, string newName, int currentDepth)
		{
			object value = array.GetValue(elementIndex);
			if (value == null)
			{
				return;
			}
			if (type.IsSubclassOf(typeof(NamedVariable)))
			{
				NamedVariable namedVariable = (NamedVariable)value;
				if (namedVariable.Name == variable.Name)
				{
					namedVariable.SetName(newName);
					array.SetValue(namedVariable, elementIndex);
				}
			}
			else if (type == typeof(FsmVar))
			{
				FsmVar fsmVar = (FsmVar)value;
				if (fsmVar.variableName == variable.Name)
				{
					fsmVar.NamedVar = variable;
				}
			}
			else if (type.IsClass)
			{
				RenameVariableInObject(value, variable, newName, currentDepth);
			}
		}

		public static void AddFsmToSelected()
		{
			AddFsmToSelected(null);
		}

		public static void AddFsmToSelected(FsmTemplate useTemplate)
		{
			GameObject[] gameObjects = Selection.gameObjects;
			if (gameObjects.Length == 0)
			{
				return;
			}
			if (gameObjects.Length > 1)
			{
				if (Dialogs.AreYouSure(Strings.Dialog_Add_FSM, Strings.Dialog_Add_FSM_to_multiple_objects_))
				{
					GameObject[] array = gameObjects;
					for (int i = 0; i < array.Length; i++)
					{
						AddFsmToGameObject(array[i], undo: true, useTemplate);
					}
				}
			}
			else
			{
				PlayMakerFSM playMakerFSM = AddFsmToGameObject(Selection.activeGameObject, undo: true, useTemplate);
				if (playMakerFSM != null && FsmEditor.IsOpen)
				{
					FsmEditor.SelectFsm(playMakerFSM.Fsm);
					FsmEditor.SelectState(playMakerFSM.Fsm.States[0], frameState: false);
				}
			}
		}

		public static PlayMakerFSM AddFsmToGameObject(GameObject go, bool undo, FsmTemplate useTemplate = null)
		{
			if (go != null)
			{
				string uniqueFsmName = Labels.GetUniqueFsmName(go);
				PlayMakerFSM playMakerFSM = DoAddFsmComponent(go, undo);
				playMakerFSM.Fsm.Name = uniqueFsmName;
				if (useTemplate != null)
				{
					playMakerFSM.UseTemplate(useTemplate);
				}
				return playMakerFSM;
			}
			return null;
		}

		private static PlayMakerFSM DoAddFsmComponent(GameObject go, bool undo)
		{
			PlayMakerFSM playMakerFSM = (undo ? Undo.AddComponent<PlayMakerFSM>(go) : go.AddComponent<PlayMakerFSM>());
			FsmEditor.AddToFsmList(playMakerFSM);
			return playMakerFSM;
		}

		public static string MergeVariables(UnityEngine.Object source, UnityEngine.Object targetOwner)
		{
			string text = "";
			List<FsmVariable> fsmVariableList = FsmVariable.GetFsmVariableList(source);
			List<FsmVariable> fsmVariableList2 = FsmVariable.GetFsmVariableList(targetOwner);
			FsmVariables variables = FsmVariable.GetVariables(targetOwner);
			foreach (FsmVariable item in fsmVariableList)
			{
				if (FsmVariable.VariableNameUsed(fsmVariableList2, item.Name))
				{
					if (FsmVariable.GetVariableType(fsmVariableList2, item.Name) != item.Type)
					{
						Debug.Log(string.Format(Strings.Error_Variable_name_already_exists_and_is_of_different_type, item.Name));
						text = text + string.Format(Strings.Error_Variable_name_already_exists_and_is_of_different_type, item.Name) + Environment.NewLine;
					}
					continue;
				}
				switch (item.Type)
				{
				case VariableType.Float:
					variables.FloatVariables = ArrayUtility.Add(variables.FloatVariables, new FsmFloat((FsmFloat)item.NamedVar));
					break;
				case VariableType.Int:
					variables.IntVariables = ArrayUtility.Add(variables.IntVariables, new FsmInt((FsmInt)item.NamedVar));
					break;
				case VariableType.Bool:
					variables.BoolVariables = ArrayUtility.Add(variables.BoolVariables, new FsmBool((FsmBool)item.NamedVar));
					break;
				case VariableType.GameObject:
					variables.GameObjectVariables = ArrayUtility.Add(variables.GameObjectVariables, new FsmGameObject((FsmGameObject)item.NamedVar));
					break;
				case VariableType.String:
					variables.StringVariables = ArrayUtility.Add(variables.StringVariables, new FsmString((FsmString)item.NamedVar));
					break;
				case VariableType.Vector2:
					variables.Vector2Variables = ArrayUtility.Add(variables.Vector2Variables, new FsmVector2((FsmVector2)item.NamedVar));
					break;
				case VariableType.Vector3:
					variables.Vector3Variables = ArrayUtility.Add(variables.Vector3Variables, new FsmVector3((FsmVector3)item.NamedVar));
					break;
				case VariableType.Color:
					variables.ColorVariables = ArrayUtility.Add(variables.ColorVariables, new FsmColor((FsmColor)item.NamedVar));
					break;
				case VariableType.Rect:
					variables.RectVariables = ArrayUtility.Add(variables.RectVariables, new FsmRect((FsmRect)item.NamedVar));
					break;
				case VariableType.Material:
					variables.MaterialVariables = ArrayUtility.Add(variables.MaterialVariables, new FsmMaterial((FsmMaterial)item.NamedVar));
					break;
				case VariableType.Texture:
					variables.TextureVariables = ArrayUtility.Add(variables.TextureVariables, new FsmTexture((FsmTexture)item.NamedVar));
					break;
				case VariableType.Quaternion:
					variables.QuaternionVariables = ArrayUtility.Add(variables.QuaternionVariables, new FsmQuaternion((FsmQuaternion)item.NamedVar));
					break;
				case VariableType.Object:
					variables.ObjectVariables = ArrayUtility.Add(variables.ObjectVariables, new FsmObject((FsmObject)item.NamedVar));
					break;
				case VariableType.Array:
					variables.ArrayVariables = ArrayUtility.Add(variables.ArrayVariables, new FsmArray((FsmArray)item.NamedVar));
					break;
				case VariableType.Enum:
					variables.EnumVariables = ArrayUtility.Add(variables.EnumVariables, new FsmEnum((FsmEnum)item.NamedVar));
					break;
				default:
					Debug.Log(Strings.Error_Unknown_variable_type);
					break;
				}
			}
			return text;
		}

		public static string MergeGlobals(PlayMakerGlobals source, PlayMakerGlobals target)
		{
			string result = MergeVariables(source, target);
			foreach (string @event in source.Events)
			{
				if (!target.Events.Contains(@event))
				{
					target.AddEvent(@event);
				}
			}
			return result;
		}

		public static bool VariableInSourceExistsInTarget(UnityEngine.Object source, Fsm target)
		{
			List<FsmVariable> fsmVariableList = FsmVariable.GetFsmVariableList(source);
			List<FsmVariable> fsmVariableList2 = FsmVariable.GetFsmVariableList(target.OwnerObject);
			foreach (FsmVariable item in fsmVariableList)
			{
				if (FsmVariable.VariableNameUsed(fsmVariableList2, item.Name))
				{
					return true;
				}
			}
			return false;
		}
	}
}
