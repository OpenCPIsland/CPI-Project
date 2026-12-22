using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using UnityEngine;

namespace CatchinWaves
{
	internal sealed class mg_cw_Img
	{
		public int Page;

		public int X;

		public int Y;

		public int W;

		public int H;

		public float OX;

		public float OY;

		public int KPage = -1;

		public int KX;

		public int KY;

		public int MaskOffset;

		public int MaskW;

		public int MaskH;

		public Sprite Sprite;

		public Sprite Tint;

		public bool Solid;

		public float PPU = 2f;

		public float GX;

		public float GY;
	}

	internal sealed class mg_cw_Item
	{
		public int[] Images;

		public string Name;

		public bool IsText;

		public bool IsPic;

		public int Ref;

		public int Inst;

		public int Depth;

		public mg_cw_M M;

		public float[] CX;
	}

	internal sealed class mg_cw_FrameDef
	{
		public int Length = 1;

		public int LoopStart;

		public readonly List<mg_cw_Item> Items = new List<mg_cw_Item>();
	}

	internal struct mg_cw_Act
	{
		public string Op;

		public string Arg;
	}

	internal sealed class mg_cw_Sym
	{
		public mg_cw_Lib Lib;

		public int Id;

		public int Count;

		public bool Button;

		public readonly Dictionary<string, int> Labels = new Dictionary<string, int>();

		public mg_cw_FrameDef[] Frames;

		public List<mg_cw_Act>[] Acts;

		public List<KeyValuePair<string, int>>[] Sounds;

		public string ReleaseSound;

		public int Label(string _name)
		{
			int value;
			if (Labels.TryGetValue(_name, out value))
			{
				return value;
			}
			return -1;
		}

