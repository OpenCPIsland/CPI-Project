using System;
using System.Collections.Generic;
using UnityEngine;

namespace SmoothieSmashClassic
{
	public class mg_sc_Clip : MonoBehaviour
	{
		[Serializable]
		public class LabelMark
		{
			public string Label;

			public int Frame;
		}

		public int Frames = 1;

		public LabelMark[] Labels = new LabelMark[0];

		public int[] Stops = new int[0];

		public Animator Animator;

		public string State;

		public bool Timed;

		private readonly List<mg_sc_Clip> m_children = new List<mg_sc_Clip>();

		private int m_frame;

		private int m_stateHash;

		private bool m_ready;

		private bool m_active;

		private bool m_playing;

		private bool m_due;

		public int CurrentFrame
		{
			get
			{
				return m_frame + 1;
			}
		}

		public bool IsFinished
		{
			get
			{
				mg_sc_Clip mg_sc_Clip = ActiveChild;
				return (mg_sc_Clip == null) || mg_sc_Clip.m_frame + 1 >= mg_sc_Clip.Frames;
			}
		}

		public mg_sc_Clip ActiveChild
		{
			get
			{
				foreach (mg_sc_Clip child in m_children)
				{
					if (child.m_active)
					{
						return child;
					}
				}
				return null;
			}
		}

		private void Prepare()
		{
			if (m_ready)
			{
				return;
			}
			m_ready = true;
			if (Animator != null)
			{
				Animator.enabled = false;
				m_stateHash = Animator.StringToHash(State);
			}
			foreach (Transform item in base.transform)
			{
				mg_sc_Clip component = item.GetComponent<mg_sc_Clip>();
				if (component != null)
				{
					component.Prepare();
					m_children.Add(component);
				}
			}
		}

		public void Begin()
		{
			Prepare();
			m_active = true;
			m_playing = true;
			m_due = false;
			EnterFrame(0);
		}

		private void End()
		{
			if (!m_active)
			{
				return;
			}
			m_active = false;
			foreach (mg_sc_Clip child in m_children)
			{
				child.End();
			}
		}

		public void Goto(string _label)
		{
			foreach (LabelMark label in Labels)
			{
				if (label.Label == _label)
				{
					Goto(label.Frame);
					return;
				}
			}
		}

		public void Goto(int _frame)
		{
			m_playing = false;
			int num = Mathf.Clamp(_frame, 1, Frames) - 1;
			if (num != m_frame)
			{
				EnterFrame(num);
				m_playing = false;
			}
		}

		public void Tick()
		{
			if (!m_active)
			{
				return;
			}
			foreach (mg_sc_Clip child in m_children)
			{
				child.m_due = child.m_active;
			}
			if (m_playing && Frames > 1)
			{
				EnterFrame((m_frame + 1) % Frames);
			}
			foreach (mg_sc_Clip child2 in m_children)
			{
				if (child2.m_due && child2.m_active)
				{
					child2.Tick();
				}
			}
		}

		private void EnterFrame(int _frame)
		{
			m_frame = _frame;
			if (Array.IndexOf(Stops, _frame + 1) >= 0)
			{
				m_playing = false;
			}
			if (Animator != null && Frames > 1)
			{
				if (!Animator.isInitialized)
				{
					Animator.Rebind();
				}
				Animator.Play(m_stateHash, 0, ((float)m_frame + 0.5f) / (float)Frames);
				Animator.Update(0f);
			}
			foreach (mg_sc_Clip child in m_children)
			{
				if (child.Timed && !child.gameObject.activeSelf)
				{
					child.End();
				}
				else if (!child.m_active)
				{
					child.Begin();
				}
			}
		}
	}
}
