using System.Collections.Generic;

namespace AquaGrabber
{
	internal sealed class mg_ag_Title
	{
		private readonly mg_ag_Game m_game;

		private readonly mg_ag_Clip m_root;

		private int m_levelNum = 1;

		private int m_taskN = 1;

		private int m_level = 1;

		private bool m_busyLoading;

		private int m_timeNL;

		private int m_timeNR = 6;

		private const int MAX_TIME = 12;

		private const int PUFFLE_NERVOUS_TICKS = 264;

		private readonly int[] m_lastL = new int[4];

		private readonly int[] m_lastR = new int[4];

		private int m_krakenWait = 300;

		private int m_fishWait = 120;

		private bool m_fishOn = true;

		private string m_krakenOnRadar = "gone";

		private bool m_started;

		private bool m_puffleNervous;

		public mg_ag_Title(mg_ag_Game _game, mg_ag_Clip _root)
		{
			m_game = _game;
			m_root = _root;
		}

		private mg_ag_Clip Art
		{
			get
			{
				return m_root.Child("art");
			}
		}

		private mg_ag_Clip Console
		{
			get
			{
				mg_ag_Clip art = Art;
				return (art != null) ? art.Find("consoleGeneral.console") : null;
			}
		}

		private mg_ag_Clip C(string _path)
		{
			mg_ag_Clip console = Console;
			return (console != null) ? console.Find(_path) : null;
		}

		private static void Show(mg_ag_Clip _clip, bool _visible)
		{
			if (_clip != null)
			{
				_clip.Visible = _visible;
			}
		}

		private static void Goto(mg_ag_Clip _clip, string _label)
		{
			if (_clip != null)
			{
				_clip.GotoAndStop(_label);
			}
		}

		private static void Goto(mg_ag_Clip _clip, int _frame)
		{
			if (_clip != null)
			{
				_clip.GotoAndStop(_frame);
			}
		}

		public void Script(mg_ag_Clip _clip, int _id, int _frame)
		{
			switch (_id)
			{
			case 0:
				if (_clip == m_root && _frame == 1)
				{
					Init();
				}
				break;
			case 722:
				if (_frame == 1 && m_game.L2S6)
				{
					mg_ag_Clip mg_ag_Clip = _clip.Find("pic3.item");
					Goto(mg_ag_Clip, "mullet");
				}
				break;
			case 578:
				if (_frame == 1)
				{
					BindConsoleButtons(_clip);
				}
				break;
			case 577:
				BindPlayButtons(_clip);
				break;
			case 383:
				BindInstructionsButton(_clip);
				break;
			case 130:
			case 131:
				KrakenRadar(_id, _frame);
				break;
			case 631:
				if (_frame == 33 && !m_puffleNervous)
				{
					_clip.GotoAndPlay("swim");
				}
				else if (_frame == 57 && _clip.Parent != null)
				{
					_clip.Parent.GotoAndStop("show");
				}
				break;
			case 357:
				RadarFrame(_clip, _frame);
				break;
			case 354:
				if (_frame == 12 && _clip.Parent != null)
				{
					_clip.Parent.GotoAndStop("hide");
				}
				break;
			case 596:
				if (_frame == 2)
				{
					LoadingScreen(_clip);
				}
				break;
			case 592:
				if (_frame == 1)
				{
					Goto(_clip.Find("console.headlights"), "level2");
					Goto(_clip.Find("console.playbtn"), "level1");
				}
				break;
			case 583:
				if (_frame == 1)
				{
					LoadingDots(_clip);
				}
				break;
			case 5:
				if (_frame == 1 && _clip.Data == null)
				{
					_clip.Data = new mg_ag_Dot();
				}
				break;
			}
		}

