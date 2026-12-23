using System;
using DevonLocalization.Core;
using Disney.MobileNetwork;
using UnityEngine;
using UnityEngine.UI;

namespace DanceContest
{
	[RequireComponent(typeof(Image))]
	public class mg_dc_Poster : MonoBehaviour
	{
		[Serializable]
		public class Version
		{
			public Language Language;

			public Sprite Sprite;
		}

		public Version[] Versions;

		private void OnEnable()
		{
			if (!Service.IsSet<Localizer>())
			{
				return;
			}
			Image component = GetComponent<Image>();
			Language language = Service.Get<Localizer>().Language;
			foreach (Version version in Versions)
			{
				if (version.Language == language)
				{
					component.sprite = version.Sprite;
				}
			}
		}
	}
}
