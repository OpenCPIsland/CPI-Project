namespace PuffleLaunch
{
	public class mg_pl_Scenery : mg_pl_Item
	{
		public bool AlwaysShown;

		public override void Tick(double _speed)
		{
			if (AlwaysShown)
			{
				SetShown(true);
			}
			else
			{
				UpdateVisible();
			}
		}
	}
}
