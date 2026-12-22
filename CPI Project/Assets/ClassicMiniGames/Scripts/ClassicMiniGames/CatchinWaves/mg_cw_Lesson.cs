using System;

namespace CatchinWaves
{
	internal sealed partial class mg_cw_Game
	{
		private const int LESSON_FOLLOW = 0;

		private const int LESSON_STEER = 1;

		private const int LESSON_LEAN = 2;

		private const int LESSON_TUBE = 3;

		private const int LESSON_SPEED = 4;

		private const int LESSON_BACKFLIP = 5;

		private const int LESSON_FRONTFLIP = 6;

		private const int LESSON_GRIND = 7;

		private const int LESSON_WAVE = 8;

		private const int LESSON_SIT = 9;

		private const int LESSON_HANDSTAND = 10;

		private const int LESSON_DANCE = 11;

		private const int LESSON_SPIN = 12;

		private const int LESSON_TRICK_GRIND = 13;

		private const int LESSON_COMPLETE = 14;

		private const int LESSON_FINAL_WAIT = 200;

		private const int TIP_TEXT = 722;

		private static readonly string[] LESSON_TIPS = new string[15]
		{
			"tips_steer",
			"tips_steer",
			"tips_lean",
			"tips_shoot_tube",
			"tips_speed",
			"tips_backflip",
			"tips_frontflip",
			"tips_grind",
			"tips_wave",
			"tips_lay_back",
			"tips_handstand",
			"tips_dance",
			"tips_spin",
			"tips_trick_grind",
			"tips_complete"
		};

		private static readonly string[] LESSON_HELPERS = new string[8] { "still", "show", "showslow", "showslow", "show", "showbackflip", "showfrontflip", "hide" };

		private readonly bool[] m_lessonDone = new bool[15];

		private double m_steeringtest;

		private bool m_forwardtest;

		private bool m_backtest;

		private bool m_shotthetube;

		private bool m_pulledahead;

		private bool m_didbackflip;

		private bool m_donebackflip;

		private bool m_didfrontflip;

		private bool m_donefrontflip;

		private bool m_showmouseuparrow;

		private int m_finaltipwait;

		private string m_tipToken;

		private int m_tipDevice = -1;

		private void SetupLesson()
		{
			Array.Clear(m_lessonDone, 0, m_lessonDone.Length);
			m_steeringtest = 0.0;
			m_forwardtest = false;
			m_backtest = false;
			m_shotthetube = false;
			m_pulledahead = false;
			m_didbackflip = false;
			m_donebackflip = false;
			m_didfrontflip = false;
			m_donefrontflip = false;
			m_showmouseuparrow = false;
			m_finaltipwait = 0;
			m_tipToken = "tips_steer";
			m_tipDevice = -1;
		}

		private void SetupHud()
		{
			mg_cw_Clip mg_cw_Clip = m_hud.Child("displayscore");
			mg_cw_Clip mg_cw_Clip2 = m_hud.Child("tips");
			mg_cw_Clip mg_cw_Clip3 = m_hud.Child("speedhelper");
			ShowBoards();
			if (PlayStyle == STYLE_FREESTYLE && ShowTips)
			{
				mg_cw_Clip2.GotoAndStop("freestyletips");
			}
			else
			{
				mg_cw_Clip2.Visible = false;
				mg_cw_Clip3.Visible = false;
			}
			if (PlayStyle == STYLE_COMPETITION)
			{
				m_hud.Child("judgescores").GotoAndStop("judgebars");
			}
			if (PlayStyle == STYLE_SURVIVAL)
			{
				mg_cw_Clip.GotoAndStop("survival");
			}
			ShowScore();
		}

		private void ShowBoards()
		{
			mg_cw_Clip mg_cw_Clip = m_hud.Child("livesRemaining");
			if (mg_cw_Clip != null)
			{
				mg_cw_Clip.GotoAndStop(m_lives + 1);
				mg_cw_Clip mg_cw_Clip2 = mg_cw_Clip.Child("boardRemaining");
				if (mg_cw_Clip2 != null)
				{
					mg_cw_Clip2.GotoAndStop(BOARD_NORMAL);
				}
			}
		}

		private void HideLesson()
		{
			m_hud.Child("tips").Visible = false;
			m_hud.Child("speedhelper").Visible = false;
			m_hud.Child("gouparrow").Visible = false;
		}

		private void ShowHelper(string _label)
		{
			mg_cw_Clip mg_cw_Clip = m_hud.Child("speedhelper");
			if (m_wipeout || _label == "hide")
			{
				mg_cw_Clip.GotoAndStop("hide");
				return;
			}
			mg_cw_Clip.GotoAndStop(_label);
			mg_cw_Clip.Y = m_water.Y;
		}

		private void ShowTip(string _token)
		{
			int num = (Input != null) ? Input.Device : 0;
			if (_token == m_tipToken && num == m_tipDevice)
			{
				return;
			}
			m_tipToken = _token;
			m_tipDevice = num;
			SetTextById(m_hud, TIP_TEXT, Text(_token));
		}

