using System;
using System.Collections.Generic;
using System.ComponentModel;
using HutongGames.PlayMaker;
using UnityEditor;

namespace HutongGames.PlayMakerEditor
{
	[Localizable(false)]
	public class CustomActionEditors
	{
		private static Dictionary<Type, Type> editorsLookup;

		private static readonly Dictionary<FsmStateAction, CustomActionEditor> customEditors = new Dictionary<FsmStateAction, CustomActionEditor>();

		public static List<string> ActionsWithCustomEditors()
		{
			if (editorsLookup == null)
			{
				Rebuild();
			}
			List<string> list = new List<string>();
			if (editorsLookup != null)
			{
				foreach (Type key in editorsLookup.Keys)
				{
					list.Add(key.Name);
				}
			}
			return list;
		}

		public static int InstanceCount()
		{
			return customEditors.Count;
		}

		public static bool HasCustomEditor(Type action)
		{
			if (editorsLookup == null)
			{
				Rebuild();
			}
			if (editorsLookup != null)
			{
				return editorsLookup.ContainsKey(action);
			}
			return false;
		}

		public static Type GetCustomEditor(Type actionType)
		{
			if (editorsLookup == null)
			{
				Rebuild();
			}
			Type value = null;
			if (editorsLookup != null)
			{
				editorsLookup.TryGetValue(actionType, out value);
			}
			return value;
		}

		public static CustomActionEditor GetCustomEditor(FsmStateAction action)
		{
			customEditors.TryGetValue(action, out var value);
			if (value == null)
			{
				Type customEditor = GetCustomEditor(action.GetType());
				if (customEditor != null)
				{
					value = (CustomActionEditor)Activator.CreateInstance(customEditor);
					value.target = action;
					value.OnEnable();
					customEditors.Add(action, value);
				}
			}
			return value;
		}

		public static void Init()
		{
			ClearCache();
		}

		public static void ClearCache()
		{
			foreach (CustomActionEditor allCustomActionEditor in GetAllCustomActionEditors())
			{
				allCustomActionEditor?.OnDisable();
			}
			customEditors.Clear();
		}

		private static void Clear()
		{
			editorsLookup = new Dictionary<Type, Type>();
		}

		public static List<CustomActionEditor> GetAllCustomActionEditors()
		{
			List<CustomActionEditor> list = new List<CustomActionEditor>();
			foreach (KeyValuePair<FsmStateAction, CustomActionEditor> customEditor in customEditors)
			{
				if (customEditor.Value != null && !list.Contains(customEditor.Value))
				{
					list.Add(customEditor.Value);
				}
			}
			return list;
		}

		public static void Rebuild()
		{
			Clear();
			foreach (Type type in TypeCache.GetTypesDerivedFrom<CustomActionEditor>())
			{
				if (type.IsClass && !type.IsAbstract && type.IsVisible)
				{
					CustomActionEditorAttribute attribute = CustomAttributeHelpers.GetAttribute<CustomActionEditorAttribute>(type);
					if (attribute != null && !editorsLookup.ContainsKey(attribute.InspectedType))
					{
						editorsLookup.Add(attribute.InspectedType, type);
					}
				}
			}
		}
	}
}
