using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace PuffleRescue
{
	[AutoStaticsCleanup]
	internal static partial class mg_pres_ThemeArt
	{
		private const string BUNDLE = "classicminigames/mg-pufflerescue.sa.unity3d.txt";

		private static T LoadFromBundle<T>(string _path) where T : UnityEngine.Object
		{
			AsyncOperationHandle<IList<IResourceLocation>> locations = Addressables.LoadResourceLocationsAsync(new List<object> { _path, BUNDLE }, Addressables.MergeMode.Intersection, typeof(T));
			IList<IResourceLocation> found = locations.WaitForCompletion();
			T asset = (found != null && found.Count > 0) ? Addressables.LoadAssetAsync<T>(found[0]).WaitForCompletion() : null;
			Addressables.Release(locations);
			return asset;
		}

		private static Sprite[] LoadSpritesFromBundle(string _path)
		{
			AsyncOperationHandle<IList<IResourceLocation>> locations = Addressables.LoadResourceLocationsAsync(new List<object> { _path, BUNDLE }, Addressables.MergeMode.Intersection, typeof(Sprite));
			IList<IResourceLocation> found = locations.WaitForCompletion();
			List<Sprite> sprites = new List<Sprite>();
			if (found != null && found.Count > 0)
			{
				IList<Sprite> list = Addressables.LoadAssetAsync<IList<Sprite>>(found[0]).WaitForCompletion();
				if (list != null)
				{
					foreach (Sprite sprite in list)
					{
						if (sprite != null)
						{
							sprites.Add(sprite);
						}
					}
				}
			}
			Addressables.Release(locations);
			return sprites.ToArray();
		}

		internal class Clip
		{
			public string Name;

			public bool Loop;

			public Sprite[] Sprites;

			public float[] Ends;

			public float Length;

			public int FrameAt(float _time)
			{
				for (int i = 0; i < Ends.Length; i++)
				{
					if (_time < Ends[i])
					{
						return i;
					}
				}
				return Ends.Length - 1;
			}
		}

		private const string ROOT = "PuffleRescue/Themes/";

		private static string m_theme;

		private static readonly Dictionary<string, Clip> m_clips = new Dictionary<string, Clip>();

		private static readonly Dictionary<string, Dictionary<string, Sprite>> m_atlases = new Dictionary<string, Dictionary<string, Sprite>>();

		private static Material m_material;

		internal static string Theme
		{
			get
			{
				return m_theme;
			}
		}

		internal static void Load(string _theme)
		{
			if (m_theme == _theme)
			{
				return;
			}
			Unload();
			m_theme = _theme;
			TextAsset textAsset = LoadFromBundle<TextAsset>(ROOT + _theme + "/mg_pres_" + _theme + "_anims");
			if (textAsset == null)
			{
				Debug.LogWarning("Puffle Rescue: no art manifest for climate " + _theme);
				return;
			}
			string[] array = textAsset.text.Split('\n');
			foreach (string text in array)
			{
				string text2 = text.Trim();
				if (text2.Length == 0 || text2[0] == '#')
				{
					continue;
				}
				string[] array2 = text2.Split(';');
				if (array2.Length < 4)
				{
					continue;
				}
				Dictionary<string, Sprite> dictionary = Atlas(array2[2]);
				Clip clip = new Clip();
				clip.Name = array2[0];
				clip.Loop = array2[1] == "1";
				int num = array2.Length - 3;
				clip.Sprites = new Sprite[num];
				clip.Ends = new float[num];
				float num2 = 0f;
				for (int j = 0; j < num; j++)
				{
					string[] array3 = array2[j + 3].Split(',');
					Sprite value = null;
					if (array3[0] != "-")
					{
						dictionary.TryGetValue(array3[0], out value);
					}
					clip.Sprites[j] = value;
					num2 += (float)int.Parse(array3[1]) / 1000f;
					clip.Ends[j] = num2;
				}
				clip.Length = num2;
				m_clips[clip.Name] = clip;
			}
		}

		internal static void Unload()
		{
			m_clips.Clear();
			m_atlases.Clear();
			m_theme = null;
		}

		private static Dictionary<string, Sprite> Atlas(string _atlas)
		{
			Dictionary<string, Sprite> value;
			if (m_atlases.TryGetValue(_atlas, out value))
			{
				return value;
			}
			value = new Dictionary<string, Sprite>();
			Sprite[] array = LoadSpritesFromBundle(ROOT + m_theme + "/" + _atlas);
			foreach (Sprite sprite in array)
			{
				value[sprite.name] = sprite;
			}
			m_atlases[_atlas] = value;
			return value;
		}

		internal static Clip GetClip(string _name)
		{
			Clip value;
			if (_name != null && m_clips.TryGetValue(_name, out value))
			{
				return value;
			}
			return null;
		}

		internal static bool HasClip(string _name)
		{
			return _name != null && m_clips.ContainsKey(_name);
		}

		internal static float Length(string _name)
		{
			Clip clip = GetClip(_name);
			return (clip != null) ? clip.Length : 0f;
		}

		internal static Sprite GetSprite(string _name)
		{
			Clip clip = GetClip(_name);
			return (clip != null && clip.Sprites.Length > 0) ? clip.Sprites[0] : null;
		}

		internal static Sprite GetUISprite(string _theme, string _name)
		{
			Sprite[] array = LoadSpritesFromBundle(ROOT + _theme + "/mg_pres_" + _theme + "_ui");
			foreach (Sprite sprite in array)
			{
				if (sprite.name == _name)
				{
					return sprite;
				}
			}
			return null;
		}

		internal static void SetMaterial(Material _material)
		{
			m_material = _material;
		}

		internal static mg_pres_SpriteAnim Create(Transform _parent, string _name, int _sortingOrder)
		{
			GameObject gameObject = new GameObject(_name);
			gameObject.transform.SetParent(_parent, false);
			SpriteRenderer spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
			if (m_material != null)
			{
				spriteRenderer.sharedMaterial = m_material;
			}
			spriteRenderer.sortingOrder = _sortingOrder;
			return gameObject.AddComponent<mg_pres_SpriteAnim>();
		}
	}
}
