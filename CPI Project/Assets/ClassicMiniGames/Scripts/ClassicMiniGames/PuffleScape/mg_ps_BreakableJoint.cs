using UnityEngine;

namespace PuffleScape
{
	public class mg_ps_BreakableJoint : MonoBehaviour
	{
		public Joint2D Joint;

		public float BreakForce = 10600f;

		public bool IsAttachedTo(Rigidbody2D _body)
		{
			return Joint != null && (Joint.attachedRigidbody == _body || Joint.connectedBody == _body);
		}

		public bool ShouldBreak()
		{
			return Joint != null && Joint.GetReactionForce(mg_ps_Constants.STEP).magnitude > BreakForce;
		}

		public Vector2 Break()
		{
			AnchoredJoint2D anchoredJoint = Joint as AnchoredJoint2D;
			Vector2 result = (anchoredJoint != null) ? (Vector2)Joint.transform.TransformPoint(anchoredJoint.anchor) : Joint.attachedRigidbody.position;
			Joint.enabled = false;
			Object.Destroy(Joint);
			Joint = null;
			return result;
		}
	}
}
