using UnityEngine;

namespace HutongGames.PlayMakerEditor.Graph
{
	public class RoundedBoxNode : NodeStyle
	{
		public int radius;

		public RoundedBoxNode(int _radius)
			: base("Graph/BoxRadius" + _radius + "px", new RectOffset(_radius + 2, _radius + 2, _radius + 2, _radius + 2))
		{
			radius = _radius;
		}
	}
}
