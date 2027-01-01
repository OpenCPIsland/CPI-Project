using ClubPenguin.Net.Domain;
using ClubPenguin.Puffles;
using DevonLocalization.Core;
using Disney.MobileNetwork;
using Disney.Native;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ClubPenguin.UI
{
	public class PufflesScreenSlot : MonoBehaviour
	{
		[SerializeField]
		private Button button;

		[SerializeField]
		private Image icon;

		[SerializeField]
		private PufflePreview liveIcon;

		[SerializeField]
		private TextMeshProUGUI nameText;

		[SerializeField]
		private GameObject priceTag;

		[SerializeField]
		private TextMeshProUGUI priceText;

		[SerializeField]
		private GameObject selectedBackground;

		[SerializeField]
		private GameObject equippedBadge;

		[SerializeField]
		private AccessibilitySettings accessibility;

		private Action<PufflesScreenSlot> onSelected;

		public PuffleDefinition Puffle
		{
			get;
			private set;
		}

		public OwnedPuffle Owned
		{
			get;
			private set;
		}

		public void Show(PuffleDefinition puffle, OwnedPuffle owned, Action<PufflesScreenSlot> onSelected)
		{
			Puffle = puffle;
			Owned = owned;
			this.onSelected = onSelected;
			icon.sprite = puffle.Icon;
			icon.enabled = owned == null;
			if (owned != null)
			{
				liveIcon.Show(puffle, owned.outfit);
				liveIcon.gameObject.SetActive(true);
			}
			else
			{
				liveIcon.gameObject.SetActive(false);
			}
			nameText.text = ((owned != null) ? owned.name : Service.Get<Localizer>().GetTokenTranslation(puffle.NameToken));
			priceText.text = puffle.Cost.ToString();
			priceTag.SetActive(owned == null);
			accessibility.CustomToken = puffle.NameToken;
			gameObject.SetActive(true);
		}

		public void Hide()
		{
			gameObject.SetActive(false);
		}

		public void SetState(bool isSelected, bool isEquipped)
		{
			selectedBackground.SetActive(isSelected);
			equippedBadge.SetActive(isEquipped);
		}

		private void Awake()
		{
			button.onClick.AddListener(onButtonClicked);
		}

		private void OnDestroy()
		{
			button.onClick.RemoveListener(onButtonClicked);
		}

		private void onButtonClicked()
		{
			onSelected(this);
		}
	}
}
