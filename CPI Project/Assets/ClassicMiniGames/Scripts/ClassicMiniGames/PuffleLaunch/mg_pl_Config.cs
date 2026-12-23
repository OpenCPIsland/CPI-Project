using System;
using UnityEngine;

namespace PuffleLaunch
{
	[CreateAssetMenu(menuName = "Classic Minigames/Puffle Launch/Config")]
	public class mg_pl_Config : ScriptableObject
	{
		[Serializable]
		public class LevelInfo
		{
			public string Name;

			public int PuffleOs;
		}

		public LevelInfo[] Levels;

		public float Gravity;

		public float Drag;

		public float SteerSpeed;

		public float SteerTapSpeed;

		public float CannonPower;

		public float PuffleORadius;

		public float CoinsPerPuffleO;

		public int MaxCoinsPerLevel;

		public int[] CannonPartLevels;

		public int[] TimeGoals;

		public int LoadingFrames;

		public int ResultWaitFrames;

		public int GetCoins(int _puffleOs)
		{
			int num = Mathf.FloorToInt((float)_puffleOs * CoinsPerPuffleO + 0.001f);
			return (MaxCoinsPerLevel > 0) ? Mathf.Min(num, MaxCoinsPerLevel) : num;
		}
	}
}
