using System;
using System.Collections.Generic;
using UnityEngine;

namespace AquaGrabber
{
	internal sealed partial class mg_ag_Game
	{
		public const string SG = "sg";

		public const string TS = "ts";

		public mg_ag_Input Input;

		public mg_ag_Audio Audio;

		public Func<string, string> Translate;

		public Action<int> OnMusic;

		public Action<int> OnGameOver;

		public Func<int, int, bool> ChallengeDone;

		public Action<int, int> ChallengeCompleted;

		public string Locale = "en";

		private readonly Dictionary<string, mg_ag_Lib> m_libs = new Dictionary<string, mg_ag_Lib>();

		private mg_ag_Clip m_root;

		public mg_ag_Clip MyGame;

		public mg_ag_Clip Mc;

		public mg_ag_Clip Hudbar;

		public mg_ag_Clip Art;

		public mg_ag_Title Title;

		public int Tick;

		private bool m_ended;

		private readonly List<mg_ag_Clip> m_buttons = new List<mg_ag_Clip>();

		private mg_ag_Clip m_pressed;

		private mg_ag_Clip m_over;

		private bool m_wasDown;

		private readonly Dictionary<string, int> m_sfx = new Dictionary<string, int>();

		private readonly List<KeyValuePair<int, Action>> m_timers = new List<KeyValuePair<int, Action>>();

		public int LevelNum = 1;

		public int Coins;

		public int CoinCount;

		public int Lives = 2;

		public string QualityMode = "high";

		public string HudSetting = "blend";

		public bool HelperOver;

		public bool HelperOn;


		public readonly int[] ChallengeMode = new int[3] { 1, 1, 1 };

		public readonly bool[,] LevelS = new bool[3, 7];

		public readonly bool[,] LevelC = new bool[3, 7];

		public bool L2S6;

		public bool CompleteC2;

		public bool CompleteC3;

		public int CompleteC4;

		public int TimeLimit;

		public int PartsFound;

		public bool DisableExit;

		public bool SoundAllowed = true;

		public mg_ag_Lib Lib(string _name)
		{
			mg_ag_Lib value;
			if (!m_libs.TryGetValue(_name, out value))
			{
				value = mg_ag_Lib.Load(_name);
				m_libs[_name] = value;
			}
			return value;
		}

		public mg_ag_Sym Sym(string _lib, string _link)
		{
			mg_ag_Lib mg_ag_Lib = Lib(_lib);
			return (mg_ag_Lib != null) ? mg_ag_Lib.Sym(_link) : null;
		}

		public mg_ag_Sym Sym(string _lib, int _id)
		{
			mg_ag_Lib mg_ag_Lib = Lib(_lib);
			return (mg_ag_Lib != null) ? mg_ag_Lib.Sym(_id) : null;
		}

		public void UnloadLib(string _name)
		{
			mg_ag_Lib value;
			if (m_libs.TryGetValue(_name, out value))
			{
				if (value != null)
				{
					value.Unload();
				}
				m_libs.Remove(_name);
			}
		}

		public void Destroy()
		{
			mg_ag_Clip.FrameScript = null;
			mg_ag_Clip.FrameSound = null;
			mg_ag_Clip.TextInit = null;
			if (m_root != null)
			{
				m_root.Remove();
				m_root = null;
			}
			foreach (mg_ag_Lib value in m_libs.Values)
			{
				if (value != null)
				{
					value.Unload();
				}
			}
			m_libs.Clear();
		}

		private static readonly Dictionary<int, string> TS_TEXTS = new Dictionary<int, string>
		{
			{ 495, "map_challenge_four" },
			{ 484, "map_challenge_three" },
			{ 292, "map_challenge_three" },
			{ 303, "map_challenge_four" },
			{ 335, "map_challenge_five" },
			{ 256, "map_challenge_two" },
			{ 237, "map_challenge_one" },
			{ 394, "map_challenge_one" },
			{ 410, "map_challenge_two" },
			{ 524, "map_challenge_five" },
			{ 154, "map_levelName_one" },
			{ 158, "map_levelName_one" },
			{ 167, "map_levelName_two" },
			{ 172, "map_levelName_two" },
			{ 729, "interface_startgame_content" },
			{ 381, "interface_instructions_content" },
			{ 555, "interface_startgame_content" },
			{ 576, "interface_startgame_content" }
		};

