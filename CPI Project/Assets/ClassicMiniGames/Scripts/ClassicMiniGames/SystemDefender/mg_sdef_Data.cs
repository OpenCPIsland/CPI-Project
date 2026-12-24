using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace SystemDefender
{
	internal static class mg_sdef_Json
	{
		public static object Parse(string s)
		{
			int i = 0;
			return Value(s, ref i);
		}

		private static void Skip(string s, ref int i)
		{
			while (i < s.Length && char.IsWhiteSpace(s[i]))
			{
				i++;
			}
		}

		private static object Value(string s, ref int i)
		{
			Skip(s, ref i);
			char c = s[i];
			if (c == '{')
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				i++;
				Skip(s, ref i);
				if (s[i] == '}')
				{
					i++;
					return dictionary;
				}
				while (true)
				{
					Skip(s, ref i);
					string key = Str(s, ref i);
					Skip(s, ref i);
					i++;
					dictionary[key] = Value(s, ref i);
					Skip(s, ref i);
					if (s[i] == ',')
					{
						i++;
						continue;
					}
					i++;
					return dictionary;
				}
			}
			if (c == '[')
			{
				List<object> list = new List<object>();
				i++;
				Skip(s, ref i);
				if (s[i] == ']')
				{
					i++;
					return list;
				}
				while (true)
				{
					list.Add(Value(s, ref i));
					Skip(s, ref i);
					if (s[i] == ',')
					{
						i++;
						continue;
					}
					i++;
					return list;
				}
			}
			if (c == '"')
			{
				return Str(s, ref i);
			}
			if (string.CompareOrdinal(s, i, "true", 0, 4) == 0)
			{
				i += 4;
				return true;
			}
			if (string.CompareOrdinal(s, i, "false", 0, 5) == 0)
			{
				i += 5;
				return false;
			}
			if (string.CompareOrdinal(s, i, "null", 0, 4) == 0)
			{
				i += 4;
				return null;
			}
			int start = i;
			while (i < s.Length && "+-0123456789.eE".IndexOf(s[i]) >= 0)
			{
				i++;
			}
			return double.Parse(s.Substring(start, i - start), CultureInfo.InvariantCulture);
		}

		private static string Str(string s, ref int i)
		{
			StringBuilder stringBuilder = new StringBuilder();
			i++;
			while (s[i] != '"')
			{
				if (s[i] == '\\')
				{
					i++;
					char c = s[i];
					switch (c)
					{
					case 'n':
						stringBuilder.Append('\n');
						break;
					case 't':
						stringBuilder.Append('\t');
						break;
					case 'r':
						stringBuilder.Append('\r');
						break;
					case 'u':
						stringBuilder.Append((char)int.Parse(s.Substring(i + 1, 4), NumberStyles.HexNumber));
						i += 4;
						break;
					default:
						stringBuilder.Append(c);
						break;
					}
				}
				else
				{
					stringBuilder.Append(s[i]);
				}
				i++;
			}
			i++;
			return stringBuilder.ToString();
		}

		public static float F(object o)
		{
			return (float)(double)o;
		}

		public static int I(object o)
		{
			return (int)(double)o;
		}

		public static List<object> L(object o)
		{
			return (List<object>)o;
		}

		public static Dictionary<string, object> D(object o)
		{
			return (Dictionary<string, object>)o;
		}
	}

	internal struct mg_sdef_SpriteInfo
	{
		public int Atlas;

		public Rect Rect;

		public float X;

		public float Y;

		public float W;

		public float H;
	}

	internal class mg_sdef_Layout
	{
		public List<Vector2> Path = new List<Vector2>();

		public List<Vector2> Drops = new List<Vector2>();

		public List<Vector2> Cells = new List<Vector2>();

		public Vector2 Cpu;

		public bool AltCell;
	}

	internal class mg_sdef_EnemyDef
	{
		public int Type;

		public float Health;

		public float Speed;

		public bool Drop;
	}

	internal class mg_sdef_Element
	{
		public bool IsWave;

		public string Avatar;

		public string LocaleID;

		public int Duration;

		public int Next;

		public int Delay;

		public List<mg_sdef_EnemyDef> Enemies = new List<mg_sdef_EnemyDef>();
	}

	internal class mg_sdef_LevelData
	{
		public int StartEnergy;

		public int EnergyPerKill;

		public int MaxEnergyDrop;

		public List<mg_sdef_Element> Elements = new List<mg_sdef_Element>();
	}

	[AutoStaticsCleanup]
	internal static partial class mg_sdef_Art
	{
		private const string BUNDLE = "classicminigames/mg-systemdefender.sa.unity3d.txt";

		private static T LoadFromBundle<T>(string _path) where T : UnityEngine.Object
		{
			AsyncOperationHandle<IList<IResourceLocation>> locations = Addressables.LoadResourceLocationsAsync(new List<object> { _path, BUNDLE }, Addressables.MergeMode.Intersection, typeof(T));
			IList<IResourceLocation> found = locations.WaitForCompletion();
			T asset = (found != null && found.Count > 0) ? Addressables.LoadAssetAsync<T>(found[0]).WaitForCompletion() : null;
			Addressables.Release(locations);
			return asset;
		}

		private static List<Texture2D> m_atlases;

		private static List<string> m_atlasNames;

		private static List<mg_sdef_SpriteInfo> m_sprites;

		private static Sprite[] m_spriteCache;

		private static Dictionary<string, int[]> m_clips;

		private static Dictionary<string, List<List<float[]>>> m_shots;

		private static Dictionary<int, mg_sdef_Layout> m_layouts;

		private static Dictionary<string, mg_sdef_LevelData> m_levels;

		public static bool Loaded
		{
			get
			{
				return m_sprites != null;
			}
		}

		public static void Load()
		{
			if (Loaded)
			{
				return;
			}
			Dictionary<string, object> dictionary = mg_sdef_Json.D(mg_sdef_Json.Parse(LoadText("mg_sdef_manifest")));
			m_atlases = new List<Texture2D>();
			m_atlasNames = new List<string>();
			foreach (object item in mg_sdef_Json.L(dictionary["atlases"]))
			{
				m_atlasNames.Add((string)item);
				m_atlases.Add(null);
			}
			m_sprites = new List<mg_sdef_SpriteInfo>();
			foreach (object item2 in mg_sdef_Json.L(dictionary["sprites"]))
			{
				List<object> list = mg_sdef_Json.L(item2);
				mg_sdef_SpriteInfo spriteInfo = default(mg_sdef_SpriteInfo);
				spriteInfo.Atlas = mg_sdef_Json.I(list[0]);
				float num = mg_sdef_Json.F(list[1]);
				float num2 = mg_sdef_Json.F(list[2]);
				float num3 = mg_sdef_Json.F(list[3]);
				float num4 = mg_sdef_Json.F(list[4]);
				spriteInfo.Rect = new Rect(num, num2, num3, num4);
				spriteInfo.X = mg_sdef_Json.F(list[5]);
				spriteInfo.Y = mg_sdef_Json.F(list[6]);
				spriteInfo.W = mg_sdef_Json.F(list[7]);
				spriteInfo.H = mg_sdef_Json.F(list[8]);
				m_sprites.Add(spriteInfo);
			}
			m_spriteCache = new Sprite[m_sprites.Count];
			m_clips = new Dictionary<string, int[]>();
			foreach (KeyValuePair<string, object> item3 in mg_sdef_Json.D(dictionary["clips"]))
			{
				List<object> list2 = mg_sdef_Json.L(item3.Value);
				int[] array = new int[list2.Count];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = mg_sdef_Json.I(list2[i]);
				}
				m_clips[item3.Key] = array;
			}
			m_shots = new Dictionary<string, List<List<float[]>>>();
			foreach (KeyValuePair<string, object> item4 in mg_sdef_Json.D(mg_sdef_Json.Parse(LoadText("mg_sdef_shots"))))
			{
				List<List<float[]>> list3 = new List<List<float[]>>();
				foreach (object item5 in mg_sdef_Json.L(item4.Value))
				{
					List<float[]> list4 = new List<float[]>();
					foreach (object item6 in mg_sdef_Json.L(item5))
					{
						List<object> list5 = mg_sdef_Json.L(item6);
						float[] array2 = new float[6];
						for (int j = 0; j < 6; j++)
						{
							array2[j] = mg_sdef_Json.F(list5[j]);
						}
						list4.Add(array2);
					}
					list3.Add(list4);
				}
				m_shots[item4.Key] = list3;
			}
			m_layouts = new Dictionary<int, mg_sdef_Layout>();
			foreach (KeyValuePair<string, object> item7 in mg_sdef_Json.D(mg_sdef_Json.Parse(LoadText("mg_sdef_layouts"))))
			{
				Dictionary<string, object> dictionary2 = mg_sdef_Json.D(item7.Value);
				mg_sdef_Layout layout = new mg_sdef_Layout();
				ReadPoints(dictionary2["wp"], layout.Path);
				ReadPoints(dictionary2["dz"], layout.Drops);
				ReadPoints(dictionary2["dzv"], layout.Cells);
				List<object> list6 = mg_sdef_Json.L(dictionary2["cpu"]);
				layout.Cpu = new Vector2(mg_sdef_Json.F(list6[0]), mg_sdef_Json.F(list6[1]));
				layout.AltCell = mg_sdef_Json.I(dictionary2["dzc"]) == 628;
				m_layouts[int.Parse(item7.Key)] = layout;
			}
			m_levels = new Dictionary<string, mg_sdef_LevelData>();
			foreach (KeyValuePair<string, object> item8 in mg_sdef_Json.D(mg_sdef_Json.Parse(LoadText("mg_sdef_levels"))))
			{
				Dictionary<string, object> dictionary3 = mg_sdef_Json.D(item8.Value);
				mg_sdef_LevelData levelData = new mg_sdef_LevelData();
				levelData.StartEnergy = mg_sdef_Json.I(dictionary3["start"]);
				levelData.EnergyPerKill = mg_sdef_Json.I(dictionary3["kill"]);
				levelData.MaxEnergyDrop = mg_sdef_Json.I(dictionary3["drop"]);
				foreach (object item9 in mg_sdef_Json.L(dictionary3["el"]))
				{
					Dictionary<string, object> dictionary4 = mg_sdef_Json.D(item9);
					mg_sdef_Element element = new mg_sdef_Element();
					element.IsWave = mg_sdef_Json.I(dictionary4["k"]) == 1;
					element.Next = mg_sdef_Json.I(dictionary4["n"]);
					if (element.IsWave)
					{
						element.Delay = mg_sdef_Json.I(dictionary4["w"]);
						foreach (object item10 in mg_sdef_Json.L(dictionary4["e"]))
						{
							List<object> list7 = mg_sdef_Json.L(item10);
							int num6 = mg_sdef_Json.I(list7[0]);
							for (int k = 0; k < num6; k++)
							{
								element.Enemies.Add(new mg_sdef_EnemyDef
								{
									Type = mg_sdef_Json.I(list7[1]),
									Health = mg_sdef_Json.F(list7[2]),
									Speed = mg_sdef_Json.F(list7[3])
								});
							}
						}
						if ((bool)dictionary4["u"] && element.Enemies.Count > 0)
						{
							element.Enemies[element.Enemies.Count - 1].Drop = true;
						}
					}
					else
					{
						element.Avatar = (string)dictionary4["a"];
						element.LocaleID = (string)dictionary4["id"];
						element.Duration = mg_sdef_Json.I(dictionary4["d"]);
					}
					levelData.Elements.Add(element);
				}
				m_levels[item8.Key] = levelData;
			}
		}

		private static void ReadPoints(object o, List<Vector2> list)
		{
			foreach (object item in mg_sdef_Json.L(o))
			{
				List<object> list2 = mg_sdef_Json.L(item);
				list.Add(new Vector2(mg_sdef_Json.F(list2[0]), mg_sdef_Json.F(list2[1])));
			}
		}

		private static string LoadText(string name)
		{
			TextAsset textAsset = LoadFromBundle<TextAsset>("SystemDefender/Atlas/" + name);
			return (textAsset != null) ? textAsset.text : "{}";
		}

		public static void Unload()
		{
			if (m_spriteCache != null)
			{
				foreach (Sprite sprite in m_spriteCache)
				{
					if (sprite != null)
					{
						Object.Destroy(sprite);
					}
				}
			}
			if (m_atlases != null)
			{
				foreach (Texture2D atlase in m_atlases)
				{
					if (atlase != null)
					{
						Resources.UnloadAsset(atlase);
					}
				}
			}
			m_atlases = null;
			m_atlasNames = null;
			m_sprites = null;
			m_spriteCache = null;
			m_clips = null;
			m_shots = null;
			m_layouts = null;
			m_levels = null;
		}

		public static int[] Clip(string tag)
		{
			int[] value;
			if (m_clips != null && m_clips.TryGetValue(tag, out value))
			{
				return value;
			}
			return new int[0];
		}

		public static mg_sdef_SpriteInfo Info(int id)
		{
			return m_sprites[id];
		}

		public static Sprite Sprite(int id)
		{
			if (id < 0 || m_sprites == null || id >= m_sprites.Count)
			{
				return null;
			}
			if (m_spriteCache[id] == null)
			{
				mg_sdef_SpriteInfo spriteInfo = m_sprites[id];
				Texture2D texture2D = m_atlases[spriteInfo.Atlas];
				if (texture2D == null)
				{
					texture2D = LoadFromBundle<Texture2D>("SystemDefender/Atlas/" + m_atlasNames[spriteInfo.Atlas]);
					m_atlases[spriteInfo.Atlas] = texture2D;
					if (texture2D == null)
					{
						return null;
					}
				}
				Rect rect = spriteInfo.Rect;
				rect.y = (float)texture2D.height - rect.y - rect.height;
				m_spriteCache[id] = UnityEngine.Sprite.Create(texture2D, rect, new Vector2(0f, 1f), 100f, 0u, SpriteMeshType.FullRect);
			}
			return m_spriteCache[id];
		}

		public static List<float[]> Shots(string tag, int aimFrame)
		{
			List<List<float[]>> value;
			if (m_shots != null && m_shots.TryGetValue(tag, out value))
			{
				int num = aimFrame - 50;
				if (num >= 0 && num < value.Count)
				{
					return value[num];
				}
			}
			return new List<float[]>();
		}

		public static mg_sdef_Layout Layout(int level)
		{
			int key = (level == 0) ? 6 : level;
			mg_sdef_Layout value;
			if (m_layouts != null && m_layouts.TryGetValue(key, out value))
			{
				return value;
			}
			return null;
		}

		public static mg_sdef_LevelData Level(int level)
		{
			string key = (level == -1) ? "tutorial" : ((level == 0) ? "scenario" : ("level" + level));
			mg_sdef_LevelData value;
			if (m_levels != null && m_levels.TryGetValue(key, out value))
			{
				return value;
			}
			return null;
		}
	}
}
