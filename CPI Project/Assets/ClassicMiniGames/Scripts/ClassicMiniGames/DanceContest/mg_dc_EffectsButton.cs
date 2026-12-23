using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DanceContest
{
	public class mg_dc_EffectsButton : MonoBehaviour
	{
		private const float SHOW_HEIGHT = 50f;

		private const float SHOW_TIME = 2.5f;

		private const float SLIDE_TIME = 0.375f;

		public mg_dc_Button Button;

		public RectTransform Slider;

		public GameObject HighIcon;

		public GameObject LowIcon;

		public float HiddenY;

		public bool EffectsAtStart;

		private float m_left = SHOW_TIME * 2f;

		private float m_shown;

		public event Action<bool> Changed;

		private bool m_effects;

		public void Init()
		{
			m_effects = EffectsAtStart;
			Button.Clicked += OnClicked;
			ShowIcon();
		}

		public void Tick(float _deltaTime, RectTransform _stage)
		{
			if (IsPointerNear(_stage))
			{
				m_left = SHOW_TIME;
			}
			m_left -= _deltaTime;
			m_shown = Mathf.MoveTowards(m_shown, (m_left > 0f) ? 1f : 0f, _deltaTime / SLIDE_TIME);
			Slider.anchoredPosition = new Vector2(Slider.anchoredPosition.x, Mathf.Lerp(HiddenY, 0f, Mathf.SmoothStep(0f, 1f, m_shown)));
		}

		private bool IsPointerNear(RectTransform _stage)
		{
			if (Pointer.current == null)
			{
				return false;
			}
			Vector2 localPoint;
			Canvas componentInParent = GetComponentInParent<Canvas>();
			Camera cam = (componentInParent != null && componentInParent.renderMode != RenderMode.ScreenSpaceOverlay) ? componentInParent.worldCamera : null;
			if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_stage, Pointer.current.position.ReadValue(), cam, out localPoint))
			{
				return false;
			}
			return localPoint.y > mg_dc_Constants.STAGE_H / 2f - SHOW_HEIGHT && localPoint.y < mg_dc_Constants.STAGE_H;
		}

		private void OnClicked(mg_dc_Button _button)
		{
			m_effects = !m_effects;
			ShowIcon();
			if (Changed != null)
			{
				Changed(m_effects);
			}
		}

		private void ShowIcon()
		{
			HighIcon.SetActive(m_effects);
			LowIcon.SetActive(!m_effects);
		}
	}
}