		private void Init()
		{
			m_game.StartMusic(0);
			mg_ag_Clip art = Art;
			if (art != null)
			{
				mg_ag_Clip mg_ag_Clip = art.Child("title");
				if (mg_ag_Clip != null)
				{
					mg_ag_Clip.Attach(m_game.Prefabs.Title(m_game.Locale), "content", 0);
				}
			}
			m_puffleNervous = false;
			PuffleChanged();
			m_levelNum = m_game.LevelNum;
			m_taskN = 1;
			m_level = 1;
			m_busyLoading = false;
			if (m_levelNum == 2)
			{
				ChooseSodaSeas();
			}
			else
			{
				ChooseClamWaters();
			}
			m_timeNL = 0;
			m_timeNR = 6;
			m_krakenWait = 300;
			m_fishWait = 120;
			m_fishOn = true;
			m_krakenOnRadar = "gone";
			m_root.OnEnterFrame = Tick;
			m_started = true;
			mg_ag_Clip mg_ag_Clip2 = m_root.Child("level1btn");
			if (mg_ag_Clip2 != null)
			{
				mg_ag_Clip2.OnRelease = delegate
				{
					if (!m_busyLoading)
					{
						ChooseClamWaters();
					}
				};
			}
			mg_ag_Clip mg_ag_Clip3 = m_root.Child("level2btn");
			if (mg_ag_Clip3 != null)
			{
				mg_ag_Clip3.OnRelease = delegate
				{
					if (!m_busyLoading)
					{
						ChooseSodaSeas();
					}
				};
			}
		}

		public void Release(mg_ag_Clip _button)
		{
			if (_button.Id == 727)
			{
				InstructionsOff();
			}
		}

		private bool Unlocked(int _task)
		{
			if (_task <= 0 || _task > 5)
			{
				return false;
			}
			return m_game.IsChallengeDone(m_level, _task);
		}

		private void SetTask()
		{
			Show(C("selectedlight"), true);
			Show(C("selectedlight_locked"), false);
			Show(C("smallscreens.task"), true);
			Show(C("smallscreens.task_locked"), false);
			m_taskN = 1;
			int i;
			for (i = 1; Unlocked(i); i++)
			{
				m_taskN = i + 1;
				Goto(C("lights.light" + i), "open");
			}
			for (i = m_taskN + 1; i < 6; i++)
			{
				Goto(C("lights.light" + i), "locked");
			}
			if (Unlocked(5))
			{
				m_taskN = 1;
			}
			m_game.ChallengeMode[m_levelNum] = m_taskN;
			Goto(C("smallscreens.task"), "task" + m_taskN);
			Goto(C("smallscreens.task_locked"), "task" + m_taskN);
			Goto(C("selectedlight"), m_taskN);
			Goto(C("lights.light" + m_taskN), "open");
		}

		private bool AllBelowUnlocked()
		{
			for (int i = 1; i < m_taskN; i++)
			{
				if (!Unlocked(i))
				{
					return false;
				}
			}
			return true;
		}

		private void ShowTaskState(bool _unlocked)
		{
			if (_unlocked)
			{
				Goto(C("smallscreens.task"), "task" + m_taskN);
				Show(C("selectedlight"), true);
				Show(C("selectedlight_locked"), false);
				Show(C("smallscreens.task"), true);
				Show(C("smallscreens.task_locked"), false);
				Goto(C("selectedlight"), m_taskN);
			}
			else
			{
				Goto(C("smallscreens.task_locked"), "task" + m_taskN);
				Show(C("selectedlight"), false);
				Show(C("selectedlight_locked"), true);
				Show(C("smallscreens.task"), false);
				Show(C("smallscreens.task_locked"), true);
				Goto(C("selectedlight_locked"), m_taskN);
			}
		}

		private void TaskUp()
		{
			if (m_taskN < 5)
			{
				m_taskN++;
				bool flag = AllBelowUnlocked();
				if (flag)
				{
					m_game.ChallengeMode[m_levelNum]++;
				}
				ShowTaskState(flag);
				UpdateGraphics();
			}
		}

		private void TaskDown()
		{
			if (m_taskN > 1)
			{
				m_taskN--;
				bool flag = AllBelowUnlocked();
				if (flag)
				{
					m_game.ChallengeMode[m_levelNum]--;
				}
				ShowTaskState(flag);
				UpdateGraphics();
			}
		}

		private void MoveButtons(double _dy)
		{
			List<mg_ag_Clip> list = new List<mg_ag_Clip>();
			list.Add(m_root.Child("level1btn"));
			list.Add(m_root.Child("level2btn"));
			list.Add(C("playbtn"));
			list.Add(C("smallscreens.instructionsbtn"));
			list.Add(C("taskupbtn"));
			list.Add(C("taskdownbtn"));
			foreach (mg_ag_Clip item in list)
			{
				if (item != null)
				{
					item.Y += _dy;
				}
			}
		}

		public bool InstructionsOpen;

		public bool ToggleVisible
		{
			get
			{
				return m_started && !m_busyLoading && !InstructionsOpen && !m_root.Removed;
			}
		}

