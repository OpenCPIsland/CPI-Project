namespace PuffleLaunch
{
	public class mg_pl_Effect : mg_pl_Item
	{
		public void Play(double _x, double _y)
		{
			SetShown(false);
			MoveTo(_x, _y);
			SetShown(true);
		}

		public void Stop()
		{
			SetShown(false);
		}

		public override void Tick(double _speed)
		{
		}

		public override void OnClipEvent(mg_pl_Clip _clip, string _event)
		{
			if (_event == "remove")
			{
				SetShown(false);
			}
			else if (_event == "reset")
			{
				SetShown(false);
				World.RestartPlayer();
			}
		}
	}
}
