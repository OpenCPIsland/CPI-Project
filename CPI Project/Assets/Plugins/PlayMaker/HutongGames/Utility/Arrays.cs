using Unity.Scripting.LifecycleManagement;

namespace HutongGames.Utility
{
	[NoAutoStaticsCleanup]
	public static class Arrays<T>
	{
		public static readonly T[] Empty = new T[0];
	}
}
