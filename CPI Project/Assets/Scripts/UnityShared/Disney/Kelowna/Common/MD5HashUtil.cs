using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using Unity.Scripting.LifecycleManagement;

namespace Disney.Kelowna.Common
{
	[AutoStaticsCleanup]
	public static partial class MD5HashUtil
	{
		private static MD5 md5 = null;

		public static string GetHash(object data)
		{
			return calculateHash(data);
		}

		private static string calculateHash(object data)
		{
			byte[] buffer;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (BinaryWriter writer = new BinaryWriter(memoryStream, new UTF8Encoding(false), true))
				{
					if (data is string text)
					{
						writeBinaryFormatterString(writer, text);
					}
					else
					{
						writeValue(writer, data, new List<object>());
					}
				}
				buffer = memoryStream.ToArray();
			}
			if (md5 == null)
			{
				md5 = MD5.Create();
			}
			byte[] bytes = md5.ComputeHash(buffer);
			return bytesToString(bytes);
		}

		private static void writeBinaryFormatterString(BinaryWriter writer, string text)
		{
			writer.Write((byte)0);
			writer.Write(1);
			writer.Write(-1);
			writer.Write(1);
			writer.Write(0);
			writer.Write((byte)6);
			writer.Write(1);
			writer.Write(text);
			writer.Write((byte)11);
		}

		private static void writeValue(BinaryWriter writer, object value, List<object> visiting)
		{
			if (value == null)
			{
				writer.Write((byte)0);
				return;
			}
			Type type = value.GetType();
			writer.Write((byte)1);
			writer.Write(type.FullName);
			switch (value)
			{
			case string s:
				writer.Write(s);
				return;
			case bool b:
				writer.Write(b);
				return;
			case char c:
				writer.Write((ushort)c);
				return;
			case byte by:
				writer.Write(by);
				return;
			case sbyte sb:
				writer.Write(sb);
				return;
			case short sh:
				writer.Write(sh);
				return;
			case ushort us:
				writer.Write(us);
				return;
			case int i:
				writer.Write(i);
				return;
			case uint ui:
				writer.Write(ui);
				return;
			case long l:
				writer.Write(l);
				return;
			case ulong ul:
				writer.Write(ul);
				return;
			case float fl:
				writer.Write(fl);
				return;
			case double d:
				writer.Write(d);
				return;
			case decimal m:
				writer.Write(m);
				return;
			case DateTime dt:
				writer.Write(dt.ToBinary());
				return;
			case Enum e:
				writer.Write(Convert.ToInt64(e));
				return;
			}
			if (!type.IsValueType)
			{
				for (int i = 0; i < visiting.Count; i++)
				{
					if (visiting[i] == value)
					{
						throw new ArgumentException("Cannot hash an object graph containing cycles.");
					}
				}
				visiting.Add(value);
			}
			if (value is Array array)
			{
				writer.Write(array.Length);
				foreach (object item in array)
				{
					writeValue(writer, item, visiting);
				}
			}
			else
			{
				List<FieldInfo> fields = new List<FieldInfo>();
				for (Type t = type; t != null && t != typeof(object) && t != typeof(ValueType); t = t.BaseType)
				{
					foreach (FieldInfo field in t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
					{
						if (!field.IsNotSerialized)
						{
							fields.Add(field);
						}
					}
				}
				fields.Sort((FieldInfo a, FieldInfo b) => string.CompareOrdinal(a.DeclaringType.FullName + "." + a.Name, b.DeclaringType.FullName + "." + b.Name));
				writer.Write(fields.Count);
				foreach (FieldInfo field in fields)
				{
					writer.Write(field.Name);
					writeValue(writer, field.GetValue(value), visiting);
				}
			}
			if (!type.IsValueType)
			{
				visiting.RemoveAt(visiting.Count - 1);
			}
		}

		private static string bytesToString(byte[] bytes)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < bytes.Length; i++)
			{
				stringBuilder.Append(bytes[i].ToString("X2"));
			}
			return stringBuilder.ToString();
		}
	}
}
