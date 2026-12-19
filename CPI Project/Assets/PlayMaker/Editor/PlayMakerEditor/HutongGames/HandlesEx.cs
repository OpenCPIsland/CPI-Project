using UnityEditor;
using UnityEngine;

namespace HutongGames
{
	public static class HandlesEx
	{
		private static readonly Vector3[] framePoints = new Vector3[5];

		public static void DrawFrame(this Rect rect, Color color)
		{
			framePoints[0] = new Vector3(rect.x, rect.y);
			framePoints[1] = new Vector3(rect.xMax, rect.y);
			framePoints[2] = new Vector3(rect.xMax, rect.yMax);
			framePoints[3] = new Vector3(rect.x, rect.yMax);
			framePoints[4] = new Vector3(rect.x, rect.y);
			Color color2 = Handles.color;
			Handles.color = color;
			Handles.DrawPolyLine(framePoints);
			Handles.color = color2;
		}

		public static void DrawFrameWithLabel(this Rect rect, Color color, string label)
		{
			framePoints[0] = new Vector3(rect.x, rect.y);
			framePoints[1] = new Vector3(rect.xMax, rect.y);
			framePoints[2] = new Vector3(rect.xMax, rect.yMax);
			framePoints[3] = new Vector3(rect.x, rect.yMax);
			framePoints[4] = new Vector3(rect.x, rect.y);
			Color color2 = Handles.color;
			Handles.color = color;
			Handles.DrawPolyLine(framePoints);
			Handles.Label(framePoints[0], label);
			Handles.color = color2;
		}
	}
}
