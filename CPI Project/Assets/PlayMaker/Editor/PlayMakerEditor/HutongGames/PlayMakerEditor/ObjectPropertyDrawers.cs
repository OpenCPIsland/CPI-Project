using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEditor;

namespace HutongGames.PlayMakerEditor
{
	[Localizable(false)]
	internal class ObjectPropertyDrawers
	{
		private static Dictionary<Type, ObjectPropertyDrawer> drawers;

		public static ObjectPropertyDrawer GetObjectPropertyDrawer(Type objType)
		{
			if (objType == null)
			{
				return null;
			}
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
			drawers = new Dictionary<Type, ObjectPropertyDrawer>();
			foreach (Type type in TypeCache.GetTypesDerivedFrom<ObjectPropertyDrawer>())
			{
				if (type.IsClass && !type.IsAbstract && type.IsVisible)
				{
					Type type2 = CustomAttributeHelpers.GetAttribute<ObjectPropertyDrawerAttribute>(type)?.InspectedType;
					if (type2 != null && !drawers.ContainsKey(type2))
					{
						drawers.Add(type2, (ObjectPropertyDrawer)Activator.CreateInstance(type));
					}
				}
			}
		}
	}
}
