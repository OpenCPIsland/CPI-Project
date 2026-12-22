using System.Collections.Generic;
using UnityEngine;

namespace HydroHopper
{
	internal class mg_hh_Wake
	{
		private struct Point
		{
			public Vector2 Position;

			public float Time;

			public bool IsStart;
		}

		private const float SPEED = 1.92f;

		private const float SPACING = 0.03f;

		private const float BOTTOM_Y = -3.9f;

		private const float MIN_STEP = 0.01f;

		private const int START_POINTS = 45;

		private const int MAX_STAMPS = 260;

		private readonly List<SpriteRenderer> m_stamps = new List<SpriteRenderer>();

		private readonly List<Point> m_points = new List<Point>();

		private readonly List<Vector2> m_raw = new List<Vector2>();

		private readonly List<Vector2> m_run = new List<Vector2>();

		private float m_time;

		private float m_length;

		private float m_lastLength;

		private float m_z;

		private int m_used;

		private bool m_isBroken;

		public mg_hh_Wake(Transform _root, Vector2 _position)
		{
			foreach (SpriteRenderer item in _root.GetComponentsInChildren<SpriteRenderer>(true))
			{
				m_stamps.Add(item);
			}
			m_z = (m_stamps.Count > 0) ? m_stamps[0].transform.localPosition.z : 0f;
			for (int i = START_POINTS; i >= 0; i--)
			{
				Add(_position, (0f - i) * mg_hh_Constants.TICK, i == START_POINTS);
			}
			Render(_position, true);
		}

		public void Break(Vector2 _position)
		{
			if (!m_isBroken)
			{
				Add(_position, m_time, false);
				m_isBroken = true;
			}
		}

		public void Update(Vector2 _position, bool _isOnWater, float _deltaTime)
		{
			m_time += _deltaTime;
			if (_isOnWater)
			{
				if (m_isBroken)
				{
					Add(_position, m_time, true);
					m_isBroken = false;
				}
				else if (m_points.Count == 0 || m_time - m_points[m_points.Count - 1].Time >= mg_hh_Constants.TICK)
				{
					Add(_position, m_time, m_points.Count == 0);
				}
			}
			while (m_points.Count > 1 && CurrentPosition(m_points[1]).y < BOTTOM_Y)
			{
				m_points.RemoveAt(0);
			}
			if (m_points.Count == 1 && m_isBroken && CurrentPosition(m_points[0]).y < BOTTOM_Y)
			{
				m_points.Clear();
			}
			Render(_position, _isOnWater);
		}

		private void Add(Vector2 _position, float _time, bool _isStart)
		{
			Point item = default(Point);
			item.Position = _position;
			item.Time = _time;
			item.IsStart = _isStart;
			m_points.Add(item);
		}

		private Vector2 CurrentPosition(Point _point)
		{
			return new Vector2(_point.Position.x, _point.Position.y - (m_time - _point.Time) * SPEED);
		}

		private void Render(Vector2 _position, bool _isOnWater)
		{
			m_used = 0;
			m_length = 0f;
			m_raw.Clear();
			for (int i = 0; i < m_points.Count; i++)
			{
				if (i > 0 && m_points[i].IsStart)
				{
					DrawRun();
				}
				m_raw.Add(CurrentPosition(m_points[i]));
			}
			if (_isOnWater && m_raw.Count > 0 && Vector2.Distance(m_raw[m_raw.Count - 1], _position) > MIN_STEP)
			{
				m_raw.Add(_position);
			}
			DrawRun();
			m_lastLength = m_length;
			for (int j = m_used; j < m_stamps.Count; j++)
			{
				if (m_stamps[j].enabled)
				{
					m_stamps[j].enabled = false;
				}
			}
		}

		private void DrawRun()
		{
			int count = m_raw.Count;
			if (count == 0)
			{
				return;
			}
			m_run.Clear();
			for (int i = 0; i < count; i++)
			{
				m_run.Add((i == 0 || i == count - 1) ? m_raw[i] : (m_raw[i - 1] + m_raw[i] * 2f + m_raw[i + 1]) * 0.25f);
			}
			m_raw.Clear();
			float num = Mathf.Max(SPACING, m_lastLength / (MAX_STAMPS - 60));
			Stamp(m_run[0]);
			for (int j = 0; j < count - 1; j++)
			{
				Vector2 vector = m_run[j];
				Vector2 vector2 = m_run[j + 1];
				Vector2 before = (j > 0) ? m_run[j - 1] : (vector * 2f - vector2);
				Vector2 after = (j + 2 < count) ? m_run[j + 2] : (vector2 * 2f - vector);
				float num2 = Vector2.Distance(vector, vector2);
				m_length += num2;
				int num3 = Mathf.Max(1, Mathf.CeilToInt(num2 / num));
				for (int k = 1; k <= num3; k++)
				{
					Stamp(Curve(before, vector, vector2, after, (float)k / num3));
				}
			}
		}

		private static Vector2 Curve(Vector2 _a, Vector2 _b, Vector2 _c, Vector2 _d, float _t)
		{
			float num = Knot(_a, _b);
			float num2 = num + Knot(_b, _c);
			float num3 = num2 + Knot(_c, _d);
			float num4 = Mathf.Lerp(num, num2, _t);
			Vector2 vector = Vector2.LerpUnclamped(_a, _b, num4 / num);
			Vector2 vector2 = Vector2.LerpUnclamped(_b, _c, (num4 - num) / (num2 - num));
			Vector2 vector3 = Vector2.LerpUnclamped(_c, _d, (num4 - num2) / (num3 - num2));
			Vector2 vector4 = Vector2.LerpUnclamped(vector, vector2, num4 / num2);
			Vector2 vector5 = Vector2.LerpUnclamped(vector2, vector3, (num4 - num) / (num3 - num));
			return Vector2.LerpUnclamped(vector4, vector5, (num4 - num) / (num2 - num));
		}

		private static float Knot(Vector2 _from, Vector2 _to)
		{
			return Mathf.Sqrt(Mathf.Max(MIN_STEP, Vector2.Distance(_from, _to)));
		}

		private void Stamp(Vector2 _position)
		{
			if (_position.y < BOTTOM_Y || m_stamps.Count == 0)
			{
				return;
			}
			if (m_used == m_stamps.Count)
			{
				m_stamps.Add(Object.Instantiate(m_stamps[0], m_stamps[0].transform.parent, false));
			}
			SpriteRenderer spriteRenderer = m_stamps[m_used++];
			spriteRenderer.transform.localPosition = new Vector3(_position.x, _position.y, m_z);
			if (!spriteRenderer.enabled)
			{
				spriteRenderer.enabled = true;
			}
		}
	}
}
