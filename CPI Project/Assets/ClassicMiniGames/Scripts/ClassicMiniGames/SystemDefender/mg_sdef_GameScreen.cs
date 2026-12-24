using System.Collections.Generic;
using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace SystemDefender
{
	public class mg_sdef_GameScreen : MinigameScreen
	{
		private const string BUNDLE = "classicminigames/mg-systemdefender.sa.unity3d.txt";

		private static T LoadFromBundle<T>(string _path) where T : UnityEngine.Object
		{
			AsyncOperationHandle<IList<IResourceLocation>> locations = Addressables.LoadResourceLocationsAsync(new List<object> { _path, BUNDLE }, Addressables.MergeMode.Intersection, typeof(T));
			IList<IResourceLocation> found = locations.WaitForCompletion();
			T asset = (found != null && found.Count > 0) ? Addressables.LoadAssetAsync<T>(found[0]).WaitForCompletion() : null;
			Addressables.Release(locations);
			return asset;
		}

		private class Btn
		{
			public mg_sdef_Clip Clip;

			public System.Action OnClick;

			public System.Action<bool> OnHover;

			public bool Hover;

			public bool Pressed;

			public bool Enabled = true;

			public bool HoverSfx;

			public bool ClickSfx;

			public int UpFrame = 1;

			public int OverFrame = 2;

			public int DownFrame = 3;
		}

		private enum State
		{
			Start,
			Transition,
			LevelSelect,
			Game,
			End
		}

		private const float STAGE_W = 760f;

		private const float STAGE_H = 480f;

		private RectTransform m_canvasRect;

		private RectTransform m_stage;

		private Camera m_camera;

		private RectTransform m_menuLayer;

		private RectTransform m_gameLayer;

		private RectTransform m_topLayer;

		private readonly List<Btn> m_buttons = new List<Btn>();

		private State m_state;

		private mg_sdef_Game m_game;

		private int m_pendingLevel;

		private int m_coins;

		private bool m_ambience;

		private TMP_Text m_textBoxText;

		private mg_sdef_Clip m_textBox;

		private mg_sdef_Clip m_textBoxAnimA;

		private mg_sdef_Clip m_textBoxAnimB;

		private TMP_Text m_finishedScan;

		private mg_sdef_Clip m_mapImage;

		private TMP_Text m_description;

		private Btn m_closeButton;

		private VideoPlayer m_video;

		private RawImage m_videoImage;

		private RenderTexture m_videoTexture;

		private bool m_ended;

		internal RectTransform StageRoot
		{
			get
			{
				return m_stage;
			}
		}

		public mg_sdef_GameScreen()
		{
			HasPauseButton = false;
		}

		public override void LoadUI(Dictionary<string, string> propertyList = null)
		{
			base.LoadUI(propertyList);
			mg_sdef_Art.Unload();
			mg_sdef_Text.ClearFonts();
			mg_sdef_Art.Load();
			mg_sdef_Text.Template = null;
			mg_sdef_Fonts[] componentsInChildren = base.gameObject.GetComponentsInChildren<mg_sdef_Fonts>(true);
			mg_sdef_Text.Font = (componentsInChildren != null && componentsInChildren.Length > 0) ? componentsInChildren[0].Font : null;
			Canvas componentInParent = GetComponentInParent<Canvas>();
			if (componentInParent != null)
			{
				m_canvasRect = (RectTransform)componentInParent.transform;
				m_camera = (componentInParent.renderMode == RenderMode.ScreenSpaceOverlay) ? null : componentInParent.worldCamera;
			}
			RectTransform rectTransform = (RectTransform)base.transform;
			GameObject gameObject = new GameObject("mg_sdef_Backdrop", typeof(RectTransform));
			RectTransform rectTransform2 = (RectTransform)gameObject.transform;
			rectTransform2.SetParent(rectTransform, false);
			rectTransform2.anchorMin = Vector2.zero;
			rectTransform2.anchorMax = Vector2.one;
			rectTransform2.offsetMin = Vector2.zero;
			rectTransform2.offsetMax = Vector2.zero;
			gameObject.AddComponent<Image>().color = Color.black;
			GameObject gameObject2 = new GameObject("mg_sdef_Stage", typeof(RectTransform));
			m_stage = (RectTransform)gameObject2.transform;
			m_stage.SetParent(rectTransform, false);
			m_stage.anchorMin = new Vector2(0.5f, 0.5f);
			m_stage.anchorMax = new Vector2(0.5f, 0.5f);
			m_stage.pivot = new Vector2(0f, 1f);
			m_stage.sizeDelta = new Vector2(STAGE_W, STAGE_H);
			gameObject2.AddComponent<RectMask2D>();
			m_gameLayer = mg_sdef_Clip.Node("game", m_stage, 0f, 0f);
			m_menuLayer = mg_sdef_Clip.Node("menu", m_stage, 0f, 0f);
			m_topLayer = mg_sdef_Clip.Node("top", m_stage, 0f, 0f);
			FitStage();
			ShowStart();
		}

		public override void UnloadUI()
		{
			if (m_game != null)
			{
				m_game.Destroy();
				m_game = null;
			}
			if (m_videoTexture != null)
			{
				m_videoTexture.Release();
				UnityEngine.Object.Destroy(m_videoTexture);
			}
			base.UnloadUI();
			mg_sdef_Art.Unload();
			mg_sdef_Text.ClearFonts();
		}

		private void FitStage()
		{
			RectTransform rectTransform = (RectTransform)base.transform;
			Rect rect = rectTransform.rect;
			if (rect.width <= 0f || rect.height <= 0f)
			{
				return;
			}
			float num = Mathf.Min(rect.width / STAGE_W, rect.height / STAGE_H);
			m_stage.localScale = new Vector3(num, num, 1f);
			m_stage.anchoredPosition = new Vector2((0f - STAGE_W) * num * 0.5f, STAGE_H * num * 0.5f);
		}

		private void ClearMenu()
		{
			for (int num = m_menuLayer.childCount - 1; num >= 0; num--)
			{
				UnityEngine.Object.Destroy(m_menuLayer.GetChild(num).gameObject);
			}
			for (int num2 = m_topLayer.childCount - 1; num2 >= 0; num2--)
			{
				UnityEngine.Object.Destroy(m_topLayer.GetChild(num2).gameObject);
			}
			m_buttons.Clear();
			m_textBox = null;
			m_textBoxText = null;
			m_textBoxAnimA = null;
			m_textBoxAnimB = null;
			m_finishedScan = null;
			m_mapImage = null;
			m_description = null;
		}

		private Btn AddButton(string tag, Transform parent, float x, float y, System.Action onClick, float scale = 1f)
		{
			Btn btn = new Btn();
			btn.Clip = mg_sdef_Clip.Create(tag, parent, x, y);
			if (scale != 1f)
			{
				btn.Clip.SetScale(scale, scale);
			}
			btn.OnClick = onClick;
			m_buttons.Add(btn);
			return btn;
		}

		private void AddClose(Transform parent)
		{
			m_closeButton = AddButton("close", parent, 697.9f, 45.2f, OnClosePressed, 0.8f);
		}

		private void ShowStart()
		{
			ClearMenu();
			m_state = State.Start;
			mg_sdef_Clip.Create("startBg", m_menuLayer, 0f, 0f);
			bool flag = false;
			if (flag)
			{
				RectTransform rect = mg_sdef_Clip.Create("mainMc", m_menuLayer, 68.4f, 54.6f).Rect;
				mg_sdef_Text.Field(rect, 77.1f, 5.3f, -40f, -40f, 3153f, 1912f, 36f, mg_sdef_Text.YELLOW, 0, false, "warning_txt", 40);
				mg_sdef_Text.Field(rect, 77.1f, 42.7f, -40f, -40f, 6370f, 1496f, 28f, mg_sdef_Text.YELLOW, 0, false, "attack_txt", 40);
				mg_sdef_Text.Field(rect, 52.8f - 28.7f, 153.4f - 71.9f, -40f, -40f, 7258f, 3976f, 22f, mg_sdef_Text.YELLOW, 0, true, "info_txt", 35);
				Btn btn = AddButton("accept", rect, 54.4f, 234f, delegate
				{
					BeginTransition(0);
				});
				RectTransform rectTransform = mg_sdef_Clip.Node("label", btn.Clip.Rect, -10.8f, 14f);
				rectTransform.localScale = new Vector3(0.87f, 0.87f, 1f);
				mg_sdef_Text.Field(rectTransform, 0f, 0f, 678f, -40f, 4836f, 616f, 24f, mg_sdef_Text.YELLOW, 2, false, "accept_btn", 40);
				m_textBox = mg_sdef_Clip.Create("tbox2", rect, 429.2f, 97.5f);
				m_textBoxAnimA = mg_sdef_Clip.Create("mapGrid", m_textBox.Rect, 9.3f, -54f);
				m_textBoxAnimA.SetScale(1.25f, 1.25f);
				m_textBoxAnimB = mg_sdef_Clip.Create("foundAnim", m_textBox.Rect, 130.95f, -74.15f);
				m_textBoxText = mg_sdef_Text.Field(m_textBox.Rect, 18f, -46.5f, -40f, -40f, 3360f, 2030f, 18f, mg_sdef_Text.YELLOW, 0, true, null, 35);
			}
			else
			{
				RectTransform rect2 = mg_sdef_Clip.Create("noAttack", m_menuLayer, 62.5f, 47.3f).Rect;
				RectTransform rect3 = mg_sdef_Clip.Create("scan", rect2, 5.1f, 139f).Rect;
				mg_sdef_Clip scanning = mg_sdef_Clip.Create("scanning", rect3, 18.65f, 81.35f);
				TMP_Text scanningText = mg_sdef_Text.Field(scanning.Rect, 88.65f + 2f, -59.65f + 2f, -40f, -40f, 5639f, 1192f, 26f, mg_sdef_Text.YELLOW, 0, false, "scanning_txt", 925);
				m_finishedScan = mg_sdef_Text.Field(scanning.Rect, 70.65f, -57.65f, -40f, -40f, 5666f, 1232f, 27f, mg_sdef_Text.YELLOW, 0, false, "finished_scan_txt", 925);
				m_finishedScan.gameObject.SetActive(false);
				scanning.Play(1, scanning.FrameCount, false, delegate
				{
					if (m_finishedScan != null)
					{
						m_finishedScan.gameObject.SetActive(true);
					}
					if (scanningText != null)
					{
						scanningText.gameObject.SetActive(false);
					}
				});
				mg_sdef_Clip clip = mg_sdef_Clip.Create("sdLogo", rect2, 90.7f, -0.8f, LogoFrame());
				clip.SetScale(1.11f, 1.11f);
				m_textBox = mg_sdef_Clip.Create("tbox", rect2, 437.5f, 42.7f);
				m_textBoxAnimB = mg_sdef_Clip.Create("notFound", m_textBox.Rect, 11f, 10.7f);
				m_textBoxAnimB.Play(1, m_textBoxAnimB.FrameCount, true);
				m_textBoxText = mg_sdef_Text.Field(m_textBox.Rect, 18f, 13.5f, -40f, -40f, 3360f, 2030f, 18f, mg_sdef_Text.YELLOW, 0, true, null, 35);
			}
			Btn btn2 = AddButton("trainBtn", m_menuLayer, 503.7f, 235.2f, delegate
			{
				BeginTransition(-1);
			});
			mg_sdef_Text.Field(btn2.Clip.Rect, 6.7f, 5.8f, -40f, -40f, 3502f, 600f, 28f, mg_sdef_Text.YELLOW, 2, false, "training_txt", 925);
			btn2.OnHover = delegate(bool h)
			{
				SetTextBox(h ? 2 : 1, h ? "textBox_training_txt" : null);
			};
			Btn btn3 = AddButton("survBtn", m_menuLayer, 503.7f, 289.8f, ShowLevelSelect);
			mg_sdef_Text.Field(btn3.Clip.Rect, 7.9f, 6.3f, -40f, -40f, 3490f, 600f, 28f, mg_sdef_Text.YELLOW, 2, false, "survival_txt", 925);
			btn3.OnHover = delegate(bool h)
			{
				SetTextBox(h ? 3 : 1, h ? "textBox_survival_txt" : null);
			};
			AddClose(m_menuLayer);
			foreach (Btn button in m_buttons)
			{
				button.HoverSfx = true;
				button.ClickSfx = true;
			}
			if (!m_ambience)
			{
				m_ambience = true;
				PlaySfx(mg_sdef_Constants.SFX_MENU_AMB);
			}
		}

		private static int LogoFrame()
		{
			int result;
			if (int.TryParse(mg_sdef_Text.Get("logo_frame"), out result) && result >= 1 && result <= 6)
			{
				return result;
			}
			return 1;
		}

		private void SetTextBox(int frame, string id)
		{
			if (m_textBox == null)
			{
				return;
			}
			m_textBox.GotoAndStop(frame);
			m_textBoxText.text = (id != null) ? mg_sdef_Text.Get(id) : "";
			bool active = frame == 1;
			if (m_textBoxAnimA != null)
			{
				m_textBoxAnimA.SetVisible(active);
			}
			if (m_textBoxAnimB != null)
			{
				m_textBoxAnimB.SetVisible(active);
			}
		}

		private void ShowLevelSelect()
		{
			ClearMenu();
			m_state = State.LevelSelect;
			mg_sdef_Clip.Create("lsBg", m_menuLayer, 0f, 0f);
			RectTransform rect = mg_sdef_Clip.Create("lsMap", m_menuLayer, 500f, 157.3f).Rect;
			m_mapImage = mg_sdef_Clip.Create("lsMapImg", rect, 10f, -57.3f);
			m_description = mg_sdef_Text.Field(rect, 7.95f + 2f, 67.3f + 2f, -40f, -40f, 3580f, 2731f, 18f, mg_sdef_Text.ORANGE, 0, true, null, 21);
			float[] array = new float[6]
			{
				66.4f,
				210f,
				354f,
				66.4f,
				210f,
				354f
			};
			float[] array2 = new float[6]
			{
				96f,
				96f,
				96f,
				238f,
				238f,
				238f
			};
			float[] array3 = new float[6]
			{
				74.35f,
				73.75f,
				70.25f,
				74.95f,
				67.4f,
				68.8f
			};
			float[] array4 = new float[6]
			{
				90.4f,
				90.4f,
				90.4f,
				90.4f,
				90.4f,
				92.4f
			};
			for (int i = 0; i < 6; i++)
			{
				int level = i + 1;
				mg_sdef_Clip clip = mg_sdef_Clip.Create("lsBase", m_menuLayer, array[i], array2[i]);
				Btn btn = new Btn();
				btn.Clip = mg_sdef_Clip.Create("lsInd", clip.Rect, 3.5f, 3.5f);
				mg_sdef_Clip.Create("ls" + level, clip.Rect, 0f, 0f);
				btn.UpFrame = 1;
				btn.OverFrame = 2;
				btn.DownFrame = 2;
				btn.HoverSfx = true;
				btn.OnClick = delegate
				{
					StartLevel(level);
				};
				btn.OnHover = delegate(bool h)
				{
					m_mapImage.GotoAndStop(h ? (level + 1) : 1);
					m_description.text = (h ? mg_sdef_Text.Get("level" + level + "_description") : "");
				};
				m_buttons.Add(btn);
				mg_sdef_Text.Field(clip.Rect, array3[i], array4[i], -40f, -40f, 960f, 365f, 14f, mg_sdef_Text.YELLOW, 0, false, "play_txt", 35);
			}
			mg_sdef_Text.Field(m_menuLayer, 60f, 48.1f, -40f, -40f, 7219f, 760f, 36f, mg_sdef_Text.YELLOW, 0, false, "level_select_txt", 925);
			AddClose(m_menuLayer);
		}

		private void BeginTransition(int level)
		{
			m_pendingLevel = level;
			m_state = State.Transition;
			PlaySfx(mg_sdef_Constants.SFX_STATIC);
			foreach (Btn button in m_buttons)
			{
				if (button != m_closeButton)
				{
					button.Clip.SetVisible(false);
				}
				button.Enabled = false;
			}
			VideoClip videoClip = LoadFromBundle<VideoClip>("SystemDefender/mg_sdef_Transition");
			if (videoClip == null)
			{
				StartLevel(level);
				return;
			}
			if (m_videoTexture == null)
			{
				m_videoTexture = new RenderTexture(1520, 960, 0, RenderTextureFormat.ARGB32);
			}
			GameObject gameObject = new GameObject("mg_sdef_TransitionVideo", typeof(RectTransform));
			RectTransform rectTransform = (RectTransform)gameObject.transform;
			rectTransform.SetParent(m_topLayer, false);
			rectTransform.anchorMin = new Vector2(0f, 1f);
			rectTransform.anchorMax = new Vector2(0f, 1f);
			rectTransform.pivot = new Vector2(0f, 1f);
			rectTransform.sizeDelta = new Vector2(STAGE_W, STAGE_H);
			m_videoImage = gameObject.AddComponent<RawImage>();
			m_videoImage.texture = m_videoTexture;
			m_videoImage.raycastTarget = false;
			m_videoImage.color = new Color(1f, 1f, 1f, 0f);
			m_video = gameObject.AddComponent<VideoPlayer>();
			m_video.playOnAwake = false;
			m_video.source = VideoSource.VideoClip;
			m_video.clip = videoClip;
			m_video.renderMode = VideoRenderMode.RenderTexture;
			m_video.targetTexture = m_videoTexture;
			m_video.audioOutputMode = VideoAudioOutputMode.None;
			m_video.isLooping = false;
			m_video.prepareCompleted += delegate(VideoPlayer vp)
			{
				m_videoImage.color = Color.white;
				vp.Play();
			};
			m_video.loopPointReached += delegate
			{
				StartLevel(m_pendingLevel);
			};
			m_video.errorReceived += delegate
			{
				StartLevel(m_pendingLevel);
			};
			m_video.Prepare();
		}

		private void StartLevel(int level)
		{
			if (m_state == State.Game)
			{
				return;
			}
			ClearMenu();
			m_video = null;
			m_videoImage = null;
			m_state = State.Game;
			StopAmbience();
			mg_SystemDefender mg_SystemDefender = MinigameManager.GetActive<mg_SystemDefender>();
			if (mg_SystemDefender != null)
			{
				mg_SystemDefender.RestartMusic();
			}
			m_ended = false;
			m_game = new mg_sdef_Game(this, m_gameLayer, level);
			m_closeButton = AddButton("close", m_topLayer, 723f, 12f, OnPausePressed);
		}

		internal void OnGameEnded(bool won)
		{
			if (m_state != State.Game)
			{
				return;
			}
			m_state = State.End;
			int level = m_game.Level;
			if (m_closeButton != null)
			{
				m_closeButton.Enabled = false;
			}
			string tag;
			int frame;
			string id;
			string id2;
			float num;
			float num2;
			float x;
			float x2;
			float y;
			if (won)
			{
				tag = "winBg";
				MinigameManager.GetActive().PlaySFX(mg_sdef_Constants.SFX_GAME_WIN);
				if (level == -1)
				{
					frame = 2;
					id = "tutorial_complete_text";
					id2 = "tutorial_complete_info";
					num = 143f;
					x = 294.8f;
					x2 = 6059f;
					y = 4552f;
				}
				else if (level == 0)
				{
					frame = 1;
					id = "system_defended_text";
					id2 = "system_defended_info";
					num = 142f;
					x = 293.8f;
					x2 = 6179f;
					y = 4552f;
				}
				else
				{
					frame = 3;
					id = "good_work_agent_text";
					id2 = "good_work_agent_info";
					num = 140f;
					x = 291.8f;
					x2 = 6319f;
					y = 4181f;
				}
			}
			else
			{
				tag = "failBg";
				MinigameManager.GetActive().PlaySFX(mg_sdef_Constants.SFX_GAME_FAIL);
				if (level == -1)
				{
					frame = 2;
					id = "tutorial_fail_text";
					id2 = "tutorial_fail_info";
					num = 143f;
					x = 294.8f;
					x2 = 6059f;
					y = 4552f;
				}
				else if (level == 0)
				{
					frame = 1;
					id = "system_damaged_text";
					id2 = "system_damaged_info";
					num = 141.95f;
					x = 293.75f;
					x2 = 5880f;
					y = 4433f;
				}
				else
				{
					frame = 3;
					id = "more_training_needed_text";
					id2 = "more_training_needed_info";
					num = 138f;
					x = 289.8f;
					x2 = 6239f;
					y = 4552f;
				}
			}
			num2 = 88f;
			RectTransform rect = mg_sdef_Clip.Create(tag, m_topLayer, 0f, 0f, frame).Rect;
			mg_sdef_Text.Field(rect, num, num2, -40f, -40f, x2, 600f, 28f, mg_sdef_Text.YELLOW, 0, false, id, 925);
			RectTransform rectTransform = mg_sdef_Clip.Node("info", rect, x, 137.4f);
			rectTransform.localScale = new Vector3(0.8734f, 0.8734f, 1f);
			mg_sdef_Text.Field(rectTransform, 0f, 0f, -40f, -40f, 7992f, y, 22f, mg_sdef_Text.ORANGE, 0, true, id2, 35);
			if (frame == 3)
			{
				RectTransform rectTransform2 = mg_sdef_Clip.Node("stats", rect, 143.65f, 140.35f);
				mg_sdef_Text.Field(rectTransform2, 2.95f, 1.85f, -40f, -40f, 2641f, 320f, 14f, mg_sdef_Text.ORANGE, 0, false, "time_bonus", 35);
				mg_sdef_Text.Field(rectTransform2, 2.95f, 45.55f, -40f, -40f, 2641f, 320f, 14f, mg_sdef_Text.ORANGE, 0, false, "enemies", 35);
				mg_sdef_Text.Field(rectTransform2, 2.95f, 89.2f, -40f, -40f, 2641f, 320f, 14f, mg_sdef_Text.ORANGE, 0, false, "turrets", 35);
				mg_sdef_Text.Field(rectTransform2, 2.95f, 132.95f, -40f, -40f, 2641f, 320f, 14f, mg_sdef_Text.ORANGE, 0, false, "coins", 35);
				int num3 = Mathf.RoundToInt(m_game.ElapsedMs / 1000f);
				int num4 = num3 % 60;
				string[] array = new string[4]
				{
					num3 / 60 + ((num4 < 10) ? ":0" : ":") + num4,
					m_game.Kills.ToString(),
					m_game.TowerCount.ToString(),
					m_game.Kills.ToString()
				};
				float[] array2 = new float[4]
				{
					18.15f,
					61.7f,
					106.2f,
					149.5f
				};
				for (int i = 0; i < 4; i++)
				{
					TMP_Text tMP_Text = mg_sdef_Text.Field(rectTransform2, 94.75f, array2[i], -1840f, -40f, -75f, 440f, 20f, mg_sdef_Text.YELLOW, 0, false, null, 21);
					tMP_Text.text = array[i];
				}
			}
			Btn btn = AddButton("okBtn", rect, 292.95f, 320.55f, OnOkPressed);
			RectTransform rectTransform3 = mg_sdef_Clip.Node("label", btn.Clip.Rect, 32.5f, 7.1f);
			rectTransform3.localScale = new Vector3(0.87f, 0.87f, 1f);
			mg_sdef_Text.Field(rectTransform3, 0f, 0f, 1158f, -40f, 1982f, 600f, 28f, mg_sdef_Text.YELLOW, 2, false, "ok_text", 925);
		}

		private void OnOkPressed()
		{
			if (m_ended)
			{
				return;
			}
			if (m_game != null)
			{
				m_coins += m_game.Kills;
				m_game.Destroy();
				m_game = null;
			}
			Minigame active = MinigameManager.GetActive();
			if (active != null)
			{
				active.CoinsEarned = m_coins;
			}
			m_closeButton = null;
			mg_SystemDefender mg_SystemDefender = MinigameManager.GetActive<mg_SystemDefender>();
			if (mg_SystemDefender != null)
			{
				mg_SystemDefender.StopMusic();
			}
			ShowStart();
		}

		private void OnClosePressed()
		{
			EndMinigame();
		}

		private void OnPausePressed()
		{
			Minigame active = MinigameManager.GetActive();
			if (active != null)
			{
				active.PauseGame();
			}
		}

		private void EndMinigame()
		{
			if (m_ended)
			{
				return;
			}
			m_ended = true;
			StopAmbience();
			SetCoins(GetTotalCoins());
			if (m_game != null)
			{
				m_game.Destroy();
				m_game = null;
			}
			UIManager.Instance.PopScreen();
			MinigameManager.Instance.OnMinigameEnded();
		}

		private int GetTotalCoins()
		{
			return m_coins + ((m_game != null) ? m_game.Kills : 0);
		}

		private static void SetCoins(int _coins)
		{
			Minigame active = MinigameManager.GetActive();
			if (active != null)
			{
				active.CoinsEarned = _coins;
			}
		}

		private void StopAmbience()
		{
			m_ambience = false;
			Minigame active = MinigameManager.GetActive();
			if (active != null)
			{
				active.StopSFX(mg_sdef_Constants.SFX_MENU_AMB);
			}
		}

		internal void PlaySfx(string name)
		{
			Minigame active = MinigameManager.GetActive();
			if (active != null)
			{
				active.PlaySFX(name);
			}
		}

		private void Update()
		{
			FitStage();
			if (MinigameManager.IsPaused || m_ended)
			{
				return;
			}
			SetCoins(GetTotalCoins());
			mg_sdef_Pointer pointer = mg_sdef_Input.Read(m_stage, m_camera);
			if (UIManager.Instance.GetTopScreen() == this)
			{
				UpdateButtons(pointer);
			}
			if (m_game != null && m_state == State.Game)
			{
				m_game.Update(Time.deltaTime, pointer, UIManager.Instance.GetTopScreen() == this);
			}
		}

		private void UpdateButtons(mg_sdef_Pointer pointer)
		{
			if (!pointer.Valid)
			{
				return;
			}
			bool flag = mg_sdef_Input.HoverAllowed(pointer);
			Btn[] array = m_buttons.ToArray();
			foreach (Btn btn in array)
			{
				if (!btn.Enabled || btn.Clip == null || !btn.Clip.gameObject.activeInHierarchy)
				{
					continue;
				}
				bool flag2 = btn.Clip.HitTest(m_stage, pointer.Stage);
				if (pointer.Down && flag2)
				{
					btn.Pressed = true;
					if (btn.ClickSfx)
					{
						PlaySfx(mg_sdef_Constants.SFX_UI_SELECT);
					}
				}
				bool flag3 = flag2 && (flag || btn.Pressed);
				if (flag3 != btn.Hover)
				{
					btn.Hover = flag3;
					if (flag3 && btn.HoverSfx)
					{
						PlaySfx(mg_sdef_Constants.SFX_UI_HOVER);
					}
					if (btn.OnHover != null)
					{
						btn.OnHover(flag3);
					}
				}
				btn.Clip.GotoAndStop((btn.Pressed && flag2) ? btn.DownFrame : (flag3 ? btn.OverFrame : btn.UpFrame));
				if (pointer.Up)
				{
					bool pressed = btn.Pressed;
					btn.Pressed = false;
					if (pressed && flag2)
					{
						if (btn.Hover && pointer.Touch)
						{
							btn.Hover = false;
							if (btn.OnHover != null)
							{
								btn.OnHover(false);
							}
						}
						if (btn.OnClick != null)
						{
							btn.OnClick();
						}
						return;
					}
				}
			}
		}

		public override void OnPoppedToTop(string prevTopName)
		{
			base.OnPoppedToTop(prevTopName);
		}
	}
}
