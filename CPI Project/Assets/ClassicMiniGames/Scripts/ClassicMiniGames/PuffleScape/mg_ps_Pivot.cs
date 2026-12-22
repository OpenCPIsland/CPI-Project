using UnityEngine;

namespace PuffleScape
{
	internal class mg_ps_Pivot
	{
		private const float TOLERANCE = 0.005f;

		private readonly Rigidbody2D m_body;

		private readonly Rigidbody2D m_base;

		private readonly Vector2 m_bodyAnchor;

		private readonly Vector2 m_baseAnchor;

		public mg_ps_Pivot(HingeJoint2D _hinge)
		{
			bool flag = _hinge.attachedRigidbody.bodyType == RigidbodyType2D.Dynamic;
			m_body = flag ? _hinge.attachedRigidbody : _hinge.connectedBody;
			m_base = flag ? _hinge.connectedBody : _hinge.attachedRigidbody;
			m_bodyAnchor = flag ? _hinge.anchor : _hinge.connectedAnchor;
			m_baseAnchor = flag ? _hinge.connectedAnchor : _hinge.anchor;
		}

		public void Hold()
		{
			Vector2 vector = m_base.GetRelativePoint(m_baseAnchor) - m_body.GetRelativePoint(m_bodyAnchor);
			if (vector.sqrMagnitude > TOLERANCE * TOLERANCE)
			{
				m_body.position += vector;
			}
		}
	}
}
