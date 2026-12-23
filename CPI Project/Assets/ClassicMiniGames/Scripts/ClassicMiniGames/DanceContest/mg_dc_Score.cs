using UnityEngine;

namespace DanceContest
{
	public class mg_dc_Score
	{
		private readonly mg_dc_Config m_config;

		private readonly int m_scoreMultiplier;

		private readonly int m_totalNotes;

		private readonly int m_maxCoins;

		private readonly int[] m_results = new int[6];

		private int m_rating;

		private int m_hits;

		public int Points
		{
			get;
			private set;
		}

		public int Combo
		{
			get;
			private set;
		}

		public int BestCombo
		{
			get;
			private set;
		}

		public bool ComboLost
		{
			get;
			private set;
		}

		public int Level
		{
			get
			{
				return Mathf.Min(Combo / m_config.NotesPerMultiplier, m_config.ComboMultipliers.Length - 1);
			}
		}

		public int Multiplier
		{
			get
			{
				return m_config.ComboMultipliers[Level];
			}
		}

		public mg_dc_ERating Rating
		{
			get
			{
				return (mg_dc_ERating)(m_rating * 3 / m_config.MaxRating);
			}
		}

		public float Percent
		{
			get
			{
				int num = 0;
				foreach (int result in m_results)
				{
					num += result;
				}
				return (num == 0) ? 0f : (Mathf.Floor(m_hits * 1000f / num + 0.5f) / 10f);
			}
		}

		public int Coins
		{
			get
			{
				return Mathf.FloorToInt(m_maxCoins * Percent / 100f + 0.5f);
			}
		}

		public mg_dc_Score(mg_dc_Config _config, mg_dc_EDifficulty _difficulty, int _totalNotes)
		{
			m_config = _config;
			m_scoreMultiplier = _config.Difficulties[(int)_difficulty].ScoreMultiplier;
			m_maxCoins = _config.Difficulties[(int)_difficulty].MaxCoins;
			m_totalNotes = _totalNotes;
			m_rating = _config.MaxRating / 2;
		}

		public int GetCount(mg_dc_EResult _result)
		{
			return m_results[(int)_result];
		}

		public void Add(mg_dc_EResult _result)
		{
			mg_dc_Config.Judgement judgement = m_config.Judgements[(int)_result];
			ComboLost = !judgement.KeepsCombo && Combo > m_config.ComboLostNotes;
			Combo = judgement.KeepsCombo ? (Combo + 1) : 0;
			m_rating = Mathf.Clamp(m_rating + judgement.Rating, 0, m_config.MaxRating - 1);
			m_results[(int)_result]++;
			BestCombo = Mathf.Max(BestCombo, Combo);
			if (Combo > 0)
			{
				m_hits++;
			}
			Points += judgement.Points * Multiplier * m_scoreMultiplier;
		}

		public int AddHold(mg_dc_EResult _result, float _time)
		{
			int num = Mathf.FloorToInt(m_config.Judgements[(int)_result].Points * Multiplier * _time / m_config.HoldBonusTime + 0.5f) * m_scoreMultiplier;
			Points += num;
			return num;
		}

		public void AddBonus(int _points)
		{
			Points += _points;
		}

		public string GetGrade()
		{
			float percent = Percent;
			if (percent < 50f)
			{
				return "D";
			}
			if (percent < 75f)
			{
				return "C";
			}
			if (percent < 100f)
			{
				return "B";
			}
			if (GetCount(mg_dc_EResult.PERFECT) == m_totalNotes)
			{
				return "AAA";
			}
			return (GetCount(mg_dc_EResult.PERFECT) + GetCount(mg_dc_EResult.GREAT) == m_totalNotes) ? "AA" : "A";
		}
	}
}
