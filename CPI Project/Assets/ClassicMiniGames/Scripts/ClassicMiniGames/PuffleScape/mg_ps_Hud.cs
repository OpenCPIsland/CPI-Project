using System;
using UnityEngine;
using UnityEngine.UI;

namespace PuffleScape
{
	public class mg_ps_Hud : MonoBehaviour
	{
		private const float DISABLED_ALPHA = 0.25f;

		private const string IDLE = "Idle";

		private const string ATTRACT = "Attract";

		public Button PauseButton;

		public Button HintButton;

		public CanvasGroup HintGroup;

		public Animator HintIcon;

		private bool m_used;

		private bool m_hintsEnabled;

		private bool m_paused;

		public event Action PausePressed;

		public event Action HintPressed;

		private void Awake()
		{
			PauseButton.onClick.AddListener(delegate
			{
				if (PausePressed != null)
				{
					PausePressed();
				}
			});
			HintButton.onClick.AddListener(delegate
			{
				if (HintPressed != null)
				{
					HintPressed();
				}
			});
		}

		public void Show(bool _hintsAvailable, bool _hintsUnlocked)
		{
			base.gameObject.SetActive(true);
			m_used = false;
			HintButton.gameObject.SetActive(_hintsAvailable);
			SetHintsEnabled(_hintsUnlocked);
		}

		public void Hide()
		{
			base.gameObject.SetActive(false);
		}

		public void SetHintsEnabled(bool _enabled)
		{
			m_hintsEnabled = _enabled;
			HintButton.interactable = _enabled;
			HintGroup.alpha = _enabled ? 1f : DISABLED_ALPHA;
			RefreshIcon();
		}

		public void MarkHintsUsed()
		{
			m_used = true;
			RefreshIcon();
		}

		public void SetPaused(bool _paused)
		{
			m_paused = _paused;
			RefreshButtons();
			HintIcon.speed = _paused ? 0f : 1f;
		}

		public void RefreshButtons()
		{
			PauseButton.interactable = !m_paused;
			HintButton.interactable = !m_paused && m_hintsEnabled;
		}

		public Vector2 HintPosition()
		{
			RectTransform rectTransform = (RectTransform)HintButton.transform;
			return rectTransform.anchoredPosition;
		}

		private void RefreshIcon()
		{
			if (HintIcon.isActiveAndEnabled)
			{
				HintIcon.Play((m_hintsEnabled && !m_used) ? ATTRACT : IDLE, 0, 0f);
			}
		}
	}
}
