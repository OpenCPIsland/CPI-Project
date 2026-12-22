using System;
using DevonLocalization.Core;
using Disney.MobileNetwork;
using TMPro;
using UnityEngine;

namespace PuffleScape
{
	public class mg_ps_Countdown : MonoBehaviour
	{
		private const int SECONDS = 3;

		private const string GO_TOKEN = "levelstart_message_text";

		public TextMeshProUGUI Text;

		private float m_time;

		private bool m_started;

		public event Action Started;

		public bool IsPaused
		{
			get;
			set;
		}

		public bool IsCounting
		{
			get
			{
				return base.gameObject.activeSelf && !m_started;
			}
		}

		public void Begin()
		{
			m_time = 0f;
			m_started = false;
			IsPaused = false;
			Text.text = SECONDS.ToString();
			base.gameObject.SetActive(true);
		}

		public void Stop()
		{
			base.gameObject.SetActive(false);
		}

		private void Update()
		{
			if (IsPaused)
			{
				return;
			}
			m_time += Time.deltaTime;
			if (m_time < SECONDS)
			{
				string text = (SECONDS - Mathf.FloorToInt(m_time)).ToString();
				if (Text.text != text)
				{
					Text.text = text;
				}
				return;
			}
			if (!m_started)
			{
				m_started = true;
				Text.text = Service.Get<Localizer>().GetTokenTranslation(mg_ps_Constants.TOKEN_PREFIX + GO_TOKEN);
				if (Started != null)
				{
					Started();
				}
			}
			if (m_time >= SECONDS + 1)
			{
				Stop();
			}
		}
	}
}
