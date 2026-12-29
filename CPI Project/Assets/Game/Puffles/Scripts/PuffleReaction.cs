using ClubPenguin.Chat;
using ClubPenguin.Props;
using ClubPenguin.UI;
using System;
using UnityEngine;

namespace ClubPenguin.Puffles
{
	[Serializable]
	public class PuffleReaction
	{
		public string State;

		public float Duration = 3f;

		public EmoteDefinition[] Emotes = new EmoteDefinition[0];

		public SizzleClipDefinition[] SizzleClips = new SizzleClipDefinition[0];

		public PropDefinition[] Props = new PropDefinition[0];

		public AudioClip[] Sounds = new AudioClip[0];

		public bool AlignToPlayer;

		public Vector3 AlignOffset = new Vector3(0.45f, 0f, 0.1f);

		public float AlignYaw;

		public bool MatchesSizzleClip(int sizzleClipId)
		{
			if (sizzleClipId <= 0)
			{
				return false;
			}
			for (int i = 0; i < SizzleClips.Length; i++)
			{
				if (SizzleClips[i] != null && SizzleClips[i].Id == sizzleClipId)
				{
					return true;
				}
			}
			return false;
		}

		public bool MatchesProp(PropDefinition prop)
		{
			if (prop == null)
			{
				return false;
			}
			for (int i = 0; i < Props.Length; i++)
			{
				if (Props[i] != null && Props[i].Id == prop.Id)
				{
					return true;
				}
			}
			return false;
		}

		public bool MatchesMessage(string message)
		{
			if (string.IsNullOrEmpty(message))
			{
				return false;
			}
			for (int i = 0; i < Emotes.Length; i++)
			{
				if (Emotes[i] != null && message.IndexOf(EmoteManager.GetEmoteChar(Emotes[i])) >= 0)
				{
					return true;
				}
			}
			return false;
		}
	}
}
