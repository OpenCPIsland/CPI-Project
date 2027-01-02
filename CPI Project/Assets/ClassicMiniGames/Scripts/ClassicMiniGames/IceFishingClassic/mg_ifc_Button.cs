using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace IceFishingClassic
{
	public class mg_ifc_Button : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
	{
		public Image Image;

		public Sprite Normal;

		public Sprite Over;

		public Sprite Down;

		public mg_ifc_Clip HoverClip;

		public bool Clicks = true;

		private bool m_hovered;

		private bool m_held;

		private bool m_focused;

		public event Action<mg_ifc_Button> Clicked;

		public bool IsHovered
		{
			get
			{
				return m_hovered;
			}
		}

		public void OnPointerEnter(PointerEventData _eventData)
		{
			m_hovered = true;
			Refresh();
		}

		public void OnPointerExit(PointerEventData _eventData)
		{
			m_hovered = false;
			Refresh();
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

		public void SetFocused(bool _focused)
		{
			m_focused = _focused;
			Refresh();
		}

		private void Refresh()
		{
			bool flag = m_hovered || m_focused;
			if (HoverClip != null && HoverClip.IsActive)
			{
				HoverClip.GotoAndStop(flag ? 2 : 1);
			}
			if (Image == null || Normal == null)
			{
				return;
			}
			Image.sprite = !flag ? Normal : ((m_held && Down != null) ? Down : (Over ?? Normal));
		}

		private void OnDisable()
		{
			m_held = false;
			m_hovered = false;
			m_focused = false;
			Refresh();
		}
	}
}
