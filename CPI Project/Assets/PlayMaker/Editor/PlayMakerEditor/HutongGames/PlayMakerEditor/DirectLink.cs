using HutongGames.PlayMaker;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	internal class DirectLink : BaseLink
	{
		private static DirectLink instance;

		private float tangentLength;

		public static DirectLink Instance => instance ?? (instance = new DirectLink());

		public override GraphViewLinkStyle LinkStyle => GraphViewLinkStyle.DirectLinks;

		protected override void LinkRightSideToRightSide()
		{
			fromPos.x = fromStateRightX;
			toPos.x = toStateRightX;
			fromTangent.x = fromPos.x + tangentLength;
			toTangent.x = toPos.x + tangentLength + arrowWidthUnscaled;
		}

		protected override void LinkRightSideToLeftSide()
		{
			fromPos.x = fromStateRightX;
			toPos.x = toStateLeftX;
			fromTangent.x = fromPos.x + tangentLength;
			toTangent.x = toPos.x - tangentLength - arrowWidthUnscaled;
		}

		protected override void LinkLeftSideToLeftSide()
		{
			fromPos.x = fromStateLeftX;
			toPos.x = toStateLeftX;
			fromTangent.x = fromPos.x - tangentLength;
			toTangent.x = toPos.x - tangentLength - arrowWidthUnscaled;
		}

		protected override void LinkLeftSideToRightSide()
		{
			fromPos.x = fromStateLeftX;
			toPos.x = toStateRightX;
			fromTangent.x = fromPos.x - tangentLength;
			toTangent.x = toPos.x + tangentLength + arrowWidthUnscaled;
		}

		public override void Draw(FsmState fromState, FsmState toState, int transitionIndex, Color linkColor, float linkWidth, float scale)
		{
			Init(fromState, toState, transitionIndex, scale);
			tangentLength = 10f;
			horizontalMinDistance = tangentLength;
			DoDefaultLinker();
			fromTangent.y = fromPos.y;
			toTangent.y = toPos.y;
			DrawArrowHead(linkColor);
			linkWidth = Mathf.Min(linkWidth, linkWidth * 2f * scale);
			BaseLink.DrawPolylineCircuit(linkColor, linkWidth, scale, fromPos, fromTangent, toTangent, toPos);
		}

		public override bool HitTest(Vector2 point, float hitDistance)
		{
			return false;
		}
	}
}
