using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HutongGames.PlayMaker;

namespace HutongGames.PlayMakerEditor
{
	public static class CustomAttributeHelpers
	{
		private static readonly Dictionary<Type, object[]> TypeCustomAttributesLookup = new Dictionary<Type, object[]>();

		private static readonly Dictionary<FieldInfo, object[]> FieldCustomAttributesLookup = new Dictionary<FieldInfo, object[]>();

		public static object[] GetCustomAttributes(Type type)
		{
			if (!TypeCustomAttributesLookup.TryGetValue(type, out var value))
			{
				value = type.GetCustomAttributes(inherit: true);
				TypeCustomAttributesLookup.Add(type, value);
			}
			return value;
		}

		public static IEnumerable<Attribute> GetAttributes(Type type, Type attributeType)
		{
			object[] customAttributes = GetCustomAttributes(type);
			List<Attribute> list = new List<Attribute>();
			object[] array = customAttributes;
			foreach (object obj in array)
			{
				if (obj.GetType() == attributeType)
				{
					list.Add(obj as Attribute);
				}
			}
			return list;
		}

		public static IEnumerable<T> GetAttributes<T>(Type type) where T : Attribute
		{
			return GetAttributes<T>(type.GetCustomAttributes(inherit: true));
		}

		public static IEnumerable<T> GetAttributes<T>(FieldInfo field) where T : Attribute
		{
			return GetAttributes<T>(field.GetCustomAttributes(inherit: true));
		}

		public static IEnumerable<T> GetAttributes<T>(IEnumerable<object> attributes) where T : Attribute
		{
			List<T> list = new List<T>();
			foreach (object attribute in attributes)
			{
				if (attribute is T)
				{
					list.Add(attribute as T);
				}
			}
			return list;
		}

		public static object[] GetCustomAttributes(FieldInfo field)
		{
			if (!FieldCustomAttributesLookup.TryGetValue(field, out var value))
			{
				value = field.GetCustomAttributes(inherit: true);
				FieldCustomAttributesLookup.Add(field, value);
			}
			return value;
		}

		public static bool HasAttribute<T>(IEnumerable<object> attributes) where T : Attribute
		{
			if (attributes == null)
			{
				return false;
			}
			foreach (Attribute attribute in attributes)
			{
				if (attribute is T)
				{
					return true;
				}
			}
			return false;
		}

		public static bool HasAttribute<T>(FieldInfo field) where T : Attribute
		{
			return HasAttribute<T>(GetCustomAttributes(field));
		}

		public static bool HasAttribute<T>(Type type) where T : Attribute
		{
			return HasAttribute<T>(type.GetCustomAttributes(inherit: true));
		}

		public static T GetAttribute<T>(FieldInfo fieldInfo) where T : Attribute
		{
			return GetAttribute<T>(fieldInfo.GetCustomAttributes(inherit: true));
		}

		public static T GetAttribute<T>(Type type) where T : Attribute
		{
			return GetAttribute<T>(GetCustomAttributes(type));
		}

		public static T GetAttribute<T>(IEnumerable<object> attributes) where T : Attribute
		{
			if (attributes == null)
			{
				return null;
			}
			foreach (Attribute attribute in attributes)
			{
				if (attribute is T result)
				{
					return result;
				}
			}
			return null;
		}

		public static string GetTitle(IEnumerable<object> attributes)
		{
			return GetAttribute<TitleAttribute>(attributes)?.Text;
		}

		public static string GetNote(IEnumerable<object> attributes)
		{
			return GetAttribute<NoteAttribute>(attributes)?.Text;
		}

		public static string GetActionSection(IEnumerable<object> attributes)
		{
			return GetAttribute<ActionSection>(attributes)?.Section;
		}

		public static string GetTooltip(Type type, IEnumerable<object> attributes = null)
		{
			if (attributes == null)
			{
				attributes = GetCustomAttributes(type);
			}
			string text = Labels.GetTypeTooltip(type);
			HutongGames.PlayMaker.TooltipAttribute attribute = GetAttribute<HutongGames.PlayMaker.TooltipAttribute>(attributes);
			if (attribute != null)
			{
				text = text + Environment.NewLine + attribute.Text;
			}
			return text;
		}

		public static Type GetObjectType(object[] attributes, Type defaultType = null)
		{
			ObjectTypeAttribute attribute = GetAttribute<ObjectTypeAttribute>(attributes);
			if (attribute != null)
			{
				return attribute.ObjectType;
			}
			return defaultType ?? typeof(UnityEngine.Object);
		}

		public static UIHint GetUIHint(object[] attributes)
		{
			return GetAttribute<UIHintAttribute>(attributes)?.Hint ?? UIHint.None;
		}

		public static bool HasUIHint(FieldInfo field, UIHint uiHintValue)
		{
			return HasUIHint(field.GetCustomAttributes(inherit: true), uiHintValue);
		}

		public static bool HasUIHint(object[] attributes, UIHint uiHintValue)
		{
			return GetAttributes<UIHintAttribute>(attributes).Any((UIHintAttribute uiHint) => uiHint.Hint == uiHintValue);
		}

		public static bool IsObsolete(Type type)
		{
			if (type == null)
			{
				return true;
			}
			return GetAttribute<ObsoleteAttribute>(type) != null;
		}

		public static string GetObsoleteMessage(Type type)
		{
			if (type == null)
			{
				return "";
			}
			ObsoleteAttribute attribute = GetAttribute<ObsoleteAttribute>(type);
			if (attribute == null)
			{
				return "";
			}
			return attribute.Message;
		}
	}
}
