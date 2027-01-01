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
	[HttpPath("cp-api-base-uri", "/puffle/v1/outfit")]
	public class EquipPuffleOutfitOperation : CPAPIHttpOperation
	{
		[HttpRequestJsonBody]
		public PuffleOutfitEquipRequest RequestBody;

		[HttpResponseJsonBody]
		public PuffleInventory ResponseBody;

		public EquipPuffleOutfitOperation(string outfit)
		{
			RequestBody = new PuffleOutfitEquipRequest
			{
				outfit = outfit
			};
		}

		protected override void PerformOfflineAction(OfflineDatabase offlineDatabase, IOfflineDefinitionLoader offlineDefinitions)
		{
			PuffleInventoryData data = offlineDatabase.Read<PuffleInventoryData>();
			OwnedPuffle equipped = data.Find(data.EquippedId);
			if (equipped != null)
			{
				equipped.outfit = string.IsNullOrEmpty(RequestBody.outfit) ? null : RequestBody.outfit;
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
