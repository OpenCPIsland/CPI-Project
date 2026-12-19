using Unity.Scripting.LifecycleManagement;

namespace DevonLocalization.Core
{
	[AutoStaticsCleanup]
	public partial class LocalizationPlatform
	{
		[NoAutoStaticsCleanup]
		private static string[] PLATFORMS = new string[4]
		{
			"Global",
			"android",
			"ios",
			"none"
		};

		public static string GetPlatformString(Platform platformEnum)
		{
			return PLATFORMS[(int)platformEnum];
		}
	}
}
