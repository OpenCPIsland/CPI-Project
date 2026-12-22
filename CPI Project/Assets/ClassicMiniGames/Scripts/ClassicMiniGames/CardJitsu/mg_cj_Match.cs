using System.Collections.Generic;

namespace CardJitsu
{
	public class mg_cj_Match
	{
		public const int FOE = 0;

		public const int PLAYER = 1;

		private readonly mg_cj_Fighter[] m_fighters;

		private int m_lastUid;

		public int WinnerSeat
		{
			get;
			private set;
		}

		public List<mg_cj_HandCard> WinningSet
		{
			get;
			private set;
		}

		public bool IsOver
		{
			get
			{
				return WinningSet != null;
			}
		}

		public mg_cj_Match(mg_cj_Fighter _foe, mg_cj_Fighter _player)
		{
			m_fighters = new mg_cj_Fighter[2] { _foe, _player };
			WinnerSeat = mg_cj_Rules.TIE;
		}

		public mg_cj_Fighter GetFighter(int _seat)
		{
			return m_fighters[_seat];
		}

		public List<mg_cj_HandCard> Deal(int _seat, int _handSize)
		{
			List<mg_cj_HandCard> list = new List<mg_cj_HandCard>();
			mg_cj_Fighter fighter = m_fighters[_seat];
			while (fighter.Hand.Count < _handSize)
			{
				mg_cj_HandCard handCard = fighter.Draw(++m_lastUid);
				if (handCard == null)
				{
					break;
				}
				list.Add(handCard);
			}
			return list;
		}

		public int Judge()
		{
			int winner = mg_cj_Rules.GetWinner(m_fighters[0].Pick.Card, m_fighters[1].Pick.Card);
			for (int i = 0; i < m_fighters.Length; i++)
			{
				m_fighters[i].EndRound(i == winner);
			}
			if (winner != mg_cj_Rules.TIE)
			{
				WinningSet = mg_cj_Rules.FindWinningSet(m_fighters[winner].Won);
				if (WinningSet != null)
				{
					WinnerSeat = winner;
				}
			}
			return winner;
		}
	}
}
