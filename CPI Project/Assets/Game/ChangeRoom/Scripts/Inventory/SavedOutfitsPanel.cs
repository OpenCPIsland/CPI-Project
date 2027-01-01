using ClubPenguin.Avatar;
using ClubPenguin.Core;
using ClubPenguin.Gui;
using ClubPenguin.Net;
using ClubPenguin.Net.Domain;
using ClubPenguin.UI;
using Disney.Kelowna.Common;
using Disney.LaunchPadFramework;
using Disney.MobileNetwork;
using ClubPenguin.Audio;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Unity.Scripting.LifecycleManagement;

namespace ClubPenguin.ClothingDesigner.Inventory
{
	[NoAutoStaticsCleanup]
	[RequireComponent(typeof(ImageBuilderCameraData))]
	public class SavedOutfitsPanel : MonoBehaviour
	{
		private struct OutfitPreview
		{
			public GameObject Cell;

			public GameObject Avatar;

			public ModelRenderer Renderer;

			public bool HoldsLightingRig;

			public Image Outline;

			public HashSet<long> Parts;

			public bool HasColour;

			public int Colour;

			public RawImage Preview;

			public DCustomEquipment[] Equipment;

			public Color BodyColor;

			public int Token;

			public bool Requested;

			public int Slot;
		}

		private static PrefabContentKey uiAvatarPrefabContentKey = new PrefabContentKey("Prefabs/UIAvatarPenguin");

		[SerializeField]
		private Button savedOutfitsButton;

		[SerializeField]
		private GameObject equipmentList;

		[SerializeField]
		private GameObject noInventoryPanel;

		[SerializeField]
		private GameObject panel;

		[SerializeField]
		private Transform content;

		[SerializeField]
		private Button addButton;

		[SerializeField]
		private GameObject outfitTemplate;

		[SerializeField]
		private string previewName = "Preview";

		[SerializeField]
		private RectTransform viewport;

		[SerializeField]
		private GameObject scrollbarRoot;

		[SerializeField]
		private Color selectedOutlineColor = Color.white;

		[SerializeField]
		private Color outlineColor = new Color(1f, 1f, 1f, 0f);

		private InventoryEquipmentModel model;

		private ImageBuilderCameraData cameraData;

		private EventChannel inventoryEventChannel;

		private EventDispatcher dispatcher;

		private GameObject avatarPrefab;

		private bool isLoadingAvatarPrefab;

		private bool isShowing;

		private bool noInventoryWasActive;

		private List<SavedOutfit> savedOutfits = new List<SavedOutfit>();

		private readonly List<OutfitPreview> previews = new List<OutfitPreview>();

		private int renderVersion;

		private bool isEditStateActive;

		private Dictionary<int, Color> avatarColors;

		private readonly List<GameObject> pendingAvatars = new List<GameObject>();

		private readonly Vector3[] corners = new Vector3[4];

		private int selectedSlot = -1;

		public void Init(InventoryEquipmentModel model)
		{
			this.model = model;
			cameraData = GetComponent<ImageBuilderCameraData>();
			dispatcher = Service.Get<EventDispatcher>();
			if (outfitTemplate != null)
			{
				outfitTemplate.SetActive(false);
			}
			if (panel != null)
			{
				panel.SetActive(false);
			}
			if (scrollbarRoot != null)
			{
				scrollbarRoot.SetActive(false);
			}
			if (savedOutfitsButton != null)
			{
				savedOutfitsButton.gameObject.SetActive(true);
				TintToggleGroupButton tint = savedOutfitsButton.GetComponent<TintToggleGroupButton>();
				if (tint != null)
				{
					tint.SetTint(false);
				}
				savedOutfitsButton.onClick.AddListener(show);
			}
			if (addButton != null)
			{
				addButton.onClick.AddListener(saveCurrentOutfit);
			}
			inventoryEventChannel = new EventChannel(InventoryContext.EventBus);
			inventoryEventChannel.AddListener<ClothingDesignerUIEvents.ShowAllTemplates>(onShowAllTemplates);
			inventoryEventChannel.AddListener<ClothingDesignerUIEvents.ShowEquippedItems>(onShowEquippedItems);
			inventoryEventChannel.AddListener<ClothingDesignerUIEvents.ShowHiddenItems>(onShowHiddenItems);
			inventoryEventChannel.AddListener<ClothingDesignerUIEvents.CategoryChange>(onCategoryChange);
			inventoryEventChannel.AddListener<ClothingDesignerUIEvents.ShowPuffleOutfits>(onShowPuffleOutfits);
			inventoryEventChannel.AddListener<InventoryModelEvents.DisplayedInventoryUpdated>(onDisplayedInventoryUpdated);
			inventoryEventChannel.AddListener<InventoryModelEvents.CurrentAvatarEquipmentChanged>(onCurrentAvatarEquipmentChanged);
			dispatcher.AddListener<SavedOutfitServiceEvents.SavedOutfitsLoaded>(onSavedOutfitsLoaded);
			dispatcher.AddListener<SavedOutfitServiceEvents.SavedOutfitUpdated>(onSavedOutfitUpdated);
			dispatcher.AddListener<EditableItemEvents.EditStateChanged>(onEditStateChanged);
		}

