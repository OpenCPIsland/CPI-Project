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
	[HttpPath("cp-api-base-uri", "/puffle/v1/free")]
	public class FreePuffleOperation : CPAPIHttpOperation
	{
		[HttpRequestJsonBody]
		public PuffleFreeRequest RequestBody;

		[HttpResponseJsonBody]
		public PuffleInventory ResponseBody;

		public FreePuffleOperation(string id)
		{
			RequestBody = new PuffleFreeRequest
			{
				id = id
			};
		}

		protected override void PerformOfflineAction(OfflineDatabase offlineDatabase, IOfflineDefinitionLoader offlineDefinitions)
		{
			PuffleInventoryData data = offlineDatabase.Read<PuffleInventoryData>();
			OwnedPuffle puffle = data.Find(RequestBody.id);
			if (puffle != null)
			{
				data.Puffles.Remove(puffle);
				if (data.EquippedId == RequestBody.id)
				{
					data.EquippedId = null;
				}
				offlineDatabase.Write(data);
			}
			ResponseBody = data.ToInventory();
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
