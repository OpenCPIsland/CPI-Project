using System.Collections;
using UnityEngine;

namespace SushiDrop
{
	public class mg_sd_Clam : MonoBehaviour
	{
		public int Value = 200;

		public bool IsLarge;

		public Animator ClamAnimator;

		public Transform BubblePoint;

		public int CoinSpawnFrame = 7;

		public int CoinFrameCount = 15;

		public float ChewTime = 0.9f;

		private mg_sd_GameLogic m_logic;

		private int m_pending;

		private bool m_busy;

		public bool IsBusy
		{
			get
			{
				return m_busy || m_pending > 0;
			}
		}

		public void Init(mg_sd_GameLogic _logic)
		{
			m_logic = _logic;
		}

		public void ResetClam()
		{
			StopAllCoroutines();
			m_pending = 0;
			m_busy = false;
			if (ClamAnimator != null && ClamAnimator.isActiveAndEnabled)
			{
				ClamAnimator.Play(mg_sd_Constants.ANIM_IDLE, 0, 0f);
			}
		}

		public void Feed()
		{
			m_pending++;
			if (!m_busy)
			{
				StartCoroutine(EatRoutine());
			}
		}

		private IEnumerator PlayAndWait(string _state, float _untilNormalizedTime)
		{
			ClamAnimator.Play(_state, 0, 0f);
			yield return null;
			while (true)
			{
				AnimatorStateInfo currentAnimatorStateInfo = ClamAnimator.GetCurrentAnimatorStateInfo(0);
				if (currentAnimatorStateInfo.IsName(_state) && currentAnimatorStateInfo.normalizedTime >= _untilNormalizedTime)
				{
					break;
				}
				yield return null;
			}
		}

		private IEnumerator EatRoutine()
		{
			m_busy = true;
			while (m_pending > 0)
			{
				m_pending--;
				m_logic.PlaySFX(mg_sd_Constants.SFX_CLAM_EAT);
				yield return PlayAndWait(mg_sd_Constants.ANIM_CLOSE, 1f);
				ClamAnimator.Play(mg_sd_Constants.ANIM_PROCESS, 0, 0f);
				float chewed = 0f;
				while (chewed < ChewTime)
				{
					chewed += Time.deltaTime;
					yield return null;
				}
				yield return PlayAndWait(mg_sd_Constants.ANIM_COIN, (float)CoinSpawnFrame / (float)Mathf.Max(1, CoinFrameCount));
				m_logic.OnClamPayout(this, (BubblePoint != null) ? BubblePoint.position : base.transform.position);
				yield return PlayAndWait(mg_sd_Constants.ANIM_COIN, 1f);
				ClamAnimator.Play(mg_sd_Constants.ANIM_IDLE, 0, 0f);
				m_logic.OnClamFinished(this);
			}
			m_busy = false;
		}
	}
}
