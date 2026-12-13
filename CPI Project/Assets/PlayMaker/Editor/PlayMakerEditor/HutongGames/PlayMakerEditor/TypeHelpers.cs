using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	[Localizable(false)]
	public static class TypeHelpers
	{
		private static readonly Dictionary<Type, string> friendlyNames;

		private static readonly Dictionary<Type, IEnumerable<FieldInfo>> typeFields;

		private static List<Type> objectTypeList;

		private static List<Type> enumTypeList;

		private static FsmProperty targetFsmProperty;

		private static FsmVariable targetFsmVariable;

		private static NamedVariable targetVariable;

		private static string subPropertyPath;

		private static readonly string[] filterGameObjectMembers;

		public static List<Type> ObjectTypeList => objectTypeList ?? (objectTypeList = GetDerivedTypeList(typeof(UnityEngine.Object)));

		public static List<Type> EnumTypeList => enumTypeList ?? (enumTypeList = GetDerivedTypeList(typeof(Enum), includeBaseType: false));

		static TypeHelpers()
		{
			friendlyNames = new Dictionary<Type, string>();
			typeFields = new Dictionary<Type, IEnumerable<FieldInfo>>();
			filterGameObjectMembers = new string[18]
			{
				"animation", "audio", "camera", "collider", "collider2D", "constantForce", "gameObject", "guiElement", "guiText", "guiTexture",
				"hingeJoint", "light", "networkView", "particleEmitter", "particleSystem", "renderer", "rigidbody", "rigidbody2D"
			};
			friendlyNames.Clear();
			friendlyNames.Add(typeof(void), "void");
			friendlyNames.Add(typeof(bool), "bool");
			friendlyNames.Add(typeof(int), "int");
			friendlyNames.Add(typeof(float), "float");
			friendlyNames.Add(typeof(string), "string");
		}

		public static string GetFriendlyName(Type t)
		{
			if (t == null)
			{
				return "";
			}
			if (t.IsArray)
			{
				return GetFriendlyName(t.GetElementType()) + "[]";
			}
			if (!friendlyNames.TryGetValue(t, out var value))
			{
				return t.Name;
			}
			return value;
		}

		public static List<Type> GetDerivedTypeList(Type ofType, bool includeBaseType = true)
		{
			List<Type> list = new List<Type>();
			if (includeBaseType)
			{
				list.Add(ofType);
			}
			foreach (Type type in TypeCache.GetTypesDerivedFrom(ofType))
			{
				if (type.IsVisible && !IsEditorAssembly(type.Assembly) && !IsEditorType(type) && !IsFilteredType(type))
				{
					list.Add(type);
				}
			}
			list.Sort((Type o1, Type o2) => string.CompareOrdinal(o1.ToString(), o2.ToString()));
			return list;
		}

		private static bool IsEditorType(Type type)
		{
			if (!type.IsSubclassOf(typeof(UnityEditor.Editor)) && !type.IsSubclassOf(typeof(EditorWindow)) && !type.FullName.StartsWith("UnityEditor.") && !type.FullName.StartsWith("TreeEditor."))
			{
				return type.FullName.StartsWith("HutongGames.PlayMakerEditor");
			}
			return true;
		}

		private static bool IsFilteredType(Type type)
		{
			if (!type.FullName.StartsWith("Boo.Lan") && !type.FullName.StartsWith("Mono.") && !type.FullName.StartsWith("JetBrains.Annotations"))
			{
				return type.FullName.StartsWith("PlayMaker.ConditionalExpression");
			}
			return true;
		}

		[Localizable(false)]
		private static bool IsEditorAssembly(Assembly assembly)
		{
			string name = assembly.GetName().Name;
			if (name == "UnityEditor" || name == "PlayMakerEditor")
			{
				return true;
			}
			return false;
		}

		private static void RebuildTypeList()
		{
			objectTypeList = null;
		}

		public static IEnumerable<FieldInfo> GetSerializedFields(Type type)
		{
			if (typeFields.TryGetValue(type, out var value))
			{
				return value;
			}
			value = from f in type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
				where f.IsPublic || f.IsDefined(typeof(SerializeField), inherit: false)
				where f.FieldType != typeof(Fsm) && f.FieldType != typeof(FsmTemplate)
				where !f.FieldType.IsSubclassOf(typeof(UnityEngine.Object))
				select f;
			typeFields.Add(type, value);
			return value;
		}

		public static GenericMenu GenerateMethodMenu(Type type, GenericMenu.MenuFunction2 selectionFunction)
		{
			return GenerateMethodMenu(type, selectionFunction, BindingFlags.Instance | BindingFlags.Public);
		}

		public static GenericMenu GenerateStaticMethodMenu(Type type, GenericMenu.MenuFunction2 selectionFunction)
		{
			return GenerateMethodMenu(type, selectionFunction, BindingFlags.Public | BindingFlags.Static);
		}

		public static GenericMenu GenerateMethodMenu(Type type, GenericMenu.MenuFunction2 selectionFunction, BindingFlags bindingFlags)
		{
			GenericMenu genericMenu = new GenericMenu();
			if (type == null)
			{
				return genericMenu;
			}
			MethodInfo[] methods = type.GetMethods(bindingFlags);
			foreach (MethodInfo methodInfo in methods)
			{
				if (IsValidMethod(methodInfo))
				{
					string text = GetMethodSignature(methodInfo);
					if (methodInfo.DeclaringType == typeof(MonoBehaviour) || methodInfo.DeclaringType == typeof(UnityEngine.Component) || methodInfo.DeclaringType == typeof(Behaviour) || methodInfo.DeclaringType == typeof(UnityEngine.Object))
					{
						text = "Inherited/" + text;
					}
					genericMenu.AddItem(new GUIContent(text), on: false, selectionFunction, methodInfo);
				}
			}
			return genericMenu;
		}

		public static string GetMethodSignature(MethodInfo method)
		{
			string text = GetFriendlyName(method.ReturnType) + " " + method.Name + " (";
			bool flag = true;
			ParameterInfo[] parameters = method.GetParameters();
			foreach (ParameterInfo parameterInfo in parameters)
			{
				if (!flag)
				{
					text += ", ";
				}
				text += GetFriendlyName(parameterInfo.ParameterType);
				flag = false;
			}
			return text + ")";
		}

		public static string GetMethodSignature(string methodName, FsmVar[] parameters, FsmVar result)
		{
			if (parameters == null || result == null)
			{
				return "";
			}
			string text = GetFriendlyName(result.RealType ?? typeof(void)) + " " + methodName + " (";
			bool flag = true;
			foreach (FsmVar fsmVar in parameters)
			{
				if (!flag)
				{
					text += ", ";
				}
				text += GetFriendlyName(fsmVar.RealType);
				flag = false;
			}
			return text + ")";
		}

		public static MethodInfo FindMethod(Type type, string methodSignature)
		{
			if (type == null)
			{
				return null;
			}
			MethodInfo[] methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Public);
			foreach (MethodInfo methodInfo in methods)
			{
				if (!methodInfo.IsSpecialName && string.Equals(methodSignature, GetMethodSignature(methodInfo), StringComparison.OrdinalIgnoreCase))
				{
					return methodInfo;
				}
			}
			return null;
		}

		private static bool IsValidMethod(MethodInfo method)
		{
			if (method.IsGenericMethod || method.IsSpecialName)
			{
				return false;
			}
			if (method.ReturnType != typeof(void) && !IsSupportedParameterType(method.ReturnType))
			{
				return false;
			}
			ParameterInfo[] parameters = method.GetParameters();
			for (int i = 0; i < parameters.Length; i++)
			{
				if (!IsSupportedParameterType(parameters[i].ParameterType))
				{
					return false;
				}
			}
			return true;
		}

		public static GenericMenu GenerateObjectTypesMenu(FsmProperty fsmProperty)
		{
			RebuildTypeList();
			targetFsmProperty = fsmProperty;
			GenericMenu genericMenu = new GenericMenu();
			foreach (Type objectType in ObjectTypeList)
			{
				string fullName = objectType.FullName;
				if (fullName != null)
				{
					string text = fullName.Replace('.', '/');
					genericMenu.AddItem(new GUIContent(text), on: false, SetFsmPropertyTargetType, fullName);
				}
			}
			return genericMenu;
		}

		private static void SetFsmPropertyTargetType(object userdata)
		{
			if (targetFsmProperty != null)
			{
				targetFsmProperty.TargetTypeName = userdata as string;
				FsmEditor.SetFsmDirty(errorCheck: true);
				FsmEditor.SaveActions();
			}
		}

		public static GenericMenu GenerateObjectTypesMenu(FsmVariable fsmVariable)
		{
			targetFsmVariable = fsmVariable;
			GenericMenu genericMenu = new GenericMenu();
			foreach (Type objectType in ObjectTypeList)
			{
				string fullName = objectType.FullName;
				string text = fullName.Replace('.', '/');
				genericMenu.AddItem(new GUIContent(text), fullName == fsmVariable.TypeName, SetFsmVariableObjectType, fullName);
			}
			return genericMenu;
		}

		public static GenericMenu GenerateObjectTypesMenu(NamedVariable variable)
		{
			targetVariable = variable;
			GenericMenu genericMenu = new GenericMenu();
			foreach (Type objectType in ObjectTypeList)
			{
				string fullName = objectType.FullName;
				string text = fullName.Replace('.', '/');
				genericMenu.AddItem(new GUIContent(text), fullName == variable.ObjectType.Name, SetVariableObjectType, fullName);
			}
			return genericMenu;
		}

		private static void SetVariableObjectType(object userdata)
		{
			if (targetVariable != null)
			{
				targetVariable.ObjectType = ReflectionUtils.GetGlobalType(userdata as string);
				FsmEditor.SetFsmDirty(errorCheck: true);
				FsmEditor.SaveActions();
			}
		}

		private static void SetFsmVariableObjectType(object userdata)
		{
			if (targetFsmVariable != null)
			{
				targetFsmVariable.TypeName = userdata as string;
				targetFsmVariable.ObjectType = ReflectionUtils.GetGlobalType(targetFsmVariable.TypeName);
				targetFsmVariable.UpdateVariableValue();
				FsmEditor.SetFsmDirty(errorCheck: true);
				FsmEditor.SaveActions();
			}
		}

		public static GenericMenu GenerateEnumTypesMenu(FsmVariable fsmVariable)
		{
			targetFsmVariable = fsmVariable;
			GenericMenu genericMenu = new GenericMenu();
			foreach (Type enumType in EnumTypeList)
			{
				string fullName = enumType.FullName;
				string text = fullName.Replace('.', '/');
				genericMenu.AddItem(new GUIContent(text), fullName == fsmVariable.TypeName, SetFsmVariableObjectType, fullName);
			}
			return genericMenu;
		}

		public static GenericMenu GenerateEnumTypesMenu(NamedVariable variable)
		{
			targetVariable = variable;
			GenericMenu genericMenu = new GenericMenu();
			foreach (Type enumType in EnumTypeList)
			{
				string fullName = enumType.FullName;
				string text = fullName.Replace('.', '/');
				genericMenu.AddItem(new GUIContent(text), on: false, SetVariableObjectType, fullName);
			}
			return genericMenu;
		}

		public static GenericMenu GeneratePropertyMenu(FsmProperty fsmProperty)
		{
			targetFsmProperty = fsmProperty;
			GenericMenu menu = new GenericMenu();
			Type globalType = ReflectionUtils.GetGlobalType(fsmProperty.TargetTypeName);
			if (globalType != null)
			{
				AddPropertyMenuItems(ref menu, globalType, "", 0, fsmProperty.setProperty);
			}
			return menu;
		}

		private static void GenerateSubPropertyMenu(object userdata)
		{
			subPropertyPath = userdata as string;
			FsmEditor.OnRepaint = (Action)Delegate.Combine(FsmEditor.OnRepaint, new Action(OpenSubPropertyMenu));
		}

		private static void OpenSubPropertyMenu()
		{
			FsmEditor.OnRepaint = (Action)Delegate.Remove(FsmEditor.OnRepaint, new Action(OpenSubPropertyMenu));
			string path = subPropertyPath;
			FsmProperty fsmProperty = targetFsmProperty;
			GenericMenu menu = new GenericMenu();
			Type globalType = ReflectionUtils.GetGlobalType(fsmProperty.TargetTypeName);
			if (globalType != null)
			{
				string path2 = NicifyPropertyPath(path);
				Type propertyType = ReflectionUtils.GetPropertyType(globalType, path);
				AddPropertyMenuItems(ref menu, propertyType, path2, 0, fsmProperty.setProperty);
			}
			subPropertyPath = "";
			menu.ShowAsContext();
		}

		public static bool IsSupportedParameterType(Type parameterType)
		{
			while (true)
			{
				if (parameterType == null)
				{
					return false;
				}
				if (!parameterType.IsArray)
				{
					break;
				}
				parameterType = parameterType.GetElementType();
			}
			if (!(parameterType == typeof(string)) && !(parameterType == typeof(int)) && !(parameterType == typeof(float)) && !(parameterType == typeof(Vector2)) && !(parameterType == typeof(Vector3)) && !(parameterType == typeof(Color)) && !(parameterType == typeof(bool)) && !(parameterType == typeof(Quaternion)) && !(parameterType == typeof(Material)) && !(parameterType == typeof(Texture)) && !(parameterType == typeof(Rect)) && !parameterType.IsEnum)
			{
				return parameterType.IsSubclassOf(typeof(UnityEngine.Object));
			}
			return true;
		}

		private static void AddPropertyMenuItems(ref GenericMenu menu, Type type, string path, int depth, bool setProperty)
		{
			if (!(type != null) || type.IsEnum || depth >= 3)
			{
				return;
			}
			List<MemberInfo> fieldsAndProperties = ReflectionUtils.GetFieldsAndProperties(type, BindingFlags.Instance | BindingFlags.Public);
			fieldsAndProperties.Sort((MemberInfo x, MemberInfo y) => string.CompareOrdinal(x.Name, y.Name));
			foreach (MemberInfo item in fieldsAndProperties)
			{
				if (FilterMember(item))
				{
					continue;
				}
				Type memberUnderlyingType = ReflectionUtils.GetMemberUnderlyingType(item);
				string name = item.Name;
				bool flag = memberUnderlyingType.IsClass || (setProperty ? CanSetProperty(item) : CanGetProperty(item));
				if (flag)
				{
					string text = ((path != "") ? (path + "/" + name) : name);
					if (HasProperties(memberUnderlyingType))
					{
						if (CanSetProperty(item))
						{
							menu.AddItem(new GUIContent(text + "/" + Labels.StripNamespace(memberUnderlyingType.ToString())), on: false, SetFsmPropertyName, text);
						}
					}
					else
					{
						menu.AddItem(new GUIContent(text), on: false, SetFsmPropertyName, text);
					}
				}
				if (string.IsNullOrEmpty(subPropertyPath) && depth > 0 && memberUnderlyingType.IsSubclassOf(typeof(UnityEngine.Component)))
				{
					menu.AddItem(new GUIContent(path + Strings.SubMenu_More_), on: false, GenerateSubPropertyMenu, path);
					break;
				}
				if (flag || memberUnderlyingType.IsSubclassOf(typeof(UnityEngine.Component)))
				{
					AddPropertyMenuItems(ref menu, memberUnderlyingType, (path != "") ? (path + "/" + name) : name, depth + 1, setProperty);
				}
			}
		}

		public static bool FilterMember(MemberInfo memberInfo)
		{
			if (memberInfo.DeclaringType == typeof(GameObject) && filterGameObjectMembers.Contains(memberInfo.Name))
			{
				return true;
			}
			if (memberInfo.DeclaringType == typeof(UnityEngine.Component))
			{
				return true;
			}
			Type memberUnderlyingType = ReflectionUtils.GetMemberUnderlyingType(memberInfo);
			if (memberInfo.DeclaringType == memberUnderlyingType)
			{
				return true;
			}
			return memberUnderlyingType == typeof(Matrix4x4);
		}

		public static bool CanSetProperty(MemberInfo member)
		{
			if (!ReflectionUtils.CanSetMemberValue(member))
			{
				return false;
			}
			return IsSupportedParameterType(ReflectionUtils.GetMemberUnderlyingType(member));
		}

		public static bool CanGetProperty(MemberInfo member)
		{
			if (!ReflectionUtils.CanGetMemberValue(member))
			{
				return false;
			}
			return IsSupportedParameterType(ReflectionUtils.GetMemberUnderlyingType(member));
		}

		public static bool HasProperties(Type type)
		{
			if (!type.IsClass)
			{
				if (!type.IsPrimitive)
				{
					return !type.IsEnum;
				}
				return false;
			}
			return true;
		}

		private static void SetFsmPropertyName(object userdata)
		{
			if (targetFsmProperty != null)
			{
				targetFsmProperty.SetPropertyName(NicifyPropertyPath(userdata as string));
			}
			FsmEditor.SetFsmDirty(errorCheck: true);
			FsmEditor.SaveActions();
		}

		public static string NicifyPropertyPath(string path)
		{
			if (!string.IsNullOrEmpty(path))
			{
				return path.Replace('/', '.');
			}
			return "";
		}
	}
}
