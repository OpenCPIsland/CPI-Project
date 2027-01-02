using System;
using UnityEngine;

namespace IceFishingClassic
{
	public class mg_ifc_Localized : MonoBehaviour
	{
		[Serializable]
		public class Entry
		{
			public string Language;

			public GameObject Art;
		}

		public Entry[] Entries;

		public void Refresh()
		{
			string languageLabel = mg_ifc_Text.LanguageLabel;
			bool flag = false;
			foreach (Entry entry in Entries)
			{
				flag |= entry.Language == languageLabel;
			}
			foreach (Entry entry2 in Entries)
			{
				entry2.Art.SetActive(flag ? (entry2.Language == languageLabel) : (entry2.Language == "en"));
			}
		}
	}
}
