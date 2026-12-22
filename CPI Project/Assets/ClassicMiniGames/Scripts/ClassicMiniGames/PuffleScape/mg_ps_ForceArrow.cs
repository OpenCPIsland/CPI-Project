using System.Collections.Generic;
using UnityEngine;

namespace PuffleScape
{
	public class mg_ps_ForceArrow : MonoBehaviour
	{
		private const int HISTORY = 30;

		private const float FRAMES_PER_FORCE = 4f;

		public Sprite[] Frames;

		public SpriteRenderer Renderer;

		private readonly Queue<Vector2> m_history = new Queue<Vector2>();

		private Rigidbody2D m_target;

		private Vector2 m_lastVelocity;

		private Vector2 m_sum;

		public void SetTarget(Rigidbody2D _target)
		{
			if (m_target != _target)
			{
				m_target = _target;
				m_history.Clear();
				m_sum = Vector2.zero;
				m_lastVelocity = Vector2.zero;
			}
		}

		public void Step()
		{
			if (m_target == null)
			{
				return;
			}
			Vector2 linearVelocity = m_target.linearVelocity;
			Vector2 vector = (linearVelocity - m_lastVelocity) * m_target.mass;
			m_lastVelocity = linearVelocity;
			m_history.Enqueue(vector);
			m_sum += vector;
			if (m_history.Count > HISTORY)
			{
				m_sum -= m_history.Dequeue();
			}
		}

		public void Refresh(bool _visible, Vector3 _position)
		{
			_visible &= m_target != null && m_history.Count > 0;
			Renderer.enabled = _visible;
			if (_visible)
			{
				Vector2 vector = m_sum / m_history.Count;
				int num = Mathf.Clamp(Mathf.FloorToInt(vector.magnitude * FRAMES_PER_FORCE), 1, Frames.Length);
				Renderer.sprite = Frames[num - 1];
				base.transform.SetPositionAndRotation(_position, Quaternion.Euler(0f, 0f, Mathf.Atan2(vector.y, vector.x) * Mathf.Rad2Deg));
			}
		}
	}
}