		private static readonly Dictionary<string, string> NAMED_TEXTS = new Dictionary<string, string>
		{
			{ "move_txt", "instructions_move" },
			{ "claw_txt", "instructions_claw" },
			{ "net_txt", "instructions_net" },
			{ "air_txt", "instructions_air" },
			{ "move_content", "instructions_move_content" },
			{ "claw_content", "instructions_claw_content" },
			{ "net_content", "instructions_net_content" },
			{ "air_content", "instructions_air_content" },
			{ "stageclear_txt", "gameover_stageclear" },
			{ "coinsearned_txt", "gameover_coinsearned" },
			{ "gameover_txt", "gameover_txt" },
			{ "quit_txt", "gameover_quit" },
			{ "playagain_txt", "gameover_playagain" },
			{ "challenge_txt", "bubble_arrow" }
		};

		private string OnTextInit(mg_ag_Lib _lib, int _id, string _name)
		{
			string value;
			if (_lib.Name == TS && TS_TEXTS.TryGetValue(_id, out value))
			{
				return Text(value);
			}
			if (!string.IsNullOrEmpty(_name) && NAMED_TEXTS.TryGetValue(_name, out value))
			{
				return Text(value);
			}
			mg_ag_TextDef value2;
			if (_lib.Texts.TryGetValue(_id, out value2) && value2.Var == "displaytxt" && _lib.Name == SG)
			{
				return Text("bubble_arrow");
			}
			return null;
		}

		public void Start(RectTransform _stage)
		{
			mg_ag_Clip.FrameScript = OnFrameScript;
			mg_ag_Clip.FrameSound = OnFrameSound;
			mg_ag_Clip.TextInit = OnTextInit;
			m_root = mg_ag_Clip.Root(_stage);
			MyGame = new mg_ag_Clip("myGame", m_root, Sym(SG, 0), 0);
			MyGame.GotoAndStop("start");
		}

		public bool InGame()
		{
			return MyGame != null && MyGame.CurrentFrame == 4 && Mc != null && !Mc.Removed && SubAlive;
		}

		public void Step()
		{
			if (m_ended || m_root == null)
			{
				return;
			}
			Tick++;
			RunTimers();
			UpdatePointer();
			m_root.Tick();
		}

		private void RunTimers()
		{
			for (int num = m_timers.Count - 1; num >= 0; num--)
			{
				if (m_timers[num].Key <= Tick)
				{
					Action value = m_timers[num].Value;
					m_timers.RemoveAt(num);
					value();
				}
			}
		}

		public void After(int _ticks, Action _action)
		{
			m_timers.Add(new KeyValuePair<int, Action>(Tick + Mathf.Max(1, _ticks), _action));
		}

		public static int Rand(int _n)
		{
			if (_n <= 0)
			{
				return 0;
			}
			return UnityEngine.Random.Range(0, _n);
		}

		public static double Round(double _v)
		{
			return Math.Floor(_v + 0.5);
		}

		public static int Int(double _v)
		{
			if (double.IsNaN(_v) || double.IsInfinity(_v))
			{
				return 0;
			}
			return (int)_v;
		}

		public string Text(string _id)
		{
			string text = (Translate != null) ? Translate(_id) : null;
			return text ?? string.Empty;
		}

		public static mg_ag_Clip FindDeep(mg_ag_Clip _clip, string _name)
		{
			if (_clip == null)
			{
				return null;
			}
			Queue<mg_ag_Clip> queue = new Queue<mg_ag_Clip>();
			queue.Enqueue(_clip);
			while (queue.Count > 0)
			{
				mg_ag_Clip mg_ag_Clip = queue.Dequeue();
				foreach (mg_ag_Clip child in mg_ag_Clip.Children)
				{
					if (child.Name == _name && !child.Removed)
					{
						return child;
					}
					queue.Enqueue(child);
				}
			}
			return null;
		}

		public static void SetDeepText(mg_ag_Clip _clip, string _name, string _text)
		{
			if (_clip == null)
			{
				return;
			}
			foreach (mg_ag_Clip item in AllNamed(_clip, _name))
			{
				item.SetText(_text);
			}
		}

