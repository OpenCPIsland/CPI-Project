namespace SmoothieSmashClassic
{
	public class mg_sc_ScorePopup : mg_sc_Actor
	{
		private const double DRAG = 0.98;

		public int Frames = 14;

		public double RiseSpeed = 6.0;

		private double m_motionX;

		private double m_motionY;

		private int m_time;

		public void Init(mg_sc_World _world, double _x, double _y, double _motionX)
		{
			m_motionX = _motionX;
			m_motionY = 0.0 - RiseSpeed;
			Place(_world, _x, _y);
		}

		public override void TickArt()
		{
		}

		public override void Tick()
		{
			m_motionY *= DRAG;
			X += m_motionX;
			Y += m_motionY;
			m_time++;
			if (m_time >= Frames)
			{
				Remove();
			}
		}
	}
}
