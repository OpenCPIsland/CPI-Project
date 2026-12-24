using System;
using System.Collections;
using System.Collections.Generic;
using DevonLocalization.Core;
using Disney.MobileNetwork;
using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace PuffleScape
{
	public class mg_ps_GameScreen : MinigameScreen
	{
		private const string BUNDLE = "classicminigames/mg-pufflescape.sa.unity3d.txt";

		private static T LoadFromBundle<T>(string _path) where T : UnityEngine.Object
		{
			AsyncOperationHandle<IList<IResourceLocation>> locations = Addressables.LoadResourceLocationsAsync(new List<object> { _path, BUNDLE }, Addressables.MergeMode.Intersection, typeof(T));
			IList<IResourceLocation> found = locations.WaitForCompletion();
			T asset = (found != null && found.Count > 0) ? Addressables.LoadAssetAsync<T>(found[0]).WaitForCompletion() : null;
			Addressables.Release(locations);
			return asset;
		}

		private const float PAD_CURSOR_SPEED = 520f;

		private const string LEVEL_TOKEN = "pausescreen_levelnum_text";

		private const string WIN_LEVEL_TOKEN = "winscreen_level_text";

		private const string WIN_COMPLETE_TOKEN = "winscreen_complete_text";

		private mg_ps_ScreenView m_view;

		private mg_ps_GameLogic m_logic;

		private mg_ps_Audio m_audio;

		private mg_ps_Input m_input;

		private mg_ps_Focus m_focus;

		private mg_ps_Intro m_intro;

		private Vector2 m_padCursor;

		private int m_puffle;

		private bool m_busy;

		private bool m_ended;

		private bool m_suspended;

		public mg_ps_GameScreen()
		{
			HasPauseButton = false;
		}

		public override void LoadUI(Dictionary<string, string> propertyList = null)
		{
			base.LoadUI(propertyList);
			mg_PuffleScape active = MinigameManager.GetActive<mg_PuffleScape>();
			m_logic = active.Logic;
			m_audio = active.Audio;
			m_view = GetComponentInChildren<mg_ps_ScreenView>(true);
			m_input = new mg_ps_Input(m_view.transform);
			m_focus = new mg_ps_Focus(m_view.PadCursor);
			m_view.Fit();
			m_view.HideAll();
			AddListeners();
			m_view.LevelSelect.Init(m_logic.Config, m_logic.Progress);
			m_logic.Progress.Loaded += m_view.LevelSelect.OnProgressLoaded;
			m_logic.Progress.Load();
			m_audio.SetMusicVolume(mg_ps_Constants.MENU_VOLUME);
			m_audio.PlayNormalMusic();
			m_view.PuffleSelect.Open();
		}

		public override void UnloadUI()
		{
			if (m_logic != null)
			{
				m_logic.LevelStarted -= OnLevelStarted;
				m_logic.LevelCompleted -= OnLevelCompleted;
				m_logic.KeyExpired -= OnKeyExpired;
				m_logic.HintsWereUnlocked -= OnHintsUnlocked;
				m_logic.Progress.Loaded -= m_view.LevelSelect.OnProgressLoaded;
			}
			base.UnloadUI();
		}

		public override void OnPoppedToTop(string _previousTop)
		{
			base.OnPoppedToTop(_previousTop);
			if (m_view == null)
			{
				return;
			}
			m_view.Hud.RefreshButtons();
			if (m_view.LevelSelect.IsOpen)
			{
				m_view.LevelSelect.ShowTab(m_view.LevelSelect.Tab);
			}
		}

		private void AddListeners()
		{
			m_logic.LevelStarted += OnLevelStarted;
			m_logic.LevelCompleted += OnLevelCompleted;
			m_logic.KeyExpired += OnKeyExpired;
			m_logic.HintsWereUnlocked += OnHintsUnlocked;
			m_view.PuffleSelect.Chosen += OnPuffleChosen;
			m_view.PuffleSelect.Closed += EndGame;
			m_view.LevelSelect.LevelChosen += OnLevelChosen;
			m_view.LevelSelect.InstructionsChosen += m_view.Instructions.Open;
			m_view.LevelSelect.Closed += EndGame;
			m_view.Hud.PausePressed += PauseLevel;
			m_view.Hud.HintPressed += ToggleHints;
			m_view.Countdown.Started += OnCountdownFinished;
			m_view.PauseMenu.Resumed += ResumeLevel;
			m_view.PauseMenu.Retried += RetryLevel;
			m_view.PauseMenu.LevelSelectChosen += ReturnToLevelSelect;
			m_view.TimeUpMenu.Retried += RetryLevel;
			m_view.TimeUpMenu.LevelSelectChosen += ReturnToLevelSelect;
			m_view.WinMenu.Retried += RetryLevel;
			m_view.WinMenu.NextChosen += StartNextLevel;
			m_view.WinMenu.LevelSelectChosen += ReturnToLevelSelect;
			m_view.FinalWinMenu.LevelSelectChosen += ReturnToLevelSelect;
		}

		private void Update()
		{
			if (m_view == null || m_ended)
			{
				return;
			}
			m_view.Fit();
			bool flag = MinigameManager.IsPaused || UIManager.Instance.GetTopScreen() != this;
			if (flag != m_suspended)
			{
				m_suspended = flag;
				m_audio.SetPaused(flag);
				if (flag)
				{
					SetCoins(m_logic.Progress.Coins);
				}
			}
			if (flag)
			{
				return;
			}
			m_input.Update();
			m_view.Instructions.SetDevice(m_input.Device);
			UpdatePanels();
			UpdatePlay();
		}

		private void UpdatePanels()
		{
			mg_ps_Panel mg_ps_Panel = m_busy ? null : m_view.TopPanel();
			if (mg_ps_Panel == m_view.LevelSelect && mg_ps_Panel != null && m_input.TabStep != 0)
			{
				m_view.LevelSelect.ShowTab(m_view.LevelSelect.Tab + m_input.TabStep);
				m_focus.Clear();
				m_audio.Play(mg_ps_ESound.Click);
			}
			if (mg_ps_Panel == m_view.PauseMenu && mg_ps_Panel != null && mg_ps_Panel.AcceptsInput && m_input.Pause)
			{
				ResumeLevel();
				return;
			}
			m_focus.Update(mg_ps_Panel, m_input);
		}

		private void UpdatePlay()
		{
			bool flag = m_logic.Level != null && !m_logic.IsFrozen && !m_busy;
			bool flag2 = flag && m_input.Device == mg_ps_EDevice.Pad;
			m_view.Touch.Visible = flag && m_input.Device == mg_ps_EDevice.Touch;
			if (m_view.PlayCursor.gameObject.activeSelf != flag2)
			{
				m_view.PlayCursor.gameObject.SetActive(flag2);
			}
			if (m_busy || m_logic.Level == null)
			{
				return;
			}
			if (m_input.Pause && m_view.TopPanel() == null && !m_logic.IsFalling)
			{
				PauseLevel();
				return;
			}
			if (!flag)
			{
				return;
			}
			int direction = m_input.Direction;
			m_logic.Direction = (direction != 0) ? direction : m_view.Touch.Direction;
			if (m_input.Hint)
			{
				ToggleHints();
			}
			if (m_input.Retry)
			{
				RetryLevel();
				return;
			}
			if (flag2)
			{
				UpdatePadCursor();
				return;
			}
			UpdatePointer();
		}

		private void UpdatePointer()
		{
			if (!m_input.HasPointer)
			{
				m_logic.Release();
				m_logic.ClearHover();
				return;
			}
			Vector2 position = m_logic.ScreenToWorld(m_input.Pointer);
			if (m_input.PointerPressed)
			{
				m_logic.Grab(position, m_input.Device == mg_ps_EDevice.Touch);
			}
			else if (!m_input.PointerHeld)
			{
				m_logic.Release();
				if (m_input.Device == mg_ps_EDevice.Mouse)
				{
					m_logic.Hover(position);
				}
			}
			else
			{
				m_logic.Drag(position);
			}
		}

		private void UpdatePadCursor()
		{
			m_padCursor += m_input.PadCursor * PAD_CURSOR_SPEED * Time.deltaTime;
			m_padCursor.x = Mathf.Clamp(m_padCursor.x, mg_ps_Constants.STAGE_W * -0.5f, mg_ps_Constants.STAGE_W * 0.5f);
			m_padCursor.y = Mathf.Clamp(m_padCursor.y, mg_ps_Constants.STAGE_H * -0.5f, mg_ps_Constants.STAGE_H * 0.5f);
			m_view.PlayCursor.anchoredPosition = m_padCursor;
			Vector2 position = m_padCursor / mg_ps_Constants.PIXELS_PER_UNIT;
			if (m_input.PadGrabPressed)
			{
				m_logic.Grab(position, true);
			}
			else if (!m_input.PadGrabHeld)
			{
				m_logic.Release();
				m_logic.Hover(position);
			}
			else
			{
				m_logic.Drag(position);
			}
		}

		private void OnPuffleChosen(string _name)
		{
			m_puffle = Mathf.Max(0, Array.IndexOf(m_logic.Config.Puffles, _name));
			m_logic.SetPuffleColor(_name);
			m_intro = UnityEngine.Object.Instantiate(LoadFromBundle<GameObject>(mg_ps_Constants.PUFFLE_ROOT + "mg_ps_pf_Intro_" + _name), m_view.IntroRoot, false).GetComponent<mg_ps_Intro>();
			m_intro.Finished += OnIntroFinished;
			m_view.PuffleSelect.Close();
			m_busy = true;
		}

		private void OnIntroFinished()
		{
			m_busy = false;
			m_view.LevelSelect.Open();
			UnityEngine.Object.Destroy(m_intro.gameObject);
			m_intro = null;
		}

		private void OnLevelChosen(int _level, bool _extreme)
		{
			FadeThen(delegate
			{
				m_view.LevelSelect.Close();
				m_logic.StartLevel(_level, _extreme);
			});
		}

		private void OnLevelStarted()
		{
			m_padCursor = Vector2.zero;
			m_view.Hud.Show(m_logic.Level.HintsAvailable, m_logic.HintsUnlocked);
			m_view.Hud.SetPaused(false);
			m_view.Countdown.Stop();
			if (m_logic.IsExtreme)
			{
				m_view.Countdown.Begin();
				m_audio.PlayExtremeMusic();
			}
			else
			{
				m_audio.PlayNormalMusic();
			}
			m_audio.SetMusicVolume(1f);
		}

		private void OnCountdownFinished()
		{
			m_logic.SetFrozen(false);
		}

		private void OnHintsUnlocked()
		{
			m_view.Hud.SetHintsEnabled(true);
			Vector2 vector = m_view.Hud.HintPosition() / mg_ps_Constants.PIXELS_PER_UNIT;
			m_logic.CreateBling(vector);
			m_logic.CreatePoof(vector);
		}

		private void ToggleHints()
		{
			if (m_logic.HintsUnlocked && !m_logic.IsFrozen)
			{
				m_logic.SetHintsVisible(!m_logic.Level.HintsVisible);
				m_view.Hud.MarkHintsUsed();
			}
		}

		private void PauseLevel()
		{
			if (!m_busy && m_view.TopPanel() == null && !m_logic.IsFalling)
			{
				m_view.Countdown.IsPaused = true;
				m_logic.SetFrozen(true);
				m_view.Hud.SetPaused(true);
				m_audio.SetMusicVolume(mg_ps_Constants.MENU_VOLUME);
				m_audio.Play(mg_ps_ESound.PauseOpen);
				m_audio.SetSnoring(true);
				m_view.PauseMenu.Show(Translate(LEVEL_TOKEN) + " " + (m_logic.LevelIndex + 1), m_puffle);
			}
		}

		private void ResumeLevel()
		{
			m_view.PauseMenu.SlideOut();
			m_audio.SetSnoring(false);
			m_audio.Play(mg_ps_ESound.PauseClose);
			m_audio.SetMusicVolume(1f);
			m_view.Hud.SetPaused(false);
			m_view.Countdown.IsPaused = false;
			if (!m_view.Countdown.IsCounting)
			{
				m_logic.SetFrozen(false);
			}
		}

		private void RetryLevel()
		{
			FadeThen(delegate
			{
				m_view.ClosePlayPanels();
				m_logic.Restart();
			});
		}

		private void StartNextLevel()
		{
			FadeThen(delegate
			{
				m_view.ClosePlayPanels();
				m_logic.StartLevel(m_logic.LevelIndex + 1, false);
			});
		}

		private void ReturnToLevelSelect()
		{
			FadeThen(delegate
			{
				m_view.ClosePlayPanels();
				m_view.Countdown.Stop();
				m_view.Hud.Hide();
				m_logic.UnloadLevel();
				m_audio.PlayNormalMusic();
				m_audio.SetMusicVolume(mg_ps_Constants.MENU_VOLUME);
				m_view.LevelSelect.Open();
			});
		}

		private void OnKeyExpired()
		{
			m_view.Hud.SetPaused(true);
			m_audio.SetMusicVolume(mg_ps_Constants.MENU_VOLUME);
			m_view.TimeUpMenu.Open();
		}

		private void OnLevelCompleted()
		{
			int levelIndex = m_logic.LevelIndex;
			mg_ps_Config.Level level = m_logic.Config.Levels[levelIndex];
			m_view.Hud.SetPaused(true);
			m_view.Countdown.Stop();
			m_audio.SetMusicVolume(mg_ps_Constants.MENU_VOLUME);
			m_audio.Play(mg_ps_ESound.LevelComplete);
			if (m_logic.IsFinalLevel)
			{
				m_view.FinalWinMenu.Show(null, 0f, m_puffle, m_logic.PuffleOs, level.PuffleOs, false, false, false);
				return;
			}
			bool next = !m_logic.IsExtreme && levelIndex + 1 < m_logic.Config.Levels.Length;
			string level2 = Translate(WIN_LEVEL_TOKEN) + " " + (levelIndex + 1) + " " + Translate(WIN_COMPLETE_TOKEN);
			m_view.WinMenu.Show(level2, m_logic.ElapsedTime, m_puffle, m_logic.PuffleOs, level.PuffleOs, m_logic.HasBunch, next, !m_logic.IsExtreme && level.HasExtreme);
		}

		private void FadeThen(System.Action _action)
		{
			if (!m_busy && !m_ended)
			{
				m_busy = true;
				m_audio.SetSnoring(false);
				StartCoroutine(Fade(_action));
			}
		}

		private IEnumerator Fade(System.Action _action)
		{
			m_logic.Direction = 0;
			m_view.Fade.gameObject.SetActive(true);
			for (float time = 0f; time < mg_ps_Constants.FADE_TIME; time += Time.unscaledDeltaTime)
			{
				SetFade(time / mg_ps_Constants.FADE_TIME);
				yield return null;
			}
			SetFade(1f);
			yield return null;
			_action();
			yield return null;
			m_view.Fade.gameObject.SetActive(false);
			m_busy = false;
		}

		private void SetFade(float _alpha)
		{
			m_view.Fade.color = new Color(0f, 0f, 0f, _alpha);
		}

		private static string Translate(string _token)
		{
			return Service.IsSet<Localizer>() ? Service.Get<Localizer>().GetTokenTranslation(mg_ps_Constants.TOKEN_PREFIX + _token).Trim() : string.Empty;
		}

		private void EndGame()
		{
			if (m_ended || m_busy)
			{
				return;
			}
			m_ended = true;
			m_audio.StopAll();
			SetCoins(m_logic.Progress.Coins);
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
