namespace PuffleScape
{
	public class mg_ps_KillZone : mg_ps_Zone
	{
		public override void Step(mg_ps_GameLogic _game)
		{
			if (ContainsPuffle(_game))
			{
				_game.OnPuffleFell();
			}
		}
	}
}
