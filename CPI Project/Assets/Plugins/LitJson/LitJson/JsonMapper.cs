using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using Unity.Scripting.LifecycleManagement;

namespace LitJson
{
    [NoAutoStaticsCleanup]
    public class JsonMapper
    {
        private static int max_nesting_depth;
        private static IFormatProvider datetime_format;
        private static IDictionary<Type, ExporterFunc> base_exporters_table;
        private static IDictionary<Type, ExporterFunc> custom_exporters_table;
        private static IDictionary<Type, IDictionary<Type, ImporterFunc>> base_importers_table;
        private static IDictionary<Type, IDictionary<Type, ImporterFunc>> custom_importers_table;
        private static IDictionary<Type, ArrayMetadata> array_metadata;
        private static readonly object array_metadata_lock;
        private static IDictionary<Type, IDictionary<Type, MethodInfo>> conv_ops;
        private static readonly object conv_ops_lock;
        private static IDictionary<Type, ObjectMetadata> object_metadata;
        private static readonly object object_metadata_lock;
        private static IDictionary<Type, IList<PropertyMetadata>> type_properties;
        private static readonly object type_properties_lock;
        private static JsonWriter static_writer;
        private static readonly object static_writer_lock;

        static JsonMapper()
        {
            array_metadata_lock = new object();
            conv_ops_lock = new object();
            object_metadata_lock = new object();
            type_properties_lock = new object();
            static_writer_lock = new object();
            max_nesting_depth = 100;
            array_metadata = new Dictionary<Type, ArrayMetadata>();
            conv_ops = new Dictionary<Type, IDictionary<Type, MethodInfo>>();
            object_metadata = new Dictionary<Type, ObjectMetadata>();
            type_properties = new Dictionary<Type, IList<PropertyMetadata>>();
            static_writer = new JsonWriter();
            datetime_format = DateTimeFormatInfo.InvariantInfo;
            base_exporters_table = new Dictionary<Type, ExporterFunc>();
            custom_exporters_table = new Dictionary<Type, ExporterFunc>();
            base_importers_table = new Dictionary<Type, IDictionary<Type, ImporterFunc>>();
            custom_importers_table = new Dictionary<Type, IDictionary<Type, ImporterFunc>>();
            RegisterBaseExporters();
            RegisterBaseImporters();
        }

        private static void AddArrayMetadata(Type type)
        {
            if (array_metadata.ContainsKey(type))
            {
                return;
            }
            ArrayMetadata value = default(ArrayMetadata);
            value.IsArray = type.IsArray;
            if (type.GetInterface("System.Collections.IList") != null)
            {
                value.IsList = true;
            }
            PropertyInfo[] properties = type.GetProperties();
            foreach (PropertyInfo propertyInfo in properties)
            {
                if (!(propertyInfo.Name != "Item"))
                {
                    ParameterInfo[] indexParameters = propertyInfo.GetIndexParameters();
                    if (indexParameters.Length == 1 && indexParameters[0].ParameterType == typeof(int))
                    {
                        value.ElementType = propertyInfo.PropertyType;
                    }
                }
            }
            lock (array_metadata_lock)
            {
                try
                {
                    array_metadata.Add(type, value);
                }
                catch (ArgumentException)
                {
                }
            }
        }

        private static void AddObjectMetadata(Type type)
        {
            if (object_metadata.ContainsKey(type))
            {
                return;
            }
            ObjectMetadata value = default(ObjectMetadata);
            if (type.GetInterface("System.Collections.IDictionary") != null)
            {
                value.IsDictionary = true;
            }
            value.Properties = new Dictionary<string, PropertyMetadata>();
            PropertyInfo[] properties = type.GetProperties();
            foreach (PropertyInfo propertyInfo in properties)
            {
                if (propertyInfo.Name == "Item")
                {
                    ParameterInfo[] indexParameters = propertyInfo.GetIndexParameters();
                    if (indexParameters.Length == 1 && (indexParameters[0].ParameterType == typeof(string) || value.IsDictionary))
                    {
                        value.ElementType = propertyInfo.PropertyType;
                    }
                }
                else
                {
                    PropertyMetadata p_data = default(PropertyMetadata);
                    p_data.Info = propertyInfo;
                    p_data.Type = propertyInfo.PropertyType;
                    ProcessAttributes(ref p_data, propertyInfo);
                    value.Properties.Add(propertyInfo.Name, p_data);
                }
            }
            FieldInfo[] fields = type.GetFields();
            foreach (FieldInfo fieldInfo in fields)
            {
                PropertyMetadata p_data2 = default(PropertyMetadata);
                p_data2.Info = fieldInfo;
                p_data2.IsField = true;
                p_data2.Type = fieldInfo.FieldType;
                ProcessAttributes(ref p_data2, fieldInfo);
                value.Properties.Add(fieldInfo.Name, p_data2);
            }
            lock (object_metadata_lock)
            {
                try
                {
                    object_metadata.Add(type, value);
                }
                catch (ArgumentException)
                {
                }
            }
        }

