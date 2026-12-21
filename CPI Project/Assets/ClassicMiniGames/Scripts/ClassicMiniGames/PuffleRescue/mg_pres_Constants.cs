using DevonLocalization.Core;
using Disney.MobileNetwork;

namespace PuffleRescue
{
	internal static class mg_pres_Constants
	{
		public const string SFX_COINS = "SFX_MG_PuffleRescueGeneric_CoinsPickup";

		public const string SFX_PUFFLE_PICKUP = "SFX_MG_PuffleRescueGeneric_PufflePickupLevelComplete";

		public const string SFX_START_PAD = "SFX_MG_PuffleRescueGeneric_StartPad";

		public const string SFX_UI_AMBIENCE = "SFX_MG_PuffleRescueGeneric_UIAmbianceLoop";

		public const string SFX_GAME_OVER = "SFX_MG_PuffleRescueGeneric_UIGameOver";

		public const string SFX_UI_SELECT = "SFX_MG_PuffleRescueGeneric_UISelect";

		public const string SFX_UI_DRIP = "SFX_MG_PuffleRescueGeneric_UIDrip0";

		public const string SFX_START_GAME = "SFX_MG_PuffleRescueGeneric_UIStartGame";

		public const string SFX_FALL_WATER = "SFX_MG_PuffleRescueIce_FallWater";

		public const string SFX_CLOSE_CALL = "SFX_MG_PuffleRescueIce_FootstepCloseCall";

		public const string SFX_FOOTSTEP = "SFX_MG_PuffleRescueIce_FootstepGeneric";

		public const string SFX_ICE_CRACK = "SFX_MG_PuffleRescueIce_IceCrack";

		public const string SFX_RED_BALL = "SFX_MG_PuffleRescueIce_ImpactRedBall";

		public const string SFX_BUOY_BUMP = "SFX_MG_PuffleRescueIce_BuoyBump";

		public const string SFX_BUOY_FALL = "SFX_MG_PuffleRescueIce_BuoyFallWater";

		public const string SFX_SHARK_EAT = "SFX_MG_PuffleRescueIce_SharkEatIce";

		public const string SFX_STEAM = "SFX_MG_PuffleRescueTemple_Steam";

		public const string THEME_SNOW = "snow";

		public const string THEME_CAVE = "temple";

		public const string THEME_VOLCANO = "volcanoe";

		public static bool IsThemeReady(string _theme)
		{
			return _theme == THEME_SNOW || _theme == THEME_CAVE || _theme == THEME_VOLCANO;
		}

		public const string TOKEN_CONTINUE = "Activity.MiniGames.RescueContinue";

		public const string TOKEN_CONTINUE_MOBILE = "Activity.MiniGames.RescueContinueMobile";

		public const string TOKEN_THANK_YOU = "Activity.MiniGames.RescueThankYou";

		public const string TOKEN_LEVEL = "GlobalUI.Level.Text";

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

		public static string ContinueText()
		{
			return IS_MOBILE ? Translate(TOKEN_CONTINUE_MOBILE, "Tap to continue") : Translate(TOKEN_CONTINUE, "Press any key or click to continue");
		}
	}
}
