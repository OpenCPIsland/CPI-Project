using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CardJitsu
{
	public class mg_cj_Clip : MonoBehaviour
	{
		[Serializable]
		public class LabelMark
		{
			public string Label;

			public int Frame;
		}

		[Serializable]
		public class Jump
		{
			public int Frame;

			public int To;

			public int Random;
		}

		[Serializable]
		public class SoundMark
		{
			public int Frame;

			public AudioClip Clip;

			[Range(0f, 1f)]
			public float Volume;
		}

		public int Frames = 1;

		public LabelMark[] Labels = new LabelMark[0];

		public int[] Stops = new int[0];

		public Jump[] Jumps = new Jump[0];

		public SoundMark[] Sounds = new SoundMark[0];

		public Animator Animator;

		public string State;

		public bool Timed;

		public Image Picture;

		public Sprite[] Pictures = new Sprite[0];

		private readonly List<mg_cj_Clip> m_children = new List<mg_cj_Clip>();

		private mg_cj_Audio m_audio;

		private int m_frame;

		private int m_firstFrame = 1;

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

		public bool IsDone
		{
			get
			{
				return m_frame + 1 >= Frames;
			}
		}

		public void Init(mg_cj_Audio _audio)
		{
			Prepare();
			m_audio = _audio;
			foreach (mg_cj_Clip child in m_children)
			{
				child.Init(_audio);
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
				mg_cj_Clip component = item.GetComponent<mg_cj_Clip>();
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
			EnterFrame(m_firstFrame - 1);
		}

		public void End()
		{
			if (!m_active)
			{
				return;
			}
			m_active = false;
			foreach (mg_cj_Clip child in m_children)
			{
				child.End();
			}
		}

		public void SetFirstFrame(int _frame)
		{
			m_firstFrame = Mathf.Clamp(_frame, 1, Frames);
			if (m_active)
			{
				Stop(m_firstFrame);
			}
		}

		public void SetVisible(bool _visible)
		{
			foreach (Image image in GetComponentsInChildren<Image>(true))
			{
				image.enabled = _visible;
			}
		}

		public int GetFrame(string _label)
		{
			foreach (LabelMark label in Labels)
			{
				if (label.Label == _label)
				{
					return label.Frame;
				}
			}
			return 1;
		}

		public void Play(string _label)
		{
			Play(GetFrame(_label));
		}

		public void Play(int _frame)
		{
			if (!m_active)
			{
				Begin();
			}
			m_playing = true;
			EnterFrame(Mathf.Clamp(_frame, 1, Frames) - 1);
		}

		public void Stop(string _label)
		{
			Stop(GetFrame(_label));
		}

		public void Stop(int _frame)
		{
			if (!m_active)
			{
				Begin();
			}
			EnterFrame(Mathf.Clamp(_frame, 1, Frames) - 1);
			m_playing = false;
		}

		public void PlayChildren(string _label)
		{
			foreach (mg_cj_Clip child in m_children)
			{
				if (child.m_active)
				{
					child.Play(_label);
				}
			}
		}

		public void Tick()
		{
			if (!m_active)
			{
				return;
			}
			foreach (mg_cj_Clip child in m_children)
			{
				child.m_due = child.m_active;
			}
			if (m_playing && Frames > 1)
			{
				EnterFrame((m_frame + 1) % Frames);
			}
			foreach (mg_cj_Clip child2 in m_children)
			{
				if (child2.m_due && child2.m_active)
				{
					child2.Tick();
				}
			}
		}

		private void EnterFrame(int _frame)
		{
			foreach (Jump jump in Jumps)
			{
				if (jump.Frame == _frame + 1)
				{
					_frame = jump.To - 1 + ((jump.Random > 0) ? UnityEngine.Random.Range(0, jump.Random) : 0);
					break;
				}
			}
			m_frame = _frame;
			if (Array.IndexOf(Stops, _frame + 1) >= 0)
			{
				m_playing = false;
			}
			if (Picture != null)
			{
				Picture.sprite = Pictures[_frame];
				Picture.enabled = Pictures[_frame] != null;
			}
			if (Animator != null && Frames > 1 && base.gameObject.activeInHierarchy)
			{
				if (!Animator.isInitialized)
				{
					Animator.Rebind();
				}
				Animator.Play(m_stateHash, 0, ((float)m_frame + 0.5f) / (float)Frames);
				Animator.Update(0f);
			}
			if (m_audio != null)
			{
				foreach (SoundMark sound in Sounds)
				{
					if (sound.Frame == _frame + 1)
					{
						m_audio.PlayClip(sound.Clip, sound.Volume);
					}
				}
			}
			foreach (mg_cj_Clip child in m_children)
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