		private bool onEditStateChanged(EditableItemEvents.EditStateChanged evt)
		{
			isEditStateActive = evt.IsEditStateActive;
			for (int i = 0; i < previews.Count; i++)
			{
				if (previews[i].Cell != null)
				{
					SavedOutfitCell outfitCell = previews[i].Cell.GetComponent<SavedOutfitCell>();
					if (outfitCell != null)
					{
						outfitCell.SetEditable(isEditStateActive);
					}
				}
			}
			return false;
		}

		private void show()
		{
			if (isShowing)
			{
				return;
			}
			isShowing = true;
			InventoryContext.EventBus.DispatchEvent(default(ClothingDesignerUIEvents.ShowSavedOutfits));
			if (equipmentList != null)
			{
				equipmentList.SetActive(false);
			}
			if (noInventoryPanel != null)
			{
				noInventoryWasActive = noInventoryPanel.activeSelf;
				noInventoryPanel.SetActive(false);
			}
			if (panel != null)
			{
				panel.SetActive(true);
			}
			if (scrollbarRoot != null)
			{
				scrollbarRoot.SetActive(true);
			}
			rebuildPreviews();
			Service.Get<INetworkServicesManager>().SavedOutfitService.GetSavedOutfits();
		}

		private void hide()
		{
			if (!isShowing)
			{
				return;
			}
			isShowing = false;
			clearPreviews();
			if (panel != null)
			{
				panel.SetActive(false);
			}
			if (scrollbarRoot != null)
			{
				scrollbarRoot.SetActive(false);
			}
			if (equipmentList != null)
			{
				equipmentList.SetActive(true);
			}
			if (noInventoryPanel != null)
			{
				noInventoryPanel.SetActive(noInventoryWasActive);
			}
		}

		private bool onShowAllTemplates(ClothingDesignerUIEvents.ShowAllTemplates evt)
		{
			hide();
			return false;
		}

		private bool onShowEquippedItems(ClothingDesignerUIEvents.ShowEquippedItems evt)
		{
			hide();
			return false;
		}

		private bool onShowHiddenItems(ClothingDesignerUIEvents.ShowHiddenItems evt)
		{
			hide();
			return false;
		}

		private bool onCategoryChange(ClothingDesignerUIEvents.CategoryChange evt)
		{
			hide();
			return false;
		}

		private bool onShowPuffleOutfits(ClothingDesignerUIEvents.ShowPuffleOutfits evt)
		{
			hide();
			return false;
		}

		private bool onDisplayedInventoryUpdated(InventoryModelEvents.DisplayedInventoryUpdated evt)
		{
			if (isShowing && noInventoryPanel != null)
			{
				noInventoryWasActive = noInventoryPanel.activeSelf;
				noInventoryPanel.SetActive(false);
			}
			return false;
		}

		private bool onCurrentAvatarEquipmentChanged(InventoryModelEvents.CurrentAvatarEquipmentChanged evt)
		{
			if (isShowing)
			{
				refreshSelection();
			}
			return false;
		}

