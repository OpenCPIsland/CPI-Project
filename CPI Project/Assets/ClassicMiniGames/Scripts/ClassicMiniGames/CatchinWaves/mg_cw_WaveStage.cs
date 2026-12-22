namespace CatchinWaves
{
	internal sealed class mg_cw_WaveStage
	{
		public const int KEEP = -1;

		public readonly double Until;

		public readonly double Speed;

		public readonly bool Counts;

		public string Sky;

		public bool IceStorm;

		public bool IceStormEnds;

		public bool StormEnds;

		public string Surface;

		public double Camera = KEEP;

		public double Goal = KEEP;

		public int Debris1 = KEEP;

		public int Debris2 = KEEP;

		public int Warning = KEEP;

		public mg_cw_WaveStage(double _until, double _speed, bool _counts)
		{
			Until = _until;
			Speed = _speed;
			Counts = _counts;
		}
	}
}
