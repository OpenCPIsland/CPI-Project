using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CardJitsu
{
	public class mg_cj_Clock : MonoBehaviour
	{
		public Image Face;

		public Sprite[] Faces;

		public TextMeshProUGUI Text;

		private float m_time;

		private int m_seconds;

		private bool m_running;

		public bool IsUp
		{
			get
			{
				return m_running && m_time >= m_seconds;
			}
		}

		public void StartTimer(int _seconds)
		{
			m_seconds = _seconds;
			m_time = 0f;
			m_running = true;
			base.gameObject.SetActive(true);
			Refresh();
		}

		public void StopTimer()
		{
			m_running = false;
			base.gameObject.SetActive(false);
		}

		public void Tick(float _deltaTime)
		{
			if (m_running)
			{
				m_time = Mathf.Min(m_seconds, m_time + _deltaTime);
				Refresh();
			}
		}

		private void Refresh()
		{
			int num = Mathf.FloorToInt(m_time);
			Text.text = (m_seconds - num).ToString();
			Face.sprite = Faces[Mathf.Clamp(num * Faces.Length / m_seconds, 0, Faces.Length - 1)];
		}
	}
}
