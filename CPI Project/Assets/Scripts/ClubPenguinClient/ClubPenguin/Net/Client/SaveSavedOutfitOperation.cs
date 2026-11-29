using ClubPenguin.Net.Client.Mappers;
using ClubPenguin.Net.Domain;
using ClubPenguin.Net.Offline;
using hg.ApiWebKit.core.attributes;
using hg.ApiWebKit.mappers;

namespace ClubPenguin.Net.Client
{
	[HttpBasicAuthorization("cp-api-username", "cp-api-password")]
	[HttpPath("cp-api-base-uri", "/inventory/v1/outfit")]
	[HttpContentType("application/json")]
	[HttpAccept("application/json")]
	[HttpPOST]
	public class SaveSavedOutfitOperation : CPAPIHttpOperation
	{
		[HttpRequestJsonBody]
		public SavedOutfit RequestBody;

		[HttpResponseJsonBody]
		public SavedOutfitResponse ResponseBody;

		public SaveSavedOutfitOperation(SavedOutfit savedOutfit)
		{
			RequestBody = savedOutfit;
		}

		protected override void PerformOfflineAction(OfflineDatabase offlineDatabase, IOfflineDefinitionLoader offlineDefinitions)
		{
			SavedOutfitCollection value = offlineDatabase.Read<SavedOutfitCollection>();
			for (int i = 0; i < value.Outfits.Count; i++)
			{
				if (value.Outfits[i].outfitSlot == RequestBody.outfitSlot)
				{
					value.Outfits.RemoveAt(i);
					break;
				}
			}
			value.Outfits.Add(RequestBody);
			offlineDatabase.Write(value);
			ResponseBody = new SavedOutfitResponse
			{
				outfitSlot = RequestBody.outfitSlot
			};
		}

		protected override void SetOfflineData(OfflineDatabase offlineDatabase, IOfflineDefinitionLoader offlineDefinitions)
		{
			SavedOutfitCollection value = offlineDatabase.Read<SavedOutfitCollection>();
			for (int i = 0; i < value.Outfits.Count; i++)
			{
				if (value.Outfits[i].outfitSlot == RequestBody.outfitSlot)
				{
					value.Outfits.RemoveAt(i);
					break;
				}
			}
			value.Outfits.Add(RequestBody);
			offlineDatabase.Write(value);
		}
	}
}
