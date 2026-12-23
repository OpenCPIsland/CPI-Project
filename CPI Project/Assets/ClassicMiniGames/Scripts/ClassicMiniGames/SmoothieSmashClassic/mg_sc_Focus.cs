using System.Collections.Generic;
using UnityEngine;

namespace SmoothieSmashClassic
{
	public class mg_sc_Focus
	{
		private const float SIDE_COST = 2f;

		private readonly List<mg_sc_Button> m_buttons = new List<mg_sc_Button>();

		private mg_sc_Button m_current;

		public mg_sc_Button Current
		{
			get
			{
				return IsUsable(m_current) ? m_current : null;
			}
		}

		public void Add(IEnumerable<mg_sc_Button> _buttons)
		{
			m_buttons.AddRange(_buttons);
		}

		private static bool IsUsable(mg_sc_Button _button)
		{
			return _button != null && _button.isActiveAndEnabled;
		}

		public void Set(mg_sc_Button _button)
		{
			if (m_current == _button)
			{
				return;
			}
			if (m_current != null)
			{
				m_current.SetHovered(false);
			}
			m_current = _button;
			if (IsUsable(m_current))
			{
				m_current.SetHovered(true);
			}
		}

		public void Move(Vector2 _direction, mg_sc_Button _first)
		{
			if (Current == null)
			{
				Set(IsUsable(_first) ? _first : m_buttons.Find(IsUsable));
				return;
			}
			Vector2 vector = GetPosition(m_current);
			mg_sc_Button mg_sc_Button = null;
			float num = float.MaxValue;
			foreach (mg_sc_Button button in m_buttons)
			{
				if (button == m_current || !IsUsable(button))
				{
					continue;
				}
				Vector2 vector2 = GetPosition(button) - vector;
				float num2 = Vector2.Dot(vector2, _direction.normalized);
				if (num2 > 1f)
				{
					float num3 = num2 + (vector2 - _direction.normalized * num2).magnitude * SIDE_COST;
					if (num3 < num)
					{
						num = num3;
						mg_sc_Button = button;
					}
				}
			}
			if (mg_sc_Button != null)
			{
				Set(mg_sc_Button);
			}
		}

		private static Vector2 GetPosition(mg_sc_Button _button)
		{
			RectTransform rectTransform = (RectTransform)_button.transform;
			return rectTransform.anchoredPosition + rectTransform.rect.center;
		}
	}
}
