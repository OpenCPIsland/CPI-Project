using System;
using UnityEngine;

namespace DanceContest
{
	[CreateAssetMenu(menuName = "Classic Minigames/Dance Contest/Config")]
	public class mg_dc_Config : ScriptableObject
	{
		[Serializable]
		public class Difficulty
		{
			public float NoteTime;

			public int ScoreMultiplier;

			public int MaxCoins;
		}

		[Serializable]
		public class Judgement
		{
			public float MaxDistance;

			public int Points;

			public int Rating;

			public bool KeepsCombo;
		}

		[Serializable]
		public class Grade
		{
			public string Token;

			public float Percent;
		}

		public mg_dc_Song[] Songs;

		public int FirstSong;

		public Difficulty[] Difficulties;

		public Judgement[] Judgements;

		public int[] ComboMultipliers;

		public int NotesPerMultiplier;

		public int ComboLostNotes;

		public int MaxRating;

		public float HoldBonusTime;

		public bool PurplePuffle;

		public int[] PuffleBonus;

		public int PuffleSpecialBonus;

		public int PuffleSpinBonus;
	}
}
