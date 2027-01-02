using System;
using TMPro;
using UnityEngine;

namespace IceFishingClassic
{
	public class mg_ifc_Engine : MonoBehaviour
	{
		private const float ICE_POINT = 122f;

		private const float HOOK_BOTTOM = 440f;

		private const float HAZARD_LINE = 120f;

		private const float HOOK_TO_LINE = -0.35f;

		public mg_ifc_Config Config;

		public RectTransform Root;

		public mg_ifc_Clip Main;

		public mg_ifc_Clip StartScreen;

		public mg_ifc_Button PlayButton;

		public mg_ifc_Button InstructionsButton;

		public mg_ifc_Button MenuExitButton;

		public mg_ifc_Button InstructionsPlayButton;

		public mg_ifc_Clip LineClip;

		public RectTransform Line;

		public mg_ifc_Clip HookClip;

		public RectTransform Hook;

		public RectTransform HookHot;

		public CanvasGroup HookGroup;

		public CanvasGroup[] LureParts;

		public mg_ifc_Clip Penguin;

		public mg_ifc_Clip PenguinCan;

		public mg_ifc_Button CanButton;

		public mg_ifc_Clip Icebox;

		public mg_ifc_Block[] Blocks;

		public TMP_Text IceboxNumber;

		public TMP_Text IceboxLabel;

		public mg_ifc_Clip BigFishApproach;

		public mg_ifc_Clip BigFish;

		public mg_ifc_Clip BigFishObj;

		public RectTransform BigFishHot;

		public RectTransform BigFishNearHot;

		public mg_ifc_Clip[] Fish;

		public RectTransform[] FishHot;

		public mg_ifc_Clip[] GrayFish;

		public RectTransform[] GrayFishHot;

		public mg_ifc_Clip[] JellyFish;

		public RectTransform[] JellyFishHot;

		public mg_ifc_Clip OneUp;

		public RectTransform OneUpHot;

		public CanvasGroup OneUpGroup;

		public mg_ifc_Clip OneUpText;

		public RectTransform OneUpTextTransform;

		public mg_ifc_Clip SharkLeft;

		public mg_ifc_Clip SharkRight;

		public RectTransform SharkLeftHot;

		public RectTransform SharkRightHot;

		public mg_ifc_Clip FinLeft;

		public mg_ifc_Clip FinRight;

		public mg_ifc_Clip Crab1;

		public mg_ifc_Clip Crab2;

		public RectTransform Crab1Hot;

		public RectTransform Crab2Hot;

		public RectTransform KickerLeft;

		public RectTransform KickerRight;

		public mg_ifc_Clip KickerLeftObj;

		public mg_ifc_Clip KickerRightObj;

		public RectTransform KickerLeftHot;

		public RectTransform KickerRightHot;

		public mg_ifc_Clip FishFlee;

		public mg_ifc_Clip GrayFishFlee;

		public mg_ifc_Clip Puffle;

		public CanvasGroup PuffleGroup;

		public TMP_Text LevelTip;

		public mg_ifc_Clip HookFall;

		public RectTransform HookFallMask;

		public RectTransform HookFallContent;

		public mg_ifc_Clip Prompt;

		public TMP_Text Lives;

		public mg_ifc_Button QuitButton;

		public mg_ifc_Clip GameOver;

		public CanvasGroup GameOverGroup;

		public TMP_Text[] GameOverTexts;

		public mg_ifc_Button CollectButton;

		public mg_ifc_Clip Win;

		public mg_ifc_Button WinCollectButton;

		public TMP_Text WinText;

		private const float SNAP_DISTANCE = 150f;

		private const float SNAP_ANGLE = 90f;

		private readonly Vector3[] m_corners = new Vector3[4];

		private readonly System.Collections.Generic.List<System.Action> m_queued = new System.Collections.Generic.List<System.Action>();

		private RectTransform[] m_smooth = new RectTransform[0];

		private UnityEngine.UI.Image[] m_smoothImages;

		private Vector2[] m_prevPos;

		private Vector2[] m_curPos;

		private Quaternion[] m_prevRot;

		private Quaternion[] m_curRot;

		private Vector3[] m_prevScale;

		private Vector3[] m_curScale;

		private Sprite[] m_sprites;

		private bool[] m_active;

		private bool m_interpolated;

		private readonly System.Random m_random = new System.Random();

		private mg_ifc_Audio m_audio;

		private mg_ifc_EDevice m_device;

		private float m_ms;

		private float m_ymouse;

		private bool m_grayFishMode;

		private bool m_gameRunning;

		private bool m_inRound;

		private bool m_isBigFishCaught;

		private int m_consecutiveFishCaught;

		private bool m_hasLostLife;

		private int m_totalFishCaught;

		private bool m_hookEmpty;

		private float m_hookPrevPos;

		private float m_hookCurrPos;

		private bool m_hookIsFalling;

		private bool m_hookIsHit;

		private int m_lives;

		private int m_level;

		private bool m_levelBlock;

		private int m_fishCaught;

		private bool m_sharkActive;

		private bool m_crabActive;

		private bool m_kickerLeftMove;

		private bool m_kickerRightMove;

		private bool m_sharkLeftMove;

		private bool m_sharkRightMove;

		private bool m_lineIsCut;

		private float m_cutPoint;

		private float m_startTime;

		private float m_timer;

		private float m_speedTimer;

		private float m_speed;

		private float m_lineExtra;

		private int m_linesCutByCrab;

		private int[] m_iceboxArray;

		private int m_iceboxArrayPos;

		private int m_currentFish;

		private int m_greyFishCaught;

		private int m_jellyFishHitCount;

		private int m_groups;

		private int m_orangeFishTotal;

		private int m_grayFishTotal;

		private bool m_shown;

		public event Action<int> Finished;

		public event Action QuitRequested;

		public bool InRound
		{
			get
			{
				return m_inRound;
			}
		}

		public bool OnMenu
		{
			get
			{
				return !m_inRound && Main.CurrentFrame == 2;
			}
		}

		public bool OnTitle
		{
			get
			{
				return OnMenu && StartScreen.IsActive && StartScreen.CurrentFrame == 1;
			}
		}

