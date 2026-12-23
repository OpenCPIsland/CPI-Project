namespace PuffleLaunch
{
	public class mg_pl_Popper : mg_pl_Body
	{
		private bool m_solid = true;

		public override void Tick(double _speed)
		{
			if (UpdateVisible())
			{
				m_solid = true;
			}
			if (m_solid && !base.Player.InCannon && DistanceTo(base.Player) < 56.0)
			{
				m_solid = false;
				double angle = mg_pl_Math.Angle(base.Player.X, base.Player.Y, base.X, base.Y);
				double num = mg_pl_Math.MotionX(angle, 20.0);
				double num2 = mg_pl_Math.MotionY(angle, 40.0);
				base.Player.MoveBy(num * -0.9, num2 * -1.2);
				base.Player.SetMotion(num * -0.9, num2 * -1.2, System.Math.Abs(num) + System.Math.Abs(num2));
				Restart("still", "pop");
				Art.YScale = World.GravityInverted ? (-100.0) : 100.0;
			}
			PullHome(0.01, 1.0, 0.2, _speed);
		}

		public override void OnClipEvent(mg_pl_Clip _clip, string _event)
		{
			if (_event == "resetBox")
			{
				Art.GotoAndStop("reset");
				m_solid = true;
			}
		}
	}
}
