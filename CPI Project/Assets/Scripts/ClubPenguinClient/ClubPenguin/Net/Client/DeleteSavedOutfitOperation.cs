using ClubPenguin.Net.Client.Mappers;
using ClubPenguin.Net.Domain;
using ClubPenguin.Net.Offline;
using hg.ApiWebKit.core.attributes;
using hg.ApiWebKit.mappers;

namespace ClubPenguin.Net.Client
{
	[HttpBasicAuthorization("cp-api-username", "cp-api-password")]
	[HttpPath("cp-api-base-uri", "/inventory/v1/outfit/{$outfitSlot}")]
	[HttpAccept("application/json")]
	[HttpDELETE]
	public class DeleteSavedOutfitOperation : CPAPIHttpOperation
	{
		[HttpUriSegment("outfitSlot")]
		public int OutfitSlot;

		[HttpResponseJsonBody]
		public SavedOutfitResponse ResponseBody;

		public DeleteSavedOutfitOperation(int outfitSlot)
		{
			OutfitSlot = outfitSlot;
		}

		protected override void PerformOfflineAction(OfflineDatabase offlineDatabase, IOfflineDefinitionLoader offlineDefinitions)
		{
			SavedOutfitCollection value = offlineDatabase.Read<SavedOutfitCollection>();
			for (int i = 0; i < value.Outfits.Count; i++)
			{
				if (value.Outfits[i].outfitSlot == OutfitSlot)
				{
					value.Outfits.RemoveAt(i);
					break;
				}
			}
			offlineDatabase.Write(value);
			ResponseBody = new SavedOutfitResponse
			{
				outfitSlot = OutfitSlot
			};
		}

		protected override void SetOfflineData(OfflineDatabase offlineDatabase, IOfflineDefinitionLoader offlineDefinitions)
		{
			SavedOutfitCollection value = offlineDatabase.Read<SavedOutfitCollection>();
			for (int i = 0; i < value.Outfits.Count; i++)
			{
				if (value.Outfits[i].outfitSlot == OutfitSlot)
				{
					value.Outfits.RemoveAt(i);
					break;
				}
			}
			offlineDatabase.Write(value);
		}
	}
}