		private HashSet<long> getOwnedParts(SavedOutfit savedOutfit)
		{
			HashSet<long> parts = new HashSet<long>();
			if (savedOutfit.parts != null)
			{
				for (int i = 0; i < savedOutfit.parts.Length; i++)
				{
					if (model.InventoryData.Inventory.ContainsKey(savedOutfit.parts[i]))
					{
						parts.Add(savedOutfit.parts[i]);
					}
				}
			}
			return parts;
		}

		private void refreshSelection()
		{
			if (model == null)
			{
				return;
			}
			HashSet<long> current = new HashSet<long>(model.InventoryData.CurrentAvatarEquipment);
			int currentColour;
			bool hasCurrentColour = tryGetCurrentColour(out currentColour);
			int highlighted = -1;
			for (int i = 0; i < previews.Count; i++)
			{
				bool colourMatches = !previews[i].HasColour || (hasCurrentColour && previews[i].Colour == currentColour);
				if (previews[i].Parts != null && previews[i].Parts.SetEquals(current) && colourMatches)
				{
					if (highlighted < 0 || previews[i].Slot == selectedSlot)
					{
						highlighted = i;
					}
				}
			}
			for (int i = 0; i < previews.Count; i++)
			{
				if (previews[i].Outline != null)
				{
					previews[i].Outline.color = (i == highlighted) ? selectedOutlineColor : outlineColor;
				}
			}
		}

		private Dictionary<int, Color> getAvatarColors()
		{
			if (avatarColors == null)
			{
				avatarColors = new Dictionary<int, Color>();
				Dictionary<int, AvatarColorDefinition> definitions = Service.Get<GameData>().Get<Dictionary<int, AvatarColorDefinition>>();
				if (definitions != null)
				{
					foreach (KeyValuePair<int, AvatarColorDefinition> definition in definitions)
					{
						Color color;
						if (definition.Value != null && ColorUtility.TryParseHtmlString("#" + definition.Value.Color, out color))
						{
							avatarColors[definition.Value.ColorId] = color;
						}
					}
				}
			}
			return avatarColors;
		}

		private bool tryGetCurrentColour(out int colourId)
		{
			colourId = 0;
			if (model == null)
			{
				return false;
			}
			Color current = model.PenguinBodyColor;
			float closest = 0.0005f;
			bool found = false;
			foreach (KeyValuePair<int, Color> avatarColor in getAvatarColors())
			{
				float difference = Mathf.Abs(avatarColor.Value.r - current.r) + Mathf.Abs(avatarColor.Value.g - current.g) + Mathf.Abs(avatarColor.Value.b - current.b);
				if (difference < closest || (!found && difference < 0.02f))
				{
					closest = difference;
					colourId = avatarColor.Key;
					found = true;
				}
			}
			return found;
		}

		private Color getOutfitBodyColor(SavedOutfit savedOutfit)
		{
			Color color;
			if (savedOutfit.hasColour && getAvatarColors().TryGetValue(savedOutfit.colour, out color))
			{
				return color;
			}
			return model.PenguinBodyColor;
		}

		private void applyOutfitColour(SavedOutfit savedOutfit)
		{
			Color color;
			if (!savedOutfit.hasColour || !getAvatarColors().TryGetValue(savedOutfit.colour, out color))
			{
				return;
			}
			int currentColour;
			if (tryGetCurrentColour(out currentColour) && currentColour == savedOutfit.colour)
			{
				return;
			}
			AvatarDetailsData avatarDetailsData;
			if (!model.LocalPlayerInfo.IsNull && Service.Get<CPDataEntityCollection>().TryGetComponent(model.LocalPlayerInfo, out avatarDetailsData))
			{
				avatarDetailsData.BodyColor = color;
			}
			InventoryAvatarController avatarController = Object.FindAnyObjectByType<InventoryAvatarController>();
			if (avatarController != null)
			{
				avatarController.Model.BodyColor = color;
			}
			ClubPenguin.Net.Domain.Profile profile = new ClubPenguin.Net.Domain.Profile();
			profile.colour = savedOutfit.colour;
			Service.Get<INetworkServicesManager>().PlayerStateService.SetProfile(profile);
		}

