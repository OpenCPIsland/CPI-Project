using UnityEngine;

namespace DanceContest
{
	public class mg_dc_Clock
	{
		private const float MAX_DRIFT = 0.1f;

		private const float CORRECTION = 4f;

		private const float START_TIMEOUT = 2f;

		private AudioSource m_source;

		private float m_wait;

		public float Time
		{
			get;
			private set;
		}

		public void Start(AudioSource _source)
		{
			m_source = _source;
			m_wait = 0f;
			Time = 0f;
		}

		public void Tick(float _deltaTime)
		{
			if (m_source.clip == null || !m_source.isPlaying)
			{
				Time += _deltaTime;
				return;
			}
			int timeSamples = m_source.timeSamples;
			if (timeSamples == 0 && Time == 0f && m_wait < START_TIMEOUT)
			{
				m_wait += _deltaTime;
				return;
			}
			float num = (float)timeSamples / m_source.clip.frequency;
			float num2 = Time + _deltaTime;
			float num3 = num - num2;
			if (timeSamples > 0)
			{
				num2 = (Mathf.Abs(num3) > MAX_DRIFT) ? num : (num2 + num3 * Mathf.Min(1f, _deltaTime * CORRECTION));
			}
			Time = Mathf.Max(Time, num2);
		}
	}
}
