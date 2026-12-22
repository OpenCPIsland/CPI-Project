using System;
using System.Collections.Generic;
using UnityEngine;

namespace ThinIce
{
	internal sealed class mg_ti_Game
	{
		private const string LIB = "ti";

		private const int FRAME_GAME = 2;

		private const int FRAME_END = 3;

		private const int PAGES_END = 1;

		private const int BUTTON_ROUND = 132;

		private const int BUTTON_EXIT = 167;

		private const int BUTTON_RESET = 175;

		private const int BUTTON_FINISH = 286;

		private const int TEXT_MELTED = 168;

		private const int TEXT_SOLVED = 169;

		private const int TEXT_TALLY = 170;

		private const int TEXT_GOAL = 180;

		private const int TEXT_LEVEL = 181;

		private const int TEXT_END_MELTED = 193;

		private const int TEXT_END_TIME = 194;

		private const int TEXT_END_SCORE = 195;

		private const int TEXT_END_COINS = 196;

		private const int TEXT_END_SOLVED = 197;

		private const int TEXT_END_FIRST = 198;

		private const int TEXT_END_BAGS = 199;

		private const int SPRITE_SINK = 100;

		private const int SPRITE_IGNITE = 108;

		private const int SPRITE_CURTAIN = 211;

		private const string SOUND_BUTTON = "131";

		private const string SOUND_RESET = "101";

		private const int CELL = 24;

		private static readonly string[] ARROWS = new string[4] { "buttonUP", "buttonDOWN", "buttonLEFT", "buttonRIGHT" };

		public mg_ti_Input Input;

		public mg_ti_Audio Audio;

		public Func<string, string> Translate;

		public Action<int> OnGameOver;

		public Action<int> OnRoundOver;

		public Action<mg_ti_Clip> OnTitle;

		public mg_ti_Clip MyGame;

		private mg_ti_Lib m_lib;

		private mg_ti_Clip m_root;

		private mg_ti_Clip m_title;

		private mg_ti_Maze m_maze;

		private readonly mg_ti_Clip[] m_arrows = new mg_ti_Clip[4];

		private readonly bool[] m_held = new bool[4];

		private readonly Dictionary<int, string> m_values = new Dictionary<int, string>();

		private readonly List<mg_ti_Clip> m_buttons = new List<mg_ti_Clip>();

		private mg_ti_Clip m_pressed;

		private mg_ti_Clip m_over;

		private bool m_wasDown;

		private bool m_steering;

		private bool m_restart;

		private bool m_mastered;

		private bool m_ended;

		private int m_score;

		public int Coins
		{
			get
			{
				return m_score / mg_ti_Constants.POINTS_PER_COIN;
			}
		}

		public mg_ti_Maze Maze
		{
			get
			{
				return m_maze;
			}
		}

		public void Start(RectTransform _stage, mg_ti_Lib _lib = null)
		{
			m_lib = _lib ?? mg_ti_Lib.Load(LIB);
			mg_ti_Clip.FrameScript = OnFrameScript;
			mg_ti_Clip.FrameSound = OnFrameSound;
			mg_ti_Clip.TextInit = OnTextInit;
			m_root = mg_ti_Clip.Root(_stage);
			MyGame = new mg_ti_Clip("myGame", m_root, m_lib.Sym(0), 0);
			MyGame.Stop();
			for (int i = 0; i < m_arrows.Length; i++)
			{
				m_arrows[i] = MyGame.Child(ARROWS[i]);
				m_arrows[i].Stop();
			}
			m_title = MyGame.Child("title");
			if (OnTitle != null)
			{
				OnTitle(m_title.Child("localeTitle"));
			}
			if (Audio != null && _lib == null)
			{
				Audio.PlayMusic();
			}
		}

		public mg_ti_Lib Detach()
		{
			mg_ti_Lib lib = m_lib;
			m_lib = null;
			Destroy();
			lib.ReleaseGroup(PAGES_END);
			return lib;
		}

