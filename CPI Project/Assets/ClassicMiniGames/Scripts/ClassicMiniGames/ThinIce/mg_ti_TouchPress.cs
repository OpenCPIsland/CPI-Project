using UnityEngine;
using UnityEngine.EventSystems;

namespace ThinIce
{
	public class mg_ti_TouchPress : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
	{
		public bool Pressed
		{
			get;
			private set;
		}

		public void OnPointerDown(PointerEventData _eventData)
		{
			Pressed = true;
		}

		public void OnPointerUp(PointerEventData _eventData)
		{
			Pressed = false;
		}

		private void OnDisable()
		{
			Pressed = false;
		}
	}
}
