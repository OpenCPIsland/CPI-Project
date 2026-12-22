using System.Collections.Generic;
using ClubPenguin.Classic;
using DevonLocalization.Core;
using Disney.MobileNetwork;
using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using UnityEngine;
using UnityEngine.UI;

namespace AquaGrabber
{
	public class mg_ag_GameScreen : MinigameScreen
	{
		private const string GAME_ID = "mg_AquaGrabber";

		private const int MAX_STEPS = 4;

		private RectTransform m_stage;

		private Camera m_camera;

		private mg_ag_ScreenAssets m_assets;

		private mg_ag_Audio m_audio;

		private mg_ag_Game m_game;

		private readonly mg_ag_Input m_input = new mg_ag_Input();

		private GameObject m_touch;

		private mg_ag_TouchControls m_touchControls;

		private bool m_touchVisible = true;

		private mg_ag_PuffleToggle m_puffleToggle;

		private double m_accumulator;

		private bool m_ended;

		private bool m_endPending;

		private bool m_paused;

		private int m_coins;

		private readonly HashSet<int> m_challenges = new HashSet<int>();

		private bool m_unloaded;

		private bool m_waitingForProgress;

		private float m_progressRequestTime;

		private const float PROGRESS_TIMEOUT = 5f;

		public mg_ag_GameScreen()
		{
			HasPauseButton = false;
		}

		public override void LoadUI(Dictionary<string, string> propertyList = null)
		{
			base.LoadUI(propertyList);
			m_assets = GetComponentInChildren<mg_ag_ScreenAssets>(true);
			Canvas componentInParent = GetComponentInParent<Canvas>();
			if (componentInParent != null)
			{
				m_camera = (componentInParent.renderMode == RenderMode.ScreenSpaceOverlay) ? null : componentInParent.worldCamera;
			}
			RectTransform parent = (RectTransform)base.transform;
			GameObject gameObject = new GameObject("mg_ag_Backdrop", typeof(RectTransform));
			RectTransform rectTransform = (RectTransform)gameObject.transform;
			rectTransform.SetParent(parent, false);
			rectTransform.SetAsFirstSibling();
			rectTransform.anchorMin = Vector2.zero;
			rectTransform.anchorMax = Vector2.one;
			rectTransform.offsetMin = Vector2.zero;
			rectTransform.offsetMax = Vector2.zero;
			Image image = gameObject.AddComponent<Image>();
			image.color = Color.black;
			image.raycastTarget = false;
			GameObject gameObject2 = new GameObject("mg_ag_Stage", typeof(RectTransform));
			m_stage = (RectTransform)gameObject2.transform;
			m_stage.SetParent(parent, false);
			m_stage.SetSiblingIndex(1);
			m_stage.anchorMin = new Vector2(0.5f, 0.5f);
			m_stage.anchorMax = new Vector2(0.5f, 0.5f);
			m_stage.pivot = new Vector2(0f, 1f);
			m_stage.sizeDelta = new Vector2(mg_ag_Constants.STAGE_W, mg_ag_Constants.STAGE_H);
			gameObject2.AddComponent<RectMask2D>();
			FitStage();
			m_audio = new mg_ag_Audio();
			mg_AquaGrabber active = MinigameManager.GetActive<mg_AquaGrabber>();
			m_audio.Init(base.transform, (active != null) ? active.SoundBank : null);
			mg_ag_Assets mg_ag_Assets = new mg_ag_Assets();
			mg_ag_Assets.Screen = m_assets;
			mg_ag_Assets.PenguinColor = PenguinColor();
			mg_ag_Clip.Assets = mg_ag_Assets;
			if (mg_ag_Constants.IS_MOBILE && m_assets != null && m_assets.TouchControls != null)
			{
				m_touch = Object.Instantiate(m_assets.TouchControls, base.transform, false);
				m_touchControls = m_touch.GetComponent<mg_ag_TouchControls>();
			}
			LoadChallenges();
		}

