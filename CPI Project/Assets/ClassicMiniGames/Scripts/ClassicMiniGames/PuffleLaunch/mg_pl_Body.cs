namespace PuffleLaunch
{
	public abstract class mg_pl_Body : mg_pl_Item
	{
		public double HomeX
		{
			get;
			set;
		}

		public double HomeY
		{
			get;
			set;
		}

		public double MotionX
		{
			get;
			set;
		}

		public double MotionY
		{
			get;
			set;
		}

		public override void Setup(mg_pl_World _world)
		{
			base.Setup(_world);
			HomeX = base.X;
			HomeY = base.Y;
		}

		protected void PullHome(double _pull, double _slack, double _drag, double _speed)
		{
			if (System.Math.Abs(base.X - HomeX) > _slack)
			{
				MotionX -= (base.X - HomeX) * _pull * _speed;
			}
			if (System.Math.Abs(base.Y - HomeY) > _slack)
			{
				MotionY -= (base.Y - HomeY) * _pull * _speed;
			}
			Drift(_drag, _speed);
		}

		protected void Drift(double _drag, double _speed)
		{
			MotionX *= 1.0 - _drag * _speed;
			MotionY *= 1.0 - _drag * _speed;
			MoveBy(MotionX * _speed, MotionY * _speed);
		}

		protected void Push(double _x, double _y)
		{
			MotionX += _x;
			MotionY += _y;
		}
	}
}
