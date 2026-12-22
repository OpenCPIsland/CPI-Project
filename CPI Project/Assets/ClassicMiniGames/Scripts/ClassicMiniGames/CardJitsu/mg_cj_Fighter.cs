using System.Collections.Generic;

namespace CardJitsu
{
	public class mg_cj_Fighter
	{
		private readonly List<mg_cj_Card> m_drawPile;

		private readonly List<mg_cj_Card> m_usedPile = new List<mg_cj_Card>();

		private readonly System.Random m_random;

		public readonly List<mg_cj_HandCard> Hand = new List<mg_cj_HandCard>();

		public readonly List<mg_cj_HandCard> Won = new List<mg_cj_HandCard>();

		public mg_cj_HandCard Pick
		{
			get;
			private set;
		}

		public mg_cj_Fighter(IEnumerable<mg_cj_Card> _deck, System.Random _random)
		{
			m_drawPile = new List<mg_cj_Card>(_deck);
			m_random = _random;
		}

		public mg_cj_HandCard Draw(int _uid)
		{
			if (m_drawPile.Count == 0)
			{
				m_drawPile.AddRange(m_usedPile);
				m_usedPile.Clear();
			}
			if (m_drawPile.Count == 0)
			{
				return null;
			}
			int index = m_random.Next(m_drawPile.Count);
			mg_cj_HandCard handCard = new mg_cj_HandCard(_uid, m_drawPile[index]);
			m_drawPile.RemoveAt(index);
			Hand.Add(handCard);
			return handCard;
		}

		public bool Play(mg_cj_HandCard _card)
		{
			if (Pick != null || !Hand.Remove(_card))
			{
				return false;
			}
			Pick = _card;
			m_usedPile.Add(_card.Card);
			return true;
		}

		public void EndRound(bool _won)
		{
			if (_won)
			{
				Won.Add(Pick);
			}
			Pick = null;
		}
	}
}
