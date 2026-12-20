using UnityEngine;

namespace SushiDrop
{
	public class mg_sd_AnimationEndDestroy : MonoBehaviour
	{
		public void OnAnimationFinished()
		{
			Object.Destroy(base.gameObject);
		}
	}
}
