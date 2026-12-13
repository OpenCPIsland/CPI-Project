using UnityEditor;
using UnityEngine;

public class LineDrawer
{
	private Color color = Color.white;

	private Color drawColor = Color.white;

	private Vector3 lineStart;

	private Vector3 lineEnd;

	public void SetColor(Color color)
	{
		this.color = color;
		drawColor = color;
		Handles.color = color;
	}

	public void SetAlpha(float alpha)
	{
		drawColor = color;
		drawColor.a = alpha;
		Handles.color = drawColor;
	}

	public void DrawVerticalLine(float alpha, float x, float y0, float y1)
	{
		DrawLine(alpha, x, y0, x, y1);
	}

	public void DrawVerticalLine(float x, float y0, float y1)
	{
		DrawLine(x, y0, x, y1);
	}

	public void DrawLine(float alpha, float x0, float y0, float x1, float y1)
	{
		SetAlpha(alpha);
		DrawLine(x0, y0, x1, y1);
	}

	public void DrawLine(float x0, float y0, float x1, float y1)
	{
		lineStart.Set(x0, y0, 0f);
		lineEnd.Set(x1, y1, 0f);
		Handles.DrawLine(lineStart, lineEnd);
	}

	public void DrawThickVerticalLine(float alpha, float x0, float y0, float y1)
	{
		SetAlpha(alpha);
		DrawThickVerticalLine(x0, y0, y1);
	}

	public void DrawThickVerticalLine(float x0, float y0, float y1)
	{
		lineStart.Set(x0, y0, 0f);
		lineEnd.Set(x0, y1, 0f);
		Handles.DrawLine(lineStart, lineEnd);
		lineStart.x++;
		lineEnd.x++;
		Handles.DrawLine(lineStart, lineEnd);
	}
}