		public static void SetVarText(mg_ag_Clip _clip, string _var, string _text)
		{
			if (_clip == null)
			{
				return;
			}
			Queue<mg_ag_Clip> queue = new Queue<mg_ag_Clip>();
			queue.Enqueue(_clip);
			while (queue.Count > 0)
			{
				mg_ag_Clip mg_ag_Clip = queue.Dequeue();
				if (mg_ag_Clip.Text != null && mg_ag_Clip.TextDef != null && mg_ag_Clip.TextDef.Var == _var)
				{
					mg_ag_Clip.SetText(_text);
				}
				foreach (mg_ag_Clip child in mg_ag_Clip.Children)
				{
					queue.Enqueue(child);
				}
			}
		}

		public static List<mg_ag_Clip> AllNamed(mg_ag_Clip _clip, string _name)
		{
			List<mg_ag_Clip> list = new List<mg_ag_Clip>();
			Queue<mg_ag_Clip> queue = new Queue<mg_ag_Clip>();
			queue.Enqueue(_clip);
			while (queue.Count > 0)
			{
				mg_ag_Clip mg_ag_Clip = queue.Dequeue();
				foreach (mg_ag_Clip child in mg_ag_Clip.Children)
				{
					if (child.Name == _name && !child.Removed)
					{
						list.Add(child);
					}
					queue.Enqueue(child);
				}
			}
			return list;
		}

		private void UpdatePointer()
		{
			if (Input == null)
			{
				return;
			}
			m_buttons.Clear();
			m_root.CollectButtons(m_buttons);
			mg_ag_Clip mg_ag_Clip = null;
			if (Input.HasPointer)
			{
				for (int num = m_buttons.Count - 1; num >= 0; num--)
				{
					if (m_buttons[num].HitArea(Input.MouseX, Input.MouseY))
					{
						mg_ag_Clip = m_buttons[num];
						break;
					}
				}
			}
			bool pointerDown = Input.PointerDown;
			if (pointerDown && !m_wasDown)
			{
				m_pressed = mg_ag_Clip;
			}
			if (m_over != mg_ag_Clip)
			{
				if (m_over != null && !m_over.Removed)
				{
					m_over.ButtonState(0);
				}
				m_over = mg_ag_Clip;
			}
			if (mg_ag_Clip != null)
			{
				mg_ag_Clip.ButtonState((pointerDown && m_pressed == mg_ag_Clip) ? 2 : 1);
			}
			if (!pointerDown && m_wasDown)
			{
				mg_ag_Clip pressed = m_pressed;
				m_pressed = null;
				if (pressed != null && pressed == mg_ag_Clip && !pressed.Removed)
				{
					if (pressed.Sym.ReleaseSound != null)
					{
						PlaySound(pressed.Sym.ReleaseSound, 1, 100.0);
					}
					Release(pressed);
				}
			}
			m_wasDown = pointerDown;
		}

		public int PlaySound(string _key, int _loops, double _volume)
		{
			if (Audio == null)
			{
				return 0;
			}
			return Audio.Play(_key, _loops, _volume, 0.0);
		}

		private void OnFrameSound(string _key, int _loops)
		{
			PlaySound(_key, (_loops <= 0) ? 1 : _loops, 100.0);
		}

		public void AddSFX(string _name, int _loops, int _volume, int _delayMs = -1)
		{
			if (_delayMs >= 0)
			{
				After(Mathf.Max(1, Mathf.RoundToInt((float)_delayMs / 1000f * 24f)), delegate
				{
					AddSFX(_name, _loops, _volume);
				});
				return;
			}
			string text = SfxKey(_name);
			if (text != null)
			{
				int value;
				if (m_sfx.TryGetValue(_name, out value))
				{
					Audio.Stop(value);
				}
				m_sfx[_name] = PlaySound(text, _loops, _volume);
			}
		}

		public void StopSFX(string _name)
		{
			int value;
			if (m_sfx.TryGetValue(_name, out value))
			{
				Audio.Stop(value);
				m_sfx.Remove(_name);
			}
		}

		public bool SFXPlaying(string _name)
		{
			int value;
			return m_sfx.TryGetValue(_name, out value) && Audio.IsPlaying(value);
		}

