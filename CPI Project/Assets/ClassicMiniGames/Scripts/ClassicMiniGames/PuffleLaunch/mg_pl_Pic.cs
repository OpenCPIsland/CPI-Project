using UnityEngine;
using UnityEngine.UI;

namespace PuffleLaunch
{
	public class mg_pl_Pic : MonoBehaviour
	{
		public Image Image;

		public mg_pl_Tone Tone;

		public void Paint(Color _color)
		{
			if (!base.gameObject.activeSelf)
			{
				return;
			}
			if (Tone != null)
			{
				_color *= Tone.Color;
			}
			if (Image.color != _color)
			{
				Image.color = _color;
			}
		}
	}
}
