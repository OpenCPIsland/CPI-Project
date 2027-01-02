using ClubPenguin.Core;
using ClubPenguin.Puffles;
using Disney.Kelowna.Common.DataModel;
using Disney.MobileNetwork;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ClubPenguin
{
	public sealed class PuffleAvatar : MonoBehaviour
	{
		[NoAutoStaticsCleanup]
		private static readonly List<PuffleAvatar> avatars = new List<PuffleAvatar>();

		private static DataEntityHandle roamingOwner = DataEntityHandle.NullHandle;
		private CPDataEntityCollection dataEntityCollection;

		private DataEntityHandle handle;

		private AvatarDetailsData avatarDetailsData;

		private PufflePet pet;

		public static void Attach(GameObject avatar, DataEntityHandle handle)
		{
			PuffleAvatar puffleAvatar = avatar.GetComponent<PuffleAvatar>();
			if (puffleAvatar == null)
			{
				puffleAvatar = avatar.AddComponent<PuffleAvatar>();
			}
			puffleAvatar.initialize(handle);
		}

		public static void SetRoamingOwner(DataEntityHandle owner)
		{
			if (roamingOwner == owner)
			{
				return;
			}
			roamingOwner = owner;
			for (int i = 0; i < avatars.Count; i++)
			{
				if (avatars[i].avatarDetailsData != null)
				{
					avatars[i].onPlayerPuffleChanged(avatars[i].avatarDetailsData.PuffleId);
				}
			}
		}

		private void initialize(DataEntityHandle playerHandle)
		{
			unbind();
			removePet();
			dataEntityCollection = Service.Get<CPDataEntityCollection>();
			handle = playerHandle;
			if (!avatars.Contains(this))
			{
				avatars.Add(this);
			}
			AvatarDetailsData component;
			if (dataEntityCollection.TryGetComponent(handle, out component))
			{
				bindToAvatarDetails(component);
			}
			else
			{
				dataEntityCollection.EventDispatcher.AddListener<DataEntityEvents.ComponentAddedEvent<AvatarDetailsData>>(onAvatarDetailsDataAdded);
			}
		}

		private void OnDestroy()
		{
			avatars.Remove(this);
			unbind();
			removePet();
		}

		private void unbind()
		{
			if (dataEntityCollection != null)
			{
				dataEntityCollection.EventDispatcher.RemoveListener<DataEntityEvents.ComponentAddedEvent<AvatarDetailsData>>(onAvatarDetailsDataAdded);
			}
			if (avatarDetailsData != null)
			{
				avatarDetailsData.PlayerPuffleChanged -= onPlayerPuffleChanged;
				avatarDetailsData.PlayerPuffleNameChanged -= onPlayerPuffleNameChanged;
				avatarDetailsData.PlayerPuffleOutfitChanged -= onPlayerPuffleOutfitChanged;
				avatarDetailsData = null;
			}
		}

		private bool onAvatarDetailsDataAdded(DataEntityEvents.ComponentAddedEvent<AvatarDetailsData> evt)
		{
			if (evt.Handle == handle)
			{
				dataEntityCollection.EventDispatcher.RemoveListener<DataEntityEvents.ComponentAddedEvent<AvatarDetailsData>>(onAvatarDetailsDataAdded);
				bindToAvatarDetails(evt.Component);
			}
			return false;
		}

		private void bindToAvatarDetails(AvatarDetailsData component)
		{
			avatarDetailsData = component;
			avatarDetailsData.PlayerPuffleChanged += onPlayerPuffleChanged;
			avatarDetailsData.PlayerPuffleNameChanged += onPlayerPuffleNameChanged;
			avatarDetailsData.PlayerPuffleOutfitChanged += onPlayerPuffleOutfitChanged;
			onPlayerPuffleChanged(avatarDetailsData.PuffleId);
		}

		private void onPlayerPuffleChanged(string puffleId)
		{
			removePet();
			if (!roamingOwner.IsNull && handle == roamingOwner)
			{
				return;
			}
			PuffleDefinition puffle = PuffleCatalog.Instance.Find(puffleId);
			if (puffle != null)
			{
				pet = Instantiate(puffle.Prefab);
				SceneManager.MoveGameObjectToScene(pet.gameObject, gameObject.scene);
				pet.Follow(gameObject, handle == dataEntityCollection.LocalPlayerHandle);
				pet.SetName(avatarDetailsData.PuffleName, handle);
				pet.SetOutfit(avatarDetailsData.PuffleOutfit);
			}
		}

		private void onPlayerPuffleOutfitChanged(string puffleOutfit)
		{
			if (pet != null)
			{
				pet.SetOutfit(puffleOutfit);
			}
		}

		private void onPlayerPuffleNameChanged(string puffleName)
		{
			if (pet != null)
			{
				pet.SetName(puffleName, handle);
			}
		}

		private void removePet()
		{
			if (pet != null)
			{
				Destroy(pet.gameObject);
				pet = null;
			}
		}
	}
}