		private static string SfxKey(string _name)
		{
			switch (_name)
			{
			case "sndTrapDoor":
				return "SFX_MG_AquaGrabber_subgame_1";
			case "sndThrusterOne":
				return "SFX_MG_AquaGrabber_subgame_2";
			case "sndReplenishAir":
				return "SFX_MG_AquaGrabber_subgame_3";
			case "sndCowbell":
				return "SFX_MG_AquaGrabber_subgame_4";
			case "sndThrusterTwo":
				return "SFX_MG_AquaGrabber_subgame_6";
			case "sndEjectPodAfter":
				return "SFX_MG_AquaGrabber_subgame_7";
			case "sndEjectPodAction":
				return "SFX_MG_AquaGrabber_subgame_8";
			case "sndCrashSoft":
				return "SFX_MG_AquaGrabber_subgame_9";
			case "sndCrashLoud":
				return "SFX_MG_AquaGrabber_subgame_10";
			case "sndArmRetract":
				return "SFX_MG_AquaGrabber_subgame_11";
			case "sndArmExtend":
				return "SFX_MG_AquaGrabber_subgame_12";
			case "SNDbump":
				return "SFX_MG_AquaGrabber_puffy_1_1";
			default:
				return null;
			}
		}

		public void StopAllSounds()
		{
			if (Audio != null)
			{
				Audio.StopAll();
			}
			m_sfx.Clear();
		}

		public void StartMusic(int _id)
		{
			if (OnMusic != null)
			{
				OnMusic(_id);
			}
		}

		public void CompleteChallenge(int _level, int _challenge)
		{
			if (ChallengeCompleted != null)
			{
				ChallengeCompleted(_level, _challenge);
			}
		}

		public bool IsChallengeDone(int _level, int _challenge)
		{
			return ChallengeDone != null && ChallengeDone(_level, _challenge);
		}

		public void GetCoins()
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

		private void OnFrameScript(mg_ag_Clip _clip)
		{
			mg_ag_Sym sym = _clip.Sym;
			if (sym == null)
			{
				return;
			}
			string name = sym.Lib.Name;
			int currentFrame = _clip.CurrentFrame;
			switch (name)
			{
			case SG:
				SubgameScript(_clip, sym.Id, currentFrame);
				break;
			case TS:
				if (Title != null)
				{
					Title.Script(_clip, sym.Id, currentFrame);
				}
				break;
			case "l1":
			case "l2":
				LevelScript(_clip, sym.Id, currentFrame);
				break;
			case PF:
				PuffleScript(_clip, sym.Id, currentFrame);
				break;
			default:
				if (name.StartsWith("m1_") || name.StartsWith("m2_"))
				{
					MiscScript(_clip, name, sym.Id, currentFrame);
				}
				break;
			}
		}

