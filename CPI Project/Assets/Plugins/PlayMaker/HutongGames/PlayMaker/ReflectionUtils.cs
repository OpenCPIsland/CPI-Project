using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using UnityEngine;
using UnityEngine.Assemblies;
using Unity.Scripting.LifecycleManagement;

namespace HutongGames.PlayMaker
{
	[NoAutoStaticsCleanup]
	public static class ReflectionUtils
	{
		private static IReadOnlyList<Assembly> loadedAssemblies;

		private static int missingTypesAssemblyCount;

		private static readonly Dictionary<string, Type> typeLookup = new Dictionary<string, Type>();

		private static readonly HashSet<string> missingTypes = new HashSet<string>();

		private static readonly object typeLookupLock = new object();

		public static Assembly[] GetLoadedAssemblies()
		{
			IReadOnlyList<Assembly> assemblies = CurrentAssemblies.GetLoadedAssemblies();
			Assembly[] array = new Assembly[assemblies.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = assemblies[i];
			}
			return array;
		}

		[Localizable(false)]
		public static Type GetGlobalType(string typeName)
		{
			if (string.IsNullOrEmpty(typeName))
			{
				return null;
			}
			lock (typeLookupLock)
			{
				if (typeLookup.TryGetValue(typeName, out var value))
				{
					return value;
				}
				if (missingTypes.Contains(typeName))
				{
					int count = CurrentAssemblies.GetLoadedAssemblies().Count;
					if (count == missingTypesAssemblyCount)
					{
						return null;
					}
					missingTypesAssemblyCount = count;
					missingTypes.Clear();
					loadedAssemblies = null;
				}
				value = FindGlobalType(typeName);
				if ((object)value == null)
				{
					if (missingTypes.Count == 0)
					{
						missingTypesAssemblyCount = loadedAssemblies != null ? loadedAssemblies.Count : CurrentAssemblies.GetLoadedAssemblies().Count;
					}
					missingTypes.Add(typeName);
				}
				else
				{
					typeLookup[typeName] = value;
				}
				return value;
			}
		}

		private static Type FindGlobalType(string typeName)
		{
			Type value = Type.GetType(typeName + ",Assembly-CSharp") ?? Type.GetType(typeName + ",PlayMaker") ?? Type.GetType(typeName + ",Assembly-CSharp-firstpass") ?? Type.GetType(typeName);
			if ((object)value != null)
			{
				return value;
			}
			if (loadedAssemblies == null)
			{
				loadedAssemblies = CurrentAssemblies.GetLoadedAssemblies();
			}
			for (int i = 0; i < loadedAssemblies.Count; i++)
			{
				try
				{
					value = loadedAssemblies[i].GetType(typeName, throwOnError: false);
				}
				catch (Exception)
				{
					value = null;
				}
				if ((object)value != null)
				{
					return value;
				}
			}
			for (int j = 0; j < loadedAssemblies.Count; j++)
			{
				try
				{
					Type[] types = loadedAssemblies[j].GetTypes();
					for (int k = 0; k < types.Length; k++)
					{
						if (types[k].Name == typeName && (types[k].Namespace == "UnityEngine" || types[k].Namespace == "HutongGames.PlayMaker" || types[k].Namespace == "HutongGames.PlayMaker.Actions"))
						{
							return types[k];
						}
					}
				}
				catch (Exception ex)
				{
					Debug.Log("Failed to GetTypes: " + loadedAssemblies[j].FullName + "\n" + ex.Message);
				}
			}
			return null;
		}

		public static Type GetPropertyType(Type type, string path)
		{
			string[] array = path.Split('.');
			foreach (string name in array)
			{
				PropertyInfo property = type.GetProperty(name);
				if ((object)property != null)
				{
					type = property.PropertyType;
					continue;
				}
				FieldInfo field = type.GetField(name);
				if ((object)field != null)
				{
					type = field.FieldType;
					continue;
				}
				return null;
			}
			return type;
		}

		public static MemberInfo[] GetMemberInfo(Type type, string path)
		{
			if ((object)type == null)
			{
				return null;
			}
			string[] array = path.Split('.');
			MemberInfo[] array2 = new MemberInfo[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				string name = array[i];
				PropertyInfo property = type.GetProperty(name);
				if ((object)property != null)
				{
					array2[i] = property;
					type = property.PropertyType;
					continue;
				}
				FieldInfo field = type.GetField(name);
				if ((object)field != null)
				{
					array2[i] = field;
					type = field.FieldType;
					continue;
				}
				return null;
			}
			return array2;
		}