		private void PassLesson(int _step)
		{
			m_lessonDone[_step] = true;
			m_hud.Child("tips").GotoAndPlay("donetip");
		}

		private void UpdateLesson()
		{
			int i;
			for (i = 0; i < LESSON_COMPLETE && m_lessonDone[i]; i++)
			{
			}
			if (m_lessonDone[LESSON_COMPLETE])
			{
				return;
			}
			ShowTip((m_balance < 80.0) ? "tips_balance" : LESSON_TIPS[i]);
			ShowHelper((i < LESSON_HELPERS.Length) ? LESSON_HELPERS[i] : "hide");
			if (i == LESSON_COMPLETE)
			{
				if (m_finaltipwait++ >= LESSON_FINAL_WAIT)
				{
					PassLesson(LESSON_COMPLETE);
				}
			}
			else if (m_gameplay && LessonPassed(i))
			{
				PassLesson(i);
			}
		}

		private bool LessonPassed(int _step)
		{
			switch (_step)
			{
			case LESSON_FOLLOW:
				m_steeringtest += m_hud.Child("speedhelper").HitTestPoint(MouseX, MouseY, true) ? 1.0 : 0.1;
				if (m_steeringtest > 20.0)
				{
					m_steeringtest = 0.0;
					return true;
				}
				return false;
			case LESSON_STEER:
				if (Math.Abs(m_playerY) > 14.0)
				{
					m_steeringtest += 1.0;
				}
				if (m_steeringtest > 400.0)
				{
					m_steeringtest = 0.0;
					return true;
				}
				return false;
			case LESSON_LEAN:
				m_forwardtest |= m_playerX > 38.0;
				m_backtest |= m_playerX < 21.0;
				return m_forwardtest && m_backtest;
			case LESSON_TUBE:
				return m_shotthetube;
			case LESSON_SPEED:
				return m_pulledahead;
			case LESSON_BACKFLIP:
				m_didbackflip |= m_flipspeed < 0.0 && Round(m_flipdegree / 360.0) < 0.0;
				return m_donebackflip || CheckRunway();
			case LESSON_FRONTFLIP:
				m_didfrontflip |= m_flipspeed > 0.0 && Round(m_flipdegree / 360.0) > 0.0;
				return m_donefrontflip || CheckRunway();
			case LESSON_GRIND:
				return m_mostgrindpoints > 2.0 && m_grindpoints > 2.0;
			case LESSON_WAVE:
				return m_trickType == TRICK_NAMES[TRICK_WAVE];
			case LESSON_SIT:
				return m_trickType == TRICK_NAMES[TRICK_SIT];
			case LESSON_HANDSTAND:
				return m_trickType == TRICK_NAMES[TRICK_HANDSTAND];
			case LESSON_DANCE:
				if (m_trickType == TRICK_NAMES[TRICK_DANCE])
				{
					m_totalspinjumps = 0;
					return true;
				}
				return false;
			case LESSON_SPIN:
				return m_totalspinjumps > 0;
			case LESSON_TRICK_GRIND:
				return m_holdpoints > 0.0 && m_grindpoints >= 10.0;
			default:
				return false;
			}
		}

		private bool CheckRunway()
		{
			if (m_player.X - m_wave.X < 2000.0)
			{
				m_pulledahead = false;
				m_lessonDone[LESSON_SPEED] = false;
				m_hud.Child("tips").GotoAndPlay("donetip");
				m_steeringtest = 0.0;
			}
			else if (m_onwater && m_playerY > -20.0 && m_showmouseuparrow)
			{
				m_hud.Child("gouparrow").GotoAndPlay("show");
			}
			return false;
		}

		private bool LessonFrame(mg_cw_Clip _clip, int _key)
		{
			bool flag = m_wave != null && m_player != null && m_wave.X - m_player.X < -2400.0;
			switch (_key)
			{
			case 711029:
				if (m_steeringtest > 40.0 || flag)
				{
					_clip.GotoAndPlay("transition");
				}
				break;
			case 711053:
				m_steeringtest = 401.0;
				m_pulledahead |= flag;
				break;
			case 712052:
				if (m_tubepoints >= 6.0 && m_lessonDone[LESSON_LEAN])
				{
					_clip.GotoAndPlay("transition");
				}
				break;
			case 712070:
				m_shotthetube = true;
				break;
			case 717001:
			case 717058:
			case 718001:
			case 718058:
				m_showmouseuparrow = false;
				break;
			case 717016:
			case 718016:
				m_showmouseuparrow = true;
				break;
			case 717104:
				m_donebackflip |= m_didbackflip;
				break;
			case 718104:
				if (m_didfrontflip)
				{
					_clip.GotoAndPlay("transition");
				}
				else
				{
					_clip.GotoAndPlay(1);
				}
				break;
			case 718124:
				m_donefrontflip = true;
				break;
			case 728080:
				if (!m_lessonDone[LESSON_COMPLETE])
				{
					_clip.GotoAndStop("freestyletips");
				}
				break;
			default:
				return false;
			}
			return true;
		}
	}
}
