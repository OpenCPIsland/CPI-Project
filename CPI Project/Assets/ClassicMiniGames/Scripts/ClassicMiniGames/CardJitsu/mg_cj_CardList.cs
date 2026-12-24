using System.Collections.Generic;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace CardJitsu
{
	public partial class mg_cj_CardList : ScriptableObject
	{
		private const string BUNDLE = "classicminigames/mg-cardjitsu.sa.unity3d.txt";

		private static Sprite[] LoadSpritesFromBundle(string _path)
		{
			AsyncOperationHandle<IList<IResourceLocation>> locations = Addressables.LoadResourceLocationsAsync(new List<object> { _path, BUNDLE }, Addressables.MergeMode.Intersection, typeof(Sprite));
			IList<IResourceLocation> found = locations.WaitForCompletion();
			List<Sprite> sprites = new List<Sprite>();
			if (found != null && found.Count > 0)
			{
				IList<Sprite> list = Addressables.LoadAssetAsync<IList<Sprite>>(found[0]).WaitForCompletion();
				if (list != null)
				{
					foreach (Sprite sprite in list)
					{
						if (sprite != null)
						{
							sprites.Add(sprite);
						}
					}
				}
			}
			Addressables.Release(locations);
			return sprites.ToArray();
		}

		private const string ART_FOLDER = "CardJitsu/Cards/";

		private const string ART_NAME = "mg_cj_Card_";

		public int[] StarterDeck;

		public mg_cj_Card[] Cards;

		private Dictionary<int, mg_cj_Card> m_byId;

		[AutoStaticsCleanup]
		private static readonly Dictionary<string, Sprite[]> s_sheets = new Dictionary<string, Sprite[]>();

		public mg_cj_Card Get(int _id)
		{
			if (m_byId == null)
			{
				m_byId = new Dictionary<int, mg_cj_Card>();
				foreach (mg_cj_Card card in Cards)
				{
					m_byId[card.Id] = card;
				}
			}
			mg_cj_Card value;
			m_byId.TryGetValue(_id, out value);
			return value;
		}

		public static Sprite LoadArt(mg_cj_Card _card)
		{
			string text = ART_NAME + _card.Id;
			Sprite[] sheet;
			if (!s_sheets.TryGetValue(_card.ArtSheet, out sheet) || sheet.Length == 0 || sheet[0] == null)
			{
				sheet = LoadSpritesFromBundle(ART_FOLDER + _card.ArtSheet);
				s_sheets[_card.ArtSheet] = sheet;
			}
			foreach (Sprite sprite in sheet)
			{
				if (sprite.name == text)
				{
					return sprite;
				}
			}
			return null;
		}
	}
}