		private void StartHost()
		{
			m_game = new mg_ag_Game();
			m_game.Locale = LocaleId();
			m_game.Input = m_input;
			m_game.Audio = m_audio;
			m_game.Translate = Translate;
			m_game.OnMusic = OnMusic;
			m_game.OnGameOver = OnGameOver;
			m_game.ChallengeDone = (int _level, int _challenge) => m_challenges.Contains(_level * 10 + _challenge);
			m_game.ChallengeCompleted = OnChallengeCompleted;
			m_game.Start(m_stage);
			m_accumulator = 0.0;
			GameObject prefab = Resources.Load<GameObject>(mg_ag_Constants.PUFFLE_TOGGLE);
			if (prefab != null)
			{
				m_puffleToggle = Object.Instantiate(prefab, m_stage, false).GetComponent<mg_ag_PuffleToggle>();
			}
			if (m_puffleToggle != null)
			{
				m_puffleToggle.transform.SetAsLastSibling();
				m_puffleToggle.Set(m_game.HasPuffle);
				m_puffleToggle.OnChanged = OnPuffleToggle;
				m_puffleToggle.SetVisible(false);
			}
		}

		public override void UnloadUI()
		{
			m_unloaded = true;
			m_input.ReleaseAll();
			if (m_game != null)
			{
				m_game.Destroy();
				m_game = null;
			}
			if (m_audio != null)
			{
				m_audio.Destroy();
				m_audio = null;
			}
			if (m_puffleToggle != null)
			{
				Object.Destroy(m_puffleToggle.gameObject);
				m_puffleToggle = null;
			}
			if (m_touch != null)
			{
				Object.Destroy(m_touch);
				m_touch = null;
				m_touchControls = null;
			}
			base.UnloadUI();
		}

		private void FitStage()
		{
			if (m_stage == null)
			{
				return;
			}
			Rect rect = ((RectTransform)base.transform).rect;
			if (!(rect.width <= 0f) && !(rect.height <= 0f))
			{
				float num = Mathf.Min(rect.width / mg_ag_Constants.STAGE_W, rect.height / mg_ag_Constants.STAGE_H);
				m_stage.localScale = new Vector3(num, num, 1f);
				m_stage.anchoredPosition = new Vector2((0f - mg_ag_Constants.STAGE_W) * num * 0.5f, mg_ag_Constants.STAGE_H * num * 0.5f);
			}
		}

		private void Update()
		{
			FitStage();
			if (m_waitingForProgress && Time.unscaledTime - m_progressRequestTime > PROGRESS_TIMEOUT)
			{
				m_waitingForProgress = false;
				StartHost();
			}
			if (m_game == null || m_ended)
			{
				return;
			}
			bool flag = MinigameManager.IsPaused || UIManager.Instance.GetTopScreen() != this;
			if (flag != m_paused)
			{
				m_paused = flag;
				m_audio.SetPaused(flag);
				if (flag)
				{
					m_input.ReleaseAll();
				}
			}
			UpdateTouch();
			if (m_puffleToggle != null)
			{
				m_puffleToggle.SetVisible(!m_paused && m_game.PuffleToggleVisible());
			}
			if (!m_paused)
			{
				m_input.Update(m_stage, m_camera, (m_touch != null) ? m_touch.transform : null);
				m_accumulator += Mathf.Min(Time.unscaledDeltaTime, 0.25f) * 1000.0;
				int num = 0;
				while (m_accumulator >= mg_ag_Constants.FRAME_MS && num < MAX_STEPS && !m_endPending)
				{
					m_accumulator -= mg_ag_Constants.FRAME_MS;
					m_game.Step();
					num++;
				}
				if (num == MAX_STEPS)
				{
					m_accumulator = 0.0;
				}
				m_audio.Update();
			}
			if (m_endPending)
			{
				FinishGame();
				return;
			}
		}

		private void UpdateTouch()
		{
			if (m_touchControls != null)
			{
				bool flag = !m_paused && m_game.InGame();
				if (m_touchVisible != flag)
				{
					m_touchVisible = flag;
					m_touchControls.SetVisible(flag);
				}
			}
		}

