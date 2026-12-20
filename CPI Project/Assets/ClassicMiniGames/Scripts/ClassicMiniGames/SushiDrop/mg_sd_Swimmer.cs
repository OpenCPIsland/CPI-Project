using UnityEngine;

namespace SushiDrop
{
	public class mg_sd_Swimmer : MonoBehaviour
	{
		public float Speed = 1.2f;

		public float MinDelay = 6f;

		public float MaxDelay = 12f;

		public float FirstDelay = 3f;

		public float LeftX = -7f;

		public float RightX = 7f;

		public bool ArtFacesLeft = true;

		public float BobAmount = 0.1f;

		public bool Wrap;

		public string StartSoundName;

		public SpriteRenderer Renderer;

		private mg_sd_GameLogic m_logic;

		private float m_direction;

		private float m_waitTime;

		private float m_phase;

		private float m_baseY;

		private bool m_moving;

		public void Init(mg_sd_GameLogic _logic)
		{
			m_logic = _logic;
			m_baseY = base.transform.localPosition.y;
			m_direction = (base.transform.localPosition.x > 0f) ? (-1f) : 1f;
			m_waitTime = FirstDelay;
			m_moving = Wrap;
			UpdateFacing();
		}

		private void UpdateFacing()
		{
			bool flag = ArtFacesLeft ? (m_direction > 0f) : (m_direction < 0f);
			Vector3 localScale = base.transform.localScale;
			localScale.x = Mathf.Abs(localScale.x) * (flag ? (-1f) : 1f);
			base.transform.localScale = localScale;
			if (Renderer != null)
			{
				Renderer.flipX = false;
			}
		}

		private void Update()
		{
			float deltaTime = Time.deltaTime;
			if (!m_moving)
			{
				m_waitTime -= deltaTime;
				if (m_waitTime <= 0f)
				{
					m_moving = true;
					m_phase = 0f;
					UpdateFacing();
					if (!string.IsNullOrEmpty(StartSoundName) && m_logic != null)
					{
						m_logic.PlaySFX(StartSoundName);
					}
				}
				return;
			}
			m_phase += deltaTime;
			Vector3 localPosition = base.transform.localPosition;
			localPosition.x += m_direction * Speed * deltaTime;
			localPosition.y = m_baseY + Mathf.Sin(m_phase * 1.5f) * BobAmount;
			if (Wrap)
			{
				if (m_direction > 0f && localPosition.x > RightX)
				{
					localPosition.x = LeftX;
				}
				else if (m_direction < 0f && localPosition.x < LeftX)
				{
					localPosition.x = RightX;
				}
			}
			else if ((m_direction < 0f && localPosition.x <= LeftX) || (m_direction > 0f && localPosition.x >= RightX))
			{
				localPosition.x = (m_direction < 0f) ? LeftX : RightX;
				m_direction = 0f - m_direction;
				m_moving = false;
				m_waitTime = Random.Range(MinDelay, MaxDelay);
			}
			base.transform.localPosition = localPosition;
		}
	}
}
