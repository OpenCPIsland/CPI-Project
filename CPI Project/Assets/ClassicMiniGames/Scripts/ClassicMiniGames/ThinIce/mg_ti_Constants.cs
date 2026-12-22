namespace ThinIce
{
	internal static class mg_ti_Constants
	{
		public const float STAGE_W = 760f;

		public const float STAGE_H = 480f;

		public const double FRAMES_PER_SECOND = 23.0;

		public const double FRAME_MS = 1000.0 / FRAMES_PER_SECOND;

		public const string TOKEN_PREFIX = "Activity.MiniGames.ThinIce.";

		public const string SFX_PREFIX = "SFX_MG_ThinIce_";

		public const string MUSIC = "MUS_MG_ThinIce";

		public const float MUSIC_VOLUME = 0.7f;

		public const int MUSIC_RATE = 11025;

		public const int MUSIC_LOOP_END = 590570;

		public const int MUSIC_LOOP_LENGTH = 472458;

		public const string ART_ROOT = "ThinIce/Art/";

		public const string TITLE_ROOT = "ThinIce/Titles/mg_ti_title_";

		public const string FONT_ROOT = "ThinIce/Fonts/";

		public const string ADD_MATERIAL = "ThinIce/mg_ti_UIAdd";

		public const int POINTS_PER_COIN = 10;

		public const int POINTS_PER_BAG = 100;

		public static readonly int[] TIME_BONUS_MINUTES = new int[3] { 10, 14, 18 };

		public static readonly int[] TIME_BONUS_COINS = new int[3] { 75, 50, 25 };

		public const string DEVICE_TOKEN = "help_arrowkeys";

		public const string MOBILE_SUFFIX = "_mobile";

		public const string PAD_SUFFIX = "_controller";

		public const float STICK_DEAD_ZONE = 0.5f;

		public const float NAV_REPEAT = 0.35f;

#if UNITY_ANDROID || UNITY_IOS
		public const bool IS_MOBILE = true;
#else
		public const bool IS_MOBILE = false;
#endif
	}
}