		public int Coins
		{
			get
			{
				return m_orangeFishTotal * Config.CoinsPerYellowFish + m_grayFishTotal * Config.CoinsPerGrayFish + (m_isBigFishCaught ? Config.MulletBonus : 0);
			}
		}

		public mg_ifc_Button PendingButton
		{
			get
			{
				if (!m_inRound || m_gameRunning)
				{
					return null;
				}
				if (WinCollectButton.gameObject.activeInHierarchy)
				{
					return WinCollectButton;
				}
				if (GameOverGroup.alpha > 0.5f && CollectButton.gameObject.activeInHierarchy)
				{
					return CollectButton;
				}
				return null;
			}
		}

		public mg_ifc_Button[] MenuButtons
		{
			get
			{
				if (StartScreen.CurrentFrame == 2)
				{
					return new mg_ifc_Button[2] { InstructionsPlayButton, MenuExitButton };
				}
				return new mg_ifc_Button[3] { PlayButton, InstructionsButton, MenuExitButton };
			}
		}

		public void Init(mg_ifc_Audio _audio, Color _penguinColor)
		{
			m_audio = _audio;
			foreach (mg_ifc_Skin skin in GetComponentsInChildren<mg_ifc_Skin>(true))
			{
				skin.SetColor(_penguinColor);
			}
			foreach (mg_ifc_Clip clip in GetComponentsInChildren<mg_ifc_Clip>(true))
			{
				clip.SoundPlayed += PlaySound;
			}
			foreach (mg_ifc_Button button in GetComponentsInChildren<mg_ifc_Button>(true))
			{
				mg_ifc_Button mg_ifc_Button = button;
				button.Clicked += delegate
				{
					if (mg_ifc_Button.Clicks)
					{
						PlaySound(mg_ifc_ESound.CLICK);
					}
				};
			}
			Main.FrameEntered += OnMainFrame;
			StartScreen.FrameEntered += OnStartFrame;
			LineClip.Prepare();
			HookClip.FrameEntered += OnHookFrame;
			FinLeft.FrameEntered += OnFinFrame;
			FinRight.FrameEntered += OnFinFrame;
			Crab1.FrameEntered += OnCrabFrame;
			Crab2.FrameEntered += OnCrabFrame;
			BigFishApproach.FrameEntered += OnApproachFrame;
			BigFish.FrameEntered += OnBigFishFrame;
			Puffle.FrameEntered += OnPuffleFrame;
			FishFlee.FrameEntered += OnFleeFrame;
			GrayFishFlee.FrameEntered += OnFleeFrame;
			OneUpText.FrameEntered += OnOneUpTextFrame;
			Win.FrameEntered += OnWinFrame;
			foreach (mg_ifc_Clip jellyFish in JellyFish)
			{
				jellyFish.FrameEntered += OnJellyFrame;
			}
			Queue(PlayButton, StartGame);
			Queue(InstructionsPlayButton, StartGame);
			Queue(InstructionsButton, delegate
			{
				StartScreen.GotoAndStop(2);
			});
			Queue(MenuExitButton, ExitMenu);
			Queue(QuitButton, Leave);
			Queue(CollectButton, delegate
			{
				Collect(0);
			});
			Queue(WinCollectButton, delegate
			{
				Collect(Config.MulletBonus);
			});
			Queue(CanButton, delegate
			{
				GetWorm(30f);
			});
			Main.Begin();
			OpenMenu();
			PrepareSmoothing();
		}

		private void Queue(mg_ifc_Button _button, System.Action _action)
		{
			_button.Clicked += delegate
			{
				m_queued.Add(_action);
			};
		}

		private void RunQueued()
		{
			if (m_queued.Count == 0)
			{
				return;
			}
			System.Action[] array = m_queued.ToArray();
			m_queued.Clear();
			foreach (System.Action action in array)
			{
				action();
			}
		}

		private void PrepareSmoothing()
		{
			System.Collections.Generic.List<RectTransform> list = new System.Collections.Generic.List<RectTransform>();
			foreach (RectTransform rectTransform in Root.GetComponentsInChildren<RectTransform>(true))
			{
				if (rectTransform != Root)
				{
					list.Add(rectTransform);
				}
			}
			m_smooth = list.ToArray();
			int num = m_smooth.Length;
			m_smoothImages = new UnityEngine.UI.Image[num];
			m_prevPos = new Vector2[num];
			m_curPos = new Vector2[num];
			m_prevRot = new Quaternion[num];
			m_curRot = new Quaternion[num];
			m_prevScale = new Vector3[num];
			m_curScale = new Vector3[num];
			m_sprites = new Sprite[num];
			m_active = new bool[num];
			for (int i = 0; i < num; i++)
			{
				m_smoothImages[i] = m_smooth[i].GetComponent<UnityEngine.UI.Image>();
			}
			Capture(true);
		}

		private void Capture(bool _snap)
		{
			for (int i = 0; i < m_smooth.Length; i++)
			{
				RectTransform rectTransform = m_smooth[i];
				Vector2 anchoredPosition = rectTransform.anchoredPosition;
				Quaternion localRotation = rectTransform.localRotation;
				Vector3 localScale = rectTransform.localScale;
				bool activeSelf = rectTransform.gameObject.activeSelf;
				Sprite sprite = (m_smoothImages[i] != null) ? m_smoothImages[i].sprite : null;
				bool flag = _snap || activeSelf != m_active[i] || sprite != m_sprites[i] || (anchoredPosition - m_curPos[i]).sqrMagnitude > SNAP_DISTANCE * SNAP_DISTANCE || Quaternion.Angle(localRotation, m_curRot[i]) > SNAP_ANGLE;
				m_prevPos[i] = flag ? anchoredPosition : m_curPos[i];
				m_prevRot[i] = flag ? localRotation : m_curRot[i];
				m_prevScale[i] = flag ? localScale : m_curScale[i];
				m_curPos[i] = anchoredPosition;
				m_curRot[i] = localRotation;
				m_curScale[i] = localScale;
				m_active[i] = activeSelf;
				m_sprites[i] = sprite;
			}
			m_interpolated = false;
		}

