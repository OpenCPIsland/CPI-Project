using System;
using System.Collections.Generic;

namespace CardJitsu
{
	public class mg_cj_WaterSensei
	{
		private const double JITTER = 0.25;

		private const double HURRY = 0.6;

		private const int HURRY_DISTANCE = mg_cj_WaterMatch.MAX_ROWS - 2;

		private readonly mg_cj_WaterMatch m_match;

		private readonly mg_cj_Config.Skill m_skill;

		private readonly float m_seconds;

		private readonly Random m_random;

		private readonly int m_seat;

		private float m_time;

		public mg_cj_WaterStack Target
		{
			get;
			private set;
		}

		public mg_cj_HandCard Card
		{
			get;
			private set;
		}

		public mg_cj_WaterSensei(mg_cj_WaterMatch _match, mg_cj_Config.Skill _skill, float _seconds, Random _random, int _seat)
		{
			m_match = _match;
			m_skill = _skill;
			m_seconds = _seconds;
			m_random = _random;
			m_seat = _seat;
			Wait();
		}

		public bool Tick(float _deltaTime, int _handSize)
		{
			if (m_match.IsOver || m_match.GetStone(m_seat) == null)
			{
				return false;
			}
			m_time -= _deltaTime;
			if (m_time > 0f)
			{
				return false;
			}
			while (m_match.GetFighter(m_seat).Hand.Count < _handSize && m_match.Draw(m_seat) != null)
			{
			}
			Choose();
			Wait();
			return Target != null;
		}

		private void Wait()
		{
			mg_cj_WaterStack stone = m_match.GetStone(m_seat);
			double num = m_seconds * (1.0 + (m_random.NextDouble() * 2.0 - 1.0) * JITTER);
			m_time = (float)((stone != null && m_match.GetDistance(stone) >= HURRY_DISTANCE) ? (num * HURRY) : num);
		}

		private void Choose()
		{
			Target = null;
			Card = null;
			List<mg_cj_WaterStack> list = GetNext(m_match.GetStone(m_seat));
			if (list.Count == 0)
			{
				return;
			}
			List<mg_cj_HandCard> hand = m_match.GetFighter(m_seat).Hand;
			if (m_random.NextDouble() < m_skill.MistakeChance)
			{
				Target = list[m_random.Next(list.Count)];
				Card = Target.IsEmpty ? null : hand[m_random.Next(hand.Count)];
				return;
			}
			List<mg_cj_WaterStack> list2 = list.FindAll((mg_cj_WaterStack stone) => stone.IsEmpty);
			if (list2.Count > 0)
			{
				Target = Pick(list2, GetEffort);
				return;
			}
			double num = double.PositiveInfinity;
			bool flag = m_random.NextDouble() < m_skill.ThinkChance;
			foreach (mg_cj_WaterStack stone2 in list)
			{
				foreach (mg_cj_HandCard card in hand)
				{
					if (card.Card.Element == stone2.Element || !m_match.CanThrow(card.Card, stone2))
					{
						continue;
					}
					double num2 = flag ? (Math.Max(0, stone2.Amount - card.Card.Value) * 10.0 + GetEffort(stone2) + card.Card.Value * 0.1) : m_random.NextDouble();
					if (num2 < num)
					{
						num = num2;
						Target = stone2;
						Card = card;
					}
				}
			}
			if (Target == null)
			{
				m_match.Discard(m_seat, hand[m_random.Next(hand.Count)]);
			}
		}

		private List<mg_cj_WaterStack> GetNext(mg_cj_WaterStack _stone)
		{
			List<mg_cj_WaterStack> list = new List<mg_cj_WaterStack>();
			foreach (mg_cj_WaterStack stone in m_match.GetRow(m_match.GetDistance(_stone) - 1))
			{
				if (Math.Abs(stone.Column - _stone.Column) <= 1 && !m_match.IsOccupied(stone))
				{
					list.Add(stone);
				}
			}
			return list;
		}

		private double GetEffort(mg_cj_WaterStack _stone)
		{
			if (m_match.GetDistance(_stone) <= mg_cj_WaterMatch.HIDDEN_ROWS)
			{
				return 0.0;
			}
			double num = double.PositiveInfinity;
			foreach (mg_cj_WaterStack stone in GetNext(_stone))
			{
				num = Math.Min(num, stone.Amount);
			}
			return num;
		}

		private mg_cj_WaterStack Pick(List<mg_cj_WaterStack> _stones, Func<mg_cj_WaterStack, double> _effort)
		{
			if (m_random.NextDouble() >= m_skill.ThinkChance)
			{
				return _stones[m_random.Next(_stones.Count)];
			}
			mg_cj_WaterStack result = _stones[0];
			foreach (mg_cj_WaterStack stone in _stones)
			{
				if (_effort(stone) < _effort(result))
				{
					result = stone;
				}
			}
			return result;
		}
	}
}
