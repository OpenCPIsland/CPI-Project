using UnityEngine;

namespace CatchinWaves
{
	public class mg_cw_Config : ScriptableObject
	{
		[Header("Coins")]
		public int PointsPerCoin;

		public int CoinsFirstPlace;

		public int CoinsSecondPlace;

		public int CoinsThirdPlace;

		public int CoinsSurvivalFinish;

		public int CoinsPerSurvivalDistance;

		public int CoinsThreeFlips;

		public int CoinsTenFlips;

		[Header("Waves")]
		public mg_cw_WaveStage[] Freestyle;

		public mg_cw_WaveStage[] Competition1;

		public mg_cw_WaveStage[] Competition2;

		public mg_cw_WaveStage[] Competition3;

		public mg_cw_WaveStage[] Survival1;

		public mg_cw_WaveStage[] Survival2;

		public mg_cw_WaveStage[] Survival3;
	}
}
