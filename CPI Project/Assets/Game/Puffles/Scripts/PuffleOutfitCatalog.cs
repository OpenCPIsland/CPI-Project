using System.Collections.Generic;
using UnityEngine;

namespace ClubPenguin.Puffles
{
	[CreateAssetMenu(menuName = "Puffles/Puffle Outfit Catalog")]
	public class PuffleOutfitCatalog : ScriptableObject
	{
		private const string RESOURCE_PATH = "Puffles/PuffleOutfitCatalog";

		private const string PREFAB_RESOURCE_PATH = "PuffleOutfits/";

		[SerializeField]
		private PuffleOutfitDefinition[] outfits = new PuffleOutfitDefinition[0];

		[SerializeField]
		private string hairRendererName = "puffle_base_hair";

		[SerializeField]
		private Material bodyOverlayMaterial;

		[SerializeField]
		private Material hairMaterial;

		public static PuffleOutfitCatalog Instance
		{
			get
			{
				return Resources.Load<PuffleOutfitCatalog>(RESOURCE_PATH);
			}
		}

		public IList<PuffleOutfitDefinition> Outfits
		{
			get
			{
				return outfits;
			}
		}

		public string HairRendererName
		{
			get
			{
				return hairRendererName;
			}
		}

		public Material BodyOverlayMaterial
		{
			get
			{
				return bodyOverlayMaterial;
			}
		}

		public Material HairMaterial
		{
			get
			{
				return hairMaterial;
			}
		}

		public PuffleOutfitDefinition Find(string outfitId)
		{
			for (int i = 0; i < outfits.Length; i++)
			{
				if (outfits[i].Id == outfitId)
				{
					return outfits[i];
				}
			}
			return null;
		}

		public static GameObject LoadPrefab(string outfitId)
		{
			if (string.IsNullOrEmpty(outfitId))
			{
				return null;
			}
			return Resources.Load<GameObject>(PREFAB_RESOURCE_PATH + outfitId);
		}
	}
}