		private bool onSavedOutfitsLoaded(SavedOutfitServiceEvents.SavedOutfitsLoaded evt)
		{
			savedOutfits = (evt.SavedOutfits != null) ? new List<SavedOutfit>(evt.SavedOutfits) : new List<SavedOutfit>();
			savedOutfits.Sort((SavedOutfit a, SavedOutfit b) => a.outfitSlot.CompareTo(b.outfitSlot));
			if (isShowing)
			{
				rebuildPreviews();
			}
			return false;
		}

		private bool onSavedOutfitUpdated(SavedOutfitServiceEvents.SavedOutfitUpdated evt)
		{
			Service.Get<INetworkServicesManager>().SavedOutfitService.GetSavedOutfits();
			return false;
		}

		private void saveCurrentOutfit()
		{
			if (model == null)
			{
				return;
			}
			int nextSlot = 0;
			for (int i = 0; i < savedOutfits.Count; i++)
			{
				if (savedOutfits[i].outfitSlot >= nextSlot)
				{
					nextSlot = savedOutfits[i].outfitSlot + 1;
				}
			}
			SavedOutfit savedOutfit = default(SavedOutfit);
			savedOutfit.outfitSlot = nextSlot;
			savedOutfit.parts = model.InventoryData.CurrentAvatarEquipment.ToArray();
			savedOutfit.hasColour = tryGetCurrentColour(out savedOutfit.colour);
			savedOutfits.Add(savedOutfit);
			selectedSlot = nextSlot;
			Service.Get<INetworkServicesManager>().SavedOutfitService.SaveSavedOutfit(savedOutfit);
			EventManager.Instance.PostEvent("SFX/UI/ClothingDesigner/ButtonAdd", EventAction.PlaySound);
			rebuildPreviews();
		}

		private void wearOutfit(SavedOutfit savedOutfit)
		{
			if (model == null)
			{
				return;
			}
			selectedSlot = savedOutfit.outfitSlot;
			HashSet<long> outfitIds = getOwnedParts(savedOutfit);
			List<long> currentIds = new List<long>(model.InventoryData.CurrentAvatarEquipment);
			for (int i = 0; i < currentIds.Count; i++)
			{
				if (!outfitIds.Contains(currentIds[i]))
				{
					model.RequestRemoveEquipment(currentIds[i]);
				}
			}
			foreach (long outfitId in outfitIds)
			{
				if (!model.InventoryData.CurrentAvatarEquipment.Contains(outfitId))
				{
					model.AddEquipmentToOutfit(outfitId);
				}
			}
			applyOutfitColour(savedOutfit);
			refreshSelection();
			EventManager.Instance.PostEvent("SFX/UI/ClothingDesigner/ButtonAdd", EventAction.PlaySound);
		}

		private DCustomEquipment[] getOutfitEquipment(SavedOutfit savedOutfit)
		{
			List<DCustomEquipment> equipment = new List<DCustomEquipment>();
			if (savedOutfit.parts != null)
			{
				for (int i = 0; i < savedOutfit.parts.Length; i++)
				{
					InventoryIconModel<DCustomEquipment> iconModel;
					if (model.InventoryData.Inventory.TryGetValue(savedOutfit.parts[i], out iconModel))
					{
						DCustomEquipment data = iconModel.Data;
						data.Name = data.Name.ToLower();
						equipment.Add(data);
					}
				}
			}
			return equipment.ToArray();
		}

		private void rebuildPreviews()
		{
			clearPreviews();
			if (outfitTemplate == null || content == null)
			{
				return;
			}
			for (int i = 0; i < savedOutfits.Count; i++)
			{
				SavedOutfit savedOutfit = savedOutfits[i];
				GameObject cell = Object.Instantiate(outfitTemplate, content, false);
				cell.name = "SavedOutfit_" + savedOutfit.outfitSlot;
				cell.SetActive(true);
				Button button = cell.GetComponent<Button>();
				SavedOutfitCell outfitCell = cell.GetComponent<SavedOutfitCell>();
				if (button != null)
				{
					button.onClick.AddListener(delegate
					{
						wearOutfit(savedOutfit);
					});
				}
				if (outfitCell != null)
				{
					if (outfitCell.DeleteButton != null)
					{
						outfitCell.DeleteButton.onClick.AddListener(delegate
						{
							deleteOutfit(savedOutfit);
						});
					}
					outfitCell.SetEditable(isEditStateActive);
				}
				RawImage preview = findPreview(cell);
				if (preview != null)
				{
					preview.texture = null;
					preview.enabled = false;
				}
				OutfitPreview outfitPreview = default(OutfitPreview);
				outfitPreview.Cell = cell;
				outfitPreview.Outline = cell.GetComponent<Image>();
				outfitPreview.Parts = getOwnedParts(savedOutfit);
				outfitPreview.HasColour = savedOutfit.hasColour;
				outfitPreview.Colour = savedOutfit.colour;
				outfitPreview.Slot = savedOutfit.outfitSlot;
				outfitPreview.Preview = preview;
				outfitPreview.Equipment = getOutfitEquipment(savedOutfit);
				outfitPreview.BodyColor = getOutfitBodyColor(savedOutfit);
				previews.Add(outfitPreview);
			}
			refreshSelection();
		}

