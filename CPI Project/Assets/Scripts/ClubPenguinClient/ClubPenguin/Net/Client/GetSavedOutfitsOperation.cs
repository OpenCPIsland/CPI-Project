using ClubPenguin.Net.Client.Mappers;
using ClubPenguin.Net.Domain;
using ClubPenguin.Net.Offline;
using hg.ApiWebKit.core.attributes;
using hg.ApiWebKit.mappers;
using System.Collections.Generic;

namespace ClubPenguin.Net.Client
{
	[HttpPath("cp-api-base-uri", "/inventory/v1/outfits")]
	[HttpAccept("application/json")]
	[HttpGET]
	[HttpBasicAuthorization("cp-api-username", "cp-api-password")]
	public class GetSavedOutfitsOperation : CPAPIHttpOperation
	{
		[HttpResponseJsonBody]
		public List<SavedOutfit> ResponseBody;

		protected override void PerformOfflineAction(OfflineDatabase offlineDatabase, IOfflineDefinitionLoader offlineDefinitions)
		{
			SavedOutfitCollection value = offlineDatabase.Read<SavedOutfitCollection>();
			ResponseBody = new List<SavedOutfit>(value.Outfits);
		}
	}
}
