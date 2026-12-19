using HutongGames.Extensions;
using UnityEngine;

namespace HutongGames.Editor
{
	public class EditorZoomArea
	{

		private static Matrix4x4 _prevGuiMatrix;

		public static Rect Begin(float zoomScale, Rect screenCoordsArea)
		{
			GUI.EndGroup();
			Rect rect = screenCoordsArea.ScaleSizeBy(1f / zoomScale, screenCoordsArea.TopLeft());
			if (Mathf.Approximately(zoomScale, 1f))
			{
				rect = screenCoordsArea;
			}
			rect.y += 21f;
			GUI.BeginGroup(rect);
			_prevGuiMatrix = GUI.matrix;
			if (zoomScale < 1f)
			{
				Matrix4x4 matrix4x = Matrix4x4.TRS(rect.TopLeft(), Quaternion.identity, Vector3.one);
				Matrix4x4 matrix4x2 = Matrix4x4.Scale(new Vector3(zoomScale, zoomScale, 1f));
				GUI.matrix = matrix4x * matrix4x2 * matrix4x.inverse * GUI.matrix;
			}
			else
			{
				GUI.matrix = Matrix4x4.identity;
			}
			return rect;
		}

		public static void End()
		{
			GUI.matrix = _prevGuiMatrix;
			GUI.EndGroup();
			GUI.BeginGroup(new Rect(0f, 21f, Screen.width, Screen.height));
		}
	}
}
