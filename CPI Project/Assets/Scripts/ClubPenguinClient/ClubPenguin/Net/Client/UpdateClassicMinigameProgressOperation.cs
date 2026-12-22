using ClubPenguin.Net.Client.Mappers;
using ClubPenguin.Net.Domain;
using ClubPenguin.Net.Offline;
using hg.ApiWebKit.core.attributes;
using hg.ApiWebKit.mappers;
using System.Collections.Generic;

namespace ClubPenguin.Net.Client
{
	[HttpBasicAuthorization("cp-api-username", "cp-api-password")]
	[HttpContentType("application/json")]
	[HttpAccept("application/json")]
	[HttpPOST]
	[HttpPath("cp-api-base-uri", "/minigame/v1/classic/progress")]
	public class UpdateClassicMinigameProgressOperation : CPAPIHttpOperation
	{
		[HttpRequestJsonBody]
		public ClassicMinigameProgress RequestBody;

		[HttpResponseJsonBody]
		public ClassicMinigameProgress ResponseBody;

		public UpdateClassicMinigameProgressOperation(string gameId, List<int> challenges)
		{
			RequestBody = new ClassicMinigameProgress
			{
				gameId = gameId,
				challenges = (challenges != null) ? new List<int>(challenges) : new List<int>()
			};
		}

		protected override void PerformOfflineAction(OfflineDatabase offlineDatabase, IOfflineDefinitionLoader offlineDefinitions)
		{
			ClassicMinigameProgressData value = offlineDatabase.Read<ClassicMinigameProgressData>();
			if (value.Challenges == null)
			{
				value.Challenges = new Dictionary<string, List<int>>();
			}
			List<int> value2;
			if (!value.Challenges.TryGetValue(RequestBody.gameId, out value2) || value2 == null)
			{
				value2 = new List<int>();
			}
			for (int i = 0; i < RequestBody.challenges.Count; i++)
			{
				if (!value2.Contains(RequestBody.challenges[i]))
				{
					value2.Add(RequestBody.challenges[i]);
				}
			}
			value2.Sort();
			value.Challenges[RequestBody.gameId] = value2;
			offlineDatabase.Write(value);
			ResponseBody = new ClassicMinigameProgress
			{
				gameId = RequestBody.gameId,
				challenges = new List<int>(value2)
			};
		}

		protected override void SetOfflineData(OfflineDatabase offlineDatabase, IOfflineDefinitionLoader offlineDefinitions)
		{
			if (ResponseBody == null || string.IsNullOrEmpty(ResponseBody.gameId) || ResponseBody.challenges == null)
			{
				return;
			}
			ClassicMinigameProgressData value = offlineDatabase.Read<ClassicMinigameProgressData>();
			if (value.Challenges == null)
			{
				value.Challenges = new Dictionary<string, List<int>>();
			}
			value.Challenges[ResponseBody.gameId] = new List<int>(ResponseBody.challenges);
			offlineDatabase.Write(value);
		}
	}
}
