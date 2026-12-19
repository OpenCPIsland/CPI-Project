using HutongGames.PlayMaker;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class Link
	{
		public FsmState FromState { get; set; }

		public int TransitionIndex { get; set; }

		public static void DrawArrowHead(Texture leftArrow, Vector2 pos, Color color, bool flipTexture, float scale)
		{
			Color color2 = GUI.color;
			GUI.color = color;
			if (!flipTexture)
			{
				GUI.DrawTexture(new Rect(pos.x, pos.y - (float)leftArrow.height * 0.5f, (float)leftArrow.width * scale, leftArrow.height), leftArrow);
			}
			else
			{
				Matrix4x4 matrix = GUI.matrix;
				GUIUtility.ScaleAroundPivot(new Vector2(-1f, 1f), pos);
				GUI.DrawTexture(new Rect(pos.x, pos.y - (float)leftArrow.height * 0.5f, (float)leftArrow.width * scale, leftArrow.height), leftArrow);
				GUI.matrix = matrix;
			}
			GUI.color = color2;
		}
	}
}
