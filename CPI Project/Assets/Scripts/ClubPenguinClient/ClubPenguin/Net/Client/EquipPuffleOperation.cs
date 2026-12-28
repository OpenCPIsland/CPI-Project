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
	[HttpPath("cp-api-base-uri", "/puffle/v1/equip")]
	public class EquipPuffleOperation : CPAPIHttpOperation
	{
		[HttpRequestJsonBody]
		public PuffleEquipRequest RequestBody;

		[HttpResponseJsonBody]
		public PuffleInventory ResponseBody;

		public EquipPuffleOperation(string id)
		{
			RequestBody = new PuffleEquipRequest
			{
				id = id
			};
		}

		protected override void PerformOfflineAction(OfflineDatabase offlineDatabase, IOfflineDefinitionLoader offlineDefinitions)
		{
			PuffleInventoryData data = offlineDatabase.Read<PuffleInventoryData>();
			data.EquippedId = (data.Find(RequestBody.id) != null) ? RequestBody.id : null;
			offlineDatabase.Write(data);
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
