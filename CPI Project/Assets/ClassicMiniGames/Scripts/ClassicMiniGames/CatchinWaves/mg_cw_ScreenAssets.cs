using TMPro;
using UnityEngine;

namespace CatchinWaves
{
	public class mg_cw_ScreenAssets : MonoBehaviour
	{
		public string[] FontNames;

		public TMP_FontAsset[] Fonts;

		public TMP_FontAsset FallbackFont;

		public GameObject TouchControls;

		public TMP_FontAsset GetFont(string _name)
		{
			if (FontNames != null && Fonts != null)
			{
				for (int i = 0; i < FontNames.Length && i < Fonts.Length; i++)
				{
					if (FontNames[i] == _name && Fonts[i] != null)
					{
						return Fonts[i];
					}
				}
			}
			return FallbackFont;
		}
	}
}
