using UnityEngine;
using UnityEngine.EventSystems;

namespace ThinIce
{
	public class mg_ti_SteerArea : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
	{
		public bool Held
		{
			get;
			private set;
		}

		public Vector2 ScreenPosition
		{
			get;
			private set;
		}

		public void OnPointerDown(PointerEventData _eventData)
		{
			Held = true;
			ScreenPosition = _eventData.position;
		}

		public void OnDrag(PointerEventData _eventData)
		{
			ScreenPosition = _eventData.position;
		}

		public void OnPointerUp(PointerEventData _eventData)
		{
			Held = false;
		}

		private void OnDisable()
		{
			Held = false;
		}
	}
}
