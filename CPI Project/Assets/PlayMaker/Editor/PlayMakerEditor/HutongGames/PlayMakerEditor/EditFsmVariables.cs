using System;
using System.Collections.Generic;
using HutongGames.PlayMaker;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public static class EditFsmVariables
	{
		public static void AddVariable(this FsmVariables variables, VariableType type, string name, Type objectType = null, VariableType typeConstraint = VariableType.Float)
		{
			switch (type)
			{
			case VariableType.Object:
				if (objectType == null)
				{
					objectType = typeof(UnityEngine.Object);
				}
				variables.ObjectVariables = ArrayUtility.Add(variables.ObjectVariables, new FsmObject(name)
				{
					ObjectType = objectType
				});
				break;
			case VariableType.Material:
				variables.MaterialVariables = ArrayUtility.Add(variables.MaterialVariables, new FsmMaterial(name));
				break;
			case VariableType.Texture:
				variables.TextureVariables = ArrayUtility.Add(variables.TextureVariables, new FsmTexture(name));
				break;
			case VariableType.Float:
				variables.FloatVariables = ArrayUtility.Add(variables.FloatVariables, new FsmFloat(name));
				break;
			case VariableType.Int:
				variables.IntVariables = ArrayUtility.Add(variables.IntVariables, new FsmInt(name));
				break;
			case VariableType.Bool:
				variables.BoolVariables = ArrayUtility.Add(variables.BoolVariables, new FsmBool(name));
				break;
			case VariableType.String:
				variables.StringVariables = ArrayUtility.Add(variables.StringVariables, new FsmString(name));
				break;
			case VariableType.GameObject:
				variables.GameObjectVariables = ArrayUtility.Add(variables.GameObjectVariables, new FsmGameObject(name));
				break;
			case VariableType.Vector2:
				variables.Vector2Variables = ArrayUtility.Add(variables.Vector2Variables, new FsmVector2(name));
				break;
			case VariableType.Vector3:
				variables.Vector3Variables = ArrayUtility.Add(variables.Vector3Variables, new FsmVector3(name));
				break;
			case VariableType.Rect:
				variables.RectVariables = ArrayUtility.Add(variables.RectVariables, new FsmRect(name));
				break;
			case VariableType.Quaternion:
				variables.QuaternionVariables = ArrayUtility.Add(variables.QuaternionVariables, new FsmQuaternion(name));
				break;
			case VariableType.Color:
				variables.ColorVariables = ArrayUtility.Add(variables.ColorVariables, new FsmColor(name));
				break;
			case VariableType.Enum:
				if (objectType == null)
				{
					objectType = typeof(None);
				}
				variables.EnumVariables = ArrayUtility.Add(variables.EnumVariables, new FsmEnum(name)
				{
					EnumType = objectType
				});
				break;
			case VariableType.Array:
				variables.ArrayVariables = ArrayUtility.Add(variables.ArrayVariables, new FsmArray(name)
				{
					ElementType = typeConstraint,
					ObjectType = objectType
				});
				break;
			}
			variables.Reinitialize();
			variables.SetNewVariableCategory(name, "");
			if (variables == FsmVariables.GlobalVariables)
			{
				FsmEditor.SaveGlobals();
			}
		}

		public static void AddVariable(this FsmVariables variables, NamedVariable variable)
		{
			switch (variable.VariableType)
			{
			case VariableType.Object:
				variables.ObjectVariables = ArrayUtility.Add(variables.ObjectVariables, (FsmObject)variable);
				break;
			case VariableType.Material:
				variables.MaterialVariables = ArrayUtility.Add(variables.MaterialVariables, (FsmMaterial)variable);
				break;
			case VariableType.Texture:
				variables.TextureVariables = ArrayUtility.Add(variables.TextureVariables, (FsmTexture)variable);
				break;
			case VariableType.Float:
				variables.FloatVariables = ArrayUtility.Add(variables.FloatVariables, (FsmFloat)variable);
				break;
			case VariableType.Int:
				variables.IntVariables = ArrayUtility.Add(variables.IntVariables, (FsmInt)variable);
				break;
			case VariableType.Bool:
				variables.BoolVariables = ArrayUtility.Add(variables.BoolVariables, (FsmBool)variable);
				break;
			case VariableType.String:
				variables.StringVariables = ArrayUtility.Add(variables.StringVariables, (FsmString)variable);
				break;
			case VariableType.GameObject:
				variables.GameObjectVariables = ArrayUtility.Add(variables.GameObjectVariables, (FsmGameObject)variable);
				break;
			case VariableType.Vector2:
				variables.Vector2Variables = ArrayUtility.Add(variables.Vector2Variables, (FsmVector2)variable);
				break;
			case VariableType.Vector3:
				variables.Vector3Variables = ArrayUtility.Add(variables.Vector3Variables, (FsmVector3)variable);
				break;
			case VariableType.Rect:
				variables.RectVariables = ArrayUtility.Add(variables.RectVariables, (FsmRect)variable);
				break;
			case VariableType.Quaternion:
				variables.QuaternionVariables = ArrayUtility.Add(variables.QuaternionVariables, (FsmQuaternion)variable);
				break;
			case VariableType.Color:
				variables.ColorVariables = ArrayUtility.Add(variables.ColorVariables, (FsmColor)variable);
				break;
			case VariableType.Enum:
				variables.EnumVariables = ArrayUtility.Add(variables.EnumVariables, (FsmEnum)variable);
				break;
			case VariableType.Array:
				variables.ArrayVariables = ArrayUtility.Add(variables.ArrayVariables, (FsmArray)variable);
				break;
			}
			variables.Reinitialize();
			variables.SetNewVariableCategory(variable.Name, "");
			if (variables == FsmVariables.GlobalVariables)
			{
				FsmEditor.SaveGlobals();
			}
		}

		public static void RenameVariable(this FsmVariables variables, string variableName, string newName)
		{
			NamedVariable namedVariable = variables.FindVariable(variableName);
			if (namedVariable == null)
			{
				Debug.LogError("Could not find variable: " + variableName);
			}
			else
			{
				variables.RenameVariable(namedVariable, newName);
			}
		}

		public static void RenameVariable(this FsmVariables variables, NamedVariable variable, string newName)
		{
			if (variable != null && !(variable.Name == newName))
			{
				Dictionary<NamedVariable, string> categoryMap = variables.GetCategoryMap();
				variable.SetName(newName);
				switch (variable.VariableType)
				{
				case VariableType.Object:
					variables.ObjectVariables = ArrayUtility.Sort(variables.ObjectVariables);
					break;
				case VariableType.Material:
					variables.MaterialVariables = ArrayUtility.Sort(variables.MaterialVariables);
					break;
				case VariableType.Texture:
					variables.TextureVariables = ArrayUtility.Sort(variables.TextureVariables);
					break;
				case VariableType.Float:
					variables.FloatVariables = ArrayUtility.Sort(variables.FloatVariables);
					break;
				case VariableType.Int:
					variables.IntVariables = ArrayUtility.Sort(variables.IntVariables);
					break;
				case VariableType.Bool:
					variables.BoolVariables = ArrayUtility.Sort(variables.BoolVariables);
					break;
				case VariableType.String:
					variables.StringVariables = ArrayUtility.Sort(variables.StringVariables);
					break;
				case VariableType.GameObject:
					variables.GameObjectVariables = ArrayUtility.Sort(variables.GameObjectVariables);
					break;
				case VariableType.Vector2:
					variables.Vector2Variables = ArrayUtility.Sort(variables.Vector2Variables);
					break;
				case VariableType.Vector3:
					variables.Vector3Variables = ArrayUtility.Sort(variables.Vector3Variables);
					break;
				case VariableType.Rect:
					variables.RectVariables = ArrayUtility.Sort(variables.RectVariables);
					break;
				case VariableType.Quaternion:
					variables.QuaternionVariables = ArrayUtility.Sort(variables.QuaternionVariables);
					break;
				case VariableType.Color:
					variables.ColorVariables = ArrayUtility.Sort(variables.ColorVariables);
					break;
				case VariableType.Enum:
					variables.EnumVariables = ArrayUtility.Sort(variables.EnumVariables);
					break;
				case VariableType.Array:
					variables.ArrayVariables = ArrayUtility.Sort(variables.ArrayVariables);
					break;
				}
				variables.Reinitialize();
				variables.RebuildCategoryIDs(categoryMap);
			}
		}

		public static int GetCategoryIndex(this FsmVariables variables, string category)
		{
			int num = Array.FindIndex(variables.Categories, (string x) => x == category);
			if (num != -1)
			{
				return num;
			}
			variables.Categories = ArrayUtility.Add(variables.Categories, category);
			return variables.Categories.Length - 1;
		}

		public static int GetVariableIndex(this FsmVariables variables, NamedVariable variable)
		{
			if (variables == null || variable == null)
			{
				return -1;
			}
			return UnityEditor.ArrayUtility.FindIndex(variables.GetAllNamedVariables(), (NamedVariable i) => i.Name == variable.Name);
		}

		public static int GetSourceArrayIndex(this FsmVariables variables, NamedVariable variable)
		{
			return variable.VariableType switch
			{
				VariableType.Float => Array.IndexOf(variables.FloatVariables, variable as FsmFloat), 
				VariableType.Int => Array.IndexOf(variables.IntVariables, variable as FsmInt), 
				VariableType.Bool => Array.IndexOf(variables.BoolVariables, variable as FsmBool), 
				VariableType.GameObject => Array.IndexOf(variables.GameObjectVariables, variable as FsmGameObject), 
				VariableType.String => Array.IndexOf(variables.StringVariables, variable as FsmString), 
				VariableType.Vector2 => Array.IndexOf(variables.Vector2Variables, variable as FsmVector2), 
				VariableType.Vector3 => Array.IndexOf(variables.Vector3Variables, variable as FsmVector3), 
				VariableType.Color => Array.IndexOf(variables.ColorVariables, variable as FsmColor), 
				VariableType.Rect => Array.IndexOf(variables.RectVariables, variable as FsmRect), 
				VariableType.Material => Array.IndexOf(variables.MaterialVariables, variable as FsmMaterial), 
				VariableType.Texture => Array.IndexOf(variables.TextureVariables, variable as FsmTexture), 
				VariableType.Quaternion => Array.IndexOf(variables.QuaternionVariables, variable as FsmQuaternion), 
				VariableType.Object => Array.IndexOf(variables.ObjectVariables, variable as FsmObject), 
				VariableType.Unknown => -1, 
				VariableType.Array => Array.IndexOf(variables.ArrayVariables, variable as FsmArray), 
				VariableType.Enum => Array.IndexOf(variables.EnumVariables, variable as FsmEnum), 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}

		public static string GetCategory(this FsmVariables variables, string variableName)
		{
			NamedVariable namedVariable = variables.FindVariable(variableName);
			if (namedVariable == null)
			{
				Debug.LogError("Variable not found: " + variableName);
				return "";
			}
			return variables.GetCategory(namedVariable);
		}

		public static string GetCategory(this FsmVariables variables, NamedVariable variable)
		{
			if (variables.Categories == null || variables.Categories.Length == 0)
			{
				return "";
			}
			int variableIndex = variables.GetVariableIndex(variable);
			if (variableIndex == -1)
			{
				return "";
			}
			if (variableIndex > variables.CategoryIDs.Length - 1)
			{
				return "";
			}
			int num = variables.CategoryIDs[variableIndex];
			return variables.Categories[num];
		}

		public static int GetCategoryID(this FsmVariables variables, NamedVariable variable)
		{
			int variableIndex = variables.GetVariableIndex(variable);
			if (variableIndex == -1)
			{
				return 0;
			}
			if (variableIndex > variables.CategoryIDs.Length - 1)
			{
				return 0;
			}
			return variables.CategoryIDs[variableIndex];
		}

		public static void SetNewVariableCategory(this FsmVariables variables, string variableName, string category)
		{
			if (!string.IsNullOrEmpty(variableName))
			{
				int variableIndex = variables.GetVariableIndex(variableName);
				if (variableIndex == -1)
				{
					Debug.LogError("Variable not found: " + variableName);
				}
				else
				{
					variables.CategoryIDs = ArrayUtility.Insert(variables.CategoryIDs, variableIndex, 0);
				}
			}
		}

		public static void SetVariableCategory(this FsmVariables variables, string variableName, string category)
		{
			NamedVariable namedVariable = variables.FindVariable(variableName);
			if (namedVariable == null)
			{
				Debug.LogError("Variable not found: " + variableName);
			}
			else
			{
				variables.SetVariableCategory(namedVariable, category);
			}
		}

		public static void SetVariableCategory(this FsmVariables variables, NamedVariable variable, string category)
		{
			if (variable != null)
			{
				int variableIndex = variables.GetVariableIndex(variable);
				if (variableIndex == -1)
				{
					Debug.LogError("Variable not found: " + variable.Name);
					return;
				}
				int categoryIndex = variables.GetCategoryIndex(category);
				variables.CategoryIDs[variableIndex] = categoryIndex;
			}
		}

		public static void DeleteVariable(this FsmVariables variables, NamedVariable variable, bool clearOnly = false)
		{
			switch (variable.VariableType)
			{
			case VariableType.Object:
				variables.ObjectVariables = RemoveVariable(variables.ObjectVariables, variables.FindFsmObject(variable.Name), clearOnly);
				break;
			case VariableType.Material:
				variables.MaterialVariables = RemoveVariable(variables.MaterialVariables, variables.FindFsmMaterial(variable.Name), clearOnly);
				break;
			case VariableType.Texture:
				variables.TextureVariables = RemoveVariable(variables.TextureVariables, variables.FindFsmTexture(variable.Name), clearOnly);
				break;
			case VariableType.Float:
				variables.FloatVariables = RemoveVariable(variables.FloatVariables, variables.FindFsmFloat(variable.Name), clearOnly);
				break;
			case VariableType.Int:
				variables.IntVariables = RemoveVariable(variables.IntVariables, variables.FindFsmInt(variable.Name), clearOnly);
				break;
			case VariableType.Bool:
				variables.BoolVariables = RemoveVariable(variables.BoolVariables, variables.FindFsmBool(variable.Name), clearOnly);
				break;
			case VariableType.String:
				variables.StringVariables = RemoveVariable(variables.StringVariables, variables.FindFsmString(variable.Name), clearOnly);
				break;
			case VariableType.GameObject:
				variables.GameObjectVariables = RemoveVariable(variables.GameObjectVariables, variables.FindFsmGameObject(variable.Name), clearOnly);
				break;
			case VariableType.Vector2:
				variables.Vector2Variables = RemoveVariable(variables.Vector2Variables, variables.FindFsmVector2(variable.Name), clearOnly);
				break;
			case VariableType.Vector3:
				variables.Vector3Variables = RemoveVariable(variables.Vector3Variables, variables.FindFsmVector3(variable.Name), clearOnly);
				break;
			case VariableType.Rect:
				variables.RectVariables = RemoveVariable(variables.RectVariables, variables.FindFsmRect(variable.Name), clearOnly);
				break;
			case VariableType.Quaternion:
				variables.QuaternionVariables = RemoveVariable(variables.QuaternionVariables, variables.FindFsmQuaternion(variable.Name), clearOnly);
				break;
			case VariableType.Color:
				variables.ColorVariables = RemoveVariable(variables.ColorVariables, variables.FindFsmColor(variable.Name), clearOnly);
				break;
			case VariableType.Enum:
				variables.EnumVariables = RemoveVariable(variables.EnumVariables, variables.FindFsmEnum(variable.Name), clearOnly);
				break;
			case VariableType.Array:
				variables.ArrayVariables = RemoveVariable(variables.ArrayVariables, variables.FindFsmArray(variable.Name), clearOnly);
				break;
			}
			variables.Reinitialize();
		}

		private static T[] RemoveVariable<T>(T[] array, T element, bool clearOnly) where T : NamedVariable
		{
			if (!clearOnly)
			{
				return ArrayUtility.Remove(array, element);
			}
			element.SetName("");
			element.Clear();
			return array;
		}

		private static T[] DeleteEmptyVariables<T>(T[] variables) where T : NamedVariable
		{
			List<T> list = new List<T>(variables);
			list.RemoveAll((T x) => string.IsNullOrEmpty(x.Name));
			return list.ToArray();
		}

		public static bool DeleteEmptyVariables(this FsmVariables variables)
		{
			if (variables.GetEmptyVariables().Count == 0)
			{
				return false;
			}
			variables.FloatVariables = DeleteEmptyVariables(variables.FloatVariables);
			variables.IntVariables = DeleteEmptyVariables(variables.IntVariables);
			variables.BoolVariables = DeleteEmptyVariables(variables.BoolVariables);
			variables.StringVariables = DeleteEmptyVariables(variables.StringVariables);
			variables.Vector2Variables = DeleteEmptyVariables(variables.Vector2Variables);
			variables.Vector3Variables = DeleteEmptyVariables(variables.Vector3Variables);
			variables.RectVariables = DeleteEmptyVariables(variables.RectVariables);
			variables.QuaternionVariables = DeleteEmptyVariables(variables.QuaternionVariables);
			variables.GameObjectVariables = DeleteEmptyVariables(variables.GameObjectVariables);
			variables.ObjectVariables = DeleteEmptyVariables(variables.ObjectVariables);
			variables.MaterialVariables = DeleteEmptyVariables(variables.MaterialVariables);
			variables.TextureVariables = DeleteEmptyVariables(variables.TextureVariables);
			variables.ColorVariables = DeleteEmptyVariables(variables.ColorVariables);
			variables.ArrayVariables = DeleteEmptyVariables(variables.ArrayVariables);
			variables.EnumVariables = DeleteEmptyVariables(variables.EnumVariables);
			variables.Reinitialize();
			return true;
		}

		public static void CleanEmptyVariables(this FsmVariables variables)
		{
			foreach (NamedVariable emptyVariable in variables.GetEmptyVariables())
			{
				emptyVariable.Clear();
			}
		}

		public static List<string> FindOverlappingVariables(this FsmVariables source, FsmVariables target)
		{
			List<string> list = new List<string>();
			List<NamedVariable> list2 = new List<NamedVariable>(source.GetAllNamedVariables());
			List<NamedVariable> list3 = new List<NamedVariable>(target.GetAllNamedVariables());
			foreach (NamedVariable sourceVariable in list2)
			{
				if (list3.Find((NamedVariable x) => x.Name == sourceVariable.Name) != null)
				{
					list.Add(sourceVariable.Name);
				}
			}
			return list;
		}

		public static void RebuildCategoryIDs(this FsmVariables variables, Dictionary<string, string> categoryMap)
		{
			NamedVariable[] allNamedVariables = variables.GetAllNamedVariables();
			variables.CategoryIDs = new int[allNamedVariables.Length];
			for (int i = 0; i < allNamedVariables.Length; i++)
			{
				NamedVariable namedVariable = allNamedVariables[i];
				if (categoryMap.TryGetValue(namedVariable.Name, out var value))
				{
					variables.CategoryIDs[i] = variables.GetCategoryIndex(value);
				}
				else
				{
					variables.CategoryIDs[i] = 0;
				}
			}
		}

		private static Dictionary<NamedVariable, string> GetCategoryMap(this FsmVariables variables)
		{
			Dictionary<NamedVariable, string> dictionary = new Dictionary<NamedVariable, string>();
			NamedVariable[] allNamedVariables = variables.GetAllNamedVariables();
			foreach (NamedVariable namedVariable in allNamedVariables)
			{
				dictionary.Add(namedVariable, variables.GetCategory(namedVariable));
			}
			return dictionary;
		}

		private static void RebuildCategoryIDs(this FsmVariables variables, Dictionary<NamedVariable, string> categoryMap)
		{
			NamedVariable[] allNamedVariables = variables.GetAllNamedVariables();
			variables.CategoryIDs = new int[allNamedVariables.Length];
			for (int i = 0; i < allNamedVariables.Length; i++)
			{
				NamedVariable key = allNamedVariables[i];
				if (categoryMap.TryGetValue(key, out var value))
				{
					variables.CategoryIDs[i] = variables.GetCategoryIndex(value);
				}
				else
				{
					variables.CategoryIDs[i] = 0;
				}
			}
		}

		public static void StripEditorOnlyData(this FsmVariables variables)
		{
			NamedVariable[] allNamedVariables = variables.GetAllNamedVariables();
			for (int i = 0; i < allNamedVariables.Length; i++)
			{
				allNamedVariables[i].Tooltip = "";
			}
		}
	}
}