		private void SubgameScript(mg_ag_Clip _clip, int _id, int _frame)
		{
			switch (_id)
			{
			case 0:
				RootFrame(_frame);
				break;
			case 1021:
				if (_frame == 2 || _frame == 3)
				{
					PreloaderLoad(_clip, _frame - 1);
				}
				break;
			case 1301:
				if (_frame == 1)
				{
					mg_ag_Clip mg_ag_Clip = _clip.Child("penguin");
					if (mg_ag_Clip != null)
					{
						mg_ag_Clip.GotoAndStop((Coins > 100) ? 3 : ((Coins > 0) ? 2 : 1));
					}
				}
				else if (_frame == 130)
				{
					SetVarText(_clip, "coinsfound", Coins.ToString());
					SetVarText(_clip, "totalcoins", Coins.ToString());
				}
				break;
			case 1221:
				_clip.Stop();
				break;
			case 930:
				if (_frame == 1)
				{
					string text = (_clip.Data as string) ?? string.Empty;
					SetDeepText(_clip, "displaytxt", text);
				}
				else if (_frame == 76)
				{
					_clip.Remove();
				}
				break;
			case 929:
				if (_frame == 1)
				{
					ResizePopup(_clip);
				}
				break;
			case 919:
				if (_frame == 11 && _clip.Parent != null)
				{
					_clip.Parent.Remove();
				}
				break;
			case 22:
			case 23:
			case 24:
			case 25:
			case 26:
			case 27:
			case 28:
			case 29:
				if (_frame == 13)
				{
					EmitterBubbleEnd(_clip);
				}
				break;
			case 61:
				if (_frame == 2)
				{
					mg_ag_Emitter emitter = Emitter(_clip);
					emitter.BubbleEffect = true;
					emitter.BubblesRemain = 7;
				}
				break;
			case 71:
				JawGears(_clip, _frame, false);
				break;
			case 72:
				JawGears(_clip, _frame, true);
				break;
			case 512:
				SmallItemFrame(_clip, _frame);
				break;
			case 511:
				SmallItemArtFrame(_clip, _frame);
				break;
			case 510:
				if (_frame == 14 && _clip.Parent != null && _clip.Parent.Parent != null)
				{
					_clip.Parent.Parent.GotoAndStop("done");
				}
				break;
			case 60:
				CabinEvacuateSetup(_clip);
				break;
			case 481:
				if (_frame == 126)
				{
					PlayerReset();
				}
				break;
			case 366:
				_clip.Visible = false;
				break;
			case 964:
			case 970:
				HudTextSetup(_clip);
				break;
			case 965:
				if (_frame == 3)
				{
					HudWaitSetup(_clip);
				}
				break;
			case 971:
				if (_frame == 1)
				{
					if (Hudbar != null)
					{
						Hudbar.Data = true;
					}
				}
				else if (_frame == 5 && _clip.Parent != null)
				{
					_clip.Parent.GotoAndStop("show");
				}
				break;
			case 972:
				if (_frame == 2 && _clip.Data is bool && (bool)_clip.Data)
				{
					_clip.Data = false;
					mg_ag_Clip mg_ag_Clip2 = _clip.Child("art");
					if (mg_ag_Clip2 != null)
					{
						mg_ag_Clip2.GotoAndStop(3);
					}
				}
				break;
			case 977:
				SetVarText(_clip, "displaytxt", Text("bubble_arrow"));
				SetDeepText(_clip, "challenge_txt", Text("bubble_arrow"));
				break;
			case 980:
				SetDeepText(_clip, "stageclear_txt", Text("gameover_stageclear"));
				break;
			case 1280:
				SetDeepText(_clip, "coinsearned_txt", Text("gameover_coinsearned"));
				break;
			case 1287:
				SetDeepText(_clip, "gameover_txt", Text("gameover_txt"));
				break;
			case 1294:
				SetDeepText(_clip, "quit_txt", Text("gameover_quit"));
				break;
			case 1297:
				SetDeepText(_clip, "playagain_txt", Text("gameover_playagain"));
				break;
			case 983:
				if (_frame == 89)
				{
					AllPartsFoundEnd(_clip);
				}
				break;
			case 946:
				if (_frame == 1)
				{
					_clip.GotoAndStop(QualityMode);
				}
				break;
			case 19:
				if (_frame == 1)
				{
					TinyBubbleSetup(_clip);
				}
				break;
			case 920:
				BubbleFrame(_clip, _frame);
				break;
			}
		}

		private void ResizePopup(mg_ag_Clip _clip)
		{
			mg_ag_Clip mg_ag_Clip = _clip.Child("displaytxt");
			mg_ag_Clip mg_ag_Clip2 = _clip.Child("base");
			mg_ag_Clip mg_ag_Clip3 = _clip.Child("baseEnd");
			if (mg_ag_Clip != null && mg_ag_Clip.Text != null && mg_ag_Clip2 != null)
			{
				mg_ag_Clip.Text.ForceMeshUpdate();
				double num = mg_ag_Clip.Text.preferredWidth;
				double width = mg_ag_Clip2.Width;
				if (width < num)
				{
					double num2 = num - width;
					mg_ag_Clip2.XScale = mg_ag_Clip2.XScale * (width + num2) / Math.Max(1.0, width);
					if (mg_ag_Clip3 != null)
					{
						mg_ag_Clip3.X += num2;
					}
				}
			}
		}

