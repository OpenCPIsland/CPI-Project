namespace ClubPenguin.Net.Offline
{
	public struct PuffleRoamingData : IOfflineData
	{
		public bool Enabled;

		public void Init()
		{
			Enabled = false;
		}
	}
}
