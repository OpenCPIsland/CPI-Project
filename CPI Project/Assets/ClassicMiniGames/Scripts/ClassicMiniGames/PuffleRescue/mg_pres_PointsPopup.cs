using TMPro;
using UnityEngine;

namespace PuffleRescue
{
	public class mg_pres_PointsPopup : MonoBehaviour
	{
		private const float LIFE = 25f / 24f;

		private const float FADE = 5f / 24f;

		private const float RISE = 1.4f;

		private Vector3 m_world;

		private Camera m_camera;

		private RectTransform m_canvasRect;

		private Canvas m_canvas;

		private TMP_Text m_text;

		private float m_time;

		internal void Setup(Vector3 _world, Camera _camera, Canvas _canvas, TMP_Text _text)
		{
			m_world = _world;
			m_camera = _camera;
			m_canvas = _canvas;
			m_canvasRect = _canvas.transform as RectTransform;
			m_text = _text;
			Place();
		}

		private void Update()
		{
			m_time += Time.deltaTime;
			if (m_time >= LIFE)
			{
				Object.Destroy(base.gameObject);
				return;
			}
			if (m_text != null)
			{
				m_text.alpha = (m_time > LIFE - FADE) ? Mathf.Clamp01((LIFE - m_time) / FADE) : 1f;
			}
			Place();
		}

		private void Place()
		{
			if (m_camera == null || m_canvasRect == null)
			{
				return;
			}
			Vector3 position = m_camera.WorldToScreenPoint(m_world + new Vector3(0f, RISE * Mathf.Clamp01(m_time / LIFE), 0f));
			Camera cam = (m_canvas.renderMode == RenderMode.ScreenSpaceOverlay) ? null : m_canvas.worldCamera;
			Vector2 localPoint;
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(m_canvasRect, position, cam, out localPoint))
			{
				((RectTransform)base.transform).anchoredPosition = localPoint;
			}
		}
	}
}