        private static void AddTypeProperties(Type type)
        {
            if (type_properties.ContainsKey(type))
            {
                return;
            }
            IList<PropertyMetadata> list = new List<PropertyMetadata>();
            PropertyInfo[] properties = type.GetProperties();
            foreach (PropertyInfo propertyInfo in properties)
            {
                if (!(propertyInfo.Name == "Item"))
                {
                    PropertyMetadata p_data = default(PropertyMetadata);
                    p_data.Info = propertyInfo;
                    p_data.IsField = false;
                    ProcessAttributes(ref p_data, propertyInfo);
                    list.Add(p_data);
                }
            }
            FieldInfo[] fields = type.GetFields();
            foreach (FieldInfo info in fields)
            {
                PropertyMetadata p_data2 = default(PropertyMetadata);
                p_data2.Info = info;
                p_data2.IsField = true;
                ProcessAttributes(ref p_data2, info);
                list.Add(p_data2);
            }
            lock (type_properties_lock)
            {
                try
                {
                    type_properties.Add(type, list);
                }
                catch (ArgumentException)
                {
                }
            }
        }

        private static void ProcessAttributes(ref PropertyMetadata p_data, MemberInfo m_info)
        {
            object[] customAttributes = m_info.GetCustomAttributes(true);
            for (int i = 0; i < customAttributes.Length; i++)
            {
                Attribute attribute = (Attribute)customAttributes[i];
                if (attribute is JsonIgnore)
                {
                    JsonIgnore jsonIgnore = (JsonIgnore)attribute;
                    p_data.Ignore = jsonIgnore.Usage;
                }
            }
        }

        private static MethodInfo GetConvOp(Type t1, Type t2)
        {
            lock (conv_ops_lock)
            {
                if (!conv_ops.ContainsKey(t1))
                {
                    conv_ops.Add(t1, new Dictionary<Type, MethodInfo>());
                }
            }
            if (conv_ops[t1].ContainsKey(t2))
            {
                return conv_ops[t1][t2];
            }
            MethodInfo method = t1.GetMethod("op_Implicit", new Type[1]
            {
                t2
            });
            lock (conv_ops_lock)
            {
                try
                {
                    conv_ops[t1].Add(t2, method);
                }
                catch (ArgumentException)
                {
                    return conv_ops[t1][t2];
                }
            }
            return method;
        }

        private static bool TryGetGenericDictionaryTypes(Type t, out Type keyType, out Type valueType)
        {
            keyType = null;
            valueType = null;

            if (t == null)
                return false;

            if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(Dictionary<,>))
            {
                Type[] args = t.GetGenericArguments();
                keyType = args[0];
                valueType = args[1];
                return true;
            }

            Type[] interfaces = t.GetInterfaces();
            for (int i = 0; i < interfaces.Length; i++)
            {
                Type it = interfaces[i];
                if (it.IsGenericType && it.GetGenericTypeDefinition() == typeof(IDictionary<,>))
                {
                    Type[] args = it.GetGenericArguments();
                    keyType = args[0];
                    valueType = args[1];
                    return true;
                }
            }

            return false;
        }

        private static object ConvertDictionaryKey(string keyString, Type keyType)
        {
            if (keyType == typeof(string))
                return keyString;

            if (keyType == typeof(long))
            {
                long v;
                if (long.TryParse(keyString, NumberStyles.Integer, CultureInfo.InvariantCulture, out v))
                    return v;
                return Convert.ToInt64(Convert.ToDouble(keyString, CultureInfo.InvariantCulture));
            }

