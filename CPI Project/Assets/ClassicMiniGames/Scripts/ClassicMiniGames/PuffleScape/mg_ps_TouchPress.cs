using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PuffleScape
{
	public class mg_ps_TouchPress : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
	{
		public Image Image;

		public Sprite Normal;

		public Sprite Down;

		public bool Pressed
		{
			get;
			private set;
		}

		public void OnPointerDown(PointerEventData _eventData)
		{
			SetPressed(true);
		}

		public void OnPointerUp(PointerEventData _eventData)
		{
			SetPressed(false);
		}

		public void OnPointerEnter(PointerEventData _eventData)
		{
			if (_eventData.eligibleForClick && _eventData.pointerPress == null)
			{
				SetPressed(true);
			}
		}

		public void OnPointerExit(PointerEventData _eventData)
		{
			SetPressed(false);
		}

		private void OnDisable()
		{
			SetPressed(false);
		}

		private void SetPressed(bool _pressed)
		{
			Pressed = _pressed;
			Image.sprite = _pressed ? Down : Normal;
		}
	}
}
