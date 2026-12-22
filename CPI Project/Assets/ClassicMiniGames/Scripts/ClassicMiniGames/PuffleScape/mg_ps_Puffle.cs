using UnityEngine;

namespace PuffleScape
{
	public class mg_ps_Puffle : MonoBehaviour
	{
		private const float TORQUE = 160f;

		private const float MAX_SPIN = 16f;

		private const float TILT_PER_SPIN = 2f;

		private const float TILT_STEP = 2f;

		private const float AIR_DELAY = 0.05f;

		private const string IDLE = "Idle";

		private const string AIR_IN = "AirIn";

		private const string AIR = "Air";

		private const string AIR_OUT = "AirOut";

		private const string EAT = "Eat";

		public Transform Art;

		public Transform Body;

		public Transform Ball;

		private readonly ContactPoint2D[] m_contacts = new ContactPoint2D[1];

		private Animator m_animator;

		private Vector2 m_position;

		private Vector2 m_lastPosition;

		private float m_rotation;

		private float m_lastRotation;

		private float m_tilt;

		private float m_airTime;

		private bool m_inAir;

		public Rigidbody2D Rigidbody
		{
			get;
			private set;
		}

		public CircleCollider2D Collider
		{
			get;
			private set;
		}

		private void Awake()
		{
			Rigidbody = GetComponent<Rigidbody2D>();
			Collider = GetComponent<CircleCollider2D>();
		}

		public void SetColor(GameObject _prefab)
		{
			for (int i = Body.childCount - 1; i >= 0; i--)
			{
				Destroy(Body.GetChild(i).gameObject);
			}
			GameObject gameObject = Instantiate(_prefab, Body, false);
			m_animator = gameObject.GetComponentInChildren<Animator>();
		}

		public void Place(mg_ps_Level _level)
		{
			base.gameObject.SetActive(true);
			Collider.radius = _level.PuffleSize;
			Collider.density = _level.PuffleDensity;
			Art.localScale = new Vector3(_level.PuffleSize, _level.PuffleSize, 1f);
			base.transform.SetPositionAndRotation(_level.Spawn.position, Quaternion.identity);
			Rigidbody.position = _level.Spawn.position;
			Rigidbody.rotation = 0f;
			Rigidbody.linearVelocity = Vector2.zero;
			Rigidbody.angularVelocity = 0f;
			m_position = (m_lastPosition = Rigidbody.position);
			m_rotation = (m_lastRotation = 0f);
			m_tilt = 0f;
			m_airTime = 0f;
			m_inAir = false;
			SetFacing(1f);
			if (m_animator != null)
			{
				m_animator.speed = 1f;
				m_animator.Play(IDLE, 0, 0f);
			}
			Interpolate(1f);
			if (_level.StartImpulse != Vector2.zero)
			{
				Rigidbody.AddForce(_level.StartImpulse, ForceMode2D.Impulse);
			}
		}

		public void SetPaused(bool _paused)
		{
			if (m_animator != null)
			{
				m_animator.speed = _paused ? 0f : 1f;
			}
		}

		public void Eat()
		{
			m_animator.Play(EAT, 0, 0f);
		}

		public void Step(int _direction, float _deltaTime)
		{
			m_lastPosition = m_position;
			m_lastRotation = m_rotation;
			m_position = Rigidbody.position;
			m_rotation = Rigidbody.rotation;
			UpdateAnimation(_deltaTime);
			float num = (0f - Rigidbody.angularVelocity) * Mathf.Deg2Rad;
			if (_direction != 0)
			{
				if (num * _direction < MAX_SPIN)
				{
					Rigidbody.AddTorque((0f - TORQUE) * _direction);
					SetFacing(_direction);
				}
				m_tilt = num * TILT_PER_SPIN;
			}
			else
			{
				m_tilt = Mathf.MoveTowards(m_tilt, 0f, TILT_STEP);
				float num2 = Mathf.Max(0.5f, Mathf.Min(1f, Mathf.Min(Mathf.Abs(num), Rigidbody.linearVelocity.magnitude)));
				Rigidbody.angularVelocity *= num2;
			}
		}

		public void Interpolate(float _alpha)
		{
			Vector3 position = Vector2.Lerp(m_lastPosition, m_position, _alpha);
			position.z = base.transform.position.z;
			Art.SetPositionAndRotation(position, Quaternion.identity);
			Body.localRotation = Quaternion.Euler(0f, 0f, 0f - m_tilt);
			Ball.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(m_lastRotation, m_rotation, _alpha));
		}

		private void SetFacing(float _direction)
		{
			Vector3 localScale = Body.localScale;
			localScale.x = Mathf.Abs(localScale.x) * _direction;
			Body.localScale = localScale;
			localScale = Ball.localScale;
			localScale.x = Mathf.Abs(localScale.x) * _direction;
			Ball.localScale = localScale;
		}

		private void UpdateAnimation(float _deltaTime)
		{
			if (Rigidbody.GetContacts(m_contacts) > 0)
			{
				m_airTime = 0f;
				if (m_inAir)
				{
					m_inAir = false;
					if (!m_animator.GetCurrentAnimatorStateInfo(0).IsName(EAT))
					{
						m_animator.Play(AIR_OUT, 0, 0f);
					}
				}
				return;
			}
			m_airTime += _deltaTime;
			if (!m_inAir && m_airTime > AIR_DELAY)
			{
				m_inAir = true;
				if (!m_animator.GetCurrentAnimatorStateInfo(0).IsName(EAT))
				{
					m_animator.Play(AIR_IN, 0, 0f);
				}
			}
			else if (m_inAir && m_animator.GetCurrentAnimatorStateInfo(0).IsName(IDLE))
			{
				m_animator.Play(AIR, 0, 0f);
			}
		}
	}
}
