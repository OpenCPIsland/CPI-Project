namespace PuffleLaunch
{
	public class mg_pl_SodaBalloon : mg_pl_Body
	{
		private const double PULL = 0.15;

		private double m_pull = PULL;

		public override void Tick(double _speed)
		{
			UpdateVisible();
			if (!base.Player.InCannon && DistanceTo(base.Player) < 50.0)
			{
				double angle = mg_pl_Math.Angle(base.Player.X, base.Player.Y, base.X, base.Y);
				double num = mg_pl_Math.MotionX(angle, 20.0);
				double num2 = mg_pl_Math.MotionY(angle, 20.0);
				Push(num, num2);
				Restart("still", "shake");
				base.Player.SetMotion(num * -0.5, num2 * -1.5, System.Math.Abs(num) + System.Math.Abs(num2));
			}
			if (m_pull < PULL * 0.9)
			{
				m_pull *= 1.05;
			}
			else if (m_pull > PULL)
			{
				m_pull = PULL;
			}
			PullHome(m_pull, 1.0, 0.2, _speed);
		}

		public void Knock(double _x, double _y)
		{
			base.MotionX = _x;
			base.MotionY = _y;
			m_pull = 0.001;
		}
	}
}
