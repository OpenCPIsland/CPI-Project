using ClubPenguin.Net;
using Disney.Kelowna.Common.DataModel;

namespace ClubPenguin
{
	public partial class NetworkController
	{
		protected bool OnPlayerPuffleChanged(PlayerStateServiceEvents.PlayerPuffleChanged evt)
		{
			DataEntityHandle dataEntityHandle = (!isLocalPlayer(evt.SessionId)) ? dataEntityCollection.FindEntity<SessionIdData, long>(evt.SessionId) : dataEntityCollection.LocalPlayerHandle;
			if (!dataEntityHandle.IsNull)
			{
				AvatarDetailsData component;
				if (!dataEntityCollection.TryGetComponent(dataEntityHandle, out component))
				{
					component = dataEntityCollection.AddComponent<AvatarDetailsData>(dataEntityHandle);
				}
				component.PuffleName = evt.PuffleName;
				component.PuffleOutfit = evt.PuffleOutfit;
				component.PuffleId = evt.PuffleId;
			}
			return false;
		}
	}
}
