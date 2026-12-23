using System;

namespace CardJitsu
{
	public static class mg_cj_Constants
	{
		public const string TOKEN_PREFIX = "Activity.MiniGames.CardJitsu.";

		public const string TOUCH_SUFFIX = "_mobile";

		public const string PAD_SUFFIX = "_controller";

		public static readonly DateTime FIRST_DAY = new DateTime(2026, 12, 1);

		public const float STAGE_W = 760f;

		public const float STAGE_H = 480f;

		public const float LOAD_TIMEOUT = 5f;

		public const float SAVE_RETRY_TIME = 5f;

		public const float MAX_FRAME_TIME = 0.1f;
	}
}
