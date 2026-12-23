using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DanceContest
{
	public class mg_dc_Lights : MonoBehaviour
	{
		[Serializable]
		public class Rig
		{
			public mg_dc_Anim Anim;

			public Image[] Beams;
		}

		private class Mask
		{
			public int Width;

			public int Height;

			public float[] Alpha;
		}

		public Image Ambience;

		public GameObject Still;

		public Rig[] Rigs;

		public RawImage Trail;

		public int TrailWidth;

		public int TrailHeight;

		public Color[] Main;

		public Color[] Second;

		public Color[] Third;

		public float BeamAlpha;

		public float Fade;

		private readonly Dictionary<Sprite, Mask> m_masks = new Dictionary<Sprite, Mask>();

		private Texture2D m_texture;

		private Color32[] m_pixels;

		private Vector4[] m_buffer;

		private int m_rig = -1;

		private int m_level;

		private float m_time;

		private bool m_dirty;

		public void SetRating(mg_dc_ERating _rating)
		{
			if (m_rig == (int)_rating)
			{
				return;
			}
			m_rig = (int)_rating;
			Still.SetActive(false);
			for (int i = 0; i < Rigs.Length; i++)
			{
				Rigs[i].Anim.gameObject.SetActive(i == m_rig);
			}
		}

		public void SetIdle()
		{
			m_rig = -1;
			Still.SetActive(true);
			SetAmbience(Color.white);
			foreach (Rig rig in Rigs)
			{
				rig.Anim.gameObject.SetActive(false);
			}
		}

		public void Clear()
		{
			if (m_buffer != null)
			{
				Array.Clear(m_buffer, 0, m_buffer.Length);
				Upload();
			}
		}

		public void SetBeat(float _phase, int _level)
		{
			if (m_rig < 0)
			{
				return;
			}
			m_level = _level;
			SetAmbience(Main[_level]);
			mg_dc_Anim anim = Rigs[m_rig].Anim;
			anim.ShowFrame(Mathf.RoundToInt(anim.States[0].Frames * _phase) - 1);
		}

		public void Tick(float _deltaTime)
		{
			m_time += _deltaTime * mg_dc_Constants.FRAME_RATE;
			if (m_time < 1f)
			{
				return;
			}
			m_time = Mathf.Min(m_time - 1f, 1f);
			if (m_buffer == null)
			{
				Create();
			}
			if (m_rig >= 0)
			{
				Image[] beams = Rigs[m_rig].Beams;
				for (int i = 0; i < beams.Length; i++)
				{
					if (beams[i].gameObject.activeSelf)
					{
						DrawBeam(beams[i], ((i == 0) ? Main : ((i == 1) ? Second : Third))[m_level]);
					}
				}
				m_dirty = true;
			}
			if (m_dirty)
			{
				m_dirty = FadeOut();
				Upload();
			}
		}

		private void OnDestroy()
		{
			if (m_texture != null)
			{
				Destroy(m_texture);
			}
		}

		private void Create()
		{
			m_buffer = new Vector4[TrailWidth * TrailHeight];
			m_pixels = new Color32[m_buffer.Length];
			m_texture = new Texture2D(TrailWidth, TrailHeight, TextureFormat.RGBA32, false);
			m_texture.wrapMode = TextureWrapMode.Clamp;
			Upload();
			Trail.texture = m_texture;
			Trail.enabled = true;
		}

		private Mask GetMask(Sprite _sprite)
		{
			Mask mask;
			if (!m_masks.TryGetValue(_sprite, out mask))
			{
				Rect rect = _sprite.rect;
				mask = new Mask();
				mask.Width = (int)rect.width;
				mask.Height = (int)rect.height;
				mask.Alpha = new float[mask.Width * mask.Height];
				Color32[] pixels = _sprite.texture.GetPixels32();
				for (int i = 0; i < mask.Height; i++)
				{
					int num = ((int)rect.y + i) * _sprite.texture.width + (int)rect.x;
					for (int j = 0; j < mask.Width; j++)
					{
						mask.Alpha[i * mask.Width + j] = (float)(int)pixels[num + j].a / 255f;
					}
				}
				m_masks.Add(_sprite, mask);
			}
			return mask;
		}

		private void DrawBeam(Image _beam, Color _color)
		{
			Mask mask = GetMask(_beam.sprite);
			RectTransform rectTransform = _beam.rectTransform;
			RectTransform rectTransform2 = Trail.rectTransform;
			Vector2 position = rectTransform.anchoredPosition - rectTransform2.anchoredPosition;
			Vector2 pivot = rectTransform.pivot;
			Vector2 size = rectTransform.sizeDelta;
			Vector3 scale = rectTransform.localScale;
			float f = rectTransform.localEulerAngles.z * Mathf.Deg2Rad;
			float cos = Mathf.Cos(f);
			float sin = Mathf.Sin(f);
			float pixelX = rectTransform2.sizeDelta.x / TrailWidth;
			float pixelY = rectTransform2.sizeDelta.y / TrailHeight;
			float minX = float.MaxValue;
			float maxX = float.MinValue;
			float minY = float.MaxValue;
			float maxY = float.MinValue;
			for (int i = 0; i < 4; i++)
			{
				float cornerX = ((i & 1) - pivot.x) * size.x * scale.x;
				float cornerY = ((i >> 1) - pivot.y) * size.y * scale.y;
				float x = position.x + cos * cornerX - sin * cornerY;
				float y = position.y + sin * cornerX + cos * cornerY + rectTransform2.sizeDelta.y;
				minX = Mathf.Min(minX, x);
				maxX = Mathf.Max(maxX, x);
				minY = Mathf.Min(minY, y);
				maxY = Mathf.Max(maxY, y);
			}
			int left = Mathf.Max(0, Mathf.FloorToInt(minX / pixelX));
			int right = Mathf.Min(TrailWidth - 1, Mathf.CeilToInt(maxX / pixelX));
			int bottom = Mathf.Max(0, Mathf.FloorToInt(minY / pixelY));
			int top = Mathf.Min(TrailHeight - 1, Mathf.CeilToInt(maxY / pixelY));
			float toMaskX = mask.Width / (size.x * scale.x);
			float toMaskY = mask.Height / (size.y * scale.y);
			for (int j = bottom; j <= top; j++)
			{
				float offsetY = (j + 0.5f) * pixelY - rectTransform2.sizeDelta.y - position.y;
				for (int k = left; k <= right; k++)
				{
					float offsetX = (k + 0.5f) * pixelX - position.x;
					float alpha = Sample(mask, (cos * offsetX + sin * offsetY) * toMaskX + pivot.x * mask.Width, (cos * offsetY - sin * offsetX) * toMaskY + pivot.y * mask.Height) * BeamAlpha;
					if (alpha > 0f)
					{
						int index = j * TrailWidth + k;
						Vector4 value = m_buffer[index];
						float rest = 1f - alpha;
						value.x = _color.r * alpha + value.x * rest;
						value.y = _color.g * alpha + value.y * rest;
						value.z = _color.b * alpha + value.z * rest;
						value.w = alpha + value.w * rest;
						m_buffer[index] = value;
					}
				}
			}
		}

		private static float Sample(Mask _mask, float _x, float _y)
		{
			_x -= 0.5f;
			_y -= 0.5f;
			int num = (_x >= 0f) ? (int)_x : (-1);
			int num2 = (_y >= 0f) ? (int)_y : (-1);
			if (_x < -1f || _y < -1f || num >= _mask.Width || num2 >= _mask.Height)
			{
				return 0f;
			}
			float num3 = _x - num;
			float num4 = _y - num2;
			return (Get(_mask, num, num2) * (1f - num3) + Get(_mask, num + 1, num2) * num3) * (1f - num4) + (Get(_mask, num, num2 + 1) * (1f - num3) + Get(_mask, num + 1, num2 + 1) * num3) * num4;
		}

		private static float Get(Mask _mask, int _x, int _y)
		{
			return (_x < 0 || _y < 0 || _x >= _mask.Width || _y >= _mask.Height) ? 0f : _mask.Alpha[_y * _mask.Width + _x];
		}

		private bool FadeOut()
		{
			bool result = false;
			for (int i = 0; i < m_buffer.Length; i++)
			{
				Vector4 value = m_buffer[i];
				if (value.w <= 0f)
				{
					continue;
				}
				value.x *= Fade;
				value.y *= Fade;
				value.z *= Fade;
				value.w *= Fade;
				if (value.w < 0.004f)
				{
					value = default(Vector4);
				}
				else
				{
					result = true;
				}
				m_buffer[i] = value;
			}
			return result;
		}

		private void Upload()
		{
			for (int i = 0; i < m_buffer.Length; i++)
			{
				Vector4 value = m_buffer[i];
				if (value.w <= 0f)
				{
					m_pixels[i].a = 0;
					continue;
				}
				float num = 255f / value.w;
				m_pixels[i] = new Color32((byte)Mathf.Min(255f, value.x * num), (byte)Mathf.Min(255f, value.y * num), (byte)Mathf.Min(255f, value.z * num), (byte)(value.w * 255f));
			}
			m_texture.SetPixels32(m_pixels);
			m_texture.Apply(false);
		}

		private void SetAmbience(Color _color)
		{
			_color.a = Ambience.color.a;
			Ambience.color = _color;
		}
	}
}
