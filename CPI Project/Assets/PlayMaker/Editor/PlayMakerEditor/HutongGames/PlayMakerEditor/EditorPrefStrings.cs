using System.Globalization;

namespace HutongGames.PlayMakerEditor
{
	public partial class EditorPrefStrings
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

		public static string BugReportWindow_UserEmail => GetString("BugReportWindow_UserEmail");

		public static string DrawPlaymakerGizmoInHierarchy => GetString("DrawPlaymakerGizmoInHierarchy");

		public static string FsmGraphView_LoadSettings_GraphView_ScrollX => GetString("FsmGraphView_LoadSettings_GraphView_ScrollX");

		public static string FsmGraphView_LoadView_GraphViewSelectedID => GetString("FsmGraphView_LoadView_GraphViewSelectedID");

		public static string FsmGraphView_SaveSettings_GraphView_ScrollY => GetString("FsmGraphView_SaveSettings_GraphView_ScrollY");

		public static string GraphViewScale => GetString("GraphViewScale");

		public static string InspectorMode => GetString("InspectorMode");

		public static string PlayMaker_SelectedState => GetString("PlayMaker_SelectedState");

		public static string PlaymakerVersion => GetString("PlaymakerVersion");

		public static string ShowStateLabelsInBuild => GetString("ShowStateLabelsInBuild");

		public static string ShowStateLabelsInGameView => GetString("ShowStateLabelsInGameView");

		public static string ShowUpgradeGuide => GetString("ShowUpgradeGuide");

		public static string ShowWelcomeScreen => GetString("ShowWelcomeScreen");

		public static string UserEmail => GetString("UserEmail");

		public static string GetString(string name)
		{
			Table.TryGetValue(name, out string value);
			return value;
		}
	}
}
