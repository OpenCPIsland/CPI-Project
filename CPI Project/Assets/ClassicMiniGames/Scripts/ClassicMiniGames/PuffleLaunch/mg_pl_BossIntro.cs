namespace PuffleLaunch
{
	public class mg_pl_BossIntro : mg_pl_Boss
	{
		protected override void TickBoss(double _speed)
		{
			if (base.IsAlive)
			{
				World.InCutscene = true;
			}
		}
	}
}
