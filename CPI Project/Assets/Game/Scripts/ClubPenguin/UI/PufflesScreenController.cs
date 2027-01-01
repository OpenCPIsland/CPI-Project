using ClubPenguin.Core;
using ClubPenguin.Input;
using ClubPenguin.Net;
using ClubPenguin.Net.Domain;
using ClubPenguin.Puffles;
using DevonLocalization.Core;
using Disney.Kelowna.Common;
using Disney.LaunchPadFramework;
using Disney.MobileNetwork;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ClubPenguin.UI
{
	public class PufflesScreenController : MonoBehaviour, IPointerClickHandler
	{
		private const string NOT_ENOUGH_COINS_TOKEN = "PufflesScreen.NotEnoughCoinsText";

		private const string EQUIPPED_TOKEN = "PufflesScreen.EquippedText";

		private const string UNAVAILABLE_TOKEN = "PufflesScreen.UnavailableText";

		private const float DETAILS_SLOT_GAP = 32f;

		private const float DETAILS_SIDE_MARGIN = 40f;

		private const float DETAILS_TOP_MARGIN = 224f;

		private const float DETAILS_BOTTOM_MARGIN = 50f;

		[SerializeField]
		private TextMeshProUGUI coinsText;

		[SerializeField]
		private CanvasGroup content;

		[Header("Tabs")]
		[SerializeField]
		private GameObject adoptTabSelected;

		[SerializeField]
		private GameObject myPufflesTabSelected;

		[Header("Slots")]
		[SerializeField]
		private PufflesScreenSlot slotPrefab;

		[SerializeField]
		private Transform slotContainer;

		[SerializeField]
		private ScrollRect slotScroll;

		[SerializeField]
		private GameObject emptyText;

		[Header("Details")]
		[SerializeField]
		private RectTransform details;

		[SerializeField]
		private RectTransform detailsArea;

		[SerializeField]
		private RectTransform topArrow;

		[SerializeField]
		private RectTransform bottomArrow;

		[SerializeField]
		private GameObject info;

		[SerializeField]
		private PufflePreview preview;

		[SerializeField]
		private TextMeshProUGUI nameText;

		[SerializeField]
		private TextMeshProUGUI typeText;

		[SerializeField]
		private TextMeshProUGUI statusText;

		[SerializeField]
		private GameObject buyButton;

		[SerializeField]
		private GameObject buyDisabledButton;

		[SerializeField]
		private TextMeshProUGUI[] priceTexts;

		[SerializeField]
		private GameObject equipButton;

		[SerializeField]
		private GameObject unequipButton;

		[SerializeField]
		private GameObject renameButton;

		[Header("Naming")]
		[SerializeField]
		private GameObject namingPanel;

		[SerializeField]
		private GameObject detailsCloseButton;

		[SerializeField]
		private InputField nameInput;

		[SerializeField]
		private Button nameConfirmButton;

		private readonly List<PufflesScreenSlot> slots = new List<PufflesScreenSlot>();

		private EventChannel eventChannel;

		private Localizer localizer;

		private CoinsData coinsData;

		private PuffleInventory inventory;

		private PufflesScreenSlot selected;

		private bool showingOwned;

		private bool isNaming;

		private bool requestFailed;

		private bool cancelInputSuppressed;

		private int coins;

		public void OnPointerClick(PointerEventData eventData)
		{
			if (selected != null && !isNaming && !eventData.dragging && !RectTransformUtility.RectangleContainsScreenPoint(details, eventData.position, eventData.pressEventCamera))
			{
				select(selected);
			}
		}

		public void OnDetailsCloseButtonClicked()
		{
			if (selected != null)
			{
				select(selected);
			}
		}

		public void OnCloseButtonClicked()
		{
			DisneyStoreAudioUtils.PlayClose();
			Destroy(gameObject);
		}

		public void OnAdoptTabClicked()
		{
			showTab(false, null);
		}

		public void OnMyPufflesTabClicked()
		{
			showTab(true, null);
		}

		public void OnBuyButtonClicked()
		{
			startNaming(string.Empty);
		}

		public void OnRenameButtonClicked()
		{
			startNaming(selected.Owned.name);
		}

		public void OnEquipButtonClicked()
		{
			setBusy(true);
			Service.Get<INetworkServicesManager>().PlayerStateService.EquipPuffle(selected.Owned.id);
		}

		public void OnUnequipButtonClicked()
		{
			setBusy(true);
			Service.Get<INetworkServicesManager>().PlayerStateService.EquipPuffle(string.Empty);
		}

		public void OnNameConfirmClicked()
		{
			string puffleName = nameInput.text.Trim();
			if (puffleName.Length == 0)
			{
				return;
			}
			setBusy(true);
			if (selected.Owned != null)
			{
				Service.Get<INetworkServicesManager>().PlayerStateService.RenamePuffle(selected.Owned.id, puffleName);
			}
			else
			{
				Service.Get<INetworkServicesManager>().PlayerStateService.PurchasePuffle(selected.Puffle.Id, puffleName, selected.Puffle.Cost);
			}
		}

		public void OnNameCancelClicked()
		{
			isNaming = false;
			refresh();
		}

		private void Awake()
		{
			localizer = Service.Get<Localizer>();
			eventChannel = new EventChannel(Service.Get<EventDispatcher>());
			eventChannel.AddListener<PlayerStateServiceEvents.PuffleInventoryReceived>(onInventoryReceived);
			eventChannel.AddListener<PlayerStateServiceEvents.PufflePurchased>(onPufflePurchased);
			eventChannel.AddListener<PlayerStateServiceEvents.PuffleRequestFailed>(onRequestFailed);
			nameInput.onValidateInput = validateNameCharacter;
			nameInput.onValueChanged.AddListener(onNameChanged);
			nameInput.onSubmit.AddListener(onNameSubmitted);
		}

		private void Start()
		{
			CPDataEntityCollection dataEntityCollection = Service.Get<CPDataEntityCollection>();
			coinsData = dataEntityCollection.GetComponent<CoinsData>(dataEntityCollection.LocalPlayerHandle);
			coinsData.OnCoinsChanged += setCoins;
			details.gameObject.SetActive(false);
			emptyText.SetActive(false);
			setCoins(coinsData.Coins);
			setBusy(true);
			Service.Get<INetworkServicesManager>().PlayerStateService.GetPuffleInventory();
		}

		private void OnEnable()
		{
			setCancelInputSuppressed(true);
		}

		private void OnDisable()
		{
			setCancelInputSuppressed(false);
		}

		private void setCancelInputSuppressed(bool suppress)
		{
			if (cancelInputSuppressed == suppress || !Service.IsSet<InputService>())
			{
				return;
			}
			ControlScheme controlScheme = Service.Get<InputService>().ControlScheme;
			if (controlScheme == null)
			{
				return;
			}
			cancelInputSuppressed = suppress;
			if (controlScheme.Cancel != null)
			{
				controlScheme.Cancel.Suppress(suppress);
			}
			if (controlScheme.UI_Cancel != null)
			{
				controlScheme.UI_Cancel.Suppress(suppress);
			}
		}

		private void OnDestroy()
		{
			eventChannel.RemoveAllListeners();
			if (coinsData != null)
			{
				coinsData.OnCoinsChanged -= setCoins;
			}
		}

		private bool onInventoryReceived(PlayerStateServiceEvents.PuffleInventoryReceived evt)
		{
			bool isFirst = inventory == null;
			receive(evt.Inventory);
			if (isFirst)
			{
				showTab(false, null);
			}
			else
			{
				showTab(showingOwned, (selected != null && selected.Owned != null) ? selected.Owned.id : null);
			}
			return false;
		}

		private bool onPufflePurchased(PlayerStateServiceEvents.PufflePurchased evt)
		{
			receive(evt.Purchase.inventory);
			if (string.IsNullOrEmpty(evt.Purchase.purchasedId))
			{
				setCoins(evt.Purchase.newCoinTotal);
				return false;
			}
			showTab(true, evt.Purchase.purchasedId);
			return false;
		}

		private bool onRequestFailed(PlayerStateServiceEvents.PuffleRequestFailed evt)
		{
			if (inventory == null)
			{
				receive(new PuffleInventory
				{
					puffles = new List<OwnedPuffle>()
				});
				requestFailed = true;
				showTab(false, null);
				return false;
			}
			setBusy(false);
			requestFailed = true;
			isNaming = false;
			refresh();
			return false;
		}

		private void receive(PuffleInventory received)
		{
			inventory = received;
			requestFailed = false;
			isNaming = false;
			setBusy(false);
		}

		private void showTab(bool owned, string selectedId)
		{
			bool tabChanged = showingOwned != owned;
			showingOwned = owned;
			isNaming = false;
			adoptTabSelected.SetActive(!owned);
			myPufflesTabSelected.SetActive(owned);
			PuffleDefinition previous = (selected != null && !owned && !tabChanged) ? selected.Puffle : null;
			selected = null;
			int count = owned ? showOwnedSlots(selectedId) : showAdoptSlots(previous);
			for (int i = count; i < slots.Count; i++)
			{
				slots[i].Hide();
			}
			emptyText.SetActive(owned && count == 0);
			if (tabChanged)
			{
				slotScroll.verticalNormalizedPosition = 1f;
			}
			refresh();
		}

		private int showAdoptSlots(PuffleDefinition previous)
		{
			IList<PuffleDefinition> puffles = PuffleCatalog.Instance.Puffles;
			for (int i = 0; i < puffles.Count; i++)
			{
				PufflesScreenSlot slot = getSlot(i);
				slot.Show(puffles[i], null, select);
				if (puffles[i] == previous)
				{
					selected = slot;
				}
			}
			return puffles.Count;
		}

		private int showOwnedSlots(string selectedId)
		{
			int count = 0;
			for (int i = 0; i < inventory.puffles.Count; i++)
			{
				PuffleDefinition puffle = PuffleCatalog.Instance.Find(inventory.puffles[i].puffleId);
				if (puffle != null)
				{
					PufflesScreenSlot slot = getSlot(count);
					slot.Show(puffle, inventory.puffles[i], select);
					count++;
					if (inventory.puffles[i].id == selectedId)
					{
						selected = slot;
					}
				}
			}
			return count;
		}

		private PufflesScreenSlot getSlot(int index)
		{
			if (index == slots.Count)
			{
				slots.Add(Instantiate(slotPrefab, slotContainer, false));
			}
			return slots[index];
		}

		private void select(PufflesScreenSlot slot)
		{
			selected = ((slot != selected) ? slot : null);
			isNaming = false;
			requestFailed = false;
			refresh();
		}

		private void refresh()
		{
			for (int i = 0; i < slots.Count; i++)
			{
				slots[i].SetState(slots[i] == selected, isEquipped(slots[i].Owned));
			}
			details.gameObject.SetActive(selected != null);
			if (selected == null)
			{
				return;
			}
			OwnedPuffle owned = selected.Owned;
			bool canAfford = coins >= selected.Puffle.Cost;
			string typeName = localizer.GetTokenTranslation(selected.Puffle.NameToken);
			preview.Show(selected.Puffle, (owned != null) ? owned.outfit : null);
			nameText.text = ((owned != null) ? owned.name : typeName);
			typeText.text = ((owned != null) ? typeName : string.Empty);
			for (int i = 0; i < priceTexts.Length; i++)
			{
				priceTexts[i].text = selected.Puffle.Cost.ToString();
			}
			statusText.text = getStatus(owned, canAfford);
			info.SetActive(!isNaming);
			namingPanel.SetActive(isNaming);
			detailsCloseButton.SetActive(!isNaming);
			buyButton.SetActive(!isNaming && owned == null && canAfford);
			buyDisabledButton.SetActive(!isNaming && owned == null && !canAfford);
			equipButton.SetActive(!isNaming && owned != null && !isEquipped(owned));
			unequipButton.SetActive(!isNaming && isEquipped(owned));
			renameButton.SetActive(!isNaming && owned != null);
			Canvas.ForceUpdateCanvases();
			scrollToSelected();
			placeDetails();
		}

		private void LateUpdate()
		{
			if (selected != null)
			{
				placeDetails();
			}
		}

		private void scrollToSelected()
		{
			RectTransform slot = (RectTransform)selected.transform;
			float highest = -slot.offsetMax.y;
			float lowest = Mathf.Min(highest, -slot.offsetMin.y - slotScroll.viewport.rect.height);
			Vector2 position = slotScroll.content.anchoredPosition;
			position.y = Mathf.Clamp(position.y, lowest, highest);
			slotScroll.content.anchoredPosition = position;
		}

		private void placeDetails()
		{
			RectTransform slot = (RectTransform)selected.transform;
			Vector2 slotCenter = detailsArea.InverseTransformPoint(slot.TransformPoint(slot.rect.center));
			Rect area = detailsArea.rect;
			Vector2 size = details.rect.size;
			float scale = Mathf.Clamp((area.width - DETAILS_SIDE_MARGIN * 2f) / size.x, 0.25f, 1f);
			details.localScale = new Vector3(scale, scale, 1f);
			float slotOffset = slot.rect.height * 0.5f + DETAILS_SLOT_GAP * scale;
			Vector2 halfSize = size * 0.5f * scale;
			float lowest = area.yMin + DETAILS_BOTTOM_MARGIN + halfSize.y;
			float highest = area.yMax - DETAILS_TOP_MARGIN - halfSize.y;
			float x = Mathf.Clamp(slotCenter.x, area.xMin + DETAILS_SIDE_MARGIN + halfSize.x, area.xMax - DETAILS_SIDE_MARGIN - halfSize.x);
			float y = slotCenter.y - slotOffset - halfSize.y;
			bool isBelow = y >= lowest;
			if (!isBelow)
			{
				y = slotCenter.y + slotOffset + halfSize.y;
			}
			details.anchoredPosition = new Vector2(x, Mathf.Clamp(y, lowest, highest)) - area.center;
			RectTransform arrow = (isBelow ? topArrow : bottomArrow);
			topArrow.gameObject.SetActive(isBelow);
			bottomArrow.gameObject.SetActive(!isBelow);
			arrow.anchoredPosition = new Vector2((slotCenter.x - x) / scale, arrow.anchoredPosition.y);
		}

		private string getStatus(OwnedPuffle owned, bool canAfford)
		{
			if (requestFailed)
			{
				return localizer.GetTokenTranslation(UNAVAILABLE_TOKEN);
			}
			if (owned == null && !canAfford)
			{
				return localizer.GetTokenTranslation(NOT_ENOUGH_COINS_TOKEN);
			}
			if (isEquipped(owned))
			{
				return localizer.GetTokenTranslation(EQUIPPED_TOKEN);
			}
			return string.Empty;
		}

		private bool isEquipped(OwnedPuffle owned)
		{
			return owned != null && owned.id == inventory.equippedId;
		}

		private void startNaming(string currentName)
		{
			isNaming = true;
			requestFailed = false;
			nameInput.text = currentName;
			nameConfirmButton.interactable = currentName.Length > 0;
			refresh();
			StartCoroutine(focusNameInput());
		}

		private IEnumerator focusNameInput()
		{
			yield return null;
			nameInput.Select();
			nameInput.ActivateInputField();
			yield return null;
			nameInput.MoveTextEnd(false);
		}

		private void onNameChanged(string text)
		{
			nameConfirmButton.interactable = text.Trim().Length > 0;
		}

		private void onNameSubmitted(string text)
		{
			OnNameConfirmClicked();
		}

		private char validateNameCharacter(string text, int index, char character)
		{
			return (char.IsLetterOrDigit(character) || character == ' ' || character == '-' || character == '\'') ? character : '\0';
		}

		private void setCoins(int newCoins)
		{
			coins = newCoins;
			coinsText.text = newCoins.ToString();
			if (inventory != null)
			{
				refresh();
			}
		}

		private void setBusy(bool isBusy)
		{
			content.interactable = !isBusy;
		}
	}
}
