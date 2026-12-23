namespace PuffleLaunch
{
	public class mg_pl_BossReach : mg_pl_Boss
	{
		private const double WALK = 100.0;

		private bool m_lost;

		protected override void TickBoss(double _speed)
		{
			if (!base.Player.InCannon && base.IsAlive)
			{
				if (!m_lost && mg_pl_Math.Distance(base.Player.X, base.Player.Y, World.Finish.X, World.Finish.Y) < 50.0)
				{
					m_lost = true;
					Art.GotoAndStop("lose");
				}
				if (CheckBlow())
				{
					base.IsLeaving = true;
				}
			}
			Fall();
			if (base.IsLeaving && base.IsAlive)
			{
				base.MotionX -= 0.2;
				base.MotionY -= 0.2;
			}
			MoveToTarget(_speed);
			if (base.IsAlive && !base.IsLeaving)
			{
				Patrol(WALK);
			}
		}
	}
}
