using ClubPenguin.Net.Client.Mappers;
using ClubPenguin.Net.Offline;
using hg.ApiWebKit.core.attributes;
using hg.ApiWebKit.mappers;

namespace ClubPenguin.Net.Client
{
	[HttpBasicAuthorization("cp-api-username", "cp-api-password")]
	[HttpContentType("application/json")]
	[HttpAccept("application/json")]
	[HttpPUT]
	[HttpPath("cp-api-base-uri", "/player/v1/playtime")]
	public class SetPlaytimeOperation : CPAPIHttpOperation
	{
		[HttpRequestJsonBody]
		public PlayTimeData RequestBody;

		[HttpResponseJsonBody]
		public PlayTimeData ResponseBody;

		public SetPlaytimeOperation(long totalSeconds)
		{
			RequestBody = new PlayTimeData
			{
				TotalSeconds = totalSeconds
			};
		}

		protected override void PerformOfflineAction(OfflineDatabase offlineDatabase, IOfflineDefinitionLoader offlineDefinitions)
		{
			ResponseBody = RequestBody;
		}
	}
}
