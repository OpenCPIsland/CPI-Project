namespace CatchinWaves
{
	internal static class mg_cw_Constants
	{
		public const float STAGE_W = 760f;

		public const float STAGE_H = 480f;

		public const double FRAME_MS = 1000.0 / 24.0;

		public const string TOKEN_PREFIX = "Activity.MiniGames.CatchinWaves.";

		public const string SFX_PREFIX = "SFX_MG_CatchinWaves_";

		public const string PUFFLE_KEY = "ClassicMiniGames.CatchinWaves.RedPuffle";

		public const double AMBIENCE_VOLUME = 35.0;

		public static readonly string[] MUSIC_CLIPS = new string[1] { "MUS_MG_CatchinWaves" };

		public static readonly string[] DEVICE_TOKENS = new string[16]
		{
			"menu_help_lesson",
			"menu_help1_text1",
			"menu_help1_text4",
			"menu_help2_text1",
			"menu_help2_text2",
			"menu_help2_text3",
			"tips_balance",
			"tips_steer",
			"tips_lean",
			"tips_backflip",
			"tips_frontflip",
			"tips_grind",
			"tips_wave",
			"tips_handstand",
			"tips_lay_back",
			"tips_dance"
		};

		public const string MOBILE_SUFFIX = "_mobile";

		public const string PAD_SUFFIX = "_controller";

		public const float TOUCH_SENSITIVITY = 1.6f;

		public const float TOUCH_LANDING_ANGLE = 95f;

		public const float MOUSE_LANDING_ANGLE = 80f;

		public const float STICK_DEAD_ZONE = 0.2f;

		public const float STICK_REACH_X = 300f;

		public const float STICK_REACH_Y = 300f;

		public const float STICK_AIR_REACH = 160f;

		public const float NAV_REPEAT = 0.35f;

#if UNITY_ANDROID || UNITY_IOS
		public const bool IS_MOBILE = true;
#else
		public const bool IS_MOBILE = false;
#endif
	}
}