		public static bool CanReadMemberValue(MemberInfo member)
		{
			return member.MemberType switch
			{
				MemberTypes.Field => true, 
				MemberTypes.Property => ((PropertyInfo)member).CanRead, 
				_ => false, 
			};
		}

		public static bool CanSetMemberValue(MemberInfo member)
		{
			return member.MemberType switch
			{
				MemberTypes.Field => true, 
				MemberTypes.Property => ((PropertyInfo)member).CanWrite, 
				_ => false, 
			};
		}

		public static bool CanGetMemberValue(MemberInfo member)
		{
			return member.MemberType switch
			{
				MemberTypes.Field => true, 
				MemberTypes.Property => ((PropertyInfo)member).CanRead, 
				_ => false, 
			};
		}

		public static Type GetMemberUnderlyingType(MemberInfo member)
		{
			return member.MemberType switch
			{
				MemberTypes.Field => ((FieldInfo)member).FieldType, 
				MemberTypes.Property => ((PropertyInfo)member).PropertyType, 
				MemberTypes.Event => ((EventInfo)member).EventHandlerType, 
				_ => throw new ArgumentException("MemberInfo must be of type FieldInfo, PropertyInfo or EventInfo", "member"), 
			};
		}

		public static object GetMemberValue(MemberInfo[] memberInfo, object target)
		{
			for (int i = 0; i < memberInfo.Length; i++)
			{
				target = GetMemberValue(memberInfo[i], target);
			}
			return target;
		}

		public static object GetMemberValue(MemberInfo member, object target)
		{
			switch (member.MemberType)
			{
			case MemberTypes.Field:
				return ((FieldInfo)member).GetValue(target);
			case MemberTypes.Property:
				try
				{
					return ((PropertyInfo)member).GetValue(target, null);
				}
				catch (TargetParameterCountException innerException)
				{
					throw new ArgumentException("MemberInfo has index parameters", "member", innerException);
				}
			default:
				throw new ArgumentException("MemberInfo is not of type FieldInfo or PropertyInfo", "member");
			}
		}

		public static void SetMemberValue(MemberInfo member, object target, object value)
		{
			switch (member.MemberType)
			{
			case MemberTypes.Field:
				((FieldInfo)member).SetValue(target, value);
				break;
			case MemberTypes.Property:
				((PropertyInfo)member).SetValue(target, value, null);
				break;
			default:
				throw new ArgumentException("MemberInfo must be if type FieldInfo or PropertyInfo", "member");
			}
		}

		public static void SetMemberValue(MemberInfo[] memberInfo, object target, object value)
		{
			object parent = null;
			MemberInfo targetInfo = null;
			for (int i = 0; i < memberInfo.Length - 1; i++)
			{
				parent = target;
				targetInfo = memberInfo[i];
				target = GetMemberValue(memberInfo[i], target);
			}
			if (target.GetType().IsValueType)
			{
				SetBoxedMemberValue(parent, targetInfo, target, memberInfo[^1], value);
			}
			else
			{
				SetMemberValue(memberInfo[^1], target, value);
			}
		}

		public static void SetBoxedMemberValue(object parent, MemberInfo targetInfo, object target, MemberInfo propertyInfo, object value)
		{
			SetMemberValue(propertyInfo, target, value);
			SetMemberValue(targetInfo, parent, target);
		}

		public static List<MemberInfo> GetFieldsAndProperties<T>(BindingFlags bindingAttr)
		{
			return GetFieldsAndProperties(typeof(T), bindingAttr);
		}

		public static List<MemberInfo> GetFieldsAndProperties(Type type, BindingFlags bindingAttr)
		{
			List<MemberInfo> list = new List<MemberInfo>();
			list.AddRange(type.GetFields(bindingAttr));
			list.AddRange(type.GetProperties(bindingAttr));
			return list;
		}

		public static FieldInfo[] GetPublicFields(this Type type)
		{
			return type.GetFields(BindingFlags.Instance | BindingFlags.Public);
		}

		public static PropertyInfo[] GetPublicProperties(this Type type)
		{
			return type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
		}

		public static bool ImplementsMethod(this Type type, string methodName)
		{
			return type.GetMethod(methodName).DeclaringType == type;
		}
	}
}
