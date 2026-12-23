using System.Collections.Generic;

namespace CardJitsu
{
	public class mg_cj_Match
	{
		public const int FOE = 0;

		public const int PLAYER = 1;

		private readonly mg_cj_Fighter[] m_fighters;

		private readonly int[] m_bonus = new int[2];

		private readonly int[] m_blocked = new int[2] { mg_cj_Powers.NOTHING, mg_cj_Powers.NOTHING };

		private int m_lastUid;

		public readonly List<mg_cj_Effect> Effects = new List<mg_cj_Effect>();

		public bool IsLowWinning
		{
			get;
			private set;
		}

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

		public int GetWinner(mg_cj_Card _foe, mg_cj_Card _player)
		{
			mg_cj_EElement element = mg_cj_Powers.Change(_foe.Power, _player.Element);
			mg_cj_EElement element2 = mg_cj_Powers.Change(_player.Power, _foe.Element);
			int num = _foe.Value + m_bonus[FOE];
			int num2 = _player.Value + m_bonus[PLAYER];
			return IsLowWinning ? mg_cj_Rules.GetWinner(element2, num2, element, num) : mg_cj_Rules.GetWinner(element2, num, element, num2);
		}

		public int GetBonus(int _seat)
		{
			return m_bonus[_seat];
		}

		public bool CanPlay(int _seat, mg_cj_HandCard _card)
		{
			return m_blocked[_seat] != (int)_card.Card.Element;
		}

		public bool HasMove(int _seat)
		{
			return m_fighters[_seat].Hand.Exists((mg_cj_HandCard card) => CanPlay(_seat, card));
		}

		public void Forfeit(int _seat)
		{
			WinnerSeat = 1 - _seat;
			WinningSet = new List<mg_cj_HandCard>();
		}

		public int Judge()
		{
			mg_cj_Card[] cards = new mg_cj_Card[2] { m_fighters[FOE].Pick.Card, m_fighters[PLAYER].Pick.Card };
			int winner = GetWinner(cards[FOE], cards[PLAYER]);
			IsLowWinning = false;
			for (int i = 0; i < m_fighters.Length; i++)
			{
				m_fighters[i].EndRound(i == winner);
				m_bonus[i] = 0;
				m_blocked[i] = mg_cj_Powers.NOTHING;
			}
			if (winner != mg_cj_Rules.TIE)
			{
				WinningSet = mg_cj_Rules.FindWinningSet(m_fighters[winner].Won);
				if (WinningSet != null)
				{
					WinnerSeat = winner;
				}
			}
			Effects.Clear();
			for (int j = 0; j < cards.Length; j++)
			{
				if (cards[j].IsPower && (j == winner || mg_cj_Powers.WorksWhenPlayed(cards[j].Power)))
				{
					Apply(cards[j].Power, j);
				}
			}
			return winner;
		}

		private void Apply(mg_cj_EPower _power, int _owner)
		{
			int num = (_power == mg_cj_EPower.RAISE_OWN_CARD) ? _owner : (1 - _owner);
			mg_cj_Effect effect = new mg_cj_Effect(_power, _owner, num);
			if (_power == mg_cj_EPower.LOW_WINS_TIES)
			{
				IsLowWinning = true;
			}
			else if (mg_cj_Powers.IsBonus(_power))
			{
				m_bonus[num] += (_power == mg_cj_EPower.RAISE_OWN_CARD) ? mg_cj_Powers.BONUS : (-mg_cj_Powers.BONUS);
			}
			else if (mg_cj_Powers.IsBlock(_power))
			{
				m_blocked[num] = mg_cj_Powers.GetBlocked(_power);
			}
			else if (mg_cj_Powers.IsDiscard(_power))
			{
				effect.Discarded = mg_cj_Powers.FindDiscard(_power, m_fighters[num]);
				m_fighters[num].Won.Remove(effect.Discarded);
			}
			Effects.Add(effect);
		}
	}
}
