using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CardJitsu
{
	public class mg_cj_FireTimer : MonoBehaviour
	{
		private const string NORMAL = "normal";

		private const string WARNING = "warning";

		public Image Hands;

		public mg_cj_Clip Frame;

		public TextMeshProUGUI Text;

		public TextMeshProUGUI TextOutline;

		public int WarningSeconds = 5;

		private float m_time;

		private int m_seconds;

		private int m_shown;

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
			m_shown = -1;
			m_running = true;
			base.gameObject.SetActive(true);
			Frame.Stop(NORMAL);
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

		public void TickFrame()
		{
			if (m_running)
			{
				Frame.Tick();
			}
		}

		private void Refresh()
		{
			int num = m_seconds - Mathf.FloorToInt(m_time);
			if (num == m_shown)
			{
				return;
			}
			m_shown = num;
			Hands.fillAmount = (float)num / m_seconds;
			Text.text = num.ToString();
			TextOutline.text = Text.text;
			if (num == WarningSeconds)
			{
				Frame.Play(WARNING);
			}
		}
	}
}
