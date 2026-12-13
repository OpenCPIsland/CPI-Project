using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

namespace ClubPenguin
{
	[AutoStaticsCleanup]
	public static partial class LodConstants
	{
		public static List<string> LodNames = new List<string>(new string[4]
		{
			"0LOD",
			"1LOD",
			"2LOD",
			"3LOD"
		});
	}
}
