using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

namespace HutongGames.Utility
{
	[AutoStaticsCleanup]
	public static partial class Lists<T>
	{
		[NoAutoStaticsCleanup]
		public static readonly List<T> Empty = new List<T>();
	}
}
