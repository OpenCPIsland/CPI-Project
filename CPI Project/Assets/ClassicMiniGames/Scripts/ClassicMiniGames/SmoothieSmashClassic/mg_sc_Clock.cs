namespace SmoothieSmashClassic
{
	public class mg_sc_Clock : mg_sc_Actor
	{
		private const double COLLECT_DISTANCE = 80.0;

		private const double PLAYER_MIDDLE = 50.0;

		private const double GONE_X = -100.0;

		public mg_sc_Clip Art;

		private double m_motionX;

		private bool m_collected;

		public void Init(mg_sc_World _world, double _x, double _y)
		{
			Place(_world, _x, _y);
			m_motionX = _world.BeltSpeed;
			Art.Begin();
			Art.Goto("still");
		}

		public override void TickArt()
		{
			Art.Tick();
		}

		public override void Tick()
		{
			if (!m_collected && !World.Player.IsFalling && DistanceTo(World.Player.X, World.Player.Y - PLAYER_MIDDLE) < COLLECT_DISTANCE)
			{
				m_collected = true;
				m_motionX = 0.0;
				World.AddTime();
				Art.Goto("collect");
			}
			X += m_motionX;
			if (X < GONE_X || (m_collected && Art.IsFinished))
			{
				Remove();
			}
		}
	}
}
