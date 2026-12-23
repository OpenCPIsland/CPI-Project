using UnityEngine;

namespace DanceContest
{
	public class mg_dc_NoteView : MonoBehaviour
	{
		private const string IDLE = "Idle";

		private const string HIT = "Hit";

		private const string HOLD = "Hold";

		private const string FADE = "Fade";

		public mg_dc_Anim Top;

		public mg_dc_Anim Stem;

		public mg_dc_Anim Base;

		public RectTransform StemRect;

		public RectTransform BaseRect;

		public float StemHeight;

		public float StemOffset;

		private bool m_long;

		private RectTransform m_rect;

		public void Show(float _height)
		{
			m_rect = (RectTransform)base.transform;
			m_long = _height > 0f;
			base.gameObject.SetActive(true);
			SetTail(m_long);
			SetHeight(_height);
			PlayAll(IDLE);
		}

		public void SetPosition(float _x, float _y)
		{
			m_rect.anchoredPosition = new Vector2(_x, 0f - _y);
		}

		public void SetHeight(float _height)
		{
			if (!m_long)
			{
				return;
			}
			if (_height <= StemOffset)
			{
				SetTail(false);
				return;
			}
			StemRect.anchoredPosition = new Vector2(StemRect.anchoredPosition.x, 0f - StemOffset);
			StemRect.localScale = new Vector3(1f, (_height - StemOffset) / StemHeight, 1f);
			BaseRect.anchoredPosition = new Vector2(BaseRect.anchoredPosition.x, 0f - _height);
		}

		public void ShowPressed()
		{
			PlayAll(m_long ? HOLD : HIT);
		}

		public void ShowReleased()
		{
			PlayAll(FADE);
		}

		public void Tick(float _deltaTime)
		{
			Top.Tick(_deltaTime);
			if (Stem.gameObject.activeSelf)
			{
				Stem.Tick(_deltaTime);
				Base.Tick(_deltaTime);
			}
		}

		private void SetTail(bool _visible)
		{
			Stem.gameObject.SetActive(_visible);
			Base.gameObject.SetActive(_visible);
		}

		private void PlayAll(string _state)
		{
			Top.Play(_state);
			if (Stem.gameObject.activeSelf)
			{
				Stem.Play(_state);
				Base.Play(_state);
			}
		}
	}
}
