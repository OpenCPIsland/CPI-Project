using UnityEngine;
using UnityEngine.UI;

namespace IceFishingClassic
{
	public class mg_ifc_Skin : MonoBehaviour
	{
		public Image[] Images;

		public void SetColor(Color _color)
		{
			foreach (Image image in Images)
			{
				if (image != null)
				{
					image.color = _color;
				}
			}
		}
	}
}
