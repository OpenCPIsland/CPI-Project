using UnityEngine;

namespace MixAvatar
{
	public static class GraphicsMemory
	{
		private const int MIN_GRAPHICS_MEMORY_MB = 4096;

		public static bool IsLow
		{
			get
			{
				return SystemInfo.graphicsMemorySize < MIN_GRAPHICS_MEMORY_MB;
			}
		}
	}
}
