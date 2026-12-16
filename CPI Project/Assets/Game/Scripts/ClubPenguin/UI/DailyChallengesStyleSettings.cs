namespace ClubPenguin.UI
{
	public static class DailyChallengesStyleSettings
	{
		public enum Style
		{
			SideMenu,
			CellPhone
		}

		private const string PREFS_KEY = "dailychallenges_style";

		private static bool loaded;

		private static Style current;

		[UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void resetStatics()
		{
			loaded = false;
			current = Style.SideMenu;
		}

		private static string GetPlatformKey(string key)
		{
#if UNITY_STANDALONE_LINUX || UNITY_EDITOR_LINUX
			if (UnityEngine.Application.isEditor)
			{
				return "Editor_" + key;
			}
#endif
			return key;
		}

		public static Style Current
		{
			get
			{
				if (!loaded)
				{
					loaded = true;
					current = (UnityEngine.PlayerPrefs.GetInt(GetPlatformKey(PREFS_KEY), 0) == 1) ? Style.CellPhone : Style.SideMenu;
				}
				return current;
			}
			set
			{
				loaded = true;
				current = value;
				UnityEngine.PlayerPrefs.SetInt(GetPlatformKey(PREFS_KEY), (value == Style.CellPhone) ? 1 : 0);
				UnityEngine.PlayerPrefs.Save();
			}
		}

		public static bool UseCellPhone
		{
			get
			{
				return Current == Style.CellPhone;
			}
		}
	}
}
