using UnityEngine;

namespace IceFishingClassic
{
	[CreateAssetMenu(menuName = "Classic Minigames/Ice Fishing Classic/Config")]
	public class mg_ifc_Config : ScriptableObject
	{
		public int CoinsPerYellowFish = 4;

		public int CoinsPerGrayFish = 8;

		public int MulletBonus = 100;

		public int FishForMullet = 60;

		public int Lives = 3;

		public bool FlashingLure;
	}
}
