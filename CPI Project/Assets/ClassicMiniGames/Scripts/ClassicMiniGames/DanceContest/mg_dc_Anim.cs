using System;
using UnityEngine;

namespace DanceContest
{
	public class mg_dc_Anim : MonoBehaviour
	{
		[Serializable]
		public class State
		{
			public string Name;

			public int Frames;

			public bool Loop;

			public int LoopFrame;
		}

		public Animator Animator;

		public State[] States;

		public float FrameRate;

		private State m_state;

		private float m_time;

		private int m_shown = -1;

		public bool IsDone
		{
			get
			{
				return m_state != null && !m_state.Loop && m_time * FrameRate >= m_state.Frames;
			}
		}

		public int Frame
		{
			get
			{
				return GetFrame();
			}
		}

		public string Current
		{
			get
			{
				return (m_state != null) ? m_state.Name : null;
			}
		}

		private void Awake()
		{
			Animator.enabled = false;
		}

		private void OnEnable()
		{
			m_shown = -1;
			Sample();
		}

		public void Play(string _state)
		{
			m_state = Find(_state);
			m_time = 0f;
			m_shown = -1;
			Sample();
		}

		public void Restart()
		{
			Play((m_state ?? States[0]).Name);
		}

		public void Skip(int _frame)
		{
			m_time = _frame / FrameRate;
			Sample();
		}

		public void Tick(float _deltaTime)
		{
			if (m_state == null)
			{
				m_state = States[0];
			}
			m_time += _deltaTime;
			Sample();
		}

		public void ShowFrame(int _frame)
		{
			Skip(Mathf.Clamp(_frame, 0, (m_state ?? States[0]).Frames - 1));
		}

		private State Find(string _name)
		{
			foreach (State state in States)
			{
				if (state.Name == _name)
				{
					return state;
				}
			}
			return States[0];
		}

		private int GetFrame()
		{
			if (m_state == null)
			{
				m_state = States[0];
			}
			int num = Mathf.FloorToInt(m_time * FrameRate + 0.001f);
			if (num >= m_state.Frames)
			{
				num = m_state.Loop ? (m_state.LoopFrame + (num - m_state.LoopFrame) % (m_state.Frames - m_state.LoopFrame)) : (m_state.Frames - 1);
			}
			return num;
		}

		private void Sample()
		{
			int frame = GetFrame();
			if (frame == m_shown || !base.gameObject.activeInHierarchy)
			{
				return;
			}
			m_shown = frame;
			Animator.Play(m_state.Name, 0, (frame + 0.5f) / m_state.Frames);
			Animator.Update(0f);
		}
	}
}
