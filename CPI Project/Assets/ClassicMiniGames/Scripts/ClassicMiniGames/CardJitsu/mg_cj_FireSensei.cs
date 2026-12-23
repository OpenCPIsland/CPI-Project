using System;
using System.Collections.Generic;

namespace CardJitsu
{
	public class mg_cj_FireSensei
	{
		private const double VALUE_RANGE = 12.0;

		private const double AVERAGE_VALUE = 6.0;

		private const int ELEMENT_COUNT = 3;

		private readonly mg_cj_Config.Skill m_skill;

		private readonly Random m_random;

		private readonly int m_seat;

		private mg_cj_FireMatch m_match;

		public mg_cj_FireSensei(mg_cj_Config.Skill _skill, Random _random, int _seat)
		{
			m_skill = _skill;
			m_random = _random;
			m_seat = _seat;
		}

		public void Begin(mg_cj_FireMatch _match)
		{
			m_match = _match;
		}

		public int ChooseSpace()
		{
			double num = Score(m_match.Forward) - Score(m_match.Backward);
			bool flag = (num == 0.0 || m_random.NextDouble() >= m_skill.ThinkChance) ? (m_random.Next(2) == 0) : (num > 0.0);
			return flag ? m_match.Forward : m_match.Backward;
		}

		public mg_cj_EElement ChooseElement()
		{
			return (m_random.NextDouble() < m_skill.ThinkChance) ? BestElement() : (mg_cj_EElement)m_random.Next(ELEMENT_COUNT);
		}

		public mg_cj_HandCard ChooseCard(mg_cj_HandCard _foe)
		{
			List<mg_cj_HandCard> list = m_match.GetFighter(m_seat).Hand.FindAll((mg_cj_HandCard card) => m_match.CanPlay(m_seat, card));
			list.Sort((mg_cj_HandCard a, mg_cj_HandCard b) => a.Card.Value.CompareTo(b.Card.Value));
			if (m_random.NextDouble() < m_skill.MistakeChance)
			{
				List<mg_cj_HandCard> list2 = list.FindAll((mg_cj_HandCard card) => GetWinner(card, _foe) == 1 - m_seat);
				if (list2.Count > 0)
				{
					return list2[m_random.Next(list2.Count)];
				}
			}
			double num = m_random.NextDouble();
			if (num < m_skill.ReadChance)
			{
				return list.Find((mg_cj_HandCard card) => GetWinner(card, _foe) == m_seat) ?? list[0];
			}
			if (num < m_skill.ReadChance + (1.0 - m_skill.ReadChance) * m_skill.ThinkChance)
			{
				return list[list.Count - 1];
			}
			return list[m_random.Next(list.Count)];
		}

		private int GetWinner(mg_cj_HandCard _mine, mg_cj_HandCard _theirs)
		{
			return (m_seat == mg_cj_FireMatch.FOE) ? m_match.GetWinner(_mine.Card, _theirs.Card) : m_match.GetWinner(_theirs.Card, _mine.Card);
		}

		private double Score(int _space)
		{
			if (m_match.IsDuelSpace(_space))
			{
				double num = 0.0;
				foreach (mg_cj_HandCard card in m_match.GetFighter(m_seat).Hand)
				{
					num += card.Card.Value - AVERAGE_VALUE;
				}
				return num / m_match.GetFighter(m_seat).Hand.Count / VALUE_RANGE;
			}
			mg_cj_EFireSpace spaceType = m_match.GetSpaceType(_space);
			return Score((spaceType == mg_cj_EFireSpace.CHOOSE) ? BestElement() : ((mg_cj_EElement)spaceType));
		}

		private double Score(mg_cj_EElement _element)
		{
			double num = 0.0;
			foreach (mg_cj_HandCard card in m_match.GetFighter(m_seat).Hand)
			{
				if (card.Card.Element == _element)
				{
					num = Math.Max(num, card.Card.Value);
				}
			}
			return (num - AVERAGE_VALUE) / VALUE_RANGE;
		}

		private mg_cj_EElement BestElement()
		{
			mg_cj_EElement result = mg_cj_EElement.FIRE;
			for (int i = 1; i < ELEMENT_COUNT; i++)
			{
				if (Score((mg_cj_EElement)i) > Score(result))
				{
					result = (mg_cj_EElement)i;
				}
			}
			return result;
		}
	}
}
