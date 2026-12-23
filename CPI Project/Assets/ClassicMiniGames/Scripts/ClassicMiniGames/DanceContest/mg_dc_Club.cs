using System;
using UnityEngine;

namespace DanceContest
{
	public class mg_dc_Club : MonoBehaviour
	{
		private const string DISCO_IDLE = "Idle";

		private const string DISCO_ON = "On";

		private const string DISCO_OFF = "Off";

		private const int CROWD_CLAPPING = 15;

		private const int CROWD_WILD = 35;

		[Serializable]
		public class Speaker
		{
			public GameObject Idle;

			public mg_dc_Anim[] Ratings;
		}

		public mg_dc_DanceFloor Floor;

		public Speaker[] Speakers;

		public mg_dc_Anim[] Crowds;

		public mg_dc_Dancer Dancer;

		public mg_dc_Lights Lights;

		public mg_dc_Anim DiscoBall;

		private float m_crowdTime;

		private int m_crowd = -1;

		private int m_rating = -1;

		private bool m_dancing;

		public bool Effects
		{
			get;
			private set;
		}

		public void SetEffects(bool _effects)
		{
			Effects = _effects;
			Lights.gameObject.SetActive(_effects);
			if (!_effects)
			{
				Lights.Clear();
			}
		}

		public void SetIdle()
		{
			m_dancing = false;
			m_rating = -1;
			ShowSpeakers();
			ShowCrowd(0);
			Lights.SetIdle();
			if (DiscoBall.Current == DISCO_ON)
			{
				DiscoBall.Play(DISCO_OFF);
			}
		}

		public void SetRating(mg_dc_ERating _rating, int _combo)
		{
			m_dancing = true;
			if (m_rating != (int)_rating)
			{
				m_rating = (int)_rating;
				ShowSpeakers();
			}
			Lights.SetRating(_rating);
			ShowCrowd((_combo > CROWD_WILD) ? 2 : ((_combo > CROWD_CLAPPING) ? 1 : 0));
		}

		public void ShowDiscoBall()
		{
			if (Effects && DiscoBall.Current != DISCO_ON)
			{
				DiscoBall.Play(DISCO_ON);
			}
		}

		public void SetBeat(float _time, float _secondsPerBar, int _level)
		{
			if (!Effects)
			{
				return;
			}
			float num = Mathf.Repeat(_time, _secondsPerBar / 2f) / _secondsPerBar * 2f;
			foreach (Speaker speaker in Speakers)
			{
				if (m_rating >= 0)
				{
					mg_dc_Anim mg_dc_Anim2 = speaker.Ratings[m_rating];
					mg_dc_Anim2.ShowFrame(Mathf.RoundToInt(mg_dc_Anim2.States[0].Frames * num) - 1);
				}
			}
			Lights.SetBeat(Mathf.Repeat(_time, _secondsPerBar * 2f) / _secondsPerBar / 2f, _level);
		}

		public void Tick(float _deltaTime, int _multiplier)
		{
			m_crowdTime += _deltaTime;
			Crowds[m_crowd].Skip(Mathf.FloorToInt(m_crowdTime * mg_dc_Constants.FRAME_RATE));
			DiscoBall.Tick(_deltaTime);
			Floor.Tick(_deltaTime, _multiplier, m_dancing, Effects);
			if (Effects)
			{
				Lights.Tick(_deltaTime);
			}
		}

		private void ShowSpeakers()
		{
			foreach (Speaker speaker in Speakers)
			{
				speaker.Idle.SetActive(m_rating < 0);
				for (int i = 0; i < speaker.Ratings.Length; i++)
				{
					speaker.Ratings[i].gameObject.SetActive(i == m_rating);
				}
			}
		}

		private void ShowCrowd(int _crowd)
		{
			if (m_crowd == _crowd)
			{
				return;
			}
			m_crowd = _crowd;
			for (int i = 0; i < Crowds.Length; i++)
			{
				Crowds[i].gameObject.SetActive(i == _crowd);
			}
		}
	}
}
