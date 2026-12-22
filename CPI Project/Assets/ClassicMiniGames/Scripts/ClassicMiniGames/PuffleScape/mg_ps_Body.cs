using UnityEngine;

namespace PuffleScape
{
	public class mg_ps_Body : MonoBehaviour
	{
		private const float HINT_GLOW = 0.5f;

		private const float LAND_DELAY = 0.15f;

		private const float LAND_SPEED = 2f;

		public Transform Art;

		public SpriteRenderer Glow;

		public GameObject Hint;

		public bool Grabbable;

		private SpriteRenderer[] m_renderers;

		private float[] m_alphas;

		private Vector3 m_artPosition;

		private Quaternion m_artRotation;

		private Vector3 m_glowPosition;

		private Quaternion m_glowRotation;

		private Vector2 m_position;

		private Vector2 m_lastPosition;

		private float m_rotation;

		private float m_lastRotation;

		private float m_fade = 1f;

		private float m_landTimer = -1f;

		public Rigidbody2D Rigidbody
		{
			get;
			private set;
		}

		public Collider2D Collider
		{
			get;
			private set;
		}

		public bool Hovered
		{
			get;
			set;
		}

		public bool Touched
		{
			get;
			set;
		}

		public float HeldGlow
		{
			get;
			set;
		}

		public bool Landed
		{
			get;
			set;
		}

		public bool IsDynamic
		{
			get
			{
				return Rigidbody.bodyType == RigidbodyType2D.Dynamic;
			}
		}

		public void Init()
		{
			Rigidbody = GetComponent<Rigidbody2D>();
			Collider = GetComponent<Collider2D>();
			m_renderers = Art.GetComponentsInChildren<SpriteRenderer>(true);
			m_alphas = new float[m_renderers.Length];
			for (int i = 0; i < m_renderers.Length; i++)
			{
				m_alphas[i] = m_renderers[i].color.a;
			}
			m_artPosition = Art.localPosition;
			m_artRotation = Art.localRotation;
			if (Glow != null)
			{
				m_glowPosition = Glow.transform.localPosition;
				m_glowRotation = Glow.transform.localRotation;
			}
			m_position = (m_lastPosition = Rigidbody.position);
			m_rotation = (m_lastRotation = Rigidbody.rotation);
		}

		public void AfterStep(float _deltaTime)
		{
			m_lastPosition = m_position;
			m_lastRotation = m_rotation;
			m_position = Rigidbody.position;
			m_rotation = Rigidbody.rotation;
			if (m_landTimer > 0f)
			{
				m_landTimer = Mathf.Max(0f, m_landTimer - _deltaTime);
			}
		}

		public void Detach()
		{
			m_landTimer = LAND_DELAY;
		}

		public void Interpolate(float _alpha)
		{
			Vector3 vector = Vector2.Lerp(m_lastPosition, m_position, _alpha);
			vector.z = base.transform.position.z;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, Mathf.Lerp(m_lastRotation, m_rotation, _alpha));
			Art.SetPositionAndRotation(vector + quaternion * m_artPosition, quaternion * m_artRotation);
			if (Glow != null)
			{
				Glow.transform.SetPositionAndRotation(vector + quaternion * m_glowPosition, quaternion * m_glowRotation);
			}
		}

		public void SetFade(float _fade)
		{
			if (m_fade == _fade)
			{
				return;
			}
			m_fade = _fade;
			for (int i = 0; i < m_renderers.Length; i++)
			{
				Color color = m_renderers[i].color;
				color.a = m_alphas[i] * _fade;
				m_renderers[i].color = color;
			}
		}

		public void UpdateGlow(float _pulse, bool _hints)
		{
			if (Glow == null)
			{
				return;
			}
			float num = Mathf.Max(HeldGlow, Hovered ? 1f : ((_hints && Touched) ? HINT_GLOW : 0f));
			Color color = Glow.color;
			color.a = Mathf.Clamp01(Mathf.Max(num, _pulse)) * m_fade;
			Glow.color = color;
		}

		private void OnCollisionEnter2D(Collision2D _collision)
		{
			if (m_landTimer == 0f && _collision.relativeVelocity.sqrMagnitude > LAND_SPEED * LAND_SPEED)
			{
				m_landTimer = -1f;
				Landed = true;
			}
		}
	}
}