		public void Destroy()
		{
			mg_ti_Clip.FrameScript = null;
			mg_ti_Clip.FrameSound = null;
			mg_ti_Clip.TextInit = null;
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
			return m_maze != null && !m_ended;
		}

		public bool Held(int _direction)
		{
			return m_held[_direction];
		}

		public void Step()
		{
			if (m_ended || m_root == null)
			{
				return;
			}
			UpdatePointer();
			UpdateHeld();
			if (m_maze != null)
			{
				PlayMaze();
			}
			m_root.Tick();
			if (m_restart && m_maze != null)
			{
				m_maze.Restart();
			}
			m_restart = false;
			Input.EndStep();
		}

		private void PlayMaze()
		{
			if (Input.TakeReset())
			{
				PlaySound(SOUND_RESET);
				m_maze.Restart();
			}
			m_maze.Tick();
			m_score = m_maze.Score;
			if (m_maze.Finished)
			{
				ShowEnd();
				return;
			}
			ShowValue(TEXT_MELTED, m_maze.Melted);
			ShowValue(TEXT_SOLVED, m_maze.SolvedStages);
			ShowValue(TEXT_TALLY, m_maze.Tally);
			ShowValue(TEXT_GOAL, m_maze.Goal);
			ShowValue(TEXT_LEVEL, m_maze.Stage);
		}

		private void ShowValue(int _id, int _value)
		{
			string text = _value.ToString();
			string value;
			if (m_values.TryGetValue(_id, out value) && value == text)
			{
				return;
			}
			m_values[_id] = text;
			foreach (mg_ti_Clip child in MyGame.Children)
			{
				if (child.TextDef != null && child.TextDef.Id == _id)
				{
					child.SetText(text);
				}
			}
		}

		private void ShowEnd()
		{
			mg_ti_Maze maze = m_maze;
			m_maze = null;
			maze.Remove();
			m_over = null;
			MyGame.GotoAndStop(FRAME_END);
			ShowValue(TEXT_END_SOLVED, maze.SolvedStages);
			ShowValue(TEXT_END_FIRST, maze.FirstTries);
			ShowValue(TEXT_END_BAGS, maze.TotalBags);
			ShowValue(TEXT_END_MELTED, maze.TotalMelted);
			ShowValue(TEXT_END_TIME, maze.TimePoints);
			ShowValue(TEXT_END_SCORE, m_score);
			ShowValue(TEXT_END_COINS, Coins);
			MyGame.Child("memberExtras").GotoAndStop("hide");
			MyGame.Child("ending").GotoAndStop((maze.SolvedStages < 4) ? "end1" : ((maze.SolvedStages < 18) ? "end2" : "end3"));
			m_mastered = maze.SolvedStages == mg_ti_Levels.LEVELS.Length;
		}

		private void OnFrameScript(mg_ti_Clip _clip)
		{
			int id = _clip.Sym.Id;
			if (id == SPRITE_SINK && _clip.CurrentFrame == 40)
			{
				m_restart = true;
			}
			else if (id == SPRITE_IGNITE && _clip.CurrentFrame == 18)
			{
				if (_clip.Parent != null)
				{
					_clip.Parent.GotoAndStop(1);
				}
			}
			else if (id == SPRITE_CURTAIN && _clip.CurrentFrame == 170 && !m_mastered)
			{
				_clip.GotoAndPlay("notMaster");
			}
		}

		private void OnFrameSound(string _name, int _loops)
		{
			if (Audio != null)
			{
				Audio.Play(_name, 1, 100.0, 0.0);
			}
		}

		public static int Rand(int _n)
		{
			return (_n > 0) ? UnityEngine.Random.Range(0, _n) : 0;
		}

		public string Text(string _id)
		{
			return ((Translate != null) ? Translate(_id) : null) ?? string.Empty;
		}

