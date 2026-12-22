using System.Collections.Generic;
using DevonLocalization.Core;
using Disney.MobileNetwork;
using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using UnityEngine;
using UnityEngine.UI;

namespace CatchinWaves
{
	public class mg_cw_GameScreen : MinigameScreen
	{
		private const int MAX_STEPS = 4;

		private RectTransform m_stage;

		private Camera m_camera;

		private mg_cw_ScreenAssets m_assets;

		private mg_cw_Audio m_audio;

		private mg_cw_Game m_game;

		private readonly mg_cw_Input m_input = new mg_cw_Input();

		private GameObject m_touch;

		private mg_cw_TouchControls m_touchControls;

		private bool m_touchVisible;

		private double m_accumulator;

		private bool m_ended;

		private bool m_endPending;

		private bool m_menuPending;

		private bool m_paused;

		private int m_coins;

		public mg_cw_GameScreen()
		{
			HasPauseButton = false;
		}

		public override void LoadUI(Dictionary<string, string> propertyList = null)
		{
			base.LoadUI(propertyList);
			m_assets = GetComponentInChildren<mg_cw_ScreenAssets>(true);
			Canvas componentInParent = GetComponentInParent<Canvas>();
			if (componentInParent != null)
			{
				m_camera = (componentInParent.renderMode == RenderMode.ScreenSpaceOverlay) ? null : componentInParent.worldCamera;
			}
			RectTransform parent = (RectTransform)base.transform;
			GameObject gameObject = new GameObject("mg_cw_Backdrop", typeof(RectTransform));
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
			GameObject gameObject2 = new GameObject("mg_cw_Stage", typeof(RectTransform));
			m_stage = (RectTransform)gameObject2.transform;
			m_stage.SetParent(parent, false);
			m_stage.SetSiblingIndex(1);
			m_stage.anchorMin = new Vector2(0.5f, 0.5f);
			m_stage.anchorMax = new Vector2(0.5f, 0.5f);
			m_stage.pivot = new Vector2(0f, 1f);
			m_stage.sizeDelta = new Vector2(mg_cw_Constants.STAGE_W, mg_cw_Constants.STAGE_H);
			gameObject2.AddComponent<RectMask2D>();
			FitStage();
			m_audio = new mg_cw_Audio();
			mg_CatchinWaves active = MinigameManager.GetActive<mg_CatchinWaves>();
			m_audio.Init(base.transform, (active != null) ? active.SoundBank : null);
			mg_cw_Assets mg_cw_Assets = new mg_cw_Assets();
			mg_cw_Assets.Screen = m_assets;
			mg_cw_Assets.PenguinColor = PenguinColor();
			mg_cw_Clip.Assets = mg_cw_Assets;
			if (mg_cw_Constants.IS_MOBILE && m_assets != null && m_assets.TouchControls != null)
			{
				m_touch = Object.Instantiate(m_assets.TouchControls, base.transform, false);
				m_touchControls = m_touch.GetComponent<mg_cw_TouchControls>();
				m_touchControls.SetVisible(false);
			}
			StartHost();
		}

		private void StartHost(mg_cw_Lib _lib = null)
		{
			m_game = new mg_cw_Game();
			m_game.Input = m_input;
			m_game.Audio = m_audio;
			m_game.Translate = Translate;
			m_game.OnGameOver = OnGameOver;
			m_game.OnRoundOver = OnRoundOver;
			m_game.PuffleWanted = PlayerPrefs.GetInt(mg_cw_Constants.PUFFLE_KEY, 1) == 1;
			m_game.OnPuffleChanged = OnPuffleChanged;
			m_game.Start(m_stage, _lib);
			m_accumulator = 0.0;
		}

		public override void UnloadUI()
		{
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
				float num = Mathf.Min(rect.width / mg_cw_Constants.STAGE_W, rect.height / mg_cw_Constants.STAGE_H);
				m_stage.localScale = new Vector3(num, num, 1f);
				m_stage.anchoredPosition = new Vector2((0f - mg_cw_Constants.STAGE_W) * num * 0.5f, mg_cw_Constants.STAGE_H * num * 0.5f);
			}
		}

		private void Update()
		{
			FitStage();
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
			if (!m_paused)
			{
				m_input.Update(m_stage, m_camera, m_touchControls);
				m_accumulator += Mathf.Min(Time.unscaledDeltaTime, 0.25f) * 1000.0;
				int num = 0;
				while (m_accumulator >= mg_cw_Constants.FRAME_MS && num < MAX_STEPS && !m_endPending && !m_menuPending)
				{
					m_accumulator -= mg_cw_Constants.FRAME_MS;
					m_game.Step();
					num++;
				}
				if (num == MAX_STEPS)
				{
					m_accumulator = 0.0;
				}
				m_audio.Update();
			}
			if (m_menuPending)
			{
				m_menuPending = false;
				m_input.ReleaseAll();
				StartHost(m_game.Detach());
				return;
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
				bool flag = !m_paused && m_game.InGame() && m_input.Device != mg_cw_Input.DEVICE_PAD;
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
			if (m_input.Device != mg_cw_Input.DEVICE_MOUSE && System.Array.IndexOf(mg_cw_Constants.DEVICE_TOKENS, _id) >= 0)
			{
				string text = mg_cw_Constants.TOKEN_PREFIX + _id + (m_input.IsTouch ? mg_cw_Constants.MOBILE_SUFFIX : mg_cw_Constants.PAD_SUFFIX);
				string tokenTranslation = localizer.GetTokenTranslation(text);
				if (!string.IsNullOrEmpty(tokenTranslation) && tokenTranslation != text)
				{
					return tokenTranslation;
				}
			}
			string text2 = mg_cw_Constants.TOKEN_PREFIX + _id;
			string tokenTranslation2 = localizer.GetTokenTranslation(text2);
			if (!string.IsNullOrEmpty(tokenTranslation2) && tokenTranslation2 != text2)
			{
				return tokenTranslation2;
			}
			return null;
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

		private void OnPuffleChanged(bool _wanted)
		{
			PlayerPrefs.SetInt(mg_cw_Constants.PUFFLE_KEY, _wanted ? 1 : 0);
			PlayerPrefs.Save();
		}

		private void OnGameOver(int _coins)
		{
			if (m_ended || m_endPending)
			{
				return;
			}
			m_coins += Mathf.Max(0, _coins);
			m_endPending = true;
		}

		private void OnRoundOver(int _coins)
		{
			if (m_ended || m_endPending || m_menuPending)
			{
				return;
			}
			m_coins += Mathf.Max(0, _coins);
			m_menuPending = true;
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
