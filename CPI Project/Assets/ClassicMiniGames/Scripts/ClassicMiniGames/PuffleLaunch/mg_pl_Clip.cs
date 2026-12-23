using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PuffleLaunch
{
	public class mg_pl_Clip : MonoBehaviour
	{
		[Serializable]
		public class LabelMark
		{
			public string Label;

			public int Frame;
		}

		[Serializable]
		public class ActionMark
		{
			public int Frame;

			public mg_pl_EClipAction Action;

			public int Target;

			public int Levels;

			public string Label;
		}

		[Serializable]
		public class SoundMark
		{
			public int Frame;

			public mg_pl_ESound Sound;

			public float Volume = 1f;
		}

		public string Name;

		public int Frames = 1;

		public LabelMark[] Labels = new LabelMark[0];

		public ActionMark[] Actions = new ActionMark[0];

		public SoundMark[] Sounds = new SoundMark[0];

		public Animator Animator;

		public string State;

		public bool Timed;

		public TMP_Text Text;

		public TMP_Text Outline;

		public float FitSize;

		public string Token;

		public bool PadText;

		public string Value;

		private mg_pl_IClipOwner m_owner;

		private RectTransform m_rect;

		private mg_pl_Clip m_parent;

		private int m_frame = -1;

		private bool m_playing = true;

		private bool m_scripted;

		private bool m_removed = true;

		private bool m_ready;

		private bool m_due;

		private int m_stateHash;

		private double m_x;

		private double m_y;

		private double m_rotation;

		private double m_xscale = 100.0;

		private double m_yscale = 100.0;

		private bool m_visible = true;

		private float m_alpha = 1f;

		private Color m_textColor;

		private Color m_outlineColor;

		private string m_defaultText;

		private Vector2 m_homePosition;

		private Quaternion m_homeRotation;

		private Vector3 m_homeScale;

		private mg_pl_Tone m_tone;

		private readonly List<mg_pl_Clip> m_children = new List<mg_pl_Clip>();

		private readonly List<mg_pl_Pic> m_pics = new List<mg_pl_Pic>();

		public bool Removed
		{
			get
			{
				return m_removed;
			}
		}

		public int CurrentFrame
		{
			get
			{
				return m_frame + 1;
			}
		}

		public double X
		{
			get
			{
				return m_x;
			}
			set
			{
				m_x = value;
				m_scripted = true;
				ApplyTransform();
			}
		}

		public double Y
		{
			get
			{
				return m_y;
			}
			set
			{
				m_y = value;
				m_scripted = true;
				ApplyTransform();
			}
		}

		public double Rotation
		{
			get
			{
				return m_rotation;
			}
			set
			{
				double num = value % 360.0;
				if (num > 180.0)
				{
					num -= 360.0;
				}
				else if (num < -180.0)
				{
					num += 360.0;
				}
				m_rotation = num;
				m_scripted = true;
				ApplyTransform();
			}
		}

		public double XScale
		{
			get
			{
				return m_xscale;
			}
			set
			{
				m_xscale = value;
				m_scripted = true;
				ApplyTransform();
			}
		}

		public double YScale
		{
			get
			{
				return m_yscale;
			}
			set
			{
				m_yscale = value;
				m_scripted = true;
				ApplyTransform();
			}
		}

		public bool Visible
		{
			get
			{
				return m_visible;
			}
			set
			{
				m_visible = value;
			}
		}

		public double Alpha
		{
			get
			{
				return m_alpha * 100f;
			}
			set
			{
				m_alpha = Mathf.Clamp01((float)(value / 100.0));
				m_scripted = true;
			}
		}

		public void SetPosition(double _x, double _y)
		{
			m_x = _x;
			m_y = _y;
			m_scripted = true;
			ApplyTransform();
		}

		private void ApplyTransform()
		{
			m_rect.anchoredPosition = new Vector2((float)m_x, (float)(0.0 - m_y));
			m_rect.localRotation = Quaternion.Euler(0f, 0f, (float)(0.0 - m_rotation));
			m_rect.localScale = new Vector3((float)(m_xscale * 0.01), (float)(m_yscale * 0.01), 1f);
		}

		private void ReadTransform()
		{
			Vector2 anchoredPosition = m_rect.anchoredPosition;
			Vector3 localScale = m_rect.localScale;
			float num = m_rect.localEulerAngles.z;
			if (num > 180f)
			{
				num -= 360f;
			}
			m_x = anchoredPosition.x;
			m_y = 0f - anchoredPosition.y;
			m_rotation = 0f - num;
			m_xscale = localScale.x * 100f;
			m_yscale = localScale.y * 100f;
			if (m_tone != null)
			{
				m_alpha = m_tone.Color.a;
			}
		}

		private void Prepare(mg_pl_Clip _parent)
		{
			m_parent = _parent;
			if (m_ready)
			{
				return;
			}
			m_ready = true;
			m_rect = (RectTransform)base.transform;
			m_homePosition = m_rect.anchoredPosition;
			m_homeRotation = m_rect.localRotation;
			m_homeScale = m_rect.localScale;
			m_tone = GetComponent<mg_pl_Tone>();
			if (Text != null)
			{
				m_textColor = Text.color;
				m_defaultText = Text.text;
				if (Outline != null)
				{
					m_outlineColor = Outline.color;
				}
			}
			if (Animator != null)
			{
				Animator.enabled = false;
				m_stateHash = Animator.StringToHash(State);
			}
			for (int i = 0; i < m_rect.childCount; i++)
			{
				Transform child = m_rect.GetChild(i);
				mg_pl_Clip component = child.GetComponent<mg_pl_Clip>();
				if (component != null)
				{
					component.Prepare(this);
					m_children.Add(component);
				}
				else
				{
					mg_pl_Pic component2 = child.GetComponent<mg_pl_Pic>();
					if (component2 != null)
					{
						m_pics.Add(component2);
					}
				}
			}
		}

		public void Setup(mg_pl_IClipOwner _owner)
		{
			m_owner = _owner;
			Prepare(null);
			base.gameObject.SetActive(false);
		}

		private mg_pl_IClipOwner Owner
		{
			get
			{
				mg_pl_Clip mg_pl_Clip = this;
				while (mg_pl_Clip.m_owner == null && mg_pl_Clip.m_parent != null)
				{
					mg_pl_Clip = mg_pl_Clip.m_parent;
				}
				return mg_pl_Clip.m_owner;
			}
		}

		private void Begin(bool _runActions)
		{
			m_removed = false;
			m_due = false;
			m_playing = true;
			m_scripted = false;
			m_visible = true;
			m_alpha = 1f;
			m_frame = -1;
			ReadTransform();
			base.gameObject.SetActive(true);
			if (Text != null)
			{
				ShowText(GetInitialText());
			}
			EnterFrame(0, false);
			if (_runActions)
			{
				RunFrameActions();
			}
		}

		private void End()
		{
			if (m_removed)
			{
				return;
			}
			m_removed = true;
			for (int num = m_children.Count - 1; num >= 0; num--)
			{
				m_children[num].End();
			}
			m_rect.anchoredPosition = m_homePosition;
			m_rect.localRotation = m_homeRotation;
			m_rect.localScale = m_homeScale;
		}

		public void SetPresent(bool _present)
		{
			if (_present == !m_removed)
			{
				return;
			}
			if (_present)
			{
				Begin(true);
			}
			else
			{
				End();
				base.gameObject.SetActive(false);
			}
		}

		public mg_pl_Clip Child(string _name)
		{
			for (int num = m_children.Count - 1; num >= 0; num--)
			{
				mg_pl_Clip mg_pl_Clip = m_children[num];
				if (!mg_pl_Clip.m_removed && mg_pl_Clip.Name == _name)
				{
					return mg_pl_Clip;
				}
			}
			return null;
		}

		public mg_pl_Clip Find(string _path)
		{
			mg_pl_Clip mg_pl_Clip = this;
			string[] array = _path.Split('.');
			foreach (string name in array)
			{
				if (mg_pl_Clip == null)
				{
					return null;
				}
				mg_pl_Clip = mg_pl_Clip.Child(name);
			}
			return mg_pl_Clip;
		}

		public void GotoAndStop(int _frame)
		{
			m_playing = false;
			Goto(_frame);
		}

		public int Label(string _label)
		{
			foreach (LabelMark label in Labels)
			{
				if (label.Label == _label)
				{
					return label.Frame;
				}
			}
			return 0;
		}

		public void GotoAndStop(string _label)
		{
			int num = Label(_label);
			if (num > 0)
			{
				GotoAndStop(num);
			}
		}

		public void GotoAndPlay(int _frame)
		{
			m_playing = true;
			Goto(_frame);
		}

		public void GotoAndPlay(string _label)
		{
			int num = Label(_label);
			if (num > 0)
			{
				GotoAndPlay(num);
			}
		}

		private void Goto(int _frame)
		{
			if (m_removed)
			{
				return;
			}
			int num = Mathf.Clamp(_frame, 1, Frames) - 1;
			if (num != m_frame)
			{
				EnterFrame(num, true);
			}
		}

		public void Tick()
		{
			if (m_removed)
			{
				return;
			}
			int count = m_children.Count;
			for (int i = 0; i < count; i++)
			{
				m_children[i].m_due = !m_children[i].m_removed;
			}
			if (m_playing && Frames > 1)
			{
				EnterFrame((m_frame + 1 < Frames) ? (m_frame + 1) : 0, true);
			}
			if (m_removed)
			{
				return;
			}
			for (int j = 0; j < count && !m_removed; j++)
			{
				if (m_children[j].m_due)
				{
					m_children[j].Tick();
				}
			}
		}

		private void EnterFrame(int _frame, bool _runActions)
		{
			m_frame = _frame;
			Sample();
			if (_runActions)
			{
				RunFrameActions();
			}
		}

		private void Sample()
		{
			if (Animator != null && Frames > 1)
			{
				if (!Animator.isInitialized)
				{
					Animator.Rebind();
				}
				Animator.Play(m_stateHash, 0, ((float)m_frame + 0.5f) / (float)Frames);
				Animator.Update(0f);
			}
			foreach (mg_pl_Clip child in m_children)
			{
				bool flag = !child.Timed || child.gameObject.activeSelf;
				if (!flag)
				{
					child.End();
				}
				else if (child.m_removed)
				{
					child.Begin(true);
				}
				else if (Animator != null && Frames > 1)
				{
					if (child.m_scripted)
					{
						child.ApplyTransform();
					}
					else
					{
						child.ReadTransform();
					}
				}
			}
		}

		private void RunFrameActions()
		{
			if (m_removed)
			{
				return;
			}
			int frame = m_frame;
			mg_pl_IClipOwner owner = (Sounds.Length > 0) ? Owner : null;
			if (owner != null)
			{
				foreach (SoundMark sound in Sounds)
				{
					if (sound.Frame == frame + 1)
					{
						owner.OnClipSound(sound.Sound, sound.Volume);
					}
				}
			}
			if (frame == m_frame && !m_removed)
			{
				RunActions();
			}
		}

		private void RunActions()
		{
			int frame = m_frame;
			foreach (ActionMark action in Actions)
			{
				if (action.Frame != frame + 1)
				{
					continue;
				}
				if (action.Action == mg_pl_EClipAction.Event)
				{
					mg_pl_IClipOwner owner = Owner;
					if (owner != null)
					{
						owner.OnClipEvent(this, action.Label);
					}
					if (m_removed || frame != m_frame)
					{
						return;
					}
					continue;
				}
				if (action.Action == mg_pl_EClipAction.GotoRandom)
				{
					m_playing = true;
					EnterFrame(UnityEngine.Random.Range(0, action.Target), false);
					return;
				}
				if (action.Levels > 0)
				{
					JumpAncestor(action);
					if (m_removed || frame != m_frame)
					{
						return;
					}
					continue;
				}
				m_playing = action.Action == mg_pl_EClipAction.Play || action.Action == mg_pl_EClipAction.GotoAndPlay;
				if (action.Target > 0 && action.Target - 1 != m_frame)
				{
					EnterFrame(action.Target - 1, false);
					return;
				}
			}
		}

		private void JumpAncestor(ActionMark _action)
		{
			mg_pl_Clip mg_pl_Clip = this;
			for (int i = 0; i < _action.Levels && mg_pl_Clip != null; i++)
			{
				mg_pl_Clip = mg_pl_Clip.m_parent;
			}
			if (mg_pl_Clip == null)
			{
				return;
			}
			if (_action.Action == mg_pl_EClipAction.ParentGotoAndPlay)
			{
				mg_pl_Clip.GotoAndPlay(_action.Label);
			}
			else
			{
				mg_pl_Clip.GotoAndStop(_action.Label);
			}
		}

		private string GetInitialText()
		{
			if (string.IsNullOrEmpty(Token) && string.IsNullOrEmpty(Value))
			{
				return m_defaultText;
			}
			mg_pl_IClipOwner owner = Owner;
			return ((owner != null) ? owner.GetClipText(this) : null) ?? string.Empty;
		}

		public void RefreshText()
		{
			if (m_removed)
			{
				return;
			}
			if (Text != null)
			{
				ShowText(GetInitialText());
			}
			foreach (mg_pl_Clip child in m_children)
			{
				child.RefreshText();
			}
		}

		public void SetText(string _text)
		{
			if (Text != null && !m_removed && Text.text != _text)
			{
				ShowText(_text ?? string.Empty);
			}
		}

		private void ShowText(string _text)
		{
			Text.text = _text;
			if (FitSize > 0f)
			{
				Fit();
			}
			if (Outline != null)
			{
				Outline.fontSize = Text.fontSize;
				Outline.text = _text;
			}
		}

		private void Fit()
		{
			Text.fontSize = FitSize;
			Rect rect = Text.rectTransform.rect;
			Vector2 preferredValues = Text.GetPreferredValues(Text.text, (Text.textWrappingMode == TextWrappingModes.NoWrap) ? float.PositiveInfinity : rect.width, float.PositiveInfinity);
			float num = Mathf.Max(preferredValues.x / rect.width, preferredValues.y / (rect.height + FitSize * 0.35f));
			for (int i = 0; i < 12 && num > 1f; i++)
			{
				Text.fontSize *= (Text.textWrappingMode == TextWrappingModes.NoWrap) ? (1f / num) : 0.94f;
				preferredValues = Text.GetPreferredValues(Text.text, (Text.textWrappingMode == TextWrappingModes.NoWrap) ? float.PositiveInfinity : rect.width, float.PositiveInfinity);
				num = Mathf.Max(preferredValues.x / rect.width, preferredValues.y / (rect.height + FitSize * 0.35f));
			}
		}

		public void Paint(Color _color)
		{
			if (m_removed)
			{
				return;
			}
			if (m_tone != null)
			{
				Color color = m_tone.Color;
				color.a = 1f;
				_color *= color;
			}
			_color.a *= m_visible ? m_alpha : 0f;
			foreach (mg_pl_Pic pic in m_pics)
			{
				pic.Paint(_color);
			}
			if (Text != null)
			{
				PaintText(Text, m_textColor * _color);
				if (Outline != null)
				{
					PaintText(Outline, m_outlineColor * _color);
				}
			}
			foreach (mg_pl_Clip child in m_children)
			{
				child.Paint(_color);
			}
		}

		private static void PaintText(TMP_Text _text, Color _color)
		{
			if (_text.color != _color)
			{
				_text.color = _color;
			}
		}
	}
}
