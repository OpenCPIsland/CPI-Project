using UnityEngine;

namespace SushiDrop
{
	public class mg_sd_RandomAnimStart : MonoBehaviour
	{
		public Animator TargetAnimator;

		private void Start()
		{
			if (TargetAnimator != null)
			{
				AnimatorStateInfo currentAnimatorStateInfo = TargetAnimator.GetCurrentAnimatorStateInfo(0);
				TargetAnimator.Play(currentAnimatorStateInfo.fullPathHash, 0, Random.value);
			}
		}
	}
}
