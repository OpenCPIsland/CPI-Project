using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace AquaGrabber
{
	internal sealed class mg_ag_Assets
	{
		public mg_ag_ScreenAssets Screen;

		public Color PenguinColor = new Color(0f, 0.2f, 0.4f, 1f);

		private const int FONT_SAMPLING = 90;

		private const int FONT_PADDING = 16;

		private const int FONT_ATLAS = 1024;

		private static readonly Dictionary<string, string> FONT_FILES = new Dictionary<string, string> { { "cpMyriadProItal", "StopwatchItalic" } };

		private readonly Dictionary<string, TMP_FontAsset> m_fonts = new Dictionary<string, TMP_FontAsset>();

		private readonly Dictionary<int, Material> m_addMaterials = new Dictionary<int, Material>();

		private Material m_addBase;

		private bool m_addLoaded;

		public Material AddMaterial(Color _add)
		{
			int r = Mathf.Clamp(Mathf.RoundToInt(_add.r * 255f), 0, 255);
			int g = Mathf.Clamp(Mathf.RoundToInt(_add.g * 255f), 0, 255);
			int b = Mathf.Clamp(Mathf.RoundToInt(_add.b * 255f), 0, 255);
			int a = Mathf.Clamp(Mathf.RoundToInt(_add.a * 255f), 0, 255);
			if ((r | g | b | a) == 0)
			{
				return null;
			}
			if (!m_addLoaded)
			{
				m_addLoaded = true;
				m_addBase = Resources.Load<Material>(mg_ag_Constants.ADD_MATERIAL);
			}
			if (m_addBase == null)
			{
				return null;
			}
			int key = (r << 24) | (g << 16) | (b << 8) | a;
			Material value;
			if (!m_addMaterials.TryGetValue(key, out value))
			{
				value = new Material(m_addBase);
				value.SetColor("_AddColor", new Color(r / 255f, g / 255f, b / 255f, a / 255f));
				m_addMaterials[key] = value;
			}
			return value;
		}

		public TMP_FontAsset GetFont(string _name)
		{
			TMP_FontAsset fallback = (Screen != null) ? Screen.GetFont(_name) : null;
			if (string.IsNullOrEmpty(_name))
			{
				return fallback;
			}
			TMP_FontAsset value;
			if (m_fonts.TryGetValue(_name, out value))
			{
				return value ?? fallback;
			}
			string file;
			if (!FONT_FILES.TryGetValue(_name, out file))
			{
				file = _name;
			}
			Font font = Resources.Load<Font>(mg_ag_Constants.FONT_ROOT + file);
			if (font != null)
			{
				value = TMP_FontAsset.CreateFontAsset(font, FONT_SAMPLING, FONT_PADDING, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, FONT_ATLAS, FONT_ATLAS);
				if (value != null && fallback != null)
				{
					value.fallbackFontAssetTable = new List<TMP_FontAsset> { fallback };
				}
			}
			m_fonts[_name] = value;
			return value ?? fallback;
		}
	}
}
