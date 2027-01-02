using ClubPenguin.Net.Client.Mappers;
using ClubPenguin.Net.Domain;
using ClubPenguin.Net.Offline;
using hg.ApiWebKit.core.attributes;
using hg.ApiWebKit.mappers;
using System.Collections.Generic;

namespace ClubPenguin.Net.Client
{
	[HttpBasicAuthorization("cp-api-username", "cp-api-password")]
	[HttpAccept("application/json")]
	[HttpGET]
	[HttpPath("cp-api-base-uri", "/puffle/v1/roaming/{$ownerName}")]
	public class GetOwnerRoamingPufflesOperation : CPAPIHttpOperation
	{
		[HttpUriSegment("ownerName")]
		public string OwnerName;

		[HttpResponseJsonBody]
		public PuffleRoaming ResponseBody;

		public GetOwnerRoamingPufflesOperation(string ownerName)
		{
			OwnerName = ownerName;
		}

		protected override void PerformOfflineAction(OfflineDatabase offlineDatabase, IOfflineDefinitionLoader offlineDefinitions)
		{
			ResponseBody = (LanDirectory.Active ? LanDirectory.RoamingPuffles(OwnerName) : null) ?? new PuffleRoaming
			{
				enabled = false,
				puffles = new List<OwnedPuffle>()
			};
		}
	}
}
