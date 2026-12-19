using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class VariableTypeDropdown : AdvancedDropdown
	{
		private enum DropdownType
		{
			EnumTypes,
			ObjectTypes
		}

		private readonly GenericMenu.MenuFunction2 selectedFunction;

		private readonly Dictionary<int, Type> itemLookup = new Dictionary<int, Type>();

		private int currentId;

		private readonly DropdownType dropdownType;

		public static void ShowEnumsTypeDropdown(Rect rect, GenericMenu.MenuFunction2 func)
		{
			rect.width += 100f;
			rect.x -= 100f;
			new VariableTypeDropdown(new AdvancedDropdownState(), DropdownType.EnumTypes, func).Show(rect);
		}

		public static void ShowObjectTypeDropdown(Rect rect, GenericMenu.MenuFunction2 func)
		{
			rect.width += 100f;
			rect.x -= 100f;
			new VariableTypeDropdown(new AdvancedDropdownState(), DropdownType.ObjectTypes, func).Show(rect);
		}

		private VariableTypeDropdown(AdvancedDropdownState state, DropdownType type, GenericMenu.MenuFunction2 func)
			: base(state)
		{
			selectedFunction = func;
			dropdownType = type;
		}

		protected override AdvancedDropdownItem BuildRoot()
		{
			return dropdownType switch
			{
				DropdownType.EnumTypes => BuildEnumTypeDropdown(), 
				DropdownType.ObjectTypes => BuildObjectTypeDropdown(), 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}

		private AdvancedDropdownItem BuildEnumTypeDropdown()
		{
			return BuildTypePathDropdown("Enum Types", TypeHelpers.EnumTypeList);
		}

		private AdvancedDropdownItem BuildObjectTypeDropdown()
		{
			return BuildTypePathDropdown("Object Types", TypeHelpers.ObjectTypeList);
		}

		private AdvancedDropdownItem BuildTypePathDropdown(string title, List<Type> types)
		{
			AdvancedDropdownItem advancedDropdownItem = new AdvancedDropdownItem(title);
			foreach (Type type in types)
			{
				if (type == null || string.IsNullOrEmpty(type.FullName))
				{
					continue;
				}
				string[] array = type.FullName.Split('.');
				AdvancedDropdownItem advancedDropdownItem2 = advancedDropdownItem;
				string text = "";
				for (int i = 0; i < array.Length - 1; i++)
				{
					string text2 = array[i];
					AdvancedDropdownItem advancedDropdownItem3 = FindChildItem(advancedDropdownItem2, text2);
					if (advancedDropdownItem3 == null)
					{
						advancedDropdownItem3 = new AdvancedDropdownItem(text2);
						advancedDropdownItem2.AddChild(advancedDropdownItem3);
					}
					advancedDropdownItem2 = advancedDropdownItem3;
				}
				advancedDropdownItem2.AddChild(new AdvancedDropdownItem(array[^1] + text)
				{
					id = currentId
				});
				itemLookup.Add(currentId, type);
				currentId++;
			}
			return advancedDropdownItem;
		}

		private AdvancedDropdownItem FindChildItem(AdvancedDropdownItem root, string findName)
		{
			if (root == null)
			{
				return null;
			}
			foreach (AdvancedDropdownItem child in root.childList)
			{
				if (child.name == findName)
				{
					return child;
				}
			}
			return null;
		}

		protected override void ItemSelected(AdvancedDropdownItem item)
		{
			selectedFunction(itemLookup[item.id]);
			FsmEditor.SaveActions();
			FsmEditor.Repaint(instant: true);
		}
	}
}
