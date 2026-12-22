using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PuffleScape
{
	internal class mg_ps_Focus
	{
		private const float SIDE_WEIGHT = 2.5f;

		private readonly List<Button> m_buttons = new List<Button>();

		private readonly RectTransform m_cursor;

		private mg_ps_Panel m_panel;

		private Button m_button;

		public mg_ps_Focus(RectTransform _cursor)
		{
			m_cursor = _cursor;
			m_cursor.gameObject.SetActive(false);
		}

		public void Clear()
		{
			SetButton(null);
			m_panel = null;
		}

		public void Update(mg_ps_Panel _panel, mg_ps_Input _input)
		{
			if (_panel == null || !_panel.AcceptsInput || _input.Device != mg_ps_EDevice.Pad)
			{
				Clear();
				return;
			}
			if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject != null)
			{
				EventSystem.current.SetSelectedGameObject(null);
			}
			if (_panel != m_panel || m_button == null || !m_button.isActiveAndEnabled || !m_button.interactable)
			{
				SetButton(null);
				m_panel = _panel;
				SetButton(IsUsable(_panel.DefaultButton) ? _panel.DefaultButton : FirstButton(_panel));
			}
			if (_input.Navigation != Vector2.zero)
			{
				Move(_panel, _input.Navigation);
			}
			if (m_button != null)
			{
				m_cursor.position = Centre(m_button);
			}
			if (_input.Cancel && IsUsable(_panel.CancelButton))
			{
				Click(_panel.CancelButton);
			}
			else if (_input.Submit && m_button != null)
			{
				Click(m_button);
			}
		}

		private void Move(mg_ps_Panel _panel, Vector2 _direction)
		{
			if (m_button == null)
			{
				return;
			}
			_panel.GetComponentsInChildren(false, m_buttons);
			Vector2 vector = _panel.transform.InverseTransformPoint(Centre(m_button));
			Button button = null;
			float num = float.MaxValue;
			foreach (Button item in m_buttons)
			{
				if (item == m_button || !IsUsable(item))
				{
					continue;
				}
				Vector2 vector2 = (Vector2)_panel.transform.InverseTransformPoint(Centre(item)) - vector;
				float num2 = Vector2.Dot(vector2, _direction);
				float num3 = Mathf.Abs(vector2.x * _direction.y - vector2.y * _direction.x);
				if (num2 > 4f && num2 + num3 * SIDE_WEIGHT < num)
				{
					num = num2 + num3 * SIDE_WEIGHT;
					button = item;
				}
			}
			if (button != null)
			{
				SetButton(button);
			}
		}

		private Button FirstButton(mg_ps_Panel _panel)
		{
			_panel.GetComponentsInChildren(false, m_buttons);
			foreach (Button button in m_buttons)
			{
				if (IsUsable(button))
				{
					return button;
				}
			}
			return null;
		}

		private void SetButton(Button _button)
		{
			if (m_button == _button)
			{
				return;
			}
			if (m_button != null)
			{
				ExecuteEvents.Execute(m_button.gameObject, new PointerEventData(EventSystem.current), ExecuteEvents.pointerExitHandler);
			}
			m_button = _button;
			m_cursor.gameObject.SetActive(_button != null);
			if (_button != null)
			{
				ExecuteEvents.Execute(_button.gameObject, new PointerEventData(EventSystem.current), ExecuteEvents.pointerEnterHandler);
			}
		}

		private static void Click(Button _button)
		{
			ExecuteEvents.Execute(_button.gameObject, new PointerEventData(EventSystem.current), ExecuteEvents.pointerClickHandler);
		}

		private static bool IsUsable(Button _button)
		{
			return _button != null && _button.isActiveAndEnabled && _button.interactable;
		}

		private static Vector3 Centre(Button _button)
		{
			RectTransform rectTransform = (RectTransform)_button.transform;
			Graphic targetGraphic = _button.targetGraphic;
			if (targetGraphic != null)
			{
				rectTransform = targetGraphic.rectTransform;
			}
			return rectTransform.TransformPoint(rectTransform.rect.center);
		}
	}
}
