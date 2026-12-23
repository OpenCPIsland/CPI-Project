using System;
using System.Collections.Generic;
using ClubPenguin.Classic;

namespace PuffleLaunch
{
	public class mg_pl_SaveArea
	{
		private const int MAX_NUMBERS = 240;

		private readonly string m_id;

		private readonly Action<List<int>> m_received;

		private readonly HashSet<int> m_numbers = new HashSet<int>();

		private readonly List<int> m_waiting = new List<int>();

		private int m_block = 1;

		private int m_blockSize;

		public bool IsLoaded
		{
			get;
			private set;
		}

		private string BlockId
		{
			get
			{
				return (m_block == 1) ? m_id : (m_id + "_" + m_block);
			}
		}

		public mg_pl_SaveArea(string _id, Action<List<int>> _received)
		{
			m_id = _id;
			m_received = _received;
		}

		public void Load()
		{
			ClassicMiniGames.SyncMinigameProgress(BlockId, new List<int>(), OnLoaded);
		}

		private void OnLoaded(List<int> _numbers)
		{
			if (_numbers != null)
			{
				Receive(_numbers);
				if (m_blockSize >= MAX_NUMBERS)
				{
					NextBlock();
					Load();
					return;
				}
			}
			IsLoaded = true;
			m_received(_numbers ?? new List<int>());
			Send();
		}

		private void NextBlock()
		{
			m_block++;
			m_blockSize = 0;
		}

		private void Receive(List<int> _numbers)
		{
			m_blockSize = Math.Max(m_blockSize, _numbers.Count);
			m_numbers.UnionWith(_numbers);
			m_received(_numbers);
		}

		public void Save(List<int> _numbers)
		{
			foreach (int number in _numbers)
			{
				if (m_numbers.Add(number))
				{
					m_waiting.Add(number);
				}
			}
			Send();
		}

		private void Send()
		{
			if (!IsLoaded || m_waiting.Count == 0)
			{
				return;
			}
			if (m_blockSize >= MAX_NUMBERS)
			{
				NextBlock();
			}
			List<int> numbers = new List<int>(m_waiting);
			string block = BlockId;
			m_waiting.Clear();
			m_blockSize += numbers.Count;
			ClassicMiniGames.SyncMinigameProgress(block, numbers, delegate(List<int> _saved)
			{
				if (_saved == null)
				{
					m_waiting.AddRange(numbers);
				}
				else if (block == BlockId)
				{
					Receive(_saved);
				}
			});
		}
	}
}
