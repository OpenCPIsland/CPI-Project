using System.Collections.Generic;
using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using UnityEngine;

namespace ThinIce
{
	public class mg_ti_GameScreen : MinigameScreen
	{
		private readonly bool[] m_held = new bool[4];

		private mg_ti_ScreenView m_view;

		private mg_ti_GameLogic m_logic;

		private mg_ti_Maze m_maze;

		private mg_ti_Audio m_audio;

		private mg_ti_Input m_input;

		private mg_ti_Focus m_focus;

		private float m_accumulator;

		private int m_coins;

		private bool m_paused;

		private bool m_ended;

		public mg_ti_GameScreen()
		{
			HasPauseButton = false;
		}

		public override void LoadUI(Dictionary<string, string> propertyList = null)
		{
			base.LoadUI(propertyList);
			mg_ThinIce active = MinigameManager.GetActive<mg_ThinIce>();
			m_logic = active.Logic;
			m_maze = m_logic.Maze;
			m_audio = active.Audio;
			m_view = GetComponentInChildren<mg_ti_ScreenView>(true);
			m_input = new mg_ti_Input();
			m_focus = new mg_ti_Focus();
			m_maze.Finished += OnMazeFinished;
			m_view.TitleMenu.Played += StartGame;
			m_view.EndMenu.Finished += FinishRound;
			m_view.Hud.ResetPressed += m_maze.Restart;
			m_view.ExitButton.onClick.AddListener(OnExit);
			m_view.Fit();
			m_view.ShowTitle();
			m_audio.PlayMusic();
		}

		public override void UnloadUI()
		{
			if (m_maze != null)
			{
				m_maze.Finished -= OnMazeFinished;
			}
			base.UnloadUI();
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
				SetPaused(flag);
				if (flag)
				{
					SetCoins(GetTotalCoins());
				}
			}
			if (flag)
			{
				return;
			}
			m_input.Update();
			m_view.TitleMenu.SetDevice(m_input.Device);
			m_view.Touch.Visible = Application.isMobilePlatform && m_maze.Running && m_input.Device != mg_ti_EDevice.Pad;
			ReadScreenControls();
			if (m_input.Exit || (m_input.Cancel && m_view.TitleMenu.InstructionsOpen && m_view.TitleMenu.Page.CancelButton == null))
			{
				OnExit();
				return;
			}
			m_focus.Update(m_view.TopPanel(), m_input);
			if (m_maze.Running)
			{
				UpdateMaze();
			}
			for (int i = 0; i < m_view.Arrows.Length; i++)
			{
				m_view.Arrows[i].Light(m_input.IsHeld(i));
			}
			if (!m_maze.Running)
			{
				m_input.EndStep();
			}
		}

		private void ReadScreenControls()
		{
			for (int i = 0; i < m_held.Length; i++)
			{
				if (m_view.Arrows[i].Held || m_view.Touch.Pressed(i))
				{
					m_input.Hold(i);
				}
			}
			if (!m_view.SteerArea.Held)
			{
				return;
			}
			Vector2 vector = m_logic.ScreenToWorld(m_view.SteerArea.ScreenPosition) - m_maze.PlayerPosition;
			if (Mathf.RoundToInt(vector.x) != 0 || Mathf.RoundToInt(vector.y) != 0)
			{
				if (Mathf.Abs(vector.x) > Mathf.Abs(vector.y))
				{
					m_input.Hold((vector.x > 0f) ? mg_ti_Input.RIGHT : mg_ti_Input.LEFT);
				}
				else
				{
					m_input.Hold((vector.y > 0f) ? mg_ti_Input.UP : mg_ti_Input.DOWN);
				}
			}
		}

		private void UpdateMaze()
		{
			if (m_input.Reset)
			{
				m_audio.Play(mg_ti_ESound.Reset);
				m_maze.Restart();
			}
			m_accumulator = Mathf.Min(m_accumulator + Time.unscaledDeltaTime, mg_ti_Constants.STEP * mg_ti_Constants.MAX_STEPS);
			while (m_accumulator >= mg_ti_Constants.STEP && m_maze.Running)
			{
				m_accumulator -= mg_ti_Constants.STEP;
				for (int i = 0; i < m_held.Length; i++)
				{
					m_held[i] = m_input.IsHeld(i);
				}
				m_maze.Step(m_held);
				m_input.EndStep();
			}
			m_view.Hud.Show(m_maze);
		}

		private void StartGame()
		{
			m_accumulator = 0f;
			m_view.ShowGame();
			m_maze.StartGame();
			m_view.Hud.Show(m_maze);
		}

		private void OnMazeFinished()
		{
			m_view.ShowEnd(m_maze);
		}

		private void FinishRound()
		{
			m_coins += m_maze.Coins;
			m_view.ShowTitle();
		}

		private void OnExit()
		{
			if (m_view.TitleMenu.InstructionsOpen)
			{
				m_view.TitleMenu.ShowPage(0);
				return;
			}
			m_coins = GetTotalCoins();
			EndGame();
		}

		private int GetTotalCoins()
		{
			return m_coins + ((m_maze.Running || m_view.EndMenu.IsOpen) ? m_maze.Coins : 0);
		}

		private void SetPaused(bool _paused)
		{
			m_paused = _paused;
			m_audio.SetPaused(_paused);
			SetPaused(m_logic, _paused);
			SetPaused(m_view, _paused);
		}

		private static void SetPaused(Component _root, bool _paused)
		{
			foreach (Animator animator in _root.GetComponentsInChildren<Animator>(true))
			{
				animator.speed = _paused ? 0f : 1f;
			}
		}

		private void EndGame()
		{
			if (m_ended)
			{
				return;
			}
			m_ended = true;
			m_audio.StopAll();
			if (m_maze.Running)
			{
				m_maze.EndGame();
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
