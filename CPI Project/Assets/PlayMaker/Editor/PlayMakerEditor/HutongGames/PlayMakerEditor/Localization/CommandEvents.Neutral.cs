using System.Collections.Generic;

namespace HutongGames.PlayMakerEditor
{
	public partial class CommandEvents
	{
		private static readonly Dictionary<string, string> Table = new Dictionary<string, string>
		{
			{ "OpenStateSelectorWindow", "OpenStateSelectorWindow" },
			{ "OpenWelcomeWindow", "OpenWelcomeWindow" },
			{ "OpenAboutWindow", "OpenAboutWindow" },
			{ "OpenToolWindow", "OpenToolWindow" },
			{ "AddFsmComponent", "AddFsmComponent" },
			{ "OpenErrorWindow", "OpenErrorWindow" },
			{ "OpenFsmTemplateWindow", "OpenFsmTemplateWindow" },
			{ "OpenFsmSelectorWindow", "OpenFsmSelectorWindow" },
			{ "OpenGlobalEventsWindow", "OpenGlobalEventsWindow" },
			{ "Command_Make_Prefab_Instance", "Make Prefab Instance" },
			{ "OpenGlobalVariablesWindow", "OpenGlobalVariablesWindow" },
			{ "OpenReportWindow", "OpenReportWindow" },
			{ "OpenActionWindow", "OpenActionWindow" },
			{ "OpenFsmLogWindow", "OpenFsmLogWindow" },
		};
	}
}
