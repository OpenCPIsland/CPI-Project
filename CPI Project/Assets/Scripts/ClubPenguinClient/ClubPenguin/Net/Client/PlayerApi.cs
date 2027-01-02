using ClubPenguin.Net.Client.Operations;
using ClubPenguin.Net.Domain;
using System.Collections.Generic;

namespace ClubPenguin.Net.Client
{
	public class PlayerApi
	{
		private ClubPenguinClient clubPenguinClient;

		public PlayerApi(ClubPenguinClient clubPenguinClient)
		{
			this.clubPenguinClient = clubPenguinClient;
		}

		public APICall<SetOutfitOperation> SetOutfit(PlayerOutfit outfit)
		{
			SetOutfitOperation operation = new SetOutfitOperation(outfit);
			return new APICall<SetOutfitOperation>(clubPenguinClient, operation);
		}

		public APICall<UploadAvatarImageOperation> UploadAvatarImage(AvatarImageUpload image)
		{
			UploadAvatarImageOperation operation = new UploadAvatarImageOperation(image);
			return new APICall<UploadAvatarImageOperation>(clubPenguinClient, operation);
		}

		public APICall<SetProfileOperation> SetProfile(Profile profile)
		{
			SetProfileOperation operation = new SetProfileOperation(profile);
			return new APICall<SetProfileOperation>(clubPenguinClient, operation);
		}

		public APICall<GetLocalPlayerDataOperation> GetLocalPlayerData()
		{
			GetLocalPlayerDataOperation operation = new GetLocalPlayerDataOperation();
			return new APICall<GetLocalPlayerDataOperation>(clubPenguinClient, operation);
		}

		public APICall<GetOtherPlayerDataBySwidOperation> GetOtherPlayerDataBySwid(string swid)
		{
			GetOtherPlayerDataBySwidOperation operation = new GetOtherPlayerDataBySwidOperation(swid);
			return new APICall<GetOtherPlayerDataBySwidOperation>(clubPenguinClient, operation);
		}

		public APICall<GetOtherPlayerDataBySwidsOperation> GetOtherPlayerDataBySwids(IList<string> swids)
		{
			GetOtherPlayerDataBySwidsOperation operation = new GetOtherPlayerDataBySwidsOperation(swids);
			return new APICall<GetOtherPlayerDataBySwidsOperation>(clubPenguinClient, operation);
		}

		public APICall<GetOtherPlayerDataByDisplayNameOperation> GetOtherPlayerDataByDisplayName(string displayName)
		{
			GetOtherPlayerDataByDisplayNameOperation operation = new GetOtherPlayerDataByDisplayNameOperation(displayName);
			return new APICall<GetOtherPlayerDataByDisplayNameOperation>(clubPenguinClient, operation);
		}

		public APICall<GetOtherPlayerDataByDisplayNamesOperation> GetOtherPlayerDataByDisplayNames(IList<string> displayNames)
		{
			GetOtherPlayerDataByDisplayNamesOperation operation = new GetOtherPlayerDataByDisplayNamesOperation(displayNames);
			return new APICall<GetOtherPlayerDataByDisplayNamesOperation>(clubPenguinClient, operation);
		}

		public APICall<GetOtherPlayerDataBySessionIdOperation> GetOtherPlayerDataBySessionId(long sessionId)
		{
			GetOtherPlayerDataBySessionIdOperation operation = new GetOtherPlayerDataBySessionIdOperation(sessionId);
			return new APICall<GetOtherPlayerDataBySessionIdOperation>(clubPenguinClient, operation);
		}

		public APICall<GetOnlinePlayersBySwidsOperation> GetOnlinePlayersBySwids(IList<string> swids)
		{
			GetOnlinePlayersBySwidsOperation operation = new GetOnlinePlayersBySwidsOperation(swids);
			return new APICall<GetOnlinePlayersBySwidsOperation>(clubPenguinClient, operation);
		}

