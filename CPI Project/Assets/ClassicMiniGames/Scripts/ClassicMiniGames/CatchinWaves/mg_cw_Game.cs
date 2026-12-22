using System;
using System.Collections.Generic;
using UnityEngine;

namespace CatchinWaves
{
	internal sealed partial class mg_cw_Game
	{
		public const int STYLE_FREESTYLE = 0;

		public const int STYLE_COMPETITION = 1;

		public const int STYLE_SURVIVAL = 2;

		private const string LIB = "cw";

		private const int PAGES_GAME = 0;

		private const int PAGES_MENU = 1;

		private const int PAGES_END = 3;

		private const int TITLE_MAIN = 2;

		private const int TITLE_FIRST_HELP = 3;

		private const int TITLE_LAST_HELP = 5;

		private const int BUTTON_EXIT = 808;

		private const int BUTTON_NEXT_WAVE_INTRO = 1069;

		private const int BUTTON_START_WAVE = 1154;

		private const int BUTTON_SKIP = 1229;

		private const int BUTTON_NEXT_WAVE = 1250;

		private const int BUTTON_LESSON = 1359;

		private const int BUTTON_FREESTYLE = 1372;

		private const int BUTTON_SURVIVAL = 1407;

		private const int BUTTON_COMPETITION = 1423;

		private const int BUTTON_INSTRUCTIONS = 1453;

		private const int BUTTON_MAIN = 1498;

		private const int BUTTON_NEXT = 1505;

		private const int BUTTON_BACK = 1521;

		private const int BUTTON_DONE = 1620;

		private const int DEMO_POINTS_TEXT = 1546;

		public mg_cw_Input Input;

		public mg_cw_Audio Audio;

		public Func<string, string> Translate;

		public Action<int> OnGameOver;

		public Action<int> OnRoundOver;

		public Action<bool> OnPuffleChanged;

		public bool PuffleWanted = true;

		public int PlayStyle;

		public bool ShowTips;

		public bool HasPuffle;

		public double StylePoints;

		public int Coins;

		public int CoinsEarned;

		public int PrizeCoins;

		public mg_cw_Clip MyGame;

		private mg_cw_Lib m_lib;

		private mg_cw_Clip m_root;

		private mg_cw_Clip m_title;

		private mg_cw_Clip m_exit;

		private mg_cw_PuffleToggle m_toggle;

		private bool m_ended;

		private int m_preloaded;

		private double m_flipStyle;

		private double m_flipCoins;

		private int m_demoPoints;

		private double m_demoCounter;

		private readonly List<mg_cw_Clip> m_buttons = new List<mg_cw_Clip>();

		private mg_cw_Clip m_pressed;

		private mg_cw_Clip m_over;

		private bool m_wasDown;

		public mg_cw_Lib Lib()
		{
			return m_lib;
		}

		public mg_cw_Sym Sym(string _link)
		{
			return m_lib.Sym(_link);
		}

		public void Start(RectTransform _stage, mg_cw_Lib _lib = null)
		{
			m_lib = _lib ?? mg_cw_Lib.Load(LIB);
			mg_cw_Clip.FrameScript = OnFrameScript;
			mg_cw_Clip.FrameSound = null;
			mg_cw_Clip.TextInit = OnTextInit;
			m_root = mg_cw_Clip.Root(_stage);
			MyGame = new mg_cw_Clip("myGame", m_root, m_lib.Sym(0), 0);
			m_title = MyGame.Child("titlescreen");
			AttachExit();
			if (Audio != null && _lib == null)
			{
				Audio.PlayMusic();
				Audio.Play(mg_cw_Constants.SFX_PREFIX + "backgroundLoop", 99, mg_cw_Constants.AMBIENCE_VOLUME, 0.0);
			}
		}

		public mg_cw_Lib Detach()
		{
			mg_cw_Lib lib = m_lib;
			m_lib = null;
			Destroy();
			lib.ReleaseGroup(PAGES_GAME);
			lib.ReleaseGroup(PAGES_END);
			return lib;
		}

		public void Destroy()
		{
			mg_cw_Clip.FrameScript = null;
			mg_cw_Clip.FrameSound = null;
			mg_cw_Clip.TextInit = null;
			if (m_root != null)
			{
				m_root.Remove();
				m_root = null;
			}
			if (m_lib != null)
			{
				m_lib.Unload();
				m_lib = null;
			}
		}

