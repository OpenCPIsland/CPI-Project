using System;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class EnumDropdown : AdvancedDropdown
	{
		private readonly Type enumType;

		private readonly Action<int> onSelectionMade;

		public static void ShowEnumDropdown(Rect rect, Type enumType, Action<int> onSelectionMade)
		{
			new EnumDropdown(new AdvancedDropdownState(), enumType, onSelectionMade).Show(rect);
		}

		private EnumDropdown(AdvancedDropdownState state, Type enumType, Action<int> onSelectionMade)
			: base(state)
		{
			this.enumType = enumType;
			this.onSelectionMade = onSelectionMade;
		}

		protected override AdvancedDropdownItem BuildRoot()
		{
			EnumData cachedEnumData = EnumDataUtility.GetCachedEnumData(enumType);
			AdvancedDropdownItem advancedDropdownItem = new AdvancedDropdownItem(enumType.Name);
			string[] displayNames = cachedEnumData.displayNames;
			for (int i = 0; i < displayNames.Length; i++)
			{
				advancedDropdownItem.AddChild(new AdvancedDropdownItem(displayNames[i])
				{
					id = i
				});
			}
			return advancedDropdownItem;
		}

		protected override void ItemSelected(AdvancedDropdownItem item)
		{
			onSelectionMade(item.id);
			FsmEditor.SaveActions();
			FsmEditor.Repaint(instant: true);
		}
	}
}