		public APICall<MigrateLegacyAccountOperation> MigrateLegacyAccount(CPIDCredentials cpidCreds)
		{
			MigrateLegacyAccountOperation operation = new MigrateLegacyAccountOperation(cpidCreds);
			return new APICall<MigrateLegacyAccountOperation>(clubPenguinClient, operation);
		}

		public APICall<GetPreregistrationDataOperation> GetPreregistrationData()
		{
			GetPreregistrationDataOperation operation = new GetPreregistrationDataOperation();
			return new APICall<GetPreregistrationDataOperation>(clubPenguinClient, operation);
		}

		public APICall<PreregisterOperation> Preregister(string clientId)
		{
			PreregisterOperation operation = new PreregisterOperation(clientId);
			return new APICall<PreregisterOperation>(clubPenguinClient, operation);
		}

		public APICall<SetReferralOperation> SetReferral(string referrerDisplayName)
		{
			SetReferralOperation operation = new SetReferralOperation(referrerDisplayName);
			return new APICall<SetReferralOperation>(clubPenguinClient, operation);
		}

		public APICall<SetPlaytimeOperation> SetPlaytime(long totalSeconds)
		{
			SetPlaytimeOperation operation = new SetPlaytimeOperation(totalSeconds);
			return new APICall<SetPlaytimeOperation>(clubPenguinClient, operation);
		}

		public APICall<GetPuffleInventoryOperation> GetPuffleInventory()
		{
			GetPuffleInventoryOperation operation = new GetPuffleInventoryOperation();
			return new APICall<GetPuffleInventoryOperation>(clubPenguinClient, operation);
		}

		public APICall<PurchasePuffleOperation> PurchasePuffle(string puffleId, string name, int cost, int maxOwned)
		{
			PurchasePuffleOperation operation = new PurchasePuffleOperation(puffleId, name, cost, maxOwned);
			return new APICall<PurchasePuffleOperation>(clubPenguinClient, operation);
		}

		public APICall<RenamePuffleOperation> RenamePuffle(string id, string name)
		{
			RenamePuffleOperation operation = new RenamePuffleOperation(id, name);
			return new APICall<RenamePuffleOperation>(clubPenguinClient, operation);
		}

		public APICall<FreePuffleOperation> FreePuffle(string id)
		{
			FreePuffleOperation operation = new FreePuffleOperation(id);
			return new APICall<FreePuffleOperation>(clubPenguinClient, operation);
		}

		public APICall<GetPuffleRoamingOperation> GetPuffleRoaming()
		{
			GetPuffleRoamingOperation operation = new GetPuffleRoamingOperation();
			return new APICall<GetPuffleRoamingOperation>(clubPenguinClient, operation);
		}

		public APICall<SetPuffleRoamingOperation> SetPuffleRoaming(bool enabled)
		{
			SetPuffleRoamingOperation operation = new SetPuffleRoamingOperation(enabled);
			return new APICall<SetPuffleRoamingOperation>(clubPenguinClient, operation);
		}

		public APICall<GetOwnerRoamingPufflesOperation> GetOwnerRoamingPuffles(string ownerName)
		{
			GetOwnerRoamingPufflesOperation operation = new GetOwnerRoamingPufflesOperation(ownerName);
			return new APICall<GetOwnerRoamingPufflesOperation>(clubPenguinClient, operation);
		}

		public APICall<EquipPuffleOperation> EquipPuffle(string id)
		{
			EquipPuffleOperation operation = new EquipPuffleOperation(id);
			return new APICall<EquipPuffleOperation>(clubPenguinClient, operation);
		}

		public APICall<EquipPuffleOutfitOperation> EquipPuffleOutfit(string outfit)
		{
			EquipPuffleOutfitOperation operation = new EquipPuffleOutfitOperation(outfit);
			return new APICall<EquipPuffleOutfitOperation>(clubPenguinClient, operation);
		}
	}
}