		public bool InGame()
		{
			return m_surfing && m_gameplay && m_player != null && !m_player.Removed;
		}

		public void Step()
		{
			if (m_ended || m_root == null)
			{
				return;
			}
			PreloadPages();
			UpdatePointer();
			if (InGame())
			{
				Input.AimStick(m_player.X, m_player.Y, m_onwater);
			}
			SurfTick();
			m_root.Tick();
			Input.EndStep();
		}

		private void AttachExit()
		{
			m_exit = MyGame.Attach(Sym("exitbtn"), "exitbtn", DEPTH_EXIT);
			m_exit.SetPosition(740.0, 20.0);
		}

		private void ReleasePages(int _group)
		{
			m_exit.Remove();
			m_lib.ReleaseGroup(_group);
			AttachExit();
		}

		private void PreloadPages()
		{
			if (MyGame.CurrentFrame == 2 && m_preloaded >= 0)
			{
				m_preloaded = m_lib.PreloadPage(PAGES_GAME, m_preloaded) ? (m_preloaded + 1) : (-1);
			}
		}

		public static int Rand(int _n)
		{
			return (_n > 0) ? UnityEngine.Random.Range(0, _n) : 0;
		}

		public static double Round(double _v)
		{
			return Math.Floor(_v + 0.5);
		}

		public string Text(string _id)
		{
			return ((Translate != null) ? Translate(_id) : null) ?? string.Empty;
		}

		private string CoinPrizeText(int _coins)
		{
			return Text("menu_coin_prize").Replace("%0", _coins.ToString()).ToUpper();
		}

		private string OnTextInit(mg_cw_Lib _lib, int _id, string _name)
		{
			switch (_id)
			{
			case TIP_TEXT:
				return Text(m_tipToken ?? "tips_steer");
			case DEMO_POINTS_TEXT:
				return m_demoPoints.ToString();
			case 1631:
				return CoinPrizeText((PlayStyle == STYLE_SURVIVAL) ? mg_cw_Constants.COINS_SURVIVAL_FINISH : mg_cw_Constants.COINS_FIRST_PLACE);
			case 1704:
				return CoinPrizeText(mg_cw_Constants.COINS_SECOND_PLACE);
			case 1677:
				return CoinPrizeText(mg_cw_Constants.COINS_THIRD_PLACE);
			case 700:
				return " + " + Text("game_distance").ToUpper();
			}
			string value;
			if (!mg_cw_TextTable.TOKENS.TryGetValue(_id, out value))
			{
				return null;
			}
			if (value[0] == mg_cw_TextTable.UPPER)
			{
				return Text(value.Substring(1)).ToUpper();
			}
			return Text(value);
		}

		private static void SetPathText(mg_cw_Clip _clip, string _path, string _text)
		{
			mg_cw_Clip mg_cw_Clip = (_clip != null) ? _clip.Find(_path) : null;
			if (mg_cw_Clip != null)
			{
				mg_cw_Clip.SetText(_text);
			}
		}

		private static void SetTextById(mg_cw_Clip _clip, int _id, string _text)
		{
			foreach (mg_cw_Clip child in _clip.Children)
			{
				if (child.TextDef != null && child.TextDef.Id == _id)
				{
					child.SetText(_text);
				}
				else if (child.Text == null)
				{
					SetTextById(child, _id, _text);
				}
			}
		}

		public int PlaySound(string _name)
		{
			return (Audio != null) ? Audio.Play(mg_cw_Constants.SFX_PREFIX + _name, 1, 100.0, 0.0) : 0;
		}

		private void UpdatePointer()
		{
			m_buttons.Clear();
			m_root.CollectButtons(m_buttons);
			if (Input.TakeExit())
			{
				Release(FindButton(BUTTON_EXIT));
				return;
			}
			if (Input.Device == mg_cw_Input.DEVICE_PAD)
			{
				UpdateFocus();
				return;
			}
			mg_cw_Clip mg_cw_Clip = null;
			for (int num = m_buttons.Count - 1; num >= 0; num--)
			{
				if (Input.HasPointer && m_buttons[num].HitArea(Input.PointerX, Input.PointerY))
				{
					mg_cw_Clip = m_buttons[num];
					break;
				}
			}
			bool pointerDown = Input.PointerDown;
			if (pointerDown && !m_wasDown)
			{
				m_pressed = mg_cw_Clip;
				if (mg_cw_Clip != null)
				{
					PlaySound("drip");
				}
			}
			SetOver(mg_cw_Clip);
			if (mg_cw_Clip != null)
			{
				mg_cw_Clip.ButtonState((pointerDown && m_pressed == mg_cw_Clip) ? 2 : 1);
			}
			if (!pointerDown && m_wasDown)
			{
				mg_cw_Clip pressed = m_pressed;
				m_pressed = null;
				if (pressed != null && pressed == mg_cw_Clip && !pressed.Removed)
				{
					Release(pressed);
				}
			}
			m_wasDown = pointerDown;
		}