		public void Restore()
		{
			if (!m_interpolated)
			{
				return;
			}
			m_interpolated = false;
			for (int i = 0; i < m_smooth.Length; i++)
			{
				RectTransform rectTransform = m_smooth[i];
				rectTransform.anchoredPosition = m_curPos[i];
				rectTransform.localRotation = m_curRot[i];
				rectTransform.localScale = m_curScale[i];
			}
		}

		public void Render(float _blend)
		{
			Restore();
			float t = Mathf.Clamp01(_blend);
			for (int i = 0; i < m_smooth.Length; i++)
			{
				if (m_prevPos[i] == m_curPos[i] && m_prevRot[i] == m_curRot[i] && m_prevScale[i] == m_curScale[i])
				{
					continue;
				}
				RectTransform rectTransform = m_smooth[i];
				rectTransform.anchoredPosition = Vector2.Lerp(m_prevPos[i], m_curPos[i], t);
				rectTransform.localRotation = Quaternion.Slerp(m_prevRot[i], m_curRot[i], t);
				rectTransform.localScale = Vector3.Lerp(m_prevScale[i], m_curScale[i], t);
			}
			m_interpolated = true;
		}

		public void OpenMenu()
		{
			m_inRound = false;
			m_gameRunning = false;
			Main.GotoAndStop(2);
			StartScreen.GotoAndStop(1);
		}

		public void SetGrayMode(bool _on)
		{
			m_grayFishMode = _on;
		}

		public void SetDevice(mg_ifc_EDevice _device)
		{
			m_device = _device;
			RefreshTexts();
		}

		private void RefreshTexts()
		{
			foreach (mg_ifc_Label label in GetComponentsInChildren<mg_ifc_Label>(true))
			{
				label.Refresh(m_device);
			}
			foreach (mg_ifc_Localized localized in GetComponentsInChildren<mg_ifc_Localized>(true))
			{
				localized.Refresh();
			}
		}

		public void ExitMenu()
		{
			if (StartScreen.CurrentFrame == 2)
			{
				StartScreen.GotoAndStop(1);
			}
			else if (QuitRequested != null)
			{
				QuitRequested();
			}
		}

		private void StartGame()
		{
			if (OnMenu)
			{
				Main.Play();
			}
		}

		public void Leave()
		{
			if (m_inRound)
			{
				Collect(0);
			}
		}

		private void Collect(int _bonus)
		{
			if (!m_inRound)
			{
				return;
			}
			int obj = m_orangeFishTotal * Config.CoinsPerYellowFish + m_grayFishTotal * Config.CoinsPerGrayFish + _bonus;
			m_inRound = false;
			m_gameRunning = false;
			if (Finished != null)
			{
				Finished(obj);
			}
		}

		private void PlaySound(mg_ifc_ESound _sound)
		{
			if (m_audio != null)
			{
				m_audio.Play(_sound);
			}
		}

		private float Random01()
		{
			return (float)m_random.NextDouble();
		}

		public void Tick(float _pointerY, bool _pressed)
		{
			Restore();
			RunQueued();
			TickLogic(_pointerY, _pressed);
			Capture(false);
		}

		private void TickLogic(float _pointerY, bool _pressed)
		{
			m_ms += mg_ifc_Constants.FRAME_MS;
			m_ymouse = _pointerY;
			if (!m_shown)
			{
				m_shown = true;
				RefreshTexts();
			}
			if (_pressed && m_gameRunning)
			{
				HookRelease();
			}
			Main.Tick();
			if (!m_inRound)
			{
				return;
			}
			SetX(Hook, GetX(Line) + HOOK_TO_LINE);
			if (m_gameRunning && BigFish.CurrentFrame > 1 && HookClip.CurrentFrame == 5)
			{
				BigFishHitCheck();
			}
			LineScale();
			if (m_gameRunning)
			{
				UpdateHook();
			}
			MoveSharks();
			MoveKickers();
			PengCtrl();
			LineMask();
			Chooser();
		}

		private void OnMainFrame(mg_ifc_Clip _clip, int _frame)
		{
			switch (_frame)
			{
			case 2:
				RefreshTexts();
				break;
			case 3:
				m_inRound = true;
				ResetHud();
				break;
			case 36:
				Fish[1].Play();
				break;
			case 38:
				Frame38();
				break;
			}
		}

		private void OnStartFrame(mg_ifc_Clip _clip, int _frame)
		{
			RefreshTexts();
		}

		private void ResetHud()
		{
			m_orangeFishTotal = 0;
			m_grayFishTotal = 0;
			m_fishCaught = 0;
			m_isBigFishCaught = false;
			IceboxNumber.text = "0";
			IceboxLabel.text = FishWord(false) + " ";
			Lives.text = Config.Lives.ToString();
			SetLure(m_grayFishMode);
		}

		private string FishWord(bool _one)
		{
			return mg_ifc_Text.Replace(mg_ifc_Text.Get(_one ? "ingame_fish" : "ingame_fishies"), string.Empty);
		}

		private void SetLure(bool _on)
		{
			foreach (CanvasGroup canvasGroup in LureParts)
			{
				canvasGroup.alpha = _on ? 1f : 0f;
			}
		}

		private void Frame38()
		{
			m_isBigFishCaught = false;
			m_consecutiveFishCaught = 0;
			m_hasLostLife = false;
			m_totalFishCaught = 0;
			m_gameRunning = true;
			m_hookEmpty = true;
			m_hookPrevPos = m_ymouse;
			m_hookCurrPos = m_ymouse;
			m_hookIsFalling = false;
			m_lives = Config.Lives;
			m_level = 1;
			m_levelBlock = false;
			m_fishCaught = 0;
			SetVisible(PuffleGroup, false);
			m_sharkActive = false;
			m_crabActive = false;
			m_kickerLeftMove = false;
			m_kickerRightMove = false;
			m_lineIsCut = false;
			m_startTime = m_ms;
			m_timer = m_ms;
			m_speedTimer = m_ms;
			m_speed = 4000f;
			m_lineExtra = m_grayFishMode ? 35f : 0f;
			m_linesCutByCrab = 0;
			m_iceboxArray = new int[5] { 6, 8, 6, 16, 18 };
			m_iceboxArrayPos = 0;
			m_currentFish = 0;
			m_greyFishCaught = 0;
			m_jellyFishHitCount = 0;
			m_sharkLeftMove = false;
			m_sharkRightMove = false;
			m_hookIsHit = false;
			m_groups = 0;
			SetVisible(GameOverGroup, false);
			SetVisible(HookGroup, true);
			SetLure(m_grayFishMode);
		}

