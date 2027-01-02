using System.Collections.Generic;
using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using UnityEngine;

namespace IceFishingClassic
{
	public class mg_ifc_GameScreen : MinigameScreen
	{
		private mg_ifc_ScreenView m_view;

		private mg_ifc_Audio m_audio;

		private mg_ifc_Input m_input;

		private mg_ifc_Engine m_engine;

		private mg_PuffleToggle m_lureToggle;

		private mg_ifc_EDevice m_device;

		private int m_coins;

		private float m_time;

		private float m_pointerY = 60f;

		private bool m_pressed;

		private bool m_paused;

		private bool m_ended;

		private bool m_skipFrame;

		private int m_focus = -1;

		public mg_ifc_GameScreen()
		{
			HasPauseButton = false;
		}

		public override void LoadUI(Dictionary<string, string> propertyList = null)
		{
			base.LoadUI(propertyList);
			m_view = GetComponentInChildren<mg_ifc_ScreenView>(true);
			m_audio = MinigameManager.GetActive<mg_IceFishingClassic>().Audio;
			m_input = new mg_ifc_Input();
			m_engine = m_view.Engine;
			m_view.Fit();
			m_engine.Finished += OnRoundFinished;
			m_engine.QuitRequested += Quit;
			m_engine.Init(m_audio, MinigameManager.Instance.GetPenguinColor());
			if (m_view.LureToggle != null)
			{
				GameObject gameObject = Object.Instantiate(m_view.LureToggle, m_view.Stage, false);
				gameObject.transform.SetAsLastSibling();
				m_lureToggle = gameObject.GetComponent<mg_PuffleToggle>();
				m_lureToggle.Set(m_engine.Config.FlashingLure);
				m_lureToggle.Changed += OnLureChanged;
			}
			m_engine.SetGrayMode(m_engine.Config.FlashingLure);
			m_device = m_input.Device;
			m_engine.SetDevice(m_device);
			if (m_audio != null)
			{
				m_audio.PlayMusic();
			}
		}

		private void OnLureChanged(bool _on)
		{
			m_engine.SetGrayMode(_on);
			if (m_audio != null)
			{
				m_audio.Play(mg_ifc_ESound.CLICK);
			}
		}

		private void OnRoundFinished(int _coins)
		{
			m_coins += _coins;
			SetCoins(m_coins);
			m_focus = -1;
			m_engine.OpenMenu();
		}

		public override void OnPoppedToTop(string prevTopName)
		{
			base.OnPoppedToTop(prevTopName);
			m_skipFrame = true;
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
				if (m_audio != null)
				{
					m_audio.SetPaused(flag);
				}
				if (flag)
				{
					SetCoins(m_coins + (m_engine.InRound ? m_engine.Coins : 0));
				}
			}
			if (flag)
			{
				return;
			}
			if (m_skipFrame)
			{
				m_skipFrame = false;
				return;
			}
			m_engine.Restore();
			m_input.Update();
			if (m_input.Device != m_device)
			{
				m_device = m_input.Device;
				m_engine.SetDevice(m_device);
				if (m_device == mg_ifc_EDevice.MOUSE)
				{
					SetFocus(-1);
				}
			}
			if (m_lureToggle != null)
			{
				m_lureToggle.SetVisible(m_engine.OnTitle);
			}
			ReadPointer();
			if (m_engine.InRound)
			{
				ReadRound();
			}
			else if (m_engine.OnMenu)
			{
				ReadMenu();
			}
			m_time += Mathf.Min(Time.unscaledDeltaTime, mg_ifc_Constants.MAX_FRAME_TIME);
			while (m_time >= mg_ifc_Constants.FRAME_TIME && !m_ended)
			{
				m_time -= mg_ifc_Constants.FRAME_TIME;
				m_engine.Tick(m_pointerY, m_pressed);
				m_pressed = false;
			}
			if (!m_ended)
			{
				m_engine.Render(m_time / mg_ifc_Constants.FRAME_TIME);
			}
		}

		private void ReadPointer()
		{
			if (m_device == mg_ifc_EDevice.MOUSE)
			{
				Canvas componentInParent = GetComponentInParent<Canvas>();
				Camera camera = (componentInParent != null && componentInParent.renderMode != RenderMode.ScreenSpaceOverlay) ? componentInParent.worldCamera : null;
				m_pointerY = m_view.StageY(m_input.MouseScreen, camera);
			}
			else
			{
				m_pointerY -= m_input.Axis * mg_ifc_Constants.POINTER_SPEED * Time.unscaledDeltaTime;
			}
			m_pointerY = Mathf.Clamp(m_pointerY, 0f, mg_ifc_Constants.STAGE_H);
		}

		private void ReadRound()
		{
			if (m_input.Exit)
			{
				m_engine.Leave();
				return;
			}
			mg_ifc_Button pendingButton = m_engine.PendingButton;
			if (pendingButton != null)
			{
				if (m_input.Submit)
				{
					pendingButton.Click();
				}
				return;
			}
			if (m_input.MousePressed || m_input.Submit)
			{
				m_pressed = true;
			}
		}

		private void ReadMenu()
		{
			mg_ifc_Button[] menuButtons = m_engine.MenuButtons;
			if (m_input.Cancel || m_input.Exit)
			{
				SetFocus(-1);
				m_engine.ExitMenu();
				return;
			}
			if (m_input.Step != 0)
			{
				int num = (m_focus < 0 || m_focus >= menuButtons.Length) ? 0 : ((m_focus - m_input.Step + menuButtons.Length) % menuButtons.Length);
				SetFocus(num);
			}
			if (m_input.Submit)
			{
				int num2 = (m_focus < 0 || m_focus >= menuButtons.Length) ? 0 : m_focus;
				mg_ifc_Button mg_ifc_Button = menuButtons[num2];
				SetFocus(-1);
				mg_ifc_Button.Click();
			}
		}

		private void SetFocus(int _index)
		{
			mg_ifc_Button[] menuButtons = m_engine.MenuButtons;
			m_focus = _index;
			foreach (mg_ifc_Button mg_ifc_Button in menuButtons)
			{
				mg_ifc_Button.SetFocused(false);
			}
			if (_index >= 0 && _index < menuButtons.Length)
			{
				menuButtons[_index].SetFocused(true);
			}
		}

		private void Quit()
		{
			m_ended = true;
			if (m_audio != null)
			{
				m_audio.StopAll();
			}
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
