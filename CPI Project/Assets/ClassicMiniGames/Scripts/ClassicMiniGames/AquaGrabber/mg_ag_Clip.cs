using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AquaGrabber
{
	internal sealed class mg_ag_Clip
	{
		private sealed class Pic
		{
			public RectTransform Rect;

			public Image Image;

			public Image Tint;

			public mg_ag_Img Img;

			public int Depth;
		}

		private const int TIMELINE_BASE = -16384;

		public static mg_ag_Assets Assets;

		public static Action<mg_ag_Clip> FrameScript;

		public static Action<string, int> FrameSound;

		public static Func<mg_ag_Lib, int, string, string> TextInit;

		public readonly RectTransform Rect;

		public readonly string Name;

		public mg_ag_Clip Parent;

		public mg_ag_Sym Sym;

		public int Depth;

		public int Inst = -1;

		public int Ref = -1;

		public bool FromTimeline;

		public bool Scripted;

		public TMP_Text Text;

		public mg_ag_TextDef TextDef;

		public Action<mg_ag_Clip> OnRelease;

		public Action<mg_ag_Clip> OnEnterFrame;

		public object Data;

		private mg_ag_Lib m_lib;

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

		private readonly List<mg_ag_Clip> m_children = new List<mg_ag_Clip>();

		private bool m_orderDirty;

		public mg_ag_Clip(string _name, mg_ag_Clip _parent, mg_ag_Sym _sym, int _depth)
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

		public static mg_ag_Clip Root(RectTransform _parent)
		{
			mg_ag_Clip mg_ag_Clip = new mg_ag_Clip("root", null, null, 0);
			mg_ag_Clip.Rect.SetParent(_parent, false);
			return mg_ag_Clip;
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

		public List<mg_ag_Clip> Children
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
				if (m_visible != value)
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

		public mg_ag_M Matrix
		{
			get
			{
				return mg_ag_M.FromProps(m_x, m_y, m_rotation, m_xscale, m_yscale);
			}
		}

		public mg_ag_M WorldMatrix
		{
			get
			{
				mg_ag_M mg_ag_M = Matrix;
				for (mg_ag_Clip parent = Parent; parent != null; parent = parent.Parent)
				{
					mg_ag_M = mg_ag_M.Concat(mg_ag_M, parent.Matrix);
				}
				return mg_ag_M;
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

		private void ApplyTransform()
		{
			Rect.localPosition = new Vector3((float)m_x, (float)(0.0 - m_y), 0f);
			Rect.localRotation = Quaternion.Euler(0f, 0f, (float)(0.0 - m_rotation));
			Rect.localScale = new Vector3((float)(m_xscale * 0.01), (float)(m_yscale * 0.01), 1f);
		}

		private void SetFromMatrix(mg_ag_M _m)
		{
			_m.ToProps(out m_x, out m_y, out m_rotation, out m_xscale, out m_yscale);
			ApplyTransform();
		}

		private Color EffectiveMult()
		{
			Color result = m_mult;
			for (mg_ag_Clip parent = Parent; parent != null; parent = parent.Parent)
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
			for (mg_ag_Clip parent = Parent; parent != null; parent = parent.Parent)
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
			for (mg_ag_Clip mg_ag_Clip = this; mg_ag_Clip != null; mg_ag_Clip = mg_ag_Clip.Parent)
			{
				if (mg_ag_Clip.m_hasTint)
				{
					return mg_ag_Clip.m_tint;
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
				if (m_outlineGlow)
				{
					OutlineGlowColors(color, add);
				}
			}
			foreach (mg_ag_Clip child in m_children)
			{
				child.RefreshColor();
			}
		}

		public void AddChild(mg_ag_Clip _child)
		{
			_child.Parent = this;
			_child.Rect.SetParent(Rect, false);
			m_children.Add(_child);
			m_orderDirty = true;
			_child.RefreshColor();
			SortChildren();
		}

		public mg_ag_Clip Attach(mg_ag_Sym _sym, string _name, int _depth)
		{
			if (_sym == null)
			{
				return null;
			}
			RemoveAtDepth(_depth);
			return new mg_ag_Clip(_name, this, _sym, _depth);
		}

		public mg_ag_Clip CreateEmpty(string _name, int _depth)
		{
			RemoveAtDepth(_depth);
			return new mg_ag_Clip(_name, this, null, _depth);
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

		public void Load(mg_ag_Sym _sym)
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
			foreach (mg_ag_Clip item in new List<mg_ag_Clip>(m_children))
			{
				item.Remove();
			}
			if (Parent != null)
			{
				Parent.m_children.Remove(this);
			}
			if (Rect != null)
			{
				UnityEngine.Object.Destroy(Rect.gameObject);
			}
		}

		public mg_ag_Clip Child(string _name)
		{
			for (int num = m_children.Count - 1; num >= 0; num--)
			{
				mg_ag_Clip mg_ag_Clip = m_children[num];
				if (mg_ag_Clip.Name == _name && !mg_ag_Clip.m_removed)
				{
					return mg_ag_Clip;
				}
			}
			return null;
		}

		public mg_ag_Clip Find(string _path)
		{
			mg_ag_Clip mg_ag_Clip = this;
			string[] array = _path.Split('.');
			foreach (string name in array)
			{
				if (mg_ag_Clip == null)
				{
					return null;
				}
				mg_ag_Clip = mg_ag_Clip.Child(name);
			}
			return mg_ag_Clip;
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
			if (Sym == null)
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
			mg_ag_Clip[] array = m_children.ToArray();
			foreach (mg_ag_Clip mg_ag_Clip in array)
			{
				if (!mg_ag_Clip.m_removed)
				{
					mg_ag_Clip.Tick();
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
			List<mg_ag_Act> list = Sym.Acts[m_frame + 1];
			if (list == null)
			{
				return;
			}
			int frame = m_frame;
			foreach (mg_ag_Act item in list)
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
				}
				if (frame != m_frame)
				{
					break;
				}
			}
		}

		private void Build()
		{
			mg_ag_FrameDef mg_ag_FrameDef = Sym.Frames[m_frame];
			int num = 0;
			List<mg_ag_Clip> list = null;
			if (mg_ag_FrameDef != null)
			{
				int num2 = 0;
				foreach (mg_ag_Item item in mg_ag_FrameDef.Items)
				{
					int num3 = TIMELINE_BASE + num2;
					num2++;
					if (item.Images != null)
					{
						Pic pic = GetPic(num++);
						pic.Depth = num3;
						continue;
					}
					mg_ag_Clip mg_ag_Clip = FindTimelineChild(item);
					if (mg_ag_Clip == null)
					{
						mg_ag_Clip = CreateItem(item, num3);
					}
					else if (mg_ag_Clip.Depth != num3)
					{
						mg_ag_Clip.Depth = num3;
						m_orderDirty = true;
					}
					if (mg_ag_Clip != null)
					{
						if (list == null)
						{
							list = new List<mg_ag_Clip>();
						}
						list.Add(mg_ag_Clip);
						if (!mg_ag_Clip.Scripted)
						{
							mg_ag_Clip.SetFromMatrix(item.M);
							if (item.CX != null)
							{
								mg_ag_Clip.m_mult = new Color(item.CX[0] / 256f, item.CX[1] / 256f, item.CX[2] / 256f, item.CX[3] / 256f);
								mg_ag_Clip.m_add = new Color(item.CX[4] / 255f, item.CX[5] / 255f, item.CX[6] / 255f, item.CX[7] / 255f);
							}
							else
							{
								mg_ag_Clip.m_mult = Color.white;
								mg_ag_Clip.m_add = new Color(0f, 0f, 0f, 0f);
							}
							mg_ag_Clip.RefreshColor();
						}
					}
				}
			}
			for (int num4 = m_children.Count - 1; num4 >= 0; num4--)
			{
				mg_ag_Clip mg_ag_Clip2 = m_children[num4];
				if (mg_ag_Clip2.FromTimeline && (list == null || !list.Contains(mg_ag_Clip2)))
				{
					mg_ag_Clip2.Remove();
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
			SortChildren();
		}

		private mg_ag_Clip FindTimelineChild(mg_ag_Item _item)
		{
			foreach (mg_ag_Clip child in m_children)
			{
				if (child.FromTimeline && child.Inst == _item.Inst && child.Ref == _item.Ref && !child.m_removed)
				{
					return child;
				}
			}
			return null;
		}

		private mg_ag_Clip CreateItem(mg_ag_Item _item, int _depth)
		{
			mg_ag_Clip mg_ag_Clip;
			if (_item.IsPic)
			{
				mg_ag_Clip = new mg_ag_Clip(string.Empty, null, null, _depth);
				mg_ag_Clip.SetStatic(Sym.Lib, _item.Ref);
			}
			else if (_item.IsText)
			{
				mg_ag_Clip = new mg_ag_Clip(_item.Name, null, null, _depth);
				mg_ag_Clip.MakeText(Sym.Lib, _item.Ref);
			}
			else
			{
				mg_ag_Sym mg_ag_Sym = Sym.Lib.Sym(_item.Ref);
				s_deferFirst = true;
				mg_ag_Clip = new mg_ag_Clip(_item.Name, null, mg_ag_Sym, _depth);
				s_deferFirst = false;
			}
			mg_ag_Clip.FromTimeline = true;
			mg_ag_Clip.Inst = _item.Inst;
			mg_ag_Clip.Ref = _item.Ref;
			AddChild(mg_ag_Clip);
			if (mg_ag_Clip.Sym != null && mg_ag_Clip.Sym.Button)
			{
				mg_ag_Clip.m_playing = false;
				mg_ag_Clip.EnterFrame(0, false);
			}
			else if (mg_ag_Clip.Sym != null)
			{
				mg_ag_Clip.RunFrameActions();
			}
			return mg_ag_Clip;
		}

		private mg_ag_Lib Lib
		{
			get
			{
				return (Sym != null) ? Sym.Lib : m_lib;
			}
		}

		private void SetStatic(mg_ag_Lib _lib, int _index)
		{
			m_lib = _lib;
			mg_ag_Img mg_ag_Img = _lib.Image(_index);
			if (mg_ag_Img == null)
			{
				return;
			}
			Pic pic = GetPic(0);
			pic.Depth = TIMELINE_BASE;
			ShowImage(pic, mg_ag_Img, EffectiveMult(), EffectiveTint());
		}

		private const float TASK_WRAP_WIDTH = 115f;

		private const string START_FONT = "cpBurbankBgWdBold";

		private const float START_SIZE = 25f;

		private const float TASK_LINE_SPACING = -10.7f;

		private void MakeText(mg_ag_Lib _lib, int _id)
		{
			mg_ag_TextDef value;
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
			bool startLabel = _lib.Name == "ts" && _id == 555;
			bool finishLabel = _lib.Name == "ts" && _id == 729;
			if (startLabel)
			{
				rectTransform.anchoredPosition = new Vector2(value.X0 + 2f, 0.85f);
				rectTransform.sizeDelta = new Vector2(Mathf.Max(1f, value.X1 - value.X0 - 4f), 31f);
			}
			else if (finishLabel)
			{
				fontName = START_FONT;
				rectTransform.anchoredPosition = new Vector2(value.X0 + 2f, 4.05f);
				rectTransform.sizeDelta = new Vector2(Mathf.Max(1f, value.X1 - value.X0 - 4f), 29.58f);
			}
			else if (fontName == "cpMyriadProItal" && value.Wrap)
			{
				float width = Mathf.Max(1f, value.X1 - value.X0 - 4f);
				float wrapWidth = Mathf.Min(width, TASK_WRAP_WIDTH);
				rectTransform.anchoredPosition = new Vector2(value.X0 + 2f + (width - wrapWidth) * 0.5f, 0f - (value.Y0 + 2f));
				rectTransform.sizeDelta = new Vector2(wrapWidth, Mathf.Max(1f, value.Y1 - value.Y0 - 4f));
			}
			if (Assets != null)
			{
				TMP_FontAsset font = Assets.GetFont(fontName);
				if (font != null)
				{
					textMeshProUGUI.font = font;
				}
			}
			textMeshProUGUI.fontSize = finishLabel ? START_SIZE : value.Size;
			textMeshProUGUI.lineSpacing = (fontName == "cpMyriadProItal") ? TASK_LINE_SPACING : 0f;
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
			if (startLabel || finishLabel)
			{
				textMeshProUGUI.alignment = TextAlignmentOptions.Center;
			}
			string text = (TextInit != null) ? TextInit(_lib, _id, Name) : null;
			textMeshProUGUI.text = text ?? value.Text ?? string.Empty;
			FitText();
			BuildGlows();
			RefreshColor();
		}

		private List<TextMeshProUGUI> m_glowTexts;

		private List<Color> m_glowColors;

		private bool m_outlineGlow;

		private void BuildGlows()
		{
			if (Text == null || TextDef == null || TextDef.Glows.Count == 0)
			{
				return;
			}
			if (TextDef.Glows.Count == 2 && !TextDef.Glows[0].Inner && !TextDef.Glows[1].Inner)
			{
				m_outlineGlow = true;
				Text.extraPadding = true;
				SyncGlows();
				return;
			}
			m_glowTexts = new List<TextMeshProUGUI>();
			m_glowColors = new List<Color>();
			RectTransform rectTransform = Text.rectTransform;
			for (int i = TextDef.Glows.Count - 1; i >= 0; i--)
			{
				mg_ag_Glow glow = TextDef.Glows[i];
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

		private static float GlowRadius(mg_ag_Glow _glow)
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

		private void OutlineGlowColors(Color _mult, Color _add)
		{
			Material material = Text.fontMaterial;
			if (material == null)
			{
				return;
			}
			Color color = TextDef.Glows[0].Color;
			Color color2 = TextDef.Glows[1].Color;
			material.SetColor(ShaderUtilities.ID_OutlineColor, new Color(Mathf.Clamp01(color.r * _mult.r + _add.r), Mathf.Clamp01(color.g * _mult.g + _add.g), Mathf.Clamp01(color.b * _mult.b + _add.b), Mathf.Clamp01(color.a * _mult.a + _add.a)));
			material.SetColor(ShaderUtilities.ID_UnderlayColor, new Color(Mathf.Clamp01(color2.r * _mult.r + _add.r), Mathf.Clamp01(color2.g * _mult.g + _add.g), Mathf.Clamp01(color2.b * _mult.b + _add.b), Mathf.Clamp01(color2.a * _mult.a + _add.a)));
			Text.SetMaterialDirty();
		}

		private void SyncOutlineGlow()
		{
			Material material = Text.fontMaterial;
			if (material == null)
			{
				return;
			}
			float num = SamplingScale(Text);
			float num2 = GlowRadius(TextDef.Glows[0]) * 0.5f * num;
			float num3 = (GlowRadius(TextDef.Glows[0]) * 0.5f + GlowRadius(TextDef.Glows[1])) * num;
			material.EnableKeyword(ShaderUtilities.Keyword_Outline);
			material.EnableKeyword(ShaderUtilities.Keyword_Underlay);
			material.SetFloat(ShaderUtilities.ID_UnderlayOffsetX, 0f);
			material.SetFloat(ShaderUtilities.ID_UnderlayOffsetY, 0f);
			material.SetFloat(ShaderUtilities.ID_UnderlaySoftness, 0f);
			for (int i = 0; i < 2; i++)
			{
				material.SetFloat(ShaderUtilities.ID_FaceDilate, 0f);
				material.SetFloat(ShaderUtilities.ID_OutlineWidth, 0f);
				material.SetFloat(ShaderUtilities.ID_UnderlayDilate, 0f);
				ShaderUtilities.UpdateShaderRatios(material);
				float num4 = material.HasProperty(ShaderUtilities.ID_ScaleRatio_A) ? material.GetFloat(ShaderUtilities.ID_ScaleRatio_A) : 1f;
				float num5 = material.HasProperty(ShaderUtilities.ID_ScaleRatio_C) ? material.GetFloat(ShaderUtilities.ID_ScaleRatio_C) : 1f;
				num4 = (num4 > 0.01f) ? num4 : 1f;
				num5 = (num5 > 0.01f) ? num5 : 1f;
				material.SetFloat(ShaderUtilities.ID_FaceDilate, Mathf.Clamp(num2 / num4, -1f, 1f));
				material.SetFloat(ShaderUtilities.ID_OutlineWidth, Mathf.Clamp01(num2 / num4));
				material.SetFloat(ShaderUtilities.ID_UnderlayDilate, Mathf.Clamp(num3 / num5, -1f, 1f));
				ShaderUtilities.UpdateShaderRatios(material);
			}
			Text.havePropertiesChanged = true;
			Text.SetMaterialDirty();
		}

		private void SyncGlows()
		{
			if (m_outlineGlow && Text != null)
			{
				SyncOutlineGlow();
				return;
			}
			if (m_glowTexts == null || Text == null)
			{
				return;
			}
			float num = 0f;
			for (int i = 0; i < TextDef.Glows.Count; i++)
			{
				mg_ag_Glow glow = TextDef.Glows[i];
				if (glow.Inner)
				{
					float num2 = GlowRadius(glow) * SamplingScale(Text) * 0.5f;
					SetDilate(Text, 0f - num2, num2, glow.Color);
				}
			}
			int num3 = m_glowTexts.Count - 1;
			for (int j = 0; j < TextDef.Glows.Count; j++)
			{
				mg_ag_Glow glow2 = TextDef.Glows[j];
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
			if (Text == null || TextDef == null || TextDef.Wrap || Name == "displaytxt")
			{
				return;
			}
			float size = (TextDef.Id == 729 && Lib != null && Lib.Name == "ts") ? START_SIZE : TextDef.Size;
			Text.fontSize = size;
			Text.ForceMeshUpdate();
			float width = Text.rectTransform.sizeDelta.x;
			float preferredWidth = Text.preferredWidth;
			if (preferredWidth > width && preferredWidth > 0f)
			{
				Text.fontSize = size * width / preferredWidth;
			}
		}

		public void SetText(string _text)
		{
			if (Text != null)
			{
				Text.text = _text ?? string.Empty;
				FitText();
				SyncGlows();
			}
		}

		public mg_ag_Clip TextField(string _name)
		{
			mg_ag_Clip mg_ag_Clip = Child(_name);
			if (mg_ag_Clip != null && mg_ag_Clip.Text != null)
			{
				return mg_ag_Clip;
			}
			foreach (mg_ag_Clip child in m_children)
			{
				if (child.Sym == null || child.Name.Length > 0)
				{
					continue;
				}
				mg_ag_Clip mg_ag_Clip2 = child.TextField(_name);
				if (mg_ag_Clip2 != null)
				{
					return mg_ag_Clip2;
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
			mg_ag_FrameDef mg_ag_FrameDef = Sym.Frames[m_frame];
			if (mg_ag_FrameDef == null)
			{
				return;
			}
			int num = m_hold;
			if (num >= mg_ag_FrameDef.Length)
			{
				int num2 = mg_ag_FrameDef.Length - mg_ag_FrameDef.LoopStart;
				num = ((num2 > 0 && mg_ag_FrameDef.Length > 1 && num2 < mg_ag_FrameDef.Length + 1) ? (mg_ag_FrameDef.LoopStart + (num - mg_ag_FrameDef.LoopStart) % num2) : (mg_ag_FrameDef.Length - 1));
			}
			if (num == m_shown)
			{
				return;
			}
			m_shown = num;
			int num3 = 0;
			Color color = EffectiveMult();
			Color color2 = EffectiveTint();
			foreach (mg_ag_Item item in mg_ag_FrameDef.Items)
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
				mg_ag_Img mg_ag_Img = Sym.Lib.Image(index);
				if (pic.Img == mg_ag_Img)
				{
					continue;
				}
				ShowImage(pic, mg_ag_Img, color, color2);
			}
		}

		private void ShowImage(Pic pic, mg_ag_Img mg_ag_Img, Color color, Color color2)
		{
			mg_ag_Lib lib = Lib;
			pic.Img = mg_ag_Img;
			if (mg_ag_Img == null)
			{
				pic.Image.enabled = false;
				if (pic.Tint != null)
				{
					pic.Tint.enabled = false;
				}
				return;
			}
			Sprite sprite = lib.GetSprite(mg_ag_Img);
			pic.Image.sprite = sprite;
			pic.Image.enabled = sprite != null && !mg_ag_Img.Solid;
			pic.Image.color = color;
			ApplyAdd(pic.Image, EffectiveAdd());
			SetupRect(pic.Rect, mg_ag_Img);
			Sprite tint = lib.GetTint(mg_ag_Img);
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

		private static void SetupRect(RectTransform _rect, mg_ag_Img _img)
		{
			float num = (float)_img.W / _img.PPU;
			float num2 = (float)_img.H / _img.PPU;
			_rect.sizeDelta = new Vector2(num, num2);
			_rect.pivot = new Vector2((0f - _img.OX) / num, (num2 + _img.OY) / num2);
			_rect.anchoredPosition = Vector2.zero;
		}

		private void SortChildren()
		{
			if (!m_orderDirty)
			{
				return;
			}
			m_orderDirty = false;
			List<KeyValuePair<int, Transform>> list = new List<KeyValuePair<int, Transform>>();
			foreach (Pic pic in m_pics)
			{
				list.Add(new KeyValuePair<int, Transform>(pic.Depth, pic.Rect));
			}
			foreach (mg_ag_Clip child in m_children)
			{
				list.Add(new KeyValuePair<int, Transform>(child.Depth, child.Rect));
			}
			list.Sort((KeyValuePair<int, Transform> _a, KeyValuePair<int, Transform> _b) => _a.Key.CompareTo(_b.Key));
			for (int i = 0; i < list.Count; i++)
			{
				list[i].Value.SetSiblingIndex(i);
			}
		}

		public bool Bounds(mg_ag_M _toSpace, ref double _x0, ref double _y0, ref double _x1, ref double _y1)
		{
			bool result = false;
			foreach (Pic pic in m_pics)
			{
				mg_ag_Img img = pic.Img;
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
			foreach (mg_ag_Clip child in m_children)
			{
				if (child.Text == null && child.Bounds(mg_ag_M.Concat(child.Matrix, _toSpace), ref _x0, ref _y0, ref _x1, ref _y1))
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

		private bool ShapeHit(mg_ag_M _inverse, double _x, double _y)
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
			foreach (mg_ag_Clip child in m_children)
			{
				if (child.Text == null && child.ShapeHit(mg_ag_M.Concat(_inverse, child.Matrix.Inverse()), _x, _y))
				{
					return true;
				}
			}
			return false;
		}

		public bool HitTest(mg_ag_Clip _other)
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
				for (mg_ag_Clip mg_ag_Clip = this; mg_ag_Clip != null; mg_ag_Clip = mg_ag_Clip.Parent)
				{
					if (!mg_ag_Clip.m_visible || mg_ag_Clip.m_removed)
					{
						return false;
					}
				}
				return true;
			}
		}

		public void CollectButtons(List<mg_ag_Clip> _list)
		{
			if (!m_visible || m_removed)
			{
				return;
			}
			if (Sym != null && Sym.Button)
			{
				_list.Add(this);
			}
			foreach (mg_ag_Clip child in m_children)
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
			mg_ag_FrameDef mg_ag_FrameDef = (Sym.Frames.Length > 3) ? Sym.Frames[3] : null;
			if (mg_ag_FrameDef == null)
			{
				return HitTestPoint(_x, _y, true);
			}
			double ox;
			double oy;
			WorldMatrix.Inverse().Apply(_x, _y, out ox, out oy);
			foreach (mg_ag_Item item in mg_ag_FrameDef.Items)
			{
				if (item.Images == null)
				{
					continue;
				}
				mg_ag_Img mg_ag_Img = Sym.Lib.Image(item.Images[0]);
				if (mg_ag_Img != null && ox >= (double)mg_ag_Img.OX && oy >= (double)mg_ag_Img.OY && ox <= (double)mg_ag_Img.OX + (double)mg_ag_Img.W / (double)mg_ag_Img.PPU && oy <= (double)mg_ag_Img.OY + (double)mg_ag_Img.H / (double)mg_ag_Img.PPU)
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
