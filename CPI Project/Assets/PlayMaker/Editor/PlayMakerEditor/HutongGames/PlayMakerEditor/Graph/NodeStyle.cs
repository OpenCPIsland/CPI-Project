using UnityEngine;

namespace HutongGames.PlayMakerEditor.Graph
{
	public class NodeStyle
	{
		public GUIStyle shadow;

		public GUIStyle box;

		public GUIStyle[] outlines;

		protected NodeStyle()
		{
		}

		public NodeStyle(string basePath, RectOffset border, int shadowOffset = 5)
		{
			box = GraphStyles.NewStyle(basePath);
			box.border = border;
			box.normal.textColor = Color.white;
			shadow = GraphStyles.NewStyle(basePath + "Shadow");
			if (shadow.normal.background != null)
			{
				Texture2D background = shadow.normal.background;
				Texture2D background2 = box.normal.background;
				int num = (background.width - background2.width) / 2;
				int num2 = (background.height - background2.height) / 2;
				shadow.border = new RectOffset(num + 2, num + 2, num2 - shadowOffset + 2, num2 + shadowOffset + 2);
				shadow.overflow = new RectOffset(num, num, num2 - shadowOffset, num2 + shadowOffset);
			}
			outlines = new GUIStyle[4];
			for (int i = 0; i < 4; i++)
			{
				int num3 = i + 1;
				outlines[i] = GraphStyles.NewStyle($"{basePath}Outline{num3}px");
				outlines[i].border = new RectOffset(border.left + i, border.right + i, border.top + i, border.bottom + i);
				outlines[i].overflow = new RectOffset(num3, num3, num3, num3);
			}
		}

		public void Draw(Rect pos, GUIContent content, Color color)
		{
			Color backgroundColor = GUI.backgroundColor;
			GUI.backgroundColor = color;
			Draw(pos, content);
			GUI.backgroundColor = backgroundColor;
		}

		public void Draw(Rect pos, GUIContent content, Color bgColor, Color contentColor)
		{
			Color backgroundColor = GUI.backgroundColor;
			Color contentColor2 = GUI.contentColor;
			GUI.backgroundColor = bgColor;
			GUI.contentColor = contentColor;
			Draw(pos, content);
			GUI.backgroundColor = backgroundColor;
			GUI.contentColor = contentColor2;
		}

		public void DrawShadow(Rect pos)
		{
			if (shadow != null)
			{
				shadow.Draw(pos, isHover: false, isActive: false, on: false, hasKeyboardFocus: false);
			}
		}

		public void Draw(Rect pos, GUIContent content)
		{
			box.Draw(pos, content, isHover: false, isActive: false, on: false, hasKeyboardFocus: false);
		}

		public void DrawOutline(Rect pos, int width, Color color)
		{
			Color backgroundColor = GUI.backgroundColor;
			GUI.backgroundColor = color;
			DrawOutline(pos, width);
			GUI.backgroundColor = backgroundColor;
		}

		public void DrawOutline(Rect pos, int width)
		{
			outlines[width - 1].Draw(pos, isHover: false, isActive: false, on: false, hasKeyboardFocus: false);
		}

		public void SetOverflow(RectOffset overflow)
		{
			box.overflow = overflow;
			shadow.overflow = new RectOffset(shadow.overflow.left + overflow.left, shadow.overflow.right + overflow.right, shadow.overflow.top + overflow.top, shadow.overflow.bottom + overflow.bottom);
			for (int i = 0; i < 4; i++)
			{
				int num = i + 1;
				RectOffset overflow2 = new RectOffset(overflow.left + num, overflow.right + num, overflow.top + num, overflow.bottom + num);
				outlines[i].overflow = overflow2;
			}
		}
	}
}
