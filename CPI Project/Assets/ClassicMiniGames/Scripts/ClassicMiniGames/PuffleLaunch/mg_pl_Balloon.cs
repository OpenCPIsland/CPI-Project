namespace PuffleLaunch
{
	public class mg_pl_Balloon : mg_pl_Body
	{
		public override void Tick(double _speed)
		{
			UpdateVisible();
			if (!base.Player.InCannon && DistanceTo(base.Player) < 50.0)
			{
				double angle = mg_pl_Math.Angle(base.Player.X, base.Player.Y, base.X, base.Y);
				double num = mg_pl_Math.MotionX(angle, 50.0);
				double num2 = mg_pl_Math.MotionY(angle, 50.0);
				Push(num, num2);
				if (base.Player.MotionY >= 0.0)
				{
					double num3 = System.Math.Abs(num) + System.Math.Abs(num2);
					base.Player.SetMotion(base.Player.MotionX * 0.5, num3 * -0.5, num3);
				}
				Art.GotoAndPlay("bump");
			}
			PullHome(0.01, 1.0, 0.1, _speed);
		}
	}
}
