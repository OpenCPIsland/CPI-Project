using ClubPenguin.Net.Client.Mappers;
using ClubPenguin.Net.Domain;
using ClubPenguin.Net.Offline;
using hg.ApiWebKit.core.attributes;
using hg.ApiWebKit.mappers;
using System;
using PlayerAssets = ClubPenguin.Net.Offline.PlayerAssets;

namespace ClubPenguin.Net.Client
{
	[HttpBasicAuthorization("cp-api-username", "cp-api-password")]
	[HttpContentType("application/json")]
	[HttpAccept("application/json")]
	[HttpPOST]
	[HttpPath("cp-api-base-uri", "/puffle/v1/purchase")]
	public class PurchasePuffleOperation : CPAPIHttpOperation
	{
		[HttpRequestJsonBody]
		public PufflePurchaseRequest RequestBody;

		[HttpResponseJsonBody]
		public PufflePurchaseResponse ResponseBody;

		public PurchasePuffleOperation(string puffleId, string name, int cost, int maxOwned)
		{
			RequestBody = new PufflePurchaseRequest
			{
				puffleId = puffleId,
				name = name,
				cost = cost,
				maxOwned = maxOwned
			};
		}

		protected override void PerformOfflineAction(OfflineDatabase offlineDatabase, IOfflineDefinitionLoader offlineDefinitions)
		{
			PuffleInventoryData data = offlineDatabase.Read<PuffleInventoryData>();
			PlayerAssets assets = offlineDatabase.Read<PlayerAssets>();
			int cost = Math.Max(0, RequestBody.cost);
			ResponseBody = new PufflePurchaseResponse();
			bool full = RequestBody.maxOwned > 0 && data.Puffles.Count >= RequestBody.maxOwned;
			if (assets.Assets.coins >= cost && !full)
			{
				OwnedPuffle puffle = new OwnedPuffle
				{
					id = Guid.NewGuid().ToString("N"),
					puffleId = RequestBody.puffleId,
					name = RequestBody.name
				};
				data.Puffles.Add(puffle);
				assets.Assets.coins -= cost;
				offlineDatabase.Write(data);
				offlineDatabase.Write(assets);
				ResponseBody.purchasedId = puffle.id;
			}
			ResponseBody.inventory = data.ToInventory();
			ResponseBody.newCoinTotal = assets.Assets.coins;
		}

		protected override void SetOfflineData(OfflineDatabase offlineDatabase, IOfflineDefinitionLoader offlineDefinitions)
		{
			if (ResponseBody != null && ResponseBody.inventory != null)
			{
				PlayerAssets assets = offlineDatabase.Read<PlayerAssets>();
				assets.Assets.coins = ResponseBody.newCoinTotal;
				offlineDatabase.Write(assets);
				offlineDatabase.Write(new PuffleInventoryData(ResponseBody.inventory));
			}
		}
	}
}
