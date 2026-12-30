using ClubPenguin.Cinematography;
using ClubPenguin.Net;
using ClubPenguin.Puffles;
using Disney.Kelowna.Common.DataModel;
using System.Collections.Generic;
using UnityEngine;

namespace ClubPenguin
{
	public partial class PlayerNameController
	{
		private readonly Dictionary<PufflePet, PlayerNameTagAndRectTransform> puffleNameTags = new Dictionary<PufflePet, PlayerNameTagAndRectTransform>();

		private readonly List<PufflePet> removedPuffleNameTags = new List<PufflePet>();

		private void LateUpdate()
		{
			if (activePlayerNameTags == null || playerNameTagPool == null)
			{
				return;
			}
			List<PufflePet> pets = PufflePet.NamedPets;
			for (int i = 0; i < pets.Count; i++)
			{
				if (pets[i] != null && !puffleNameTags.ContainsKey(pets[i]))
				{
					addPuffleNameTag(pets[i]);
				}
			}
			foreach (KeyValuePair<PufflePet, PlayerNameTagAndRectTransform> puffleNameTag in puffleNameTags)
			{
				PufflePet pet = puffleNameTag.Key;
				PlayerNameTag nameTag = puffleNameTag.Value.PlayerNameTag;
				if (pet == null || nameTag == null || !pets.Contains(pet))
				{
					removedPuffleNameTags.Add(pet);
					continue;
				}
				nameTag.SetNameText(pet.DisplayName);
				PlayerNameTag.Type type = getPuffleNameTagType(pet);
				if (nameTag.CurrentType != type)
				{
					setPuffleNameTagType(pet, nameTag, type);
				}
				Transform target = pet.transform;
				if (nameTagsActive && pet.IsNameVisible && isWithinRange(target, maximumRange) && isWithinViewport(target.position))
				{
					if (!nameTag.IsActive)
					{
						nameTag.SetActive(true);
					}
					puffleNameTag.Value.RectTransform.anchoredPosition = getScreenPoint(target.position);
				}
				else if (nameTag.IsActive)
				{
					nameTag.SetActive(false);
				}
			}
			for (int i = 0; i < removedPuffleNameTags.Count; i++)
			{
				removePuffleNameTag(removedPuffleNameTags[i]);
			}
			removedPuffleNameTags.Clear();
		}

		private void addPuffleNameTag(PufflePet pet)
		{
			PlayerNameTag nameTag = getPlayerNameTagFromPool();
			if (nameTag == null)
			{
				return;
			}
			nameTag.HideStatusIcon();
			nameTag.SetNameText(pet.DisplayName);
			setPuffleNameTagType(pet, nameTag, getPuffleNameTagType(pet));
			nameTag.SetActive(false);
			puffleNameTags.Add(pet, new PlayerNameTagAndRectTransform(nameTag, nameTag.GetComponent<RectTransform>()));
		}

		private void removePuffleNameTag(PufflePet pet)
		{
			PlayerNameTagAndRectTransform puffleNameTag;
			if (!puffleNameTags.TryGetValue(pet, out puffleNameTag))
			{
				return;
			}
			puffleNameTags.Remove(pet);
			if (puffleNameTag.PlayerNameTag != null)
			{
				puffleNameTag.PlayerNameTag.SetActive(false);
				playerNameTagPool.Unspawn(puffleNameTag.PlayerNameTag.gameObject);
			}
		}

		private PlayerNameTag.Type getPuffleNameTagType(PufflePet pet)
		{
			DataEntityHandle owner = pet.OwnerHandle;
			if (owner.IsNull)
			{
				return PlayerNameTag.Type.RemotePlayer;
			}
			if (owner == dataEntityCollection.LocalPlayerHandle)
			{
				return PlayerNameTag.Type.LocalPlayer;
			}
			return dataEntityCollection.HasComponent<FriendData>(owner) ? PlayerNameTag.Type.Friend : PlayerNameTag.Type.RemotePlayer;
		}

		private void setPuffleNameTagType(PufflePet pet, PlayerNameTag nameTag, PlayerNameTag.Type type)
		{
			Transform container = type == PlayerNameTag.Type.LocalPlayer ? LocalPlayerContainer : (type == PlayerNameTag.Type.Friend ? FriendPlayersContainer : RemotePlayersContainer);
			nameTag.transform.SetParent(container, false);
			nameTag.transform.localScale = Vector3.one;
			nameTag.transform.localRotation = Quaternion.identity;
			nameTag.SetNameTagType(type);
			nameTag.Handle = pet.OwnerHandle;
			SessionIdData sessionIdData;
			if (!pet.OwnerHandle.IsNull && dataEntityCollection.TryGetComponent(pet.OwnerHandle, out sessionIdData))
			{
				Transform owner = getTransform(sessionIdData.SessionId);
				if (owner != null)
				{
					CameraCullingMaskHelper.SetLayerIncludingChildren(nameTag.transform, LayerMask.LayerToName(owner.gameObject.layer));
				}
			}
		}
	}
}
