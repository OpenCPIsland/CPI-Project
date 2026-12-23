using UnityEngine;
using UnityEngine.UI;

namespace DanceContest
{
	public class mg_dc_Dance : MonoBehaviour
	{
		public mg_dc_Anim Anim;

		public Image[] BodyImages;

		public mg_dc_Popup Bonus;

		public void SetColor(Color _color)
		{
			foreach (Image image in BodyImages)
			{
				_color.a = image.color.a;
				image.color = _color;
			}
		}
	}
}
