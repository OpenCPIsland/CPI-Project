using System;
using System.Collections.Generic;
using UnityEngine;

namespace PuffleLaunch
{
	public class mg_pl_Progress
	{
		public const int CANNON_REWARD = 4;

		public const int TIME_REWARD = 7;

		public const int TURBO_REWARD = 10;

		public const int SLOW_REWARD = 11;

		private const int SCORE_STEP = 320;

		private const int TIME_ID = 3840;

		private const int TIME_STEP = 512;

		private const int TURBO_ID = 9984;

		private readonly mg_pl_Config m_config;

		private readonly mg_pl_LevelRecord[] m_levels;

		private readonly mg_pl_SaveArea[] m_saves;

		public event Action Loaded;

		public bool TurboMode
		{
			get;
			set;
		}

		public int Reward
		{
			get;
			private set;
		}

		public bool HasSlowMotion
		{
			get
			{
				return Reward >= SLOW_REWARD;
			}
		}

		public bool HasEpicCannon
		{
			get
			{
				return Reward >= TIME_REWARD;
			}
		}

		public int Levels
		{
			get
			{
				return m_levels.Length;
			}
		}

		public int PuffleOs
		{
			get;
			private set;
		}

		public int Seconds
		{
			get;
			private set;
		}

		public int TurboLevels
		{
			get;
			private set;
		}

		public bool IsMastered
		{
			get;
			private set;
		}

		public int UnlockedLevels
		{
			get;
			private set;
		}

		public mg_pl_Progress(mg_pl_Config _config)
		{
			m_config = _config;
			m_levels = new mg_pl_LevelRecord[_config.Levels.Length];
			for (int i = 0; i < m_levels.Length; i++)
			{
				m_levels[i] = new mg_pl_LevelRecord();
				m_levels[i].Total = _config.Levels[i].PuffleOs;
			}
			m_saves = new mg_pl_SaveArea[mg_pl_Constants.AREAS];
			for (int j = 0; j < m_saves.Length; j++)
			{
				int area = j;
				m_saves[j] = new mg_pl_SaveArea(mg_pl_Constants.SAVE_ID + (j + 1), delegate(List<int> _numbers)
				{
					OnReceived(area, _numbers);
				});
			}
			Reward = 1;
			Count();
		}

		public void Load()
		{
			foreach (mg_pl_SaveArea save in m_saves)
			{
				save.Load();
			}
		}

		public mg_pl_LevelRecord GetLevel(int _level)
		{
			return m_levels[_level];
		}

		private void OnReceived(int _area, List<int> _numbers)
		{
			foreach (int number in _numbers)
			{
				Read(_area * mg_pl_Constants.LEVELS_PER_AREA, number);
			}
			Count();
			if (Array.TrueForAll(m_saves, (mg_pl_SaveArea _save) => _save.IsLoaded))
			{
				while (TryEarnReward())
				{
				}
				if (Loaded != null)
				{
					Loaded();
				}
			}
		}

		private void Read(int _first, int _number)
		{
			if (_number >= TURBO_ID)
			{
				mg_pl_LevelRecord record = Find(_first + _number - TURBO_ID);
				record.IsTurboDone = true;
			}
			else if (_number >= TIME_ID)
			{
				mg_pl_LevelRecord record2 = Find(_first + (_number - TIME_ID) / TIME_STEP);
				record2.Seconds = Math.Min(record2.Seconds, (_number - TIME_ID) % TIME_STEP);
			}
			else
			{
				mg_pl_LevelRecord record3 = Find(_first + _number / SCORE_STEP);
				record3.IsCompleted = true;
				record3.PuffleOs = Math.Max(record3.PuffleOs, Math.Min(record3.Total, _number % SCORE_STEP));
			}
		}

		private mg_pl_LevelRecord Find(int _level)
		{
			return m_levels[Mathf.Clamp(_level, 0, m_levels.Length - 1)];
		}

		private void Count()
		{
			PuffleOs = 0;
			Seconds = 0;
			TurboLevels = 0;
			IsMastered = true;
			UnlockedLevels = 1;
			for (int i = 0; i < m_levels.Length; i++)
			{
				mg_pl_LevelRecord mg_pl_LevelRecord = m_levels[i];
				PuffleOs += mg_pl_LevelRecord.PuffleOs;
				Seconds += mg_pl_LevelRecord.Seconds;
				TurboLevels += (mg_pl_LevelRecord.IsTurboDone ? 1 : 0);
				IsMastered &= mg_pl_LevelRecord.IsMastered;
				if (mg_pl_LevelRecord.IsCompleted)
				{
					UnlockedLevels = Math.Min(i + 2, m_levels.Length);
				}
			}
		}