		private string OnTextInit(mg_ti_Lib _lib, int _id, string _name)
		{
			string value;
			if (!mg_ti_TextTable.TOKENS.TryGetValue(_id, out value))
			{
				return m_values.TryGetValue(_id, out value) ? value : "0";
			}
			if (value[0] == mg_ti_TextTable.UPPER)
			{
				return Text(value.Substring(1)).ToUpper();
			}
			string[] array = value.Split(mg_ti_TextTable.JOIN);
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Text(array[i]);
			}
			return string.Join(" ", array);
		}

		public int PlaySound(string _name)
		{
			return (Audio != null) ? Audio.Play(mg_ti_Constants.SFX_PREFIX + _name, 1, 100.0, 0.0) : 0;
		}

		private void PressSound(mg_ti_Clip _button)
		{
			if (_button.Sym.Id == BUTTON_RESET)
			{
				PlaySound(SOUND_RESET);
			}
			else if (_button.Sym.Id != BUTTON_EXIT)
			{
				PlaySound(SOUND_BUTTON);
			}
		}

		private void UpdateHeld()
		{
			for (int i = 0; i < m_held.Length; i++)
			{
				m_held[i] = Input.Direction(i);
			}
			if (m_steering && Input.PointerDown)
			{
				Steer();
			}
			for (int j = 0; j < m_held.Length; j++)
			{
				if (m_held[j])
				{
					m_arrows[j].GotoAndPlay("down");
					break;
				}
			}
		}

		private void Steer()
		{
			for (int i = 0; i < m_arrows.Length; i++)
			{
				if (m_arrows[i].HitTestPoint(Input.PointerX, Input.PointerY, true))
				{
					m_held[i] = true;
					return;
				}
			}
			if (m_maze == null)
			{
				return;
			}
			int num = Mathf.RoundToInt((float)(Input.PointerX - (double)m_maze.PlayerX) / (float)CELL);
			int num2 = Mathf.RoundToInt((float)(Input.PointerY - (double)m_maze.PlayerY) / (float)CELL);
			if (num == 0 && num2 == 0)
			{
				return;
			}
			if (Mathf.Abs(num) > Mathf.Abs(num2))
			{
				m_held[(num > 0) ? mg_ti_Input.RIGHT : mg_ti_Input.LEFT] = true;
			}
			else
			{
				m_held[(num2 > 0) ? mg_ti_Input.DOWN : mg_ti_Input.UP] = true;
			}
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
			if (Input.Device == mg_ti_Input.DEVICE_PAD)
			{
				UpdateFocus();
				return;
			}
			mg_ti_Clip mg_ti_Clip = null;
			for (int num = m_buttons.Count - 1; num >= 0; num--)
			{
				if (Input.HasPointer && m_buttons[num].HitArea(Input.PointerX, Input.PointerY))
				{
					mg_ti_Clip = m_buttons[num];
					break;
				}
			}
			bool pointerDown = Input.PointerDown;
			if (pointerDown && !m_wasDown)
			{
				m_pressed = mg_ti_Clip;
				m_steering = mg_ti_Clip == null;
				if (mg_ti_Clip != null)
				{
					PressSound(mg_ti_Clip);
				}
			}
			SetOver(mg_ti_Clip);
			if (mg_ti_Clip != null)
			{
				mg_ti_Clip.ButtonState((pointerDown && m_pressed == mg_ti_Clip) ? 2 : 1);
			}
			if (!pointerDown && m_wasDown)
			{
				mg_ti_Clip pressed = m_pressed;
				m_pressed = null;
				m_steering = false;
				if (pressed != null && pressed == mg_ti_Clip && !pressed.Removed)
				{
					Release(pressed);
				}
			}
			m_wasDown = pointerDown;
		}