		private string Translate(string _id)
		{
			if (!Service.IsSet<Localizer>())
			{
				return null;
			}
			Localizer localizer = Service.Get<Localizer>();
			if (mg_ag_Constants.IS_MOBILE && System.Array.IndexOf(mg_ag_Constants.MOBILE_TOKENS, _id) >= 0)
			{
				string text = mg_ag_Constants.TOKEN_PREFIX + _id + mg_ag_Constants.MOBILE_SUFFIX;
				string tokenTranslation = localizer.GetTokenTranslation(text);
				if (!string.IsNullOrEmpty(tokenTranslation) && tokenTranslation != text)
				{
					return tokenTranslation;
				}
			}
			string text2 = mg_ag_Constants.TOKEN_PREFIX + _id;
			string tokenTranslation2 = localizer.GetTokenTranslation(text2);
			if (!string.IsNullOrEmpty(tokenTranslation2) && tokenTranslation2 != text2)
			{
				return tokenTranslation2;
			}
			return null;
		}

		private static string LocaleId()
		{
			if (Service.IsSet<Localizer>())
			{
				switch (Service.Get<Localizer>().Language)
				{
				case DevonLocalization.Core.Language.pt_BR:
					return "pt";
				case DevonLocalization.Core.Language.fr_FR:
					return "fr";
				case DevonLocalization.Core.Language.es_LA:
					return "es";
				}
			}
			return "en";
		}

		private static Color PenguinColor()
		{
			if (MinigameManager.Instance == null)
			{
				return new Color(0f, 0.2f, 0.4f, 1f);
			}
			Color penguinColor = MinigameManager.Instance.GetPenguinColor();
			penguinColor.a = 1f;
			return penguinColor;
		}

		private void OnPuffleToggle(bool _on)
		{
			if (m_game != null)
			{
				m_game.PlaySound(mg_ag_Constants.PUFFLE_TOGGLE_SOUND, 1, 100.0);
				m_game.SetPuffle(_on);
			}
		}

		private void OnMusic(int _id)
		{
			if (m_audio != null)
			{
				m_audio.PlayMusic(_id);
			}
		}

		private void LoadChallenges()
		{
			m_challenges.Clear();
			m_waitingForProgress = true;
			m_progressRequestTime = Time.unscaledTime;
			ClassicMiniGames.SyncMinigameProgress(GAME_ID, new List<int>(), OnProgressLoaded);
		}

		private void OnProgressLoaded(List<int> _challenges)
		{
			if (m_unloaded)
			{
				return;
			}
			if (_challenges != null)
			{
				AddChallenges(_challenges);
			}
			if (m_waitingForProgress)
			{
				m_waitingForProgress = false;
				StartHost();
			}
		}

		private void AddChallenges(List<int> _challenges)
		{
			for (int i = 0; i < _challenges.Count; i++)
			{
				m_challenges.Add(_challenges[i]);
			}
		}

		private void OnChallengeCompleted(int _level, int _challenge)
		{
			int num = _level * 10 + _challenge;
			if (m_challenges.Add(num))
			{
				ClassicMiniGames.SyncMinigameProgress(GAME_ID, new List<int> { num }, delegate(List<int> _challenges)
				{
					if (!m_unloaded && _challenges != null)
					{
						AddChallenges(_challenges);
					}
				});
			}
		}

		private void OnGameOver(int _coins)
		{
			if (m_ended || m_endPending)
			{
				return;
			}
			m_coins = Mathf.Max(0, _coins);
			m_endPending = true;
		}

		private void FinishGame()
		{
			m_endPending = false;
			m_ended = true;
			m_input.ReleaseAll();
			if (m_audio != null)
			{
				m_audio.StopAll();
				m_audio.StopMusic();
			}
			Minigame active = MinigameManager.GetActive();
			if (active != null)
			{
				active.CoinsEarned = m_coins;
			}
			UIManager.Instance.PopScreen();
			MinigameManager.Instance.OnMinigameEnded();
		}
	}
}