		private void Release(mg_ag_Clip _button)
		{
			if (_button.OnRelease != null)
			{
				_button.OnRelease(_button);
				return;
			}
			string name = _button.Sym.Lib.Name;
			int id = _button.Sym.Id;
			if (name == SG)
			{
				switch (id)
				{
				case 934:
					if (Title != null && Title.InstructionsOpen)
					{
						Title.InstructionsOff();
					}
					else
					{
						ExitButton(_button);
					}
					break;
				case 944:
					QualityMode = "low";
					if (_button.Parent != null)
					{
						_button.Parent.GotoAndStop("low");
					}
					break;
				case 945:
					QualityMode = "high";
					if (_button.Parent != null)
					{
						_button.Parent.GotoAndStop("high");
					}
					break;
				case 1020:
					if (MyGame != null && MyGame.Child("preloader_mc") != null)
					{
						MyGame.Child("preloader_mc").GotoAndStop("loadlevel" + LevelNum);
					}
					break;
				case 1295:
					GetCoins();
					break;
				case 1298:
					Lives = 2;
					MyGame.GotoAndStop("levelSelect");
					break;
				}
			}
			else if (name == TS && Title != null)
			{
				Title.Release(_button);
			}
		}

		private void ExitButton(mg_ag_Clip _button)
		{
			if (DisableExit)
			{
				return;
			}
			if (MyGame.CurrentFrame == 4)
			{
				DeleteGameplay();
				HudSetting = "show";
				MyGame.GotoAndStop("levelSelect");
			}
			else
			{
				GetCoins();
				MyGame.GotoAndStop("gameover");
			}
			mg_ag_Clip mg_ag_Clip = _button;
			for (int i = 0; i < 3; i++)
			{
				if (mg_ag_Clip != null)
				{
					mg_ag_Clip = mg_ag_Clip.Parent;
				}
			}
			if (mg_ag_Clip != null && !mg_ag_Clip.Removed)
			{
				mg_ag_Clip.GotoAndStop("hide");
			}
		}

		private void RootFrame(int _frame)
		{
			switch (_frame)
			{
			case 2:
				LevelNum = 1;
				Coins = 0;
				Lives = 2;
				CoinCount = Coins;
				QualityMode = "high";
				AttachHudbar();
				LoadTitle();
				HelperOver = false;
				HelperOn = false;
				break;
			case 3:
				StartMusic(0);
				AttachHudbar();
				LoadTitle();
				if (Mc != null)
				{
					Mc.Remove();
					Mc = null;
				}
				break;
			case 4:
				GameSetup();
				HudShow();
				break;
			case 5:
				m_gameplayActive = false;
				CoinCount = Coins;
				if (Hudbar != null)
				{
					Hudbar.GotoAndStop("exitOnly");
				}
				break;
			}
		}

		private void AttachHudbar()
		{
			Hudbar = MyGame.Attach(Sym(SG, "hudbar"), "hudbar", 200);
			if (Hudbar != null)
			{
				Hudbar.SetPosition(0.0, mg_ag_Constants.HUD_Y);
				Hudbar.Data = true;
			}
			HudSetting = "blend";
		}

		private void LoadTitle()
		{
			Art = MyGame.CreateEmpty("art", 101);
			Title = new mg_ag_Title(this, Art);
			Art.Load(Sym(TS, 0));
		}

		private void HudTextSetup(mg_ag_Clip _clip)
		{
			_clip.OnEnterFrame = delegate(mg_ag_Clip c)
			{
				SetDeepText(c, "livesRemaining", Lives.ToString());
				SetDeepText(c, "currentCoins", CoinCount.ToString());
			};
			SetDeepText(_clip, "livesRemaining", Lives.ToString());
			SetDeepText(_clip, "currentCoins", CoinCount.ToString());
		}

		private void HudWaitSetup(mg_ag_Clip _clip)
		{
			_clip.Data = 120;
		}

		public void HudShow()
		{
			if (Hudbar == null || Hudbar.Removed)
			{
				return;
			}
			Hudbar.GotoAndStop("show");
			mg_ag_Clip mg_ag_Clip = Hudbar.Child("art");
			if (mg_ag_Clip != null && mg_ag_Clip.Sym != null && mg_ag_Clip.Sym.Id == 965)
			{
				if (mg_ag_Clip.CurrentFrame == 3 && mg_ag_Clip.OnEnterFrame == null)
				{
					HudWaitSetup(mg_ag_Clip);
				}
				mg_ag_Clip.Data = 120;
			}
		}
	}
}
