using System;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace Fabric
{
	[AutoStaticsCleanup]
	public partial class Generic
	{
		[NoAutoStaticsCleanup]
		public static System.Random _random = new System.Random();

		public static void SetGameObjectActive(GameObject gameObject, bool active)
		{
			gameObject.SetActive(active);
		}
	}
}
