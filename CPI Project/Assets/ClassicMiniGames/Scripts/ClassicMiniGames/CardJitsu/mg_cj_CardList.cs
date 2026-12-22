using System.Collections.Generic;
using UnityEngine;

namespace CardJitsu
{
	public class mg_cj_CardList : ScriptableObject
	{
		private const string ART_FOLDER = "CardJitsu/Cards/";

		private const string ART_NAME = "mg_cj_Card_";

		public int[] StarterDeck;

		public mg_cj_Card[] Cards;

		private Dictionary<int, mg_cj_Card> m_byId;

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
			foreach (Sprite sprite in Resources.LoadAll<Sprite>(ART_FOLDER + _card.ArtSheet))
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
