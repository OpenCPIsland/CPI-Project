using UnityEngine;

namespace PuffleScape
{
	internal static class mg_ps_Constants
	{
		public const float STAGE_W = 760f;

		public const float STAGE_H = 480f;

		public const float PIXELS_PER_UNIT = 30f;

		public const float WORLD_W = STAGE_W / PIXELS_PER_UNIT;

		public const float WORLD_H = STAGE_H / PIXELS_PER_UNIT;

		public const float STEP = 1f / 45f;

		public const int MAX_STEPS = 5;

		public const int SOLVER_ITERATIONS = 10;

		public const float GRAVITY = 9.8f;

		public const float BOUNCE_THRESHOLD = 1f;

		public const float MAX_DAMPING = 1000000f;

		public const int LEVELS_PER_TAB = 8;

		public const float MENU_VOLUME = 0.5f;

		public const float FADE_TIME = 0.2f;

		public const float STICK_DEAD_ZONE = 0.35f;

		public const string TOKEN_NAME = "Activity.MiniGames.PuffleScape";

		public const string TOKEN_PREFIX = "Activity.MiniGames.PuffleScape.";

		public const string RESOURCE_ROOT = "PuffleScape/";

		public const string LEVEL_ROOT = "PuffleScape/Levels/";

		public const string PUFFLE_ROOT = "PuffleScape/Puffles/";

		public static Vector2 StageToWorld(Vector2 _stage)
		{
			return new Vector2(_stage.x - STAGE_W * 0.5f, STAGE_H * 0.5f - _stage.y) / PIXELS_PER_UNIT;
		}

		public static float Damping(float _original)
		{
			float num = 1f - STEP * _original;
			return (num <= 0.0001f) ? MAX_DAMPING : (1f / num - 1f) / STEP;
		}
	}
}
