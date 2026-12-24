using System.Collections.Generic;
using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace PuffleLaunch
{
	public class mg_pl_GameScreen : MinigameScreen
	{
		private const string BUNDLE = "classicminigames/mg-pufflelaunch.sa.unity3d.txt";

		private static T LoadFromBundle<T>(string _path) where T : UnityEngine.Object
		{
			AsyncOperationHandle<IList<IResourceLocation>> locations = Addressables.LoadResourceLocationsAsync(new List<object> { _path, BUNDLE }, Addressables.MergeMode.Intersection, typeof(T));
			IList<IResourceLocation> found = locations.WaitForCompletion();
			T asset = (found != null && found.Count > 0) ? Addressables.LoadAssetAsync<T>(found[0]).WaitForCompletion() : null;
			Addressables.Release(locations);
			return asset;
		}

		private mg_pl_ScreenView m_view;

		private mg_pl_Audio m_audio;

		private mg_pl_Input m_input;

		private mg_pl_Page[] m_pages;

		private mg_pl_EScreen m_screen;

		private mg_pl_EDevice m_device;

		private mg_pl_Level m_levelPrefab;

		private int m_level;

		private int m_loadingFrames;

		private int m_coins;

		private float m_time;

		private bool m_paused;

		private bool m_ended;

		public mg_pl_Progress Progress
		{
			get;
			private set;
		}

		public mg_pl_EPuffle Puffle
		{
			get;
			private set;
		}

		public mg_pl_Config Config
		{
			get
			{
				return m_view.Config;
			}
		}

		private int LevelCoins
		{
			get
			{
				return (m_view.World.Level != null) ? Config.GetCoins(m_view.World.PuffleOs) : 0;
			}
		}

		public mg_pl_GameScreen()
		{
			HasPauseButton = false;
		}

		public override void LoadUI(Dictionary<string, string> propertyList = null)
		{
			base.LoadUI(propertyList);
			m_view = GetComponentInChildren<mg_pl_ScreenView>(true);
			m_audio = MinigameManager.GetActive<mg_PuffleLaunch>().Audio;
			m_input = new mg_pl_Input();
			Progress = new mg_pl_Progress(Config);
			m_view.Fit();
			m_view.World.Init(this, Config, m_audio, m_input);
			m_view.World.Hud.ExitButton.Clicked += OnExitClicked;
			m_pages = new mg_pl_Page[4] { m_view.PuffleSelect, m_view.Cutscene, m_view.LevelSelect, m_view.Loading };
			foreach (mg_pl_Page page in m_pages)
			{
				page.Init(this, m_audio, m_input);
				if (page.ExitButton != null)
				{
					page.ExitButton.Clicked += OnExitClicked;
				}
			}
			m_device = m_input.Device;
			Show(mg_pl_EScreen.PUFFLE_SELECT);
			m_view.PuffleSelect.Open();
			Progress.Loaded += OnProgressLoaded;
			Progress.Load();
			Draw();
		}

		private void OnProgressLoaded()
		{
			if (m_ended || m_view == null)
			{
				return;
			}
			if (m_screen == mg_pl_EScreen.PUFFLE_SELECT)
			{
				m_view.PuffleSelect.ShowCannon();
			}
			m_view.LevelSelect.RefreshProgress();
		}

		private void Show(mg_pl_EScreen _screen)
		{
			m_screen = _screen;
			foreach (mg_pl_Page page in m_pages)
			{
				if (page.IsOpen)
				{
					page.Close();
				}
			}
		}

		public void ChoosePuffle(mg_pl_EPuffle _puffle)
		{
			Puffle = _puffle;
			Show(mg_pl_EScreen.CUTSCENE);
			m_view.Cutscene.Open();
		}

		public void OpenLevelSelect(int _level, mg_pl_Result _result)
		{
			Show(mg_pl_EScreen.LEVEL_SELECT);
			m_audio.SetMusic(mg_pl_EMusic.GAME);
			m_view.LevelSelect.Open(_level, _result);
		}

		public void StartLevel(int _level)
		{
			m_level = _level;
			m_loadingFrames = 0;
			m_levelPrefab = LoadFromBundle<GameObject>(mg_pl_Constants.LEVEL_PATH + Config.Levels[_level].Name).GetComponent<mg_pl_Level>();
			Show(mg_pl_EScreen.LEVEL);
			m_view.Loading.Open(m_levelPrefab.Sky);
		}

		public void CompleteLevel()
		{
			mg_pl_World world = m_view.World;
			mg_pl_Result result = Progress.Complete(m_level, world.PuffleOs, world.TotalPuffleOs, world.Frames);
			LeaveLevel(result);
		}

		private void LeaveLevel(mg_pl_Result _result)
		{
			m_coins += LevelCoins;
			m_view.World.Unload();
			OpenLevelSelect(m_level, _result);
			SetCoins(m_coins);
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
					SetCoins(m_coins + LevelCoins);
				}
			}
			if (flag)
			{
				return;
			}
			m_input.Update();
			if (m_input.Device != m_device)
			{
				SetDevice(m_input.Device);
			}
			if (m_input.Exit)
			{
				Exit();
				return;
			}
			foreach (mg_pl_Page page in m_pages)
			{
				if (page.IsOpen)
				{
					page.ReadInput();
					break;
				}
			}
			m_time += Mathf.Min(Time.unscaledDeltaTime, mg_pl_Constants.MAX_FRAME_TIME);
			while (m_time >= mg_pl_Constants.FRAME_TIME && !m_ended)
			{
				m_time -= mg_pl_Constants.FRAME_TIME;
				Tick();
			}
			Draw();
		}

		private void Tick()
		{
			mg_pl_EScreen screen = m_screen;
			foreach (mg_pl_Page page in m_pages)
			{
				if (page.IsOpen)
				{
					page.Tick();
					if (m_screen != screen)
					{
						return;
					}
				}
			}
			if (m_screen != mg_pl_EScreen.LEVEL)
			{
				m_input.ClearPresses();
			}
			else if (m_loadingFrames < Config.LoadingFrames)
			{
				Load();
			}
			else
			{
				m_view.World.Tick();
			}
		}

		private void Load()
		{
			m_loadingFrames++;
			m_input.ClearPresses();
			if (m_view.World.Level == null)
			{
				m_view.World.Load(m_levelPrefab);
			}
			if (m_loadingFrames >= Config.LoadingFrames)
			{
				m_view.Loading.Fade();
			}
		}

		private void Draw()
		{
			foreach (mg_pl_Page page in m_pages)
			{
				page.Draw();
			}
		}

		private void SetDevice(mg_pl_EDevice _device)
		{
			m_device = _device;
			foreach (mg_pl_Page page in m_pages)
			{
				page.RefreshTexts();
			}
			if (m_view.World.Level != null)
			{
				m_view.World.RefreshTexts();
			}
			m_view.LevelSelect.RefreshProgress();
		}

		private void OnExitClicked(mg_pl_Button _button)
		{
			if (!m_paused && !m_ended)
			{
				Exit();
			}
		}

		private void Exit()
		{
			if (m_screen == mg_pl_EScreen.LEVEL)
			{
				if (m_view.World.Level != null)
				{
					LeaveLevel(null);
				}
				return;
			}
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
