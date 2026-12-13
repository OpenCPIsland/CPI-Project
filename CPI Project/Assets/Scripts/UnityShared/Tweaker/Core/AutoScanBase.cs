using Tweaker.AssemblyScanner;
using Unity.Scripting.LifecycleManagement;

namespace Tweaker.Core
{
	[NoAutoStaticsCleanup]
	public class AutoScanBase
	{
		public static IScanner Scanner
		{
			get;
			set;
		}
	}
}
