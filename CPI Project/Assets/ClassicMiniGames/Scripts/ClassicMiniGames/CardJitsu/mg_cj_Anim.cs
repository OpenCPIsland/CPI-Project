using UnityEngine;

namespace CardJitsu
{
	public class mg_cj_Anim : MonoBehaviour
	{
		public Animator Animator;

		public string State;

		public float Length;

		public bool Loop;

		public float LoopStart;

		private float m_time;

		public float Time
		{
			get
			{
				return m_time;
			}
		}

		public bool IsDone
		{
			get
			{
				return !Loop && m_time >= Length;
			}
		}

		private void Awake()
		{
			Animator.enabled = false;
		}

		public void Restart(string _state = null)
		{
			if (_state != null)
			{
				State = _state;
			}
			m_time = 0f;
			Sample();
		}

		public void Tick(float _deltaTime)
		{
			if (IsDone)
			{
				return;
			}
			m_time += _deltaTime;
			if (Loop)
			{
				while (m_time >= Length)
				{
					m_time -= Length - LoopStart;
				}
			}
			Sample();
		}

		private void Sample()
		{
			if (!base.gameObject.activeInHierarchy)
			{
				return;
			}
			Animator.Play(State, 0, Mathf.Min(m_time / Length, 0.9999f));
			Animator.Update(0f);
		}
	}
}
