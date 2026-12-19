using System;
using System.Collections.Generic;
using System.Reflection;
using HutongGames.PlayMaker;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class PropertyDropdown : AdvancedDropdown
	{
		private readonly FsmProperty fsmProperty;

		private readonly Dictionary<int, string> itemLookup = new Dictionary<int, string>();

		private int currentId;

		public static void ShowPropertyDropdown(Rect rect, FsmProperty fsmProperty)
		{
			rect.width += 100f;
			rect.x -= 100f;
			new PropertyDropdown(new AdvancedDropdownState(), fsmProperty).Show(rect);
		}

		private PropertyDropdown(AdvancedDropdownState state, FsmProperty property)
			: base(state)
		{
			fsmProperty = property;
		}

		protected override AdvancedDropdownItem BuildRoot()
		{
			AdvancedDropdownItem advancedDropdownItem = new AdvancedDropdownItem("Property");
			if (fsmProperty == null || string.IsNullOrEmpty(fsmProperty.TargetTypeName))
			{
				return advancedDropdownItem;
			}
			Type globalType = ReflectionUtils.GetGlobalType(fsmProperty.TargetTypeName);
			if (globalType == null)
			{
				return advancedDropdownItem;
			}
			AddPropertyMenuItems(advancedDropdownItem, globalType, "", 0, fsmProperty.setProperty);
			return advancedDropdownItem;
		}

		private void AddPropertyMenuItems(AdvancedDropdownItem root, Type type, string path, int depth, bool setProperty)
		{
			if (type == null || type.IsEnum || depth >= 3)
			{
				return;
			}
			List<MemberInfo> fieldsAndProperties = ReflectionUtils.GetFieldsAndProperties(type, BindingFlags.Instance | BindingFlags.Public);
			fieldsAndProperties.Sort((MemberInfo x, MemberInfo y) => string.CompareOrdinal(x.Name, y.Name));
			foreach (MemberInfo item in fieldsAndProperties)
			{
				if (TypeHelpers.FilterMember(item))
				{
					continue;
				}
				AdvancedDropdownItem advancedDropdownItem = root;
				string name = item.Name;
				Type memberUnderlyingType = ReflectionUtils.GetMemberUnderlyingType(item);
				bool flag = memberUnderlyingType.IsClass || (setProperty ? TypeHelpers.CanSetProperty(item) : TypeHelpers.CanGetProperty(item));
				if (flag)
				{
					if (TypeHelpers.HasProperties(memberUnderlyingType))
					{
						AdvancedDropdownItem advancedDropdownItem2 = new AdvancedDropdownItem(item.Name);
						root.AddChild(advancedDropdownItem2);
						advancedDropdownItem = advancedDropdownItem2;
					}
					string name2 = (path + "." + name).Trim('.');
					advancedDropdownItem.AddChild(new AdvancedDropdownItem(name2)
					{
						id = currentId
					});
					itemLookup.Add(currentId, (path + "." + name).Trim('.'));
					currentId++;
				}
				if (flag || memberUnderlyingType.IsSubclassOf(typeof(Component)))
				{
					AddPropertyMenuItems(advancedDropdownItem, memberUnderlyingType, (path != "") ? (path + "." + name) : name, depth + 1, setProperty);
				}
			}
		}

		protected override void ItemSelected(AdvancedDropdownItem item)
		{
			string text = itemLookup[item.id];
			Debug.Log(text);
			if (fsmProperty != null)
			{
				fsmProperty.SetPropertyName(text);
				FsmEditor.SetFsmDirty(errorCheck: true);
				FsmEditor.SaveActions();
			}
		}
	}
}
