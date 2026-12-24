using System.Collections.Generic;
using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using UnityEngine;

namespace CartSurfer
{
	public class mg_cs_GameScreen : MinigameScreen
	{
		private mg_cs_ScreenView m_view;

		private mg_cs_Audio m_audio;

		private mg_cs_Input m_input;

		private mg_cs_Ride m_ride;

		private mg_PuffleToggle m_puffleToggle;

		private int m_coins;

		private float m_time;

		private bool m_paused;

		private bool m_ended;

		private int Coins
		{
			get
			{
				return m_coins + (m_ride.IsRiding ? m_view.Config.GetCoins(m_ride.Score) : 0);
			}
		}

		public mg_cs_GameScreen()
		{
			HasPauseButton = false;
		}

		public override void LoadUI(Dictionary<string, string> propertyList = null)
		{
			base.LoadUI(propertyList);
			m_view = GetComponentInChildren<mg_cs_ScreenView>(true);
			m_audio = MinigameManager.GetActive<mg_CartSurfer>().Audio;
			m_input = new mg_cs_Input();
			m_ride = new mg_cs_Ride(m_view, m_input);
			m_input.KeyDown += OnKeyDown;
			m_input.KeyUp += OnKeyUp;
			Color penguinColor = MinigameManager.Instance.GetPenguinColor();
			m_view.Fit();
			m_view.Cart.Init(m_audio, penguinColor, m_view.Config.BlackPuffle);
			m_view.Cart.gameObject.SetActive(false);
			m_view.Track.Show(mg_cs_ETrack.STRAIGHT);
			m_view.Hud.Show(false);
			m_view.ExitButton.Clicked += OnExitClicked;
			m_view.Menu.Init(m_audio, m_input, penguinColor, m_view.Config.BlackPuffle);
			m_view.Menu.RideStarted += OnRideStarted;
			m_view.Menu.ResultClosed += OnResultClosed;
			m_view.Menu.Show(mg_cs_EMenu.START);
			m_puffleToggle = UnityEngine.Object.Instantiate(m_view.PuffleToggle, m_view.Stage, false);
			m_puffleToggle.Set(m_view.Config.BlackPuffle);
			m_puffleToggle.Changed += OnPuffleChanged;
			m_audio.PlayMusic();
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
					SetCoins(Coins);
				}
			}
			m_puffleToggle.SetVisible(!flag && !m_ride.IsRiding && m_view.Menu.Current == mg_cs_EMenu.START);
			if (flag)
			{
				return;
			}
			float num = Mathf.Min(Time.unscaledDeltaTime, mg_cs_Constants.MAX_FRAME_TIME);
			m_input.Update(num);
			if (m_input.Exit || (m_input.Cancel && m_view.Menu.Current == mg_cs_EMenu.INSTRUCTIONS))
			{
				Exit();
				return;
			}
			if (m_ride.IsRiding)
			{
				if (m_input.Submit)
				{
					m_ride.Continue();
				}
				Ride(num);
			}
			else
			{
				m_view.Menu.Tick(num);
			}
		}

		private void Ride(float _deltaTime)
		{
			m_time += _deltaTime;
			while (m_time >= mg_cs_Constants.FRAME_TIME)
			{
				m_time -= mg_cs_Constants.FRAME_TIME;
				m_ride.Tick();
				if (!m_ride.IsRiding)
				{
					int coins = m_view.Config.GetCoins(m_ride.Score);
					m_coins += coins;
					m_view.Hud.Show(false);
					m_view.Menu.ShowResult(m_ride.HasFinished, m_ride.Score, coins);
					return;
				}
			}
		}

		private void OnPuffleChanged(bool _on)
		{
			m_audio.Play(mg_cs_ESound.CLICK);
			m_view.Menu.SetPuffle(_on);
			m_view.Cart.SetPuffle(_on);
		}

		private void OnKeyDown()
		{
			if (m_ride.IsRiding)
			{
				m_ride.KeyDown();
			}
		}

		private void OnKeyUp()
		{
			if (m_ride.IsRiding)
			{
				m_ride.KeyUp();
			}
		}

		private void OnRideStarted()
		{
			m_time = 0f;
			m_view.Menu.Show(mg_cs_EMenu.RIDE);
			m_ride.Begin();
		}

		private void OnResultClosed()
		{
			m_view.Cart.gameObject.SetActive(false);
			m_view.Menu.Show(mg_cs_EMenu.START);
		}

		private void OnExitClicked(mg_cs_Button _button)
		{
			if (!m_paused && !m_ended)
			{
				m_audio.Play(mg_cs_ESound.CLICK);
				Exit();
			}
		}

		private void Exit()
		{
			if (m_view.Menu.Current == mg_cs_EMenu.INSTRUCTIONS)
			{
				m_view.Menu.Show(mg_cs_EMenu.START);
				return;
			}
			m_ended = true;
			m_audio.StopAll();
			SetCoins(Coins);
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
