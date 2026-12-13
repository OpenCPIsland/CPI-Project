using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	[Localizable(false)]
	public class VariableTypeMenu
	{
		public struct MenuItemSelectionData
		{
			public VariableType variableType;

			public Type objectType;
		}

		private struct MenuItem
		{
			public readonly GUIContent content;

			public readonly MenuItemSelectionData data;

			public MenuItem(string content, VariableType variableType, Type objectType = null)
			{
				this.content = new GUIContent(content);
				data = new MenuItemSelectionData
				{
					variableType = variableType,
					objectType = objectType
				};
			}
		}

		private static string currentDefinitionPath;

		private static readonly List<VariableTypeDefinition> DefaultVariableTypesDefinition = new List<VariableTypeDefinition>
		{
			new VariableTypeDefinition("Float"),
			new VariableTypeDefinition("Int"),
			new VariableTypeDefinition("Bool"),
			new VariableTypeDefinition("GameObject"),
			new VariableTypeDefinition("String"),
			new VariableTypeDefinition("Vector2"),
			new VariableTypeDefinition("Vector3"),
			new VariableTypeDefinition("Color"),
			new VariableTypeDefinition("Rect"),
			new VariableTypeDefinition("Material"),
			new VariableTypeDefinition("Texture"),
			new VariableTypeDefinition("Sprite", "UnityEngine.Sprite"),
			new VariableTypeDefinition("AudioClip", "UnityEngine.AudioClip"),
			new VariableTypeDefinition("Quaternion"),
			new VariableTypeDefinition("Object"),
			new VariableTypeDefinition("Array"),
			new VariableTypeDefinition("Enum")
		};

		private readonly List<MenuItem> menuItems = new List<MenuItem>();

		private static readonly Dictionary<Type, string> typeAliases = new Dictionary<Type, string>();

		public VariableTypeMenu()
		{
			LoadMenuTemplate();
		}

		public static GUIContent GetTypeLabel(FsmVariable fsmVariable)
		{
			GUIContent gUIContent = new GUIContent();
			string value = "";
			if (fsmVariable.Type == VariableType.Object)
			{
				value = "Object";
				if (fsmVariable.ObjectType != null && !typeAliases.TryGetValue(fsmVariable.ObjectType, out value))
				{
					value = fsmVariable.ObjectType.ToString();
				}
				gUIContent.text = Labels.StripNamespace(value);
				gUIContent.tooltip = "Object: " + value;
			}
			else if (fsmVariable.Type == VariableType.Enum)
			{
				value = "Enum";
				if (fsmVariable.ObjectType != null && !typeAliases.TryGetValue(fsmVariable.ObjectType, out value))
				{
					value = fsmVariable.ObjectType.ToString();
				}
				gUIContent.text = Labels.StripNamespace(value);
				gUIContent.tooltip = "Enum: " + value;
			}
			else if (fsmVariable.Type == VariableType.Array)
			{
				if (string.IsNullOrEmpty(fsmVariable.Name))
				{
					gUIContent.text = "Array";
					return gUIContent;
				}
				if (fsmVariable.ElementType == VariableType.Object || fsmVariable.ElementType == VariableType.Enum)
				{
					FsmArray fsmArray = (FsmArray)fsmVariable.NamedVar;
					if (!typeAliases.TryGetValue(fsmArray.ObjectType, out value))
					{
						value = fsmArray.ObjectType.ToString();
					}
				}
				else
				{
					value = fsmVariable.ElementType.ToString();
				}
				gUIContent.text = "Array: " + Labels.StripNamespace(value);
				gUIContent.tooltip = "Array: " + value;
			}
			else
			{
				gUIContent.text = fsmVariable.Type.ToString();
			}
			return gUIContent;
		}

		public GUIContent GetArrayElementLabel(FsmArray fsmArray)
		{
			GUIContent gUIContent = new GUIContent();
			if (fsmArray.ElementType == VariableType.Object || fsmArray.ElementType == VariableType.Enum)
			{
				string text = ((!(fsmArray.ObjectType != null)) ? fsmArray.ElementType.ToString() : fsmArray.ObjectType.ToString());
				gUIContent.text = Labels.StripNamespace(text);
				gUIContent.tooltip = text;
			}
			else
			{
				gUIContent.text = fsmArray.ElementType.ToString();
			}
			return gUIContent;
		}

		public GenericMenu GetTypeMenu(FsmVariable fsmVariable, GenericMenu.MenuFunction2 func)
		{
			LoadMenuTemplate();
			GenericMenu genericMenu = new GenericMenu();
			foreach (MenuItem menuItem in menuItems)
			{
				bool flag = fsmVariable != null && fsmVariable.Type == menuItem.data.variableType && fsmVariable.ObjectType == menuItem.data.objectType;
				genericMenu.AddItem(menuItem.content, flag, func, menuItem.data);
			}
			return genericMenu;
		}

		public void Show(FsmVariable fsmVariable, GenericMenu.MenuFunction2 func)
		{
			GetTypeMenu(fsmVariable, func).ShowAsContext();
		}

		public void DropDown(Rect rect, FsmVariable fsmVariable, GenericMenu.MenuFunction2 func)
		{
			GetTypeMenu(fsmVariable, func).DropDown(rect);
		}

		public void ShowArrayTypeMenu(FsmVariable fsmVariable, GenericMenu.MenuFunction2 func)
		{
			LoadMenuTemplate();
			GenericMenu genericMenu = new GenericMenu();
			foreach (MenuItem menuItem in menuItems)
			{
				if (menuItem.data.variableType != VariableType.Array)
				{
					genericMenu.AddItem(menuItem.content, on: false, func, menuItem.data);
				}
			}
			genericMenu.ShowAsContext();
		}

		public static void ShowEnumTypesMenu(FsmVariable fsmVariable, GenericMenu.MenuFunction2 func)
		{
			ShowTypesMenu(VariableType.Enum, TypeHelpers.EnumTypeList, fsmVariable, func);
		}

		public static void ShowObjectTypesMenu(FsmVariable fsmVariable, GenericMenu.MenuFunction2 func)
		{
			ShowTypesMenu(VariableType.Object, TypeHelpers.ObjectTypeList, fsmVariable, func);
		}

		public static void ShowTypesMenu(VariableType variableType, List<Type> types, FsmVariable fsmVariable, GenericMenu.MenuFunction2 func)
		{
			GenericMenu genericMenu = new GenericMenu();
			foreach (Type type in types)
			{
				string fullName = type.FullName;
				if (!string.IsNullOrEmpty(fullName))
				{
					string text = fullName.Replace('.', '/');
					MenuItemSelectionData menuItemSelectionData = new MenuItemSelectionData
					{
						variableType = variableType,
						objectType = type
					};
					genericMenu.AddItem(new GUIContent(text), fullName == fsmVariable.TypeName, func, menuItemSelectionData);
				}
			}
			genericMenu.ShowAsContext();
		}

		public void SelectVariableType(FsmVariable fsmVariable)
		{
			Show(fsmVariable, (object userdata) =>
			{
				MenuItemSelectionData menuItemSelectionData = (MenuItemSelectionData)userdata;
				EditorCommands.ChangeVariableType(fsmVariable, menuItemSelectionData.variableType, menuItemSelectionData.objectType);
			});
		}

		public void SelectArrayType(FsmVariable fsmVariable)
		{
			ShowArrayTypeMenu(fsmVariable, (object userdata) =>
			{
				MenuItemSelectionData menuItemSelectionData = (MenuItemSelectionData)userdata;
				EditorCommands.ChangeArrayType(fsmVariable, menuItemSelectionData.variableType, menuItemSelectionData.objectType);
			});
		}

		public static string GetTypeAlias(Type type)
		{
			typeAliases.TryGetValue(type, out var value);
			return value;
		}

		public static bool IsTypeAliased(Type type)
		{
			return typeAliases.ContainsKey(type);
		}

		private void LoadMenuTemplate()
		{
			menuItems.Clear();
			typeAliases.Clear();
			ParseList(DefaultVariableTypesDefinition);
			ParseVariableTypesDefinitions();
		}

		private void ParseVariableTypesDefinitions()
		{
			foreach (KeyValuePair<string, List<VariableTypeDefinition>> allVariableTypesDefinition in VariableTypeMenuEditor.GetAllVariableTypesDefinitions())
			{
				currentDefinitionPath = allVariableTypesDefinition.Key;
				ParseList(allVariableTypesDefinition.Value);
			}
			currentDefinitionPath = null;
		}

		private void ParseList(List<VariableTypeDefinition> variableTypes)
		{
			foreach (VariableTypeDefinition variableType in variableTypes)
			{
				ParseDefinition(variableType.Name, variableType.Type);
			}
		}

		private void ParseDefinition(string name, string typeName)
		{
			if (string.IsNullOrEmpty(name))
			{
				ParseError("", "Variable Name is null or empty");
				return;
			}
			string value = name.Split('/').Last();
			if (string.IsNullOrEmpty(typeName))
			{
				try
				{
					VariableType variableType = (VariableType)Enum.Parse(typeof(VariableType), value);
					menuItems.Add(new MenuItem(name, variableType));
					return;
				}
				catch (Exception ex)
				{
					ParseError(name + ":" + typeName, ex.Message);
					return;
				}
			}
			Type globalType = ReflectionUtils.GetGlobalType(typeName);
			if (globalType == null)
			{
				ParseError(name + ":" + typeName, "Could not parse object type");
			}
			else if (globalType.IsSubclassOf(typeof(UnityEngine.Object)))
			{
				menuItems.Add(new MenuItem(name, VariableType.Object, globalType));
				typeAliases.Add(globalType, value);
			}
			else if (globalType.IsEnum)
			{
				menuItems.Add(new MenuItem(name, VariableType.Enum, globalType));
				typeAliases.Add(globalType, value);
			}
			else
			{
				ParseError(name + ":" + typeName, "Invalid object type (must be UnityEngine.Object or Enum)");
			}
		}

		private static void ParseError(string line, string error = "Error Parsing")
		{
			Debug.LogError("Custom Variable Type Definition Error: " + error + ": " + line + " (" + currentDefinitionPath + ")");
		}
	}
}
