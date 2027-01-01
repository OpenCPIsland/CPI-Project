using ClubPenguin.Core;
using ClubPenguin.Net;
using ClubPenguin.Net.Domain;
using Disney.Kelowna.Common;
using Disney.Kelowna.Common.DataModel;
using Disney.LaunchPadFramework;
using Disney.MobileNetwork;
using UnityEngine;

namespace ClubPenguin.Puffles
{
	public class LocalPlayerPuffles : MonoBehaviour
	{
		private EventChannel eventChannel;

		private string sentPuffleId;

		private string sentPuffleName;

		private string sentPuffleOutfit;

		private void Start()
		{
			eventChannel = new EventChannel(Service.Get<EventDispatcher>());
			eventChannel.AddListener<PlayerStateServiceEvents.PuffleInventoryReceived>(onInventoryReceived);
			eventChannel.AddListener<PlayerStateServiceEvents.PufflePurchased>(onPufflePurchased);
			Service.Get<INetworkServicesManager>().PlayerStateService.GetPuffleInventory();
		}

		private void OnDestroy()
		{
			if (eventChannel != null)
			{
				eventChannel.RemoveAllListeners();
			}
		}

		private bool onInventoryReceived(PlayerStateServiceEvents.PuffleInventoryReceived evt)
		{
			AvatarDetailsData details;
			CPDataEntityCollection dataEntityCollection = Service.Get<CPDataEntityCollection>();
			if (!dataEntityCollection.TryGetComponent(dataEntityCollection.LocalPlayerHandle, out details))
			{
				return false;
			}
			OwnedPuffle equipped = getEquippedPuffle(evt.Inventory);
			string puffleId = equipped != null ? equipped.puffleId : null;
			string puffleName = equipped != null && !string.IsNullOrEmpty(equipped.name) ? equipped.name : null;
			string puffleOutfit = !string.IsNullOrEmpty(evt.Inventory.equippedOutfit) ? evt.Inventory.equippedOutfit : null;
			details.PuffleName = puffleName;
			details.PuffleOutfit = puffleOutfit;
			details.PuffleId = puffleId;
			if (sentPuffleId != puffleId)
			{
				sentPuffleId = puffleId;
				Service.Get<INetworkServicesManager>().PlayerStateService.SetPuffle(puffleId);
			}
			if (sentPuffleName != puffleName)
			{
				sentPuffleName = puffleName;
				Service.Get<INetworkServicesManager>().PlayerStateService.SetPuffleName(puffleName);
			}
			if (sentPuffleOutfit != puffleOutfit)
			{
				sentPuffleOutfit = puffleOutfit;
				Service.Get<INetworkServicesManager>().PlayerStateService.SetPuffleOutfit(puffleOutfit);
			}
			return false;
		}

		private bool onPufflePurchased(PlayerStateServiceEvents.PufflePurchased evt)
		{
			CoinsData coinsData;
			CPDataEntityCollection dataEntityCollection = Service.Get<CPDataEntityCollection>();
			if (dataEntityCollection.TryGetComponent(dataEntityCollection.LocalPlayerHandle, out coinsData) && coinsData.Coins > evt.Purchase.newCoinTotal)
			{
				coinsData.RemoveCoins(coinsData.Coins - evt.Purchase.newCoinTotal);
			}
			return false;
		}

		private static OwnedPuffle getEquippedPuffle(PuffleInventory inventory)
		{
			for (int i = 0; i < inventory.puffles.Count; i++)
			{
				if (inventory.puffles[i].id == inventory.equippedId)
				{
					return inventory.puffles[i];
				}
			}
			return null;
		}
	}
}
