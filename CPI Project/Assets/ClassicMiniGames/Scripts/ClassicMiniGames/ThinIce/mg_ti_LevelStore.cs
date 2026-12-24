using System;
using System.Collections.Generic;
using ClubPenguin.Classic;

namespace ThinIce
{
	public class mg_ti_LevelStore
	{
		public const int SLOTS = 10;

		public const int SAVES = 32;

		private const string SAVE_ID = "mg_ThinIceLevel";

		private readonly mg_ti_LevelData[] m_levels = new mg_ti_LevelData[SLOTS];

		private readonly bool[] m_used = new bool[SAVES];

		private bool m_loading;

		public bool Loaded
		{
			get;
			private set;
		}

		public int SavesLeft
		{
			get
			{
				int num = 0;
				for (int num2 = SAVES - 1; num2 >= 0 && !m_used[num2]; num2--)
				{
					num++;
				}
				return num;
			}
		}

		public event Action Changed;

		public mg_ti_LevelData Get(int _slot)
		{
			return m_levels[_slot];
		}

		public void Load()
		{
			if (Loaded || m_loading)
			{
				return;
			}
			m_loading = true;
			List<int>[] results = new List<int>[SAVES];
			int pending = SAVES;
			for (int i = 0; i < SAVES; i++)
			{
				int save = i;
				ClassicMiniGames.SyncMinigameProgress(SAVE_ID + save, new List<int>(), delegate(List<int> _ids)
				{
					results[save] = _ids;
					pending--;
					if (pending == 0)
					{
						Read(results);
					}
				});
			}
		}

		private void Read(List<int>[] _results)
		{
			for (int i = 0; i < SAVES; i++)
			{
				if (_results[i] == null || _results[i].Count == 0)
				{
					continue;
				}
				m_used[i] = true;
				int slot;
				if (mg_ti_LevelData.IsDelete(_results[i], out slot))
				{
					if (slot >= 0 && slot < SLOTS)
					{
						m_levels[slot] = null;
					}
					continue;
				}
				int count;
				int index;
				mg_ti_LevelData level;
				if (mg_ti_LevelData.IsPart(_results[i], out count, out index))
				{
					if (index != 0 || i + count > SAVES)
					{
						continue;
					}
					List<List<int>> list = new List<List<int>>();
					for (int j = 0; j < count; j++)
					{
						if (_results[i + j] != null && _results[i + j].Count > 0)
						{
							m_used[i + j] = true;
							list.Add(_results[i + j]);
						}
					}
					i += count - 1;
					level = (list.Count == count) ? mg_ti_LevelData.Decode(list, out slot) : null;
				}
				else
				{
					level = mg_ti_LevelData.Decode(_results[i], out slot);
				}
				if (level != null && slot >= 0 && slot < SLOTS)
				{
					m_levels[slot] = level;
				}
			}
			m_loading = false;
			Loaded = true;
			if (Changed != null)
			{
				Changed();
			}
		}

		public bool Save(int _slot, mg_ti_LevelData _level)
		{
			List<List<int>> parts = _level.EncodeParts(_slot);
			if (!Loaded || SavesLeft < parts.Count)
			{
				return false;
			}
			int num = SAVES - SavesLeft;
			m_levels[_slot] = _level.Clone();
			for (int i = 0; i < parts.Count; i++)
			{
				m_used[num + i] = true;
				ClassicMiniGames.SyncMinigameProgress(SAVE_ID + (num + i), parts[i], null);
			}
			if (Changed != null)
			{
				Changed();
			}
			return true;
		}

		public bool Delete(int _slot)
		{
			if (!Loaded || SavesLeft == 0 || m_levels[_slot] == null)
			{
				return false;
			}
			int num = SAVES - SavesLeft;
			m_used[num] = true;
			m_levels[_slot] = null;
			ClassicMiniGames.SyncMinigameProgress(SAVE_ID + num, mg_ti_LevelData.EncodeDelete(_slot), null);
			if (Changed != null)
			{
				Changed();
			}
			return true;
		}
	}
}
