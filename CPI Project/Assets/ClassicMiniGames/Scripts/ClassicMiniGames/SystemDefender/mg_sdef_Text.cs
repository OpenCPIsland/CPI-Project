using System.Collections.Generic;
using DevonLocalization.Core;
using Disney.MobileNetwork;
using TMPro;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace SystemDefender
{
	[AutoStaticsCleanup]
	internal static partial class mg_sdef_Text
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

		public const string TOKEN_PREFIX = "Activity.MiniGames.SystemDefender.";

		public static TMP_Text Template;

		public static TMP_FontAsset Font;

		private static readonly Dictionary<int, TMP_FontAsset> m_fonts = new Dictionary<int, TMP_FontAsset>();

		public static TMP_FontAsset FontFor(int id)
		{
			TMP_FontAsset value;
			if (m_fonts.TryGetValue(id, out value) && value != null)
			{
				return value;
			}
			Font font = LoadFromBundle<Font>("SystemDefender/Fonts/mg_sdef_font_" + id);
			value = (font != null) ? TMP_FontAsset.CreateFontAsset(font) : null;
			if (value != null && Font != null)
			{
				value.fallbackFontAssetTable = new List<TMP_FontAsset>
				{
					Font
				};
			}
			m_fonts[id] = value;
			return value;
		}

		public static void ClearFonts()
		{
			foreach (TMP_FontAsset value in m_fonts.Values)
			{
				if (value != null)
				{
					Object.Destroy(value);
				}
			}
			m_fonts.Clear();
		}

		public static readonly Color YELLOW = new Color(1f, 1f, 0.6f, 1f);

		public static readonly Color PALE = new Color(1f, 1f, 0.549f, 1f);

		public static readonly Color ORANGE = new Color(1f, 0.4f, 0f, 1f);

		public static readonly Color DARK = new Color(0.149f, 0.137f, 0.11f, 1f);

		public static string Get(string id)
		{
			string text = TOKEN_PREFIX + id;
			if (Service.IsSet<Localizer>())
			{
				string tokenTranslation = Service.Get<Localizer>().GetTokenTranslation(text);
				if (!string.IsNullOrEmpty(tokenTranslation) && tokenTranslation != text)
				{
					return tokenTranslation;
				}
			}
			return "";
		}

		public static TMP_Text Create(Transform parent, float x, float y, float w, float h, float size, Color color, int align, bool wrap, int font = 35)
		{
			RectTransform rectTransform = mg_sdef_Clip.Node("txt", parent, x, y);
			rectTransform.sizeDelta = new Vector2(w, h);
			TMP_Text tMP_Text;
			if (Template != null)
			{
				tMP_Text = Object.Instantiate(Template, rectTransform);
				RectTransform rectTransform2 = tMP_Text.rectTransform;
				rectTransform2.anchorMin = Vector2.zero;
				rectTransform2.anchorMax = Vector2.one;
				rectTransform2.pivot = new Vector2(0.5f, 0.5f);
				rectTransform2.offsetMin = Vector2.zero;
				rectTransform2.offsetMax = Vector2.zero;
				rectTransform2.localScale = Vector3.one;
				tMP_Text.gameObject.SetActive(true);
			}
			else
			{
				GameObject gameObject = new GameObject("tmp", typeof(RectTransform));
				gameObject.transform.SetParent(rectTransform, false);
				tMP_Text = gameObject.AddComponent<TextMeshProUGUI>();
				TMP_FontAsset tMP_FontAsset = FontFor(font);
				if (tMP_FontAsset == null)
				{
					tMP_FontAsset = Font;
				}
				if (tMP_FontAsset != null)
				{
					tMP_Text.font = tMP_FontAsset;
				}
				RectTransform rectTransform3 = (RectTransform)gameObject.transform;
				rectTransform3.anchorMin = Vector2.zero;
				rectTransform3.anchorMax = Vector2.one;
				rectTransform3.offsetMin = Vector2.zero;
				rectTransform3.offsetMax = Vector2.zero;
			}
			tMP_Text.raycastTarget = false;
			tMP_Text.fontSize = size;
			tMP_Text.enableAutoSizing = true;
			tMP_Text.fontSizeMax = size;
			tMP_Text.fontSizeMin = size * 0.5f;
			tMP_Text.color = color;
			tMP_Text.textWrappingMode = wrap ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
			tMP_Text.alignment = (align == 2) ? TextAlignmentOptions.Top : ((align == 1) ? TextAlignmentOptions.TopRight : TextAlignmentOptions.TopLeft);
			TMP_FontAsset fontAsset = tMP_Text.font;
			if (fontAsset != null && fontAsset.faceInfo.pointSize > 0f)
			{
				float num = (font == 40) ? (985f / 1024f) : (875f / 1024f);
				float num2 = fontAsset.faceInfo.ascentLine / fontAsset.faceInfo.pointSize;
				float num3 = (num - num2) * size;
				RectTransform rectTransform4 = tMP_Text.rectTransform;
				rectTransform4.offsetMin = new Vector2(rectTransform4.offsetMin.x, rectTransform4.offsetMin.y - num3);
				rectTransform4.offsetMax = new Vector2(rectTransform4.offsetMax.x, rectTransform4.offsetMax.y - num3);
			}
			tMP_Text.overflowMode = TextOverflowModes.Overflow;
			tMP_Text.text = "";
			return tMP_Text;
		}

		public static TMP_Text Field(Transform parent, float tx, float ty, float x0, float y0, float x1, float y1, float size, Color color, int align, bool wrap, string id = null, int font = 35)
		{
			TMP_Text tMP_Text = Create(parent, tx + x0 / 20f + 2f, ty + y0 / 20f + 2f, (x1 - x0) / 20f - 4f, (y1 - y0) / 20f - 4f, size, color, align, wrap, font);
			if (id != null)
			{
				tMP_Text.text = Get(id);
			}
			return tMP_Text;
		}
	}
}
