using UnityEngine;

namespace HutongGames
{
	public static class GUIStyleHelpers
	{
		public static Vector2 GetBackgroundSize(this GUIStyle guiStyle)
		{
			Texture2D background = guiStyle.normal.background;
			if (!(background == null))
			{
				return new Vector2(background.width, background.height);
			}
			return Vector2.zero;
		}

		public static void Draw(this GUIStyle guiStyle, Rect rect)
		{
			guiStyle.Draw(rect, isHover: false, isActive: false, on: false, hasKeyboardFocus: false);
		}

		public static void Draw(this GUIStyle guiStyle, Rect rect, string text)
		{
			guiStyle.Draw(rect, text, isHover: false, isActive: false, on: false, hasKeyboardFocus: false);
		}

		public static void Draw(this GUIStyle guiStyle, Rect rect, Texture texture)
		{
			guiStyle.Draw(rect, texture, isHover: false, isActive: false, on: false, hasKeyboardFocus: false);
		}

		public static void Draw(this GUIStyle guiStyle, Rect rect, Color color)
		{
			if (guiStyle != null)
			{
				Color color2 = GUI.color;
				GUI.color = color;
				guiStyle.Draw(rect, isHover: false, isActive: false, on: false, hasKeyboardFocus: false);
				GUI.color = color2;
			}
		}

		public static void Draw(this GUIStyle guiStyle, Rect rect, GUIContent content, Color backgroundColor, Color contentColor)
		{
			if (guiStyle != null)
			{
				Color backgroundColor2 = GUI.backgroundColor;
				Color contentColor2 = GUI.contentColor;
				GUI.backgroundColor = backgroundColor;
				GUI.contentColor = contentColor;
				guiStyle.Draw(rect, content, isHover: false, isActive: false, on: false, hasKeyboardFocus: false);
				GUI.backgroundColor = backgroundColor2;
				GUI.contentColor = contentColor2;
			}
		}

		public static void Draw(this GUIStyle guiStyle, Rect rect, string text, Color color)
		{
			if (guiStyle != null)
			{
				Color color2 = GUI.color;
				GUI.color = color;
				guiStyle.Draw(rect, text, isHover: false, isActive: false, on: false, hasKeyboardFocus: false);
				GUI.color = color2;
			}
		}

		public static void Draw(this GUIStyle guiStyle, Rect rect, string text, Color backgroundColor, Color contentColor)
		{
			if (guiStyle != null)
			{
				Color backgroundColor2 = GUI.backgroundColor;
				Color contentColor2 = GUI.contentColor;
				GUI.backgroundColor = backgroundColor;
				GUI.contentColor = contentColor;
				guiStyle.Draw(rect, text, isHover: false, isActive: false, on: false, hasKeyboardFocus: false);
				GUI.backgroundColor = backgroundColor2;
				GUI.contentColor = contentColor2;
			}
		}

		public static void Draw(this GUIStyle guiStyle, Rect rect, Texture texture, Color color)
		{
			if (guiStyle != null)
			{
				Color color2 = GUI.color;
				GUI.color = color;
				guiStyle.Draw(rect, texture, isHover: false, isActive: false, on: false, hasKeyboardFocus: false);
				GUI.color = color2;
			}
		}

		public static void Draw(this GUIStyle guiStyle, Rect rect, Color color, float rotation, Vector2 pivotPoint)
		{
			Matrix4x4 matrix = GUI.matrix;
			GUIUtility.RotateAroundPivot(rotation, pivotPoint);
			guiStyle.Draw(rect, color);
			GUI.matrix = matrix;
		}
	}
}
