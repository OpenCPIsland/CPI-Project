using System.Collections.Generic;

namespace CardJitsu
{
	public class mg_cj_Record
	{
		private class Result
		{
			public bool Won;

			public bool DoubleXp;

			public bool IsFire;

			public bool IsWipe;

			public bool IsNewBlock;

			public bool IsMatch;

			public bool IsDaily;
		}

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

		public int DoubleXpWins
		{
			get;
			private set;
		}

		public int DoubleXpLosses
		{
			get;
			private set;
		}

		public int FireWins
		{
			get;
			private set;
		}

		public int DoubleXpFireWins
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

		public void Add(int _match, bool _won, bool _doubleXp, bool _isFire)
		{
			Result value = GetResult(_match);
			value.IsMatch = true;
			value.Won |= _won;
			value.DoubleXp |= _doubleXp;
			value.IsFire |= _isFire;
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
			DoubleXpWins = 0;
			DoubleXpLosses = 0;
			FireWins = 0;
			DoubleXpFireWins = 0;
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
				DoubleXpWins += (_result.DoubleXp ? 1 : 0);
				FireWins += (_result.IsFire ? 1 : 0);
				DoubleXpFireWins += ((_result.IsFire && _result.DoubleXp) ? 1 : 0);
				BestWinStreak = System.Math.Max(BestWinStreak, Streak);
			}
			else
			{
				Losses++;
				DoubleXpLosses += (_result.DoubleXp ? 1 : 0);
				LongestLosingStreak = System.Math.Max(LongestLosingStreak, Streak);
			}
		}
	}
}
