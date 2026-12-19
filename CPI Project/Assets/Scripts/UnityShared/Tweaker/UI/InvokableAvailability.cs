using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

namespace Tweaker.UI
{
	[AutoStaticsCleanup]
	public static partial class InvokableAvailability
	{
		public static readonly Dictionary<string, Func<bool>> Blocked = new Dictionary<string, Func<bool>>();

		public static bool IsBlocked(string name)
		{
			Func<bool> check;
			if (name == null || !Blocked.TryGetValue(name, out check) || check == null)
			{
				return false;
			}
			try
			{
				return check();
			}
			catch (Exception)
			{
				return false;
			}
		}
	}
}
