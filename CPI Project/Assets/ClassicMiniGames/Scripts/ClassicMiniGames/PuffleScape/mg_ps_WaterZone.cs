using System.Collections.Generic;
using UnityEngine;

namespace PuffleScape
{
	public class mg_ps_WaterZone : mg_ps_Zone
	{
		private const int CIRCLE_POINTS = 24;

		public float Density = 7f;

		public float LinearDrag = 5f;

		public float AngularDrag = 3f;

		private readonly List<Vector2> m_points = new List<Vector2>();

		private readonly List<Vector2> m_submerged = new List<Vector2>();

		private Collider2D m_collider;

		private void Awake()
		{
			m_collider = GetComponent<Collider2D>();
		}

		public override void Step(mg_ps_GameLogic _game)
		{
			float y = m_collider.bounds.max.y;
			foreach (Collider2D item in Inside)
			{
				Rigidbody2D attachedRigidbody = item.attachedRigidbody;
				if (attachedRigidbody.bodyType == RigidbodyType2D.Dynamic)
				{
					Vector2 centre;
					float num = SubmergedArea(item, y, out centre);
					if (num > 0f)
					{
						attachedRigidbody.AddForceAtPosition(new Vector2(0f, mg_ps_Constants.GRAVITY * Density * num), centre);
						attachedRigidbody.AddForceAtPosition(attachedRigidbody.GetPointVelocity(centre) * (0f - LinearDrag) * num, centre);
						float num2 = attachedRigidbody.angularVelocity * Mathf.Deg2Rad;
						attachedRigidbody.AddTorque((0f - attachedRigidbody.inertia) / attachedRigidbody.mass * num * num2 * AngularDrag);
					}
				}
			}
		}

		private float SubmergedArea(Collider2D _collider, float _surface, out Vector2 _centre)
		{
			CollectPoints(_collider);
			m_submerged.Clear();
			for (int i = 0; i < m_points.Count; i++)
			{
				Vector2 vector = m_points[i];
				Vector2 vector2 = m_points[(i + 1) % m_points.Count];
				if (vector.y <= _surface)
				{
					m_submerged.Add(vector);
				}
				if (vector.y <= _surface != vector2.y <= _surface)
				{
					m_submerged.Add(Vector2.Lerp(vector, vector2, (_surface - vector.y) / (vector2.y - vector.y)));
				}
			}
			float num = 0f;
			Vector2 vector3 = Vector2.zero;
			for (int j = 0; j < m_submerged.Count; j++)
			{
				Vector2 vector4 = m_submerged[j];
				Vector2 vector5 = m_submerged[(j + 1) % m_submerged.Count];
				float num2 = vector4.x * vector5.y - vector5.x * vector4.y;
				num += num2;
				vector3 += (vector4 + vector5) * num2;
			}
			if (Mathf.Abs(num) < 0.000001f)
			{
				_centre = Vector2.zero;
				return 0f;
			}
			_centre = vector3 / (3f * num);
			return Mathf.Abs(num) * 0.5f;
		}

		private void CollectPoints(Collider2D _collider)
		{
			m_points.Clear();
			Transform transform = _collider.transform;
			CircleCollider2D circleCollider = _collider as CircleCollider2D;
			BoxCollider2D boxCollider = _collider as BoxCollider2D;
			PolygonCollider2D polygonCollider = _collider as PolygonCollider2D;
			if (circleCollider != null)
			{
				for (int i = 0; i < CIRCLE_POINTS; i++)
				{
					float num = Mathf.PI * 2f * i / CIRCLE_POINTS;
					m_points.Add(transform.TransformPoint(circleCollider.offset + new Vector2(Mathf.Cos(num), Mathf.Sin(num)) * circleCollider.radius));
				}
			}
			else if (boxCollider != null)
			{
				Vector2 vector = boxCollider.size * 0.5f;
				m_points.Add(transform.TransformPoint(boxCollider.offset + new Vector2(0f - vector.x, 0f - vector.y)));
				m_points.Add(transform.TransformPoint(boxCollider.offset + new Vector2(vector.x, 0f - vector.y)));
				m_points.Add(transform.TransformPoint(boxCollider.offset + new Vector2(vector.x, vector.y)));
				m_points.Add(transform.TransformPoint(boxCollider.offset + new Vector2(0f - vector.x, vector.y)));
			}
			else if (polygonCollider != null)
			{
				foreach (Vector2 point in polygonCollider.points)
				{
					m_points.Add(transform.TransformPoint(polygonCollider.offset + point));
				}
			}
		}
	}
}
