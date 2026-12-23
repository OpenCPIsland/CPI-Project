using UnityEngine;

namespace CartSurfer
{
	public class mg_cs_Anim : MonoBehaviour
	{
		public Animator Animator;

		public string State;

		public int Frames;

		public int LoopFrame;

		private int m_shown = -1;

		public int Frame
		{
			get;
			private set;
		}

		public bool IsLast
		{
			get
			{
				return Frame == Frames - 1;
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

		public void Play()
		{
			m_shown = -1;
			GoTo(0);
		}

		public void GoTo(int _frame)
		{
			Frame = Mathf.Clamp(_frame, 0, Frames - 1);
			Sample();
		}

		public void Step()
		{
			if (Frame < Frames - 1)
			{
				Frame++;
			}
			else if (LoopFrame >= 0)
			{
				Frame = LoopFrame;
			}
			Sample();
		}

		private void Sample()
		{
			if (Frame == m_shown || !base.gameObject.activeInHierarchy)
			{
				return;
			}
			m_shown = Frame;
			Animator.Play(State, 0, (Frame + 0.5f) / Frames);
			Animator.Update(0f);
		}
	}
}
