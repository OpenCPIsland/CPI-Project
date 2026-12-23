namespace PuffleLaunch
{
	public class mg_pl_Cloud : mg_pl_Item
	{
		private bool m_gone;

		public override void Tick(double _speed)
		{
			if (!m_gone)
			{
				UpdateVisible();
				if (!base.Player.InCannon && DistanceTo(base.Player) < 90.0)
				{
					m_gone = true;
					Art.GotoAndStop("poof");
				}
			}
		}

		public override void OnClipEvent(mg_pl_Clip _clip, string _event)
		{
			if (_event == "destroy")
			{
				Remove();
			}
		}
	}
}
