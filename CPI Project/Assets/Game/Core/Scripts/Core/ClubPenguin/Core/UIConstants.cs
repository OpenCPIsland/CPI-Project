using Unity.Scripting.LifecycleManagement;

namespace ClubPenguin.Core
{
	public static class UIConstants
	{
		[NoAutoStaticsCleanup]
		public static class LayerSortingOrders
		{
			public static int HUD = 2;

			public static int TOP = 8;

			public static int TRAY = 3;

			public static int PLAYER = 0;

			public static int POPUP = 4;

			public static int TUTORIAL_OVERLAY = 5;

			public static int CINEMATIC_CHAT = 1;

			public static int SYSTEM = 9;
		}

		[NoAutoStaticsCleanup]
		public static class Tags
		{
			public static string GUI_CAMERA = "UICamera";

			public static string UI_Tray_Root = "UITrayRoot";

			public static string UI_HUD = "UIHud";

			public static string UI_Chat = "ChatUI";
		}
	}
}
