using System;

namespace HutongGames.PlayMakerEditor.Graph
{
	[Flags]
	public enum DragConstraint
	{
		None = 0,
		Horizontal = 1,
		Vertical = 2,
		Axis = Horizontal | Vertical,
		SnapToGrid = 4,
		AlignToNodes = 8
	}
}
