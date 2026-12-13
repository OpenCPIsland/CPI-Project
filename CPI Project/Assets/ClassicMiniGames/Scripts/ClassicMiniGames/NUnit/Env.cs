using System;
using Unity.Scripting.LifecycleManagement;

namespace NUnit
{
	[NoAutoStaticsCleanup]
	public class Env
	{
		public static readonly string NewLine = Environment.NewLine;

		public static string DocumentFolder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
	}
}