		public void PuffleChanged()
		{
			Goto(m_root.Child("puffle"), m_game.HasPuffle ? "show" : "hide");
		}

		private void InstructionsOn()
		{
			InstructionsOpen = true;
			Goto(m_root.Child("instructions"), "show");
			MoveButtons(1000.0);
		}

		public void InstructionsOff()
		{
			InstructionsOpen = false;
			Goto(m_root.Child("instructions"), "hide");
			MoveButtons(-1000.0);
		}

		private void ChooseClamWaters()
		{
			m_level = 1;
			mg_ag_Clip art = Art;
			if (art != null)
			{
				Goto(art.Child("level1"), "highlite");
				Goto(art.Child("level2"), "normal");
			}
			Goto(C("headlights"), "level1");
			m_levelNum = 1;
			m_game.LevelNum = 1;
			SetTask();
			UpdateGraphics();
		}

		private void ChooseSodaSeas()
		{
			m_level = 2;
			mg_ag_Clip art = Art;
			if (art != null)
			{
				Goto(art.Child("level1"), "normal");
				Goto(art.Child("level2"), "highlite");
			}
			Goto(C("headlights"), "level2");
			m_levelNum = 2;
			m_game.LevelNum = 2;
			SetTask();
			UpdateGraphics();
		}

		private void UpdateGraphics()
		{
			mg_ag_Clip art = Art;
			if (art != null)
			{
				Goto(art.Child("particles"), m_levelNum);
			}
			Goto(C("playbtn"), 1);
			Goto(C("smallscreens.map"), m_levelNum);
			mg_ag_Clip mg_ag_Clip = C("smallscreens.task");
			if (mg_ag_Clip != null)
			{
				Goto(mg_ag_Clip.Child("art"), m_levelNum);
			}
			mg_ag_Clip mg_ag_Clip2 = C("smallscreens.task_locked");
			if (mg_ag_Clip2 != null)
			{
				Goto(mg_ag_Clip2.Child("art"), m_levelNum);
			}
		}

		private void Tick(mg_ag_Clip _clip)
		{
			if (!m_started)
			{
				return;
			}
			mg_ag_Clip art = Art;
			if (m_timeNL < MAX_TIME)
			{
				m_timeNL++;
			}
			else
			{
				m_timeNL = 0;
				int num = mg_ag_Game.Rand(6) + 1;
				if (Push(m_lastL, num) && art != null)
				{
					mg_ag_Clip mg_ag_Clip = art.Child("bubble" + num);
					if (mg_ag_Clip != null)
					{
						mg_ag_Clip.GotoAndPlay("float");
					}
				}
			}
			if (m_timeNR < MAX_TIME)
			{
				m_timeNR++;
			}
			else
			{
				m_timeNR = 0;
				int num2 = mg_ag_Game.Rand(6) + 6;
				if (Push(m_lastR, num2) && art != null)
				{
					mg_ag_Clip mg_ag_Clip2 = art.Child("bubble" + num2);
					if (mg_ag_Clip2 != null)
					{
						mg_ag_Clip2.GotoAndPlay("float");
					}
				}
			}
			if (m_krakenWait > 0)
			{
				m_krakenWait--;
			}
			if (m_krakenWait == 1 && art != null)
			{
				Goto(art.Child("kraken"), mg_ag_Game.Rand(2) + 2);
				if (m_game.HasPuffle)
				{
					m_puffleNervous = true;
					m_game.After(PUFFLE_NERVOUS_TICKS, delegate
					{
						if (m_game.HasPuffle && !m_root.Removed)
						{
							Goto(m_root.Child("puffle"), "animate");
						}
					});
				}
			}
			if (!m_fishOn || art == null)
			{
				return;
			}
			if (m_fishWait > 0)
			{
				m_fishWait--;
				return;
			}
			m_fishWait = 480;
			mg_ag_Clip mg_ag_Clip3 = art.Child("fishes");
			if (mg_ag_Clip3 != null)
			{
				mg_ag_Clip3.GotoAndStop("hide");
				mg_ag_Clip3.GotoAndStop("show");
				for (int i = 0; i < 3; i++)
				{
					Show(mg_ag_Clip3.Child("fish" + (mg_ag_Game.Rand(6) + 1)), false);
				}
			}
		}