		private void LateUpdate()
		{
			if (!isShowing || previews.Count == 0)
			{
				return;
			}
			RectTransform view = (viewport != null) ? viewport : (content.parent as RectTransform);
			if (view == null)
			{
				return;
			}
			Rect viewRect = getWorldRect(view);
			for (int i = 0; i < previews.Count; i++)
			{
				OutfitPreview outfitPreview = previews[i];
				if (outfitPreview.Cell == null)
				{
					continue;
				}
				Rect cellRect = getWorldRect((RectTransform)outfitPreview.Cell.transform);
				Rect expanded = new Rect(viewRect.xMin - cellRect.width, viewRect.yMin - cellRect.height, viewRect.width + cellRect.width * 2f, viewRect.height + cellRect.height * 2f);
				bool visible = expanded.Overlaps(cellRect);
				if (!visible && outfitPreview.Requested)
				{
					stopPreview(i);
				}
				else if (visible && !outfitPreview.Requested)
				{
					startPreview(i);
				}
			}
		}

		private Rect getWorldRect(RectTransform rectTransform)
		{
			rectTransform.GetWorldCorners(corners);
			return new Rect(corners[0].x, corners[0].y, corners[2].x - corners[0].x, corners[2].y - corners[0].y);
		}

		private void startPreview(int index)
		{
			OutfitPreview outfitPreview = previews[index];
			outfitPreview.Token++;
			outfitPreview.Requested = true;
			previews[index] = outfitPreview;
			CoroutineRunner.Start(renderPreview(index, outfitPreview.Token, renderVersion), this, "SavedOutfitPreview");
		}

		private void stopPreview(int index)
		{
			OutfitPreview outfitPreview = previews[index];
			outfitPreview.Token++;
			outfitPreview.Requested = false;
			releasePreview(ref outfitPreview);
			previews[index] = outfitPreview;
		}

		private void releasePreview(ref OutfitPreview outfitPreview)
		{
			if (outfitPreview.Renderer != null)
			{
				outfitPreview.Renderer.Destroy();
				outfitPreview.Renderer = null;
			}
			if (outfitPreview.Avatar != null)
			{
				Object.Destroy(outfitPreview.Avatar);
				outfitPreview.Avatar = null;
			}
			if (outfitPreview.HoldsLightingRig)
			{
				IconRenderLightingRig.Release();
				outfitPreview.HoldsLightingRig = false;
			}
			if (outfitPreview.Preview != null)
			{
				outfitPreview.Preview.texture = null;
				outfitPreview.Preview.enabled = false;
			}
		}

		private bool isCurrent(int index, int token, int version)
		{
			return version == renderVersion && index < previews.Count && previews[index].Token == token && previews[index].Requested;
		}

		private void deleteOutfit(SavedOutfit savedOutfit)
		{
			for (int i = 0; i < savedOutfits.Count; i++)
			{
				if (savedOutfits[i].outfitSlot == savedOutfit.outfitSlot)
				{
					savedOutfits.RemoveAt(i);
					break;
				}
			}
			Service.Get<INetworkServicesManager>().SavedOutfitService.DeleteSavedOutfit(savedOutfit.outfitSlot);
			rebuildPreviews();
		}

