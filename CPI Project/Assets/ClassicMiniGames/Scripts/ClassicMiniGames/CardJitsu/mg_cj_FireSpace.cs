using UnityEngine;
using UnityEngine.UI;

namespace CardJitsu
{
	public class mg_cj_FireSpace : MonoBehaviour
	{
		private const string NORMAL = "normal";

		private const string LOCAL = "local";

		private const string REMOTE = "remote";

		public mg_cj_EFireSpace Type;

		public Vector2 Alone;

		public Vector2 SharedFirst;

		public Vector2 SharedSecond;

		public mg_cj_Clip Clip;

		public Image Tint;

		public Image Area;

		public mg_cj_Button Button;

		public void ShowNormal()
		{
			Show(NORMAL, Color.clear);
		}

		public void ShowLocal(Color _color)
		{
			Show(LOCAL, _color);
		}

		public void ShowRemote(Color _color)
		{
			Show(REMOTE, _color);
		}

		private void Show(string _label, Color _tint)
		{
			Clip.Play(_label);
			Tint.color = _tint;
			Area.raycastTarget = _label == LOCAL;
		}
	}
}
