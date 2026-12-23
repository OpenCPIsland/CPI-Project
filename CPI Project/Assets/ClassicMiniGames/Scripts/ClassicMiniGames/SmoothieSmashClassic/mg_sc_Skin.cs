using UnityEngine;
using UnityEngine.UI;

namespace SmoothieSmashClassic
{
	public class mg_sc_Skin : MonoBehaviour
	{
		public Image[] Images;

		public void SetColor(Color _color)
		{
			foreach (Image image in Images)
			{
				image.color = _color;
			}
		}
	}
}
