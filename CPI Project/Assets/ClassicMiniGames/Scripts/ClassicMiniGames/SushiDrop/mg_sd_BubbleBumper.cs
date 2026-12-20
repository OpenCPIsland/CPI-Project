using UnityEngine;

namespace SushiDrop
{
	public class mg_sd_BubbleBumper : MonoBehaviour
	{
		public Animator BubbleAnimator;

		public Collider2D BubbleCollider;

		public float LifeTime = 3f;

		public float RiseSpeed = 0.15f;

		public float EffectLifeTime = 0.37f;

		public float EffectIdleSpeed = 2.5f;

		public float EffectPopSpeed = 1.25f;

		private mg_sd_GameLogic m_logic;

		private float m_age;

		private bool m_effectOnly;

		public bool IsPopping
		{
			get;
			private set;
		}

		public void Init(mg_sd_GameLogic _logic)
		{
			m_logic = _logic;
		}

		public void InitEffect()
		{
			m_effectOnly = true;
			RiseSpeed = 0f;
			LifeTime = EffectLifeTime;
			if (BubbleCollider != null)
			{
				BubbleCollider.enabled = false;
			}
			if (BubbleAnimator != null)
			{
				BubbleAnimator.speed = EffectIdleSpeed;
			}
		}

		private void Update()
		{
			if (!IsPopping)
			{
				float deltaTime = Time.deltaTime;
				m_age += deltaTime;
				base.transform.position += new Vector3(0f, RiseSpeed * deltaTime, 0f);
				if (m_age >= LifeTime)
				{
					Pop();
				}
			}
		}

		public void OnSushiHit(mg_sd_Sushi _sushi)
		{
			if (!IsPopping)
			{
				_sushi.Absorb();
				m_logic.PlaySFX(mg_sd_Constants.SFX_SUSHI_IMPACT_BUBBLE);
				Pop();
			}
		}

		public void Pop()
		{
			if (!IsPopping)
			{
				IsPopping = true;
				if (BubbleCollider != null)
				{
					BubbleCollider.enabled = false;
				}
				if (m_logic != null)
				{
					m_logic.OnBumperRemoved(this);
				}
				if (m_effectOnly)
				{
					BubbleAnimator.speed = EffectPopSpeed;
				}
				BubbleAnimator.Play(mg_sd_Constants.ANIM_POP, 0, 0f);
			}
		}
	}
}
