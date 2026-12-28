using System;
using UnityEngine;

namespace ClubPenguin.Puffles
{
	[Serializable]
	public class PuffleDefinition
	{
		public string Id;

		public string NameToken;

		public int Cost;

		public Sprite Icon;

		public PufflePet Prefab;
	}
}
