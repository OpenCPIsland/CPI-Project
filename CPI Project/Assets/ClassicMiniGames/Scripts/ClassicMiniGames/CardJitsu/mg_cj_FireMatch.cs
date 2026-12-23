using System;

namespace CardJitsu
{
	public class mg_cj_FireMatch
	{
		public const int FOE = mg_cj_Match.FOE;

		public const int PLAYER = mg_cj_Match.PLAYER;

		public const int SEATS = 2;

		public const int SPIN_MAX = 6;

		private readonly mg_cj_Fighter[] m_fighters;

		private readonly mg_cj_EFireSpace[] m_board;

		private readonly int[] m_energy = new int[SEATS];

		private readonly int[] m_spaces = new int[SEATS];

		private readonly mg_cj_EFireResult[] m_results = new mg_cj_EFireResult[SEATS];

		private readonly Random m_random;

		private int m_lastUid;

		public int ActiveSeat
		{
			get;
			private set;
		}

		public int SpinAmount
		{
			get;
			private set;
		}

		public bool IsDuel
		{
			get;
			private set;
		}

		public bool NeedsElement
		{
			get;
			private set;
		}

		public mg_cj_EElement Element
		{
			get;
			private set;
		}

		public int Forward
		{
			get
			{
				return Wrap(m_spaces[ActiveSeat] + SpinAmount);
			}
		}

		public int Backward
		{
			get
			{
				return Wrap(m_spaces[ActiveSeat] - SpinAmount);
			}
		}

		public int WinnerSeat
		{
			get
			{
				return (m_energy[FOE] <= 0) ? PLAYER : ((m_energy[PLAYER] <= 0) ? FOE : mg_cj_Rules.TIE);
			}
		}

		public bool IsOver
		{
			get
			{
				return WinnerSeat != mg_cj_Rules.TIE;
			}
		}

		public mg_cj_FireMatch(mg_cj_Fighter _foe, mg_cj_Fighter _player, mg_cj_EFireSpace[] _board, int _energy, Random _random)
		{
			m_fighters = new mg_cj_Fighter[SEATS] { _foe, _player };
			m_board = _board;
			m_random = _random;
			for (int i = 0; i < SEATS; i++)
			{
				m_energy[i] = _energy;
			}
			m_spaces[FOE] = _board.Length / 2;
			ActiveSeat = _random.Next(SEATS);
		}

		public mg_cj_Fighter GetFighter(int _seat)
		{
			return m_fighters[_seat];
		}

		public int GetEnergy(int _seat)
		{
			return m_energy[_seat];
		}

		public int GetSpace(int _seat)
		{
			return m_spaces[_seat];
		}

		public mg_cj_EFireSpace GetSpaceType(int _space)
		{
			return m_board[_space];
		}

		public mg_cj_EFireResult GetResult(int _seat)
		{
			return m_results[_seat];
		}

		public bool IsDuelSpace(int _space)
		{
			return m_spaces[1 - ActiveSeat] == _space || m_board[_space] == mg_cj_EFireSpace.CARD_JITSU;
		}

		public mg_cj_HandCard Draw(int _seat)
		{
			return m_fighters[_seat].Draw(++m_lastUid);
		}

		public void Spin()
		{
			SpinAmount = m_random.Next(SPIN_MAX) + 1;
		}

		public void Move(int _space)
		{
			IsDuel = IsDuelSpace(_space);
			NeedsElement = !IsDuel && m_board[_space] == mg_cj_EFireSpace.CHOOSE;
			m_spaces[ActiveSeat] = _space;
			if (!IsDuel && !NeedsElement)
			{
				Element = (mg_cj_EElement)m_board[_space];
			}
		}

		public void ChooseElement(mg_cj_EElement _element)
		{
			Element = _element;
			NeedsElement = false;
		}

		public bool HasElement(int _seat, mg_cj_EElement _element)
		{
			return m_fighters[_seat].Hand.Exists((mg_cj_HandCard card) => card.Card.Element == _element);
		}

		public bool CanPlay(int _seat, mg_cj_HandCard _card)
		{
			return IsDuel || _card.Card.Element == Element || !HasElement(_seat, Element);
		}

		public int GetWinner(mg_cj_Card _foe, mg_cj_Card _player)
		{
			if (IsDuel)
			{
				int winner = mg_cj_Rules.GetWinner(_foe.Element, _foe.Value, _player.Element, _player.Value);
				return (winner == mg_cj_Rules.TIE) ? winner : ((winner == 0) ? FOE : PLAYER);
			}
			int num = (_foe.Element == Element) ? _foe.Value : 0;
			int num2 = (_player.Element == Element) ? _player.Value : 0;
			return (num == num2) ? mg_cj_Rules.TIE : ((num > num2) ? FOE : PLAYER);
		}

		public int Judge()
		{
			int winner = GetWinner(m_fighters[FOE].Pick.Card, m_fighters[PLAYER].Pick.Card);
			bool flag = !IsDuel && Array.TrueForAll(m_fighters, (mg_cj_Fighter fighter) => fighter.Pick.Card.Element != Element);
			for (int i = 0; i < SEATS; i++)
			{
				if (flag)
				{
					m_results[i] = mg_cj_EFireResult.LOSE;
					m_energy[i]--;
				}
				else if (winner == mg_cj_Rules.TIE)
				{
					m_results[i] = mg_cj_EFireResult.TIE;
				}
				else if (winner != i)
				{
					m_results[i] = mg_cj_EFireResult.LOSE;
					m_energy[i]--;
				}
				else
				{
					m_results[i] = IsDuel ? mg_cj_EFireResult.WIN_ENERGY : mg_cj_EFireResult.WIN;
					m_energy[i] += IsDuel ? 1 : 0;
				}
			}
			if (IsDuel && winner != mg_cj_Rules.TIE)
			{
				Element = m_fighters[winner].Pick.Card.Element;
			}
			foreach (mg_cj_Fighter fighter in m_fighters)
			{
				fighter.EndRound(false);
			}
			return winner;
		}

		public void EndTurn()
		{
			ActiveSeat = 1 - ActiveSeat;
		}

		private int Wrap(int _space)
		{
			return (_space + m_board.Length) % m_board.Length;
		}
	}
}
