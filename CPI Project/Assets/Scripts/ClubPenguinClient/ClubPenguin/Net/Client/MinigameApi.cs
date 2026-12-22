using ClubPenguin.Net.Domain;
using System.Collections.Generic;

namespace ClubPenguin.Net.Client
{
	public class MinigameApi
	{
		private ClubPenguinClient clubPenguinClient;

		public MinigameApi(ClubPenguinClient clubPenguinClient)
		{
			this.clubPenguinClient = clubPenguinClient;
		}

		public APICall<FishingCastOperation> FishingCast(SignedResponse<InWorldState> state)
		{
			FishingCastOperation operation = new FishingCastOperation(state);
			return new APICall<FishingCastOperation>(clubPenguinClient, operation);
		}

		public APICall<FishingCatchOperation> FishingCatch(SignedResponse<FishingResult> fish, string winningRewardName)
		{
			FishingCatchOperation operation = new FishingCatchOperation(request: new FishingCatchRequest(fish, winningRewardName), clubPenguinClient: clubPenguinClient);
			return new APICall<FishingCatchOperation>(clubPenguinClient, operation);
		}

		public APICall<UpdateClassicMinigameProgressOperation> UpdateClassicMinigameProgress(string gameId, List<int> challenges)
		{
			UpdateClassicMinigameProgressOperation operation = new UpdateClassicMinigameProgressOperation(gameId, challenges);
			return new APICall<UpdateClassicMinigameProgressOperation>(clubPenguinClient, operation);
		}
	}
}
