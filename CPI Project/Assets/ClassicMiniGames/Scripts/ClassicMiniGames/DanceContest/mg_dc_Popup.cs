using UnityEngine;

namespace DanceContest
{
	public class mg_dc_Popup : MonoBehaviour
	{
		public mg_dc_Label Label;

		public mg_dc_Anim Anim;

		public float Duration;

		private float m_left;

		public void Show(string _text)
		{
			m_left = Duration;
			base.gameObject.SetActive(true);
			Label.SetText(_text);
			if (Anim != null)
			{
				Anim.Restart();
			}
		}

		public void Hide()
		{
			m_left = 0f;
			base.gameObject.SetActive(false);
		}

		public void Tick(float _deltaTime)
		{
			if (m_left <= 0f)
			{
				return;
			}
			m_left -= _deltaTime;
			if (m_left <= 0f)
			{
				Hide();
			}
			else if (Anim != null)
			{
				Anim.Tick(_deltaTime);
			}
		}
	}
}
