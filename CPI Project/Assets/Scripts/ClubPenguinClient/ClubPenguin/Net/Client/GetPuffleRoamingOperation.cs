using ClubPenguin.Net.Client.Mappers;
using ClubPenguin.Net.Domain;
using ClubPenguin.Net.Offline;
using hg.ApiWebKit.core.attributes;
using hg.ApiWebKit.mappers;

namespace ClubPenguin.Net.Client
{
	[HttpBasicAuthorization("cp-api-username", "cp-api-password")]
	[HttpAccept("application/json")]
	[HttpGET]
	[HttpPath("cp-api-base-uri", "/puffle/v1/roaming")]
	public class GetPuffleRoamingOperation : CPAPIHttpOperation
	{
		[HttpResponseJsonBody]
		public PuffleRoaming ResponseBody;

		protected override void PerformOfflineAction(OfflineDatabase offlineDatabase, IOfflineDefinitionLoader offlineDefinitions)
		{
			ResponseBody = new PuffleRoaming
			{
				enabled = offlineDatabase.Read<PuffleRoamingData>().Enabled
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
