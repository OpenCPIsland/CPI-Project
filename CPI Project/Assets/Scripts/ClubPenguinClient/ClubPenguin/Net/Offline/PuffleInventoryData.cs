using ClubPenguin.Net.Domain;
using System.Collections.Generic;

namespace ClubPenguin.Net.Offline
{
	public struct PuffleInventoryData : IOfflineData
	{
		public List<OwnedPuffle> Puffles;

		public string EquippedId;

		public PuffleInventoryData(PuffleInventory inventory)
		{
			Puffles = inventory.puffles ?? new List<OwnedPuffle>();
			EquippedId = inventory.equippedId;
		}

		public void Init()
		{
			Puffles = new List<OwnedPuffle>();
		}

		public OwnedPuffle Find(string id)
		{
			for (int i = 0; i < Puffles.Count; i++)
			{
				if (Puffles[i].id == id)
				{
					return Puffles[i];
				}
			}
			return null;
		}

		public PuffleInventory ToInventory()
		{
			return new PuffleInventory
			{
				puffles = Puffles,
				equippedId = EquippedId
			};
		}
	}
}
