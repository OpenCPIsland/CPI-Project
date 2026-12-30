using UnityEngine;

namespace ClubPenguin.Puffles
{
	[RequireComponent(typeof(Animator))]
	public class PuffleTailSync : MonoBehaviour
	{
		private const int TAIL_LAYER = 1;

		private static readonly int tailTimeParam = Animator.StringToHash("TailTime");

		private static readonly int idleState = Animator.StringToHash("Idle");

		private static readonly int blinkState = Animator.StringToHash("Blink");

		[SerializeField]
		private Animator animator;

		[SerializeField]
		private float catchUpTime = 0.4f;

		private float phase;

		private float tailLength;

		private void Awake()
		{
			if (animator == null)
			{
				animator = GetComponent<Animator>();
			}
		}

		private void Update()
		{
			if (animator == null || !animator.isActiveAndEnabled || animator.runtimeAnimatorController == null || animator.layerCount <= TAIL_LAYER)
			{
				return;
			}
			if (tailLength <= 0f)
			{
				AnimatorClipInfo[] clips = animator.GetCurrentAnimatorClipInfo(TAIL_LAYER);
				if (clips.Length == 0 || clips[0].clip == null)
				{
					return;
				}
				tailLength = clips[0].clip.length;
				if (tailLength <= 0f)
				{
					return;
				}
			}
			float step = Time.deltaTime / tailLength;
			phase = Mathf.Repeat(phase + step, 1f);
			AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
			if (!animator.IsInTransition(0) && (info.shortNameHash == idleState || info.shortNameHash == blinkState) && Mathf.Abs(info.length - tailLength) < 0.01f)
			{
				float target = Mathf.Repeat(info.normalizedTime + step, 1f);
				float difference = Mathf.Repeat(target - phase + 0.5f, 1f) - 0.5f;
				if (Mathf.Abs(difference) < 0.002f || catchUpTime <= 0f)
				{
					phase = target;
				}
				else
				{
					phase = Mathf.Repeat(phase + difference * Mathf.Clamp01(Time.deltaTime / catchUpTime), 1f);
				}
			}
			animator.SetFloat(tailTimeParam, phase);
		}
	}
}
