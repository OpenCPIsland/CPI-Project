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
	[HttpPath("cp-api-base-uri", "/puffle/v1/inventory")]
	public class GetPuffleInventoryOperation : CPAPIHttpOperation
	{
		[HttpResponseJsonBody]
		public PuffleInventory ResponseBody;

		protected override void PerformOfflineAction(OfflineDatabase offlineDatabase, IOfflineDefinitionLoader offlineDefinitions)
		{
			ResponseBody = offlineDatabase.Read<PuffleInventoryData>().ToInventory();
		}

		protected override void SetOfflineData(OfflineDatabase offlineDatabase, IOfflineDefinitionLoader offlineDefinitions)
		{
			if (ResponseBody != null)
			{
				offlineDatabase.Write(new PuffleInventoryData(ResponseBody));
			}
		}
	}
}
