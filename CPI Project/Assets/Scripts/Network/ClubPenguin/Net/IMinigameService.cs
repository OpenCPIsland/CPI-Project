using ClubPenguin.Net.Domain;
using System.Collections.Generic;

namespace ClubPenguin.Net
{
	public interface IMinigameService : INetworkService
	{
		void CastFishingRod(ICastFishingRodErrorHandler errorHandler);

		void CatchFish(SignedResponse<FishingResult> fish, string winningRewardName);

		void UpdateClassicMinigameProgress(string gameId, List<int> challenges, System.Action<List<int>> onComplete);
	}
}
