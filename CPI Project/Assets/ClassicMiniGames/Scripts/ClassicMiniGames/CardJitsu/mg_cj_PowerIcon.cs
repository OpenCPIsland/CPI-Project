using UnityEngine;

namespace CardJitsu
{
	public class mg_cj_PowerIcon : MonoBehaviour
	{
		public GameObject[] Icons;

		public mg_cj_Anim Explosion;

		private Vector2 m_from;

		private Vector2 m_to;

		private float m_time;

		private float m_length;

		private bool m_exploding;

		public bool IsGone
		{
			get
			{
				return m_exploding && Explosion.IsDone;
			}
		}

		private RectTransform Rect
		{
			get
			{
				return (RectTransform)base.transform;
			}
		}

		public void Show(mg_cj_EPower _power, Vector2 _position)
		{
			for (int i = 0; i < Icons.Length; i++)
			{
				Icons[i].SetActive(i + 1 == (int)_power);
			}
			Rect.anchoredPosition = new Vector2(_position.x, 0f - _position.y);
		}

		public void MoveTo(Vector2 _position, float _time)
		{
			m_from = Rect.anchoredPosition;
			m_to = new Vector2(_position.x, 0f - _position.y);
			m_time = 0f;
			m_length = _time;
		}

		public void Explode()
		{
			m_exploding = true;
			foreach (GameObject icon in Icons)
			{
				icon.SetActive(false);
			}
			Explosion.gameObject.SetActive(true);
			Explosion.Restart();
		}

		public void Tick(float _deltaTime)
		{
			if (m_length > 0f)
			{
				m_time = Mathf.Min(m_length, m_time + _deltaTime);
				float num = 1f - m_time / m_length;
				Rect.anchoredPosition = Vector2.LerpUnclamped(m_from, m_to, 1f - num * num);
				if (m_time >= m_length)
				{
					m_length = 0f;
				}
			}
			if (m_exploding)
			{
				Explosion.Tick(_deltaTime);
			}
		}
	}
}
