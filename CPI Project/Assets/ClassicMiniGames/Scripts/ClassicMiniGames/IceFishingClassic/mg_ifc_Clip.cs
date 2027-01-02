using System;
using System.Collections.Generic;
using UnityEngine;

namespace IceFishingClassic
{
	public class mg_ifc_Clip : MonoBehaviour
	{
		[Serializable]
		public class LabelMark
		{
			public string Label;

			public int Frame;
		}

		[Serializable]
		public class FrameAction
		{
			public int Frame;

			public mg_ifc_EClipOp Op;

			public mg_ifc_Clip Target;

			public int Arg;
		}

		[Serializable]
		public class FrameSound
		{
			public int Frame;

			public mg_ifc_ESound Sound;
		}

		private class Saved
		{
			public RectTransform Transform;

			public Vector2 Position;

			public Quaternion Rotation;

			public Vector3 Scale;

			public bool Active;

			public CanvasGroup Group;

			public float Alpha;
		}

		public int Frames = 1;

		public LabelMark[] Labels = new LabelMark[0];

		public int[] Stops = new int[0];

		public FrameAction[] Actions = new FrameAction[0];

		public FrameSound[] Sounds = new FrameSound[0];

		public Animator Animator;

		public string State = "Timeline";

		private readonly List<mg_ifc_Clip> m_children = new List<mg_ifc_Clip>();

		private readonly List<Saved> m_saved = new List<Saved>();

		private int m_frame;

		private int m_stateHash;

		private bool m_ready;

		private bool m_active;

		private bool m_playing;

		private bool m_due;

		public event Action<mg_ifc_Clip, int> FrameEntered;

		public event Action<mg_ifc_ESound> SoundPlayed;

		public int CurrentFrame
		{
			get
			{
				return m_frame + 1;
			}
		}

		public bool IsPlaying
		{
			get
			{
				return m_playing;
			}
		}

		public bool IsActive
		{
			get
			{
				return m_active;
			}
		}

		public void Prepare()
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
			Collect(base.transform);
			foreach (mg_ifc_Clip child in m_children)
			{
				child.Prepare();
			}
		}

		private void Collect(Transform _parent)
		{
			foreach (Transform item in _parent)
			{
				RectTransform rectTransform = item as RectTransform;
				if (rectTransform != null)
				{
					Saved saved = new Saved();
					saved.Transform = rectTransform;
					saved.Position = rectTransform.anchoredPosition;
					saved.Rotation = rectTransform.localRotation;
					saved.Scale = rectTransform.localScale;
					saved.Active = rectTransform.gameObject.activeSelf;
					saved.Group = rectTransform.GetComponent<CanvasGroup>();
					saved.Alpha = (saved.Group != null) ? saved.Group.alpha : 1f;
					m_saved.Add(saved);
				}
				mg_ifc_Clip component = item.GetComponent<mg_ifc_Clip>();
				if (component != null)
				{
					m_children.Add(component);
				}
				else
				{
					Collect(item);
				}
			}
		}

		public void Begin()
		{
			Prepare();
			foreach (Saved item in m_saved)
			{
				item.Transform.anchoredPosition = item.Position;
				item.Transform.localRotation = item.Rotation;
				item.Transform.localScale = item.Scale;
				if (item.Transform.gameObject.activeSelf != item.Active)
				{
					item.Transform.gameObject.SetActive(item.Active);
				}
				if (item.Group != null)
				{
					item.Group.alpha = item.Alpha;
					item.Group.blocksRaycasts = true;
				}
			}
			m_active = true;
			m_due = false;
			m_frame = -1;
			EnterFrame(0);
			m_playing = Array.IndexOf(Stops, 1) < 0 && m_playing;
		}

		public void End()
		{
			if (!m_active)
			{
				return;
			}
			m_active = false;
			foreach (mg_ifc_Clip child in m_children)
			{
				child.End();
			}
		}

		public void Play()
		{
			m_playing = true;
		}

		public void Stop()
		{
			m_playing = false;
		}

		public void GotoAndStop(int _frame)
		{
			Jump(_frame);
			m_playing = false;
		}

		public void GotoAndStop(string _label)
		{
			GotoAndStop(FindLabel(_label));
		}

		public void GotoAndPlay(int _frame)
		{
			Jump(_frame);
			m_playing = true;
		}

		public void NextFrame()
		{
			GotoAndStop(CurrentFrame + 1);
		}

		private int FindLabel(string _label)
		{
			foreach (LabelMark label in Labels)
			{
				if (label.Label == _label)
				{
					return label.Frame;
				}
			}
			return CurrentFrame;
		}

		private void Jump(int _frame)
		{
			if (!m_active)
			{
				Begin();
			}
			int num = Mathf.Clamp(_frame, 1, Frames) - 1;
			if (num != m_frame)
			{
				EnterFrame(num);
			}
		}

		public void Tick()
		{
			if (!m_active)
			{
				return;
			}
			foreach (mg_ifc_Clip child in m_children)
			{
				child.m_due = child.m_active;
			}
			if (m_playing && Frames > 1)
			{
				EnterFrame((m_frame + 1) % Frames);
			}
			foreach (mg_ifc_Clip child2 in m_children)
			{
				if (child2.m_due && child2.m_active)
				{
					child2.Tick();
				}
			}
		}

		private bool IsPlaced(mg_ifc_Clip _child)
		{
			Transform transform = _child.transform;
			while (transform != null && transform != base.transform)
			{
				if (!transform.gameObject.activeSelf)
				{
					return false;
				}
				transform = transform.parent;
			}
			return true;
		}

		private void EnterFrame(int _frame)
		{
			m_frame = _frame;
			m_playing = Array.IndexOf(Stops, _frame + 1) < 0;
			if (Animator != null && Frames > 1)
			{
				if (!Animator.isInitialized)
				{
					Animator.Rebind();
				}
				Animator.Play(m_stateHash, 0, ((float)m_frame + 0.5f) / (float)Frames);
				Animator.Update(0f);
			}
			foreach (mg_ifc_Clip child in m_children)
			{
				if (!IsPlaced(child))
				{
					child.End();
				}
				else if (!child.m_active)
				{
					child.Begin();
				}
			}
			int num = _frame + 1;
			foreach (FrameAction action in Actions)
			{
				if (action.Frame == num)
				{
					Run(action);
				}
			}
			foreach (FrameSound sound in Sounds)
			{
				if (sound.Frame == num && SoundPlayed != null)
				{
					SoundPlayed(sound.Sound);
				}
			}
			if (FrameEntered != null)
			{
				FrameEntered(this, num);
			}
		}

		private void Run(FrameAction _action)
		{
			mg_ifc_Clip mg_ifc_Clip = (_action.Target != null) ? _action.Target : this;
			switch (_action.Op)
			{
			case mg_ifc_EClipOp.STOP:
				mg_ifc_Clip.Stop();
				break;
			case mg_ifc_EClipOp.PLAY:
				mg_ifc_Clip.Play();
				break;
			case mg_ifc_EClipOp.GOTO_STOP:
				mg_ifc_Clip.GotoAndStop(_action.Arg);
				break;
			case mg_ifc_EClipOp.GOTO_PLAY:
				mg_ifc_Clip.GotoAndPlay(_action.Arg);
				break;
			}
		}
	}
}
