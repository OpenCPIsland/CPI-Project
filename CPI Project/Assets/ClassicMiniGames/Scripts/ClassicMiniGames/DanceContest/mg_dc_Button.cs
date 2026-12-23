using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DanceContest
{
	public class mg_dc_Button : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
	{
		public GameObject Highlight;

		private bool m_hovered;

		public event Action<mg_dc_Button> Clicked;

		public event Action<mg_dc_Button, bool> Hovered;

		public void OnPointerEnter(PointerEventData _eventData)
		{
			SetHovered(true);
		}

		public void OnPointerExit(PointerEventData _eventData)
		{
			SetHovered(false);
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
			if (m_hovered == _hovered)
			{
				return;
			}
			m_hovered = _hovered;
			if (Highlight != null)
			{
				Highlight.SetActive(_hovered);
			}
			if (Hovered != null)
			{
				Hovered(this, _hovered);
			}
		}

		private void OnDisable()
		{
			SetHovered(false);
		}
	}
}
