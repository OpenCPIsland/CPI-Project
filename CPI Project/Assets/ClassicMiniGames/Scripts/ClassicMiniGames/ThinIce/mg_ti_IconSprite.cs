using UnityEngine;
using UnityEngine.UI;

namespace ThinIce
{
	[RequireComponent(typeof(Image))]
	public class mg_ti_IconSprite : MonoBehaviour
	{
		public Sprite[] Frames;

		public float FrameRate = 23f;

		public float TileSize = 30f;

		public Vector2 Offset;

		public Vector2 Scale = Vector2.one;

		private Image m_image;

		private int m_frame = -1;

		private void Awake()
		{
			m_image = GetComponent<Image>();
			RectTransform rectTransform = (RectTransform)base.transform;
			rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
			rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
		}

		private void OnEnable()
		{
			m_frame = -1;
			Show();
		}

		private void Update()
		{
			Show();
		}

		private void Show()
		{
			if (Frames == null || Frames.Length == 0 || m_image == null)
			{
				return;
			}
			int num = (Frames.Length > 1) ? ((int)(Time.unscaledTime * FrameRate) % Frames.Length) : 0;
			if (num == m_frame)
			{
				return;
			}
			m_frame = num;
			Sprite sprite = Frames[num];
			m_image.sprite = sprite;
			m_image.enabled = sprite != null;
			if (sprite == null)
			{
				return;
			}
			RectTransform rectTransform = (RectTransform)base.transform;
			Rect rect = sprite.rect;
			float num2 = TileSize / sprite.pixelsPerUnit;
			rectTransform.pivot = new Vector2(sprite.pivot.x / rect.width, sprite.pivot.y / rect.height);
			rectTransform.sizeDelta = new Vector2(rect.width * num2, rect.height * num2);
			rectTransform.anchoredPosition = Offset * TileSize;
			rectTransform.localScale = new Vector3(Scale.x, Scale.y, 1f);
		}
	}
}
