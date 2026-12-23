using System;
using UnityEngine;

namespace DanceContest
{
	[CreateAssetMenu(menuName = "Classic Minigames/Dance Contest/Song")]
	public class mg_dc_Song : ScriptableObject
	{
		[Serializable]
		public struct NoteData
		{
			public mg_dc_EArrow Arrow;

			public float Beat;

			public float Length;
		}

		public string Token;

		public AudioClip Music;

		public Color DiscColor;

		public float SecondsPerBar;

		public float FirstBeatDelay;

		public float Length;

		public int ExpertBeats;

		public NoteData[] Easy;

		public NoteData[] Medium;

		public NoteData[] Hard;

		public float SecondsPerBeat
		{
			get
			{
				return SecondsPerBar / mg_dc_Constants.BEATS_PER_BAR;
			}
		}

		public NoteData[] GetNotes(mg_dc_EDifficulty _difficulty)
		{
			switch (_difficulty)
			{
			case mg_dc_EDifficulty.EASY:
				return Easy;
			case mg_dc_EDifficulty.MEDIUM:
				return Medium;
			case mg_dc_EDifficulty.HARD:
				return Hard;
			default:
				return mg_dc_ExpertNotes.Create(ExpertBeats);
			}
		}
	}
}
