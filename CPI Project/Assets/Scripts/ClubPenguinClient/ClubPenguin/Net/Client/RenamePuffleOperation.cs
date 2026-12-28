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
	[HttpPath("cp-api-base-uri", "/puffle/v1/rename")]
	public class RenamePuffleOperation : CPAPIHttpOperation
	{
		[HttpRequestJsonBody]
		public PuffleRenameRequest RequestBody;

		[HttpResponseJsonBody]
		public PuffleInventory ResponseBody;

		public RenamePuffleOperation(string id, string name)
		{
			RequestBody = new PuffleRenameRequest
			{
				id = id,
				name = name
			};
		}

		protected override void PerformOfflineAction(OfflineDatabase offlineDatabase, IOfflineDefinitionLoader offlineDefinitions)
		{
			PuffleInventoryData data = offlineDatabase.Read<PuffleInventoryData>();
			OwnedPuffle puffle = data.Find(RequestBody.id);
			if (puffle != null)
			{
				puffle.name = RequestBody.name;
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
