using UnityEngine;

namespace PuffleScape
{
	public class mg_ps_PopIn : MonoBehaviour
	{
		private const string OFF = "Off";

		private const string POP = "Pop";

		public Animator Animator;

		public void Hide()
		{
			Animator.Play(OFF, 0, 0f);
		}

		public void Pop()
		{
			Animator.Play(POP, 0, 0f);
		}
	}
}
