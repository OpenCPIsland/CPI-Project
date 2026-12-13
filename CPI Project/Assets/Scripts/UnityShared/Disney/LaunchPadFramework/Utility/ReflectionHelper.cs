using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine.Assemblies;

namespace Disney.LaunchPadFramework.Utility
{
	public static class ReflectionHelper
	{
		public static IEnumerable<Type> FindDerivedTypes(Assembly assembly, Type baseType)
		{
			return from t in assembly.GetTypes()
				where baseType.IsAssignableFrom(t)
				select t;
		}

		public static List<Type> FindDerivedTypesInAllAssemblies(Type baseType, bool includeAbstractTypes, bool ignoreTestNamespace)
		{
			List<Type> list = new List<Type>();
			IReadOnlyList<Assembly> assemblies = CurrentAssemblies.GetLoadedAssemblies();
			IReadOnlyList<Assembly> array = assemblies;
			foreach (Assembly assembly in array)
			{
				foreach (Type item in FindDerivedTypes(assembly, baseType))
				{
					if (item != null && (!ignoreTestNamespace || item.Namespace == null || !item.Namespace.Contains(".Test")) && (!item.IsAbstract || includeAbstractTypes))
					{
						list.Add(item);
					}
				}
			}
			return list;
		}

		public static Type GetTypeInAllAssemblies(string typeName)
		{
			IReadOnlyList<Assembly> assemblies = CurrentAssemblies.GetLoadedAssemblies();
			IReadOnlyList<Assembly> array = assemblies;
			foreach (Assembly assembly in array)
			{
				Type[] types = assembly.GetTypes();
				foreach (Type type in types)
				{
					if (type.ToString() == typeName)
					{
						return type;
					}
				}
			}
			return null;
		}

		public static IEnumerable<Type> GetTypesWithAttribute<TAttribute>(bool inherit) where TAttribute : Attribute
		{
			return from a in CurrentAssemblies.GetLoadedAssemblies()
				from t in a.GetTypes()
				where t.IsDefined(typeof(TAttribute), inherit)
				select t;
		}

		public static IEnumerable<MethodInfo> GetMethodsWithAttribute<TAttribute>() where TAttribute : Attribute
		{
			List<MethodInfo> list = new List<MethodInfo>();
			IReadOnlyList<Assembly> assemblies = CurrentAssemblies.GetLoadedAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				Type[] types = assembly.GetTypes();
				foreach (Type type in types)
				{
					MethodInfo[] methods = type.GetMethods(BindingFlags.Static | BindingFlags.Public);
					foreach (MethodInfo methodInfo in methods)
					{
						try
						{
							object[] customAttributes = methodInfo.GetCustomAttributes(typeof(TAttribute), false);
							if (customAttributes.Length > 0)
							{
								list.Add(methodInfo);
							}
						}
						catch (TypeLoadException ex)
						{
							Log.LogException(null, ex);
						}
					}
				}
			}
			return list;
		}

		public static IEnumerable<PropertyInfo> GetInstancePropertiesWithAttribute<TAttribute>(object obj) where TAttribute : Attribute
		{
			return from property in obj.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
				where property.GetCustomAttributes(typeof(TAttribute), true).Length > 0
				select property;
		}
	}
}
