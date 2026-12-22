using UnityEngine;

namespace PuffleScape
{
	public class mg_ps_FlowZone : mg_ps_Zone
	{
		public Vector2 Force;

		public override void Step(mg_ps_GameLogic _game)
		{
			foreach (Collider2D item in Inside)
			{
				item.attachedRigidbody.AddForce(Force);
			}
		}
	}
}
