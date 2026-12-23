namespace PuffleLaunch
{
	public class mg_pl_FallZone : mg_pl_Item
	{
		public void Show(int _sky, double _y, bool _ceiling)
		{
			MoveTo(0.0, _y);
			SetScale(1.0, _ceiling ? (-1.0) : 1.0);
			SetShown(true);
			Art.GotoAndStop(_sky);
		}

		public void Hide()
		{
			SetShown(false);
		}

		public override void Tick(double _speed)
		{
			MoveTo(0.0 - World.CameraX, base.Y);
		}
	}
}
