using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	[Localizable(false)]
	public class Files
	{
		private const string EmbeddedTexturesArchive = "PlayMakerEditorTextures";

		private static Dictionary<string, byte[]> embeddedTextures;

		private static List<string> scriptList;

		private static string[] scriptPopupNames;

		private static Dictionary<string, byte[]> EmbeddedTextures => embeddedTextures ?? (embeddedTextures = LoadEmbeddedTextures());

		public static List<string> ScriptList
		{
			get
			{
				if (scriptList == null)
				{
					BuildScriptList();
				}
				return scriptList;
			}
		}

		public static string[] ScriptPopupNames
		{
			get
			{
				if (scriptList == null)
				{
					BuildScriptList();
				}
				return scriptPopupNames;
			}
		}

		public static Texture2D LoadTexture(string resourceName, int width, int height, FilterMode filterMode = FilterMode.Bilinear)
		{
			if (EditorGUIUtility.pixelsPerPoint > 1f)
			{
				resourceName += "@2x";
				width *= 2;
				height *= 2;
			}
			return LoadEmbeddedTexture(resourceName, width, height, filterMode);
		}

		public static Texture2D LoadEmbeddedTexture(string resourceName, int width, int height, FilterMode filterMode = FilterMode.Bilinear)
		{
			bool useTheme = FsmEditorSettings.UseTheme;
			string selectedThemeFileName = FsmEditorSettings.SelectedThemeFileName;
			List<string> list = new List<string>();
			if (FsmEditorStyles.UsingProSkin())
			{
				if (useTheme)
				{
					list.Add("d_" + resourceName + "_" + selectedThemeFileName);
				}
				list.Add("d_" + resourceName);
			}
			if (useTheme)
			{
				list.Add(resourceName + "_" + selectedThemeFileName);
			}
			list.Add(resourceName);
			Texture2D texture2D = null;
			foreach (string item in list)
			{
				texture2D = TryLoadEmbeddedTexture(item, width, height, filterMode);
				if (texture2D != null)
				{
					break;
				}
			}
			if (texture2D == null)
			{
				Debug.Log(Strings.Could_not_load_resource + resourceName);
				if (!resourceName.EndsWith("@2x"))
				{
					texture2D = new Texture2D(width, height);
				}
			}
			return texture2D;
		}

		private static Texture2D TryLoadEmbeddedTexture(string resourceName, int width, int height, FilterMode filterMode = FilterMode.Bilinear)
		{
			if (!EmbeddedTextures.TryGetValue(resourceName, out byte[] value))
			{
				return null;
			}
			Texture2D texture2D = new Texture2D(width, height, TextureFormat.ARGB32, mipChain: false);
			texture2D.LoadImage(value);
			texture2D.hideFlags = HideFlags.HideAndDontSave;
			texture2D.filterMode = filterMode;
			return texture2D;
		}

		private static Dictionary<string, byte[]> LoadEmbeddedTextures()
		{
			Dictionary<string, byte[]> dictionary = new Dictionary<string, byte[]>();
			TextAsset textAsset = Resources.Load<TextAsset>(EmbeddedTexturesArchive);
			if (textAsset == null)
			{
				Debug.LogError("PlayMaker: Could not load " + EmbeddedTexturesArchive);
				return dictionary;
			}
			using (BinaryReader binaryReader = new BinaryReader(new MemoryStream(textAsset.bytes)))
			{
				int num = binaryReader.ReadInt32();
				for (int i = 0; i < num; i++)
				{
					string key = binaryReader.ReadString();
					int count = binaryReader.ReadInt32();
					dictionary[key] = binaryReader.ReadBytes(count);
				}
			}
			Resources.UnloadAsset(textAsset);
			return dictionary;
		}

		public static void LoadAllTemplates()
		{
			string[] array = AssetDatabase.FindAssets("t:FsmTemplate");
			for (int i = 0; i < array.Length; i++)
			{
				AssetDatabase.LoadAssetAtPath<FsmTemplate>(AssetDatabase.GUIDToAssetPath(array[i]));
			}
		}

		public static void LoadAllAssetsOfType(string type)
		{
			if (!string.IsNullOrEmpty(type))
			{
				string[] array = AssetDatabase.FindAssets("t:" + type);
				for (int i = 0; i < array.Length; i++)
				{
					AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath(array[i]), ReflectionUtils.GetGlobalType(type));
				}
			}
		}

		public static string[] GetFiles(string path, string searchPattern, SearchOption searchOption = SearchOption.TopDirectoryOnly)
		{
			string[] array = searchPattern.Split('|');
			List<string> list = new List<string>();
			string[] array2 = array;
			foreach (string searchPattern2 in array2)
			{
				list.AddRange(Directory.GetFiles(path, searchPattern2, searchOption));
			}
			list.Sort();
			return list.ToArray();
		}

		public static bool CreateFilePath(string fullFileName)
		{
			string directoryName = Path.GetDirectoryName(fullFileName);
			if (string.IsNullOrEmpty(directoryName))
			{
				Debug.LogError(string.Format(Strings.Error_Invalid_path__, fullFileName));
				return false;
			}
			try
			{
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
			}
			catch (Exception)
			{
				Debug.LogError(string.Format(Strings.Error_Could_not_create_directory__, directoryName));
				return false;
			}
			return true;
		}

		public static string GetFsmSavePath(Fsm fsm)
		{
			if (fsm == null)
			{
				return "";
			}
			if ((bool)fsm.UsedInTemplate)
			{
				return "Template." + fsm.UsedInTemplate.name;
			}
			string text = fsm.OwnerName + "." + Labels.GetFsmLabel(fsm);
			if (FsmPrefabs.IsPrefab(fsm))
			{
				return "Prefab." + text;
			}
			return ((fsm.GameObject != null && fsm.GameObject.scene.name != null) ? fsm.GameObject.scene.name.Replace(".unity", "").Replace("Assets/", "").Replace("/", ".") : "") + "." + text;
		}

		public static void BuildScriptList()
		{
			scriptList = new List<string>();
			foreach (Type type in TypeCache.GetTypesDerivedFrom<UnityEngine.Component>())
			{
				if (type.IsVisible && ShowScriptInMenu(type))
				{
					scriptList.Add(type.FullName);
				}
			}
			scriptList.Sort();
			List<string> list = new List<string> { Strings.Label_None };
			foreach (string script in ScriptList)
			{
				if (!script.Contains('.'))
				{
					list.Add("No Namespace/" + script);
				}
				else
				{
					list.Add(script.Replace('.', '/'));
				}
			}
			scriptPopupNames = list.ToArray();
		}

		private static bool ShowScriptInMenu(Type type)
		{
			if (type.IsSubclassOf(typeof(UnityEngine.Component)) && !type.IsSubclassOf(typeof(PlayMakerProxyBase)) && type.IsClass && !type.IsAbstract && type != typeof(Behaviour) && type != typeof(MonoBehaviour) && type != typeof(PlayMakerProxyBase))
			{
				return type != typeof(PlayMakerOnGUI);
			}
			return false;
		}

		public static string GetScriptName(int popupIndex)
		{
			if (popupIndex <= 0 || popupIndex >= ScriptPopupNames.Length)
			{
				return "";
			}
			return ScriptPopupNames[popupIndex].Replace("No Namespace/", "").Replace('/', '.');
		}

		public static List<string> LoadAllPlaymakerPrefabs()
		{
			List<string> prefabsWithFsmComponent = GetPrefabsWithFsmComponent();
			float num = prefabsWithFsmComponent.Count;
			for (int i = 0; i < prefabsWithFsmComponent.Count; i++)
			{
				EditorUtility.DisplayProgressBar("PlayMaker", Strings.Dialog_Loading_FSM_Prefabs, (float)i / num);
				AssetDatabase.LoadAssetAtPath(prefabsWithFsmComponent[i], typeof(GameObject));
			}
			EditorUtility.ClearProgressBar();
			return prefabsWithFsmComponent;
		}

		public static List<string> GetPrefabsWithFsmComponent()
		{
			FileInfo[] files = new DirectoryInfo(Application.dataPath).GetFiles("*.prefab", SearchOption.AllDirectories);
			List<string> list = new List<string>();
			string fsmScriptPath = GetFsmComponentScriptPath();
			float num = files.Length;
			for (int i = 0; i < files.Length; i++)
			{
				FileInfo obj = files[i];
				EditorUtility.DisplayProgressBar("PlayMaker", "Finding prefabs with PlayMakerFSM component...", (float)i / num);
				string text = obj.FullName.Replace('\\', '/').Replace(Application.dataPath, "Assets");
				string[] dependencies = AssetDatabase.GetDependencies(new string[1] { text });
				for (int j = 0; j < dependencies.Length; j++)
				{
					if (dependencies[j] == fsmScriptPath)
					{
						list.Add(text);
						break;
					}
				}
			}
			EditorUtility.ClearProgressBar();
			return list;
		}

		public static string GetFsmComponentScriptPath()
		{
			string text = EditorHacks.FindScriptPath(typeof(PlayMakerFSM));
			return text ?? string.Empty;
		}
	}
}
