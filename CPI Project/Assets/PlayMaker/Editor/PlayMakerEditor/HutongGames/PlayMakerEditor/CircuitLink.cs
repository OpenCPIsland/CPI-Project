using HutongGames.PlayMaker;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	internal class CircuitLink : BaseLink
	{
		private static CircuitLink instance;

		private float tangentLength;

		public static CircuitLink Instance => instance ?? (instance = new CircuitLink());

		public override GraphViewLinkStyle LinkStyle => GraphViewLinkStyle.CircuitLinks;

		public override void Draw(FsmState fromState, FsmState toState, int transitionIndex, Color linkColor, float linkWidth, float scale)
		{
			Init(fromState, toState, transitionIndex, scale);
			horizontalMinDistance = 30f;
			tangentLength = Mathf.Abs(fromStateY - toStateY) * 0.4f;
			tangentLength = Mathf.Clamp(tangentLength, 30f, 48f);
			DoDefaultLinker();
			DrawArrowHead(linkColor);
			linkWidth = Mathf.Min(linkWidth, linkWidth * 2f * scale);
			if (Mathf.Abs(fromPos.y - toPos.y) < 1f)
			{
				BaseLink.DrawPolylineCircuit(linkColor, linkWidth, scale, fromPos, toPos);
			}
			else if (linkWidth > 2f)
			{
				BaseLink.DrawPolyline(linkColor, linkWidth, scale, fromPos, fromTangent, toTangent, toPos);
			}
			else
			{
				BaseLink.DrawPolylineCircuit(linkColor, linkWidth, scale, fromPos, fromTangent, toTangent, toPos);
			}
		}

		protected override void LinkRightSideToRightSide()
		{
			fromPos.x = fromStateRightX;
			toPos.x = toStateRightX;
			float a = fromPos.x + tangentLength;
			float b = toPos.x + tangentLength;
			fromTangent.x = Mathf.Max(a, b);
			toTangent.x = fromTangent.x;
		}

		protected override void LinkRightSideToLeftSide()
		{
			fromPos.x = fromStateRightX;
			toPos.x = toStateLeftX;
			float num = fromPos.x + tangentLength;
			float num2 = toPos.x - tangentLength;
			fromTangent.x = num + (num2 - num) * 0.3f;
			toTangent.x = fromTangent.x;
		}

		protected override void LinkLeftSideToLeftSide()
		{
			fromPos.x = fromStateLeftX;
			toPos.x = toStateLeftX;
			float a = fromPos.x - tangentLength;
			float b = toPos.x - tangentLength;
			fromTangent.x = Mathf.Min(a, b);
			toTangent.x = fromTangent.x;
		}

		protected override void LinkLeftSideToRightSide()
		{
			fromPos.x = fromStateLeftX;
			toPos.x = toStateRightX;
			float num = fromPos.x - tangentLength;
			float num2 = toPos.x + tangentLength;
			fromTangent.x = num + (num2 - num) * 0.3f;
			toTangent.x = fromTangent.x;
		}

		public override bool HitTest(Vector2 point, float hitDistance)
		{
			return false;
		}
	}
}
