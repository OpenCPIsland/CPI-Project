using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SmoothieSmashClassic
{
	public class mg_sc_Button : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
	{
		public Image Image;

		public Sprite Normal;

		public Sprite Over;

		public Sprite Down;

		private bool m_hovered;

		private bool m_held;

		public event Action<mg_sc_Button> Clicked;

		public bool IsHovered
		{
			get
			{
				return m_hovered;
			}
		}

		public void OnPointerEnter(PointerEventData _eventData)
		{
			SetHovered(true);
		}

		public void OnPointerExit(PointerEventData _eventData)
		{
			SetHovered(false);
		}

		public void OnPointerDown(PointerEventData _eventData)
		{
			m_held = true;
			Refresh();
		}

		public void OnPointerUp(PointerEventData _eventData)
		{
			m_held = false;
			Refresh();
		}

		public void OnPointerClick(PointerEventData _eventData)
		{
			Click();
		}

		public void Click()
		{
			if (Clicked != null)
			{
				Clicked(this);
			}
		}

		public void SetHovered(bool _hovered)
		{
			m_hovered = _hovered;
			Refresh();
		}

		private void Refresh()
		{
			if (Normal != null)
			{
				Image.sprite = (!m_hovered) ? Normal : (m_held ? Down : Over);
			}
		}

		private void OnDisable()
		{
			m_held = false;
			SetHovered(false);
		}
	}
}
