using System;

namespace HutongGames.PlayMakerEditor.Graph
{
	public static class NodeSelectionRules
	{
		public static bool CanMultiSelect(NodeType nodeType)
		{
			switch (nodeType)
			{
			case NodeType.None:
			case NodeType.Fsm:
			case NodeType.State:
			case NodeType.Group:
			case NodeType.Panel:
			case NodeType.Text:
			case NodeType.Title:
				return true;
			case NodeType.StateTransition:
			case NodeType.GlobalTransition:
			case NodeType.Watermark:
			case NodeType.BezierLink:
			case NodeType.CircuitLink:
			case NodeType.DirectLink:
			case NodeType.LoadErrorNode:
				return false;
			default:
				throw new ArgumentOutOfRangeException("nodeType", nodeType, null);
			}
		}

		public static bool SelectParent(NodeType nodeType)
		{
			switch (nodeType)
			{
			case NodeType.None:
			case NodeType.Fsm:
			case NodeType.State:
			case NodeType.Group:
			case NodeType.Panel:
			case NodeType.Text:
			case NodeType.Title:
			case NodeType.Watermark:
			case NodeType.LoadErrorNode:
				return false;
			case NodeType.StateTransition:
			case NodeType.GlobalTransition:
			case NodeType.BezierLink:
			case NodeType.CircuitLink:
			case NodeType.DirectLink:
				return true;
			default:
				throw new ArgumentOutOfRangeException("nodeType", nodeType, null);
			}
		}

		public static bool SelectChildren(NodeType nodeType)
		{
			if (nodeType == NodeType.StateTransition)
			{
				return true;
			}
			return false;
		}
	}
}
