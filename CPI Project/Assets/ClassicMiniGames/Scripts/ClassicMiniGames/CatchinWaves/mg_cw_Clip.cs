using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CatchinWaves
{
	internal sealed class mg_cw_Clip
	{
		private sealed class Pic
		{
			public RectTransform Rect;

			public Image Image;

			public Image Tint;

			public mg_cw_Img Img;

			public int Depth;
		}

		private const int TIMELINE_BASE = -16384;

		public static mg_cw_Assets Assets;

		public static Action<mg_cw_Clip> FrameScript;

		public static Action<string, int> FrameSound;

		public static Func<mg_cw_Lib, int, string, string> TextInit;

		public readonly RectTransform Rect;

		public readonly string Name;

		public mg_cw_Clip Parent;

		public mg_cw_Sym Sym;

		public int Depth;

		public int Inst = -1;

		public int Ref = -1;

		public bool FromTimeline;

		public bool Scripted;

		public TMP_Text Text;

		public mg_cw_TextDef TextDef;

		public Action<mg_cw_Clip> OnRelease;

		public Action<mg_cw_Clip> OnEnterFrame;

		public object Data;

		private mg_cw_Lib m_lib;

		private int m_frame = -1;

		private bool m_playing = true;

		private int m_hold;

		private int m_shown = -1;

		private double m_x;

		private double m_y;

		private double m_rotation;

		private double m_xscale = 100.0;

		private double m_yscale = 100.0;

		private bool m_visible = true;

		private Color m_mult = Color.white;

		private Color m_add = new Color(0f, 0f, 0f, 0f);

		private Color m_tint = Color.white;

		private bool m_hasTint;

		private bool m_removed;

		private readonly List<Pic> m_pics = new List<Pic>();

		private readonly List<mg_cw_Clip> m_children = new List<mg_cw_Clip>();

		private bool m_orderDirty;

		private bool m_building;

		public mg_cw_Clip(string _name, mg_cw_Clip _parent, mg_cw_Sym _sym, int _depth)
		{
			Name = _name;
			Sym = _sym;
			Depth = _depth;
			GameObject gameObject = new GameObject(string.IsNullOrEmpty(_name) ? "clip" : _name, typeof(RectTransform));
			Rect = (RectTransform)gameObject.transform;
			Rect.anchorMin = new Vector2(0f, 1f);
			Rect.anchorMax = new Vector2(0f, 1f);
			Rect.pivot = new Vector2(0f, 1f);
			Rect.sizeDelta = Vector2.zero;
			if (_parent != null)
			{
				_parent.AddChild(this);
			}
			if (Sym != null)
			{
				EnterFrame(0, _parent != null || !s_deferFirst);
			}
		}

		private static bool s_deferFirst;

		public static mg_cw_Clip Root(RectTransform _parent)
		{
			mg_cw_Clip mg_cw_Clip = new mg_cw_Clip("root", null, null, 0);
			mg_cw_Clip.Rect.SetParent(_parent, false);
			return mg_cw_Clip;
		}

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

		public int TotalFrames
		{
			get
			{
				return (Sym != null) ? Sym.Count : 1;
			}
		}

		public bool Playing
		{
			get
			{
				return m_playing;
			}
		}

		public int HoldTime
		{
			get
			{
				return m_hold;
			}
		}

		public string CurrentLabel
		{
			get
			{
				if (Sym == null)
				{
					return null;
				}
				string result = null;
				int num = -1;
				foreach (KeyValuePair<string, int> label in Sym.Labels)
				{
					if (label.Value <= m_frame + 1 && label.Value > num)
					{
						num = label.Value;
						result = label.Key;
					}
				}
				return result;
			}
		}

		public List<mg_cw_Clip> Children
		{
			get
			{
				return m_children;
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
				Scripted = true;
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
				Scripted = true;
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
				Scripted = true;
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
				Scripted = true;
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
				Scripted = true;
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
				if (m_visible != value && !m_removed)
				{
					m_visible = value;
					Rect.gameObject.SetActive(value);
				}
			}
		}

		public double Alpha
		{
			get
			{
				return m_mult.a * 100f;
			}
			set
			{
				m_mult.a = Mathf.Clamp01((float)(value / 100.0));
				Scripted = true;
				RefreshColor();
			}
		}

		public mg_cw_M Matrix
		{
			get
			{
				return mg_cw_M.FromProps(m_x, m_y, m_rotation, m_xscale, m_yscale);
			}
		}

		public mg_cw_M WorldMatrix
		{
			get
			{
				mg_cw_M mg_cw_M = Matrix;
				for (mg_cw_Clip parent = Parent; parent != null; parent = parent.Parent)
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
			Scripted = true;
			ApplyTransform();
		}

		public void SetScale(double _s)
		{
			m_xscale = _s;
			m_yscale = _s;
			Scripted = true;
			ApplyTransform();
		}

		public void SetTint(Color _color)
		{
			m_tint = _color;
			m_hasTint = true;
			RefreshColor();
		}

		private RectTransform m_clipBox;

		private float m_clipX;

		private float m_clipY;

		public Transform SortTransform
		{
			get
			{
				return (m_clipBox != null) ? (Transform)m_clipBox : Rect;
			}
		}

		public void ClipTo(double _x, double _y, double _width, double _height)
		{
			if (m_removed || Parent == null)
			{
				return;
			}
			if (m_clipBox == null)
			{
				GameObject gameObject = new GameObject("clip", typeof(RectTransform));
				m_clipBox = (RectTransform)gameObject.transform;
				m_clipBox.SetParent(Parent.Rect, false);
				m_clipBox.anchorMin = new Vector2(0f, 1f);
				m_clipBox.anchorMax = new Vector2(0f, 1f);
				m_clipBox.pivot = new Vector2(0f, 1f);
				gameObject.AddComponent<RectMask2D>();
				Rect.SetParent(m_clipBox, false);
				Parent.m_orderDirty = true;
				Parent.SortChildren();
			}
			m_clipX = (float)_x;
			m_clipY = (float)_y;
			m_clipBox.sizeDelta = new Vector2((float)_width, (float)_height);
			m_clipBox.anchoredPosition = new Vector2(m_clipX, 0f - m_clipY);
			ApplyTransform();
		}

		public void SetDepth(int _depth)
		{
			if (Depth != _depth && Parent != null)
			{
				Depth = _depth;
				Parent.m_orderDirty = true;
				Parent.SortChildren();
			}
		}

		private void ApplyTransform()
		{
			if (m_removed)
			{
				return;
			}
			Rect.localPosition = new Vector3((float)m_x - m_clipX, m_clipY - (float)m_y, 0f);
			Rect.localRotation = Quaternion.Euler(0f, 0f, (float)(0.0 - m_rotation));
			Rect.localScale = new Vector3((float)(m_xscale * 0.01), (float)(m_yscale * 0.01), 1f);
		}

		private void SetFromMatrix(mg_cw_M _m)
		{
			_m.ToProps(out m_x, out m_y, out m_rotation, out m_xscale, out m_yscale);
			ApplyTransform();
		}

		private Color EffectiveMult()
		{
			Color result = m_mult;
			for (mg_cw_Clip parent = Parent; parent != null; parent = parent.Parent)
			{
				result.r *= parent.m_mult.r;
				result.g *= parent.m_mult.g;
				result.b *= parent.m_mult.b;
				result.a *= parent.m_mult.a;
			}
			return result;
		}

		private Color EffectiveAdd()
		{
			Color result = m_add;
			for (mg_cw_Clip parent = Parent; parent != null; parent = parent.Parent)
			{
				result.r = result.r * parent.m_mult.r + parent.m_add.r;
				result.g = result.g * parent.m_mult.g + parent.m_add.g;
				result.b = result.b * parent.m_mult.b + parent.m_add.b;
				result.a = result.a * parent.m_mult.a + parent.m_add.a;
			}
			return result;
		}

		private void ApplyAdd(Image _image, Color _add)
		{
			Material material = (Assets != null) ? Assets.AddMaterial(_add) : null;
			if (_image.material != ((material != null) ? material : _image.defaultMaterial))
			{
				_image.material = material;
			}
		}

		private Color EffectiveTint()
		{
			for (mg_cw_Clip mg_cw_Clip = this; mg_cw_Clip != null; mg_cw_Clip = mg_cw_Clip.Parent)
			{
				if (mg_cw_Clip.m_hasTint)
				{
					return mg_cw_Clip.m_tint;
				}
			}
			return (Assets != null) ? Assets.PenguinColor : Color.black;
		}

		public void RefreshColor()
		{
			Color color = EffectiveMult();
			Color color2 = EffectiveTint();
			Color add = EffectiveAdd();
			foreach (Pic pic in m_pics)
			{
				pic.Image.color = color;
				ApplyAdd(pic.Image, add);
				if (pic.Tint != null)
				{
					pic.Tint.color = new Color(color2.r * color.r, color2.g * color.g, color2.b * color.b, color.a);
				}
			}
			if (Text != null)
			{
				Color color3 = (TextDef != null) ? TextDef.Color : Color.white;
				Text.color = new Color(Mathf.Clamp01(color3.r * color.r + add.r), Mathf.Clamp01(color3.g * color.g + add.g), Mathf.Clamp01(color3.b * color.b + add.b), Mathf.Clamp01(color3.a * color.a + add.a));
				if (m_glowTexts != null)
				{
					for (int i = 0; i < m_glowTexts.Count; i++)
					{
						Color color4 = m_glowColors[i];
						m_glowTexts[i].color = new Color(Mathf.Clamp01(color4.r * color.r + add.r), Mathf.Clamp01(color4.g * color.g + add.g), Mathf.Clamp01(color4.b * color.b + add.b), Mathf.Clamp01(color4.a * color.a + add.a));
					}
				}
			}
			foreach (mg_cw_Clip child in m_children)
			{
				child.RefreshColor();
			}
		}

		public void AddChild(mg_cw_Clip _child)
		{
			_child.Parent = this;
			_child.Rect.SetParent(Rect, false);
			m_children.Add(_child);
			m_orderDirty = true;
			_child.RefreshColor();
			SortChildren();
		}

		public mg_cw_Clip Attach(mg_cw_Sym _sym, string _name, int _depth)
		{
			if (_sym == null)
			{
				return null;
			}
			RemoveAtDepth(_depth);
			return new mg_cw_Clip(_name, this, _sym, _depth);
		}

		public mg_cw_Clip AddText(mg_cw_Lib _lib, int _id, string _name, int _depth, string _text)
		{
			mg_cw_Clip mg_cw_Clip = new mg_cw_Clip(_name, null, null, _depth);
			mg_cw_Clip.MakeText(_lib, _id);
			AddChild(mg_cw_Clip);
			mg_cw_Clip.SetText(_text);
			return mg_cw_Clip;
		}

		public mg_cw_Clip CreateEmpty(string _name, int _depth)
		{
			RemoveAtDepth(_depth);
			return new mg_cw_Clip(_name, this, null, _depth);
		}

		private void RemoveAtDepth(int _depth)
		{
			for (int num = m_children.Count - 1; num >= 0; num--)
			{
				if (m_children[num].Depth == _depth)
				{
					m_children[num].Remove();
				}
			}
		}

		public void Load(mg_cw_Sym _sym)
		{
			Sym = _sym;
			m_frame = -1;
			m_playing = true;
			if (Sym != null)
			{
				EnterFrame(0, true);
			}
		}

		public void Remove()
		{
			if (m_removed)
			{
				return;
			}
			m_removed = true;
			foreach (mg_cw_Clip item in new List<mg_cw_Clip>(m_children))
			{
				item.Remove();
			}
			if (Parent != null)
			{
				Parent.m_children.Remove(this);
			}
			if (Rect != null)
			{
				UnityEngine.Object.Destroy(SortTransform.gameObject);
			}
		}

		public mg_cw_Clip Child(string _name)
		{
			for (int num = m_children.Count - 1; num >= 0; num--)
			{
				mg_cw_Clip mg_cw_Clip = m_children[num];
				if (mg_cw_Clip.Name == _name && !mg_cw_Clip.m_removed)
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

		public void GotoAndStop(string _label)
		{
			if (Sym == null)
			{
				return;
			}
			int num = Sym.Label(_label);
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
			if (Sym == null)
			{
				return;
			}
			int num = Sym.Label(_label);
			if (num > 0)
			{
				GotoAndPlay(num);
			}
		}

		private void Goto(int _frame)
		{
			if (Sym == null || m_removed)
			{
				return;
			}
			int num = Mathf.Clamp(_frame, 1, Sym.Count) - 1;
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
			if (Sym != null)
			{
				if (m_playing && Sym.Count > 1)
				{
					EnterFrame((m_frame + 1 < Sym.Count) ? (m_frame + 1) : 0, true);
				}
				else
				{
					m_hold++;
					RefreshPics();
				}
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
			mg_cw_Clip[] array = m_children.ToArray();
			foreach (mg_cw_Clip mg_cw_Clip in array)
			{
				if (!mg_cw_Clip.m_removed)
				{
					mg_cw_Clip.Tick();
				}
			}
		}

		private void EnterFrame(int _frame, bool _runActions)
		{
			m_frame = _frame;
			m_hold = 0;
			m_shown = -1;
			Build();
			if (_runActions)
			{
				RunFrameActions();
			}
		}

		private void RunFrameActions()
		{
			if (Sym == null || m_removed)
			{
				return;
			}
			{
				int frame = m_frame;
				if (Sym.Sounds != null && Sym.Sounds[m_frame + 1] != null && FrameSound != null)
				{
					foreach (KeyValuePair<string, int> item in Sym.Sounds[m_frame + 1])
					{
						FrameSound(item.Key, item.Value);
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
		}

		private void RunActions()
		{
			List<mg_cw_Act> list = Sym.Acts[m_frame + 1];
			if (list == null)
			{
				return;
			}
			int frame = m_frame;
			foreach (mg_cw_Act item in list)
			{
				switch (item.Op)
				{
				case "stop":
					m_playing = false;
					break;
				case "play":
					m_playing = true;
					break;
				case "gotoAndStop":
				{
					int num2 = Sym.Target(item.Arg);
					if (num2 > 0)
					{
						m_playing = false;
						if (num2 - 1 != m_frame)
						{
							EnterFrame(num2 - 1, false);
						}
					}
					break;
				}
				case "gotoAndPlay":
				{
					int num = Sym.Target(item.Arg);
					if (num > 0)
					{
						m_playing = true;
						if (num - 1 != m_frame)
						{
							EnterFrame(num - 1, false);
						}
					}
					break;
				}
				default:
					if (item.Op.StartsWith("up"))
					{
						JumpAncestor(item.Op[2] - 48, item.Op.EndsWith("Play"), item.Arg);
					}
					break;
				}
				if (m_removed || frame != m_frame)
				{
					break;
				}
			}
		}

		private void JumpAncestor(int _levels, bool _play, string _label)
		{
			mg_cw_Clip mg_cw_Clip = this;
			for (int i = 0; i < _levels && mg_cw_Clip != null; i++)
			{
				mg_cw_Clip = mg_cw_Clip.Parent;
			}
			if (mg_cw_Clip == null)
			{
				return;
			}
			if (_play)
			{
				mg_cw_Clip.GotoAndPlay(_label);
			}
			else
			{
				mg_cw_Clip.GotoAndStop(_label);
			}
		}

		private void Build()
		{
			mg_cw_FrameDef mg_cw_FrameDef = Sym.Frames[m_frame];
			int num = 0;
			List<mg_cw_Clip> list = null;
			m_building = true;
			if (mg_cw_FrameDef != null)
			{
				int num2 = 0;
				foreach (mg_cw_Item item in mg_cw_FrameDef.Items)
				{
					int num3 = TIMELINE_BASE + num2;
					num2++;
					if (item.Images != null)
					{
						Pic pic = GetPic(num++);
						pic.Depth = num3;
						continue;
					}
					mg_cw_Clip mg_cw_Clip = FindTimelineChild(item);
					if (mg_cw_Clip == null)
					{
						mg_cw_Clip = CreateItem(item, num3);
					}
					else if (mg_cw_Clip.Depth != num3)
					{
						mg_cw_Clip.Depth = num3;
						m_orderDirty = true;
					}
					if (mg_cw_Clip != null)
					{
						if (list == null)
						{
							list = new List<mg_cw_Clip>();
						}
						list.Add(mg_cw_Clip);
						if (!mg_cw_Clip.Scripted)
						{
							mg_cw_Clip.SetFromMatrix(item.M);
							if (item.CX != null)
							{
								mg_cw_Clip.m_mult = new Color(item.CX[0] / 256f, item.CX[1] / 256f, item.CX[2] / 256f, item.CX[3] / 256f);
								mg_cw_Clip.m_add = new Color(item.CX[4] / 255f, item.CX[5] / 255f, item.CX[6] / 255f, item.CX[7] / 255f);
							}
							else
							{
								mg_cw_Clip.m_mult = Color.white;
								mg_cw_Clip.m_add = new Color(0f, 0f, 0f, 0f);
							}
							mg_cw_Clip.RefreshColor();
						}
					}
				}
			}
			for (int num4 = m_children.Count - 1; num4 >= 0; num4--)
			{
				mg_cw_Clip mg_cw_Clip2 = m_children[num4];
				if (mg_cw_Clip2.FromTimeline && (list == null || !list.Contains(mg_cw_Clip2)))
				{
					mg_cw_Clip2.Remove();
				}
			}
			while (m_pics.Count > num)
			{
				Pic pic2 = m_pics[m_pics.Count - 1];
				m_pics.RemoveAt(m_pics.Count - 1);
				UnityEngine.Object.Destroy(pic2.Rect.gameObject);
			}
			m_orderDirty = true;
			RefreshPics();
			m_building = false;
			SortChildren();
		}

		private mg_cw_Clip FindTimelineChild(mg_cw_Item _item)
		{
			foreach (mg_cw_Clip child in m_children)
			{
				if (child.FromTimeline && child.Inst == _item.Inst && child.Ref == _item.Ref && !child.m_removed)
				{
					return child;
				}
			}
			return null;
		}

		private mg_cw_Clip CreateItem(mg_cw_Item _item, int _depth)
		{
			mg_cw_Clip mg_cw_Clip;
			if (_item.IsPic)
			{
				mg_cw_Clip = new mg_cw_Clip(string.Empty, null, null, _depth);
				mg_cw_Clip.SetStatic(Sym.Lib, _item.Ref);
			}
			else if (_item.IsText)
			{
				mg_cw_Clip = new mg_cw_Clip(_item.Name, null, null, _depth);
				mg_cw_Clip.MakeText(Sym.Lib, _item.Ref);
			}
			else
			{
				mg_cw_Sym mg_cw_Sym = Sym.Lib.Sym(_item.Ref);
				s_deferFirst = true;
				mg_cw_Clip = new mg_cw_Clip(_item.Name, null, mg_cw_Sym, _depth);
				s_deferFirst = false;
			}
			mg_cw_Clip.FromTimeline = true;
			mg_cw_Clip.Inst = _item.Inst;
			mg_cw_Clip.Ref = _item.Ref;
			AddChild(mg_cw_Clip);
			if (mg_cw_Clip.Sym != null && mg_cw_Clip.Sym.Button)
			{
				mg_cw_Clip.m_playing = false;
				mg_cw_Clip.EnterFrame(0, false);
			}
			else if (mg_cw_Clip.Sym != null)
			{
				mg_cw_Clip.RunFrameActions();
			}
			return mg_cw_Clip;
		}

		private mg_cw_Lib Lib
		{
			get
			{
				return (Sym != null) ? Sym.Lib : m_lib;
			}
		}

		private void SetStatic(mg_cw_Lib _lib, int _index)
		{
			m_lib = _lib;
			mg_cw_Img mg_cw_Img = _lib.Image(_index);
			if (mg_cw_Img == null)
			{
				return;
			}
			Pic pic = GetPic(0);
			pic.Depth = TIMELINE_BASE;
			ShowImage(pic, mg_cw_Img, EffectiveMult(), EffectiveTint());
		}

		private void MakeText(mg_cw_Lib _lib, int _id)
		{
			mg_cw_TextDef value;
			_lib.Texts.TryGetValue(_id, out value);
			TextDef = value;
			GameObject gameObject = new GameObject("text", typeof(RectTransform));
			RectTransform rectTransform = (RectTransform)gameObject.transform;
			rectTransform.SetParent(Rect, false);
			rectTransform.anchorMin = new Vector2(0f, 1f);
			rectTransform.anchorMax = new Vector2(0f, 1f);
			rectTransform.pivot = new Vector2(0f, 1f);
			TextMeshProUGUI textMeshProUGUI = gameObject.AddComponent<TextMeshProUGUI>();
			textMeshProUGUI.raycastTarget = false;
			textMeshProUGUI.richText = false;
			textMeshProUGUI.extraPadding = true;
			textMeshProUGUI.overflowMode = TextOverflowModes.Overflow;
			Text = textMeshProUGUI;
			if (value == null)
			{
				return;
			}
			rectTransform.anchoredPosition = new Vector2(value.X0 + 2f, 0f - (value.Y0 + 2f));
			rectTransform.sizeDelta = new Vector2(Mathf.Max(1f, value.X1 - value.X0 - 4f), Mathf.Max(1f, value.Y1 - value.Y0 - 4f));
			string fontName = value.Font;
			if (Assets != null)
			{
				TMP_FontAsset font = Assets.GetFont(fontName);
				if (font != null)
				{
					textMeshProUGUI.font = font;
				}
			}
			textMeshProUGUI.fontSize = value.Size;
			textMeshProUGUI.lineSpacing = (value.Size > 0f) ? (value.Leading / value.Size * 100f) : 0f;
			textMeshProUGUI.textWrappingMode = (value.Wrap ? TextWrappingModes.Normal : TextWrappingModes.NoWrap);
			switch (value.Align)
			{
			case 1:
				textMeshProUGUI.alignment = TextAlignmentOptions.TopRight;
				break;
			case 2:
				textMeshProUGUI.alignment = TextAlignmentOptions.Top;
				break;
			case 3:
				textMeshProUGUI.alignment = TextAlignmentOptions.TopJustified;
				break;
			default:
				textMeshProUGUI.alignment = TextAlignmentOptions.TopLeft;
				break;
			}
			string text = (TextInit != null) ? TextInit(_lib, _id, Name) : null;
			textMeshProUGUI.text = text ?? value.Text ?? string.Empty;
			FitText();
			BuildGlows();
			RefreshColor();
		}

		private List<TextMeshProUGUI> m_glowTexts;

		private List<Color> m_glowColors;

		private void BuildGlows()
		{
			if (Text == null || TextDef == null || TextDef.Glows.Count == 0)
			{
				return;
			}
			m_glowTexts = new List<TextMeshProUGUI>();
			m_glowColors = new List<Color>();
			RectTransform rectTransform = Text.rectTransform;
			for (int i = TextDef.Glows.Count - 1; i >= 0; i--)
			{
				mg_cw_Glow glow = TextDef.Glows[i];
				if (glow.Inner)
				{
					continue;
				}
				GameObject gameObject = new GameObject("glow", typeof(RectTransform));
				RectTransform rectTransform2 = (RectTransform)gameObject.transform;
				rectTransform2.SetParent(rectTransform.parent, false);
				rectTransform2.anchorMin = rectTransform.anchorMin;
				rectTransform2.anchorMax = rectTransform.anchorMax;
				rectTransform2.pivot = rectTransform.pivot;
				rectTransform2.anchoredPosition = rectTransform.anchoredPosition;
				rectTransform2.sizeDelta = rectTransform.sizeDelta;
				rectTransform2.SetSiblingIndex(rectTransform.GetSiblingIndex());
				TextMeshProUGUI textMeshProUGUI = gameObject.AddComponent<TextMeshProUGUI>();
				textMeshProUGUI.raycastTarget = false;
				textMeshProUGUI.richText = false;
				textMeshProUGUI.extraPadding = true;
				textMeshProUGUI.overflowMode = TextOverflowModes.Overflow;
				textMeshProUGUI.font = Text.font;
				textMeshProUGUI.alignment = Text.alignment;
				textMeshProUGUI.textWrappingMode = Text.textWrappingMode;
				textMeshProUGUI.lineSpacing = Text.lineSpacing;
				m_glowTexts.Add(textMeshProUGUI);
				m_glowColors.Add(glow.Color);
			}
			SyncGlows();
		}

		private static float GlowRadius(mg_cw_Glow _glow)
		{
			return _glow.Blur * (0.5f - 0.5f / Mathf.Max(1f, _glow.Strength));
		}

		private float SamplingScale(TMP_Text _text)
		{
			TMP_FontAsset font = _text.font;
			float num = (font != null && font.faceInfo.pointSize > 0f) ? font.faceInfo.pointSize : 90f;
			float num2 = (font != null && font.atlasPadding > 0) ? (font.atlasPadding + 1f) : 10f;
			return num / (Mathf.Max(1f, _text.fontSize) * num2);
		}

		private static void SetDilate(TMP_Text _text, float _dilate, float _outline, Color _outlineColor)
		{
			Material material = _text.fontMaterial;
			if (material == null)
			{
				return;
			}
			if (_outline > 0f)
			{
				material.EnableKeyword(ShaderUtilities.Keyword_Outline);
				material.SetColor(ShaderUtilities.ID_OutlineColor, _outlineColor);
			}
			for (int i = 0; i < 2; i++)
			{
				material.SetFloat(ShaderUtilities.ID_FaceDilate, 0f);
				material.SetFloat(ShaderUtilities.ID_OutlineWidth, 0f);
				ShaderUtilities.UpdateShaderRatios(material);
				float num = material.HasProperty(ShaderUtilities.ID_ScaleRatio_A) ? material.GetFloat(ShaderUtilities.ID_ScaleRatio_A) : 1f;
				num = (num > 0.01f) ? num : 1f;
				material.SetFloat(ShaderUtilities.ID_FaceDilate, Mathf.Clamp(_dilate / num, -1f, 1f));
				material.SetFloat(ShaderUtilities.ID_OutlineWidth, Mathf.Clamp01(_outline / num));
				ShaderUtilities.UpdateShaderRatios(material);
			}
			_text.havePropertiesChanged = true;
			_text.SetMaterialDirty();
		}

		private void SyncGlows()
		{
			if (m_glowTexts == null || Text == null)
			{
				return;
			}
			float num = 0f;
			for (int i = 0; i < TextDef.Glows.Count; i++)
			{
				mg_cw_Glow glow = TextDef.Glows[i];
				if (glow.Inner)
				{
					float num2 = GlowRadius(glow) * SamplingScale(Text) * 0.5f;
					SetDilate(Text, 0f - num2, num2, glow.Color);
				}
			}
			int num3 = m_glowTexts.Count - 1;
			for (int j = 0; j < TextDef.Glows.Count; j++)
			{
				mg_cw_Glow glow2 = TextDef.Glows[j];
				if (glow2.Inner)
				{
					continue;
				}
				num += GlowRadius(glow2);
				TextMeshProUGUI textMeshProUGUI = m_glowTexts[num3--];
				textMeshProUGUI.fontSize = Text.fontSize;
				textMeshProUGUI.text = Text.text;
				SetDilate(textMeshProUGUI, num * SamplingScale(textMeshProUGUI), 0f, new Color(0f, 0f, 0f, 0f));
			}
		}

		private void FitText()
		{
			if (Text == null || TextDef == null || TextDef.Wrap)
			{
				return;
			}
			Text.fontSize = TextDef.Size;
			Text.ForceMeshUpdate();
			float width = Text.rectTransform.sizeDelta.x;
			float preferredWidth = Text.preferredWidth;
			if (preferredWidth > width && preferredWidth > 0f)
			{
				Text.fontSize = TextDef.Size * width / preferredWidth;
			}
		}

		public void SetText(string _text)
		{
			if (Text != null && !m_removed)
			{
				Text.text = _text ?? string.Empty;
				FitText();
				SyncGlows();
			}
		}

		public mg_cw_Clip TextField(string _name)
		{
			mg_cw_Clip mg_cw_Clip = Child(_name);
			if (mg_cw_Clip != null && mg_cw_Clip.Text != null)
			{
				return mg_cw_Clip;
			}
			foreach (mg_cw_Clip child in m_children)
			{
				if (child.Sym == null || child.Name.Length > 0)
				{
					continue;
				}
				mg_cw_Clip mg_cw_Clip2 = child.TextField(_name);
				if (mg_cw_Clip2 != null)
				{
					return mg_cw_Clip2;
				}
			}
			return null;
		}

		private Pic GetPic(int _index)
		{
			if (_index < m_pics.Count)
			{
				return m_pics[_index];
			}
			GameObject gameObject = new GameObject("img", typeof(RectTransform));
			RectTransform rectTransform = (RectTransform)gameObject.transform;
			rectTransform.SetParent(Rect, false);
			rectTransform.anchorMin = new Vector2(0f, 1f);
			rectTransform.anchorMax = new Vector2(0f, 1f);
			Image image = gameObject.AddComponent<Image>();
			image.raycastTarget = false;
			image.enabled = false;
			Pic pic = new Pic();
			pic.Rect = rectTransform;
			pic.Image = image;
			m_pics.Add(pic);
			return pic;
		}

		private void RefreshPics()
		{
			if (Sym == null)
			{
				return;
			}
			mg_cw_FrameDef mg_cw_FrameDef = Sym.Frames[m_frame];
			if (mg_cw_FrameDef == null)
			{
				return;
			}
			int num = m_hold;
			if (num >= mg_cw_FrameDef.Length)
			{
				int num2 = mg_cw_FrameDef.Length - mg_cw_FrameDef.LoopStart;
				num = ((num2 > 0 && mg_cw_FrameDef.Length > 1 && num2 < mg_cw_FrameDef.Length + 1) ? (mg_cw_FrameDef.LoopStart + (num - mg_cw_FrameDef.LoopStart) % num2) : (mg_cw_FrameDef.Length - 1));
			}
			if (num == m_shown)
			{
				return;
			}
			m_shown = num;
			int num3 = 0;
			Color color = EffectiveMult();
			Color color2 = EffectiveTint();
			foreach (mg_cw_Item item in mg_cw_FrameDef.Items)
			{
				if (item.Images == null)
				{
					continue;
				}
				if (num3 >= m_pics.Count)
				{
					break;
				}
				Pic pic = m_pics[num3++];
				int index = item.Images[Mathf.Min(num, item.Images.Length - 1)];
				mg_cw_Img mg_cw_Img = Sym.Lib.Image(index);
				if (pic.Img == mg_cw_Img)
				{
					continue;
				}
				ShowImage(pic, mg_cw_Img, color, color2);
			}
		}

		private void ShowImage(Pic pic, mg_cw_Img mg_cw_Img, Color color, Color color2)
		{
			mg_cw_Lib lib = Lib;
			pic.Img = mg_cw_Img;
			if (mg_cw_Img == null)
			{
				pic.Image.enabled = false;
				if (pic.Tint != null)
				{
					pic.Tint.enabled = false;
				}
				return;
			}
			Sprite sprite = lib.GetSprite(mg_cw_Img);
			pic.Image.sprite = sprite;
			pic.Image.enabled = sprite != null && !mg_cw_Img.Solid;
			pic.Image.color = color;
			ApplyAdd(pic.Image, EffectiveAdd());
			SetupRect(pic.Rect, mg_cw_Img);
			Sprite tint = lib.GetTint(mg_cw_Img);
			if (tint != null)
			{
				if (pic.Tint == null)
				{
					GameObject gameObject = new GameObject("tint", typeof(RectTransform));
					RectTransform rectTransform = (RectTransform)gameObject.transform;
					rectTransform.SetParent(pic.Rect, false);
					rectTransform.anchorMin = Vector2.zero;
					rectTransform.anchorMax = Vector2.one;
					rectTransform.offsetMin = Vector2.zero;
					rectTransform.offsetMax = Vector2.zero;
					pic.Tint = gameObject.AddComponent<Image>();
					pic.Tint.raycastTarget = false;
				}
				pic.Tint.sprite = tint;
				pic.Tint.enabled = true;
				pic.Tint.color = new Color(color2.r * color.r, color2.g * color.g, color2.b * color.b, color.a);
			}
			else if (pic.Tint != null)
			{
				pic.Tint.enabled = false;
			}
		}

		private static void SetupRect(RectTransform _rect, mg_cw_Img _img)
		{
			float num = (float)_img.W / _img.PPU;
			float num2 = (float)_img.H / _img.PPU;
			_rect.sizeDelta = new Vector2(num, num2);
			_rect.pivot = new Vector2((0f - _img.OX) / num, (num2 + _img.OY) / num2);
			_rect.anchoredPosition = Vector2.zero;
		}

		private void SortChildren()
		{
			if (!m_orderDirty || m_building)
			{
				return;
			}
			m_orderDirty = false;
			List<KeyValuePair<int, Transform>> list = new List<KeyValuePair<int, Transform>>();
			foreach (Pic pic in m_pics)
			{
				list.Add(new KeyValuePair<int, Transform>(pic.Depth, pic.Rect));
			}
			foreach (mg_cw_Clip child in m_children)
			{
				list.Add(new KeyValuePair<int, Transform>(child.Depth, child.SortTransform));
			}
			list.Sort((KeyValuePair<int, Transform> _a, KeyValuePair<int, Transform> _b) => _a.Key.CompareTo(_b.Key));
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].Value.GetSiblingIndex() != i)
				{
					list[i].Value.SetSiblingIndex(i);
				}
			}
		}

		public bool Bounds(mg_cw_M _toSpace, ref double _x0, ref double _y0, ref double _x1, ref double _y1)
		{
			bool result = false;
			foreach (Pic pic in m_pics)
			{
				mg_cw_Img img = pic.Img;
				if (img == null)
				{
					continue;
				}
				double num;
				double num2;
				double num3;
				double num4;
				if (img.MaskW > 0)
				{
					num = img.GX;
					num2 = img.GY;
					num3 = num + (double)img.MaskW;
					num4 = num2 + (double)img.MaskH;
				}
				else
				{
					if (img.Page < 0)
					{
						continue;
					}
					num = img.OX;
					num2 = img.OY;
					num3 = num + (double)img.W / (double)img.PPU;
					num4 = num2 + (double)img.H / (double)img.PPU;
				}
				for (int i = 0; i < 4; i++)
				{
					double ox;
					double oy;
					_toSpace.Apply(((i & 1) == 0) ? num : num3, ((i & 2) == 0) ? num2 : num4, out ox, out oy);
					if (ox < _x0)
					{
						_x0 = ox;
					}
					if (oy < _y0)
					{
						_y0 = oy;
					}
					if (ox > _x1)
					{
						_x1 = ox;
					}
					if (oy > _y1)
					{
						_y1 = oy;
					}
				}
				result = true;
			}
			foreach (mg_cw_Clip child in m_children)
			{
				if (child.Text == null && child.Bounds(mg_cw_M.Concat(child.Matrix, _toSpace), ref _x0, ref _y0, ref _x1, ref _y1))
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
			foreach (Pic pic in m_pics)
			{
				if (pic.Img != null && Lib != null && Lib.MaskHit(pic.Img, (float)ox, (float)oy))
				{
					return true;
				}
			}
			foreach (mg_cw_Clip child in m_children)
			{
				if (child.Text == null && child.ShapeHit(mg_cw_M.Concat(_inverse, child.Matrix.Inverse()), _x, _y))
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
				for (mg_cw_Clip mg_cw_Clip = this; mg_cw_Clip != null; mg_cw_Clip = mg_cw_Clip.Parent)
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
			if (Sym != null && Sym.Button)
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
			if (Sym == null || !Sym.Button)
			{
				return HitTestPoint(_x, _y, true);
			}
			mg_cw_FrameDef mg_cw_FrameDef = (Sym.Frames.Length > 3) ? Sym.Frames[3] : null;
			if (mg_cw_FrameDef == null)
			{
				return HitTestPoint(_x, _y, true);
			}
			double ox;
			double oy;
			WorldMatrix.Inverse().Apply(_x, _y, out ox, out oy);
			foreach (mg_cw_Item item in mg_cw_FrameDef.Items)
			{
				if (item.Images == null)
				{
					continue;
				}
				mg_cw_Img mg_cw_Img = Sym.Lib.Image(item.Images[0]);
				if (mg_cw_Img != null && ox >= (double)mg_cw_Img.OX && oy >= (double)mg_cw_Img.OY && ox <= (double)mg_cw_Img.OX + (double)mg_cw_Img.W / (double)mg_cw_Img.PPU && oy <= (double)mg_cw_Img.OY + (double)mg_cw_Img.H / (double)mg_cw_Img.PPU)
				{
					return true;
				}
			}
			return false;
		}

		public void ButtonState(int _state)
		{
			if (Sym != null && Sym.Button)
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
