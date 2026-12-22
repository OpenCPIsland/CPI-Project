using System;
using UnityEngine;

namespace PuffleScape
{
	[CreateAssetMenu(menuName = "Classic MiniGames/Puffle Scape/Config")]
	public class mg_ps_Config : ScriptableObject
	{
		[Serializable]
		public class Level
		{
			public string[] Parts;

			public string Extreme;

			public int PuffleOs;

			public bool HasExtreme
			{
				get
				{
					return !string.IsNullOrEmpty(Extreme);
				}
			}
		}

		public int CoinsPerPuffleO = 5;

		public int CoinsPerBunch = 15;

		public int ExtremeCoinMultiplier = 2;

		public Level[] Levels;

		public string[] Puffles;
	}
}