		private void SetOver(mg_cw_Clip _button)
		{
			if (m_over != _button)
			{
				if (m_over != null && !m_over.Removed)
				{
					m_over.ButtonState(0);
				}
				m_over = _button;
			}
		}

		private mg_cw_Clip FindButton(int _id)
		{
			foreach (mg_cw_Clip button in m_buttons)
			{
				if (button.Sym.Id == _id && !IsToggle(button))
				{
					return button;
				}
			}
			return null;
		}

		private bool IsToggle(mg_cw_Clip _button)
		{
			return m_toggle != null && m_toggle.Button == _button;
		}

		private void UpdateFocus()
		{
			m_wasDown = false;
			m_pressed = null;
			Vector2 vector = Input.TakeNavigation();
			bool flag = Input.TakeSubmit();
			bool flag2 = Input.TakeCancel();
			if (InGame())
			{
				SetOver(null);
				return;
			}
			if (flag2 && InstructionsOpen())
			{
				PlaySound("drip");
				m_title.GotoAndStop("main");
				return;
			}
			if (m_over == null || m_over.Removed || !m_buttons.Contains(m_over))
			{
				m_over = null;
				SetOver(DefaultFocus());
			}
			if (vector != Vector2.zero && m_over != null)
			{
				mg_cw_Clip mg_cw_Clip = NextFocus(m_over, vector);
				if (mg_cw_Clip != null)
				{
					SetOver(mg_cw_Clip);
				}
			}
			if (m_over != null)
			{
				m_over.ButtonState(1);
				if (flag)
				{
					PlaySound("drip");
					Release(m_over);
				}
			}
		}

		private mg_cw_Clip DefaultFocus()
		{
			foreach (mg_cw_Clip button in m_buttons)
			{
				if (button.Sym.Id != BUTTON_EXIT && !IsToggle(button))
				{
					return button;
				}
			}
			return null;
		}

		private mg_cw_Clip NextFocus(mg_cw_Clip _from, Vector2 _direction)
		{
			Vector2 vector = Center(_from);
			mg_cw_Clip result = null;
			float num = float.MaxValue;
			foreach (mg_cw_Clip button in m_buttons)
			{
				if (button == _from)
				{
					continue;
				}
				Vector2 vector2 = Center(button) - vector;
				float num2 = Vector2.Dot(vector2, _direction);
				if (num2 > 1f)
				{
					float num3 = num2 + 2f * Mathf.Abs(vector2.x * _direction.y - vector2.y * _direction.x);
					if (num3 < num)
					{
						num = num3;
						result = button;
					}
				}
			}
			return result;
		}

		private static Vector2 Center(mg_cw_Clip _clip)
		{
			double _x;
			double _y;
			double _x2;
			double _y2;
			if (_clip.WorldBounds(out _x, out _y, out _x2, out _y2))
			{
				return new Vector2((float)(_x + _x2) * 0.5f, (float)(_y + _y2) * 0.5f);
			}
			mg_cw_M worldMatrix = _clip.WorldMatrix;
			return new Vector2((float)worldMatrix.TX, (float)worldMatrix.TY);
		}

		private bool InstructionsOpen()
		{
			return m_title != null && !m_title.Removed && m_title.CurrentFrame >= TITLE_FIRST_HELP && m_title.CurrentFrame <= TITLE_LAST_HELP;
		}

