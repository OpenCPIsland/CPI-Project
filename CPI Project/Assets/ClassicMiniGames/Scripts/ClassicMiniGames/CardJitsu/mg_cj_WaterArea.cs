using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CardJitsu
{
	public class mg_cj_WaterArea : MonoBehaviour, IPointerMoveHandler, IPointerDownHandler, IPointerExitHandler
	{
		public event Action<Vector2> Moved;

		public event Action<Vector2> Pressed;

		public event Action Exited;

		public void OnPointerMove(PointerEventData _eventData)
		{
			Vector2 point;
			if (Moved != null && GetPoint(_eventData, out point))
			{
				Moved(point);
			}
		}

		public void OnPointerDown(PointerEventData _eventData)
		{
			Vector2 point;
			if (Pressed != null && _eventData.button == PointerEventData.InputButton.Left && GetPoint(_eventData, out point))
			{
				Pressed(point);
			}
		}

		public void OnPointerExit(PointerEventData _eventData)
		{
			if (Exited != null)
			{
				Exited();
			}
		}

		private bool GetPoint(PointerEventData _eventData, out Vector2 _point)
		{
			RaycastResult raycast = _eventData.pointerCurrentRaycast;
			Camera camera = (raycast.module != null) ? raycast.module.eventCamera : _eventData.enterEventCamera;
			bool result = RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)base.transform, _eventData.position, camera, out _point);
			_point.y = 0f - _point.y;
			return result;
		}
	}
}