            if (keyType == typeof(int))
            {
                int v2;
                if (int.TryParse(keyString, NumberStyles.Integer, CultureInfo.InvariantCulture, out v2))
                    return v2;
                return Convert.ToInt32(Convert.ToDouble(keyString, CultureInfo.InvariantCulture));
            }

            if (keyType == typeof(uint))
            {
                uint v3;
                if (uint.TryParse(keyString, NumberStyles.Integer, CultureInfo.InvariantCulture, out v3))
                    return v3;
                return Convert.ToUInt32(Convert.ToDouble(keyString, CultureInfo.InvariantCulture));
            }

            if (keyType == typeof(ulong))
            {
                ulong v4;
                if (ulong.TryParse(keyString, NumberStyles.Integer, CultureInfo.InvariantCulture, out v4))
                    return v4;
                return Convert.ToUInt64(Convert.ToDouble(keyString, CultureInfo.InvariantCulture));
            }

            if (keyType == typeof(short))
            {
                short v5;
                if (short.TryParse(keyString, NumberStyles.Integer, CultureInfo.InvariantCulture, out v5))
                    return v5;
                return Convert.ToInt16(Convert.ToDouble(keyString, CultureInfo.InvariantCulture));
            }

            if (keyType == typeof(ushort))
            {
                ushort v6;
                if (ushort.TryParse(keyString, NumberStyles.Integer, CultureInfo.InvariantCulture, out v6))
                    return v6;
                return Convert.ToUInt16(Convert.ToDouble(keyString, CultureInfo.InvariantCulture));
            }

            if (keyType == typeof(byte))
            {
                byte v7;
                if (byte.TryParse(keyString, NumberStyles.Integer, CultureInfo.InvariantCulture, out v7))
                    return v7;
                return Convert.ToByte(Convert.ToDouble(keyString, CultureInfo.InvariantCulture));
            }

            if (keyType == typeof(sbyte))
            {
                sbyte v8;
                if (sbyte.TryParse(keyString, NumberStyles.Integer, CultureInfo.InvariantCulture, out v8))
                    return v8;
                return Convert.ToSByte(Convert.ToDouble(keyString, CultureInfo.InvariantCulture));
            }

            if (keyType.IsEnum)
            {
                try
                {
                    return Enum.Parse(keyType, keyString, true);
                }
                catch
                {
                    long enumBacking;
                    if (long.TryParse(keyString, NumberStyles.Integer, CultureInfo.InvariantCulture, out enumBacking))
                        return Enum.ToObject(keyType, enumBacking);
                    throw;
                }
            }

            try
            {
                return Convert.ChangeType(keyString, keyType, CultureInfo.InvariantCulture);
            }
            catch
            {
                return keyString;
            }
        }

