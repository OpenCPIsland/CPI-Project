using System;
using System.Collections.Generic;

namespace CardJitsu
{
	public class mg_cj_WaterMatch
	{
		public const int FOE = mg_cj_Match.FOE;

		public const int PLAYER = mg_cj_Match.PLAYER;

		public const int SEATS = 2;

		public const int COLUMNS = 5;

		public const int HIDDEN_ROWS = 2;

		public const int MAX_ROWS = 9;

		private const int EMPTY_ROWS = 2;

		private const int FULL_ROWS = 5;

		private const int START_ROW = 1;

		private const int START_AMOUNT = 2;

		private const int ELEMENT_COUNT = 3;

		private static readonly int[] AMOUNTS = new int[20] { 2, 2, 3, 3, 3, 4, 4, 4, 4, 5, 5, 5, 5, 5, 5, 6, 6, 6, 7, 8 };

		private static readonly int[] START_COLUMNS = new int[SEATS] { 3, 1 };

		private readonly mg_cj_Fighter[] m_fighters;

		private readonly List<mg_cj_WaterStack[]> m_rows = new List<mg_cj_WaterStack[]>();

		private readonly mg_cj_WaterStack[] m_stones = new mg_cj_WaterStack[SEATS];

		private readonly bool[] m_fallen = new bool[SEATS];

		private readonly int m_powerValue;

		private readonly int m_powerAmount;

		private readonly Random m_random;

		private int m_rowCount;

		private int m_lastUid;

		public int WinnerSeat
		{
			get;
			private set;
		}

		public bool IsOver
		{
			get
			{
				return WinnerSeat != mg_cj_Rules.TIE;
			}
		}

		public int RowCount
		{
			get
			{
				return m_rows.Count;
			}
		}

		public mg_cj_WaterMatch(mg_cj_Fighter _foe, mg_cj_Fighter _player, int _powerValue, int _powerAmount, Random _random)
		{
			m_fighters = new mg_cj_Fighter[SEATS] { _foe, _player };
			m_powerValue = _powerValue;
			m_powerAmount = _powerAmount;
			m_random = _random;
			WinnerSeat = mg_cj_Rules.TIE;
			for (int i = 0; i < EMPTY_ROWS; i++)
			{
				CreateRow(() => 0);
			}
			CreateRow(() => START_AMOUNT);
			for (int j = 0; j < FULL_ROWS; j++)
			{
				CreateRow(GetRandomAmount);
			}
			for (int k = 0; k < SEATS; k++)
			{
				m_stones[k] = m_rows[START_ROW][START_COLUMNS[k]];
			}
		}

		public mg_cj_Fighter GetFighter(int _seat)
		{
			return m_fighters[_seat];
		}

		public mg_cj_HandCard Draw(int _seat)
		{
			return m_fighters[_seat].Draw(++m_lastUid);
		}

		public void Discard(int _seat, mg_cj_HandCard _card)
		{
			if (m_fighters[_seat].Play(_card))
			{
				m_fighters[_seat].EndRound(false);
			}
		}

		public mg_cj_WaterStack[] GetRow(int _distance)
		{
			return m_rows[m_rows.Count - 1 - _distance];
		}

		public mg_cj_WaterStack GetStone(int _seat)
		{
			return m_stones[_seat];
		}

		public bool HasFallen(int _seat)
		{
			return m_fallen[_seat];
		}

		public int GetDistance(mg_cj_WaterStack _stone)
		{
			return m_rowCount - _stone.Row;
		}

		public bool IsOccupied(mg_cj_WaterStack _stone)
		{
			return Array.IndexOf(m_stones, _stone) >= 0;
		}

		public bool CanReach(int _seat, mg_cj_WaterStack _stone)
		{
			mg_cj_WaterStack stone = m_stones[_seat];
			return stone != null && !IsOver && !IsOccupied(_stone) && IsVisible(_stone) && IsNear(stone, _stone);
		}

		public bool CanThrow(mg_cj_Card _card, mg_cj_WaterStack _stone)
		{
			if (_stone.IsEmpty)
			{
				return false;
			}
			if (_card.Element == _stone.Element)
			{
				return _stone.Amount < mg_cj_WaterStack.MAX_AMOUNT;
			}
			return mg_cj_Rules.Beats(_card.Element, _stone.Element);
		}

		public mg_cj_WaterStack[] AddRow()
		{
			CreateRow(GetRandomAmount);
			if (m_rows.Count <= MAX_ROWS)
			{
				return null;
			}
			mg_cj_WaterStack[] row = m_rows[0];
			m_rows.RemoveAt(0);
			for (int i = 0; i < SEATS; i++)
			{
				if (Array.IndexOf(row, m_stones[i]) >= 0)
				{
					m_stones[i] = null;
					m_fallen[i] = true;
				}
			}
			if (m_fallen[PLAYER] && !IsOver)
			{
				WinnerSeat = FOE;
			}
			return row;
		}

		public List<mg_cj_WaterStack> Throw(int _seat, mg_cj_HandCard _card, mg_cj_WaterStack _stone)
		{
			List<mg_cj_WaterStack> list = new List<mg_cj_WaterStack>();
			if (!CanReach(_seat, _stone) || !CanThrow(_card.Card, _stone))
			{
				return list;
			}
			Discard(_seat, _card);
			Hit(_card.Card, _stone, _card.Card.Value);
			list.Add(_stone);
			if (_card.Card.Value >= m_powerValue)
			{
				foreach (mg_cj_WaterStack[] row in m_rows)
				{
					foreach (mg_cj_WaterStack stone in row)
					{
						if (stone != _stone && IsNear(stone, _stone) && IsVisible(stone) && !IsOccupied(stone) && CanThrow(_card.Card, stone))
						{
							Hit(_card.Card, stone, m_powerAmount);
							list.Add(stone);
						}
					}
				}
			}
			return list;
		}

		public bool Move(int _seat, mg_cj_WaterStack _stone)
		{
			if (!CanReach(_seat, _stone) || !_stone.IsEmpty)
			{
				return false;
			}
			m_stones[_seat] = _stone;
			if (GetDistance(_stone) == HIDDEN_ROWS)
			{
				WinnerSeat = _seat;
			}
			return true;
		}

		private bool IsVisible(mg_cj_WaterStack _stone)
		{
			int distance = GetDistance(_stone);
			return distance >= HIDDEN_ROWS && distance < m_rows.Count;
		}

		private static bool IsNear(mg_cj_WaterStack _first, mg_cj_WaterStack _second)
		{
			return Math.Abs(_first.Row - _second.Row) <= 1 && Math.Abs(_first.Column - _second.Column) <= 1;
		}

		private static void Hit(mg_cj_Card _card, mg_cj_WaterStack _stone, int _amount)
		{
			_stone.Change((_card.Element == _stone.Element) ? _amount : (0 - _amount));
		}

		private int GetRandomAmount()
		{
			return AMOUNTS[m_random.Next(AMOUNTS.Length)];
		}

		private void CreateRow(Func<int> _getAmount)
		{
			m_rowCount++;
			mg_cj_WaterStack[] array = new mg_cj_WaterStack[COLUMNS];
			for (int i = 0; i < COLUMNS; i++)
			{
				array[i] = new mg_cj_WaterStack(m_rowCount, i, (mg_cj_EElement)m_random.Next(ELEMENT_COUNT), _getAmount());
			}
			m_rows.Add(array);
		}
	}
}
