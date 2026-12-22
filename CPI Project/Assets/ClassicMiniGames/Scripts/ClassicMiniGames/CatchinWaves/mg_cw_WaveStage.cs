using System;

namespace CatchinWaves
{
	[Serializable]
	public class mg_cw_WaveStage
	{
		public const int KEEP = -1;

		public float Until;

		public float Speed;

		public bool Counts;

		public string Sky;

		public bool IceStorm;

		public bool IceStormEnds;

		public bool StormEnds;

		public string Surface;

		public float Camera = KEEP;

		public float Goal = KEEP;

		public int Debris1 = KEEP;

		public int Debris2 = KEEP;

		public int Warning = KEEP;
	}
}
