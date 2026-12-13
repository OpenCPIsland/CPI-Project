using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using Unity.Scripting.LifecycleManagement;

namespace UnityEngine.UI.Extensions
{
	[AutoStaticsCleanup]
	public static partial class SaveLoad
	{
		public static string saveGamePath = Application.persistentDataPath + "/Saved Games/";

		public static void Save(SaveGame saveGame)
		{
			CheckPath(saveGamePath);
			using (FileStream fileStream = File.Create(saveGamePath + saveGame.savegameName + ".sav"))
			{
				using (BinaryWriter writer = new BinaryWriter(fileStream, Encoding.UTF8))
				{
					writer.Write(SAVE_MAGIC);
					writer.Write(SAVE_VERSION);
					WriteValue(writer, saveGame);
				}
			}
			Debug.Log("Saved Game: " + saveGame.savegameName);
		}

		public static SaveGame Load(string gameToLoad)
		{
			if (File.Exists(saveGamePath + gameToLoad + ".sav"))
			{
				SaveGame saveGame;
				try
				{
					using (FileStream fileStream = File.Open(saveGamePath + gameToLoad + ".sav", FileMode.Open))
					{
						using (BinaryReader reader = new BinaryReader(fileStream, Encoding.UTF8))
						{
							if (reader.ReadInt32() != SAVE_MAGIC || reader.ReadInt32() != SAVE_VERSION)
							{
								throw new InvalidDataException("Unrecognized save game format.");
							}
							saveGame = (SaveGame)ReadValue(reader);
						}
					}
				}
				catch (Exception ex)
				{
					Debug.Log("Failed to load " + gameToLoad + ": " + ex.Message);
					return null;
				}
				Debug.Log("Loaded Game: " + saveGame.savegameName);
				return saveGame;
			}
			Debug.Log(gameToLoad + " does not exist!");
			return null;
		}

		private const int SAVE_MAGIC = 0x56415355;

		private const int SAVE_VERSION = 1;

		private enum ValueKind : byte
		{
			Null,
			Primitive,
			String,
			Enum,
			Vector2,
			Vector3,
			Vector4,
			Quaternion,
			Color,
			Array,
			List,
			Dictionary,
			Object
		}

		private static void WriteValue(BinaryWriter writer, object value)
		{
			if (value == null)
			{
				writer.Write((byte)ValueKind.Null);
				return;
			}
			Type type = value.GetType();
			if (value is string text)
			{
				writer.Write((byte)ValueKind.String);
				writer.Write(text);
			}
			else if (type.IsEnum)
			{
				writer.Write((byte)ValueKind.Enum);
				writer.Write(type.AssemblyQualifiedName);
				writer.Write(Convert.ToInt64(value));
			}
			else if (type.IsPrimitive || value is decimal)
			{
				writer.Write((byte)ValueKind.Primitive);
				writer.Write((byte)Type.GetTypeCode(type));
				WritePrimitive(writer, value);
			}
			else if (value is Vector2 v2)
			{
				writer.Write((byte)ValueKind.Vector2);
				writer.Write(v2.x);
				writer.Write(v2.y);
			}
			else if (value is Vector3 v3)
			{
				writer.Write((byte)ValueKind.Vector3);
				writer.Write(v3.x);
				writer.Write(v3.y);
				writer.Write(v3.z);
			}
			else if (value is Vector4 v4)
			{
				writer.Write((byte)ValueKind.Vector4);
				writer.Write(v4.x);
				writer.Write(v4.y);
				writer.Write(v4.z);
				writer.Write(v4.w);
			}
			else if (value is Quaternion q)
			{
				writer.Write((byte)ValueKind.Quaternion);
				writer.Write(q.x);
				writer.Write(q.y);
				writer.Write(q.z);
				writer.Write(q.w);
			}
			else if (value is Color c)
			{
				writer.Write((byte)ValueKind.Color);
				writer.Write(c.r);
				writer.Write(c.g);
				writer.Write(c.b);
				writer.Write(c.a);
			}
			else if (value is Array array)
			{
				writer.Write((byte)ValueKind.Array);
				writer.Write(type.GetElementType().AssemblyQualifiedName);
				writer.Write(array.Length);
				foreach (object item in array)
				{
					WriteValue(writer, item);
				}
			}
			else if (value is IDictionary dictionary)
			{
				writer.Write((byte)ValueKind.Dictionary);
				writer.Write(type.AssemblyQualifiedName);
				writer.Write(dictionary.Count);
				foreach (DictionaryEntry entry in dictionary)
				{
					WriteValue(writer, entry.Key);
					WriteValue(writer, entry.Value);
				}
			}
			else if (value is IList list)
			{
				writer.Write((byte)ValueKind.List);
				writer.Write(type.AssemblyQualifiedName);
				writer.Write(list.Count);
				foreach (object item in list)
				{
					WriteValue(writer, item);
				}
			}
			else
			{
				if (!type.IsSerializable)
				{
					throw new InvalidOperationException("Type " + type.FullName + " is not marked as serializable.");
				}
				writer.Write((byte)ValueKind.Object);
				writer.Write(type.AssemblyQualifiedName);
				List<FieldInfo> fields = GetSerializableFields(type);
				writer.Write(fields.Count);
				foreach (FieldInfo field in fields)
				{
					writer.Write(field.DeclaringType.FullName + "." + field.Name);
					WriteValue(writer, field.GetValue(value));
				}
			}
		}

