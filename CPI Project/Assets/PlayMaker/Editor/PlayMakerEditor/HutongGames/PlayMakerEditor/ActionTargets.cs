using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HutongGames.PlayMaker;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public static class ActionTargets
	{
		private static Dictionary<Type, List<ActionTarget>> _lookup;

		private static Dictionary<Type, List<ActionTarget>> lookup
		{
			get
			{
				if (_lookup == null)
				{
					Init();
				}
				return _lookup;
			}
		}

		private static void Init()
		{
			_lookup = new Dictionary<Type, List<ActionTarget>>();
			foreach (Type item in Actions.List)
			{
				foreach (Attribute attribute in CustomAttributeHelpers.GetAttributes(item, typeof(ActionTarget)))
				{
					AddActionTarget(item, (ActionTarget)attribute);
				}
			}
			foreach (Type item2 in Actions.List)
			{
				if (!HasNoActionTargetsAttribute(item2) && !HasActionTargets(item2))
				{
					GenerateActionTargets(item2);
				}
			}
		}

		public static List<Type> GetActions()
		{
			List<Type> list = lookup.Keys.ToList();
			list.Sort((Type a, Type b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
			return list;
		}

		public static List<Type> GetActionsSortedByCategory()
		{
			List<Type> list = lookup.Keys.ToList();
			list.Sort((Type a, Type b) => string.Compare(Actions.GetCategory(a) + a.Name, Actions.GetCategory(b) + b.Name, StringComparison.OrdinalIgnoreCase));
			return list;
		}

		public static List<ActionTarget> GetActionTargets(Type actionType)
		{
			if (!lookup.TryGetValue(actionType, out var value))
			{
				return new List<ActionTarget>();
			}
			return value;
		}

		public static bool HasNoActionTargetsAttribute(Type actionType)
		{
			return CustomAttributeHelpers.HasAttribute<NoActionTargetsAttribute>(actionType);
		}

		public static bool HasActionTargets(Type actionType)
		{
			if (lookup.TryGetValue(actionType, out var value))
			{
				return value.Count > 0;
			}
			return false;
		}

		public static bool HasActionTargetForType(Type actionType, Type targetType)
		{
			if (lookup.TryGetValue(actionType, out var value))
			{
				return value.Any((ActionTarget actionTarget) => actionTarget.ObjectType == targetType);
			}
			return false;
		}

		private static void AddActionTarget(Type actionType, ActionTarget actionTarget)
		{
			if (lookup.TryGetValue(actionType, out var value))
			{
				if (!HasActionTargetForType(actionType, actionTarget.ObjectType))
				{
					value.Add(actionTarget);
				}
			}
			else
			{
				value = new List<ActionTarget> { actionTarget };
				lookup.Add(actionType, value);
			}
		}

		private static void GenerateActionTargets(Type actionType)
		{
			FieldInfo[] fields = actionType.GetFields(BindingFlags.Instance | BindingFlags.Public);
			foreach (FieldInfo field in fields)
			{
				if (!CustomAttributeHelpers.HasUIHint(field, UIHint.Variable))
				{
					FindCheckForComponentAttribute(actionType, field);
					FindObjectTypeAttribute(actionType, field);
					FindMaterialParameters(actionType, field);
					FindGameObjectParameters(actionType, field);
					FindColliderParameters(actionType, field);
					FindUIHintParameters(actionType, field);
				}
			}
		}

		private static void FindCheckForComponentAttribute(Type actionType, FieldInfo field)
		{
			CheckForComponentAttribute attribute = CustomAttributeHelpers.GetAttribute<CheckForComponentAttribute>(field);
			if (attribute != null)
			{
				if (attribute.Type0 != null)
				{
					AddActionTarget(actionType, new ActionTarget(attribute.Type0, field.Name));
				}
				if (attribute.Type1 != null)
				{
					AddActionTarget(actionType, new ActionTarget(attribute.Type1, field.Name));
				}
				if (attribute.Type2 != null)
				{
					AddActionTarget(actionType, new ActionTarget(attribute.Type2, field.Name));
				}
			}
		}

		private static void FindObjectTypeAttribute(Type actionType, FieldInfo field)
		{
			ObjectTypeAttribute attribute = CustomAttributeHelpers.GetAttribute<ObjectTypeAttribute>(field);
			if (attribute != null && !(attribute.ObjectType == null))
			{
				AddActionTarget(actionType, new ActionTarget(attribute.ObjectType, field.Name));
			}
		}

		private static void FindMaterialParameters(Type actionType, FieldInfo field)
		{
			if (field.FieldType == typeof(FsmMaterial) || field.FieldType == typeof(Material))
			{
				AddActionTarget(actionType, new ActionTarget(typeof(Material), field.Name));
			}
			else if (field.FieldType == typeof(FsmTexture) || field.FieldType == typeof(Texture))
			{
				AddActionTarget(actionType, new ActionTarget(typeof(Texture), field.Name));
			}
		}

		private static void FindGameObjectParameters(Type actionType, FieldInfo field)
		{
			if ((field.FieldType == typeof(FsmOwnerDefault) || field.FieldType == typeof(FsmGameObject) || field.FieldType == typeof(GameObject)) && !CustomAttributeHelpers.HasAttribute<CheckForComponentAttribute>(field))
			{
				AddActionTarget(actionType, new ActionTarget(typeof(GameObject), field.Name));
			}
		}

		private static void FindColliderParameters(Type actionType, FieldInfo field)
		{
			Type fieldType = field.FieldType;
			if (fieldType == typeof(CollisionType) || fieldType == typeof(TriggerType))
			{
				AddActionTarget(actionType, new ActionTarget(typeof(Collider)));
				AddActionTarget(actionType, new ActionTarget(typeof(Rigidbody)));
				AddActionTarget(actionType, new ActionTarget(typeof(GameObject)));
			}
			else if (fieldType == typeof(Collision2DType) || fieldType == typeof(Trigger2DType))
			{
				AddActionTarget(actionType, new ActionTarget(typeof(Collider2D)));
				AddActionTarget(actionType, new ActionTarget(typeof(Rigidbody2D)));
				AddActionTarget(actionType, new ActionTarget(typeof(GameObject)));
			}
		}

		private static void FindUIHintParameters(Type actionType, FieldInfo field)
		{
			foreach (UIHintAttribute attribute in CustomAttributeHelpers.GetAttributes<UIHintAttribute>(field))
			{
				if (attribute.Hint == UIHint.Animation)
				{
					AddActionTarget(actionType, new ActionTarget(typeof(AnimationClip), field.Name));
				}
			}
		}
	}
}
