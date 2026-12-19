using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEditor;

namespace HutongGames.PlayMakerEditor
{
	[Localizable(false)]
	internal class PropertyDrawers
	{
		private static Dictionary<Type, PropertyDrawer> drawers;

		public static PropertyDrawer GetPropertyDrawer(Type objType)
		{
			if (drawers == null)
			{
				Rebuild();
			}
			drawers.TryGetValue(objType, out var value);
			return value;
		}

		public static void Init()
		{
			Rebuild();
		}

		private static void Rebuild()
		{
			drawers = new Dictionary<Type, PropertyDrawer>();
			foreach (Type type in TypeCache.GetTypesDerivedFrom<PropertyDrawer>())
			{
				if (type.IsClass && !type.IsAbstract && type.IsVisible)
				{
					Type type2 = CustomAttributeHelpers.GetAttribute<PropertyDrawerAttribute>(type)?.InspectedType;
					if (type2 != null && !drawers.ContainsKey(type2))
					{
						drawers.Add(type2, (PropertyDrawer)Activator.CreateInstance(type));
					}
				}
			}
		}
	}
}
