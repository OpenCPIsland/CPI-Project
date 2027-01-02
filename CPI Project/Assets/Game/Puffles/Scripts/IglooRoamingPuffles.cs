using ClubPenguin.Core;
using ClubPenguin.Igloo;
using ClubPenguin.Net;
using ClubPenguin.Net.Domain;
using Disney.Kelowna.Common.DataModel;
using Disney.Kelowna.Common;
using Disney.LaunchPadFramework;
using Disney.MobileNetwork;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ClubPenguin.Puffles
{
	public class IglooRoamingPuffles : MonoBehaviour
	{
		private const string ACTIVE_SCENE_DATA = "ActiveSceneData";

		private const float SPAWN_RADIUS = 10f;

		private const float OWNER_CHECK_SECONDS = 1f;

		private readonly Dictionary<string, PufflePet> pets = new Dictionary<string, PufflePet>();

		private CPDataEntityCollection dataEntityCollection;

		private EventChannel eventChannel;

		private DataEventListener ownerListener;

		private DataEventListener stateListener;

		private SceneStateData stateData;

		private SceneOwnerData owner;

		private bool enabledForIgloo;

		private PuffleInventory ownInventory;

		private List<OwnedPuffle> roamingPuffles = new List<OwnedPuffle>();

		private Vector3 home;

		private bool showing;

		private DataEntityHandle ownerHandle = DataEntityHandle.NullHandle;

		private float nextOwnerCheck;

		private void Start()
		{
			dataEntityCollection = Service.Get<CPDataEntityCollection>();
			eventChannel = new EventChannel(Service.Get<EventDispatcher>());
			eventChannel.AddListener<PlayerStateServiceEvents.PuffleRoamingReceived>(onRoamingReceived);
			eventChannel.AddListener<PlayerStateServiceEvents.PuffleInventoryReceived>(onInventoryReceived);
			eventChannel.AddListener<PlayerStateServiceEvents.PufflePurchased>(onPufflePurchased);
			DataEntityHandle handle = dataEntityCollection.FindEntityByName(ACTIVE_SCENE_DATA);
			if (handle.IsNull)
			{
				handle = dataEntityCollection.AddEntity(ACTIVE_SCENE_DATA);
			}
			ownerListener = dataEntityCollection.When<SceneOwnerData>(handle, onOwnerData);
			stateListener = dataEntityCollection.Whenever<SceneStateData>(handle, onStateAdded, onStateRemoved);
		}

		private void OnDestroy()
		{
			if (eventChannel != null)
			{
				eventChannel.RemoveAllListeners();
			}
			if (ownerListener != null)
			{
				ownerListener.StopListening();
			}
			if (stateListener != null)
			{
				stateListener.StopListening();
			}
			onStateRemoved(stateData);
			removeAll();
		}

		private void Update()
		{
			if (!showing || Time.time < nextOwnerCheck)
			{
				return;
			}
			nextOwnerCheck = Time.time + OWNER_CHECK_SECONDS;
			if (getOwnerHandle() != ownerHandle)
			{
				refresh();
			}
		}

		private void onOwnerData(SceneOwnerData ownerData)
		{
			owner = ownerData;
			IPlayerStateService playerStateService = Service.Get<INetworkServicesManager>().PlayerStateService;
			if (owner.IsOwner)
			{
				playerStateService.GetPuffleRoaming();
				playerStateService.GetPuffleInventory();
			}
			else if (!string.IsNullOrEmpty(owner.Name))
			{
				playerStateService.GetOwnerRoamingPuffles(owner.Name);
			}
		}

		private void onStateAdded(SceneStateData data)
		{
			onStateRemoved(stateData);
			stateData = data;
			stateData.OnStateChanged += onStateChanged;
			refresh();
		}

		private void onStateRemoved(SceneStateData data)
		{
			if (data != null && data == stateData)
			{
				stateData.OnStateChanged -= onStateChanged;
				stateData = null;
			}
		}

		private void onStateChanged(SceneStateData.SceneState state)
		{
			refresh(state);
		}

		private bool onRoamingReceived(PlayerStateServiceEvents.PuffleRoamingReceived evt)
		{
			if (owner == null)
			{
				return false;
			}
			if (owner.IsOwner && evt.OwnerName == null)
			{
				enabledForIgloo = evt.Roaming.enabled;
				refresh();
			}
			else if (!owner.IsOwner && evt.OwnerName == owner.Name)
			{
				enabledForIgloo = evt.Roaming.enabled;
				roamingPuffles = evt.Roaming.puffles ?? new List<OwnedPuffle>();
				refresh();
			}
			return false;
		}

		private bool onInventoryReceived(PlayerStateServiceEvents.PuffleInventoryReceived evt)
		{
			setOwnInventory(evt.Inventory);
			return false;
		}

		private bool onPufflePurchased(PlayerStateServiceEvents.PufflePurchased evt)
		{
			setOwnInventory(evt.Purchase.inventory);
			return false;
		}

		private void setOwnInventory(PuffleInventory inventory)
		{
			if (owner == null || !owner.IsOwner || inventory == null || inventory.puffles == null)
			{
				return;
			}
			ownInventory = inventory;
			roamingPuffles = new List<OwnedPuffle>(inventory.puffles);
			refresh();
		}

		private void refresh()
		{
			refresh(stateData != null ? stateData.State : SceneStateData.SceneState.Play);
		}

		private void refresh(SceneStateData.SceneState state)
		{
			bool show = owner != null && enabledForIgloo && (state == SceneStateData.SceneState.Play || state == SceneStateData.SceneState.Preview);
			if (!show || (owner.IsOwner && ownInventory == null))
			{
				removeAll();
				return;
			}
			showing = true;
			ownerHandle = getOwnerHandle();
			PuffleAvatar.SetRoamingOwner(ownerHandle);
			if (pets.Count == 0)
			{
				home = transform.position;
			}
			HashSet<string> keep = new HashSet<string>();
			for (int i = 0; i < roamingPuffles.Count; i++)
			{
				OwnedPuffle owned = roamingPuffles[i];
				PuffleDefinition puffle = PuffleCatalog.Instance.Find(owned.puffleId);
				if (puffle == null || string.IsNullOrEmpty(owned.id))
				{
					continue;
				}
				keep.Add(owned.id);
				PufflePet pet;
				if (!pets.TryGetValue(owned.id, out pet) || pet == null)
				{
					pet = Instantiate(puffle.Prefab);
					SceneManager.MoveGameObjectToScene(pet.gameObject, gameObject.scene);
					pet.Roam(home, SPAWN_RADIUS, owner.IsOwner ? transform : null);
					pets[owned.id] = pet;
				}
				pet.SetName(owned.name, ownerHandle);
				pet.SetOutfit(owned.outfit);
			}
			List<string> removed = new List<string>();
			foreach (KeyValuePair<string, PufflePet> entry in pets)
			{
				if (!keep.Contains(entry.Key))
				{
					removed.Add(entry.Key);
				}
			}
			for (int i = 0; i < removed.Count; i++)
			{
				removePet(removed[i]);
			}
		}

		private DataEntityHandle getOwnerHandle()
		{
			if (owner.IsOwner)
			{
				return dataEntityCollection.LocalPlayerHandle;
			}
			DataEntityHandle handle;
			if (dataEntityCollection.TryFindEntity<DisplayNameData, string>(owner.Name, out handle))
			{
				return handle;
			}
			return DataEntityHandle.NullHandle;
		}

		private void removePet(string id)
		{
			PufflePet pet;
			if (pets.TryGetValue(id, out pet))
			{
				pets.Remove(id);
				if (pet != null)
				{
					Destroy(pet.gameObject);
				}
			}
		}

		private void removeAll()
		{
			if (showing)
			{
				showing = false;
				ownerHandle = DataEntityHandle.NullHandle;
				PuffleAvatar.SetRoamingOwner(DataEntityHandle.NullHandle);
			}
			foreach (PufflePet pet in pets.Values)
			{
				if (pet != null)
				{
					Destroy(pet.gameObject);
				}
			}
			pets.Clear();
		}
	}
}