		private void Release(mg_cw_Clip _button)
		{
			if (_button == null)
			{
				return;
			}
			if (IsToggle(_button))
			{
				PuffleWanted = !PuffleWanted;
				m_toggle.Show(PuffleWanted, PuffleText());
				if (OnPuffleChanged != null)
				{
					OnPuffleChanged(PuffleWanted);
				}
				return;
			}
			switch (_button.Sym.Id)
			{
			case BUTTON_EXIT:
				if (InstructionsOpen())
				{
					m_title.GotoAndStop("main");
				}
				else
				{
					EndGame();
				}
				break;
			case BUTTON_LESSON:
				StartStyle(STYLE_FREESTYLE, true);
				break;
			case BUTTON_FREESTYLE:
				StartStyle(STYLE_FREESTYLE, false);
				break;
			case BUTTON_COMPETITION:
				StartStyle(STYLE_COMPETITION, false);
				break;
			case BUTTON_SURVIVAL:
				StartStyle(STYLE_SURVIVAL, false);
				break;
			case BUTTON_INSTRUCTIONS:
				m_title.GotoAndStop("howtoplay1");
				break;
			case BUTTON_MAIN:
				m_title.GotoAndStop("main");
				break;
			case BUTTON_NEXT:
				m_title.GotoAndStop(m_title.CurrentFrame + 1);
				break;
			case BUTTON_BACK:
				m_title.GotoAndStop(m_title.CurrentFrame - 1);
				break;
			case BUTTON_START_WAVE:
				_button.Parent.GotoAndPlay(HasPuffle ? "liftedpuffletrue" : "liftedpufflefalse");
				break;
			case BUTTON_SKIP:
				MyGame.GotoAndStop("gameplay");
				break;
			case BUTTON_NEXT_WAVE_INTRO:
				if (m_doneWave3)
				{
					FinishRun();
				}
				else
				{
					m_cutscene.GotoAndStop("newjudges");
				}
				break;
			case BUTTON_NEXT_WAVE:
				ResetLevel();
				break;
			case BUTTON_DONE:
				EndRound();
				break;
			}
		}

		private void StartStyle(int _style, bool _tips)
		{
			PlayStyle = _style;
			ShowTips = _tips;
			HasPuffle = PuffleWanted && _style != STYLE_SURVIVAL;
			StylePoints = 0.0;
			m_flipStyle = 0.0;
			m_flipCoins = 0.0;
			m_doneWave1 = false;
			m_doneWave2 = false;
			m_doneWave3 = false;
			m_doneWave4 = false;
			if (_style == STYLE_COMPETITION)
			{
				PickJudges();
			}
			MyGame.GotoAndStop("drop");
		}

		private void SetupIntro()
		{
			mg_cw_Clip mg_cw_Clip = MyGame.Child("cutscene");
			if (mg_cw_Clip == null || PlayStyle == STYLE_COMPETITION)
			{
				return;
			}
			mg_cw_Clip.GotoAndPlay(HasPuffle ? "liftedpuffletrue" : "liftedpufflefalse");
			mg_cw_Clip mg_cw_Clip2 = mg_cw_Clip.Find("introlaunch.competitors");
			if (mg_cw_Clip2 == null)
			{
				return;
			}
			if (PlayStyle == STYLE_FREESTYLE)
			{
				mg_cw_Clip2.Visible = false;
				return;
			}
			mg_cw_Clip2.GotoAndPlay("survival");
			mg_cw_Clip mg_cw_Clip3 = mg_cw_Clip2.Child("puffle");
			if (mg_cw_Clip3 != null)
			{
				mg_cw_Clip3.GotoAndStop(PuffleWanted ? "show" : "hide");
			}
		}

		private void AddStylePoints(double _points)
		{
			StylePoints += _points;
			ShowScore();
		}

		private void AddFlipCoins(int _flips, bool _trick, double _points)
		{
			if (_flips <= 0)
			{
				return;
			}
			double num;
			if (_flips <= 3)
			{
				num = _flips * (_flips + 1) / 2;
			}
			else
			{
				double num2 = (double)(mg_cw_Constants.COINS_TEN_FLIPS - mg_cw_Constants.COINS_THREE_FLIPS) / 7.0;
				num = Math.Min(mg_cw_Constants.COINS_TEN_FLIPS, (double)mg_cw_Constants.COINS_THREE_FLIPS + (double)(_flips - 3) * num2);
			}
			m_flipStyle += _points;
			m_flipCoins += _trick ? (num * 2.0) : num;
		}

		private int DistanceUnits()
		{
			return (int)Round(m_distancetravelled / 100.0);
		}

