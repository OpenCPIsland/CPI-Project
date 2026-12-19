using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public static class Watermarks
	{
		private static readonly Dictionary<Fsm, Texture> watermarkTextureLookup = new Dictionary<Fsm, Texture>();

		private static Fsm lastWatermarkFsm;

		private static Texture lastWatermark;

		public static string GetLabel(PlayMakerFSM fsmComponent, string defaultLabel = "No Watermark")
		{
			if (fsmComponent == null || string.IsNullOrEmpty(fsmComponent.Fsm.Watermark))
			{
				return defaultLabel;
			}
			return fsmComponent.Fsm.Watermark;
		}

		public static Texture Set(Fsm fsm, string textureName)
		{
			fsm.Watermark = textureName;
			watermarkTextureLookup.Remove(fsm);
			lastWatermarkFsm = null;
			return Get(fsm);
		}

		public static Texture Get(Fsm fsm)
		{
			if (lastWatermarkFsm == fsm)
			{
				return lastWatermark;
			}
			if (fsm == null || string.IsNullOrEmpty(fsm.Watermark))
			{
				return null;
			}
			watermarkTextureLookup.TryGetValue(fsm, out var value);
			if (value != null)
			{
				lastWatermarkFsm = fsm;
				lastWatermark = value;
				return value;
			}
			value = Load(fsm.Watermark);
			lastWatermarkFsm = fsm;
			lastWatermark = value;
			watermarkTextureLookup.Remove(fsm);
			watermarkTextureLookup.Add(fsm, value);
			return value;
		}

		public static Texture Load(string name)
		{
			string text = Path.Combine(PlayMakerPaths.WatermarksPath, name);
			Texture texture = (Texture)AssetDatabase.LoadMainAssetAtPath(text);
			if (texture == null)
			{
				Debug.LogError(Strings.Error_Failed_to_load_texture__ + text);
			}
			return texture;
		}

		public static string[] GetNames()
		{
			string watermarksFullPath = PlayMakerPaths.WatermarksFullPath;
			if (!Directory.Exists(watermarksFullPath))
			{
				return new string[0];
			}
			string[] files = Files.GetFiles(watermarksFullPath, "*.png|*.jpg|*.jpeg");
			for (int i = 0; i < files.Length; i++)
			{
				files[i] = Path.GetFileName(files[i]);
			}
			return files;
		}

		[Localizable(false)]
		public static Texture[] GetTextures(bool showProgress = true)
		{
			List<Texture> list = new List<Texture>();
			if (!FsmEditorSettings.EnableWatermarks)
			{
				return list.ToArray();
			}
			string watermarksPath = PlayMakerPaths.WatermarksPath;
			if (!Directory.Exists(watermarksPath))
			{
				Debug.LogError("Could not find Watermarks directory!\nDisabling watermarks...");
				FsmEditorSettings.EnableWatermarks = false;
				return list.ToArray();
			}
			string[] files = Files.GetFiles(watermarksPath, "*.png|*.jpg|*.jpeg");
			if (files == null || files.Length == 0)
			{
				Debug.LogError("Could not find Watermarks!\nDisabling watermarks...");
				FsmEditorSettings.EnableWatermarks = false;
				return list.ToArray();
			}
			int num = 0;
			float num2 = files.Length;
			string[] array = files;
			foreach (string obj in array)
			{
				if (showProgress)
				{
					EditorUtility.DisplayProgressBar(Strings.ProductName, Strings.Label_Loading_Watermark_Textures___, (float)num++ / num2);
				}
				Texture item = (Texture)AssetDatabase.LoadMainAssetAtPath(obj.Replace(Application.dataPath, "Assets"));
				list.Add(item);
			}
			if (showProgress)
			{
				EditorUtility.ClearProgressBar();
			}
			return list.ToArray();
		}
	}
}
