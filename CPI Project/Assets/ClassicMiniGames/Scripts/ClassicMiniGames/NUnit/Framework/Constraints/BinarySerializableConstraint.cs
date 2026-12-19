using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Serialization;

namespace NUnit.Framework.Constraints
{
	public class BinarySerializableConstraint : Constraint
	{
		public override bool Matches(object actual)
		{
			base.actual = actual;
			if (actual == null)
			{
				throw new ArgumentException();
			}
			return IsGraphSerializable(actual, new List<object>());
		}

		private static bool IsGraphSerializable(object value, List<object> visited)
		{
			if (value == null)
			{
				return true;
			}
			Type type = value.GetType();
			if (!type.IsSerializable && !(value is ISerializable))
			{
				return false;
			}
			if (type.IsPrimitive || type.IsEnum || value is string || value is decimal)
			{
				return true;
			}
			if (!type.IsValueType)
			{
				for (int i = 0; i < visited.Count; i++)
				{
					if (visited[i] == value)
					{
						return true;
					}
				}
				visited.Add(value);
			}
			if (value is Array array)
			{
				foreach (object item in array)
				{
					if (!IsGraphSerializable(item, visited))
					{
						return false;
					}
				}
				return true;
			}
			if (value is ISerializable)
			{
				return true;
			}
			for (Type t = type; t != null && t != typeof(object); t = t.BaseType)
			{
				foreach (FieldInfo field in t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
				{
					if (!field.IsNotSerialized && !IsGraphSerializable(field.GetValue(value), visited))
					{
						return false;
					}
				}
			}
			return true;
		}

		public override void WriteDescriptionTo(MessageWriter writer)
		{
			writer.Write("binary serializable");
		}

		public override void WriteActualValueTo(MessageWriter writer)
		{
			writer.Write("<{0}>", actual.GetType().Name);
		}

		protected override string GetStringRepresentation()
		{
			return "<binaryserializable>";
		}
	}
}