		private int DistanceCoins()
		{
			return (PlayStyle == STYLE_SURVIVAL) ? (DistanceUnits() * mg_cw_Constants.COINS_PER_SURVIVAL_DISTANCE) : 0;
		}

		private void UpdateRunningCoins()
		{
			CoinsEarned = (int)Round((StylePoints - m_flipStyle) / (double)mg_cw_Constants.POINTS_PER_COIN + m_flipCoins);
			Coins = CoinsEarned + DistanceCoins();
			if (PlayStyle == STYLE_SURVIVAL)
			{
				ShowScore();
			}
		}

		private void ShowScore()
		{
			if (m_hud == null || m_hud.Removed)
			{
				return;
			}
			int num = (int)Round(StylePoints);
			if (PlayStyle == STYLE_SURVIVAL)
			{
				num += DistanceUnits() * 200;
			}
			SetPathText(m_hud, (PlayStyle == STYLE_SURVIVAL) ? "displayscore.survivalScore_tf" : "displayscore.stylePoints_tf", num.ToString());
		}

		private void FinishRun()
		{
			m_gameplay = false;
			m_surfing = false;
			UpdateRunningCoins();
			PrizeCoins = 0;
			string label = "endnormal";
			if (PlayStyle == STYLE_SURVIVAL)
			{
				PrizeCoins = DistanceCoins();
				if (m_doneWave4)
				{
					Coins += mg_cw_Constants.COINS_SURVIVAL_FINISH;
				}
				label = m_doneWave4 ? "endsurvivalgood" : "endsurvivalbad";
			}
			else if (PlayStyle == STYLE_COMPETITION)
			{
				if (m_judgeAverage > 9)
				{
					PrizeCoins = mg_cw_Constants.COINS_FIRST_PLACE;
					label = "endcompetitionfirst";
				}
				else if (m_judgeAverage > 7)
				{
					PrizeCoins = mg_cw_Constants.COINS_SECOND_PLACE;
					label = "endcompetitionsecond";
				}
				else if (m_judgeAverage > 5)
				{
					PrizeCoins = mg_cw_Constants.COINS_THIRD_PLACE;
					label = "endcompetitionthird";
				}
				Coins += PrizeCoins;
			}
			ClearSurf();
			ReleasePages(PAGES_GAME);
			MyGame.GotoAndStop(label);
			ShowResults();
		}

		private void ClearSurf()
		{
			mg_cw_Clip[] array = MyGame.Children.ToArray();
			foreach (mg_cw_Clip mg_cw_Clip in array)
			{
				if (!mg_cw_Clip.FromTimeline && mg_cw_Clip != m_exit)
				{
					mg_cw_Clip.Remove();
				}
			}
			m_shark = null;
			m_hazard1 = null;
			m_hazard2 = null;
			m_cutscene = null;
		}

		private void ShowResults()
		{
			string text = ((int)Round(StylePoints)).ToString();
			SetPathText(MyGame, "stylePoints_tf", text);
			SetPathText(MyGame, "survivalScore_tf", text);
			SetPathText(MyGame, "coinsEarned_tf", CoinsEarned.ToString());
			SetPathText(MyGame, "prizeBonus_tf", PrizeCoins.ToString());
			SetPathText(MyGame, "finishBonus_tf", mg_cw_Constants.COINS_SURVIVAL_FINISH.ToString());
			SetPathText(MyGame, "coinsTotal_tf", Coins.ToString());
			mg_cw_Clip mg_cw_Clip = MyGame.Child("endscreen");
			if (mg_cw_Clip != null)
			{
				mg_cw_Clip.GotoAndStop(PuffleWanted ? "haspuffle" : "nopuffle");
			}
			mg_cw_Clip mg_cw_Clip2 = MyGame.Child("cutscenepuffle");
			if (mg_cw_Clip2 != null && PuffleWanted)
			{
				mg_cw_Clip2.GotoAndStop((PlayStyle == STYLE_SURVIVAL) ? "showendscreen" : "show");
			}
		}

		private void EndRound()
		{
			if (m_ended)
			{
				return;
			}
			m_ended = true;
			if (OnRoundOver != null)
			{
				OnRoundOver(Coins);
			}
		}

		private void EndGame()
		{
			if (m_ended)
			{
				return;
			}
			m_ended = true;
			if (OnGameOver != null)
			{
				OnGameOver(Coins);
			}
		}

		private string PuffleText()
		{
			return Text(PuffleWanted ? "puffle_on" : "puffle_off").ToUpper();
		}

