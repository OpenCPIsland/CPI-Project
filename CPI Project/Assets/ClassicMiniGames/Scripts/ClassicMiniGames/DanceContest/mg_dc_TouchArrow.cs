using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DanceContest
{
	public class mg_dc_TouchArrow : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
	{
		public mg_dc_EArrow Arrow;

		public Image Image;

		public Color Up;

		public Color Down;

		public event Action<mg_dc_EArrow, bool> Touched;

		public void OnPointerDown(PointerEventData _eventData)
		{
			SetDown(true);
		}

		public void OnPointerUp(PointerEventData _eventData)
		{
			SetDown(false);
		}

		private void OnDisable()
		{
			SetDown(false);
		}

		private void SetDown(bool _down)
		{
			if (Image != null)
			{
				Image.color = _down ? Down : Up;
			}
			if (Touched != null)
			{
				Touched(Arrow, _down);
			}
		}
	}
}
