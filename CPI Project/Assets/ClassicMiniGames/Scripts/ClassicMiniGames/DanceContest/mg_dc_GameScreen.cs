using System.Collections.Generic;
using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using UnityEngine;

namespace DanceContest
{
	public class mg_dc_GameScreen : MinigameScreen
	{
		private mg_dc_ScreenView m_view;

		private mg_dc_Audio m_audio;

		private mg_dc_Input m_input;

		private mg_dc_Game m_game;

		private mg_PuffleToggle m_puffleToggle;

		private Color m_color;

		private int m_coins;

		private bool m_paused;

		private bool m_ended;

		public mg_dc_GameScreen()
		{
			HasPauseButton = false;
		}

		public override void LoadUI(Dictionary<string, string> propertyList = null)
		{
			base.LoadUI(propertyList);
			m_view = GetComponentInChildren<mg_dc_ScreenView>(true);
			m_audio = MinigameManager.GetActive<mg_DanceContest>().Audio;
			m_input = new mg_dc_Input();
			m_color = MinigameManager.Instance.GetPenguinColor();
			m_game = new mg_dc_Game(m_view, m_audio, m_input);
			m_view.Fit();
			m_view.Club.SetEffects(m_view.EffectsButton.EffectsAtStart);
			m_view.Club.SetIdle();
			m_view.Club.Dancer.Hide();
			m_view.Notes.End();
			m_view.Hud.Clear();
			m_view.TouchControls.Init(m_input);
			m_view.TouchControls.SetVisible(false);
			m_view.EffectsButton.Init();
			m_view.EffectsButton.Changed += m_view.Club.SetEffects;
			m_view.ExitButton.Clicked += OnExitClicked;
			m_view.Menu.Init(m_view.Config, m_audio, m_input, m_color);
			m_view.Menu.SongStarted += OnSongStarted;
			m_view.Menu.ResultClosed += m_view.Club.Dancer.Hide;
			m_view.Menu.Quit += Quit;
			m_view.Menu.Show(mg_dc_EMenu.WELCOME_ENTER);
			m_view.Club.Dancer.HasPuffle = m_view.Config.PurplePuffle;
			m_puffleToggle = UnityEngine.Object.Instantiate(m_view.PuffleToggle, m_view.Stage, false);
			m_puffleToggle.Set(m_view.Config.PurplePuffle);
			m_puffleToggle.Changed += OnPuffleChanged;
			m_audio.PlayNightClub();
		}

		private void Update()
		{
			if (m_view == null || m_ended)
			{
				return;
			}
			m_view.Fit();
			bool flag = MinigameManager.IsPaused || UIManager.Instance.GetTopScreen() != this;
			if (flag != m_paused)
			{
				m_paused = flag;
				m_audio.SetPaused(flag);
				if (flag)
				{
					SetCoins(m_coins);
				}
			}
			mg_dc_EMenu current = m_view.Menu.Current;
			m_puffleToggle.SetVisible(!flag && !m_game.IsPlaying && current != mg_dc_EMenu.NONE && current != mg_dc_EMenu.SONG_START && !m_view.Menu.LessonOpen);
			if (flag)
			{
				return;
			}
			m_input.Update();
			if (m_input.Exit || (m_input.Cancel && m_view.Menu.LessonOpen && m_view.Menu.Current != mg_dc_EMenu.LESSON))
			{
				Exit();
				return;
			}
			float deltaTime = Mathf.Min(Time.unscaledDeltaTime, mg_dc_Constants.MAX_FRAME_TIME);
			m_view.TouchControls.SetVisible(m_input.Device == mg_dc_EDevice.TOUCH && (m_game.IsPlaying || m_view.Menu.Current == mg_dc_EMenu.LESSON));
			m_view.EffectsButton.Tick(deltaTime, m_view.Stage);
			if (m_game.IsPlaying)
			{
				if (!m_game.Tick(Mathf.Min(Time.unscaledDeltaTime, 1f)))
				{
					m_coins += m_game.Score.Coins;
					m_view.Menu.ShowResult(m_game.Score);
				}
			}
			else
			{
				m_view.Menu.Tick(deltaTime);
				if (m_ended)
				{
					return;
				}
			}
			m_view.Hud.Tick(deltaTime);
			m_view.Club.Tick(deltaTime, m_game.IsPlaying ? m_game.Score.Multiplier : 1);
		}

		private void OnPuffleChanged(bool _on)
		{
			m_audio.Play(mg_dc_ESound.CLICK);
			m_view.Club.Dancer.HasPuffle = _on;
		}

		private void OnSongStarted(mg_dc_Song _song, mg_dc_EDifficulty _difficulty)
		{
			m_game.Begin(_song, _difficulty, m_color);
		}

		private void OnExitClicked(mg_dc_Button _button)
		{
			if (!m_paused && !m_ended)
			{
				m_audio.Play(mg_dc_ESound.CLICK);
				Exit();
			}
		}

		private void Exit()
		{
			if (m_view.Menu.LessonOpen)
			{
				m_view.Menu.Show(mg_dc_EMenu.OPTIONS);
				return;
			}
			Quit();
		}

		private void Quit()
		{
			m_ended = true;
			m_audio.StopAll();
			SetCoins(m_coins);
			UIManager.Instance.PopScreen();
			MinigameManager.Instance.OnMinigameEnded();
		}

		private static void SetCoins(int _coins)
		{
			Minigame active = MinigameManager.GetActive();
			if (active != null)
			{
				active.CoinsEarned = _coins;
			}
		}
	}
}
