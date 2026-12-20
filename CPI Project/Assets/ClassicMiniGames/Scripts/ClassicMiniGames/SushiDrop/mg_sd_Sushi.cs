using UnityEngine;

namespace SushiDrop
{
	public class mg_sd_Sushi : MonoBehaviour
	{
		public enum EState
		{
			HELD,
			FALLING,
			EATEN
		}

		public Rigidbody2D Body;

		public SpriteRenderer[] Renderers;

		public float AirGravityScale = 1f;

		public float WaterGravityScale = 0.3f;

		public float WaterLinearDamping = 1.2f;

		public float MaxSpeed = 4f;

		public float ImpactSoundSpeed = 0.6f;

		public float EdgeRadius = 0.31f;

		public float EdgeBounce = 0.35f;

		private mg_sd_GameLogic m_logic;

		private Vector3 m_startPosition;

		private float m_lastImpactTime = -1f;

		private float m_stillTime;

		public EState State
		{
			get;
			private set;
		}

		public bool InWater
		{
			get;
			private set;
		}

		public void Init(mg_sd_GameLogic _logic)
		{
			m_logic = _logic;
			m_startPosition = base.transform.localPosition;
		}

		public void ResetToStart()
		{
			State = EState.HELD;
			InWater = false;
			m_stillTime = 0f;
			Body.bodyType = RigidbodyType2D.Kinematic;
			Body.simulated = true;
			Body.linearVelocity = Vector2.zero;
			Body.angularVelocity = 0f;
			Body.gravityScale = 0f;
			Body.linearDamping = 0f;
			base.transform.localPosition = m_startPosition;
			base.transform.localRotation = Quaternion.identity;
			SetVisible(true);
		}

		public void SetHeldX(float _worldX, float _bobY = 0f)
		{
			if (State == EState.HELD)
			{
				Transform parent = base.transform.parent;
				Vector3 position = (parent != null) ? parent.TransformPoint(m_startPosition) : m_startPosition;
				position.x = _worldX;
				position.y += _bobY;
				base.transform.position = position;
				Body.position = position;
			}
		}

		public void Drop()
		{
			if (State == EState.HELD)
			{
				State = EState.FALLING;
				Body.bodyType = RigidbodyType2D.Dynamic;
				Body.gravityScale = AirGravityScale;
				Body.linearDamping = 0f;
				Body.linearVelocity = Vector2.zero;
				if (base.transform.position.y <= m_logic.WaterLineY)
				{
					EnterWater();
				}
			}
		}

		private void EnterWater()
		{
			InWater = true;
			Body.gravityScale = WaterGravityScale;
			Body.linearDamping = WaterLinearDamping;
			m_logic.OnSushiEnteredWater(this);
		}

		public void Absorb()
		{
			if (State == EState.FALLING)
			{
				Body.linearVelocity *= 0.15f;
				Body.angularVelocity *= 0.2f;
			}
		}

		public void Push(Vector2 _velocity)
		{
			if (State == EState.FALLING)
			{
				Body.linearVelocity += _velocity;
			}
		}

		public void SetVisible(bool _visible)
		{
			if (Renderers == null)
			{
				return;
			}
			foreach (SpriteRenderer spriteRenderer in Renderers)
			{
				if (spriteRenderer != null)
				{
					spriteRenderer.enabled = _visible;
				}
			}
		}

		private void FixedUpdate()
		{
			if (State != EState.FALLING)
			{
				return;
			}
			KeepInsideBoard();
			Vector2 linearVelocity = Body.linearVelocity;
			if (linearVelocity.magnitude > MaxSpeed)
			{
				Body.linearVelocity = linearVelocity.normalized * MaxSpeed;
			}
			if (InWater && linearVelocity.magnitude < 0.05f)
			{
				m_stillTime += Time.fixedDeltaTime;
				if (m_stillTime > 1.5f)
				{
					m_stillTime = 0f;
					float x = (Random.value < 0.5f) ? (-1f) : 1f;
					Body.AddForce(new Vector2(x, 0.5f) * Body.mass, ForceMode2D.Impulse);
				}
			}
			else
			{
				m_stillTime = 0f;
			}
		}

		private void KeepInsideBoard()
		{
			float num = m_logic.transform.position.x;
			float num2 = m_logic.BoardWidth * 0.5f - EdgeRadius;
			Vector2 position = Body.position;
			Vector2 linearVelocity = Body.linearVelocity;
			if (position.x < num - num2)
			{
				position.x = num - num2;
				linearVelocity.x = Mathf.Abs(linearVelocity.x) * EdgeBounce;
			}
			else if (position.x > num + num2)
			{
				position.x = num + num2;
				linearVelocity.x = (0f - Mathf.Abs(linearVelocity.x)) * EdgeBounce;
			}
			else
			{
				return;
			}
			Body.position = position;
			Body.linearVelocity = linearVelocity;
		}

		private void OnTriggerEnter2D(Collider2D _other)
		{
			if (State != EState.FALLING)
			{
				return;
			}
			if (!InWater && _other.GetComponent<mg_sd_BeachSensor>() != null)
			{
				EnterWater();
				return;
			}
			mg_sd_Clam componentInParent = _other.GetComponentInParent<mg_sd_Clam>();
			if (componentInParent != null)
			{
				State = EState.EATEN;
				Body.linearVelocity = Vector2.zero;
				Body.angularVelocity = 0f;
				Body.bodyType = RigidbodyType2D.Kinematic;
				Body.simulated = false;
				SetVisible(false);
				m_logic.OnSushiReachedClam(this, componentInParent);
			}
		}

		private void OnCollisionEnter2D(Collision2D _collision)
		{
			if (State != EState.FALLING)
			{
				return;
			}
			mg_sd_Fluffy componentInParent = _collision.collider.GetComponentInParent<mg_sd_Fluffy>();
			if (componentInParent != null)
			{
				componentInParent.Hit();
				return;
			}
			mg_sd_BubbleBumper componentInParent2 = _collision.collider.GetComponentInParent<mg_sd_BubbleBumper>();
			if (componentInParent2 != null)
			{
				componentInParent2.OnSushiHit(this);
			}
			else if (_collision.relativeVelocity.magnitude > ImpactSoundSpeed && Time.time - m_lastImpactTime > 0.15f)
			{
				m_lastImpactTime = Time.time;
				m_logic.PlaySFX(mg_sd_Constants.SFX_SUSHI_IMPACT);
			}
		}
	}
}
