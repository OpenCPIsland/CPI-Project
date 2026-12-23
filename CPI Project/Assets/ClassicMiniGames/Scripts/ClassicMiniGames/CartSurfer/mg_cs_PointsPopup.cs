using UnityEngine;

namespace CartSurfer
{
	public class mg_cs_PointsPopup : MonoBehaviour
	{
		public mg_cs_Anim Anim;

		public mg_cs_Label Label;

		public void Show(int _points)
		{
			if (_points <= 0)
			{
				return;
			}
			Label.SetText(_points.ToString());
			base.gameObject.SetActive(true);
			Anim.Play();
		}

		public void Hide()
		{
			base.gameObject.SetActive(false);
		}

		public void Step()
		{
			if (!base.gameObject.activeSelf)
			{
				return;
			}
			if (Anim.IsLast)
			{
				Hide();
				return;
			}
			Anim.Step();
		}
	}
}