		private static void SetVisible(CanvasGroup _group, bool _visible)
		{
			if (_group != null)
			{
				_group.alpha = _visible ? 1f : 0f;
				_group.blocksRaycasts = _visible;
			}
		}

		private static float GetX(RectTransform _transform)
		{
			return _transform.anchoredPosition.x;
		}

		private static float GetY(RectTransform _transform)
		{
			return 0f - _transform.anchoredPosition.y;
		}

		private static void SetX(RectTransform _transform, float _x)
		{
			_transform.anchoredPosition = new Vector2(_x, _transform.anchoredPosition.y);
		}

		private static void SetY(RectTransform _transform, float _y)
		{
			_transform.anchoredPosition = new Vector2(_transform.anchoredPosition.x, 0f - _y);
		}

		private static void SetYScale(RectTransform _transform, float _percent)
		{
			Vector3 localScale = _transform.localScale;
			localScale.y = _percent / 100f;
			_transform.localScale = localScale;
		}

		private bool GetBounds(RectTransform _target, out Rect _rect)
		{
			_rect = default(Rect);
			if (_target == null || !_target.gameObject.activeInHierarchy)
			{
				return false;
			}
			bool result = false;
			float num = float.MaxValue;
			float num2 = float.MaxValue;
			float num3 = float.MinValue;
			float num4 = float.MinValue;
			if (_target.GetComponent<mg_ifc_Hot>() != null)
			{
				Extend(_target, ref num, ref num2, ref num3, ref num4);
				result = true;
			}
			else
			{
				foreach (UnityEngine.UI.Graphic graphic in _target.GetComponentsInChildren<UnityEngine.UI.Graphic>(false))
				{
					if (graphic.enabled && !(graphic is TMP_Text))
					{
						Extend(graphic.rectTransform, ref num, ref num2, ref num3, ref num4);
						result = true;
					}
				}
			}
			_rect = Rect.MinMaxRect(num, num2, num3, num4);
			return result;
		}

		private void Extend(RectTransform _transform, ref float _x0, ref float _y0, ref float _x1, ref float _y1)
		{
			_transform.GetWorldCorners(m_corners);
			for (int i = 0; i < 4; i++)
			{
				Vector3 vector = Root.InverseTransformPoint(m_corners[i]);
				_x0 = Mathf.Min(_x0, vector.x);
				_x1 = Mathf.Max(_x1, vector.x);
				_y0 = Mathf.Min(_y0, 0f - vector.y);
				_y1 = Mathf.Max(_y1, 0f - vector.y);
			}
		}

		private bool HitTest(RectTransform _a, RectTransform _b)
		{
			Rect _rect;
			Rect _rect2;
			if (!GetBounds(_a, out _rect) || !GetBounds(_b, out _rect2))
			{
				return false;
			}
			return _rect.xMin <= _rect2.xMax && _rect2.xMin <= _rect.xMax && _rect.yMin <= _rect2.yMax && _rect2.yMin <= _rect.yMax;
		}

		private void UpdateHook()
		{
			HookMove();
			if (GetY(Hook) > HAZARD_LINE)
			{
				HazardHit();
			}
		}

		private void HookRelease()
		{
			FishDrop();
			GetWorm(0f);
		}

		private void EndOfLevel(int _curLevel, int _numberOfFish, string _tip)
		{
			if (m_fishCaught == _numberOfFish && m_level == _curLevel)
			{
				Puffle.Play();
				SetVisible(PuffleGroup, true);
				LevelTip.text = mg_ifc_Text.Get(_tip);
				m_levelBlock = true;
			}
		}

		private void LevelUp()
		{
			m_level++;
			m_speed -= 500f;
			m_levelBlock = false;
			SetVisible(PuffleGroup, false);
		}

		private void Chooser()
		{
			if (m_fishCaught < 60 && !m_levelBlock && m_gameRunning)
			{
				GameSpeed();
			}
			EndOfLevel(1, 5, "ingame_jellyfish");
			EndOfLevel(2, 19, "ingame_sharks");
			EndOfLevel(3, 37, "ingame_crabs");
			if (m_fishCaught == Config.FishForMullet && BigFish.CurrentFrame == 1 && !BigFishApproach.IsPlaying)
			{
				BigFishApproach.Play();
			}
		}

		private void GameSpeed()
		{
			m_speedTimer = m_ms;
			if (m_speedTimer - m_timer >= m_speed)
			{
				m_timer = m_speedTimer;
				GroupChoose();
			}
			GroupPlay();
		}

		private void CatchFish()
		{
			m_fishCaught++;
			m_speedTimer = m_ms;
		}

		private void PengCtrl()
		{
			if (Penguin.CurrentFrame < 10)
			{
				if (m_hookIsHit)
				{
					Penguin.GotoAndStop(3);
				}
				else if (m_ymouse <= ICE_POINT)
				{
					Penguin.GotoAndStop(1);
				}
				else
				{
					Penguin.GotoAndStop(2);
				}
			}
			PenguinCan.GotoAndStop((m_lives < 1) ? 2 : 1);
		}

		private void HookMove()
		{
			float num = GetY(Line) + m_lineExtra;
			if (m_ymouse >= num && m_ymouse < HOOK_BOTTOM)
			{
				SetY(Hook, m_ymouse);
			}
			else if (m_ymouse >= HOOK_BOTTOM)
			{
				SetY(Hook, HOOK_BOTTOM);
			}
			else
			{
				SetY(Hook, num);
			}
			if (m_hookEmpty && !m_hookIsHit)
			{
				m_hookCurrPos = m_ymouse;
				if (m_ymouse <= ICE_POINT)
				{
					HookClip.GotoAndStop(2);
					return;
				}
				if (m_hookCurrPos < m_hookPrevPos)
				{
					HookClip.GotoAndStop(4);
				}
				else if (m_hookCurrPos > m_hookPrevPos)
				{
					HookClip.GotoAndStop(3);
				}
				else
				{
					HookClip.GotoAndStop(1);
				}
				m_hookPrevPos = m_ymouse;
			}
		}

