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

		private readonly mg_ti_LevelStore m_store = new mg_ti_LevelStore();

		private bool m_paused;

		private bool m_ended;

		private bool m_fromList;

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
			m_view.TitleMenu.MakerOpened += m_view.ShowLevels;
			m_view.LevelList.Init(m_store, m_logic);
			m_view.LevelList.Closed += m_view.ShowTitle;
			m_view.LevelList.PlayRequested += delegate(mg_ti_LevelData _level)
			{
				m_fromList = true;
				PlayLevel(_level);
			};
			m_view.LevelList.Deleted += m_view.LevelMaker.Forget;
			m_view.LevelList.EditRequested += delegate(int _slot)
			{
				m_view.LevelMaker.Slot = _slot;
				m_view.ShowMaker();
			};
			m_view.LevelMaker.Init(m_store, m_logic);
			m_view.LevelMaker.Closed += delegate
			{
				m_view.LevelList.Slot = m_view.LevelMaker.Slot;
				m_view.ShowLevels();
			};
			m_view.LevelMaker.TestRequested += TestLevel;
			m_view.LevelMaker.PlayRequested += delegate(mg_ti_LevelData _level)
			{
				m_fromList = false;
				PlayLevel(_level);
			};
			m_store.Load();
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
			bool flag2 = !Application.isMobilePlatform || !(m_view.LevelMaker.IsOpen || m_view.LevelList.IsOpen);
			for (int j = 0; j < m_view.Arrows.Length; j++)
			{
				if (m_view.Arrows[j].gameObject.activeSelf != flag2)
				{
					m_view.Arrows[j].gameObject.SetActive(flag2);
				}
			}
			ReadScreenControls();
			if (m_view.LevelMaker.IsOpen && (m_input.Exit || m_input.Cancel))
			{
				m_view.LevelMaker.Back();
				return;
			}
			if (m_view.LevelList.IsOpen && m_input.Exit)
			{
				m_view.LevelList.Back();
				return;
			}
			if (m_maze.IsCustom && m_maze.Running && m_input.Exit)
			{
				LeaveCustom();
				return;
			}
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

		private void TestLevel(mg_ti_LevelData _level)
		{
			m_fromList = false;
			StartCustom(_level, true);
		}

		private void PlayLevel(mg_ti_LevelData _level)
		{
			StartCustom(_level, false);
		}

		private void StartCustom(mg_ti_LevelData _level, bool _testing)
		{
			m_accumulator = 0f;
			m_view.ShowGame();
			m_maze.StartCustom(_level, _testing);
			m_view.Hud.Show(m_maze);
		}

		private void LeaveCustom()
		{
			if (m_maze.Testing)
			{
				m_view.LevelMaker.TestFinished(false);
			}
			else
			{
				m_coins += m_maze.Coins;
			}
			m_maze.EndGame();
			ShowCustomReturn();
		}

		private void ShowCustomReturn()
		{
			if (m_fromList)
			{
				m_view.ShowLevels();
				return;
			}
			m_view.ShowMaker();
		}

		private void OnMazeFinished()
		{
			if (m_maze.Testing)
			{
				m_view.LevelMaker.TestFinished(true);
				m_view.ShowMaker();
				return;
			}
			m_view.ShowEnd(m_maze);
		}

		private void FinishRound()
		{
			m_coins += m_maze.Coins;
			if (m_maze.IsCustom)
			{
				ShowCustomReturn();
				return;
			}
			m_view.ShowTitle();
		}

		private void OnExit()
		{
			if (m_maze.IsCustom && m_maze.Running)
			{
				LeaveCustom();
				return;
			}
			if (m_view.LevelMaker.IsOpen)
			{
				m_view.LevelMaker.Back();
				return;
			}
			if (m_view.LevelList.IsOpen)
			{
				m_view.LevelList.Back();
				return;
			}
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
