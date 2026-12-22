namespace AquaGrabber
{
	internal static class mg_ag_Constants
	{
		public const float STAGE_W = 760f;

		public const float STAGE_H = 480f;

		public const double FRAME_MS = 1000.0 / 24.0;

		public const string TOKEN_PREFIX = "Activity.MiniGames.AquaGrabber.";

		public const string SFX_PREFIX = "SFX_MG_AquaGrabber_";

		public const string ART_ROOT = "AquaGrabber/Art/";

		public const string FONT_ROOT = "AquaGrabber/Fonts/";

		public const string ADD_MATERIAL = "AquaGrabber/mg_ag_UIAdd";

		public const string PUFFLE_TOGGLE = "AquaGrabber/mg_ag_pf_PuffleToggle";

		public const string PUFFLE_TOGGLE_SOUND = "SFX_MG_AquaGrabber_titlescreens_546";

		public const int LOADING_TICKS = 192;

		public const double HUD_Y = 3.0;

		public const int MUSIC_CLAM_WATERS = 114;

		public const int MUSIC_SODA_SEAS = 115;

		public static readonly string[] MUSIC_CLAM_WATERS_CLIPS = new string[5]
		{
			"MUS_MG_AquaGrabber_ClamWaters1",
			"MUS_MG_AquaGrabber_ClamWaters2",
			"MUS_MG_AquaGrabber_ClamWaters3",
			"MUS_MG_AquaGrabber_ClamWaters4",
			"MUS_MG_AquaGrabber_ClamWaters5"
		};

		public static readonly string[] MUSIC_SODA_SEAS_CLIPS = new string[1]
		{
			"MUS_MG_AquaGrabber_SodaSeas"
		};

		public static readonly string[] MOBILE_TOKENS = new string[2]
		{
			"instructions_move_content",
			"instructions_claw_content"
		};

		public const string MOBILE_SUFFIX = "_mobile";

		public const int KEY_LEFT = 37;

		public const int KEY_UP = 38;

		public const int KEY_RIGHT = 39;

		public const int KEY_DOWN = 40;

		public const int KEY_SPACE = 32;

		public const float STICK_DEAD_ZONE = 0.35f;

#if UNITY_ANDROID || UNITY_IOS
		public const bool IS_MOBILE = true;
#else
		public const bool IS_MOBILE = false;
#endif

	}
}
