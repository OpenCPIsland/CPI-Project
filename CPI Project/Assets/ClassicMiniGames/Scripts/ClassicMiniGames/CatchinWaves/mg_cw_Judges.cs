using System;

namespace CatchinWaves
{
	internal sealed partial class mg_cw_Game
	{
		private const int JUDGE_TYPES = 14;

		private const int JUDGE_SLOTS = 9;

		private static readonly int[] JUDGE_SYMBOLS = new int[JUDGE_TYPES] { 979, 985, 991, 995, 999, 1004, 1010, 1013, 1015, 1017, 1020, 1023, 1025, 1035 };

		private static readonly int[] JUDGE_REVEAL_FRAMES = new int[JUDGE_TYPES] { 29, 28, 26, 27, 25, 25, 27, 26, 28, 25, 27, 28, 26, 30 };

		private readonly int[] m_judges = new int[JUDGE_SLOTS] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

		private readonly int[] m_judgeScores = new int[JUDGE_TYPES + 1];

		private readonly int[] m_shownScores = new int[3];

		private int m_judgeAverage;

		private int JudgeRow
		{
			get
			{
				return m_doneWave2 ? 2 : (m_doneWave1 ? 1 : 0);
			}
		}

		private void PickJudges()
		{
			bool[] array = new bool[JUDGE_TYPES + 1];
			int num = 0;
			while (num < JUDGE_SLOTS)
			{
				int num2 = Rand(JUDGE_TYPES) + 1;
				if (!array[num2])
				{
					array[num2] = true;
					m_judges[num++] = num2;
				}
			}
			Array.Clear(m_judgeScores, 0, m_judgeScores.Length);
			m_judgeAverage = 0;
		}

		private void ResetJudgeTotals()
		{
			m_totalgrindpoints = 0.0;
			m_totaltubepoints = 0.0;
			m_totalflips = 0;
			m_basictrickpoints = 0.0;
			m_totalspinjumps = 0;
			m_totalbalance = 100.0;
			m_totaltrickgrindpoints = 0.0;
			m_totalwavestand = 0.0;
			m_totalsitstand = 0.0;
			m_totalhanddance = 0.0;
			m_totalwavedance = 0.0;
			m_totalbreakdance = 0.0;
			m_totalsitwave = 0.0;
			m_shownScores[0] = -1;
			m_shownScores[1] = -1;
			m_shownScores[2] = -1;
		}

		private static int Rate(double _value, double _divisor, int _max)
		{
			return Math.Min(_max, (int)Round(_value / _divisor));
		}

		private int JudgeScore(int _judge)
		{
			switch (_judge)
			{
			case 1:
				return Rate(m_totalgrindpoints, 20.0, 10);
			case 2:
				return Rate(m_totaltubepoints, 150.0, 10);
			case 3:
				return Rate(m_totalflips, 2.0, 10);
			case 4:
				return Rate(m_totalgrindpoints, 20.0, 2) + Rate(m_totaltubepoints, 70.0, 2) + Rate(m_totalflips, 2.0, 2) + Rate(m_basictrickpoints, 100.0, 2) + Rate(m_totalspinjumps, 4.0, 2);
			case 5:
				return Rate(m_basictrickpoints, 300.0, 10);
			case 6:
				return Rate(m_totalspinjumps, 4.0, 10);
			case 7:
				return Rate(m_totalbalance, 10.0, 10);
			case 8:
				return Rate(m_totaltrickgrindpoints, 30.0, 10);
			case 9:
				return Rate(m_totalwavestand, 110.0, 10);
			case 10:
				return Rate(m_totalsitstand, 110.0, 10);
			case 11:
				return Rate(m_totalhanddance, 110.0, 10);
			case 12:
				return Rate(m_totalwavedance, 110.0, 10);
			case 13:
				return Rate(m_totalbreakdance, 110.0, 10);
			case 14:
				return Rate(m_totalsitwave, 110.0, 10);
			default:
				return 0;
			}
		}

