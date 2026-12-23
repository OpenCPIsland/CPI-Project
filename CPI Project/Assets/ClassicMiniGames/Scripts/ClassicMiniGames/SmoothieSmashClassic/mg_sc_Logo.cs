using System;
using UnityEngine;
using UnityEngine.UI;

namespace SmoothieSmashClassic
{
	public class mg_sc_Logo : MonoBehaviour
	{
		[Serializable]
		public class Entry
		{
			public string Language;

			public Sprite Sprite;
		}

		public Image Image;

		public Entry[] Entries;

		public void Refresh()
		{
			string languageLabel = mg_sc_Text.LanguageLabel;
			foreach (Entry entry in Entries)
			{
				if (entry.Language == languageLabel)
				{
					Image.sprite = entry.Sprite;
				}
			}
		}
	}
}