        private static object ReadValue(Type inst_type, JsonReader reader)
        {
            reader.Read();
            if (reader.Token == JsonToken.ArrayEnd)
            {
                return null;
            }
            Type underlyingType = Nullable.GetUnderlyingType(inst_type);
            Type type = underlyingType ?? inst_type;
            if (reader.Token == JsonToken.Null)
            {
                if (inst_type.IsClass || underlyingType != null)
                {
                    return null;
                }
                throw new JsonException(string.Format("Can't assign null to an instance of type {0}", inst_type));
            }
            if (reader.Token == JsonToken.Double || reader.Token == JsonToken.Int || reader.Token == JsonToken.Long || reader.Token == JsonToken.String || reader.Token == JsonToken.Boolean)
            {
                Type type2 = reader.Value.GetType();
                if (type.IsAssignableFrom(type2))
                {
                    return reader.Value;
                }
                if (custom_importers_table.ContainsKey(type2) && custom_importers_table[type2].ContainsKey(type))
                {
                    ImporterFunc importerFunc = custom_importers_table[type2][type];
                    return importerFunc(reader.Value);
                }
                if (base_importers_table.ContainsKey(type2) && base_importers_table[type2].ContainsKey(type))
                {
                    ImporterFunc importerFunc2 = base_importers_table[type2][type];
                    return importerFunc2(reader.Value);
                }
                if (type.IsEnum)
                {
                    return Enum.ToObject(type, reader.Value);
                }
                MethodInfo convOp = GetConvOp(type, type2);
                if (convOp != null)
                {
                    return convOp.Invoke(null, new object[1]
                    {
                        reader.Value
                    });
                }
                throw new JsonException(string.Format("Can't assign value '{0}' (type {1}) to type {2}", reader.Value, type2, inst_type));
            }
            object obj = null;
            if (reader.Token == JsonToken.ArrayStart)
            {
                if (type.Equals(typeof(object)))
                {
                    type = typeof(List<object>);
                }
                AddArrayMetadata(inst_type);
                ArrayMetadata arrayMetadata = array_metadata[inst_type];
                if (!arrayMetadata.IsArray && !arrayMetadata.IsList)
                {
                    throw new JsonException(string.Format("Type {0} can't act as an array", inst_type));
                }
                IList list;
                Type elementType;
                if (!arrayMetadata.IsArray)
                {
                    list = (IList)Activator.CreateInstance(inst_type);
                    elementType = arrayMetadata.ElementType;
                }
                else
                {
                    list = new ArrayList();
                    elementType = inst_type.GetElementType();
                }
                if (type == typeof(JsonData))
                {
                    ((JsonData)list).SetJsonType(JsonType.Array);
                }
                while (true)
                {
                    object obj2 = ReadValue(elementType, reader);
                    if (obj2 == null && reader.Token == JsonToken.ArrayEnd)
                    {
                        break;
                    }
                    list.Add(obj2);
                }
                if (arrayMetadata.IsArray)
                {
                    int count = list.Count;
                    obj = Array.CreateInstance(elementType, count);
                    for (int i = 0; i < count; i++)
                    {
                        ((Array)obj).SetValue(list[i], i);
                    }
                }
                else
                {
                    obj = list;
                }
            }
            else if (reader.Token == JsonToken.ObjectStart)
            {
                if (type.Equals(typeof(object)))
                {
                    inst_type = typeof(Dictionary<string, object>);
                    type = inst_type;
                }

                AddObjectMetadata(type);
                ObjectMetadata objectMetadata = object_metadata[type];
                obj = Activator.CreateInstance(type);
                if (type == typeof(JsonData))
                {
                    ((JsonData)obj).SetJsonType(JsonType.Object);
                }

                Type dictKeyType;
                Type dictValueType;
                bool isGenericDict = TryGetGenericDictionaryTypes(type, out dictKeyType, out dictValueType);

                while (true)
                {
                    reader.Read();
                    if (reader.Token == JsonToken.ObjectEnd)
                    {
                        break;
                    }

                    string text = reader.Value.ToString();

                    if (objectMetadata.Properties.ContainsKey(text))
                    {
                        PropertyMetadata propertyMetadata = objectMetadata.Properties[text];
                        if ((propertyMetadata.Ignore & JsonIgnoreWhen.Deserializing) > JsonIgnoreWhen.Never)
                        {
                            ReadSkip(reader);
                            continue;
                        }
                        if (propertyMetadata.IsField)
                        {
                            ((FieldInfo)propertyMetadata.Info).SetValue(obj, ReadValue(propertyMetadata.Type, reader));
                            continue;
                        }
                        PropertyInfo propertyInfo = (PropertyInfo)propertyMetadata.Info;
                        if (propertyInfo.CanWrite)
                        {
                            propertyInfo.SetValue(obj, ReadValue(propertyMetadata.Type, reader), null);
                        }
                        else
                        {
                            ReadValue(propertyMetadata.Type, reader);
                        }
                    }
                    else if (!objectMetadata.IsDictionary)
                    {
                        if (!reader.SkipNonMembers)
                        {
                            throw new JsonException(string.Format("The type {0} doesn't have the property '{1}'", inst_type, text));
                        }
                        ReadSkip(reader);
                    }
                    else
                    {
                        object keyObj;
                        if (isGenericDict && dictKeyType != null)
                        {
                            keyObj = ConvertDictionaryKey(text, dictKeyType);
                        }
                        else
                        {
                            keyObj = text;
                        }

                        Type valueT = isGenericDict && dictValueType != null ? dictValueType : objectMetadata.ElementType;
                        ((IDictionary)obj).Add(keyObj, ReadValue(valueT, reader));
                    }
                }
            }
            return obj;
        }

