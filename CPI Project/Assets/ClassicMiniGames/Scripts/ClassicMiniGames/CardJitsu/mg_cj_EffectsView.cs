using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CardJitsu
{
	public class mg_cj_EffectsView : MonoBehaviour
	{
		private class Token
		{
			public mg_cj_Effect Effect;

			public mg_cj_PowerIcon Icon;

			public List<Token> Slot;

			public bool Used;
		}

		private const float MOVE_TIME = 1f;

		private const float ARRANGE_TIME = 0.25f;

		private const float DISCARD_TIME = 0.5f;

		private const float END_TIME = 1f;

		private const int CENTER = 2;

		public mg_cj_PowerIcon IconPrefab;

		public Vector2[] TopPositions;

		public Vector2[] PickPositions;

		public float Spacing;

		private readonly List<Token> m_tokens = new List<Token>();

		private readonly List<mg_cj_PowerIcon> m_icons = new List<mg_cj_PowerIcon>();

		private List<Token>[] m_top;

		private List<Token>[] m_picks;

		public void Clear()
		{
			foreach (mg_cj_PowerIcon icon in m_icons)
			{
				Object.Destroy(icon.gameObject);
			}
			m_icons.Clear();
			m_tokens.Clear();
			m_top = CreateSlots(TopPositions.Length);
			m_picks = CreateSlots(PickPositions.Length);
		}

		public void Tick(float _deltaTime)
		{
			for (int num = m_icons.Count - 1; num >= 0; num--)
			{
				m_icons[num].Tick(_deltaTime);
				if (m_icons[num].IsGone)
				{
					Object.Destroy(m_icons[num].gameObject);
					m_icons.RemoveAt(num);
				}
			}
		}

		public IEnumerator PlayBefore(List<mg_cj_Effect> _effects, int _winner, bool _sameElement)
		{
			List<Token> old = new List<Token>(m_tokens);
			foreach (Token token in old)
			{
				if (mg_cj_Powers.IsBlock(token.Effect.Power))
				{
					Remove(token);
				}
			}
			bool any = false;
			foreach (mg_cj_Effect effect in _effects)
			{
				if (effect.Power == mg_cj_EPower.LOW_WINS_TIES)
				{
					any = true;
					bool merge = m_tokens.Exists((Token other) => other.Effect.Power == mg_cj_EPower.LOW_WINS_TIES && !old.Contains(other));
					Token token2 = Create(effect);
					Move(token2, m_top[CENTER]);
					yield return MOVE_TIME;
					if (merge)
					{
						Remove(token2);
					}
				}
			}
			foreach (mg_cj_Effect effect2 in _effects)
			{
				if (mg_cj_Powers.IsChange(effect2.Power))
				{
					any = true;
					Token token3 = Create(effect2);
					token3.Used = true;
					Move(token3, m_picks[effect2.Receiver]);
					yield return MOVE_TIME;
				}
			}
			foreach (Token token4 in old)
			{
				if (mg_cj_Powers.IsBonus(token4.Effect.Power))
				{
					any = true;
					token4.Used = true;
					Move(token4, m_picks[token4.Effect.Receiver]);
					yield return MOVE_TIME;
				}
			}
			foreach (Token token5 in old)
			{
				if (token5.Effect.Power == mg_cj_EPower.LOW_WINS_TIES)
				{
					any = true;
					if (_sameElement && _winner != mg_cj_Rules.TIE)
					{
						token5.Used = true;
						Move(token5, m_picks[_winner]);
					}
					else
					{
						m_tokens.Remove(token5);
						token5.Slot.Remove(token5);
						token5.Icon.Explode();
						Arrange();
					}
					yield return MOVE_TIME;
				}
			}
			if (any)
			{
				yield return END_TIME;
			}
			foreach (Token token6 in new List<Token>(m_tokens))
			{
				if (token6.Used)
				{
					Remove(token6);
				}
			}
		}

		public IEnumerator PlayAfter(List<mg_cj_Effect> _effects, System.Action<mg_cj_Effect> _onDiscard)
		{
			foreach (mg_cj_Effect effect in _effects)
			{
				if (mg_cj_Powers.WorksWhenPlayed(effect.Power))
				{
					continue;
				}
				Token token = Create(effect);
				Move(token, m_top[effect.Receiver]);
				yield return MOVE_TIME;
				if (mg_cj_Powers.IsDiscard(effect.Power))
				{
					_onDiscard(effect);
					yield return DISCARD_TIME;
					Remove(token);
				}
			}
		}

		private static List<Token>[] CreateSlots(int _count)
		{
			List<Token>[] array = new List<Token>[_count];
			for (int i = 0; i < _count; i++)
			{
				array[i] = new List<Token>();
			}
			return array;
		}

		private Token Create(mg_cj_Effect _effect)
		{
			Token token = new Token();
			token.Effect = _effect;
			token.Slot = m_picks[_effect.Owner];
			token.Icon = Object.Instantiate(IconPrefab, base.transform, false);
			token.Icon.Show(_effect.Power, PickPositions[_effect.Owner] + new Vector2(0f, (0f - Spacing) * token.Slot.Count));
			token.Slot.Add(token);
			m_tokens.Add(token);
			m_icons.Add(token.Icon);
			return token;
		}

		private void Move(Token _token, List<Token> _slot)
		{
			_token.Slot.Remove(_token);
			_token.Slot = _slot;
			_slot.Add(_token);
			Arrange();
			_token.Icon.MoveTo(GetPosition(_token), MOVE_TIME);
		}

		private void Remove(Token _token)
		{
			m_tokens.Remove(_token);
			_token.Slot.Remove(_token);
			m_icons.Remove(_token.Icon);
			Object.Destroy(_token.Icon.gameObject);
			Arrange();
		}

		private void Arrange()
		{
			foreach (Token token in m_tokens)
			{
				token.Icon.MoveTo(GetPosition(token), ARRANGE_TIME);
			}
		}

		private Vector2 GetPosition(Token _token)
		{
			int num = System.Array.IndexOf(m_top, _token.Slot);
			float y = Spacing * _token.Slot.IndexOf(_token);
			if (num >= 0)
			{
				return TopPositions[num] + new Vector2(0f, y);
			}
			return PickPositions[System.Array.IndexOf(m_picks, _token.Slot)] - new Vector2(0f, y);
		}
	}
}