		private void LineScale()
		{
			float y = GetY(Line);
			if (y < m_ymouse && m_ymouse < HOOK_BOTTOM)
			{
				if (!m_lineIsCut || m_ymouse < m_cutPoint + y)
				{
					SetYScale(Line, m_ymouse - y);
				}
			}
			else if (m_ymouse >= HOOK_BOTTOM && !m_lineIsCut)
			{
				SetYScale(Line, HOOK_BOTTOM - y);
			}
			else if (y > m_ymouse && !m_lineIsCut)
			{
				SetYScale(Line, 0f);
			}
		}

		private void LineCut(RectTransform _collider, bool _isShark, bool _isCrab)
		{
			if (_isCrab)
			{
				if (HookClip.CurrentFrame == 5)
				{
					FishFlees();
				}
				if (HookClip.CurrentFrame == 7)
				{
					GrayFishFlees();
				}
			}
			if (!_isShark)
			{
				m_hookIsFalling = true;
			}
			RectTransform rectTransform = (RectTransform)HookFall.transform;
			if (m_hookIsFalling)
			{
				SetX(rectTransform, GetX(Hook));
				SetMaskY(GetY(_collider) - m_ymouse);
			}
			m_lineIsCut = true;
			m_hookIsHit = true;
			SetVisible(HookGroup, false);
			HookClip.GotoAndStop("empty");
			SetYScale(Line, GetY(_collider) - GetY(Line));
			m_cutPoint = GetY(_collider) - GetY(Line);
		}

		private void SetMaskY(float _y)
		{
			SetY(HookFallMask, _y);
			Vector3 localScale = HookFallMask.localScale;
			HookFallContent.anchoredPosition = new Vector2((0f - HookFallMask.anchoredPosition.x) / localScale.x, (0f - HookFallMask.anchoredPosition.y) / localScale.y);
		}

		private void LineMask()
		{
			RectTransform rectTransform = (RectTransform)HookFall.transform;
			if (!m_lineIsCut)
			{
				if (!m_hookIsFalling)
				{
					SetY(rectTransform, m_ymouse);
					return;
				}
				HookFall.GotoAndStop(1);
				SetX(rectTransform, 900f);
				m_hookIsFalling = false;
			}
			else if (GetY(rectTransform) < 800f)
			{
				HookFall.GotoAndStop(2);
				SetY(rectTransform, GetY(rectTransform) + 20f);
			}
			else
			{
				HookFall.GotoAndStop(1);
				SetX(rectTransform, 900f);
				m_hookIsFalling = false;
			}
		}

		private mg_ifc_Clip ObjAt(int _item)
		{
			if (_item >= 0 && _item <= 7)
			{
				return Fish[_item];
			}
			switch (_item)
			{
			case 8:
				return OneUp;
			case 9:
				return JellyFish[0];
			case 10:
				return JellyFish[1];
			case 11:
				return FinLeft;
			case 12:
				return FinRight;
			case 13:
				return Crab1;
			case 14:
				return Crab2;
			default:
				return (_item >= 17 && _item <= 20) ? GrayFish[_item - 17] : null;
			}
		}

		private void ObjChoose(float _stopwatch, int _item)
		{
			float num = m_speedTimer - m_timer;
			if (num < _stopwatch || num > _stopwatch + 200f)
			{
				return;
			}
			if (_item >= 0 && _item <= 7)
			{
				ObjAt(_item).Play();
			}
			else if (_item == 8 && m_lives < 3)
			{
				ObjAt(_item).Play();
			}
			else if (_item == 9 || _item == 10)
			{
				ObjAt(_item).Play();
			}
			else if (_item == 11 || _item == 12)
			{
				if (!m_sharkActive)
				{
					ObjAt(_item).Play();
				}
			}
			else if (_item == 13 || _item == 14)
			{
				if (!m_crabActive)
				{
					ObjAt(_item).Play();
				}
			}
			else if (_item == 15)
			{
				if (!m_kickerLeftMove)
				{
					KickerLeftObj.GotoAndStop(Mathf.RoundToInt(Random01() * 1f + 1f));
					SetY(KickerLeft, Random01() * 200f + 235f);
					m_kickerLeftMove = true;
				}
			}
			else if (_item == 16)
			{
				if (!m_kickerRightMove)
				{
					KickerRightObj.GotoAndStop(Mathf.RoundToInt(Random01() * 1f + 1f));
					SetY(KickerRight, Random01() * 200f + 235f);
					m_kickerRightMove = true;
				}
			}
			else if (_item >= 17 && _item <= 20 && m_fishCaught < 56 && m_grayFishMode)
			{
				ObjAt(_item).Play();
			}
		}

		private void GroupChoose()
		{
			if (m_level == 1)
			{
				m_groups = Mathf.FloorToInt(Random01() * 10f + 1f);
			}
			else if (m_level == 2)
			{
				m_groups = Mathf.FloorToInt(Random01() * 20f + 1f);
			}
			else if (m_level == 3)
			{
				m_groups = Mathf.FloorToInt(Random01() * 30f + 1f);
			}
			else if (m_level == 4)
			{
				m_groups = Mathf.FloorToInt(Random01() * 30f + 11f);
			}
		}

