using Unity.Scripting.LifecycleManagement;

namespace ClubPenguin.IslandTargets
{
	[NoAutoStaticsCleanup]
	public static class IslandTargetSettings
	{
		public static float TARGET_REGENERATE_HEALTH_RATE = 0.25f;

		public static float TARGET_SNOWBALL_DAMAGE = 7f;

		public static float TARGET_SWORD_DAMAGE = 10f;

		public static float TARGET_ONEHIT_DAMAGE_POOL = 1f;

		public static float TARGET_ONEHIT_RESPAWN = 15f;

		public static int TARGET_ONEHIT_REWARDS = 5;

		public static float TARGET_BASIC_DAMAGE_POOL = 20f;

		public static float TARGET_BASIC_RESPAWN = 15f;

		public static int TARGET_BASIC_REWARDS = 5;

		public static float TARGET_FLIP_DAMAGE_POOL = 10f;

		public static float TARGET_FLIP_INTERVAL = 7.5f;

		public static float TARGET_FLIP_RESPAWN = 45f;

		public static int TARGET_FLIP_REWARDS = 10;

		public static float TARGET_HSLIDE_DAMAGE_POOL = 20f;

		public static float TARGET_HSLIDE_INTERVAL = 1.5f;

		public static float TARGET_HSLIDE_RESPAWN = 45f;

		public static int TARGET_HSLIDE_REWARDS = 10;

		public static float TARGET_VSLIDE_DAMAGE_POOL = 20f;

		public static float TARGET_VSLIDE_INTERVAL = 1.5f;

		public static float TARGET_VSLIDE_RESPAWN = 45f;

		public static int TARGET_VSLIDE_REWARDS = 10;
	}
}