        private static IJsonWrapper ReadValue(WrapperFactory factory, JsonReader reader)
        {
            reader.Read();
            if (reader.Token == JsonToken.ArrayEnd || reader.Token == JsonToken.Null)
            {
                return null;
            }
            IJsonWrapper jsonWrapper = factory();
            if (reader.Token == JsonToken.String)
            {
                jsonWrapper.SetString((string)reader.Value);
                return jsonWrapper;
            }
            if (reader.Token == JsonToken.Double)
            {
                jsonWrapper.SetDouble((double)reader.Value);
                return jsonWrapper;
            }
            if (reader.Token == JsonToken.Int)
            {
                jsonWrapper.SetInt((int)reader.Value);
                return jsonWrapper;
            }
            if (reader.Token == JsonToken.Long)
            {
                jsonWrapper.SetLong((long)reader.Value);
                return jsonWrapper;
            }
            if (reader.Token == JsonToken.Boolean)
            {
                jsonWrapper.SetBoolean((bool)reader.Value);
                return jsonWrapper;
            }
            if (reader.Token == JsonToken.ArrayStart)
            {
                jsonWrapper.SetJsonType(JsonType.Array);
                while (true)
                {
                    IJsonWrapper jsonWrapper2 = ReadValue(factory, reader);
                    if (jsonWrapper2 == null && reader.Token == JsonToken.ArrayEnd)
                    {
                        break;
                    }
                    jsonWrapper.Add(jsonWrapper2);
                }
            }
            else if (reader.Token == JsonToken.ObjectStart)
            {
                jsonWrapper.SetJsonType(JsonType.Object);
                while (true)
                {
                    reader.Read();
                    if (reader.Token == JsonToken.ObjectEnd)
                    {
                        break;
                    }
                    string key = (string)reader.Value;
                    jsonWrapper[key] = ReadValue(factory, reader);
                }
            }
            return jsonWrapper;
        }

        private static void ReadSkip(JsonReader reader)
        {
            ToWrapper(() => new JsonMockWrapper(), reader);
        }

        private static void RegisterBaseExporters()
        {
            base_exporters_table[typeof(byte)] = delegate (object obj, JsonWriter writer)
            {
                writer.Write(Convert.ToInt32((byte)obj));
            };
            base_exporters_table[typeof(char)] = delegate (object obj, JsonWriter writer)
            {
                writer.Write(Convert.ToString((char)obj));
            };
            base_exporters_table[typeof(DateTime)] = delegate (object obj, JsonWriter writer)
            {
                writer.Write(Convert.ToString((DateTime)obj, datetime_format));
            };
            base_exporters_table[typeof(decimal)] = delegate (object obj, JsonWriter writer)
            {
                writer.Write((decimal)obj);
            };
            base_exporters_table[typeof(sbyte)] = delegate (object obj, JsonWriter writer)
            {
                writer.Write(Convert.ToInt32((sbyte)obj));
            };
            base_exporters_table[typeof(short)] = delegate (object obj, JsonWriter writer)
            {
                writer.Write(Convert.ToInt32((short)obj));
            };
            base_exporters_table[typeof(ushort)] = delegate (object obj, JsonWriter writer)
            {
                writer.Write(Convert.ToInt32((ushort)obj));
            };
            base_exporters_table[typeof(uint)] = delegate (object obj, JsonWriter writer)
            {
                writer.Write(Convert.ToUInt64((uint)obj));
            };
            base_exporters_table[typeof(ulong)] = delegate (object obj, JsonWriter writer)
            {
                writer.Write((ulong)obj);
            };
        }

