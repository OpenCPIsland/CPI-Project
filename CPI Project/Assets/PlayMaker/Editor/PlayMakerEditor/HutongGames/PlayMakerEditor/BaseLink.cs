using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	internal abstract class BaseLink
	{
		protected FsmTransition transition;

		protected FsmTransition.CustomLinkConstraint linkConstraint;

		protected FsmTransition.CustomLinkTarget linkTarget;

		protected float rowHeight;

		protected float rowHeightDiv2;

		protected float fromStateY;

		protected float toStateY;

		protected float fromStateLeftX;

		protected float fromStateRightX;

		protected float toStateLeftX;

		protected float toStateRightX;

		protected Vector3 fromPos;

		protected Vector3 toPos;

		protected Vector3 fromTangent;

		protected Vector3 toTangent;

		protected Texture leftArrow;

		protected Texture rightArrow;

		protected bool flipLeftArrow;

		protected float arrowWidthUnscaled;

		protected float arrowWidth;

		protected float arrowHeight;

		protected float drawScale;

		protected float horizontalMinDistance;

		private Rect arrowRect;

		public abstract GraphViewLinkStyle LinkStyle { get; }

		protected void Init(FsmState fromState, FsmState toState, int transitionIndex, float scale)
		{
			arrowWidthUnscaled = FsmEditorStyles.LeftArrow.width;
			leftArrow = FsmEditorStyles.LeftArrow;
			rightArrow = FsmEditorStyles.RightArrow;
			arrowWidth = (float)leftArrow.width * scale / EditorGUIUtility.pixelsPerPoint;
			arrowHeight = (float)leftArrow.height * scale / EditorGUIUtility.pixelsPerPoint;
			drawScale = scale;
			transition = fromState.Transitions[transitionIndex];
			linkConstraint = transition.LinkConstraint;
			linkTarget = transition.LinkTarget;
			rowHeight = 16f;
			rowHeightDiv2 = rowHeight * 0.5f;
			fromStateY = fromState.Position.y + (float)(transitionIndex + 1) * rowHeight + rowHeightDiv2;
			toStateY = toState.Position.y + rowHeightDiv2;
			fromStateLeftX = fromState.Position.x - 1f;
			fromStateRightX = fromStateLeftX + fromState.Position.width + 2f;
			toStateLeftX = toState.Position.x - 1f;
			toStateRightX = toStateLeftX + toState.Position.width + 2f;
			fromPos = new Vector3(0f, fromStateY, 0f);
			toPos = new Vector3(0f, toStateY, 0f);
			fromTangent = fromPos;
			toTangent = toPos;
			flipLeftArrow = false;
			horizontalMinDistance = 0f;
		}

		protected void DoDefaultLinker()
		{
			switch (linkConstraint)
			{
			case FsmTransition.CustomLinkConstraint.None:
				switch (linkTarget)
				{
				case FsmTransition.CustomLinkTarget.None:
					if (toStateRightX + horizontalMinDistance < fromStateLeftX - horizontalMinDistance)
					{
						LinkLeftSideToRightSide();
						flipLeftArrow = true;
					}
					else if (toStateLeftX < fromStateLeftX)
					{
						LinkLeftSideToLeftSide();
					}
					else if (toStateLeftX - horizontalMinDistance > fromStateRightX + horizontalMinDistance)
					{
						LinkRightSideToLeftSide();
					}
					else
					{
						LinkRightSideToRightSide();
						flipLeftArrow = true;
					}
					break;
				case FsmTransition.CustomLinkTarget.LockLeft:
					if (fromStateRightX + horizontalMinDistance < toStateLeftX)
					{
						LinkRightSideToLeftSide();
					}
					else
					{
						LinkLeftSideToLeftSide();
					}
					break;
				case FsmTransition.CustomLinkTarget.LockRight:
					if (fromStateLeftX - horizontalMinDistance > toStateRightX)
					{
						LinkLeftSideToRightSide();
						flipLeftArrow = true;
					}
					else
					{
						LinkRightSideToRightSide();
						flipLeftArrow = true;
					}
					break;
				}
				break;
			case FsmTransition.CustomLinkConstraint.LockLeft:
				switch (linkTarget)
				{
				case FsmTransition.CustomLinkTarget.None:
					if (toStateRightX < fromStateLeftX)
					{
						LinkLeftSideToRightSide();
						flipLeftArrow = true;
					}
					else
					{
						LinkLeftSideToLeftSide();
					}
					break;
				case FsmTransition.CustomLinkTarget.LockLeft:
					LinkLeftSideToLeftSide();
					break;
				case FsmTransition.CustomLinkTarget.LockRight:
					LinkLeftSideToRightSide();
					flipLeftArrow = true;
					break;
				}
				break;
			case FsmTransition.CustomLinkConstraint.LockRight:
				switch (linkTarget)
				{
				case FsmTransition.CustomLinkTarget.None:
					if (toStateLeftX > fromStateRightX)
					{
						LinkRightSideToLeftSide();
						break;
					}
					LinkRightSideToRightSide();
					flipLeftArrow = true;
					break;
				case FsmTransition.CustomLinkTarget.LockLeft:
					LinkRightSideToLeftSide();
					break;
				case FsmTransition.CustomLinkTarget.LockRight:
					LinkRightSideToRightSide();
					flipLeftArrow = true;
					break;
				}
				break;
			}
			fromPos *= drawScale;
			fromTangent *= drawScale;
			toPos *= drawScale;
			toTangent *= drawScale;
		}

		protected abstract void LinkRightSideToRightSide();

		protected abstract void LinkRightSideToLeftSide();

		protected abstract void LinkLeftSideToLeftSide();

		protected abstract void LinkLeftSideToRightSide();

		public abstract void Draw(FsmState fromState, FsmState toState, int transitionIndex, Color linkColor, float linkWidth, float scale);

		public abstract bool HitTest(Vector2 point, float hitDistance);

		public static void DrawPolyline(Color color, float width, float scale, params Vector3[] points)
		{
			Color color2 = Handles.color;
			Handles.color = color;
			Handles.DrawAAPolyLine((scale < 1f) ? null : FsmEditorStyles.LineTexture, width * 2f, points);
			Handles.color = color2;
		}

		public static void DrawPolylineCircuit(Color color, float width, float scale, params Vector3[] points)
		{
			for (int i = 0; i < points.Length; i++)
			{
				Vector3 vector = points[i];
				vector.Set(Mathf.Floor(vector.x) + 0.5f, Mathf.Floor(vector.y) + 0.5f, 0f);
			}
			Color color2 = Handles.color;
			Handles.color = color;
			Handles.DrawAAPolyLine(null, width * 1.5f, points);
			Handles.DrawAAPolyLine(null, width * 1.5f, points);
			Handles.color = color2;
		}

		public void DrawArrowHead(Color color)
		{
			if (Event.current.type == EventType.Repaint)
			{
				GUIStyle guiStyle = FsmEditorStyles.LeftArrowHead;
				arrowRect.Set(toPos.x, toPos.y - arrowHeight * 0.5f + 1f, arrowWidth, arrowHeight);
				if (!flipLeftArrow)
				{
					guiStyle = FsmEditorStyles.RightArrowHead;
					arrowRect.x -= arrowWidth;
					toPos.x -= arrowWidth;
				}
				else
				{
					toPos.x += arrowWidth;
				}
				arrowRect.y--;
				if (EditorApplication.isCompiling)
				{
					color.a = 2f;
				}
				guiStyle.Draw(arrowRect, color);
			}
		}
	}
}
