using System.Collections.Generic;
using UnityEngine;

namespace DanceContest
{
	public class mg_dc_Dancer : MonoBehaviour
	{
		private const int FIRST_FRAME = 12;

		private const int END_BARS = 2;

		public RectTransform Slot;

		public mg_dc_Dance[] Terrible;

		public mg_dc_Dance[] Bad;

		public mg_dc_Dance[] Ok;

		public mg_dc_Dance[] Great;

		public mg_dc_Dance[] Special;

		public mg_dc_Dance[] Endings;

		public mg_dc_Puffle Puffle;

		public bool HasPuffle
		{
			get;
			set;
		}

		private readonly Dictionary<mg_dc_Dance, mg_dc_Dance> m_dances = new Dictionary<mg_dc_Dance, mg_dc_Dance>();

		private mg_dc_Config m_config;

		private mg_dc_Song m_song;

		private mg_dc_Score m_score;

		private mg_dc_Dance m_dance;

		private mg_dc_ESpecial m_special;

		private Color m_color;

		private float m_frameTime;

		private float m_time;

		private int m_frame;

		private bool m_repeat;

		public void Begin(mg_dc_Config _config, mg_dc_Song _song, mg_dc_Score _score, Color _color)
		{
			m_config = _config;
			m_song = _song;
			m_score = _score;
			m_color = _color;
			m_frameTime = _song.SecondsPerBar / mg_dc_Constants.DANCE_FRAMES;
			m_time = 0f;
			m_special = mg_dc_ESpecial.NONE;
			m_frame = FIRST_FRAME;
			m_repeat = true;
			base.gameObject.SetActive(true);
			SetDance(Pick(Ok));
			Puffle.gameObject.SetActive(false);
			if (HasPuffle)
			{
				Puffle.Show(0);
			}
			ShowFrame();
		}

		public void SetSpecial(mg_dc_ESpecial _special)
		{
			m_special = _special;
		}

		public void Hide()
		{
			base.gameObject.SetActive(false);
		}

		public void Tick(float _time, float _deltaTime)
		{
			if (!base.gameObject.activeSelf)
			{
				return;
			}
			Puffle.Bonus.Tick(_deltaTime);
			if (m_dance.Bonus != null)
			{
				m_dance.Bonus.Tick(_deltaTime);
			}
			if (_time >= m_song.Length)
			{
				return;
			}
			bool flag = false;
			while (_time > m_time + m_frameTime)
			{
				m_time += m_frameTime;
				Advance(_time);
				flag = true;
			}
			if (flag)
			{
				ShowFrame();
			}
		}

		private void Advance(float _time)
		{
			if (m_frame < mg_dc_Constants.DANCE_FRAMES - 1)
			{
				m_frame++;
				return;
			}
			m_frame = 0;
			if (m_repeat)
			{
				m_repeat = false;
				return;
			}
			m_repeat = true;
			NextDance(_time >= m_song.Length - m_song.SecondsPerBar * END_BARS);
		}

		private void NextDance(bool _ending)
		{
			mg_dc_ERating rating = m_score.Rating;
			if (_ending)
			{
				float percent = m_score.Percent;
				SetDance(Endings[(percent < 50f) ? 3 : ((percent < 75f) ? 2 : ((percent <= 99f) ? 1 : 0))]);
			}
			else if (m_special == mg_dc_ESpecial.COMBO_LOST)
			{
				SetDance(Pick(Terrible));
			}
			else if (m_special != mg_dc_ESpecial.NONE)
			{
				SetDance(Special[(int)(m_special - 1)]);
			}
			else
			{
				bool flag = Random.Range(0, 2) == 0;
				switch (rating)
				{
				case mg_dc_ERating.BAD:
					SetDance(Pick(flag ? Terrible : Bad));
					break;
				case mg_dc_ERating.OK:
					SetDance(Pick(flag ? Bad : Ok));
					break;
				default:
					SetDance(Pick(flag ? Ok : Great));
					break;
				}
			}
			DancePuffle(rating, _ending);
			m_special = mg_dc_ESpecial.NONE;
		}

		private void DancePuffle(mg_dc_ERating _rating, bool _ending)
		{
			if (!HasPuffle)
			{
				return;
			}
			if (m_special == mg_dc_ESpecial.PUFFLE_SPIN && !_ending)
			{
				Puffle.gameObject.SetActive(false);
				AddBonus(m_dance.Bonus, m_config.PuffleSpinBonus);
			}
			else if (m_special != mg_dc_ESpecial.NONE)
			{
				Puffle.DanceSpecial();
				AddBonus(Puffle.Bonus, m_config.PuffleSpecialBonus);
			}
			else
			{
				Puffle.Dance(_rating);
				AddBonus(Puffle.Bonus, m_config.PuffleBonus[(int)_rating]);
			}
		}

		private void AddBonus(mg_dc_Popup _popup, int _points)
		{
			_popup.Show("+" + _points);
			m_score.AddBonus(_points);
		}

		private static mg_dc_Dance Pick(mg_dc_Dance[] _dances)
		{
			return _dances[Random.Range(0, _dances.Length)];
		}

		private void SetDance(mg_dc_Dance _prefab)
		{
			if (m_dance != null)
			{
				if (m_dance.Bonus != null)
				{
					m_dance.Bonus.Hide();
				}
				m_dance.gameObject.SetActive(false);
			}
			if (!m_dances.TryGetValue(_prefab, out m_dance))
			{
				m_dance = Instantiate(_prefab, Slot, false);
				m_dances[_prefab] = m_dance;
			}
			m_dance.SetColor(m_color);
			m_dance.gameObject.SetActive(true);
		}

		private void ShowFrame()
		{
			m_dance.Anim.ShowFrame(m_frame);
			if (Puffle.gameObject.activeSelf)
			{
				Puffle.ShowFrame(m_frame, !m_repeat);
			}
		}
	}
}