		private static bool Push(int[] _last, int _value)
		{
			for (int i = 0; i < _last.Length; i++)
			{
				if (_last[i] == _value)
				{
					return false;
				}
			}
			for (int num = _last.Length - 1; num > 0; num--)
			{
				_last[num] = _last[num - 1];
			}
			_last[0] = _value;
			return true;
		}

		private void BindConsoleButtons(mg_ag_Clip _console)
		{
			mg_ag_Clip mg_ag_Clip = _console.Child("taskdownbtn");
			if (mg_ag_Clip != null)
			{
				mg_ag_Clip.OnRelease = delegate
				{
					if (!m_busyLoading)
					{
						TaskDown();
					}
				};
			}
			mg_ag_Clip mg_ag_Clip2 = _console.Child("taskupbtn");
			if (mg_ag_Clip2 != null)
			{
				mg_ag_Clip2.OnRelease = delegate
				{
					if (!m_busyLoading)
					{
						TaskUp();
					}
				};
			}
		}

		private void BindPlayButtons(mg_ag_Clip _playbtn)
		{
			foreach (string item in new string[2] { "startButton", "memberStartButton" })
			{
				mg_ag_Clip mg_ag_Clip = _playbtn.Child(item);
				if (mg_ag_Clip != null)
				{
					mg_ag_Clip.OnRelease = delegate
					{
						StartLevel();
					};
				}
			}
		}

		private void StartLevel()
		{
			if (m_busyLoading)
			{
				return;
			}
			m_busyLoading = true;
			m_puffleNervous = false;
			if (m_game.HasPuffle)
			{
				Goto(m_root.Child("puffle"), "animate");
			}
			m_game.LoadLevel(m_levelNum);
			mg_ag_Clip art = Art;
			if (art != null)
			{
				art.GotoAndStop("loading");
			}
		}

		private void BindInstructionsButton(mg_ag_Clip _clip)
		{
			mg_ag_Clip mg_ag_Clip = _clip.Child("instructionsbtn");
			if (mg_ag_Clip != null)
			{
				mg_ag_Clip.OnRelease = delegate
				{
					if (!m_busyLoading)
					{
						InstructionsOn();
					}
				};
			}
		}

		private void KrakenRadar(int _id, int _frame)
		{
			bool flag = _id == 130;
			switch (_frame)
			{
			case 1:
				m_krakenOnRadar = flag ? "farLeft" : "farRight";
				m_fishOn = false;
				break;
			case 51:
				m_krakenOnRadar = flag ? "left" : "right";
				break;
			case 219:
				m_krakenOnRadar = "middle";
				break;
			case 269:
				m_krakenOnRadar = flag ? "right" : "left";
				break;
			case 285:
				m_fishOn = true;
				break;
			case 328:
				m_krakenOnRadar = "gone";
				break;
			}
		}

		private void RadarFrame(mg_ag_Clip _clip, int _frame)
		{
			string text = null;
			string text2 = null;
			switch (_frame)
			{
			case 1:
			case 46:
				text = "middle";
				text2 = "bleepM";
				break;
			case 7:
			case 52:
				text = "right";
				text2 = "bleepR";
				break;
			case 12:
			case 56:
				text = "farRight";
				text2 = "bleepRfar";
				break;
			case 36:
			case 80:
				text = "farLeft";
				text2 = "bleepLfar";
				break;
			case 41:
			case 85:
				text = "left";
				text2 = "bleepL";
				break;
			}
			if (text != null && m_krakenOnRadar == text)
			{
				Goto(_clip.Child(text2), "show");
			}
		}

