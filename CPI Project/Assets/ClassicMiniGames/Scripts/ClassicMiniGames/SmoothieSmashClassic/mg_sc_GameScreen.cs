using System.Collections.Generic;
using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using UnityEngine;

namespace SmoothieSmashClassic
{
	public class mg_sc_GameScreen : MinigameScreen
	{
		private mg_sc_ScreenView m_view;

		private mg_sc_Audio m_audio;

		private mg_sc_Input m_input;

		private mg_sc_Page[] m_pages;

		private mg_sc_EDevice m_device;

		private int m_coins;

		private float m_time;

		private bool m_paused;

		private bool m_ended;

		private int Coins
		{
			get
			{
				return m_coins + (m_view.World.IsRunning ? m_view.World.Config.GetCoins(m_view.World.Score) : 0);
			}
		}

		public mg_sc_GameScreen()
		{
			HasPauseButton = false;
		}

		public override void LoadUI(Dictionary<string, string> propertyList = null)
		{
			base.LoadUI(propertyList);
			m_view = GetComponentInChildren<mg_sc_ScreenView>(true);
			m_audio = MinigameManager.GetActive<mg_SmoothieSmashClassic>().Audio;
			m_input = new mg_sc_Input();
			Color penguinColor = MinigameManager.Instance.GetPenguinColor();
			m_view.Fit();
			m_view.World.Init(m_audio, m_input, penguinColor);
			m_pages = new mg_sc_Page[5] { m_view.Menu, m_view.NormalPage, m_view.SurvivalPage, m_view.Result, m_view.Hint };
			foreach (mg_sc_Page page in m_pages)
			{
				page.Init(penguinColor);
				page.Closed += OnPageClosed;
				mg_sc_MenuPage mg_sc_MenuPage = page as mg_sc_MenuPage;
				if (mg_sc_MenuPage != null)
				{
					mg_sc_MenuPage.PlayChosen += StartRound;
					mg_sc_MenuPage.PageChosen += OpenInstructions;
				}
			}
			m_view.LeaveButton.Clicked += OnLeaveClicked;
			m_device = m_input.Device;
			OpenMenu();
		}

		private void Show(mg_sc_Page _page)
		{
			foreach (mg_sc_Page page in m_pages)
			{
				page.Close();
			}
			m_view.LeaveButton.gameObject.SetActive(_page == null);
			if (_page != null)
			{
				_page.Open(m_device);
			}
		}

		private void OpenMenu()
		{
			m_view.World.Close();
			Show(m_view.Menu);
			m_audio.SetMusic(mg_sc_EMusic.MENU);
		}

		private void OpenInstructions(mg_sc_EMode _mode)
		{
			Show((_mode == mg_sc_EMode.NORMAL) ? m_view.NormalPage : m_view.SurvivalPage);
		}

		private void StartRound(mg_sc_EMode _mode)
		{
			m_time = 0f;
			Show(null);
			m_audio.SetMusic(mg_sc_EMusic.GAME);
			m_view.World.Open(_mode);
		}

		private void OnPageClosed(mg_sc_Page _page)
		{
			if (m_paused || m_ended)
			{
				return;
			}
			if (_page == m_view.Menu)
			{
				Quit();
			}
			else
			{
				OpenMenu();
			}
		}

		private void OnLeaveClicked(mg_sc_Button _button)
		{
			if (!m_paused && !m_ended)
			{
				LeaveRound();
			}
		}

		private void LeaveRound()
		{
			BankCoins();
			OpenMenu();
		}

		private int BankCoins()
		{
			int coins = Coins - m_coins;
			m_coins += coins;
			SetCoins(m_coins);
			return coins;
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
					SetCoins(IsPlaying ? Coins : m_coins);
				}
			}
			if (flag)
			{
				return;
			}
			m_input.Update();
			if (m_input.Device != m_device)
			{
				m_device = m_input.Device;
				foreach (mg_sc_Page page in m_pages)
				{
					page.Refresh(m_device);
				}
			}
			if (IsPlaying)
			{
				Play();
			}
			else
			{
				ReadPages();
			}
		}

		private bool IsPlaying
		{
			get
			{
				return m_view.World.IsRunning && !m_view.World.IsOver;
			}
		}

		private void ReadPages()
		{
			foreach (mg_sc_Page page in m_pages)
			{
				if (page.IsOpen)
				{
					if (m_input.Exit)
					{
						page.Exit();
					}
					else
					{
						page.ReadInput(m_input);
					}
					return;
				}
			}
		}

		private void Play()
		{
			if (m_input.Exit)
			{
				LeaveRound();
				return;
			}
			UpdateHint();
			m_time += Mathf.Min(Time.unscaledDeltaTime, mg_sc_Constants.MAX_FRAME_TIME);
			while (m_time >= mg_sc_Constants.FRAME_TIME && IsPlaying)
			{
				m_time -= mg_sc_Constants.FRAME_TIME;
				m_view.World.Tick();
			}
			if (m_view.World.IsOver)
			{
				Show(m_view.Result);
				m_view.Result.Open(m_device, m_view.World.Mode, m_view.World.Score, BankCoins());
			}
		}

		private void UpdateHint()
		{
			if (m_view.Hint.IsOpen)
			{
				if (m_input.AnyKey || m_input.Clicked)
				{
					m_view.Hint.Close();
				}
			}
			else if (m_input.Clicked && !m_view.LeaveButton.IsHovered)
			{
				m_view.Hint.Open(m_device);
			}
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
