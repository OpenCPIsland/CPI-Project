using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace Fabric
{
	[AutoStaticsCleanup]
	public partial class GetFabricManager
	{
		private static FabricManager fabricManager;

		public static FabricManager Instance()
		{
			if (fabricManager != null)
			{
				return fabricManager;
			}
			if (FabricManager.Instance != null)
			{
				fabricManager = FabricManager.Instance;
			}
			else
			{
				fabricManager = Object.FindAnyObjectByType<FabricManager>();
			}
			return fabricManager;
		}
	}
}
