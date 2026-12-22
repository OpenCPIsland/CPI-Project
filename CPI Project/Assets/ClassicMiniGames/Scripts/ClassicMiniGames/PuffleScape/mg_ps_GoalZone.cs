namespace PuffleScape
{
	public class mg_ps_GoalZone : mg_ps_Zone
	{
		public mg_ps_EGoal Kind;

		public override void Step(mg_ps_GameLogic _game)
		{
			if (ContainsPuffle(_game))
			{
				_game.OnGoalReached(Kind);
			}
		}
	}
}
