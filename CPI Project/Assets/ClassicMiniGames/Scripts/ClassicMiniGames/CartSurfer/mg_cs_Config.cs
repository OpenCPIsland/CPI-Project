using System;
using UnityEngine;

namespace CartSurfer
{
	[CreateAssetMenu(menuName = "Classic Minigames/Cart Surfer/Config")]
	public class mg_cs_Config : ScriptableObject
	{
		[Serializable]
		public class Mine
		{
			public string Name;

			public mg_cs_ETrack[] Track;
		}

		[Serializable]
		public class TrickScore
		{
			public mg_cs_ETrick Trick;

			public int Points;

			public mg_cs_EStance StanceAfter;
		}

		[Serializable]
		public class MoveScore
		{
			public mg_cs_EMove Move;

			public int Points;

			public int CrashFrames;
		}

		public Mine[] Mines;

		public int Lives;

		public TrickScore[] Tricks;

		public MoveScore[] Moves;

		public int MinMoveFrames;

		public int CornerPoints;

		public int PointsPerCoin;

		public int MaxCoins;

		public int RestartFrames;

		public int CrashResultFrames;

		public int FinishResultFrames;

		public bool BlackPuffle;

		public TrickScore GetTrick(mg_cs_ETrick _trick)
		{
			return Array.Find(Tricks, (TrickScore _score) => _score.Trick == _trick);
		}

		public MoveScore GetMove(mg_cs_EMove _move)
		{
			return Array.Find(Moves, (MoveScore _score) => _score.Move == _move);
		}

		public int GetCoins(int _score)
		{
			int num = _score / PointsPerCoin;
			return (MaxCoins > 0) ? Mathf.Min(num, MaxCoins) : num;
		}
	}
}