        private static void RegisterBaseImporters()
        {
            ImporterFunc importer = (object input) => Convert.ToByte((int)input);
            RegisterImporter(base_importers_table, typeof(int), typeof(byte), importer);
            importer = ((object input) => Convert.ToUInt64((int)input));
            RegisterImporter(base_importers_table, typeof(int), typeof(ulong), importer);
            importer = ((object input) => Convert.ToSByte((int)input));
            RegisterImporter(base_importers_table, typeof(int), typeof(sbyte), importer);
            importer = ((object input) => Convert.ToInt16((int)input));
            RegisterImporter(base_importers_table, typeof(int), typeof(short), importer);
            importer = ((object input) => Convert.ToUInt16((int)input));
            RegisterImporter(base_importers_table, typeof(int), typeof(ushort), importer);
            importer = ((object input) => Convert.ToUInt32((int)input));
            RegisterImporter(base_importers_table, typeof(int), typeof(uint), importer);
            importer = ((object input) => Convert.ToInt64((int)input));
            RegisterImporter(base_importers_table, typeof(int), typeof(long), importer);
            importer = ((object input) => Convert.ToSingle((int)input));
            RegisterImporter(base_importers_table, typeof(int), typeof(float), importer);
            importer = ((object input) => Convert.ToDouble((int)input));
            RegisterImporter(base_importers_table, typeof(int), typeof(double), importer);
            importer = ((object input) => Convert.ToDecimal((double)input));
            RegisterImporter(base_importers_table, typeof(double), typeof(decimal), importer);
            importer = ((object input) => Convert.ToUInt32((long)input));
            RegisterImporter(base_importers_table, typeof(long), typeof(uint), importer);
            importer = ((object input) => Convert.ToChar((string)input));
            RegisterImporter(base_importers_table, typeof(string), typeof(char), importer);
            importer = ((object input) => Convert.ToDateTime((string)input, datetime_format));
            RegisterImporter(base_importers_table, typeof(string), typeof(DateTime), importer);
        }

        private static void RegisterImporter(IDictionary<Type, IDictionary<Type, ImporterFunc>> table, Type json_type, Type value_type, ImporterFunc importer)
        {
            if (!table.ContainsKey(json_type))
            {
                table.Add(json_type, new Dictionary<Type, ImporterFunc>());
            }
            table[json_type][value_type] = importer;
        }

        private static void WriteValue(object obj, JsonWriter writer, bool writer_is_private, int depth)
        {
            if (depth > max_nesting_depth)
            {
                throw new JsonException(string.Format("Max allowed object depth reached while trying to export from type {0}", obj.GetType()));
            }
            if (obj == null)
            {
                writer.Write(null);
                return;
            }
            if (obj is IJsonWrapper)
            {
                if (writer_is_private)
                {
                    writer.WriteRaw(((IJsonWrapper)obj).ToJson());
                }
                else
                {
                    ((IJsonWrapper)obj).ToJson(writer);
                }
                return;
            }
            if (obj is string)
            {
                writer.Write((string)obj);
                return;
            }
            if (obj is double)
            {
                writer.Write((double)obj);
                return;
            }
            if (obj is int)
            {
                writer.Write((int)obj);
                return;
            }
            if (obj is bool)
            {
                writer.Write((bool)obj);
                return;
            }
            if (obj is long)
            {
                writer.Write((long)obj);
                return;
            }
            if (obj is Array)
            {
                writer.WriteArrayStart();
                IEnumerator enumerator = ((Array)obj).GetEnumerator();
                try
                {
                    while (enumerator.MoveNext())
                    {
                        object current = enumerator.Current;
                        WriteValue(current, writer, writer_is_private, depth + 1);
                    }
                }
                finally
                {
                    IDisposable disposable;
                    if ((disposable = (enumerator as IDisposable)) != null)
                    {
                        disposable.Dispose();
                    }
                }
                writer.WriteArrayEnd();
                return;
            }
            if (obj is IList)
            {
                writer.WriteArrayStart();
                IEnumerator enumerator2 = ((IList)obj).GetEnumerator();
                try
                {
                    while (enumerator2.MoveNext())
                    {
                        object current2 = enumerator2.Current;
                        WriteValue(current2, writer, writer_is_private, depth + 1);
                    }
                }
                finally
                {
                    IDisposable disposable2;
                    if ((disposable2 = (enumerator2 as IDisposable)) != null)
                    {
                        disposable2.Dispose();
                    }
                }
                writer.WriteArrayEnd();
                return;
            }
            if (obj is IDictionary)
            {
                writer.WriteObjectStart();
                IDictionaryEnumerator enumerator3 = ((IDictionary)obj).GetEnumerator();
                try
                {
                    while (enumerator3.MoveNext())
                    {
                        DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator3.Current;
                        writer.WritePropertyName(dictionaryEntry.Key.ToString());
                        WriteValue(dictionaryEntry.Value, writer, writer_is_private, depth + 1);
                    }
                }
                finally
                {
                    IDisposable disposable3;
                    if ((disposable3 = (enumerator3 as IDisposable)) != null)
                    {
                        disposable3.Dispose();
                    }
                }
                writer.WriteObjectEnd();
                return;
            }
            Type type = obj.GetType();
            if (custom_exporters_table.ContainsKey(type))
            {
                ExporterFunc exporterFunc = custom_exporters_table[type];
                exporterFunc(obj, writer);
            }
            else if (base_exporters_table.ContainsKey(type))
            {
                ExporterFunc exporterFunc2 = base_exporters_table[type];
                exporterFunc2(obj, writer);
            }
            else if (obj is Enum)
            {
                Type underlyingType = Enum.GetUnderlyingType(type);
                if (underlyingType == typeof(long) || underlyingType == typeof(uint) || underlyingType == typeof(ulong))
                {
                    writer.Write((ulong)obj);
                }
                else
                {
                    writer.Write((int)obj);
                }
            }
            else
            {
                AddTypeProperties(type);
                IList<PropertyMetadata> list = type_properties[type];
                writer.WriteObjectStart();
                foreach (PropertyMetadata item in list)
                {
                    if ((item.Ignore & JsonIgnoreWhen.Serializing) <= JsonIgnoreWhen.Never)
                    {
                        if (item.IsField)
                        {
                            writer.WritePropertyName(item.Info.Name);
                            WriteValue(((FieldInfo)item.Info).GetValue(obj), writer, writer_is_private, depth + 1);
                        }
                        else
                        {
                            PropertyInfo propertyInfo = (PropertyInfo)item.Info;
                            if (propertyInfo.CanRead)
                            {
                                writer.WritePropertyName(item.Info.Name);
                                WriteValue(propertyInfo.GetValue(obj, null), writer, writer_is_private, depth + 1);
                            }
                        }
                    }
                }
                writer.WriteObjectEnd();
            }
        }

