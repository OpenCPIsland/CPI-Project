using System.Collections.Generic;
using UnityEngine;

namespace ClubPenguin.Puffles
{
	[CreateAssetMenu(menuName = "Puffles/Puffle Catalog")]
	public class PuffleCatalog : ScriptableObject
	{
		private const string RESOURCE_PATH = "Puffles/PuffleCatalog";

		[SerializeField]
		private PuffleDefinition[] puffles = new PuffleDefinition[0];

		public static PuffleCatalog Instance
		{
			get
			{
				return Resources.Load<PuffleCatalog>(RESOURCE_PATH);
			}
		}

		public IList<PuffleDefinition> Puffles
		{
			get
			{
				return puffles;
			}
		}

		public PuffleDefinition Find(string puffleId)
		{
			for (int i = 0; i < puffles.Length; i++)
			{
				if (puffles[i].Id == puffleId)
				{
					return puffles[i];
				}
			}
			return null;
		}
	}
}
