namespace PuffleLaunch
{
	public class mg_pl_Finish : mg_pl_Body
	{
		public float Radius = 50f;

		private bool m_reached;

		public bool HasBox
		{
			get;
			set;
		}

		public override void Tick(double _speed)
		{
			SetShown(true);
			if (!m_reached && !base.Player.InCannon && DistanceTo(base.Player) < (double)Radius)
			{
				m_reached = true;
				Art.GotoAndStop(HasBox ? "completebox" : "complete");
				World.ReachFinish();
			}
			PullHome(0.01, 0.0, 0.1, 1.0);
		}

		public override void OnClipEvent(mg_pl_Clip _clip, string _event)
		{
			if (_event == "complete")
			{
				World.CompleteLevel();
			}
		}
	}
}
