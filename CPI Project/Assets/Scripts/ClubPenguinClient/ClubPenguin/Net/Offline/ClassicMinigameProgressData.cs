using System.Collections.Generic;

namespace ClubPenguin.Net.Offline
{
	public struct ClassicMinigameProgressData : IOfflineData
	{
		public Dictionary<string, List<int>> Challenges;

		public void Init()
		{
			Challenges = new Dictionary<string, List<int>>();
		}
	}
}
