namespace PuffleLaunch
{
	public interface mg_pl_ILauncher
	{
		bool CanFire
		{
			get;
		}

		double Rotation
		{
			get;
		}

		void Shoot();
	}
}
