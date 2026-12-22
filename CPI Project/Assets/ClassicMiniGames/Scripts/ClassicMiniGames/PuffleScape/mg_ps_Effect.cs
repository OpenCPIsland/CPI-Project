using UnityEngine;

namespace PuffleScape
{
	public class mg_ps_Effect : MonoBehaviour
	{
		public float Lifetime = 1f;

		private void Update()
		{
			Lifetime -= Time.deltaTime;
			if (Lifetime <= 0f)
			{
				Destroy(base.gameObject);
			}
		}
	}
}
