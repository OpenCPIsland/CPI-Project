using UnityEngine;

namespace SushiDrop
{
	public class mg_sd_CoinBubble : MonoBehaviour
	{
		public Animator BubbleAnimator;

		public float RiseTime = 1.2f;

		public float RiseHeightMin = 1.2f;

		public float RiseHeightMax = 2.2f;

		public float WobbleAmount = 0.1f;

		public float LifeTime = 0.8f;

		private float m_age;

		private float m_baseX;

		private float m_baseY;

		private float m_riseHeight;

		public bool IsPopping
		{
			get;
			private set;
		}

		public void Init()
		{
			m_age = 0f;
			m_baseX = base.transform.position.x;
			m_baseY = base.transform.position.y;
			m_riseHeight = Random.Range(RiseHeightMin, RiseHeightMax);
		}

		private void Update()
		{
			float deltaTime = Time.deltaTime;
			m_age += deltaTime;
			float num = Mathf.Clamp01(m_age / Mathf.Max(0.01f, RiseTime));
			Vector3 position = base.transform.position;
			position.y = m_baseY + Mathf.Sin(num * Mathf.PI * 0.5f) * m_riseHeight;
			position.x = m_baseX + Mathf.Sin(m_age * 2.2f) * WobbleAmount;
			base.transform.position = position;
			if (!IsPopping && m_age >= LifeTime)
			{
				Pop();
			}
		}

		public void Pop()
		{
			if (!IsPopping)
			{
				IsPopping = true;
				BubbleAnimator.Play(mg_sd_Constants.ANIM_POP, 0, 0f);
			}
		}
	}
}
