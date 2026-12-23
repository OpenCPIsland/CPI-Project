using System;
using System.Collections.Generic;
using UnityEngine;

namespace CardJitsu
{
	public class mg_cj_WaterHand : MonoBehaviour
	{
		public mg_cj_CardView CardPrefab;

		public RectTransform CardLayer;

		public float Spacing = 128f;

		public float EndX = 896f;

		public float CardScale = 0.45f;

		public float SelectedHeight = 10f;

		public int StartCards = 5;

		private readonly List<mg_cj_CardView> m_cards = new List<mg_cj_CardView>();

		private Func<mg_cj_HandCard> m_draw;

		private Action<mg_cj_HandCard> m_discard;

		private float m_seconds;

		private float m_shift;

		private bool m_enabled;

		private mg_cj_CardView m_selected;

		public event Action<mg_cj_HandCard> Selected;

		public event Action Lost;

		public mg_cj_HandCard Card
		{
			get
			{
				return (m_selected != null) ? m_selected.Card : null;
			}
		}

		public void Begin(Func<mg_cj_HandCard> _draw, Action<mg_cj_HandCard> _discard, float _seconds)
		{
			m_draw = _draw;
			m_discard = _discard;
			m_seconds = _seconds;
			for (int i = 0; i < StartCards; i++)
			{
				AddCard();
			}
			Place();
			m_enabled = true;
		}

		public void Tick(float _deltaTime, bool _moving)
		{
			foreach (mg_cj_CardView card in m_cards)
			{
				if (card != null)
				{
					card.Tick(_deltaTime);
				}
			}
			if (!_moving)
			{
				return;
			}
			m_shift += _deltaTime / m_seconds;
			while (m_shift >= 1f)
			{
				m_shift -= 1f;
				AddCard();
			}
			Place();
		}

		public void Disable()
		{
			m_enabled = false;
			Select(null);
		}

		public void Consume()
		{
			mg_cj_CardView view = m_selected;
			Select(null);
			Remove(view);
		}

		public void Cycle(int _direction)
		{
			List<mg_cj_CardView> list = m_cards.FindAll((mg_cj_CardView card) => card != null && GetX(card) >= 0f - CardLayer.anchoredPosition.x);
			if (!m_enabled || list.Count == 0)
			{
				return;
			}
			int num = list.IndexOf(m_selected);
			OnClicked(list[(num < 0) ? ((_direction > 0) ? 0 : (list.Count - 1)) : ((num + _direction + list.Count) % list.Count)].Button);
		}

		private void AddCard()
		{
			mg_cj_HandCard card = m_draw();
			mg_cj_CardView view = null;
			if (card != null)
			{
				view = UnityEngine.Object.Instantiate(CardPrefab, CardLayer, false);
				view.Init(card, Vector2.zero, CardScale);
				view.ShowFront();
				view.SetLocked(m_selected != null);
				view.Button.Clicked += OnClicked;
				view.Button.Hovered += OnHovered;
			}
			m_cards.Insert(0, view);
		}

		private void Place()
		{
			for (int i = m_cards.Count - 1; i >= 0; i--)
			{
				if (GetX(i) >= EndX)
				{
					mg_cj_CardView view = m_cards[i];
					m_cards.RemoveAt(i);
					Drop(view);
				}
				else if (m_cards[i] != null)
				{
					((RectTransform)m_cards[i].transform).anchoredPosition = new Vector2(GetX(i), (m_cards[i] == m_selected) ? SelectedHeight : 0f);
				}
			}
		}

		private void Drop(mg_cj_CardView _view)
		{
			if (_view == null)
			{
				return;
			}
			if (_view == m_selected)
			{
				Select(null);
				if (Lost != null)
				{
					Lost();
				}
			}
			m_discard(_view.Card);
			UnityEngine.Object.Destroy(_view.gameObject);
		}

		private void Remove(mg_cj_CardView _view)
		{
			int num = m_cards.IndexOf(_view);
			if (_view != null && num >= 0)
			{
				m_cards[num] = null;
				UnityEngine.Object.Destroy(_view.gameObject);
			}
		}

		private float GetX(mg_cj_CardView _view)
		{
			return GetX(m_cards.IndexOf(_view));
		}

		private float GetX(int _index)
		{
			return (_index + m_shift) * Spacing;
		}

		private void Select(mg_cj_CardView _view)
		{
			m_selected = _view;
			foreach (mg_cj_CardView card in m_cards)
			{
				if (card != null)
				{
					card.SetLocked(_view != null && card != _view);
				}
			}
			Place();
		}

		private void OnClicked(mg_cj_Button _button)
		{
			mg_cj_CardView view = m_cards.Find((mg_cj_CardView card) => card != null && card.Button == _button);
			if (!m_enabled || view == null || view == m_selected)
			{
				return;
			}
			Select(view);
			if (Selected != null)
			{
				Selected(view.Card);
			}
		}

		private void OnHovered(mg_cj_Button _button, bool _hovered)
		{
			mg_cj_CardView view = m_cards.Find((mg_cj_CardView card) => card != null && card.Button == _button);
			if (view != null)
			{
				view.Over.SetActive(_hovered && m_enabled);
			}
		}
	}
}
