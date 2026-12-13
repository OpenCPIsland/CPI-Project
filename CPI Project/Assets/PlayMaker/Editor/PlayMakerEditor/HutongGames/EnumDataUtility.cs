using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace HutongGames
{
	internal static class EnumDataUtility
	{
		private static readonly Dictionary<Type, EnumData> s_NonObsoleteEnumData = new Dictionary<Type, EnumData>();

		private static readonly Dictionary<Type, EnumData> s_EnumData = new Dictionary<Type, EnumData>();

		internal static EnumData GetCachedEnumData(Type enumType, bool excludeObsolete = true)
		{
			if (excludeObsolete && s_NonObsoleteEnumData.TryGetValue(enumType, out var value))
			{
				return value;
			}
			if (!excludeObsolete && s_EnumData.TryGetValue(enumType, out value))
			{
				return value;
			}
			value = new EnumData
			{
				underlyingType = Enum.GetUnderlyingType(enumType)
			};
			value.unsigned = value.underlyingType == typeof(byte) || value.underlyingType == typeof(ushort) || value.underlyingType == typeof(uint) || value.underlyingType == typeof(ulong);
			FieldInfo[] fields = enumType.GetFields(BindingFlags.Public | BindingFlags.Static);
			List<FieldInfo> list = new List<FieldInfo>();
			int num = fields.Length;
			for (int i = 0; i < num; i++)
			{
				if (CheckObsoleteAddition(fields[i], excludeObsolete))
				{
					list.Add(fields[i]);
				}
			}
			if (!list.Any())
			{
				string[] array = new string[1] { "" };
				Enum[] values = new Enum[0];
				int[] flagValues = new int[1];
				value.values = values;
				value.flagValues = flagValues;
				value.displayNames = array;
				value.tooltip = array;
				value.flags = true;
				value.serializable = true;
				return value;
			}
			list.OrderBy((FieldInfo f) => f.MetadataToken);
			value.displayNames = list.Select((FieldInfo f) => EnumNameFromEnumField(f)).ToArray();
			if (value.displayNames.Distinct().Count() != value.displayNames.Length)
			{
				Debug.LogWarning($"Enum {enumType.Name} has multiple entries with the same display name, this prevents selection in EnumPopup.");
			}
			value.tooltip = list.Select((FieldInfo f) => EnumTooltipFromEnumField(f)).ToArray();
			value.values = list.Select((FieldInfo f) => (Enum)f.GetValue(null)).ToArray();
			value.flagValues = (value.unsigned ? value.values.Select((Enum v) => (int)Convert.ToUInt64(v)).ToArray() : value.values.Select((Enum v) => (int)Convert.ToInt64(v)).ToArray());
			if (value.underlyingType == typeof(ushort))
			{
				int num2 = 0;
				for (int num3 = value.flagValues.Length; num2 < num3; num2++)
				{
					if ((long)value.flagValues[num2] == 65535)
					{
						value.flagValues[num2] = -1;
					}
				}
			}
			else if (value.underlyingType == typeof(byte))
			{
				int num4 = 0;
				for (int num5 = value.flagValues.Length; num4 < num5; num4++)
				{
					if ((long)value.flagValues[num4] == 255)
					{
						value.flagValues[num4] = -1;
					}
				}
			}
			value.flags = enumType.IsDefined(typeof(FlagsAttribute), inherit: false);
			value.serializable = value.underlyingType != typeof(long) && value.underlyingType != typeof(ulong);
			if (excludeObsolete)
			{
				s_NonObsoleteEnumData[enumType] = value;
			}
			else
			{
				s_EnumData[enumType] = value;
			}
			return value;
		}

		internal static int EnumFlagsToInt(EnumData enumData, Enum enumValue)
		{
			if (enumData.unsigned)
			{
				if (enumData.underlyingType == typeof(uint))
				{
					return (int)Convert.ToUInt32(enumValue);
				}
				if (enumData.underlyingType == typeof(ushort))
				{
					ushort num = Convert.ToUInt16(enumValue);
					if (num != ushort.MaxValue)
					{
						return num;
					}
					return -1;
				}
				byte b = Convert.ToByte(enumValue);
				if (b != byte.MaxValue)
				{
					return b;
				}
				return -1;
			}
			return Convert.ToInt32(enumValue);
		}

		internal static Enum IntToEnumFlags(Type enumType, int value)
		{
			EnumData cachedEnumData = GetCachedEnumData(enumType);
			if (cachedEnumData.unsigned)
			{
				if (cachedEnumData.underlyingType == typeof(uint))
				{
					uint num = (uint)value;
					return Enum.Parse(enumType, num.ToString()) as Enum;
				}
				if (cachedEnumData.underlyingType == typeof(ushort))
				{
					return Enum.Parse(enumType, ((ushort)value).ToString()) as Enum;
				}
				return Enum.Parse(enumType, ((byte)value).ToString()) as Enum;
			}
			return Enum.Parse(enumType, value.ToString()) as Enum;
		}

		private static bool CheckObsoleteAddition(FieldInfo field, bool excludeObsolete)
		{
			object[] customAttributes = field.GetCustomAttributes(typeof(ObsoleteAttribute), inherit: false);
			if (customAttributes.Length != 0)
			{
				if (excludeObsolete)
				{
					return false;
				}
				return !((ObsoleteAttribute)customAttributes.First()).IsError;
			}
			return true;
		}

		private static string EnumTooltipFromEnumField(FieldInfo field)
		{
			object[] customAttributes = field.GetCustomAttributes(typeof(TooltipAttribute), inherit: false);
			if (customAttributes.Length != 0)
			{
				return ((TooltipAttribute)customAttributes.First()).tooltip;
			}
			return string.Empty;
		}

		private static string EnumNameFromEnumField(FieldInfo field)
		{
			object[] customAttributes = field.GetCustomAttributes(typeof(InspectorNameAttribute), inherit: false);
			if (customAttributes.Length != 0)
			{
				return ((InspectorNameAttribute)customAttributes.First()).displayName;
			}
			if (field.IsDefined(typeof(ObsoleteAttribute), inherit: false))
			{
				return $"{ObjectNames.NicifyVariableName(field.Name)} (Obsolete)";
			}
			return ObjectNames.NicifyVariableName(field.Name);
		}
	}
}