		private RawImage findPreview(GameObject cell)
		{
			RawImage[] images = cell.GetComponentsInChildren<RawImage>(true);
			for (int i = 0; i < images.Length; i++)
			{
				if (images[i].gameObject.name == previewName)
				{
					return images[i];
				}
			}
			return (images.Length > 0) ? images[0] : null;
		}

		private IEnumerator renderPreview(int index, int token, int version)
		{
			while (avatarPrefab == null && isLoadingAvatarPrefab)
			{
				yield return null;
			}
			if (avatarPrefab == null)
			{
				isLoadingAvatarPrefab = true;
				AssetRequest<GameObject> assetRequest = Content.LoadAsync(uiAvatarPrefabContentKey);
				yield return assetRequest;
				avatarPrefab = assetRequest.Asset;
				isLoadingAvatarPrefab = false;
			}
			if (avatarPrefab == null || !isCurrent(index, token, version))
			{
				yield break;
			}
			OutfitPreview request = previews[index];
			GameObject avatarInstance = Object.Instantiate(avatarPrefab);
			pendingAvatars.Add(avatarInstance);
			IconRenderLightingRig lightingRig = IconRenderLightingRig.Acquire();
			while (!lightingRig.IsReady)
			{
				yield return null;
			}
			if (!isCurrent(index, token, version))
			{
				discardPending(avatarInstance);
				yield break;
			}
			DCustomOutfit outfit = default(DCustomOutfit);
			outfit.Equipment = request.Equipment;
			AvatarModel avatarModel = avatarInstance.GetComponent<AvatarModel>();
			yield return AvatarRenderer.RenderOutfit(outfit, avatarModel.BeakColor, request.BodyColor, avatarModel.BellyColor, cameraData, avatarInstance, delegate(ModelRenderer modelRenderer)
			{
				pendingAvatars.Remove(avatarInstance);
				if (!isCurrent(index, token, version))
				{
					modelRenderer.Destroy();
					Object.Destroy(avatarInstance);
					IconRenderLightingRig.Release();
					return false;
				}
				OutfitPreview current = previews[index];
				current.Renderer = modelRenderer;
				current.Avatar = avatarInstance;
				current.HoldsLightingRig = true;
				if (current.Preview != null)
				{
					current.Preview.texture = modelRenderer.RenderTexture;
					current.Preview.enabled = true;
				}
				previews[index] = current;
				return false;
			});
		}

		private void discardPending(GameObject avatarInstance)
		{
			if (pendingAvatars.Remove(avatarInstance))
			{
				Object.Destroy(avatarInstance);
				IconRenderLightingRig.Release();
			}
		}

		private void clearPreviews()
		{
			renderVersion++;
			CoroutineRunner.StopAllForOwner(this);
			if (avatarPrefab == null)
			{
				isLoadingAvatarPrefab = false;
			}
			for (int i = 0; i < pendingAvatars.Count; i++)
			{
				if (pendingAvatars[i] != null)
				{
					Object.Destroy(pendingAvatars[i]);
				}
				IconRenderLightingRig.Release();
			}
			pendingAvatars.Clear();
			for (int i = 0; i < previews.Count; i++)
			{
				OutfitPreview outfitPreview = previews[i];
				releasePreview(ref outfitPreview);
				if (outfitPreview.Cell != null)
				{
					Object.Destroy(outfitPreview.Cell);
				}
			}
			previews.Clear();
		}

		private void OnDestroy()
		{
			clearPreviews();
			if (savedOutfitsButton != null)
			{
				savedOutfitsButton.onClick.RemoveListener(show);
			}
			if (addButton != null)
			{
				addButton.onClick.RemoveListener(saveCurrentOutfit);
			}
			if (inventoryEventChannel != null)
			{
				inventoryEventChannel.RemoveAllListeners();
			}
			if (dispatcher != null)
			{
				dispatcher.RemoveListener<SavedOutfitServiceEvents.SavedOutfitsLoaded>(onSavedOutfitsLoaded);
				dispatcher.RemoveListener<SavedOutfitServiceEvents.SavedOutfitUpdated>(onSavedOutfitUpdated);
				dispatcher.RemoveListener<EditableItemEvents.EditStateChanged>(onEditStateChanged);
			}
		}
	}
}
