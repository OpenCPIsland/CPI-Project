using ClubPenguin.Net.Domain;
using System.Collections.Generic;

namespace ClubPenguin.Net.Offline
{
	public struct SavedOutfitCollection : IOfflineData
	{
		public List<SavedOutfit> Outfits;

		public void Init()
		{
			Outfits = new List<SavedOutfit>();
		}
	}
}
