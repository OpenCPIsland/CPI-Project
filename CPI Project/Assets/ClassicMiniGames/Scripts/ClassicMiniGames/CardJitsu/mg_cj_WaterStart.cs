using TMPro;
using UnityEngine;

namespace CardJitsu
{
	public class mg_cj_WaterStart : MonoBehaviour
	{
		public TextMeshProUGUI Number;

		public mg_cj_Clip Spinner;

		private float m_time;

		public bool IsDone
		{
			get
			{
				return m_time <= 0f;
			}
		}

		public void Begin(mg_cj_Audio _audio, float _seconds)
		{
			m_time = _seconds;
			Spinner.Init(_audio);
			Spinner.Begin();
			base.gameObject.SetActive(true);
			Refresh();
		}

		public void Tick(float _deltaTime)
		{
			m_time -= _deltaTime;
			Refresh();
			base.gameObject.SetActive(!IsDone);
		}

		public void TickFrame()
		{
			if (!IsDone)
			{
				Spinner.Tick();
			}
		}

		private void Refresh()
		{
			Number.text = Mathf.Max(1, Mathf.CeilToInt(m_time)).ToString();
		}
	}
}
