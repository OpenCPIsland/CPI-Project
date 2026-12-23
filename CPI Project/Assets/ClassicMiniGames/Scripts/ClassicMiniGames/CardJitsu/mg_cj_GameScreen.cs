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

		private mg_cj_FireMatch m_fireMatch;

		private mg_cj_FireTable m_fireTable;

		private mg_cj_WaterMatch m_waterMatch;

		private mg_cj_WaterTable m_waterTable;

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
			m_view.Menu.FirePlayed += StartFireMatch;
			m_view.Menu.WaterPlayed += StartWaterMatch;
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
			if (m_input.Exit || (m_input.Cancel && (m_view.Menu.CanGoBack || m_view.Collection.IsOpen)))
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
				if (m_fireTable != null)
				{
					m_fireTable.Tick(deltaTime);
				}
				else if (m_waterTable != null)
				{
					m_waterTable.Tick(deltaTime);
				}
				else
				{
					m_view.Table.Tick(deltaTime);
				}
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
			m_view.Menu.Close();
			m_inMatch = true;
			m_audio.PlayMatchMusic();
			m_match = new mg_cj_Match(foe, player);
			m_view.Table.Begin(m_match, sensei, config, m_audio, m_input, GetSenseiLook(), GetPlayerLook(), mg_cj_Text.Get("sensei_label").ToUpper(), MinigameManager.Instance.GetPenguinName().ToUpper());
		}

		private mg_cj_Look GetSenseiLook()
		{
			mg_cj_Look look = new mg_cj_Look();
			look.Color = m_view.Config.SenseiColor;
			look.IsSensei = true;
			return look;
		}

		private mg_cj_Look GetPlayerLook()
		{
			mg_cj_Look look = new mg_cj_Look();
			look.Color = MinigameManager.Instance.GetPenguinColor();
			look.HasBelt = m_progress.Belt > 0;
			look.BeltColor = look.HasBelt ? m_view.Config.Belts[m_progress.Belt - 1].Color : Color.white;
			return look;
		}

		private void StartFireMatch()
		{
			mg_cj_Config config = m_view.Config;
			mg_cj_Config.Skill senseiSkill = config.GetFireSenseiSkill(m_progress.Level);
			mg_cj_Fighter foe = new mg_cj_Fighter(new mg_cj_Sensei(senseiSkill, m_random).CreateDeck(m_view.CardList.Cards), m_random);
			mg_cj_Fighter player = new mg_cj_Fighter(m_progress.GetDeck(), m_random);
			m_view.Menu.Close();
			m_inMatch = true;
			m_audio.PlayFireMusic();
			m_fireTable = MinigameManager.GetActive<mg_CardJitsu>().Resources.LoadFire(m_view.ModeLayer);
			m_fireMatch = new mg_cj_FireMatch(foe, player, System.Array.ConvertAll(m_fireTable.Spaces, (mg_cj_FireSpace space) => space.Type), config.FireEnergy, m_random);
			m_fireTable.Finished += OnFireFinished;
			m_fireTable.Begin(m_fireMatch, new mg_cj_FireSensei(senseiSkill, m_random, mg_cj_FireMatch.FOE), config, m_audio, m_input, GetSenseiLook(), GetPlayerLook(), mg_cj_Text.Get("sensei_label"), MinigameManager.Instance.GetPenguinName());
		}

		private void OnFireFinished(bool _won)
		{
			bool doubleXp = IsDoubleDay();
			mg_cj_LevelReward reward = SaveMatch(_won, doubleXp, mg_cj_EMode.FIRE);
			m_inMatch = false;
			EndMode(m_fireTable);
			m_fireTable = null;
			m_fireMatch = null;
			m_audio.PlaySenseiMusic();
			m_view.Menu.ShowReward(reward, _won, doubleXp);
		}

		private void StartWaterMatch()
		{
			mg_cj_Config config = m_view.Config;
			mg_cj_Config.Skill senseiSkill = config.GetWaterSenseiSkill(m_progress.Level);
			mg_cj_Fighter foe = new mg_cj_Fighter(new mg_cj_Sensei(senseiSkill, m_random).CreateDeck(m_view.CardList.Cards), m_random);
			mg_cj_Fighter player = new mg_cj_Fighter(m_progress.GetDeck(), m_random);
			m_view.Menu.Close();
			m_inMatch = true;
			m_audio.PlayWaterMusic();
			m_waterTable = MinigameManager.GetActive<mg_CardJitsu>().Resources.LoadWater(m_view.ModeLayer);
			m_waterMatch = new mg_cj_WaterMatch(foe, player, config.WaterPowerValue, config.WaterPowerAmount, m_random);
			m_waterTable.Finished += OnWaterFinished;
			m_waterTable.Begin(m_waterMatch, new mg_cj_WaterSensei(m_waterMatch, senseiSkill, config.GetWaterSenseiSeconds(m_progress.Level), m_random, mg_cj_WaterMatch.FOE), config, m_audio, m_input, GetSenseiLook(), GetPlayerLook());
		}

		private void OnWaterFinished(bool _won)
		{
			bool doubleXp = IsDoubleDay();
			mg_cj_LevelReward reward = SaveMatch(_won, doubleXp, mg_cj_EMode.WATER);
			m_inMatch = false;
			EndMode(m_waterTable);
			m_waterTable = null;
			m_waterMatch = null;
			m_audio.PlaySenseiMusic();
			m_view.Menu.ShowReward(reward, _won, doubleXp);
		}

		private static void EndMode(Component _table)
		{
			Object.Destroy(_table.gameObject);
			UnityEngine.Resources.UnloadUnusedAssets();
		}

		public void LeaveMatch()
		{
			if (!m_inMatch)
			{
				return;
			}
			m_inMatch = false;
			if (m_fireMatch != null)
			{
				SaveLeftMatch(m_fireMatch.IsOver, m_fireMatch.WinnerSeat, mg_cj_EMode.FIRE);
			}
			else if (m_waterMatch != null)
			{
				SaveLeftMatch(m_waterMatch.IsOver, m_waterMatch.WinnerSeat, mg_cj_EMode.WATER);
			}
			else
			{
				SaveLeftMatch(m_match.IsOver, m_match.WinnerSeat, mg_cj_EMode.NORMAL);
			}
		}

		private void SaveLeftMatch(bool _isOver, int _winner, mg_cj_EMode _mode)
		{
			if (_isOver)
			{
				SaveMatch(_winner == mg_cj_Match.PLAYER, IsDoubleDay(), _mode);
				SetCoins(m_coins);
			}
		}

		private static bool IsDoubleDay()
		{
			return ClassicMinigameDoubleCoins.IsActive(MinigameManager.GetActive());
		}

		private mg_cj_LevelReward SaveMatch(bool _won, bool _doubleXp, mg_cj_EMode _mode)
		{
			m_coins += _won ? m_view.Config.CoinsWin : m_view.Config.CoinsLoss;
			return m_progress.FinishMatch(_won, _doubleXp, _mode);
		}

		private void OnMatchFinished(bool _won)
		{
			bool doubleXp = IsDoubleDay();
			mg_cj_LevelReward reward = SaveMatch(_won, doubleXp, mg_cj_EMode.NORMAL);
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
			if (m_view.Menu.CanGoBack)
			{
				m_view.Menu.GoBack();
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
