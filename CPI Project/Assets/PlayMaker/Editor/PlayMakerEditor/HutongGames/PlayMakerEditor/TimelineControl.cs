using System.ComponentModel;
using HutongGames.Editor;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class TimelineControl
	{
		public delegate void TimelineClickedHandler(float time);

		public TimelineClickedHandler TimelineClicked;

		private float length;

		private float offset;

		private Rect area;

		private float timeScale = 200f;

		private float majorTickUnits;

		private float minorTickUnits;

		private float toolbarHeight;

		private Rect toolbarRect;

		private Rect graphRect;

		private Rect tickLabelRect = new Rect(0f, 0f, 100f, 20f);

		private Rect debugLineRect;

		private Color labelColor;

		private readonly float[] tickUnits = new float[13]
		{
			0.01f, 0.05f, 0.1f, 0.5f, 1f, 5f, 10f, 30f, 60f, 300f,
			600f, 1800f, 3600f
		};

		private readonly LineDrawer line = new LineDrawer();

		public bool NeedsRepaint { get; private set; }

		public float Length
		{
			get
			{
				return length;
			}
			set
			{
				length = Mathf.Clamp(value, 0f, float.PositiveInfinity);
			}
		}

		public float CanvasWidth => Mathf.Max(length * timeScale, offset * timeScale + area.width);

		public float CanvasOffset
		{
			get
			{
				return offset * timeScale;
			}
			set
			{
				offset = value / timeScale;
			}
		}

		public float VisibleRangeStart => Offset;

		public float VisibleRangeEnd => Offset + area.width / timeScale;

		public float VisibleTimeSpan => area.width / timeScale;

		public float Offset
		{
			get
			{
				return offset;
			}
			set
			{
				offset = Mathf.Clamp(value, 0f, Length);
			}
		}

		public float TimeScale
		{
			get
			{
				return timeScale;
			}
			set
			{
				timeScale = Mathf.Clamp(value, 1f, 100000f);
			}
		}

		public float TimeToScreenPosition(float time)
		{
			return (time - offset) * timeScale;
		}

		public float ScreenPositionToTime(float screenPos)
		{
			return (screenPos + offset * timeScale) / timeScale;
		}

		public void Move(float deltaX)
		{
			Offset += deltaX / timeScale;
			NeedsRepaint = true;
		}

		public void SetLength(float time)
		{
			if (length <= VisibleRangeEnd && time > VisibleRangeEnd - 20f / timeScale)
			{
				Offset = time - area.width / timeScale + VisibleTimeSpan * 0.5f;
				NeedsRepaint = true;
			}
			length = time;
		}

		public void Zoom(float center, float delta)
		{
			float num = ScreenPositionToTime(center);
			TimeScale += delta / majorTickUnits;
			Offset = num - center / timeScale;
			NeedsRepaint = true;
		}

		public void FrameTime(float time, float padding = 0f)
		{
			if (time < VisibleRangeStart)
			{
				Offset = time - padding / timeScale;
			}
			if (time > VisibleRangeEnd)
			{
				Offset = time + padding / timeScale - VisibleTimeSpan;
			}
		}

		public void OnGUI(Rect area)
		{
			this.area = area;
			Event current = Event.current;
			EventType type = Event.current.type;
			toolbarHeight = EditorStyles.toolbar.fixedHeight;
			UpdateTicks();
			labelColor = EditorStyles.label.normal.textColor;
			line.SetColor(labelColor);
			toolbarRect.Set(area.x, area.y, area.width, toolbarHeight);
			GUI.Box(toolbarRect, GUIContent.none, EditorStyles.toolbar);
			GUI.BeginGroup(area);
			GUIHelpers.BeginGuiColor(Color.white);
			if (type == EventType.Repaint)
			{
				graphRect.Set(0f, toolbarHeight, area.width, area.height - toolbarHeight);
				FsmEditorStyles.Background.Draw(graphRect, isHover: false, isActive: false, on: false, hasKeyboardFocus: false);
				DrawTicks(area);
			}
			if (type == EventType.ScrollWheel && current.mousePosition.x > 0f)
			{
				Zoom(current.mousePosition.x, 0f - current.delta.y);
				current.Use();
			}
			if (type == EventType.MouseDrag && (current.button == 2 || Keyboard.AltAction()))
			{
				Move(0f - current.delta.x);
				current.Use();
			}
			GUIHelpers.EndGuiColor();
			GUI.EndGroup();
			if (area.Contains(current.mousePosition) && type == EventType.MouseDown && current.mousePosition.y < toolbarHeight && TimelineClicked != null)
			{
				TimelineClicked(ScreenPositionToTime(current.mousePosition.x - area.x));
			}
		}

		private void DrawTicks(Rect area)
		{
			float num = majorTickUnits * timeScale;
			float num2 = majorTickUnits * Mathf.Floor(offset / majorTickUnits);
			float num3 = TimeToScreenPosition(num2);
			float num4 = offset * timeScale + area.width;
			while (num3 < num4)
			{
				tickLabelRect.x = num3;
				GUI.Label(tickLabelRect, FormatTime(num2), EditorStyles.miniLabel);
				line.DrawVerticalLine(0.75f, num3, 7f, toolbarHeight);
				line.DrawVerticalLine(0.25f, num3, toolbarHeight, area.height);
				if (minorTickUnits > 0f)
				{
					float num5 = majorTickUnits / minorTickUnits;
					float num6 = num / num5;
					float num7 = num3 + num6;
					for (int i = 0; (float)i < num5 - 1f; i++)
					{
						line.DrawVerticalLine(0.5f, num7, 14f, toolbarHeight);
						line.DrawVerticalLine(0.15f, num7, toolbarHeight, area.height);
						num7 += num6;
					}
				}
				num3 += num;
				num2 += majorTickUnits;
			}
		}

		[Localizable(false)]
		private string FormatTime(float time)
		{
			return $"{time:0.00}".Replace('.', ':');
		}

		private void UpdateTicks()
		{
			UpdateTickUnits();
		}

		private void UpdateTickUnits()
		{
			majorTickUnits = tickUnits[tickUnits.Length - 1];
			minorTickUnits = 0f;
			for (int i = 0; i < tickUnits.Length; i++)
			{
				float num = tickUnits[i];
				if (num * timeScale > 50f)
				{
					majorTickUnits = num;
					if (i > 0)
					{
						minorTickUnits = tickUnits[i - 1];
					}
					break;
				}
			}
		}

		public void DrawDebugLine(float time)
		{
			float num = TimeToScreenPosition(time);
			if (!(num < 0f))
			{
				num += area.x - 3f;
				debugLineRect.Set(num, 0f, num, area.height - 15f);
				GUIHelpers.BeginGuiColor(Color.white);
				GUI.Box(debugLineRect, GUIContent.none, FsmEditorStyles.TimelineDebugLine);
				GUIHelpers.EndGuiColor();
			}
		}
	}
}
