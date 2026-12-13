using Unity.Scripting.LifecycleManagement;

namespace Tweaker.Core
{
	[NoAutoStaticsCleanup]
	public class AutoInvokableBase
	{
		public static IInvokableManager Manager
		{
			get;
			set;
		}
	}
}
