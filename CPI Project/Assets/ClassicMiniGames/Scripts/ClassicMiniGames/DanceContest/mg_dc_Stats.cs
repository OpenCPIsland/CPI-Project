using UnityEngine;
using UnityEngine.UI;

namespace DanceContest
{
	public class mg_dc_Stats : MonoBehaviour
	{
		public mg_dc_Label Rating;

		public mg_dc_Label[] Results;

		public string[] ResultTokens;

		public Image[] BodyImages;

		public float BodyScale;

		public float BodyLight;

		public mg_dc_Button Button;

		public void Open(mg_dc_Score _score, Color _color)
		{
			base.gameObject.SetActive(true);
			Rating.SetText(mg_dc_Text.Get("menu_singleplayer_rating_" + _score.GetGrade()).ToUpper());
			for (int i = 0; i < Results.Length; i++)
			{
				Results[i].SetText((mg_dc_Text.Get(ResultTokens[i]) + ": " + _score.GetCount((mg_dc_EResult)i)).ToUpper());
			}
			foreach (Image image in BodyImages)
			{
				image.color = new Color(_color.r * BodyScale + BodyLight, _color.g * BodyScale + BodyLight, _color.b * BodyScale + BodyLight, image.color.a);
			}
		}

		public void Close()
		{
			base.gameObject.SetActive(false);
		}
	}
}
