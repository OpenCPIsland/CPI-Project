using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace Fabric
{
	[AutoStaticsCleanup]
	public partial class GetDynamicMixer
	{
		private static DynamicMixer dynamicMixer;

		public static DynamicMixer Instance()
		{
			if (dynamicMixer != null)
			{
				return dynamicMixer;
			}
			dynamicMixer = Object.FindAnyObjectByType<DynamicMixer>();
			return dynamicMixer;
		}
	}
}
