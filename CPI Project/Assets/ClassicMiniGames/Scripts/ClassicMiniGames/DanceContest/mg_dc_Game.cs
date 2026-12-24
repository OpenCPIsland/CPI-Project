using UnityEngine;

namespace DanceContest
{
	public class mg_dc_Game
	{
		private const int RIVERDANCE_COMBO = 25;

		private const int WORM_COMBO = 50;

		private const int DISCO_COMBO = 75;

		private const int BREAKDANCE_COMBO = 100;

		private readonly mg_dc_ScreenView m_view;

		private readonly mg_dc_Audio m_audio;

		private readonly mg_dc_Input m_input;

		private readonly mg_dc_Clock m_clock = new mg_dc_Clock();

		private mg_dc_Song m_song;

		private float m_time;

		public mg_dc_Score Score
		{
			get;
			private set;
		}

		public bool IsPlaying
		{
			get;
			private set;
		}

		public mg_dc_Game(mg_dc_ScreenView _view, mg_dc_Audio _audio, mg_dc_Input _input)
		{
			m_view = _view;
			m_audio = _audio;
			m_input = _input;
		}

		public void Begin(mg_dc_Song _song, mg_dc_EDifficulty _difficulty, Color _color)
		{
			m_song = _song;
			m_view.Notes.Begin(_song.GetNotes(_difficulty), _song.SecondsPerBeat, m_view.Config.Difficulties[(int)_difficulty].NoteTime);
			Score = new mg_dc_Score(m_view.Config, _difficulty, m_view.Notes.Count);
			m_view.Hud.Clear();
			m_view.Club.Dancer.Begin(m_view.Config, _song, Score, _color);
			m_view.Club.SetRating(mg_dc_ERating.OK, 0);
			m_clock.Start(m_audio.PlaySong(_song));
			m_time = 0f - _song.FirstBeatDelay;
			IsPlaying = true;
		}

		public bool Tick(float _deltaTime)
		{
			m_clock.Tick(_deltaTime);
			m_time = m_clock.Time - m_song.FirstBeatDelay;
			for (int i = 0; i < mg_dc_Constants.ARROWS; i++)
			{
				mg_dc_EArrow arrow = (mg_dc_EArrow)i;
				if (m_input.WasReleased(arrow))
				{
					Release(arrow);
				}
				if (m_input.WasPressed(arrow))
				{
					Press(arrow);
				}
			}
			int num = m_view.Notes.Tick(m_time, _deltaTime);
			for (int j = 0; j < num; j++)
			{
				Judge(mg_dc_EResult.MISS);
			}
			if (m_time > m_song.Length)
			{
				End();
				return false;
			}
			m_view.Club.Dancer.Tick(m_time, _deltaTime);
			m_view.Club.SetBeat(Mathf.Max(0f, m_time), m_song.SecondsPerBar, Score.Level);
			return true;
		}

		private void End()
		{
			IsPlaying = false;
			m_view.Notes.End();
			m_view.Hud.Clear();
			m_view.Club.SetIdle();
			m_audio.Play(mg_dc_ESound.APPLAUSE);
			m_audio.PlayNightClub();
		}

		private void Press(mg_dc_EArrow _arrow)
		{
			mg_dc_Note closest = m_view.Notes.GetClosest(_arrow, m_time);
			if (closest == null)
			{
				return;
			}
			float num = Mathf.Abs(m_view.Notes.GetDistance(closest.Time - m_time));
			mg_dc_Config.Judgement[] judgements = m_view.Config.Judgements;
			for (int i = 0; i < (int)mg_dc_EResult.MISS; i++)
			{
				if (num < judgements[i].MaxDistance)
				{
					closest.Press(m_time, (mg_dc_EResult)i);
					m_view.Notes.Hold(closest);
					Judge((mg_dc_EResult)i);
					return;
				}
			}
			Judge(mg_dc_EResult.MISS);
		}

		private void Release(mg_dc_EArrow _arrow)
		{
			mg_dc_Note mg_dc_Note2 = m_view.Notes.Release(_arrow, m_time);
			if (mg_dc_Note2 != null)
			{
				int num = Score.AddHold(mg_dc_Note2.Result, mg_dc_Note2.HoldTime);
				if (num > 0)
				{
					m_view.Hud.ShowHold(_arrow, num, Score.Points);
				}
			}
		}

		private void Judge(mg_dc_EResult _result)
		{
			Score.Add(_result);
			m_view.Hud.ShowResult(_result, Score);
			m_view.Club.SetRating(Score.Rating, Score.Combo);
			if (Score.ComboLost)
			{
				m_view.Club.Dancer.SetSpecial(mg_dc_ESpecial.COMBO_LOST);
				m_view.Hud.ComboPopup.ShowLost(m_view.Club.Effects);
			}
			else
			{
				Celebrate(Score.Combo);
			}
		}

		private void Celebrate(int _combo)
		{
			switch (_combo)
			{
			case RIVERDANCE_COMBO:
				m_view.Club.Dancer.SetSpecial(mg_dc_ESpecial.RIVERDANCE);
				break;
			case WORM_COMBO:
				m_view.Club.Dancer.SetSpecial(mg_dc_ESpecial.WORM);
				break;
			case DISCO_COMBO:
				if (m_view.Club.Dancer.HasPuffle)
				{
					m_view.Club.Dancer.SetSpecial(mg_dc_ESpecial.PUFFLE_SPIN);
				}
				m_view.Club.ShowDiscoBall();
				return;
			default:
				if (_combo == 0 || _combo % BREAKDANCE_COMBO != 0)
				{
					return;
				}
				m_view.Club.Dancer.SetSpecial(mg_dc_ESpecial.BREAKDANCE);
				break;
			}
			m_view.Hud.ComboPopup.ShowCombo(_combo, m_view.Club.Effects);
		}
	}
}