		private void GroupPlay()
		{
			switch (m_groups)
			{
			case 0:
				ObjChoose(100f, 18);
				ObjChoose(800f, 20);
				ObjChoose(1200f, 5);
				break;
			case 1:
				ObjChoose(100f, 0);
				ObjChoose(400f, 15);
				ObjChoose(800f, 18);
				ObjChoose(1500f, 6);
				break;
			case 2:
				ObjChoose(300f, 7);
				ObjChoose(1400f, 3);
				break;
			case 3:
				ObjChoose(1200f, 5);
				ObjChoose(1900f, 16);
				break;
			case 4:
				ObjChoose(100f, 15);
				ObjChoose(600f, 1);
				ObjChoose(900f, 5);
				ObjChoose(1500f, 18);
				break;
			case 5:
				ObjChoose(300f, 4);
				ObjChoose(800f, 3);
				ObjChoose(900f, 15);
				break;
			case 6:
				ObjChoose(200f, 7);
				ObjChoose(300f, 15);
				ObjChoose(1900f, 6);
				break;
			case 7:
				ObjChoose(300f, 4);
				ObjChoose(800f, 2);
				break;
			case 8:
				ObjChoose(300f, 7);
				ObjChoose(400f, 16);
				ObjChoose(800f, 20);
				break;
			case 9:
				ObjChoose(500f, 2);
				ObjChoose(800f, 20);
				break;
			case 10:
				ObjChoose(100f, 16);
				ObjChoose(200f, 2);
				ObjChoose(900f, 3);
				break;
			case 11:
				ObjChoose(100f, 15);
				ObjChoose(200f, 16);
				ObjChoose(800f, 3);
				ObjChoose(1200f, 19);
				break;
			case 12:
				ObjChoose(100f, 6);
				ObjChoose(2000f, 3);
				ObjChoose(2200f, 9);
				break;
			case 13:
				ObjChoose(500f, 8);
				break;
			case 14:
				ObjChoose(800f, 6);
				ObjChoose(1200f, 10);
				break;
			case 15:
				ObjChoose(400f, 3);
				ObjChoose(1000f, 6);
				ObjChoose(1100f, 10);
				break;
			case 16:
				ObjChoose(100f, 17);
				ObjChoose(800f, 20);
				ObjChoose(1600f, 1);
				break;
			case 17:
				ObjChoose(900f, 10);
				ObjChoose(1200f, 9);
				break;
			case 18:
				ObjChoose(900f, 9);
				ObjChoose(1200f, 10);
				ObjChoose(1300f, 7);
				break;
			case 19:
				ObjChoose(200f, 9);
				ObjChoose(400f, 4);
				ObjChoose(1300f, 3);
				break;
			case 20:
				ObjChoose(900f, 10);
				ObjChoose(1200f, 17);
				ObjChoose(2400f, 9);
				break;
			case 21:
				ObjChoose(100f, 11);
				break;
			case 22:
				ObjChoose(100f, 12);
				break;
			case 23:
				ObjChoose(200f, 11);
				ObjChoose(400f, 6);
				ObjChoose(1300f, 9);
				break;
			case 24:
				ObjChoose(900f, 12);
				ObjChoose(1000f, 15);
				ObjChoose(1900f, 2);
				break;
			case 25:
				ObjChoose(100f, 10);
				ObjChoose(2000f, 11);
				break;
			case 26:
				ObjChoose(100f, 15);
				ObjChoose(500f, 11);
				ObjChoose(900f, 7);
				break;
			case 27:
				ObjChoose(100f, 6);
				ObjChoose(900f, 12);
				break;
			case 28:
				ObjChoose(200f, 0);
				ObjChoose(900f, 12);
				ObjChoose(1900f, 9);
				break;
			case 29:
				ObjChoose(600f, 9);
				ObjChoose(1200f, 17);
				break;
			case 30:
				ObjChoose(500f, 2);
				ObjChoose(1200f, 16);
				ObjChoose(1700f, 12);
				break;
			case 31:
				ObjChoose(400f, 13);
				break;
			case 32:
				ObjChoose(400f, 14);
				break;
			case 33:
				ObjChoose(100f, 13);
				ObjChoose(1900f, 14);
				break;
			case 34:
				ObjChoose(400f, 13);
				ObjChoose(800f, 1);
				ObjChoose(1600f, 9);
				break;
			case 35:
				ObjChoose(700f, 14);
				ObjChoose(800f, 5);
				ObjChoose(1600f, 12);
				ObjChoose(2400f, 19);
				break;
			case 36:
				ObjChoose(200f, 9);
				ObjChoose(1600f, 10);
				ObjChoose(1700f, 3);
				break;
			case 37:
				ObjChoose(600f, 8);
				ObjChoose(1200f, 10);
				ObjChoose(1900f, 14);
				break;
			case 38:
				ObjChoose(100f, 8);
				ObjChoose(200f, 18);
				ObjChoose(900f, 4);
				ObjChoose(2200f, 14);
				break;
			case 39:
				ObjChoose(1000f, 7);
				ObjChoose(1200f, 15);
				break;
			case 40:
				ObjChoose(300f, 17);
				ObjChoose(1400f, 13);
				ObjChoose(2800f, 1);
				break;
			}
		}

		private void HazardHit()
		{
			if (m_level > 0)
			{
				FishHit();
				KickerHit();
				GrayFishHit();
			}
			if (m_level > 1)
			{
				JellyFishHit();
				OneUpHit();
			}
			if (m_level > 2)
			{
				SharkHit();
			}
		}

		private void FishHit()
		{
			if (HookClip.CurrentFrame >= 5)
			{
				return;
			}
			for (int i = 0; i < Fish.Length; i++)
			{
				if (Fish[i].CurrentFrame > 1 && HitTest(FishHot[i], HookHot))
				{
					Fish[i].GotoAndStop(1);
					HookClip.GotoAndStop(5);
					m_hookEmpty = false;
					PlaySound(mg_ifc_ESound.CHOMP);
				}
			}
		}

		private void AddFish(bool _gray)
		{
			if (m_iceboxArrayPos < m_iceboxArray.Length && m_currentFish == m_iceboxArray[m_iceboxArrayPos])
			{
				m_currentFish = 1;
				m_iceboxArrayPos++;
				Icebox.NextFrame();
			}
			else
			{
				m_currentFish++;
			}
			foreach (mg_ifc_Block mg_ifc_Block in Blocks)
			{
				if (mg_ifc_Block.Index != m_iceboxArrayPos)
				{
					continue;
				}
				mg_ifc_Block.Clip.NextFrame();
				if (_gray && m_currentFish >= 1 && m_currentFish <= mg_ifc_Block.Fish.Length && mg_ifc_Block.Fish[m_currentFish - 1] != null)
				{
					mg_ifc_Block.Fish[m_currentFish - 1].GotoAndStop(2);
				}
			}
			if (_gray)
			{
				m_grayFishTotal++;
			}
			else
			{
				m_orangeFishTotal++;
			}
		}

