using System.Collections.Generic;
using ClubPenguin.Classic;
using UnityEngine;

namespace PuffleScape
{
	public class mg_ps_Progress
	{
		public class Score
		{
			public int PuffleOs;

			public bool Bunch;
		}

		private const string GAME_ID = "mg_PuffleScape";

		private const int LEVEL_ID_STEP = 10;

		private const int EXTREME_ID = 1;

		private const int SCORE_ID = 1000;

		private const int EXTREME_SCORE_ID = 4000;

		private const int SCORE_ID_STEP = 100;

		private const int BUNCH_ID = 7000;

		private const int EXTREME_BUNCH_ID = 8000;

		private readonly mg_ps_Config m_config;

		private readonly Score[] m_normal;

		private readonly Score[] m_extreme;

		private readonly Score[] m_visitNormal;

		private readonly Score[] m_visitExtreme;

		private readonly HashSet<int> m_saved = new HashSet<int>();

		private int m_levels = 1;

		public int Coins
		{
			get
			{
				return Total(m_visitNormal) + Total(m_visitExtreme) * m_config.ExtremeCoinMultiplier;
			}
		}

		public int NextLevel
		{
			get
			{
				return Mathf.Clamp(m_levels, 1, m_config.Levels.Length) - 1;
			}
		}

		public event System.Action Loaded;

		public mg_ps_Progress(mg_ps_Config _config)
		{
			m_config = _config;
			m_normal = CreateScores(_config.Levels.Length);
			m_extreme = CreateScores(_config.Levels.Length);
			m_visitNormal = CreateScores(_config.Levels.Length);
			m_visitExtreme = CreateScores(_config.Levels.Length);
		}

		public void Load()
		{
			ClassicMiniGames.SyncMinigameProgress(GAME_ID, new List<int>(), delegate(List<int> _ids)
			{
				AddSaved(_ids);
				if (Loaded != null)
				{
					Loaded();
				}
			});
		}

		public Score GetScore(int _level, bool _extreme)
		{
			return _extreme ? m_extreme[_level] : m_normal[_level];
		}

		public bool IsUnlocked(int _level, bool _extreme)
		{
			return _extreme ? (m_config.Levels[_level].HasExtreme && m_saved.Contains(GetId(_level, true))) : _level < m_levels;
		}

		public void Complete(int _level, bool _extreme, int _puffleOs, bool _bunch)
		{
			AddScore((_extreme ? m_visitExtreme : m_visitNormal)[_level], _puffleOs, _bunch);
			List<int> list = new List<int>();
			if (_puffleOs > 0)
			{
				list.Add((_extreme ? EXTREME_SCORE_ID : SCORE_ID) + (_level + 1) * SCORE_ID_STEP + _puffleOs);
			}
			if (_bunch)
			{
				list.Add((_extreme ? EXTREME_BUNCH_ID : BUNCH_ID) + _level + 1);
			}
			if (!_extreme)
			{
				if (_level + 1 < m_config.Levels.Length)
				{
					list.Add(GetId(_level + 1, false));
				}
				if (_bunch && m_config.Levels[_level].HasExtreme)
				{
					list.Add(GetId(_level, true));
				}
			}
			list.RemoveAll(m_saved.Contains);
			if (list.Count > 0)
			{
				AddSaved(list);
				ClassicMiniGames.SyncMinigameProgress(GAME_ID, list, AddSaved);
			}
		}

		private void AddSaved(List<int> _ids)
		{
			if (_ids == null)
			{
				return;
			}
			foreach (int id in _ids)
			{
				m_saved.Add(id);
				if (id >= EXTREME_BUNCH_ID)
				{
					AddScore(m_extreme, id - EXTREME_BUNCH_ID, 0, true);
				}
				else if (id >= BUNCH_ID)
				{
					AddScore(m_normal, id - BUNCH_ID, 0, true);
				}
				else if (id >= EXTREME_SCORE_ID)
				{
					AddScore(m_extreme, (id - EXTREME_SCORE_ID) / SCORE_ID_STEP, id % SCORE_ID_STEP, false);
				}
				else if (id >= SCORE_ID)
				{
					AddScore(m_normal, (id - SCORE_ID) / SCORE_ID_STEP, id % SCORE_ID_STEP, false);
				}
				else if (id % LEVEL_ID_STEP == EXTREME_ID)
				{
					AddScore(m_normal, id / LEVEL_ID_STEP, 0, true);
				}
				else
				{
					m_levels = Mathf.Clamp(id / LEVEL_ID_STEP, m_levels, m_config.Levels.Length);
				}
			}
		}

		private static void AddScore(Score[] _scores, int _number, int _puffleOs, bool _bunch)
		{
			if (_number >= 1 && _number <= _scores.Length)
			{
				AddScore(_scores[_number - 1], _puffleOs, _bunch);
			}
		}

		private static void AddScore(Score _score, int _puffleOs, bool _bunch)
		{
			_score.PuffleOs = Mathf.Max(_score.PuffleOs, _puffleOs);
			_score.Bunch |= _bunch;
		}

		private static int GetId(int _level, bool _extreme)
		{
			return (_level + 1) * LEVEL_ID_STEP + (_extreme ? EXTREME_ID : 0);
		}

		private int Total(Score[] _scores)
		{
			int num = 0;
			foreach (Score score in _scores)
			{
				num += score.PuffleOs * m_config.CoinsPerPuffleO;
				if (score.Bunch)
				{
					num += m_config.CoinsPerBunch;
				}
			}
			return num;
		}

		private static Score[] CreateScores(int _count)
		{
			Score[] array = new Score[_count];
			for (int i = 0; i < _count; i++)
			{
				array[i] = new Score();
			}
			return array;
		}
	}
}
