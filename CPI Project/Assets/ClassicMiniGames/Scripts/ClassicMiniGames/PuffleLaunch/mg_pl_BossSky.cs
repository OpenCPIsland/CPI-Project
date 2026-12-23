namespace PuffleLaunch
{
	public class mg_pl_BossSky : mg_pl_Boss
	{
		private const double WALK = 500.0;

		protected override void TickBoss(double _speed)
		{
			CheckBlow();
			Fall();
			MoveToTarget(_speed);
			if (base.IsAlive)
			{
				Patrol(WALK);
			}
		}
	}
}
