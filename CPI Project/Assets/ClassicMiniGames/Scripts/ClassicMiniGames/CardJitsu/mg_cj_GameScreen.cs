using System.Collections.Generic;
using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using UnityEngine;

namespace CardJitsu
{
	public class mg_cj_GameScreen : MinigameScreen
	{
		private readonly System.Random m_random = new System.Random();

		private mg_cj_ScreenView m_view;

		private mg_cj_Audio m_audio;

		private mg_cj_Input m_input;

		private mg_cj_Progress m_progress;

		private mg_cj_Match m_match;

		private float m_loadTime;

		private int m_coins;

		private bool m_loading;

		private bool m_inMatch;

		private bool m_paused;

		private bool m_ended;

		public mg_cj_GameScreen()
		{
			HasPauseButton = false;
		}

		public override void LoadUI(Dictionary<string, string> propertyList = null)
		{
			base.LoadUI(propertyList);
			m_view = GetComponentInChildren<mg_cj_ScreenView>(true);
			m_audio = MinigameManager.GetActive<mg_CardJitsu>().Audio;
			m_input = new mg_cj_Input();
			m_progress = new mg_cj_Progress(m_view.Config, m_view.CardList, m_random);
			m_view.Menu.Init(m_view.Config, m_view.CardList, m_progress, m_audio, m_input);
			m_view.Menu.Played += StartMatch;
			m_view.Menu.CardsOpened += OpenCollection;
			m_view.Collection.Init(m_view.Config, m_view.CardList, m_progress, m_audio, m_input);
			m_view.Collection.Closed += OnCollectionClosed;
			m_view.Table.Finished += OnMatchFinished;
			m_view.ExitButton.Clicked += OnExitClicked;
			m_view.Fit();
			m_view.Menu.Close();
			m_view.Table.End();
			m_view.Collection.Hide();
			m_view.Loading.SetActive(true);
			m_loading = true;
			m_progress.Load();
			m_audio.PlaySenseiMusic();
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
					m_progress.RetryFailed();
					SetCoins(m_coins);
				}
				return;
			}
			if (flag)
			{
				return;
			}
			m_input.Update();
			if (m_input.Exit || (m_input.Cancel && (m_view.Menu.InstructionsOpen || m_view.Collection.IsOpen)))
			{
				Exit();
				return;
			}
			float deltaTime = Mathf.Min(Time.unscaledDeltaTime, mg_cj_Constants.MAX_FRAME_TIME);
			m_progress.Tick(deltaTime);
			if (m_loading)
			{
				m_loadTime += deltaTime;
				if (m_progress.IsLoaded || m_loadTime >= mg_cj_Constants.LOAD_TIMEOUT)
				{
					m_loading = false;
					m_view.Loading.SetActive(false);
					ShowMenu();
				}
			}
			else if (m_inMatch)
			{
				m_view.Table.Tick(deltaTime);
			}
			else if (m_view.Collection.IsOpen)
			{
				m_view.Collection.Tick(deltaTime);
			}
			else if (m_view.Menu.InMenu && m_progress.HasDailyReward)
			{
				ShowMenu();
			}
			else
			{
				m_view.Menu.Tick(deltaTime);
			}
		}

		private void ShowMenu()
		{
			if (m_progress.HasDailyReward)
			{
				m_view.Menu.ShowDailyReward(m_progress.ClaimDailyReward());
			}
			else
			{
				m_view.Menu.ShowMenu();
			}
		}

		private void StartMatch()
		{
			mg_cj_Config config = m_view.Config;
			mg_cj_Sensei sensei = new mg_cj_Sensei(config.GetSenseiSkill(m_progress.Level), m_random);
			mg_cj_Fighter foe = new mg_cj_Fighter(sensei.CreateDeck(m_view.CardList.Cards), m_random);
			mg_cj_Fighter player = new mg_cj_Fighter(m_progress.GetDeck(), m_random);
			mg_cj_Look look = new mg_cj_Look();
			look.Color = config.SenseiColor;
			look.IsSensei = true;
			mg_cj_Look look2 = new mg_cj_Look();
			look2.Color = MinigameManager.Instance.GetPenguinColor();
			look2.HasBelt = m_progress.Belt > 0;
			look2.BeltColor = look2.HasBelt ? config.Belts[m_progress.Belt - 1].Color : Color.white;
			m_view.Menu.Close();
			m_inMatch = true;
			m_audio.PlayMatchMusic();
			m_match = new mg_cj_Match(foe, player);
			m_view.Table.Begin(m_match, sensei, config, m_audio, m_input, look, look2, mg_cj_Text.Get("sensei_label").ToUpper(), MinigameManager.Instance.GetPenguinName().ToUpper());
		}

		public void LeaveMatch()
		{
			if (!m_inMatch)
			{
				return;
			}
			m_inMatch = false;
			if (m_match.IsOver)
			{
				SaveMatch(m_match.WinnerSeat == mg_cj_Match.PLAYER, IsDoubleDay());
				SetCoins(m_coins);
			}
		}

		private static bool IsDoubleDay()
		{
			return ClassicMinigameDoubleCoins.IsActive(MinigameManager.GetActive());
		}

		private mg_cj_LevelReward SaveMatch(bool _won, bool _doubleXp)
		{
			m_coins += _won ? m_view.Config.CoinsWin : m_view.Config.CoinsLoss;
			return m_progress.FinishMatch(_won, _doubleXp);
		}

		private void OnMatchFinished(bool _won)
		{
			bool doubleXp = IsDoubleDay();
			mg_cj_LevelReward reward = SaveMatch(_won, doubleXp);
			m_inMatch = false;
			m_view.Table.End();
			m_audio.PlaySenseiMusic();
			m_view.Menu.ShowReward(reward, _won, doubleXp);
		}

		private void OpenCollection()
		{
			m_view.Menu.Close();
			m_view.ExitButton.gameObject.SetActive(false);
			m_view.Collection.Open();
		}

		private void OnCollectionClosed()
		{
			m_view.ExitButton.gameObject.SetActive(true);
			ShowMenu();
		}

		private void OnExitClicked(mg_cj_Button _button)
		{
			if (!m_paused && !m_ended)
			{
				m_audio.Play(mg_cj_ESound.CLICK);
				Exit();
			}
		}

		private void Exit()
		{
			if (m_view.Collection.IsOpen)
			{
				m_view.Collection.Back();
				return;
			}
			if (m_view.Menu.InstructionsOpen)
			{
				m_view.Menu.ShowMenu();
				return;
			}
			if (m_inMatch)
			{
				MinigameManager.GetActive().PauseGame();
				return;
			}
			m_ended = true;
			m_progress.RetryFailed();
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
