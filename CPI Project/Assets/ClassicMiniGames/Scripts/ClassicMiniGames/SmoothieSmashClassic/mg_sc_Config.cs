using System;
using UnityEngine;

namespace SmoothieSmashClassic
{
	[CreateAssetMenu(menuName = "Classic Minigames/Smoothie Smash Classic/Config")]
	public class mg_sc_Config : ScriptableObject
	{
		[Serializable]
		public class Recipe
		{
			public string Name;

			public mg_sc_Customer Customer;

			public bool Special;

			public mg_sc_EItem[] Fruit;
		}

		[Serializable]
		public class HazardStep
		{
			public int AfterSeconds;

			public int ExtraHazards;

			public int MaxFruit;
		}

		public Recipe[] Recipes;

		public int SpecialRecipeOdds;

		public Color[] CustomerColors;

		public mg_sc_Item[] Items;

		public mg_sc_Clock Clock;

		public mg_sc_ScorePopup[] ScorePopups;

		public int[] ComboPoints;

		public int NormalSeconds;

		public int ClockSeconds;

		public int ClockEverySeconds;

		public int ClockCombo;

		public float StartSpeed;

		public float MinSpeed;

		public float MaxNormalSpeed;

		public float MaxSurvivalSpeed;

		public float SmashSpeedUp;

		public float SurvivalSpeedUp;

		public int SurvivalSpeedUpSeconds;

		public int SurvivalPointsPerSecond;

		public HazardStep[] Hazards;

		public int ThrownHazardsAfterSeconds;

		public int[] BombSeconds;

		public int Health;

		public int HitDamage;

		public int FruitHealing;

		public int PointsPerCoin;

		public int MaxCoins;

		public int GetCoins(int _score)
		{
			int num = (PointsPerCoin > 0) ? (_score / PointsPerCoin) : 0;
			return (MaxCoins > 0) ? Mathf.Min(num, MaxCoins) : num;
		}
	}
}
