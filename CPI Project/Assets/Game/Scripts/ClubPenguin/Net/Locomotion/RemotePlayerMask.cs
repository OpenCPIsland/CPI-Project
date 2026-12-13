using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace ClubPenguin.Net.Locomotion
{
	[NoAutoStaticsCleanup]
	internal static class RemotePlayerMask
	{
		public static int remotePlayerLayerMask = LayerMask.NameToLayer("RemotePlayer");
	}
}