        public static string ToJson(object obj)
        {
            lock (static_writer_lock)
            {
                static_writer.Reset();
                WriteValue(obj, static_writer, true, 0);
                return static_writer.ToString();
            }
        }

        public static void ToJson(object obj, JsonWriter writer)
        {
            WriteValue(obj, writer, false, 0);
        }

        public static JsonData ToObject(JsonReader reader)
        {
            return (JsonData)ToWrapper(() => new JsonData(), reader);
        }

        public static JsonData ToObject(TextReader reader)
        {
            JsonReader reader2 = new JsonReader(reader);
            return (JsonData)ToWrapper(() => new JsonData(), reader2);
        }

        public static JsonData ToObject(string json)
        {
            return (JsonData)ToWrapper(() => new JsonData(), json);
        }

        public static T ToObject<T>(JsonReader reader)
        {
            return (T)ReadValue(typeof(T), reader);
        }

        public static T ToObject<T>(TextReader reader)
        {
            JsonReader reader2 = new JsonReader(reader);
            return (T)ReadValue(typeof(T), reader2);
        }

        public static T ToObject<T>(string json)
        {
            JsonReader reader = new JsonReader(json);
            return (T)ReadValue(typeof(T), reader);
        }

        public static IJsonWrapper ToWrapper(WrapperFactory factory, JsonReader reader)
        {
            return ReadValue(factory, reader);
        }

        public static IJsonWrapper ToWrapper(WrapperFactory factory, string json)
        {
            JsonReader reader = new JsonReader(json);
            return ReadValue(factory, reader);
        }

        public static void RegisterExporter<T>(ExporterFunc<T> exporter)
        {
            ExporterFunc value = delegate (object obj, JsonWriter writer)
            {
                exporter((T)obj, writer);
            };
            custom_exporters_table[typeof(T)] = value;
        }

        public static void RegisterImporter<TJson, TValue>(ImporterFunc<TJson, TValue> importer)
        {
            ImporterFunc importer2 = (object input) => importer((TJson)input);
            RegisterImporter(custom_importers_table, typeof(TJson), typeof(TValue), importer2);
        }

        public static void UnregisterExporters()
        {
            custom_exporters_table.Clear();
        }

        public static void UnregisterImporters()
        {
            custom_importers_table.Clear();
        }
    }
}