		private mg_ti_Clip NextFocus(mg_ti_Clip _from, Vector2 _direction)
		{
			Vector2 vector = Center(_from);
			mg_ti_Clip result = null;
			float num = float.MaxValue;
			foreach (mg_ti_Clip button in m_buttons)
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

		private static Vector2 Center(mg_ti_Clip _clip)
		{
			double _x;
			double _y;
			double _x2;
			double _y2;
			if (_clip.WorldBounds(out _x, out _y, out _x2, out _y2))
			{
				return new Vector2((float)(_x + _x2) * 0.5f, (float)(_y + _y2) * 0.5f);
			}
			mg_ti_M worldMatrix = _clip.WorldMatrix;
			return new Vector2((float)worldMatrix.TX, (float)worldMatrix.TY);
		}

		private void SetOver(mg_ti_Clip _button)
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

		private mg_ti_Clip FindButton(int _id)
		{
			foreach (mg_ti_Clip button in m_buttons)
			{
				if (button.Sym.Id == _id)
				{
					return button;
				}
			}
			return null;
		}

		private void UpdateFocus()
		{
			m_wasDown = false;
			m_pressed = null;
			m_steering = false;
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
				PlaySound(SOUND_BUTTON);
				GoBack();
				return;
			}
			if (m_over == null || m_over.Removed || !m_buttons.Contains(m_over))
			{
				m_over = null;
				SetOver(DefaultFocus());
			}
			if (vector != Vector2.zero && m_over != null)
			{
				mg_ti_Clip mg_ti_Clip = NextFocus(m_over, vector);
				if (mg_ti_Clip != null)
				{
					SetOver(mg_ti_Clip);
				}
			}
			if (m_over != null)
			{
				m_over.ButtonState(1);
				if (flag)
				{
					PressSound(m_over);
					Release(m_over);
				}
			}
		}

		private mg_ti_Clip DefaultFocus()
		{
			mg_ti_Clip mg_ti_Clip = null;
			foreach (mg_ti_Clip button in m_buttons)
			{
				if (button.Name == "btn_play")
				{
					return button;
				}
				if (mg_ti_Clip == null && button.Sym.Id != BUTTON_EXIT)
				{
					mg_ti_Clip = button;
				}
			}
			return mg_ti_Clip;
		}

		private bool InstructionsOpen()
		{
			return m_title != null && !m_title.Removed && m_title.CurrentFrame > 1;
		}

		private void GoBack()
		{
			m_title.GotoAndStop(m_title.CurrentFrame - 1);
		}

		private void Release(mg_ti_Clip _button)
		{
			if (_button == null)
			{
				return;
			}
			switch (_button.Sym.Id)
			{
			case BUTTON_EXIT:
				if (InstructionsOpen())
				{
					m_title.GotoAndStop(1);
				}
				else
				{
					End(OnGameOver);
				}
				break;
			case BUTTON_FINISH:
				End(OnRoundOver);
				break;
			case BUTTON_RESET:
				if (m_maze != null)
				{
					m_maze.Restart();
				}
				break;
			case BUTTON_ROUND:
				ReleaseMenu(_button.Name);
				break;
			}
		}

		private void ReleaseMenu(string _name)
		{
			if (_name == "btn_start")
			{
				m_title.GotoAndStop("start");
			}
			else if (_name == "btn_play")
			{
				StartGame();
			}
			else if (_name.StartsWith("btn_next"))
			{
				m_title.GotoAndStop(m_title.CurrentFrame + 1);
			}
			else if (_name.StartsWith("btn_back"))
			{
				GoBack();
			}
		}

		private void StartGame()
		{
			m_over = null;
			m_title = null;
			m_score = 0;
			m_values.Clear();
			MyGame.GotoAndStop(FRAME_GAME);
			m_maze = new mg_ti_Maze(this, MyGame, m_lib);
			Input.TakeReset();
		}

		private void End(Action<int> _callback)
		{
			if (m_ended)
			{
				return;
			}
			m_ended = true;
			if (_callback != null)
			{
				_callback(Coins);
			}
		}
	}
}