		private void LoadingScreen(mg_ag_Clip _art)
		{
			mg_ag_Clip mg_ag_Clip = _art.Child("levelbuttons");
			mg_ag_Clip mg_ag_Clip2 = _art.Child("loadingConsole");
			Goto(mg_ag_Clip, m_levelNum);
			Goto(mg_ag_Clip2, m_levelNum);
			mg_ag_Clip = _art.Child("levelbuttons");
			if (mg_ag_Clip != null)
			{
				mg_ag_Clip mg_ag_Clip3 = mg_ag_Clip.Find("title.movingTitle.titlesplash.title");
				if (mg_ag_Clip3 != null)
				{
					mg_ag_Clip3.Attach(m_game.Prefabs.Title(m_game.Locale), "content", 0);
				}
			}
			while (m_taskN > 1 && !Unlocked(m_taskN - 1))
			{
				m_taskN--;
				m_game.ChallengeMode[m_levelNum]--;
			}
			mg_ag_Clip2 = _art.Child("loadingConsole");
			mg_ag_Clip mg_ag_Clip4 = (mg_ag_Clip2 != null) ? mg_ag_Clip2.Find("level.console") : null;
			if (mg_ag_Clip4 != null)
			{
				Show(mg_ag_Clip4.Child("selectedlight_locked"), false);
				Show(mg_ag_Clip4.Find("smallscreens.task_locked"), false);
				mg_ag_Clip mg_ag_Clip5 = mg_ag_Clip4.Find("smallscreens.task");
				Goto(mg_ag_Clip5, "task" + m_taskN);
				mg_ag_Clip5 = mg_ag_Clip4.Find("smallscreens.task");
				if (mg_ag_Clip5 != null)
				{
					Goto(mg_ag_Clip5.Child("art"), m_levelNum);
				}
				Goto(mg_ag_Clip4.Child("selectedlight"), m_taskN);
				Goto(mg_ag_Clip4.Find("smallscreens.map"), m_levelNum);
				int i;
				for (i = 1; Unlocked(i); i++)
				{
					Goto(mg_ag_Clip4.Find("lights.light" + i), "open");
				}
				if (i < 6)
				{
					Goto(mg_ag_Clip4.Find("lights.light" + i), "open");
				}
			}
			Show(_art.Child("title"), false);
			Show(_art.Child("level1"), false);
			Show(_art.Child("level2"), false);
		}

		private void LoadingDots(mg_ag_Clip _clip)
		{
			double wind = 0.0;
			double shift = 0.0;
			if (m_levelNum == 1)
			{
				wind = 2.0;
				shift = -100.0;
			}
			else if (m_levelNum == 2)
			{
				wind = -2.0;
				shift = 100.0;
			}
			bool shifted = false;
			int dotN = 1;
			_clip.OnEnterFrame = delegate(mg_ag_Clip c)
			{
				if (!shifted)
				{
					shifted = true;
					c.X += shift;
				}
				double blowSpeed = 6.0;
				if (dotN < 100)
				{
					dotN++;
					mg_ag_Clip mg_ag_Clip = c.Attach(m_game.Prefabs.LoadingDot, "dot" + dotN, -dotN);
					if (mg_ag_Clip != null)
					{
						mg_ag_Dot mg_ag_Dot = new mg_ag_Dot();
						mg_ag_Dot.Z = 200.0;
						mg_ag_Dot.XV = mg_ag_Game.Rand(500) - mg_ag_Game.Rand(500);
						mg_ag_Dot.YV = mg_ag_Game.Rand(500) - mg_ag_Game.Rand(500);
						mg_ag_Dot.OX = 380.0;
						mg_ag_Dot.OY = 240.0;
						mg_ag_Dot.Wind = wind;
						mg_ag_Clip.Data = mg_ag_Dot;
						double num = 30.0 / 230.0;
						double num2 = 0.0;
						double num3 = 0.0;
						if (m_game.Input != null && m_game.Input.HasPointer)
						{
							double _lx;
							double _ly;
							c.WorldMatrix.Inverse().Apply(m_game.Input.MouseX, m_game.Input.MouseY, out _lx, out _ly);
							num2 = _lx - 380.0;
							num3 = _ly - 240.0;
						}
						mg_ag_Clip.SetPosition(380.0 + num * (mg_ag_Dot.XV - num2), 240.0 + num * (mg_ag_Dot.YV - num3));
						mg_ag_Clip.SetScale(100.0 * num);
						mg_ag_Clip.OnEnterFrame = delegate(mg_ag_Clip d)
						{
							mg_ag_Dot mg_ag_Dot2 = (mg_ag_Dot)d.Data;
							mg_ag_Dot2.Z -= blowSpeed;
							if (mg_ag_Dot2.Z < -30.0 || mg_ag_Dot2.Z > 200.0)
							{
								d.GotoAndStop("hide");
							}
							double num4 = mg_ag_Dot2.F / (mg_ag_Dot2.F + mg_ag_Dot2.Z);
							mg_ag_Dot2.Added += mg_ag_Dot2.Wind;
							d.SetPosition(mg_ag_Dot2.OX + num4 * mg_ag_Dot2.XV + mg_ag_Dot2.Added, mg_ag_Dot2.OY + num4 * mg_ag_Dot2.YV);
							d.SetScale(100.0 * num4);
						};
					}
				}
				else
				{
					dotN = 1;
				}
			};
		}
	}
}
