using System;
using UnityEngine;
using UnityEngine.UI;

namespace SystemDefender
{
	public class mg_sdef_Clip : MonoBehaviour
	{
		private const float FRAME_TIME = 0.04f;

		private int[] m_frames;

		private Image m_image;

		private RectTransform m_imageRect;

		private int m_frame;

		private int m_playFrom;

		private int m_playTo;

		private bool m_playing;

		private bool m_loop;

		private float m_timer;

		private Action m_onDone;

		public string Tag
		{
			get;
			private set;
		}

		public int Frame
		{
			get
			{
				return m_frame;
			}
		}

		public int FrameCount
		{
			get
			{
				return (m_frames != null) ? m_frames.Length : 0;
			}
		}

		public bool Playing
		{
			get
			{
				return m_playing;
			}
		}

		public RectTransform Rect
		{
			get;
			private set;
		}

		public Image Image
		{
			get
			{
				return m_image;
			}
		}

		public static RectTransform Node(string name, Transform parent, float x, float y)
		{
			GameObject gameObject = new GameObject(name, typeof(RectTransform));
			RectTransform rectTransform = (RectTransform)gameObject.transform;
			rectTransform.SetParent(parent, false);
			rectTransform.anchorMin = new Vector2(0f, 1f);
			rectTransform.anchorMax = new Vector2(0f, 1f);
			rectTransform.pivot = new Vector2(0f, 1f);
			rectTransform.sizeDelta = Vector2.zero;
			rectTransform.anchoredPosition = new Vector2(x, 0f - y);
			return rectTransform;
		}

		public static mg_sdef_Clip Create(string tag, Transform parent, float x, float y, int frame = 1)
		{
			RectTransform rectTransform = Node(tag, parent, x, y);
			mg_sdef_Clip clip = rectTransform.gameObject.AddComponent<mg_sdef_Clip>();
			clip.Init(tag, rectTransform);
			clip.GotoAndStop(frame);
			return clip;
		}

		private void Init(string tag, RectTransform rect)
		{
			Tag = tag;
			Rect = rect;
			m_frames = mg_sdef_Art.Clip(tag);
			GameObject gameObject = new GameObject("img", typeof(RectTransform));
			m_imageRect = (RectTransform)gameObject.transform;
			m_imageRect.SetParent(rect, false);
			m_imageRect.anchorMin = new Vector2(0f, 1f);
			m_imageRect.anchorMax = new Vector2(0f, 1f);
			m_imageRect.pivot = new Vector2(0f, 1f);
			m_image = gameObject.AddComponent<Image>();
			m_image.raycastTarget = false;
		}

		public void SetPosition(float x, float y)
		{
			Rect.anchoredPosition = new Vector2(x, 0f - y);
		}

		public void SetScale(float x, float y)
		{
			Rect.localScale = new Vector3(x, y, 1f);
		}

		public void SetVisible(bool visible)
		{
			if (base.gameObject.activeSelf != visible)
			{
				base.gameObject.SetActive(visible);
			}
		}

		public void SetAlpha(float a)
		{
			Color color = m_image.color;
			color.a = a;
			m_image.color = color;
		}

		public void GotoAndStop(int frame)
		{
			m_playing = false;
			Show(frame);
		}

		public void Play(int from, int to, bool loop, Action onDone = null)
		{
			m_playFrom = from;
			m_playTo = Mathf.Min(to, FrameCount);
			m_loop = loop;
			m_onDone = onDone;
			m_playing = true;
			m_timer = 0f;
			Show(from);
		}

		public void Stop()
		{
			m_playing = false;
		}

		private void Show(int frame)
		{
			m_frame = Mathf.Clamp(frame, 1, Mathf.Max(1, FrameCount));
			int num = (FrameCount > 0) ? m_frames[m_frame - 1] : (-1);
			if (num < 0)
			{
				m_image.enabled = false;
				return;
			}
			mg_sdef_SpriteInfo spriteInfo = mg_sdef_Art.Info(num);
			m_image.sprite = mg_sdef_Art.Sprite(num);
			m_image.enabled = m_image.sprite != null;
			m_imageRect.anchoredPosition = new Vector2(spriteInfo.X, 0f - spriteInfo.Y);
			m_imageRect.sizeDelta = new Vector2(spriteInfo.W, spriteInfo.H);
		}

		public void Tick(float dt)
		{
			if (!m_playing)
			{
				return;
			}
			m_timer += dt;
			while (m_playing && m_timer >= FRAME_TIME)
			{
				m_timer -= FRAME_TIME;
				if (m_frame >= m_playTo)
				{
					if (m_loop)
					{
						Show(m_playFrom);
						continue;
					}
					m_playing = false;
					Action onDone = m_onDone;
					m_onDone = null;
					if (onDone != null)
					{
						onDone();
					}
				}
				else
				{
					Show(m_frame + 1);
				}
			}
		}

		private void Update()
		{
			if (!MinigameFramework.MinigameManager.IsPaused)
			{
				Tick(Time.deltaTime);
			}
		}

		public bool HitTest(RectTransform stage, Vector2 point)
		{
			if (!base.gameObject.activeInHierarchy || !m_image.enabled)
			{
				return false;
			}
			Vector3[] array = new Vector3[4];
			m_imageRect.GetWorldCorners(array);
			Vector3 vector = stage.InverseTransformPoint(array[0]);
			Vector3 vector2 = stage.InverseTransformPoint(array[2]);
			float num = Mathf.Min(vector.x, vector2.x);
			float num2 = Mathf.Max(vector.x, vector2.x);
			float num3 = Mathf.Min(0f - vector.y, 0f - vector2.y);
			float num4 = Mathf.Max(0f - vector.y, 0f - vector2.y);
			return point.x >= num && point.x <= num2 && point.y >= num3 && point.y <= num4;
		}
	}
}
