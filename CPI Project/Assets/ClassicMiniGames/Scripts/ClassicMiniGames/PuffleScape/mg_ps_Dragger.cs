using UnityEngine;

namespace PuffleScape
{
	internal class mg_ps_Dragger
	{
		private const float BASE_FORCE = 10300f;

		private const float FORCE_PER_UNIT = 0.022f;

		private const float FREQUENCY = 100f;

		private const float DAMPING_RATIO = 0.7f;

		private const float HELD_FADE = 0.5f;

		private const float FREE_SPEED = 8f;

		private const float RELEASE_DAMPING = 20f;

		private const float RELEASE_TIME = 1.44f;

		private const float RELEASE_CUT = 0.7f;

		private mg_ps_Level m_level;

		private mg_ps_Puffle m_puffle;

		private TargetJoint2D m_joint;

		private mg_ps_Body m_released;

		private float m_releaseTime;

		public mg_ps_Body Body
		{
			get;
			private set;
		}

		public bool HoldsBreakable
		{
			get;
			private set;
		}

		public void SetLevel(mg_ps_Level _level, mg_ps_Puffle _puffle)
		{
			m_level = _level;
			m_puffle = _puffle;
			m_joint = null;
			m_released = null;
			Body = null;
			HoldsBreakable = false;
		}

		public bool Grab(mg_ps_Body _body, Vector2 _position)
		{
			Release();
			if (_body == null || !_body.Grabbable || !_body.IsDynamic)
			{
				return false;
			}
			if (m_released != null)
			{
				EndRelease();
			}
			Body = _body;
			IgnoreDynamicBodies(true);
			Rigidbody2D rigidbody = _body.Rigidbody;
			Vector2 extents = _body.Collider.bounds.extents;
			Vector2 vector = _position - rigidbody.worldCenterOfMass;
			vector /= (extents.x + extents.y) * 0.5f;
			rigidbody.linearDamping = mg_ps_Constants.Damping(vector.sqrMagnitude * 100f);
			rigidbody.angularDamping = mg_ps_Constants.Damping(100f - vector.magnitude * 2f);
			m_joint = rigidbody.gameObject.AddComponent<TargetJoint2D>();
			m_joint.autoConfigureTarget = false;
			m_joint.anchor = rigidbody.transform.InverseTransformPoint(_position);
			m_joint.target = _position;
			m_joint.maxForce = BASE_FORCE;
			m_joint.frequency = FREQUENCY;
			m_joint.dampingRatio = DAMPING_RATIO;
			HoldsBreakable = false;
			foreach (mg_ps_BreakableJoint breakable in m_level.Breakables)
			{
				HoldsBreakable |= breakable.IsAttachedTo(rigidbody);
			}
			_body.Touched = true;
			_body.HeldGlow = 1f;
			_body.SetFade(HELD_FADE);
			return true;
		}

		public void MoveTo(Vector2 _position)
		{
			if (Body != null)
			{
				m_joint.target = _position;
				float num = Vector2.Distance(_position, Body.Rigidbody.transform.TransformPoint(m_joint.anchor));
				m_joint.maxForce = BASE_FORCE * (1f + num * FORCE_PER_UNIT);
			}
		}

		public void Release()
		{
			if (Body == null)
			{
				return;
			}
			IgnoreDynamicBodies(false);
			m_joint.enabled = false;
			Object.Destroy(m_joint);
			m_joint = null;
			Body.SetFade(1f);
			if (Body.Rigidbody.linearVelocity.magnitude < FREE_SPEED)
			{
				m_released = Body;
				m_releaseTime = 0f;
				SetDamping(RELEASE_DAMPING, RELEASE_DAMPING);
			}
			else
			{
				m_released = Body;
				EndRelease();
			}
			Body = null;
			HoldsBreakable = false;
		}

		public void Step(float _deltaTime, bool _hints)
		{
			if (m_released == null)
			{
				return;
			}
			m_releaseTime += _deltaTime;
			float num = m_releaseTime / RELEASE_TIME;
			if (num >= 1f)
			{
				EndRelease();
				return;
			}
			m_released.HeldGlow = _hints ? (1f - num * 0.5f) : (1f - num);
			if (num > RELEASE_CUT)
			{
				num = 1f;
			}
			SetDamping(RELEASE_DAMPING * (1f - num * num), RELEASE_DAMPING - num * num * 10f);
		}

		private void EndRelease()
		{
			SetDamping(0f, 0f);
			m_released.HeldGlow = 0f;
			m_released = null;
		}

		private void SetDamping(float _linear, float _angular)
		{
			m_released.Rigidbody.linearDamping = mg_ps_Constants.Damping(_linear);
			m_released.Rigidbody.angularDamping = mg_ps_Constants.Damping(_angular);
		}

		private void IgnoreDynamicBodies(bool _ignore)
		{
			Physics2D.IgnoreCollision(Body.Collider, m_puffle.Collider, _ignore);
			foreach (mg_ps_Body body in m_level.Bodies)
			{
				if (body != Body && body.IsDynamic)
				{
					Physics2D.IgnoreCollision(Body.Collider, body.Collider, _ignore);
				}
			}
		}
	}
}
