using UnityEngine;

namespace SushiDrop
{
	public class mg_sd_Fluffy : MonoBehaviour
	{
		public int Value = 100;

		public float Speed = 1.5f;

		public float MinX = -3.92f;

		public float MaxX = 3.92f;

		public float StartInset = 0.4f;

		public Rigidbody2D Body;

		public Collider2D[] Colliders;

		public SpriteRenderer Renderer;

		public Animator FluffyAnimator;

		private mg_sd_GameLogic m_logic;

		private Vector3 m_startPosition;

		private float m_startDirection;

		private float m_direction;

		private bool m_playingHit;

		public bool WasHit
		{
			get;
			private set;
		}

		public void Init(mg_sd_GameLogic _logic, int _index)
		{
			m_logic = _logic;
			if (FluffyAnimator == null)
			{
				FluffyAnimator = GetComponent<Animator>();
			}
			m_startPosition = base.transform.localPosition;
			if (_index % 2 == 0)
			{
				m_startPosition.x = MinX + StartInset;
				m_startDirection = 1f;
			}
			else
			{
				m_startPosition.x = MaxX - StartInset;
				m_startDirection = -1f;
			}
		}

		public void ResetFluffy()
		{
			m_direction = m_startDirection;
			base.transform.localPosition = m_startPosition;
			UpdateFacing();
			Body.position = base.transform.position;
			ClearHit();
			PlayAnim(mg_sd_Constants.ANIM_IDLE);
			if (Renderer != null)
			{
				Renderer.enabled = true;
			}
		}

		public void ClearHit()
		{
			WasHit = false;
			SetCollidersEnabled(true);
		}

		private void PlayAnim(string _state)
		{
			m_playingHit = _state == mg_sd_Constants.ANIM_HIT;
			if (FluffyAnimator != null && FluffyAnimator.isActiveAndEnabled)
			{
				FluffyAnimator.Play(_state, 0, 0f);
			}
		}

		private void UpdateFacing()
		{
			Vector3 localScale = base.transform.localScale;
			localScale.x = Mathf.Abs(localScale.x) * ((m_direction < 0f) ? (-1f) : 1f);
			base.transform.localScale = localScale;
		}

		private void Update()
		{
			if (m_playingHit && FluffyAnimator != null)
			{
				AnimatorStateInfo currentAnimatorStateInfo = FluffyAnimator.GetCurrentAnimatorStateInfo(0);
				if (currentAnimatorStateInfo.IsName(mg_sd_Constants.ANIM_HIT) && currentAnimatorStateInfo.normalizedTime >= 1f)
				{
					PlayAnim(mg_sd_Constants.ANIM_IDLE);
				}
			}
		}

		private void SetCollidersEnabled(bool _enabled)
		{
			if (Colliders == null)
			{
				return;
			}
			foreach (Collider2D collider2D in Colliders)
			{
				if (collider2D != null)
				{
					collider2D.enabled = _enabled;
				}
			}
		}

		private void FixedUpdate()
		{
			Transform parent = base.transform.parent;
			Vector3 vector = (parent != null) ? parent.InverseTransformPoint(Body.position) : ((Vector3)Body.position);
			vector.x += m_direction * Speed * Time.fixedDeltaTime;
			vector.y = m_startPosition.y;
			vector.z = m_startPosition.z;
			if (vector.x > MaxX && m_direction > 0f)
			{
				m_direction = -1f;
				UpdateFacing();
			}
			else if (vector.x < MinX && m_direction < 0f)
			{
				m_direction = 1f;
				UpdateFacing();
			}
			Body.MovePosition((parent != null) ? parent.TransformPoint(vector) : vector);
		}

		public void Hit()
		{
			if (!WasHit)
			{
				WasHit = true;
				SetCollidersEnabled(false);
				PlayAnim(mg_sd_Constants.ANIM_HIT);
				m_logic.OnFluffyHit(this);
			}
		}
	}
}
