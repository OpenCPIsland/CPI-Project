using System;
using System.Collections.Generic;

namespace CardJitsu
{
	public class mg_cj_Sensei : mg_cj_IOpponent
	{
		private const int DECK_SIZE = 40;

		private const double COMPLETE_BONUS = 4.0;

		private const double PROGRESS_BONUS = 0.5;

		private const double THREAT_WEIGHT = 5.0;

		private const double VALUE_RANGE = 12.0;

		private const int COLOR_COUNT = 6;

		private const int ELEMENT_COUNT = 3;

		private readonly mg_cj_Config.Skill m_skill;

		private readonly Random m_random;

		private mg_cj_Fighter m_self;

		private mg_cj_Fighter m_foe;

		private mg_cj_HandCard m_pick;

		public mg_cj_Sensei(mg_cj_Config.Skill _skill, Random _random)
		{
			m_skill = _skill;
			m_random = _random;
		}

		public List<mg_cj_Card> CreateDeck(mg_cj_Card[] _cards)
		{
			List<mg_cj_Card>[] array = new List<mg_cj_Card>[ELEMENT_COUNT];
			List<mg_cj_Card>[] array2 = new List<mg_cj_Card>[ELEMENT_COUNT];
			for (int i = 0; i < ELEMENT_COUNT; i++)
			{
				array[i] = new List<mg_cj_Card>();
				array2[i] = new List<mg_cj_Card>();
			}
			foreach (mg_cj_Card card in _cards)
			{
				if (card.IsPower)
				{
					array2[(int)card.Element].Add(card);
				}
				else if (card.Value <= m_skill.MaxCardValue)
				{
					array[(int)card.Element].Add(card);
				}
			}
			List<mg_cj_Card> list = new List<mg_cj_Card>();
			for (int j = 0; j < DECK_SIZE; j++)
			{
				int num = j % ELEMENT_COUNT;
				List<mg_cj_Card> list2 = (array2[num].Count > 0 && m_random.NextDouble() < m_skill.PowerCardChance) ? array2[num] : array[num];
				if (list2.Count > 0)
				{
					int index = m_random.Next(list2.Count);
					list.Add(list2[index]);
					list2.RemoveAt(index);
				}
			}
			return list;
		}

		public void BeginTurn(mg_cj_Fighter _self, mg_cj_Fighter _foe)
		{
			m_self = _self;
			m_foe = _foe;
			m_pick = null;
		}

		public void OnFoePicked(mg_cj_HandCard _card)
		{
			double num = m_random.NextDouble();
			if (num < m_skill.ReadChance)
			{
				m_pick = Best((mg_cj_HandCard card) => ScoreAgainst(card.Card, _card.Card));
			}
			else if (num < m_skill.ReadChance + (1.0 - m_skill.ReadChance) * m_skill.ThinkChance)
			{
				m_pick = Best((mg_cj_HandCard card) => ScoreBlind(card.Card));
			}
			else
			{
				m_pick = m_self.Hand[m_random.Next(m_self.Hand.Count)];
			}
		}

		public bool TryGetPick(out mg_cj_HandCard _pick)
		{
			_pick = m_pick;
			return m_pick != null;
		}

		private mg_cj_HandCard Best(Func<mg_cj_HandCard, double> _score)
		{
			mg_cj_HandCard result = null;
			double num = double.NegativeInfinity;
			foreach (mg_cj_HandCard card in m_self.Hand)
			{
				double num2 = _score(card) + m_random.NextDouble() * 0.01;
				if (num2 > num)
				{
					num = num2;
					result = card;
				}
			}
			return result;
		}

		private double ScoreAgainst(mg_cj_Card _mine, mg_cj_Card _theirs)
		{
			int winner = mg_cj_Rules.GetWinner(_mine, _theirs);
			if (winner == mg_cj_Rules.TIE)
			{
				return 0.0;
			}
			return (winner == 0) ? WinGain(_mine) : (0.0 - 1.0 - _mine.Value / VALUE_RANGE);
		}

		private double ScoreBlind(mg_cj_Card _mine)
		{
			double num = 0.0;
			for (int i = 0; i < ELEMENT_COUNT; i++)
			{
				mg_cj_EElement element = (mg_cj_EElement)i;
				double num2 = Threat(element);
				double num3 = 1.0 + num2;
				double num4 = (element == _mine.Element) ? Math.Min(1.0, _mine.Value / VALUE_RANGE) : (mg_cj_Rules.Beats(_mine.Element, element) ? 1.0 : 0.0);
				num += num3 * (num4 * WinGain(_mine) - (1.0 - num4) * (1.0 + THREAT_WEIGHT * num2));
			}
			return num;
		}

		private double WinGain(mg_cj_Card _card)
		{
			if (mg_cj_Rules.Completes(m_self.Won, _card.Element, _card.Color))
			{
				return 1.0 + COMPLETE_BONUS;
			}
			double num = 1.0;
			foreach (mg_cj_HandCard card in m_self.Won)
			{
				if (card.Card.Color == _card.Color)
				{
					num -= PROGRESS_BONUS * 0.5;
				}
			}
			return Math.Max(0.25, num);
		}

		private double Threat(mg_cj_EElement _element)
		{
			int num = 0;
			for (int i = 0; i < COLOR_COUNT; i++)
			{
				if (mg_cj_Rules.Completes(m_foe.Won, _element, (mg_cj_EColor)i))
				{
					num++;
				}
			}
			return (double)num / COLOR_COUNT;
		}
	}
}
