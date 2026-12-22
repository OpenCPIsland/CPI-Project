using UnityEngine;
using UnityEngine.UI;

namespace AquaGrabber
{
	public class mg_ag_TouchControls : MonoBehaviour
	{
		public RectTransform Pad;

		public Image PadImage;

		public Sprite PadOff;

		public Sprite PadOn;

		public RectTransform Knob;

		public Image KnobImage;

		public Image GrabImage;

		public mg_ag_TouchPress GrabPress;

		public CanvasGroup StickGroup;

		public CanvasGroup RootGroup;

		public float IdleAlpha = 0.35f;

		public float ActiveAlpha = 0.85f;

		public float FadeSpeed = 6f;

		public float Margin = 220f;

		private Vector2 m_rest;

		private bool m_active;

		private bool m_ready;

		private bool m_visible = true;

		private void Start()
		{
			Rect rect = ((RectTransform)base.transform).rect;
			m_rest = new Vector2(0f - rect.width * 0.5f + Margin, 0f - rect.height * 0.5f + Margin);
			if (Pad != null)
			{
				Pad.anchoredPosition = m_rest;
			}
			if (Knob != null)
			{
				Knob.anchoredPosition = m_rest;
				Knob.gameObject.SetActive(true);
			}
			m_ready = true;
			SetVisible(m_visible);
		}

		public void SetVisible(bool _visible)
		{
			m_visible = _visible;
			if (RootGroup != null)
			{
				RootGroup.alpha = _visible ? 1f : 0f;
				RootGroup.blocksRaycasts = _visible;
				RootGroup.interactable = _visible;
			}
		}

		private void LateUpdate()
		{
			if (!m_ready)
			{
				return;
			}
			if (Knob != null)
			{
				bool flag = (Knob.anchoredPosition - m_rest).sqrMagnitude > 0.01f;
				if (flag && !m_active && Pad != null)
				{
					Pad.anchoredPosition = Knob.anchoredPosition;
				}
				if (!flag && m_active && Pad != null)
				{
					Pad.anchoredPosition = m_rest;
				}
				m_active = flag;
			}
			if (PadImage != null)
			{
				Sprite sprite = m_active ? PadOn : PadOff;
				if (sprite != null && PadImage.sprite != sprite)
				{
					PadImage.sprite = sprite;
				}
			}
			if (StickGroup != null)
			{
				StickGroup.alpha = Mathf.MoveTowards(StickGroup.alpha, m_active ? ActiveAlpha : IdleAlpha, FadeSpeed * Time.unscaledDeltaTime);
			}
			if (GrabImage != null && GrabPress != null)
			{
				Color color = GrabPress.Pressed ? new Color(0.75f, 0.75f, 0.75f, ActiveAlpha) : new Color(1f, 1f, 1f, ActiveAlpha);
				if (GrabImage.color != color)
				{
					GrabImage.color = color;
				}
			}
		}
	}
}