		private static object ReadValue(BinaryReader reader)
		{
			switch ((ValueKind)reader.ReadByte())
			{
			case ValueKind.Null:
				return null;
			case ValueKind.String:
				return reader.ReadString();
			case ValueKind.Enum:
				return Enum.ToObject(ResolveType(reader.ReadString()), reader.ReadInt64());
			case ValueKind.Primitive:
				return ReadPrimitive(reader, (TypeCode)reader.ReadByte());
			case ValueKind.Vector2:
				return new Vector2(reader.ReadSingle(), reader.ReadSingle());
			case ValueKind.Vector3:
				return new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
			case ValueKind.Vector4:
				return new Vector4(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
			case ValueKind.Quaternion:
				return new Quaternion(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
			case ValueKind.Color:
				return new Color(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
			case ValueKind.Array:
			{
				Type elementType = ResolveType(reader.ReadString());
				Array array = Array.CreateInstance(elementType, reader.ReadInt32());
				for (int i = 0; i < array.Length; i++)
				{
					array.SetValue(ReadValue(reader), i);
				}
				return array;
			}
			case ValueKind.List:
			{
				IList list = (IList)Activator.CreateInstance(ResolveType(reader.ReadString()));
				int count = reader.ReadInt32();
				for (int i = 0; i < count; i++)
				{
					list.Add(ReadValue(reader));
				}
				return list;
			}
			case ValueKind.Dictionary:
			{
				IDictionary dictionary = (IDictionary)Activator.CreateInstance(ResolveType(reader.ReadString()));
				int count = reader.ReadInt32();
				for (int i = 0; i < count; i++)
				{
					object key = ReadValue(reader);
					dictionary[key] = ReadValue(reader);
				}
				return dictionary;
			}
			case ValueKind.Object:
			{
				Type type = ResolveType(reader.ReadString());
				object obj = Activator.CreateInstance(type, true);
				Dictionary<string, FieldInfo> fields = new Dictionary<string, FieldInfo>();
				foreach (FieldInfo field in GetSerializableFields(type))
				{
					fields[field.DeclaringType.FullName + "." + field.Name] = field;
				}
				int count = reader.ReadInt32();
				for (int i = 0; i < count; i++)
				{
					string name = reader.ReadString();
					object value = ReadValue(reader);
					if (fields.TryGetValue(name, out FieldInfo field))
					{
						field.SetValue(obj, value);
					}
				}
				return obj;
			}
			default:
				throw new InvalidDataException("Corrupt save game data.");
			}
		}

		private static List<FieldInfo> GetSerializableFields(Type type)
		{
			List<FieldInfo> list = new List<FieldInfo>();
			for (Type t = type; t != null && t != typeof(object); t = t.BaseType)
			{
				foreach (FieldInfo field in t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
				{
					if (!field.IsNotSerialized)
					{
						list.Add(field);
					}
				}
			}
			return list;
		}

		private static Type ResolveType(string name)
		{
			Type type = Type.GetType(name, false);
			if (type == null)
			{
				throw new InvalidDataException("Unable to resolve type " + name + ".");
			}
			return type;
		}

		private static void WritePrimitive(BinaryWriter writer, object value)
		{
			switch (Type.GetTypeCode(value.GetType()))
			{
			case TypeCode.Boolean:
				writer.Write((bool)value);
				break;
			case TypeCode.Char:
				writer.Write((ushort)(char)value);
				break;
			case TypeCode.SByte:
				writer.Write((sbyte)value);
				break;
			case TypeCode.Byte:
				writer.Write((byte)value);
				break;
			case TypeCode.Int16:
				writer.Write((short)value);
				break;
			case TypeCode.UInt16:
				writer.Write((ushort)value);
				break;
			case TypeCode.Int32:
				writer.Write((int)value);
				break;
			case TypeCode.UInt32:
				writer.Write((uint)value);
				break;
			case TypeCode.Int64:
				writer.Write((long)value);
				break;
			case TypeCode.UInt64:
				writer.Write((ulong)value);
				break;
			case TypeCode.Single:
				writer.Write((float)value);
				break;
			case TypeCode.Double:
				writer.Write((double)value);
				break;
			case TypeCode.Decimal:
				writer.Write((decimal)value);
				break;
			default:
				throw new InvalidOperationException("Unsupported primitive type " + value.GetType().FullName + ".");
			}
		}

		private static object ReadPrimitive(BinaryReader reader, TypeCode typeCode)
		{
			switch (typeCode)
			{
			case TypeCode.Boolean:
				return reader.ReadBoolean();
			case TypeCode.Char:
				return (char)reader.ReadUInt16();
			case TypeCode.SByte:
				return reader.ReadSByte();
			case TypeCode.Byte:
				return reader.ReadByte();
			case TypeCode.Int16:
				return reader.ReadInt16();
			case TypeCode.UInt16:
				return reader.ReadUInt16();
			case TypeCode.Int32:
				return reader.ReadInt32();
			case TypeCode.UInt32:
				return reader.ReadUInt32();
			case TypeCode.Int64:
				return reader.ReadInt64();
			case TypeCode.UInt64:
				return reader.ReadUInt64();
			case TypeCode.Single:
				return reader.ReadSingle();
			case TypeCode.Double:
				return reader.ReadDouble();
			case TypeCode.Decimal:
				return reader.ReadDecimal();
			default:
				throw new InvalidDataException("Unsupported primitive type code " + typeCode + ".");
			}
		}

		private static void CheckPath(string path)
		{
			try
			{
				if (!Directory.Exists(path))
				{
					Directory.CreateDirectory(path);
					Debug.Log("The directory was created successfully at " + path);
				}
			}
			catch (Exception ex)
			{
				Debug.Log("The process failed: " + ex.ToString());
			}
			finally
			{
			}
		}
	}
}
