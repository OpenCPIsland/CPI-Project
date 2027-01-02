using ClubPenguin.Net.Domain;
using System.Collections.Generic;

namespace ClubPenguin.Net
{
	public interface IPlayerStateService : INetworkService
	{
		string GetAccessToken();

		void SetAccessToken(string accessToken);

		void SetSWID(string swid);

		void SetOutfit(PlayerOutfit outfit);

		void SetPuffle(string puffleId);

		void SetPuffleName(string puffleName);

		void SetPuffleOutfit(string outfitId);

		void GetPuffleInventory();

		void PurchasePuffle(string puffleId, string name, int cost, int maxOwned);

		void RenamePuffle(string id, string name);

		void FreePuffle(string id);

		void EquipPuffle(string id);

		void EquipPuffleOutfit(string outfitId);

		void GetPuffleRoaming();

		void SetPuffleRoaming(bool enabled);

		void GetOwnerRoamingPuffles(string ownerName);

		void SetProfile(Profile profile);

		void UploadAvatarImage(byte[] png, byte[] thumbnail, System.Action<bool> onComplete);

		void SetLocomotionState(LocomotionState state);

		void GetLocalPlayerData(IBaseNetworkErrorHandler errorHandler);

		void GetOtherPlayerDataBySwid(string swid);

		void GetOtherPlayerDataBySwids(IList<string> swids);

		void GetOtherPlayerDataByDisplayName(string displayName);

		void GetOtherPlayerDataByDisplayNames(IList<string> displayNames);

		void GetOtherPlayerDataBySessionId(long sessionId);

		void GetOnlinePlayersBySwids(IList<string> swids);

		void EquipDispensable(int id);

		void EquipDurable(int propId);

		void DequipHeldObject();

		void MigrateLegacy(CPIDCredentials cpidCreds);

		void SelectTube(int id);

		void SetReferral(string referrer);

		void SetPlaytime(long totalSeconds, System.Action<long> onComplete);

		void SetAirBubble(float value, int diveState);

		void RemoveAirBubble();

		void SetAwayFromKeyboard(int value);

		void SetTemporaryHeadStatus(int value);
	}
}
