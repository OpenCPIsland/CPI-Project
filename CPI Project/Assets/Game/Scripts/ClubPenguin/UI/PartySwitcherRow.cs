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

		private LayoutElement layout;

		private float baseHeight;

		private float baseNameSize;

		private float baseDescriptionSize;

		private float baseDescriptionY;

		private float baseToggleY;

		private bool hasDescription;

		private float scale = 1f;

		public string PartyKey
		{
			get;
			private set;
		}

		private void Awake()
		{
			layout = GetComponent<LayoutElement>();
			if (layout != null)
			{
				baseHeight = layout.preferredHeight;
			}
			if (NameText != null)
			{
				baseNameSize = NameText.fontSize;
			}
			if (DescriptionText != null)
			{
				baseDescriptionSize = DescriptionText.fontSize;
				baseDescriptionY = DescriptionText.rectTransform.anchoredPosition.y;
			}
			if (Toggle != null)
			{
				baseToggleY = ((RectTransform)Toggle.transform).anchoredPosition.y;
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
			hasDescription = false;
			if (DescriptionText != null)
			{
				string description = string.Empty;
				if (!string.IsNullOrEmpty(descriptionToken) && Service.IsSet<Localizer>())
				{
					description = Service.Get<Localizer>().GetTokenTranslation(descriptionToken);
				}
				DescriptionText.text = description;
				hasDescription = !string.IsNullOrEmpty(description);
				DescriptionText.gameObject.SetActive(hasDescription);
			}
			ApplyScale(scale);
		}

		public void ApplyScale(float newScale)
		{
			scale = newScale;
			if (layout != null && baseHeight > 0f)
			{
				layout.minHeight = baseHeight * scale;
				layout.preferredHeight = baseHeight * scale;
			}
			if (NameText != null)
			{
				NameText.fontSize = baseNameSize * scale;
				setY(NameText.rectTransform, (hasDescription ? NameYWithDescription : NameYWithoutDescription) * scale);
			}
			if (DescriptionText != null)
			{
				DescriptionText.fontSize = baseDescriptionSize * scale;
				setY(DescriptionText.rectTransform, baseDescriptionY * scale);
			}
			if (Toggle != null)
			{
				setY((RectTransform)Toggle.transform, baseToggleY * scale);
			}
		}

		private static void setY(RectTransform rectTransform, float y)
		{
			Vector2 position = rectTransform.anchoredPosition;
			position.y = y;
			rectTransform.anchoredPosition = position;
		}
	}
}