		private void UpdateJudges()
		{
			int num = JudgeRow * 3;
			for (int i = 0; i < 3; i++)
			{
				int num2 = m_judges[num + i];
				m_judgeScores[num2] = JudgeScore(num2);
				ShowJudgeBar(i, num2, m_judgeScores[num2]);
			}
			int num3 = 0;
			foreach (int judge in m_judges)
			{
				num3 += m_judgeScores[judge];
			}
			m_judgeAverage = (int)Round((double)num3 / 9.0);
		}

		private void ShowJudgeBar(int _slot, int _judge, int _score)
		{
			int num = _judge * 100 + _score;
			if (m_shownScores[_slot] == num)
			{
				return;
			}
			m_shownScores[_slot] = num;
			mg_cw_Clip mg_cw_Clip = m_hud.Child("judgescores");
			if (mg_cw_Clip == null)
			{
				return;
			}
			mg_cw_Clip mg_cw_Clip2 = mg_cw_Clip.Child("bar" + (_slot + 1));
			if (mg_cw_Clip2 != null)
			{
				mg_cw_Clip2.GotoAndStop(Math.Max(1, _score));
			}
			mg_cw_Clip mg_cw_Clip3 = mg_cw_Clip.Child("judgebarface" + (_slot + 1));
			if (mg_cw_Clip3 != null)
			{
				mg_cw_Clip3.GotoAndStop("judge" + _judge + ((_score > 9) ? "impressed" : "normal"));
			}
		}

		private void ShowWaveResult(mg_cw_Clip _cutscene)
		{
			SetPathText(_cutscene, "stylePoints_tf", ((int)StylePoints).ToString());
			mg_cw_Clip mg_cw_Clip = _cutscene.Child("pufflejumpin");
			if (mg_cw_Clip != null && !HasPuffle)
			{
				mg_cw_Clip.GotoAndStop("gone");
			}
			int num = (m_doneWave3 ? 2 : (m_doneWave2 ? 1 : 0)) * 3;
			string[] array = new string[3] { "judgeone", "judgetwo", "judgethree" };
			for (int i = 0; i < 3; i++)
			{
				int num2 = m_judges[num + i];
				mg_cw_Clip mg_cw_Clip2 = _cutscene.Child(array[i]);
				if (mg_cw_Clip2 != null)
				{
					mg_cw_Clip2.GotoAndStop(num2);
					SetPathText(mg_cw_Clip2, "judge.nameAndScore.scoreBoard", m_judgeScores[num2].ToString());
					SetPathText(mg_cw_Clip2, "judge.nameAndScore.trickName", Text("game_hud_judge" + num2));
				}
			}
		}

		private void ShowPanel(mg_cw_Clip _panel, int _row)
		{
			if (_panel == null)
			{
				return;
			}
			string[] array = new string[3] { "one", "two", "three" };
			for (int i = 0; i < 3; i++)
			{
				int frame = m_judges[_row * 3 + i];
				mg_cw_Clip mg_cw_Clip = _panel.Child("judge" + array[i]);
				mg_cw_Clip mg_cw_Clip2 = _panel.Child("judgefront" + array[i]);
				if (mg_cw_Clip != null)
				{
					mg_cw_Clip.GotoAndStop(frame);
				}
				if (mg_cw_Clip2 != null)
				{
					mg_cw_Clip2.GotoAndStop(frame);
				}
			}
		}

		private bool JudgeFrame(mg_cw_Clip _clip, int _id, int _frame)
		{
			int num = Array.IndexOf(JUDGE_SYMBOLS, _id);
			if (num < 0)
			{
				return false;
			}
			mg_cw_Clip mg_cw_Clip = _clip.Child("nameAndScore");
			if (_frame == 1 && mg_cw_Clip != null)
			{
				mg_cw_Clip.Visible = false;
			}
			else if (_frame == JUDGE_REVEAL_FRAMES[num])
			{
				mg_cw_Clip mg_cw_Clip2 = _clip.Child("judgeface");
				if (mg_cw_Clip2 != null && m_judgeScores[num + 1] > 5)
				{
					mg_cw_Clip2.GotoAndStop("impressed");
				}
				if (mg_cw_Clip != null)
				{
					mg_cw_Clip.Visible = true;
				}
			}
			return true;
		}
	}
}
