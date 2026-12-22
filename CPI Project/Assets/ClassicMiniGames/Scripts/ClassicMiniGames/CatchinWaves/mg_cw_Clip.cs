using System;
using System.Collections.Generic;
using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UI;

namespace CatchinWaves
{
	public partial class mg_cw_Clip : MonoBehaviour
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

			public mg_cw_EAction Action;

			public int Target;

			public int Levels;

			public string Label;
		}

		[Serializable]
		public class SoundMark
		{
			public int Frame;

			public string Sound;

			public int Loops;
		}

		[AutoStaticsCleanup]
		public static Action<mg_cw_Clip> FrameScript;

		[AutoStaticsCleanup]
		public static Action<string, int> FrameSound;

		[AutoStaticsCleanup]
		public static Func<mg_cw_Clip, string> InitText;

		public string Name;

		public int Id = -1;

		public int Depth;

		public int Frames = 1;

		public LabelMark[] Labels = new LabelMark[0];

		public ActionMark[] Actions = new ActionMark[0];

		public SoundMark[] Sounds = new SoundMark[0];

		public Animator Animator;

		public string State;

		public bool Timed;

		public bool Dormant;

		public bool IsButton;

		public string ReleaseSound;

		public Rect HitRect;

		public TMP_Text Text;

		public TMP_Text Shadow;

		public float FitSize;

		public string Token;

		public bool Upper;

		public int TextId;

		public RectTransform ClipBox;

		[NonSerialized]
		public Action<mg_cw_Clip> OnRelease;

		[NonSerialized]
		public Action<mg_cw_Clip> OnEnterFrame;

		[NonSerialized]
		public object Data;

		private RectTransform m_rect;

		private mg_cw_Clip m_parent;

		private int m_frame = -1;

		private bool m_playing = true;

		private bool m_scripted;

		private bool m_removed = true;

		private bool m_dynamic;

		private bool m_ready;

		private bool m_loaded;

		private int m_stateHash;

		private double m_x;

		private double m_y;

		private double m_rotation;

		private double m_xscale = 100.0;

		private double m_yscale = 100.0;

		private bool m_visible = true;

		private float m_alpha = 1f;

		private bool m_hasTint;

		private Color m_tint;

		private Color m_textColor;

		private Color m_shadowColor;

		private string m_defaultText;

		private Vector2 m_homePosition;

		private Quaternion m_homeRotation;

		private Vector3 m_homeScale;

		private mg_cw_Tone m_tone;

		private readonly List<mg_cw_Clip> m_children = new List<mg_cw_Clip>();

		private readonly List<mg_cw_Pic> m_pics = new List<mg_cw_Pic>();

		public mg_cw_Clip Parent
		{
			get
			{
				return m_parent;
			}
		}

		public bool Removed
		{
			get
			{
				return m_removed;
			}
		}

		public bool Loaded
		{
			get
			{
				return m_loaded && !m_removed;
			}
		}

		public int CurrentFrame
		{
			get
			{
				return m_frame + 1;
			}
		}

		public int TotalFrames
		{
			get
			{
				return Frames;
			}
		}

		public bool Playing
		{
			get
			{
				return m_playing;
			}
		}

		public string CurrentLabel
		{
			get
			{
				string result = null;
				int num = -1;
				foreach (LabelMark label in Labels)
				{
					if (label.Frame <= m_frame + 1 && label.Frame > num)
					{
						num = label.Frame;
						result = label.Label;
					}
				}
				return result;
			}
		}

		public List<mg_cw_Clip> Children
		{
			get
			{
				List<mg_cw_Clip> list = new List<mg_cw_Clip>(m_children.Count);
				foreach (mg_cw_Clip child in m_children)
				{
					if (!child.m_removed)
					{
						list.Add(child);
					}
				}
				return list;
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

		internal mg_cw_M Matrix
		{
			get
			{
				return mg_cw_M.FromProps(m_x, m_y, m_rotation, m_xscale, m_yscale);
			}
		}

		internal mg_cw_M WorldMatrix
		{
			get
			{
				mg_cw_M mg_cw_M = Matrix;
				for (mg_cw_Clip parent = m_parent; parent != null; parent = parent.m_parent)
				{
					mg_cw_M = mg_cw_M.Concat(mg_cw_M, parent.Matrix);
				}
				return mg_cw_M;
			}
		}

		public void SetPosition(double _x, double _y)
		{
			m_x = _x;
			m_y = _y;
			m_scripted = true;
			ApplyTransform();
		}

		public void SetScale(double _s)
		{
			m_xscale = _s;
			m_yscale = _s;
			m_scripted = true;
			ApplyTransform();
		}

		public void SetTint(Color _color)
		{
			m_tint = _color;
			m_hasTint = true;
		}

		public bool FromTimeline
		{
			get
			{
				return !m_dynamic;
			}
		}

		private Vector2 ClipOffset
		{
			get
			{
				return (ClipBox != null) ? ClipBox.anchoredPosition : Vector2.zero;
			}
		}

		private Transform SortTransform
		{
			get
			{
				return (ClipBox != null) ? ClipBox : m_rect;
			}
		}

		public void ClipTo(double _x, double _y, double _width, double _height)
		{
			if (!m_removed && ClipBox != null)
			{
				ClipBox.sizeDelta = new Vector2((float)_width, (float)_height);
				ClipBox.anchoredPosition = new Vector2((float)_x, 0f - (float)_y);
				ApplyTransform();
			}
		}

		public void SetDepth(int _depth)
		{
			if (Depth != _depth && m_parent != null)
			{
				Depth = _depth;
				m_parent.m_children.Remove(this);
				SortTransform.SetAsLastSibling();
				m_parent.Insert(this);
			}
		}

		private void ApplyTransform()
		{
			m_rect.anchoredPosition = new Vector2((float)m_x, (float)(0.0 - m_y)) - ClipOffset;
			m_rect.localRotation = Quaternion.Euler(0f, 0f, (float)(0.0 - m_rotation));
			m_rect.localScale = new Vector3((float)(m_xscale * 0.01), (float)(m_yscale * 0.01), 1f);
		}

		private void ReadTransform()
		{
			Vector2 anchoredPosition = m_rect.anchoredPosition + ClipOffset;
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
				m_alpha = m_tone.Multiply.a;
			}
		}

		private void Prepare(mg_cw_Clip _parent)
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
			m_tone = GetComponent<mg_cw_Tone>();
			if (Text != null)
			{
				m_textColor = Text.color;
				m_defaultText = Text.text;
				if (Shadow != null)
				{
					m_shadowColor = Shadow.color;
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
				mg_cw_Clip component = child.GetComponent<mg_cw_Clip>();
				if (component == null && child.GetComponent<RectMask2D>() != null)
				{
					component = child.GetChild(0).GetComponent<mg_cw_Clip>();
				}
				if (component != null)
				{
					component.Prepare(this);
					m_children.Add(component);
				}
				else
				{
					mg_cw_Pic component2 = child.GetComponent<mg_cw_Pic>();
					if (component2 != null)
					{
						m_pics.Add(component2);
					}
				}
			}
		}

		public void BeginRoot()
		{
			Prepare(null);
			Begin(true);
		}

		private void Begin(bool _runActions)
		{
			m_removed = false;
			m_playing = true;
			m_scripted = false;
			m_visible = true;
			m_hasTint = false;
			m_alpha = 1f;
			m_frame = -1;
			m_loaded = !Dormant;
			OnEnterFrame = null;
			OnRelease = null;
			Data = null;
			ReadTransform();
			base.gameObject.SetActive(!Dormant);
			if (Text != null)
			{
				string text = (InitText != null) ? InitText(this) : null;
				ShowText(text ?? m_defaultText);
			}
			if (Dormant)
			{
				return;
			}
			if (IsButton)
			{
				m_playing = false;
			}
			EnterFrame(0, false);
			if (_runActions && !IsButton)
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
			m_loaded = false;
			for (int num = m_children.Count - 1; num >= 0; num--)
			{
				mg_cw_Clip mg_cw_Clip = m_children[num];
				mg_cw_Clip.End();
				if (mg_cw_Clip.m_dynamic)
				{
					m_children.RemoveAt(num);
					UnityEngine.Object.Destroy(mg_cw_Clip.gameObject);
				}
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

		public void Load()
		{
			if (m_removed)
			{
				return;
			}
			base.gameObject.SetActive(true);
			m_loaded = true;
			m_playing = true;
			EnterFrame(0, true);
		}

		public mg_cw_Clip Attach(mg_cw_Clip _prefab, string _name, int _depth)
		{
			mg_cw_Clip mg_cw_Clip = AttachDormant(_prefab, _name, _depth);
			if (mg_cw_Clip != null)
			{
				mg_cw_Clip.Begin(true);
			}
			return mg_cw_Clip;
		}

		public mg_cw_Clip AttachDormant(mg_cw_Clip _prefab, string _name, int _depth)
		{
			if (_prefab == null)
			{
				return null;
			}
			RemoveAt(_depth);
			mg_cw_Clip mg_cw_Clip = Instantiate(_prefab, m_rect, false);
			mg_cw_Clip.name = _name;
			mg_cw_Clip.Name = _name;
			mg_cw_Clip.Depth = _depth;
			mg_cw_Clip.m_dynamic = true;
			mg_cw_Clip.Prepare(this);
			Insert(mg_cw_Clip);
			return mg_cw_Clip;
		}

		public mg_cw_Clip AttachEmpty(string _name, int _depth)
		{
			RemoveAt(_depth);
			GameObject gameObject = new GameObject(_name, typeof(RectTransform), typeof(mg_cw_Clip));
			RectTransform rectTransform = (RectTransform)gameObject.transform;
			rectTransform.SetParent(m_rect, false);
			rectTransform.anchorMin = new Vector2(0f, 1f);
			rectTransform.anchorMax = new Vector2(0f, 1f);
			rectTransform.pivot = new Vector2(0f, 1f);
			rectTransform.sizeDelta = Vector2.zero;
			mg_cw_Clip component = gameObject.GetComponent<mg_cw_Clip>();
			component.Name = _name;
			component.Depth = _depth;
			component.m_dynamic = true;
			component.Prepare(this);
			Insert(component);
			component.Begin(true);
			return component;
		}

		private void RemoveAt(int _depth)
		{
			for (int num = m_children.Count - 1; num >= 0; num--)
			{
				if (m_children[num].Depth == _depth && !m_children[num].m_removed)
				{
					m_children[num].Remove();
				}
			}
		}

		private void Insert(mg_cw_Clip _clip)
		{
			int num = m_children.Count;
			while (num > 0 && m_children[num - 1].Depth > _clip.Depth)
			{
				num--;
			}
			if (num < m_children.Count)
			{
				_clip.SortTransform.SetSiblingIndex(m_children[num].SortTransform.GetSiblingIndex());
			}
			m_children.Insert(num, _clip);
		}

		public void Begin()
		{
			Begin(true);
		}

		public void Remove()
		{
			if (m_removed)
			{
				return;
			}
			End();
			if (m_dynamic)
			{
				if (m_parent != null)
				{
					m_parent.m_children.Remove(this);
				}
				UnityEngine.Object.Destroy(base.gameObject);
			}
			else
			{
				base.gameObject.SetActive(false);
			}
		}

		public mg_cw_Clip Child(string _name)
		{
			for (int num = m_children.Count - 1; num >= 0; num--)
			{
				mg_cw_Clip mg_cw_Clip = m_children[num];
				if (!mg_cw_Clip.m_removed && mg_cw_Clip.Name == _name)
				{
					return mg_cw_Clip;
				}
			}
			return null;
		}

		public mg_cw_Clip Find(string _path)
		{
			mg_cw_Clip mg_cw_Clip = this;
			string[] array = _path.Split('.');
			foreach (string name in array)
			{
				if (mg_cw_Clip == null)
				{
					return null;
				}
				mg_cw_Clip = mg_cw_Clip.Child(name);
			}
			return mg_cw_Clip;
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
			if (!m_loaded)
			{
				return;
			}
			int num = Mathf.Clamp(_frame, 1, Frames) - 1;
			if (num != m_frame)
			{
				EnterFrame(num, true);
			}
		}

		[NoAutoStaticsCleanup]
		private static readonly Predicate<mg_cw_Clip> IsLoaded = (mg_cw_Clip _clip) => _clip.Loaded;

		public void Tick()
		{
			if (!Loaded)
			{
				return;
			}
			if (m_playing && Frames > 1)
			{
				EnterFrame((m_frame + 1 < Frames) ? (m_frame + 1) : 0, true);
			}
			if (m_removed)
			{
				return;
			}
			if (OnEnterFrame != null)
			{
				OnEnterFrame(this);
			}
			if (m_removed)
			{
				return;
			}
			if (m_children.Count == 0)
			{
				return;
			}
			foreach (mg_cw_Clip child in m_children.FindAll(IsLoaded))
			{
				child.Tick();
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
			foreach (mg_cw_Clip child in m_children.ToArray())
			{
				if (child.m_dynamic)
				{
					continue;
				}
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
			if (FrameSound != null)
			{
				foreach (SoundMark sound in Sounds)
				{
					if (sound.Frame == frame + 1)
					{
						FrameSound(sound.Sound, sound.Loops);
					}
				}
			}
			if (FrameScript != null)
			{
				FrameScript(this);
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
				if (action.Levels > 0)
				{
					JumpAncestor(action);
					if (m_removed || frame != m_frame)
					{
						return;
					}
					continue;
				}
				m_playing = action.Action == mg_cw_EAction.Play || action.Action == mg_cw_EAction.GotoAndPlay;
				if (action.Target > 0 && action.Target - 1 != m_frame)
				{
					EnterFrame(action.Target - 1, false);
					return;
				}
			}
		}

		private void JumpAncestor(ActionMark _action)
		{
			mg_cw_Clip mg_cw_Clip = this;
			for (int i = 0; i < _action.Levels && mg_cw_Clip != null; i++)
			{
				mg_cw_Clip = mg_cw_Clip.m_parent;
			}
			if (mg_cw_Clip == null)
			{
				return;
			}
			if (_action.Action == mg_cw_EAction.ParentGotoAndPlay)
			{
				mg_cw_Clip.GotoAndPlay(_action.Label);
			}
			else
			{
				mg_cw_Clip.GotoAndStop(_action.Label);
			}
		}

		public void SetText(string _text)
		{
			string text = _text ?? string.Empty;
			if (Text != null && Text.text != text)
			{
				ShowText(text);
			}
		}

		private void ShowText(string _text)
		{
			Text.text = _text;
			Fit();
			if (Shadow != null)
			{
				Shadow.fontSize = Text.fontSize;
				Shadow.text = _text;
			}
		}

		private void Fit()
		{
			if (FitSize <= 0f)
			{
				return;
			}
			Text.fontSize = FitSize;
			Text.ForceMeshUpdate();
			float width = Text.rectTransform.rect.width;
			float preferredWidth = Text.preferredWidth;
			if (preferredWidth > width)
			{
				Text.fontSize = FitSize * width / preferredWidth;
			}
		}

		public void Paint(Color _multiply, Color _add, Color _tint)
		{
			if (m_removed)
			{
				return;
			}
			if (m_tone != null)
			{
				float a = _multiply.a;
				Blend(m_tone, ref _multiply, ref _add);
				_multiply.a = a;
			}
			_multiply.a *= m_alpha;
			if (!m_visible)
			{
				_multiply.a = 0f;
			}
			if (m_hasTint)
			{
				_tint = m_tint;
			}
			foreach (mg_cw_Pic pic in m_pics)
			{
				pic.Paint(_multiply, _add, _tint);
			}
			if (Text != null)
			{
				PaintText(Text, m_textColor, _multiply, _add);
				if (Shadow != null)
				{
					PaintText(Shadow, m_shadowColor, _multiply, _add);
				}
			}
			foreach (mg_cw_Clip child in m_children)
			{
				child.Paint(_multiply, _add, _tint);
			}
		}

		private static void PaintText(TMP_Text _text, Color _color, Color _multiply, Color _add)
		{
			Color color = new Color(Mathf.Clamp01(_color.r * _multiply.r + _add.r), Mathf.Clamp01(_color.g * _multiply.g + _add.g), Mathf.Clamp01(_color.b * _multiply.b + _add.b), Mathf.Clamp01(_color.a * _multiply.a + _add.a));
			if (_text.color != color)
			{
				_text.color = color;
			}
		}

		public static void Blend(mg_cw_Tone _tone, ref Color _multiply, ref Color _add)
		{
			_add = new Color(_tone.Add.r * _multiply.r + _add.r, _tone.Add.g * _multiply.g + _add.g, _tone.Add.b * _multiply.b + _add.b, _tone.Add.a * _multiply.a + _add.a);
			_multiply *= _tone.Multiply;
		}

		internal bool Bounds(mg_cw_M _toSpace, ref double _x0, ref double _y0, ref double _x1, ref double _y1)
		{
			bool result = false;
			foreach (mg_cw_Pic pic in m_pics)
			{
				if (pic.Bounds(_toSpace, ref _x0, ref _y0, ref _x1, ref _y1))
				{
					result = true;
				}
			}
			foreach (mg_cw_Clip child in m_children)
			{
				if (!child.m_removed && child.Text == null && child.Bounds(mg_cw_M.Concat(child.Matrix, _toSpace), ref _x0, ref _y0, ref _x1, ref _y1))
				{
					result = true;
				}
			}
			return result;
		}

		public bool ParentBounds(out double _x0, out double _y0, out double _x1, out double _y1)
		{
			_x0 = double.MaxValue;
			_y0 = double.MaxValue;
			_x1 = double.MinValue;
			_y1 = double.MinValue;
			return Bounds(Matrix, ref _x0, ref _y0, ref _x1, ref _y1);
		}

		public bool WorldBounds(out double _x0, out double _y0, out double _x1, out double _y1)
		{
			_x0 = double.MaxValue;
			_y0 = double.MaxValue;
			_x1 = double.MinValue;
			_y1 = double.MinValue;
			return Bounds(WorldMatrix, ref _x0, ref _y0, ref _x1, ref _y1);
		}

		public double Width
		{
			get
			{
				double _x;
				double _y;
				double _x2;
				double _y2;
				if (!ParentBounds(out _x, out _y, out _x2, out _y2))
				{
					return 0.0;
				}
				return _x2 - _x;
			}
		}

		public double Height
		{
			get
			{
				double _x;
				double _y;
				double _x2;
				double _y2;
				if (!ParentBounds(out _x, out _y, out _x2, out _y2))
				{
					return 0.0;
				}
				return _y2 - _y;
			}
		}

		public bool HitTestPoint(double _x, double _y, bool _shape)
		{
			if (!_shape)
			{
				double _x2;
				double _y2;
				double _x3;
				double _y3;
				if (!WorldBounds(out _x2, out _y2, out _x3, out _y3))
				{
					return false;
				}
				return _x >= _x2 && _x <= _x3 && _y >= _y2 && _y <= _y3;
			}
			return ShapeHit(WorldMatrix.Inverse(), _x, _y);
		}

		private bool ShapeHit(mg_cw_M _inverse, double _x, double _y)
		{
			double ox;
			double oy;
			_inverse.Apply(_x, _y, out ox, out oy);
			foreach (mg_cw_Pic pic in m_pics)
			{
				if (pic.ShapeHit((float)ox, (float)oy))
				{
					return true;
				}
			}
			foreach (mg_cw_Clip child in m_children)
			{
				if (!child.m_removed && child.Text == null && child.ShapeHit(mg_cw_M.Concat(_inverse, child.Matrix.Inverse()), _x, _y))
				{
					return true;
				}
			}
			return false;
		}

		public bool HitTest(mg_cw_Clip _other)
		{
			double _x;
			double _y;
			double _x2;
			double _y2;
			double _x3;
			double _y3;
			double _x4;
			double _y4;
			if (_other == null || !WorldBounds(out _x, out _y, out _x2, out _y2) || !_other.WorldBounds(out _x3, out _y3, out _x4, out _y4))
			{
				return false;
			}
			return _x <= _x4 && _x2 >= _x3 && _y <= _y4 && _y2 >= _y3;
		}

		public void LocalToGlobal(ref double _x, ref double _y)
		{
			double ox;
			double oy;
			WorldMatrix.Apply(_x, _y, out ox, out oy);
			_x = ox;
			_y = oy;
		}

		public void GlobalToLocal(ref double _x, ref double _y)
		{
			double ox;
			double oy;
			WorldMatrix.Inverse().Apply(_x, _y, out ox, out oy);
			_x = ox;
			_y = oy;
		}

		public bool VisibleInTree
		{
			get
			{
				for (mg_cw_Clip mg_cw_Clip = this; mg_cw_Clip != null; mg_cw_Clip = mg_cw_Clip.m_parent)
				{
					if (!mg_cw_Clip.m_visible || mg_cw_Clip.m_removed)
					{
						return false;
					}
				}
				return true;
			}
		}

		public void CollectButtons(List<mg_cw_Clip> _list)
		{
			if (!m_visible || m_removed)
			{
				return;
			}
			if (IsButton)
			{
				_list.Add(this);
			}
			foreach (mg_cw_Clip child in m_children)
			{
				child.CollectButtons(_list);
			}
		}

		public bool HitArea(double _x, double _y)
		{
			double ox;
			double oy;
			WorldMatrix.Inverse().Apply(_x, _y, out ox, out oy);
			return HitRect.Contains(new Vector2((float)ox, (float)oy));
		}

		public void ButtonState(int _state)
		{
			if (IsButton)
			{
				int num = Mathf.Clamp(_state, 0, 2);
				if (num != m_frame)
				{
					EnterFrame(num, false);
				}
			}
		}
	}
}
