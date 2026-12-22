using System.Collections.Generic;
using UnityEngine;

namespace PuffleScape
{
	public class mg_ps_Level : MonoBehaviour
	{
		private const float REVEAL_TIME = 2f;

		private const float REVEAL_SLOPE = 0.5f;

		private const float PULSE_INTERVAL = 10f;

		private const float PULSE_ON = 0.48f;

		private const float PULSE_OFF = 0.96f;

		private const float PULSE_GLOW = 1.2f;

		private static readonly int m_wipeId = Shader.PropertyToID("_mg_ps_HintWipe");

		public float PuffleSize = 0.8f;

		public float PuffleDensity = 3f;

		public Vector2 StartImpulse;

		public bool HintsAvailable = true;

		public Transform Spawn;

		public GameObject Hints;

		public Animator Gate;

		public Collider2D GateCollider;

		private readonly List<GameObject> m_hintObjects = new List<GameObject>();

		private readonly List<mg_ps_Pivot> m_pivots = new List<mg_ps_Pivot>();

		private Animator[] m_animators;

		private float m_reveal = 1f;

		private float m_pulse;

		public mg_ps_Body[] Bodies
		{
			get;
			private set;
		}

		public mg_ps_BreakableJoint[] Breakables
		{
			get;
			private set;
		}

		public mg_ps_Pickup[] Pickups
		{
			get;
			private set;
		}

		public mg_ps_Zone[] Zones
		{
			get;
			private set;
		}

		public bool HasKey
		{
			get;
			private set;
		}

		public bool HintsVisible
		{
			get;
			private set;
		}

		public void Init(Material _hintMaterial)
		{
			Bodies = GetComponentsInChildren<mg_ps_Body>(true);
			Breakables = GetComponentsInChildren<mg_ps_BreakableJoint>(true);
			Pickups = GetComponentsInChildren<mg_ps_Pickup>(true);
			Zones = GetComponentsInChildren<mg_ps_Zone>(true);
			m_animators = GetComponentsInChildren<Animator>(true);
			foreach (mg_ps_Pickup pickup in Pickups)
			{
				HasKey |= pickup.Type == mg_ps_EPickup.Key;
			}
			AddHint(Hints, _hintMaterial);
			foreach (mg_ps_Body body in Bodies)
			{
				body.Init();
				AddHint(body.Hint, _hintMaterial);
			}
			foreach (Joint2D joint in GetComponentsInChildren<Joint2D>(true))
			{
				SetDiscrete(joint.attachedRigidbody);
				SetDiscrete(joint.connectedBody);
			}
			foreach (HingeJoint2D hinge in GetComponentsInChildren<HingeJoint2D>(true))
			{
				if (hinge.connectedBody != null && !System.Array.Exists(Breakables, (mg_ps_BreakableJoint _breakable) => _breakable.Joint == hinge))
				{
					m_pivots.Add(new mg_ps_Pivot(hinge));
				}
			}
			m_pulse = 0f - PULSE_INTERVAL;
		}

		public void HoldPivots()
		{
			foreach (mg_ps_Pivot pivot in m_pivots)
			{
				pivot.Hold();
			}
		}

		private static void SetDiscrete(Rigidbody2D _body)
		{
			if (_body != null && _body.bodyType == RigidbodyType2D.Dynamic)
			{
				_body.collisionDetectionMode = CollisionDetectionMode2D.Discrete;
			}
		}

		private void AddHint(GameObject _hint, Material _material)
		{
			if (_hint == null)
			{
				return;
			}
			m_hintObjects.Add(_hint);
			_hint.SetActive(false);
			foreach (SpriteRenderer spriteRenderer in _hint.GetComponentsInChildren<SpriteRenderer>(true))
			{
				spriteRenderer.sharedMaterial = _material;
			}
		}

		public void SetPaused(bool _paused)
		{
			foreach (Animator animator in m_animators)
			{
				if (animator != null)
				{
					animator.speed = _paused ? 0f : 1f;
				}
			}
		}

		public void OpenGate()
		{
			if (Gate != null)
			{
				Gate.Play("Open");
			}
			if (GateCollider != null)
			{
				GateCollider.enabled = false;
			}
		}

		public void SetHintsVisible(bool _visible)
		{
			HintsVisible = _visible;
			foreach (GameObject hintObject in m_hintObjects)
			{
				hintObject.SetActive(_visible);
			}
			if (_visible)
			{
				m_reveal = 0f;
				m_pulse = 0f;
				UpdateReveal(0f);
			}
		}

		public void Animate(float _deltaTime)
		{
			UpdateReveal(_deltaTime);
			m_pulse += _deltaTime;
			if (m_pulse >= PULSE_INTERVAL)
			{
				m_pulse -= PULSE_INTERVAL;
			}
			float num = 0f;
			if (m_pulse >= 0f)
			{
				num = ((m_pulse < PULSE_ON) ? (m_pulse / PULSE_ON) : Mathf.Clamp01(1f - (m_pulse - PULSE_ON) / PULSE_OFF)) * PULSE_GLOW;
			}
			foreach (mg_ps_Body body in Bodies)
			{
				body.UpdateGlow(num, HintsVisible);
			}
		}

		private void UpdateReveal(float _deltaTime)
		{
			m_reveal = Mathf.Min(1f, m_reveal + _deltaTime / REVEAL_TIME);
			float num = mg_ps_Constants.WORLD_W * 0.5f + mg_ps_Constants.WORLD_H * REVEAL_SLOPE * 0.5f;
			Shader.SetGlobalVector(m_wipeId, new Vector4(Mathf.Lerp(0f - num, num, m_reveal) + ((m_reveal >= 1f) ? 1000f : 0f), REVEAL_SLOPE, 0f, 0f));
		}
	}
}
