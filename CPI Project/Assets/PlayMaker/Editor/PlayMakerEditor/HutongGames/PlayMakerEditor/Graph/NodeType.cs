using System;

namespace HutongGames.PlayMakerEditor.Graph
{
	[Serializable]
	public enum NodeType
	{
		None = 0,
		Fsm = 1,
		State = 2,
		StateTransition = 3,
		GlobalTransition = 4,
		Group = 20,
		Panel = 21,
		Text = 22,
		Title = 23,
		Watermark = 24,
		BezierLink = 100,
		CircuitLink = 101,
		DirectLink = 102,
		LoadErrorNode = 10000
	}
}