		private void HideToggle()
		{
			if (m_toggle != null)
			{
				m_toggle.Remove();
				m_toggle = null;
			}
		}

		private void OnFrameScript(mg_cw_Clip _clip)
		{
			int id = _clip.Sym.Id;
			int currentFrame = _clip.CurrentFrame;
			int num = id * 1000 + currentFrame;
			if (TrickFrame(_clip, num) || LessonFrame(_clip, num) || JudgeFrame(_clip, id, currentFrame))
			{
				return;
			}
			switch (id)
			{
			case 144:
				if (currentFrame == 1 && _clip.Children.Count > 0)
				{
					_clip.Children[0].OnEnterFrame = DriftWake;
				}
				return;
			case 670:
			{
				mg_cw_Clip mg_cw_Clip = _clip.Child("shark");
				if (mg_cw_Clip != null)
				{
					mg_cw_Clip.ClipTo(-533.0, -703.0, 1964.5, 707.5);
				}
				return;
			}
			case 799:
				if (currentFrame <= 16)
				{
					SetPathText(_clip, "label", Text("game_hud_judge" + (currentFrame + 1) / 2));
				}
				return;
			case 1571:
				ShowTitleFrame(_clip, currentFrame);
				return;
			}
			switch (num)
			{
			case 2:
				HideToggle();
				SetupIntro();
				break;
			case 3:
				SetupSurf();
				ReleasePages(PAGES_MENU);
				break;
			case 355001:
			case 626013:
				PlaySound("splash4");
				break;
			case 355025:
			case 626025:
				if (m_waveending)
				{
					LoseBoard();
				}
				break;
			case 355074:
			case 626074:
				if (m_lives <= 1)
				{
					FinishRun();
				}
				break;
			case 355075:
			case 626075:
				if (HasPuffle)
				{
					mg_cw_Clip mg_cw_Clip2 = _clip.Child("puffle");
					if (mg_cw_Clip2 != null)
					{
						mg_cw_Clip2.GotoAndStop("show");
					}
				}
				break;
			case 355138:
			case 626138:
				if (m_lives > 1)
				{
					ResetLevel();
				}
				break;
			case 669096:
				SharkJumpEnded(_clip);
				break;
			case 674024:
			case 677024:
			case 682024:
				_clip.Remove();
				break;
			case 685005:
				if (!m_debrisWarning)
				{
					_clip.Stop();
				}
				break;
			case 920075:
			case 924075:
				_clip.Stop();
				ResetLevel();
				break;
			case 1177022:
				if (!m_doneWave4)
				{
					_clip.Stop();
				}
				break;
			case 1243001:
				ShowPanel(_clip, 0);
				break;
			case 1252101:
				ShowPanel(_clip.Child("cutscene"), JudgeRow);
				ResetJudgeTotals();
				m_challengecount = 0.0;
				break;
			case 1547049:
				m_demoPoints = 0;
				break;
			case 1549787:
				m_demoCounter = 0.0;
				_clip.OnEnterFrame = CountDemoPoints;
				break;
			case 1585060:
			case 1595060:
				_clip.OnEnterFrame = WatchWipeout;
				break;
			}
		}

		private void LoseBoard()
		{
			if (m_lives > 1)
			{
				ResetLevel();
			}
			else
			{
				FinishRun();
			}
		}

		private void WatchWipeout(mg_cw_Clip _clip)
		{
			if (m_wipeout)
			{
				_clip.OnEnterFrame = null;
				_clip.GotoAndPlay("end");
			}
		}

		private void CountDemoPoints(mg_cw_Clip _clip)
		{
			if (m_demoCounter < 1.0)
			{
				m_demoCounter += 0.4;
				return;
			}
			m_demoCounter = 0.0;
			m_demoPoints++;
			SetTextById(_clip, DEMO_POINTS_TEXT, m_demoPoints.ToString());
		}

		private void ShowTitleFrame(mg_cw_Clip _clip, int _frame)
		{
			m_title = _clip;
			if (_frame == TITLE_MAIN && m_toggle == null)
			{
				m_toggle = new mg_cw_PuffleToggle(_clip, m_lib);
				m_toggle.Show(PuffleWanted, PuffleText());
			}
			else if (_frame != TITLE_MAIN)
			{
				HideToggle();
			}
		}
	}
}
