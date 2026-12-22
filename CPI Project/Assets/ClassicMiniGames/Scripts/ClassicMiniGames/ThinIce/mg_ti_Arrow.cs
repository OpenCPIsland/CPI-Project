using UnityEngine;
using UnityEngine.EventSystems;

namespace ThinIce
{
	public class mg_ti_Arrow : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
	{
		private const float RELEASE_TIME = 1f / 23f;

		public GameObject Normal;

		public GameObject Pressed;

		public GameObject Released;

		private float m_time;

		private bool m_lit;

		public bool Held
		{
			get;
			private set;
		}

		public void OnPointerDown(PointerEventData _eventData)
		{
			Held = true;
		}

		public void OnPointerUp(PointerEventData _eventData)
		{
			Held = false;
		}

		public void OnPointerEnter(PointerEventData _eventData)
		{
			if (_eventData.eligibleForClick && _eventData.pointerPress == null)
			{
				Held = true;
			}
		}

		public void OnPointerExit(PointerEventData _eventData)
		{
			Held = false;
		}

		public void Light(bool _lit)
		{
			if (m_lit && !_lit)
			{
				m_time = RELEASE_TIME;
			}
			m_lit = _lit;
			m_time -= Time.unscaledDeltaTime;
			bool flag = !_lit && m_time > 0f;
			Normal.SetActive(!_lit && !flag);
			Pressed.SetActive(_lit);
			Released.SetActive(flag);
		}

		private void OnDisable()
		{
			Held = false;
		}
	}
}
