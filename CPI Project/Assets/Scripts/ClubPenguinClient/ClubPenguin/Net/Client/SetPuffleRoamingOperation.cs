using ClubPenguin.Net.Client.Mappers;
using ClubPenguin.Net.Domain;
using ClubPenguin.Net.Offline;
using hg.ApiWebKit.core.attributes;
using hg.ApiWebKit.mappers;

namespace ClubPenguin.Net.Client
{
	[HttpBasicAuthorization("cp-api-username", "cp-api-password")]
	[HttpContentType("application/json")]
	[HttpAccept("application/json")]
	[HttpPOST]
	[HttpPath("cp-api-base-uri", "/puffle/v1/roaming")]
	public class SetPuffleRoamingOperation : CPAPIHttpOperation
	{
		[HttpRequestJsonBody]
		public PuffleRoamingRequest RequestBody;

		[HttpResponseJsonBody]
		public PuffleRoaming ResponseBody;

		public SetPuffleRoamingOperation(bool enabled)
		{
			RequestBody = new PuffleRoamingRequest
			{
				enabled = enabled
			};
		}

		protected override void PerformOfflineAction(OfflineDatabase offlineDatabase, IOfflineDefinitionLoader offlineDefinitions)
		{
			offlineDatabase.Write(new PuffleRoamingData
			{
				Enabled = RequestBody.enabled
			});
			ResponseBody = new PuffleRoaming
			{
				enabled = RequestBody.enabled
			};
		}

		protected override void SetOfflineData(OfflineDatabase offlineDatabase, IOfflineDefinitionLoader offlineDefinitions)
		{
			if (ResponseBody != null)
			{
				offlineDatabase.Write(new PuffleRoamingData
				{
					Enabled = ResponseBody.enabled
				});
			}
		}
	}
}
