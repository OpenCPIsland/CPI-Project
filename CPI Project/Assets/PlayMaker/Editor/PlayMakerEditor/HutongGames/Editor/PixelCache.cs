using HutongGames.Extensions;
using UnityEditor;
using UnityEngine;

namespace HutongGames.Editor
{
	public class PixelCache
	{
		public static bool DebugArea;

		private readonly EditorWindow window;

		private bool isDocked;

		private Rect area;

		private float screenWidth;

		private float screenHeight;

		private Texture2D cachedTexture;

		private bool invalid;

		private readonly Vector3[] debugPoints = new Vector3[4];

		public PixelCache(EditorWindow window)
		{
			this.window = window;
			if (window == null)
			{
				Debug.LogError("Window is required!");
			}
			isDocked = EditorHacks.IsDocked(window);
		}

		public bool Draw(Rect _area)
		{
			if (window == null || cachedTexture == null)
			{
				return false;
			}
			EventType type = Event.current.type;
			if (type == EventType.Layout)
			{
				invalid = !IsCacheValid(_area);
				if (invalid)
				{
					cachedTexture = null;
					return false;
				}
			}
			if (type != EventType.Repaint)
			{
				return true;
			}
			Rect position = area;
			if (EditorGUIUtility.pixelsPerPoint > 1f)
			{
				position.y += 2f;
			}
			GUI.DrawTexture(position, cachedTexture);
			if (DebugArea)
			{
				Handles.color = Color.red;
				Handles.DrawLine(debugPoints[0], debugPoints[2]);
				Handles.DrawLine(debugPoints[1], debugPoints[3]);
			}
			return true;
		}

		public void OnRepaint(Rect _area, bool canCapture)
		{
			if (!(window == null) && invalid && canCapture)
			{
				CaptureArea(_area);
			}
		}

		public void Invalidate()
		{
			invalid = true;
		}

		private bool IsCacheValid(Rect _area)
		{
			if (invalid)
			{
				return false;
			}
			if (cachedTexture == null)
			{
				return false;
			}
			if (area.IsDifferent(_area))
			{
				return false;
			}
			if (!Mathf.Approximately(screenWidth, window.position.width))
			{
				return false;
			}
			if (!Mathf.Approximately(screenHeight, window.position.height))
			{
				return false;
			}
			bool flag = isDocked;
			isDocked = EditorHacks.IsDocked(window);
			if (isDocked != flag)
			{
				return false;
			}
			return true;
		}

		private void CaptureArea(Rect _area)
		{
			invalid = false;
			area = _area;
			screenWidth = window.position.width;
			screenHeight = window.position.height;
			Rect rect = new Rect(area);
			rect.y = screenHeight - area.height - area.y;
			Rect rect2 = rect;
			rect2 = rect2.Scale(EditorGUIUtility.pixelsPerPoint);
			cachedTexture = new Texture2D((int)rect2.width, (int)rect2.height, TextureFormat.RGB24, mipChain: false);
			cachedTexture.ReadPixels(rect2, 0, 0);
			cachedTexture.Apply();
			debugPoints[0] = new Vector3(_area.x, _area.y);
			debugPoints[1] = new Vector3(_area.xMax, _area.y);
			debugPoints[2] = new Vector3(_area.xMax, _area.yMax - 1f);
			debugPoints[3] = new Vector3(_area.x, _area.yMax - 1f);
		}
	}
}