		public mg_pl_Result Complete(int _level, int _puffleOs, int _total, int _frames)
		{
			mg_pl_LevelRecord mg_pl_LevelRecord = m_levels[_level];
			mg_pl_Result mg_pl_Result = new mg_pl_Result();
			mg_pl_Result.PuffleOs = _puffleOs;
			mg_pl_Result.Total = _total;
			mg_pl_Result.Seconds = Mathf.RoundToInt((float)_frames / (float)mg_pl_Constants.FPS);
			mg_pl_Result.IsBest = _puffleOs > mg_pl_LevelRecord.PuffleOs;
			mg_pl_Result.IsBestTime = mg_pl_Result.Seconds < mg_pl_LevelRecord.Seconds;
			int num = _level % mg_pl_Constants.LEVELS_PER_AREA;
			List<int> list = new List<int>();
			mg_pl_LevelRecord.Total = _total;
			if (mg_pl_Result.IsBest || !mg_pl_LevelRecord.IsCompleted)
			{
				mg_pl_LevelRecord.IsCompleted = true;
				mg_pl_LevelRecord.PuffleOs = Math.Max(mg_pl_LevelRecord.PuffleOs, _puffleOs);
				list.Add(num * SCORE_STEP + Math.Min(mg_pl_LevelRecord.PuffleOs, SCORE_STEP - 1));
			}
			if (mg_pl_Result.IsBestTime)
			{
				mg_pl_LevelRecord.Seconds = mg_pl_Result.Seconds;
				if (mg_pl_Result.Seconds < TIME_STEP)
				{
					list.Add(TIME_ID + num * TIME_STEP + mg_pl_Result.Seconds);
				}
			}
			if (TurboMode && mg_pl_LevelRecord.IsMastered && !mg_pl_LevelRecord.IsTurboDone)
			{
				mg_pl_LevelRecord.IsTurboDone = true;
				list.Add(TURBO_ID + num);
			}
			Count();
			m_saves[_level / mg_pl_Constants.LEVELS_PER_AREA].Save(list);
			return mg_pl_Result;
		}

		public int GetPuffleOGoal(int _reward)
		{
			int num = 0;
			if (_reward > 0)
			{
				for (int i = 0; i < m_config.CannonPartLevels[_reward - 1]; i++)
				{
					num += m_levels[i].Total;
				}
			}
			return num;
		}

		private bool IsRewardEarned()
		{
			if (Reward < TIME_REWARD)
			{
				return PuffleOs >= GetPuffleOGoal(Reward);
			}
			if (Reward < TURBO_REWARD)
			{
				return Seconds <= m_config.TimeGoals[Reward - TIME_REWARD];
			}
			return Reward == TURBO_REWARD && TurboLevels >= m_levels.Length;
		}

		public bool HasNewCannonPart
		{
			get
			{
				return Reward < TIME_REWARD && IsRewardEarned();
			}
		}

		public bool TryEarnReward()
		{
			if (!IsRewardEarned())
			{
				return false;
			}
			Reward++;
			if (Reward == SLOW_REWARD)
			{
				TurboMode = false;
			}
			return true;
		}

		public float GetRewardProgress()
		{
			if (Reward < TIME_REWARD)
			{
				int puffleOGoal = GetPuffleOGoal(Reward - 1);
				return (float)(PuffleOs - puffleOGoal) / (float)(GetPuffleOGoal(Reward) - puffleOGoal);
			}
			if (Reward < TURBO_REWARD)
			{
				float num = (Reward == TIME_REWARD) ? ((float)(mg_pl_Constants.NO_TIME * m_levels.Length)) : ((float)m_config.TimeGoals[Reward - TIME_REWARD - 1]);
				return (num - Math.Min(num, Seconds)) / (num - (float)m_config.TimeGoals[Reward - TIME_REWARD]);
			}
			return (Reward == SLOW_REWARD) ? 1f : ((float)TurboLevels / (float)m_levels.Length);
		}
	}
}
