using System.Collections;
using DevonLocalization.Core;
using Disney.Kelowna.Common;
using Disney.LaunchPadFramework;
using Disney.MobileNetwork;
using UnityEngine;
using UnityEngine.Networking;

namespace ClubPenguin.Launcher
{
	[RequireComponent(typeof(CheckInternetConnectionAction))]
	[RequireComponent(typeof(InitContentSystemAction))]
	[RequireComponent(typeof(InitInstallerManifestServiceAction))]
	[RequireComponent(typeof(InitAnalyticsAction))]
	[RequireComponent(typeof(InitLocalizerSetupAction))]
	public class InitLauncherCardsAction : InitActionComponent
	{
		public LauncherCards LauncherCards;

		public override bool HasSecondPass
		{
			get
			{
				return false;
			}
		}

		public override bool HasCompletedPass
		{
			get
			{
				return false;
			}
		}

		public override IEnumerator PerformFirstPass()
		{
			//string url = string.Format("{0}/{1}?lang={2}", ConfigHelper.GetEnvironmentProperty<string>("CPAPIServicehost"), "wp-json/snowflake/v1/cards", LocalizationLanguage.GetISOLanguageString(Service.Get<Localizer>().Language));
			//using (UnityWebRequest request = UnityWebRequest.Get(url))
			//{
			//	yield return request.SendWebRequest();
			//	if (request.result != UnityWebRequest.Result.Success)
			//	{
			//		throw new System.InvalidOperationException("Unable to load launcher cards: " + request.error);
			//	}
			//	CardsResponse cardsResponse = Service.Get<JsonService>().Deserialize<CardsResponse>(request.downloadHandler.text);
			//	LauncherCards.InitializeCards(cardsResponse);
			//}
			yield break;
		}
	}
}
