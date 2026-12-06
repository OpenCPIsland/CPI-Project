using ClubPenguin.Net.Client.Mappers;
using ClubPenguin.Net.Domain.ScheduledEvent;
using ClubPenguin.Net.Offline;
using Disney.Kelowna.Common;
using Disney.Manimal.Common.Util;
using hg.ApiWebKit.core.attributes;
using hg.ApiWebKit.mappers;
using System;
using UnityEngine;

namespace ClubPenguin.Net.Client
{
	[HttpPOST]
	[HttpPath("cp-api-base-uri", "/event/v1/cfc/{$coins}")]
	[HttpAccept("application/json")]
	[HttpBasicAuthorization("cp-api-username", "cp-api-password")]
	public class PostCFCDonationOperation : CPAPIHttpOperation
	{
		[HttpUriSegment("coins")]
		public int Coins;

		[HttpResponseJsonBody]
		public DonationResult ResponseBody;

		public PostCFCDonationOperation(int coins)
		{
			Coins = coins;
		}

		protected override void PerformOfflineAction(OfflineDatabase offlineDatabase, IOfflineDefinitionLoader offlineDefinitions)
		{
			CFCDonationData cfcData = offlineDatabase.Read<CFCDonationData>();
			
			PlayerAssets playerAssets = offlineDatabase.Read<PlayerAssets>();
			
			long globalCfcTotal;
			if (LanGameServerHost.Address != null)
			{
				if (!LanCfc.Active)
				{
					throw new InvalidOperationException("LAN CFC service is not ready to accept donations.");
				}
				globalCfcTotal = LanCfc.Donate(Coins);
			}
			else
			{
				globalCfcTotal = GetOfflineCFCTotal();
				globalCfcTotal = Math.Min(Math.Min(globalCfcTotal, 999999999L) + Math.Max(0, Coins), 999999999L);
				SetOfflineCFCTotal(globalCfcTotal);
			}
			
			cfcData.personalContribution += Coins;
			cfcData.donationCount++;
			cfcData.lastDonationTime = DateTime.UtcNow.GetTimeInMilliseconds();
			
			playerAssets.Assets.coins = System.Math.Max(0, playerAssets.Assets.coins - Coins);
			cfcData.coinBalance = playerAssets.Assets.coins;
			
			offlineDatabase.Write(cfcData);
			offlineDatabase.Write(playerAssets);
			
			ResponseBody = new DonationResult
			{
				cfcTotal = globalCfcTotal,
				remainingCoinBalance = playerAssets.Assets.coins,
				reward = null
			};
		}

		private static long GetOfflineCFCTotal()
		{
			string value = PlayerPrefs.GetString(GetPlatformKey("ol.CFCDonationTotal.offline.device"), "0");
			return long.TryParse(value, out long total) ? Math.Max(0L, total) : 0L;
		}

		private static void SetOfflineCFCTotal(long total)
		{
			PlayerPrefs.SetString(GetPlatformKey("ol.CFCDonationTotal.offline.device"), Math.Max(0L, total).ToString());
			PlayerPrefs.Save();
		}

		private static string GetPlatformKey(string key)
		{
#if UNITY_STANDALONE_LINUX || UNITY_EDITOR_LINUX
			if (UnityEngine.Application.isEditor)
			{
				return "Editor_" + key;
			}
#endif
			return key;
		}
	}
}
