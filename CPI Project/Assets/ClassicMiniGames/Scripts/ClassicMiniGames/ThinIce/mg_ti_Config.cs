using System;
using UnityEngine;

namespace ThinIce
{
	[CreateAssetMenu(menuName = "Classic MiniGames/Thin Ice/Config")]
	public class mg_ti_Config : ScriptableObject
	{
		[Serializable]
		public class Level
		{
			public string[] Maps;
		}

		[Serializable]
		public class TimeBonus
		{
			public float Minutes;

			public int Coins;
		}

		public int PointsPerCoin = 10;

		public int PointsPerBag = 100;

		public TimeBonus[] TimeBonuses;

		public int HappyEndingLevels = 4;

		public int BestEndingLevels = 18;

		public int StartRow = 10;

		public int StartColumn = 14;

		public Level[] Levels;
	}
}
