using System.Globalization;

namespace HutongGames.PlayMakerEditor
{
	public partial class CommandEvents
	{
		private static CultureInfo resourceCulture;

		public static CultureInfo Culture
		{
			get
			{
				return resourceCulture;
			}
			set
			{
				resourceCulture = value;
			}
		}

		public static string AddFsmComponent => GetString("AddFsmComponent");

		public static string Command_Make_Prefab_Instance => GetString("Command_Make_Prefab_Instance");

		public static string OpenAboutWindow => GetString("OpenAboutWindow");

		public static string OpenActionWindow => GetString("OpenActionWindow");

		public static string OpenErrorWindow => GetString("OpenErrorWindow");

		public static string OpenFsmLogWindow => GetString("OpenFsmLogWindow");

		public static string OpenFsmSelectorWindow => GetString("OpenFsmSelectorWindow");

		public static string OpenFsmTemplateWindow => GetString("OpenFsmTemplateWindow");

		public static string OpenGlobalEventsWindow => GetString("OpenGlobalEventsWindow");

		public static string OpenGlobalVariablesWindow => GetString("OpenGlobalVariablesWindow");

		public static string OpenReportWindow => GetString("OpenReportWindow");

		public static string OpenStateSelectorWindow => GetString("OpenStateSelectorWindow");

		public static string OpenToolWindow => GetString("OpenToolWindow");

		public static string OpenWelcomeWindow => GetString("OpenWelcomeWindow");

		public static string GetString(string name)
		{
			Table.TryGetValue(name, out string value);
			return value;
		}
	}
}
