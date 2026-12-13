using System;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	internal class BezierLink : BaseLink
	{
		private static BezierLink instance;

		private float fromTangentDir;

		private float toTangentDir;

		public static BezierLink Instance => instance ?? (instance = new BezierLink());

		public override GraphViewLinkStyle LinkStyle => GraphViewLinkStyle.BezierLinks;

		public override void Draw(FsmState fromState, FsmState toState, int transitionIndex, Color linkColor, float linkWidth, float scale)
		{
			Init(fromState, toState, transitionIndex, scale);
			DoDefaultLinker();
			DrawArrowHead(linkColor);
			float num;
			float num2;
			if (fromState == toState)
			{
				num = (num2 = 50f * scale);
			}
			else
			{
				num = (num2 = Mathf.Min((fromPos - toPos).magnitude * 0.5f, 40f * scale));
				if (fromTangentDir > 0f && toTangentDir > 0f)
				{
					if (fromStateRightX > toStateRightX)
					{
						num2 = Mathf.Max(num2, fromStateRightX - toStateRightX);
					}
					else
					{
						num = Mathf.Max(num, toStateRightX - fromStateRightX);
					}
				}
				else if (fromTangentDir < 0f && toTangentDir < 0f)
				{
					if (fromStateLeftX < toStateLeftX)
					{
						num2 = Mathf.Max(num2, toStateLeftX - fromStateLeftX);
					}
					else
					{
						num = Mathf.Max(num, fromStateLeftX - toStateLeftX);
					}
				}
			}
			fromTangent = fromPos;
			fromTangent.x += fromTangentDir * num;
			toTangent = toPos;
			toTangent.x += toTangentDir * num2;
			if (Mathf.Abs(fromPos.y - toPos.y) < 1f)
			{
				BaseLink.DrawPolylineCircuit(linkColor, linkWidth, scale, fromPos, toPos);
			}
			else
			{
				Handles.DrawBezier(fromPos, toPos, fromTangent, toTangent, linkColor, (scale < 1f) ? null : FsmEditorStyles.LineTexture, Mathf.Min(linkWidth * 2f, linkWidth * 4f * scale));
			}
		}

		protected override void LinkRightSideToRightSide()
		{
			fromPos.x = fromStateRightX;
			toPos.x = toStateRightX;
			fromTangentDir = 1f;
			toTangentDir = 1f;
		}

		protected override void LinkRightSideToLeftSide()
		{
			fromPos.x = fromStateRightX;
			toPos.x = toStateLeftX;
			fromTangentDir = 1f;
			toTangentDir = -1f;
		}

		protected override void LinkLeftSideToLeftSide()
		{
			fromPos.x = fromStateLeftX;
			toPos.x = toStateLeftX;
			fromTangentDir = -1f;
			toTangentDir = -1f;
		}

		protected override void LinkLeftSideToRightSide()
		{
			fromPos.x = fromStateLeftX;
			toPos.x = toStateRightX;
			fromTangentDir = -1f;
			toTangentDir = 1f;
		}

		public override bool HitTest(Vector2 point, float hitDistance)
		{
			throw new NotImplementedException();
		}
	}
}
