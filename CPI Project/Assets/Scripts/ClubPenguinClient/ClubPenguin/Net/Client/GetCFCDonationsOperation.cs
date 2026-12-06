using ClubPenguin.Net.Client.Mappers;
using ClubPenguin.Net.Domain.ScheduledEvent;
using ClubPenguin.Net.Offline;
using Disney.Kelowna.Common;
using hg.ApiWebKit.core.attributes;
using hg.ApiWebKit.mappers;
using System;
using UnityEngine;

namespace ClubPenguin.Net.Client
{
	[HttpAccept("application/json")]
	[HttpBasicAuthorization("cp-api-username", "cp-api-password")]
	[HttpGET]
	[HttpPath("cp-api-base-uri", "/event/v1/cfc")]
	public class GetCFCDonationsOperation : CPAPIHttpOperation
	{
		[HttpResponseJsonBody]
		public CFCDonations ResponseBody;

		protected override void PerformOfflineAction(OfflineDatabase offlineDatabase, IOfflineDefinitionLoader offlineDefinitions)
		{
			CFCDonationData cfcData = offlineDatabase.Read<CFCDonationData>();
			long globalCfcTotal = LanGameServerHost.Address != null ? LanCfc.Total : GetOfflineCFCTotal();
			
			ResponseBody = new CFCDonations
			{
				cfcTotal = globalCfcTotal,
				contribution = cfcData.personalContribution
			};
		}

		private static long GetOfflineCFCTotal()
		{
			string value = PlayerPrefs.GetString(GetPlatformKey("ol.CFCDonationTotal.offline.device"), "0");
			return long.TryParse(value, out long total) ? Math.Max(0L, total) : 0L;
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
