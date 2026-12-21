using DevonLocalization.Core;
using Disney.MobileNetwork;

namespace HydroHopper
{
	internal static class mg_hh_Constants
	{
		public const string SFX_JUMP = "SFX_MG_HydroHopper_Jump";

		public const string SFX_SPLASH = "SFX_MG_HydroHopper_Splash";

		public const string SFX_SCORE = "SFX_MG_HydroHopper_Score";

		public const string SFX_CRASH = "SFX_MG_HydroHopper_Crash";

		public const string SFX_BONUS = "SFX_MG_HydroHopper_Bonus";

		public const string SFX_UI_SELECT = "SFX_MG_HydroHopper_UISelect";

		public const string TOKEN_TITLE = "Activity.MiniGames.HydroHopper";

		public const string TOKEN_INSTRUCTIONS = "Activity.MiniGames.HydroInstructions";

		public const string TOKEN_INSTRUCTIONS_MOBILE = "Activity.MiniGames.HydroInstructionsMobile";

		public const string TOKEN_LEVEL = "GlobalUI.Level.Text";

		public const float STAGE_WIDTH = 7.6f;

		public const float STAGE_HEIGHT = 4.8f;

		public const float GAME_X = 180f;

		public const float TICK = 1f / 24f;

#if UNITY_ANDROID || UNITY_IOS
		public const bool IS_MOBILE = true;
#else
		public const bool IS_MOBILE = false;
#endif

		public static string Translate(string _token, string _fallback)
		{
			if (Service.IsSet<Localizer>())
			{
				string tokenTranslation = Service.Get<Localizer>().GetTokenTranslation(_token);
				if (!string.IsNullOrEmpty(tokenTranslation) && tokenTranslation != _token)
				{
					return tokenTranslation;
				}
			}
			return _fallback;
		}
	}
}
