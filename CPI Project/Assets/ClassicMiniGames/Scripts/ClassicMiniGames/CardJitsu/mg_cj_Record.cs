using System;
using System.Collections.Generic;

namespace CardJitsu
{
	public class mg_cj_Record
	{
		private class Result
		{
			public bool Won;

			public bool DoubleXp;

			public mg_cj_EMode Mode;

			public bool IsWipe;

			public bool IsNewBlock;

			public bool IsMatch;

			public bool IsDaily;
		}

		private readonly int[] m_wins = new int[Enum.GetValues(typeof(mg_cj_EMode)).Length];

		private readonly int[] m_doubleXpWins = new int[Enum.GetValues(typeof(mg_cj_EMode)).Length];

		private readonly int[] m_losses = new int[Enum.GetValues(typeof(mg_cj_EMode)).Length];

		private readonly int[] m_doubleXpLosses = new int[Enum.GetValues(typeof(mg_cj_EMode)).Length];

		private readonly SortedDictionary<int, Result> m_matches = new SortedDictionary<int, Result>();

		public int Wins
		{
			get;
			private set;
		}

		public int Losses
		{
			get;
			private set;
		}

		public int DoubleXpLosses
		{
			get;
			private set;
		}

		public int DailyVisits
		{
			get;
			private set;
		}

		public int Streak
		{
			get;
			private set;
		}

		public bool IsWinStreak
		{
			get;
			private set;
		}

		public int BestWinStreak
		{
			get;
			private set;
		}

		public int LongestLosingStreak
		{
			get;
			private set;
		}

		public int NextMatch
		{
			get;
			private set;
		}

		public int CardBlock
		{
			get;
			private set;
		}

		public int CardSlot
		{
			get;
			private set;
		}

		public int WinPercent
		{
			get
			{
				int num = Wins + Losses;
				return (num > 0) ? ((Wins * 200 + num) / (num * 2)) : 0;
			}
		}

		public int GetWins(mg_cj_EMode _mode)
		{
			return m_wins[(int)_mode];
		}

		public int GetDoubleXpWins(mg_cj_EMode _mode)
		{
			return m_doubleXpWins[(int)_mode];
		}

		public int GetLosses(mg_cj_EMode _mode)
		{
			return m_losses[(int)_mode];
		}

		public int GetDoubleXpLosses(mg_cj_EMode _mode)
		{
			return m_doubleXpLosses[(int)_mode];
		}

		public void Add(int _match, bool _won, bool _doubleXp, mg_cj_EMode _mode)
		{
			Result value = GetResult(_match);
			value.IsMatch = true;
			value.Won |= _won;
			value.DoubleXp |= _doubleXp;
			value.Mode = _mode;
		}

		public void AddWipe(int _match, bool _newBlock)
		{
			Result value = GetResult(_match);
			value.IsWipe = true;
			value.IsNewBlock |= _newBlock;
		}

		public void AddDaily(int _match)
		{
			GetResult(_match).IsDaily = true;
		}

		private Result GetResult(int _match)
		{
			Result value;
			if (!m_matches.TryGetValue(_match, out value))
			{
				value = new Result();
				m_matches[_match] = value;
			}
			return value;
		}

		public void Count()
		{
			CardBlock = 0;
			CardSlot = 0;
			Reset();
			foreach (KeyValuePair<int, Result> match in m_matches)
			{
				NextMatch = match.Key + 1;
				if (match.Value.IsWipe)
				{
					CardBlock += (match.Value.IsNewBlock ? 1 : 0);
					CardSlot = (match.Value.IsNewBlock ? 0 : (CardSlot + 1));
					Reset();
				}
				else
				{
					DailyVisits += (match.Value.IsDaily ? 1 : 0);
					if (match.Value.IsMatch)
					{
						CountMatch(match.Value);
					}
				}
			}
		}

		private void Reset()
		{
			Wins = 0;
			Losses = 0;
			DoubleXpLosses = 0;
			Array.Clear(m_wins, 0, m_wins.Length);
			Array.Clear(m_doubleXpWins, 0, m_doubleXpWins.Length);
			Array.Clear(m_losses, 0, m_losses.Length);
			Array.Clear(m_doubleXpLosses, 0, m_doubleXpLosses.Length);
			DailyVisits = 0;
			Streak = 0;
			BestWinStreak = 0;
			LongestLosingStreak = 0;
		}

		private void CountMatch(Result _result)
		{
			Streak = (Streak > 0 && IsWinStreak == _result.Won) ? (Streak + 1) : 1;
			IsWinStreak = _result.Won;
			if (_result.Won)
			{
				Wins++;
				m_wins[(int)_result.Mode]++;
				m_doubleXpWins[(int)_result.Mode] += (_result.DoubleXp ? 1 : 0);
				BestWinStreak = Math.Max(BestWinStreak, Streak);
			}
			else
			{
				Losses++;
				DoubleXpLosses += (_result.DoubleXp ? 1 : 0);
				m_losses[(int)_result.Mode]++;
				m_doubleXpLosses[(int)_result.Mode] += (_result.DoubleXp ? 1 : 0);
				LongestLosingStreak = Math.Max(LongestLosingStreak, Streak);
			}
		}
	}
}