		private void FishDrop()
		{
			int currentFrame = HookClip.CurrentFrame;
			if (currentFrame != 5 && currentFrame != 7)
			{
				return;
			}
			bool flag = currentFrame == 7;
			if (m_ymouse <= ICE_POINT)
			{
				m_consecutiveFishCaught++;
				if (flag)
				{
					m_greyFishCaught++;
				}
				HookClip.GotoAndStop(2);
				AddFish(flag);
				CatchFish();
				IceboxNumber.text = m_fishCaught.ToString();
				IceboxLabel.text = FishWord(m_fishCaught == 1) + " ";
				PlaySound(mg_ifc_ESound.FISH_ICEBOX);
			}
			else
			{
				HookClip.GotoAndStop(1);
				if (flag)
				{
					GrayFishFlees();
				}
				else
				{
					FishFlees();
				}
			}
			m_hookEmpty = true;
		}

		private void FishFlees()
		{
			Flee(FishFlee);
		}

		private void GrayFishFlees()
		{
			Flee(GrayFishFlee);
		}

		private void Flee(mg_ifc_Clip _clip)
		{
			m_consecutiveFishCaught = 0;
			PlaySound(mg_ifc_ESound.FISH_FLEE);
			RectTransform rectTransform = (RectTransform)_clip.transform;
			rectTransform.anchoredPosition = Hook.anchoredPosition;
			_clip.GotoAndPlay(2);
		}

		private void OnFleeFrame(mg_ifc_Clip _clip, int _frame)
		{
			if (_frame == 23)
			{
				_clip.GotoAndStop(1);
				SetX((RectTransform)_clip.transform, 900f);
			}
		}

		private void JellyFishHit()
		{
			if (m_hookIsHit)
			{
				return;
			}
			for (int i = 0; i < JellyFish.Length; i++)
			{
				if (JellyFish[i].CurrentFrame > 1 && (HitTest(JellyFishHot[i], HookHot) || HitTest(JellyFishHot[i], Line)))
				{
					m_hookIsHit = true;
					if (HookClip.CurrentFrame == 5)
					{
						FishFlees();
					}
					else if (HookClip.CurrentFrame == 7)
					{
						GrayFishFlees();
					}
					m_jellyFishHitCount++;
					HookClip.GotoAndStop(6);
					LineClip.GotoAndStop(2);
					Penguin.GotoAndStop("electro");
				}
			}
		}

		private void OnJellyFrame(mg_ifc_Clip _clip, int _frame)
		{
			if (_frame == 2)
			{
				SetY((RectTransform)_clip.transform, 250f + Random01() * 200f);
			}
		}

		private void SharkDist(RectTransform _shark, mg_ifc_Clip _clip)
		{
			float num = GetX(_shark) - GetX(Hook);
			float num2 = GetY(_shark) - GetY(Hook);
			_clip.GotoAndStop((Mathf.Sqrt(num * num + num2 * num2) < 150f && !m_lineIsCut) ? 2 : 1);
		}

		private void MoveSharks()
		{
			RectTransform rectTransform = (RectTransform)SharkLeft.transform;
			RectTransform rectTransform2 = (RectTransform)SharkRight.transform;
			if (m_sharkLeftMove)
			{
				SetX(rectTransform, GetX(rectTransform) + 12f);
				SharkDist(rectTransform, SharkLeft);
			}
			if (GetX(rectTransform) > 1500f)
			{
				SetX(rectTransform, -100f);
				m_sharkLeftMove = false;
				m_sharkActive = false;
			}
			if (m_sharkRightMove)
			{
				SetX(rectTransform2, GetX(rectTransform2) - 12f);
				SharkDist(rectTransform2, SharkRight);
			}
			if (GetX(rectTransform2) < -700f)
			{
				SetX(rectTransform2, 1000f);
				m_sharkRightMove = false;
				m_sharkActive = false;
			}
		}

		private void OnFinFrame(mg_ifc_Clip _clip, int _frame)
		{
			bool flag = _clip == FinLeft;
			if (_frame == 2)
			{
				m_sharkActive = true;
			}
			else if (_frame == 101)
			{
				RectTransform transform = (RectTransform)(flag ? SharkLeft : SharkRight).transform;
				SetY(transform, 300f + Random01() * 100f);
				if (flag)
				{
					m_sharkLeftMove = true;
				}
				else
				{
					m_sharkRightMove = true;
				}
			}
		}

		private void MoveKickers()
		{
			if (m_kickerRightMove)
			{
				SetX(KickerRight, GetX(KickerRight) - 4f);
			}
			if (GetX(KickerRight) < -300f)
			{
				SetX(KickerRight, 1000f);
				m_kickerRightMove = false;
			}
			if (m_kickerLeftMove)
			{
				SetX(KickerLeft, GetX(KickerLeft) + 4f);
			}
			if (GetX(KickerLeft) > 1000f)
			{
				SetX(KickerLeft, -300f);
				m_kickerLeftMove = false;
			}
		}

		private void SharkHit()
		{
			if (m_hookIsHit)
			{
				return;
			}
			RectTransform collider = (RectTransform)SharkLeft.transform;
			RectTransform collider2 = (RectTransform)SharkRight.transform;
			if (HitTest(SharkLeftHot, HookHot))
			{
				if (!m_hookEmpty)
				{
					FeedTheShark();
				}
				LineCut(collider, true, false);
			}
			if (HitTest(SharkRightHot, HookHot))
			{
				if (!m_hookEmpty)
				{
					FeedTheShark();
				}
				LineCut(collider2, true, false);
			}
		}

		private void FeedTheShark()
		{
			m_consecutiveFishCaught = 0;
			PlaySound(mg_ifc_ESound.SHARK);
		}

		private void OnCrabFrame(mg_ifc_Clip _clip, int _frame)
		{
			if (_frame == 148)
			{
				PlaySound(mg_ifc_ESound.SNIP);
			}
			else if (_frame == 149)
			{
				CrabHit();
			}
		}

		private void CrabHit()
		{
			if (m_hookIsHit)
			{
				return;
			}
			if (HitTest(Crab1Hot, Line))
			{
				m_linesCutByCrab++;
				LineCut((RectTransform)Crab1.transform, false, true);
			}
			if (HitTest(Crab2Hot, Line))
			{
				m_linesCutByCrab++;
				LineCut((RectTransform)Crab2.transform, false, true);
			}
		}

		private void KickerHit()
		{
			KickerHit(KickerLeftHot);
			KickerHit(KickerRightHot);
		}