		public int Target(string _arg)
		{
			int result;
			if (int.TryParse(_arg, NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
			{
				return result;
			}
			return Label(_arg);
		}
	}

	internal sealed class mg_cw_TextDef
	{
		public int Id;

		public string Font;

		public float Size;

		public Color Color;

		public int Align;

		public float Leading;

		public bool Wrap;

		public bool Multi;

		public bool Html;

		public float X0;

		public float Y0;

		public float X1;

		public float Y1;

		public string Var;

		public string Text;

		public readonly List<mg_cw_Glow> Glows = new List<mg_cw_Glow>();
	}

	internal sealed class mg_cw_Glow
	{
		public Color Color;

		public float Blur;

		public float Strength;

		public bool Inner;
	}

	internal sealed class mg_cw_Lib
	{
		public readonly string Name;

		public readonly Dictionary<int, mg_cw_Sym> Syms = new Dictionary<int, mg_cw_Sym>();

		public readonly Dictionary<int, mg_cw_TextDef> Texts = new Dictionary<int, mg_cw_TextDef>();

		public readonly Dictionary<string, int> Links = new Dictionary<string, int>();

		private readonly List<mg_cw_Img> m_images = new List<mg_cw_Img>();

		private readonly Dictionary<int, KeyValuePair<int, int>> m_groups = new Dictionary<int, KeyValuePair<int, int>>();

		private Texture2D[] m_pages;

		private int[] m_heights;

		private byte[] m_masks;

		public mg_cw_Lib(string _name)
		{
			Name = _name;
		}

		public static mg_cw_Lib Load(string _name)
		{
			TextAsset textAsset = Resources.Load<TextAsset>(mg_cw_Constants.ART_ROOT + "mg_cw_" + _name);
			if (textAsset == null)
			{
				return null;
			}
			mg_cw_Lib mg_cw_Lib = new mg_cw_Lib(_name);
			mg_cw_Lib.Parse(textAsset.text);
			Resources.UnloadAsset(textAsset);
			TextAsset textAsset2 = Resources.Load<TextAsset>(mg_cw_Constants.ART_ROOT + "mg_cw_" + _name + "_mask");
			if (textAsset2 != null)
			{
				using (MemoryStream stream = new MemoryStream(textAsset2.bytes))
				{
					using (GZipStream gZipStream = new GZipStream(stream, CompressionMode.Decompress))
					{
						using (MemoryStream memoryStream = new MemoryStream())
						{
							gZipStream.CopyTo(memoryStream);
							mg_cw_Lib.m_masks = memoryStream.ToArray();
						}
					}
				}
				Resources.UnloadAsset(textAsset2);
			}
			return mg_cw_Lib;
		}

		public bool PreloadPage(int _group, int _step)
		{
			KeyValuePair<int, int> value;
			if (!m_groups.TryGetValue(_group, out value) || value.Key + _step >= value.Value)
			{
				return false;
			}
			Page(value.Key + _step);
			return true;
		}

		public void ReleaseGroup(int _group)
		{
			KeyValuePair<int, int> value;
			if (m_pages == null || !m_groups.TryGetValue(_group, out value))
			{
				return;
			}
			foreach (mg_cw_Img image in m_images)
			{
				if (image.Page >= value.Key && image.Page < value.Value)
				{
					DropSprites(image);
				}
			}
			for (int i = value.Key; i < value.Value && i < m_pages.Length; i++)
			{
				if (m_pages[i] != null)
				{
					Resources.UnloadAsset(m_pages[i]);
					m_pages[i] = null;
				}
			}
		}

		private static void DropSprites(mg_cw_Img _image)
		{
			if (_image.Sprite != null)
			{
				Object.Destroy(_image.Sprite);
			}
			if (_image.Tint != null)
			{
				Object.Destroy(_image.Tint);
			}
			_image.Sprite = null;
			_image.Tint = null;
		}

		public void Unload()
		{
			foreach (mg_cw_Img image in m_images)
			{
				DropSprites(image);
			}
			if (m_pages != null)
			{
				for (int i = 0; i < m_pages.Length; i++)
				{
					if (m_pages[i] != null)
					{
						Resources.UnloadAsset(m_pages[i]);
					}
				}
				m_pages = null;
			}
		}

		public mg_cw_Sym Sym(int _id)
		{
			mg_cw_Sym value;
			Syms.TryGetValue(_id, out value);
			return value;
		}

		public mg_cw_Sym Sym(string _link)
		{
			int value;
			if (Links.TryGetValue(_link, out value))
			{
				return Sym(value);
			}
			return null;
		}

		public mg_cw_Img Image(int _index)
		{
			if (_index < 0 || _index >= m_images.Count)
			{
				return null;
			}
			return m_images[_index];
		}

		public Sprite GetSprite(mg_cw_Img _img)
		{
			if (_img.Page < 0)
			{
				return null;
			}
			if (_img.Sprite == null)
			{
				_img.Sprite = MakeSprite(_img, _img.Page, _img.X, _img.Y);
			}
			return _img.Sprite;
		}

		public Sprite GetTint(mg_cw_Img _img)
		{
			if (_img.KPage < 0 || _img.Page < 0)
			{
				return null;
			}
			if (_img.Tint == null)
			{
				_img.Tint = MakeSprite(_img, _img.KPage, _img.KX, _img.KY);
			}
			return _img.Tint;
		}

		private Sprite MakeSprite(mg_cw_Img _img, int _page, int _x, int _y)
		{
			Texture2D texture2D = Page(_page);
			if (texture2D == null)
			{
				return null;
			}
			int num = texture2D.height;
			Rect rect = new Rect(_x, num - _y - _img.H, _img.W, _img.H);
			float x = (0f - _img.OX * _img.PPU) / _img.W;
			float y = (_img.H + _img.OY * _img.PPU) / _img.H;
			return Sprite.Create(texture2D, rect, new Vector2(x, y), _img.PPU, 0u, SpriteMeshType.FullRect);
		}

		private Texture2D Page(int _page)
		{
			if (m_pages == null || _page < 0 || _page >= m_pages.Length)
			{
				return null;
			}
			if (m_pages[_page] == null)
			{
				m_pages[_page] = Resources.Load<Texture2D>(mg_cw_Constants.ART_ROOT + "mg_cw_" + Name + "_" + _page);
			}
			return m_pages[_page];
		}

		public bool MaskHit(mg_cw_Img _img, float _x, float _y)
		{
			if (m_masks == null || _img.MaskW <= 0)
			{
				return false;
			}
			int num = Mathf.FloorToInt(_x - _img.GX);
			int num2 = Mathf.FloorToInt(_y - _img.GY);
			if (num < 0 || num2 < 0 || num >= _img.MaskW || num2 >= _img.MaskH)
			{
				return false;
			}
			int num3 = num2 * _img.MaskW + num;
			int num4 = _img.MaskOffset + (num3 >> 3);
			if (num4 >= m_masks.Length)
			{
				return false;
			}
			return (m_masks[num4] & (128 >> (num3 & 7))) != 0;
		}

		private static string Unesc(string _s)
		{
			if (_s == "-")
			{
				return string.Empty;
			}
			if (_s.IndexOf('\\') < 0)
			{
				return _s;
			}
			System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder();
			for (int i = 0; i < _s.Length; i++)
			{
				char c = _s[i];
				if (c == '\\' && i + 1 < _s.Length)
				{
					i++;
					switch (_s[i])
					{
					case 'n':
						stringBuilder.Append('\n');
						break;
					case 's':
						stringBuilder.Append(' ');
						break;
					case 'p':
						stringBuilder.Append('|');
						break;
					default:
						stringBuilder.Append(_s[i]);
						break;
					}
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString();
		}

		private static float F(string _s)
		{
			return float.Parse(_s, NumberStyles.Float, CultureInfo.InvariantCulture);
		}

		private static int I(string _s)
		{
			return int.Parse(_s, NumberStyles.Integer, CultureInfo.InvariantCulture);
		}

		private void Parse(string _text)
		{
			mg_cw_Sym mg_cw_Sym = null;
			mg_cw_FrameDef mg_cw_FrameDef = null;
			string[] array = _text.Split('\n');
			foreach (string text in array)
			{
				if (text.Length < 2)
				{
					continue;
				}
				string[] array2 = text.TrimEnd('\r').Split(' ');
				switch (array2[0])
				{
				case "P":
				{
					int num = I(array2[1]);
					m_pages = new Texture2D[num];
					m_heights = new int[num];
					for (int j = 0; j < num; j++)
					{
						string text2 = array2[2 + j];
						int num5 = text2.IndexOf('x');
						m_heights[j] = I((num5 >= 0) ? text2.Substring(num5 + 1) : text2);
					}
					break;
				}
				case "U":
					m_groups[I(array2[1])] = new KeyValuePair<int, int>(I(array2[2]), I(array2[3]));
					break;
				case "I":
				{
					mg_cw_Img mg_cw_Img = new mg_cw_Img();
					mg_cw_Img.Page = I(array2[2]);
					mg_cw_Img.X = I(array2[3]);
					mg_cw_Img.Y = I(array2[4]);
					mg_cw_Img.W = I(array2[5]);
					mg_cw_Img.H = I(array2[6]);
					mg_cw_Img.OX = F(array2[7]);
					mg_cw_Img.OY = F(array2[8]);
					mg_cw_Img.KPage = I(array2[9]);
					mg_cw_Img.KX = I(array2[10]);
					mg_cw_Img.KY = I(array2[11]);
					mg_cw_Img.MaskOffset = I(array2[12]);
					mg_cw_Img.MaskW = I(array2[13]);
					mg_cw_Img.MaskH = I(array2[14]);
					if (array2.Length > 15)
					{
						mg_cw_Img.Solid = array2[15] == "1";
					}
					if (array2.Length > 16)
					{
						mg_cw_Img.PPU = F(array2[16]);
					}
					if (array2.Length > 18)
					{
						mg_cw_Img.GX = F(array2[17]);
						mg_cw_Img.GY = F(array2[18]);
					}
					else
					{
						mg_cw_Img.GX = mg_cw_Img.OX;
						mg_cw_Img.GY = mg_cw_Img.OY;
					}
					m_images.Add(mg_cw_Img);
					break;
				}
				case "S":
					mg_cw_Sym = new mg_cw_Sym();
					mg_cw_Sym.Lib = this;
					mg_cw_Sym.Id = I(array2[1]);
					mg_cw_Sym.Count = Mathf.Max(1, I(array2[2]));
					mg_cw_Sym.Button = array2[3] == "1";
					mg_cw_Sym.Frames = new mg_cw_FrameDef[mg_cw_Sym.Count];
					mg_cw_Sym.Acts = new List<mg_cw_Act>[mg_cw_Sym.Count + 1];
					Syms[mg_cw_Sym.Id] = mg_cw_Sym;
					mg_cw_FrameDef = null;
					break;
				case "K":
					Links[Unesc(array2[1])] = I(array2[2]);
					break;
				case "L":
					mg_cw_Sym.Labels[Unesc(array2[1])] = I(array2[2]);
					break;
				case "A":
				{
					int num2 = I(array2[1]);
					if (num2 >= 1 && num2 <= mg_cw_Sym.Count)
					{
						if (mg_cw_Sym.Acts[num2] == null)
						{
							mg_cw_Sym.Acts[num2] = new List<mg_cw_Act>();
						}
						mg_cw_Act item = default(mg_cw_Act);
						item.Op = array2[2];
						item.Arg = Unesc(array2[3]);
						mg_cw_Sym.Acts[num2].Add(item);
					}
					break;
				}
				case "F":
				{
					int num3 = I(array2[1]);
					mg_cw_FrameDef = new mg_cw_FrameDef();
					mg_cw_FrameDef.Length = I(array2[2]);
					mg_cw_FrameDef.LoopStart = I(array2[3]);
					if (num3 >= 0 && num3 < mg_cw_Sym.Count)
					{
						mg_cw_Sym.Frames[num3] = mg_cw_FrameDef;
					}
					break;
				}
				case "G":
				{
					mg_cw_Item mg_cw_Item = new mg_cw_Item();
					string[] array3 = array2[1].Split(',');
					mg_cw_Item.Images = new int[array3.Length];
					for (int k = 0; k < array3.Length; k++)
					{
						mg_cw_Item.Images[k] = I(array3[k]);
					}
					mg_cw_FrameDef.Items.Add(mg_cw_Item);
					break;
				}
				case "D":
				{
					mg_cw_Item mg_cw_Item2 = new mg_cw_Item();
					mg_cw_Item2.Name = Unesc(array2[1]);
					mg_cw_Item2.IsText = array2[2][0] == 't';
					mg_cw_Item2.IsPic = array2[2][0] == 'p';
					mg_cw_Item2.Ref = I(array2[2].Substring(1));
					mg_cw_Item2.Inst = I(array2[3]);
					mg_cw_Item2.Depth = I(array2[4]);
					mg_cw_Item2.M = new mg_cw_M(F(array2[5]), F(array2[6]), F(array2[7]), F(array2[8]), F(array2[9]), F(array2[10]));
					if (array2.Length >= 19)
					{
						mg_cw_Item2.CX = new float[8];
						for (int l = 0; l < 8; l++)
						{
							mg_cw_Item2.CX[l] = F(array2[11 + l]);
						}
					}
					mg_cw_FrameDef.Items.Add(mg_cw_Item2);
					break;
				}
				case "N":
				{
					mg_cw_Sym mg_cw_Sym2 = Sym(I(array2[1]));
					int num6 = I(array2[2]);
					if (mg_cw_Sym2 != null && num6 >= 1 && num6 <= mg_cw_Sym2.Count)
					{
						if (mg_cw_Sym2.Sounds == null)
						{
							mg_cw_Sym2.Sounds = new List<KeyValuePair<string, int>>[mg_cw_Sym2.Count + 1];
						}
						if (mg_cw_Sym2.Sounds[num6] == null)
						{
							mg_cw_Sym2.Sounds[num6] = new List<KeyValuePair<string, int>>();
						}
						mg_cw_Sym2.Sounds[num6].Add(new KeyValuePair<string, int>(array2[3], I(array2[4])));
					}
					break;
				}
				case "Q":
				{
					mg_cw_Sym mg_cw_Sym3 = Sym(I(array2[1]));
					if (mg_cw_Sym3 != null)
					{
						mg_cw_Sym3.ReleaseSound = array2[2];
					}
					break;
				}
				case "X":
				{
					mg_cw_TextDef mg_cw_TextDef = new mg_cw_TextDef();
					mg_cw_TextDef.Id = I(array2[1]);
					mg_cw_TextDef.Font = Unesc(array2[2]);
					mg_cw_TextDef.Size = F(array2[3]);
					uint num4 = uint.Parse(array2[4], NumberStyles.HexNumber, CultureInfo.InvariantCulture);
					mg_cw_TextDef.Color = new Color((float)((num4 >> 16) & 0xFF) / 255f, (float)((num4 >> 8) & 0xFF) / 255f, (float)(num4 & 0xFF) / 255f, (float)((num4 >> 24) & 0xFF) / 255f);
					mg_cw_TextDef.Align = I(array2[5]);
					mg_cw_TextDef.Leading = F(array2[6]);
					mg_cw_TextDef.Wrap = array2[7] == "1";
					mg_cw_TextDef.Multi = array2[8] == "1";
					mg_cw_TextDef.Html = array2[9] == "1";
					mg_cw_TextDef.X0 = F(array2[10]);
					mg_cw_TextDef.Y0 = F(array2[11]);
					mg_cw_TextDef.X1 = F(array2[12]);
					mg_cw_TextDef.Y1 = F(array2[13]);
					mg_cw_TextDef.Var = Unesc(array2[14]);
					mg_cw_TextDef.Text = Unesc(array2[15]);
					Texts[mg_cw_TextDef.Id] = mg_cw_TextDef;
					break;
				}
				case "W":
				{
					mg_cw_TextDef value5;
					if (Texts.TryGetValue(I(array2[1]), out value5))
					{
						uint num5 = uint.Parse(array2[2], NumberStyles.HexNumber, CultureInfo.InvariantCulture);
						value5.Glows.Add(new mg_cw_Glow
						{
							Color = new Color((float)((num5 >> 16) & 0xFF) / 255f, (float)((num5 >> 8) & 0xFF) / 255f, (float)(num5 & 0xFF) / 255f, (float)((num5 >> 24) & 0xFF) / 255f),
							Blur = F(array2[3]),
							Strength = F(array2[4]),
							Inner = array2[5] == "1"
						});
					}
					break;
				}
				}
			}
		}
	}
}
