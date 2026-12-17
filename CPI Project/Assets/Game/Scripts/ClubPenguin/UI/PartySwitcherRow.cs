using DevonLocalization.Core;
using Disney.MobileNetwork;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ClubPenguin.UI
{
	public class PartySwitcherRow : MonoBehaviour
	{
		public TMP_Text NameText;

		public TMP_Text DescriptionText;

		public Toggle Toggle;

		public GameObject OnText;

		public Image Background;

		public float NameYWithDescription = -34f;

		public float NameYWithoutDescription = -46f;

		public string PartyKey
		{
			get;
			private set;
		}

		private void Awake()
		{
			if (Toggle != null)
			{
				Toggle.onValueChanged.AddListener(onValueChanged);
			}
		}

		private void onValueChanged(bool isOn)
		{
			UpdateToggleText();
		}

		public void UpdateToggleText()
		{
			if (OnText != null && Toggle != null)
			{
				OnText.SetActive(Toggle.isOn);
			}
		}

		public void SetColor(Color color)
		{
			if (Background != null)
			{
				Background.color = color;
			}
		}

		public void Setup(string partyKey, string displayName, string descriptionToken)
		{
			PartyKey = partyKey;
			if (NameText != null)
			{
				NameText.text = displayName;
			}
			if (DescriptionText != null)
			{
				string description = string.Empty;
				if (!string.IsNullOrEmpty(descriptionToken) && Service.IsSet<Localizer>())
				{
					description = Service.Get<Localizer>().GetTokenTranslation(descriptionToken);
				}
				DescriptionText.text = description;
				DescriptionText.gameObject.SetActive(!string.IsNullOrEmpty(description));
				if (NameText != null)
				{
					Vector2 position = NameText.rectTransform.anchoredPosition;
					position.y = string.IsNullOrEmpty(description) ? NameYWithoutDescription : NameYWithDescription;
					NameText.rectTransform.anchoredPosition = position;
				}
			}
		}
	}
}