		private void KickerHit(RectTransform _hot)
		{
			if (!HitTest(_hot, HookHot))
			{
				return;
			}
			if (HookClip.CurrentFrame == 5)
			{
				HookClip.GotoAndStop(1);
				FishFlees();
				HookMove();
				m_hookEmpty = true;
			}
			if (HookClip.CurrentFrame == 7)
			{
				HookClip.GotoAndStop(1);
				GrayFishFlees();
				HookMove();
				m_hookEmpty = true;
			}
		}

		private void GrayFishHit()
		{
			if (HookClip.CurrentFrame >= 5)
			{
				return;
			}
			for (int i = 0; i < GrayFish.Length; i++)
			{
				if (GrayFish[i].CurrentFrame > 1 && HitTest(GrayFishHot[i], HookHot))
				{
					GrayFish[i].GotoAndStop(1);
					HookClip.GotoAndStop(7);
					m_hookEmpty = false;
					PlaySound(mg_ifc_ESound.CHOMP);
				}
			}
		}

		private void BigFishHitCheck()
		{
			if (BigFish.CurrentFrame < 165)
			{
				BigFishObj.GotoAndStop(HitTest(BigFishNearHot, HookHot) ? 2 : 1);
			}
			if (HitTest(BigFishHot, HookHot))
			{
				m_isBigFishCaught = true;
				m_gameRunning = false;
				SetVisible(HookGroup, false);
				Main.NextFrame();
			}
		}

		private void OneUpHit()
		{
			if (OneUpGroup.alpha >= 0.999f && HookClip.CurrentFrame < 50 && HitTest(OneUpHot, HookHot))
			{
				OneUpGroup.alpha -= 0.1f;
				m_lives++;
				Lives.text = m_lives.ToString();
				OneUpTextTransform.anchoredPosition = new Vector2(367f, -330f);
				OneUpText.Play();
				PlaySound(mg_ifc_ESound.DING);
			}
			if (OneUpGroup.alpha < 0.999f)
			{
				OneUpGroup.alpha -= 0.1f;
			}
			if (OneUpGroup.alpha < 0.1f)
			{
				OneUp.GotoAndStop(1);
				OneUpGroup.alpha = 1f;
			}
		}

		private void OnOneUpTextFrame(mg_ifc_Clip _clip, int _frame)
		{
			if (_frame == 11)
			{
				OneUpTextTransform.anchoredPosition = new Vector2(1000f, -100f);
			}
		}

		private void NeedWorm()
		{
			Prompt.GotoAndStop(2);
		}

		private void GetWorm(float _yvar)
		{
			if (m_lives > 0 && Prompt.CurrentFrame == 2 && m_ymouse <= ICE_POINT + _yvar)
			{
				HookClip.GotoAndStop(2);
				Prompt.GotoAndStop(1);
				SetVisible(HookGroup, true);
				m_hookIsHit = false;
				m_hookEmpty = true;
				LoseLife();
				m_lineIsCut = false;
			}
		}

		private void LoseLife()
		{
			m_hookIsHit = false;
			m_hasLostLife = true;
			m_lives--;
			Lives.text = m_lives.ToString();
			SetVisible(HookGroup, true);
		}

		private void OnHookFrame(mg_ifc_Clip _clip, int _frame)
		{
			if (_frame == 50 && m_inRound)
			{
				if (m_lives == 0)
				{
					EndGame();
				}
				else
				{
					NeedWorm();
				}
			}
		}

		private void EndGame()
		{
			if (!m_gameRunning)
			{
				return;
			}
			m_gameRunning = false;
			SetVisible(HookGroup, false);
			SetVisible(GameOverGroup, true);
			string text;
			if (m_grayFishMode)
			{
				GameOver.GotoAndStop(2);
				text = mg_ifc_Text.Replace(mg_ifc_Text.Get("ingame_yellowfishscore"), m_orangeFishTotal, m_orangeFishTotal * Config.CoinsPerYellowFish) + "\n" + mg_ifc_Text.Replace(mg_ifc_Text.Get("ingame_grayfishscore"), m_grayFishTotal, m_grayFishTotal * Config.CoinsPerGrayFish);
			}
			else
			{
				GameOver.GotoAndStop(1);
				text = mg_ifc_Text.Replace(mg_ifc_Text.Get("ui_fishcaught"), m_fishCaught);
			}
			foreach (TMP_Text tMP_Text in GameOverTexts)
			{
				tMP_Text.text = text;
			}
		}

		private void OnApproachFrame(mg_ifc_Clip _clip, int _frame)
		{
			switch (_frame)
			{
			case 249:
				Fish[1].Play();
				break;
			case 311:
				Fish[6].Play();
				break;
			case 489:
				Fish[3].Play();
				break;
			case 769:
				BigFish.Play();
				break;
			}
		}

		private void OnBigFishFrame(mg_ifc_Clip _clip, int _frame)
		{
			if (_frame == 227)
			{
				EndGame();
			}
		}

		private void OnPuffleFrame(mg_ifc_Clip _clip, int _frame)
		{
			if (_frame == 237)
			{
				LevelUp();
			}
		}

		private void OnWinFrame(mg_ifc_Clip _clip, int _frame)
		{
			if (_frame != 202 && _frame != 210)
			{
				return;
			}
			int num = m_orangeFishTotal * Config.CoinsPerYellowFish;
			int num2 = m_grayFishTotal * Config.CoinsPerGrayFish;
			string text = mg_ifc_Text.Replace(mg_ifc_Text.Get("ingame_yellowfishscore"), m_orangeFishTotal, num);
			if (m_grayFishMode)
			{
				text = text + "\n" + mg_ifc_Text.Replace(mg_ifc_Text.Get("ingame_grayfishscore"), m_grayFishTotal, num2);
			}
			text = text + "\n" + mg_ifc_Text.Replace(mg_ifc_Text.Get("ingame_bigfishscore"), Config.MulletBonus);
			if (_frame == 210)
			{
				text = text + "\n" + mg_ifc_Text.Replace(mg_ifc_Text.Get("ingame_totalcoins"), num + num2 + Config.MulletBonus);
			}
			WinText.text = text;
		}
	}
}
