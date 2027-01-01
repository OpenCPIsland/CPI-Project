using ClubPenguin.Audio;
using ClubPenguin.Core;
using ClubPenguin.Gui;
using ClubPenguin.Net;
using ClubPenguin.Puffles;
using ClubPenguin.UI;
using Disney.Kelowna.Common;
using Disney.LaunchPadFramework;
using Disney.MobileNetwork;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ClubPenguin.ClothingDesigner.Inventory
{
	[RequireComponent(typeof(ImageBuilderCameraData))]
	public class PuffleOutfitsPanel : MonoBehaviour
	{
		private struct OutfitCell
		{
			public GameObject Cell;

			public Image Outline;

			public RawImage Preview;

			public string OutfitId;
		}

		[SerializeField]
		private Button puffleOutfitsButton;

		[SerializeField]
		private GameObject equipmentList;

		[SerializeField]
		private GameObject noInventoryPanel;

		[SerializeField]
		private GameObject panel;

		[SerializeField]
		private Transform content;

		[SerializeField]
		private GameObject outfitTemplate;

		[SerializeField]
		private string previewName = "Preview";

		[SerializeField]
		private GameObject scrollbarRoot;

		[SerializeField]
		private Color selectedOutlineColor = Color.white;

		[SerializeField]
		private Color outlineColor = new Color(1f, 1f, 1f, 0f);

		[SerializeField]
		private Vector3 puffleOffset = Vector3.zero;

		[SerializeField]
		private float puffleScale = 2.5f;

		[SerializeField]
		private int iconRenderDelayFrames = 1;

		private ImageBuilderCameraData cameraData;

		private readonly List<ModelRenderer> iconRenderers = new List<ModelRenderer>();

		private readonly List<GameObject> pendingIconPets = new List<GameObject>();

		private bool holdsLightingRig;

		private Coroutine iconRoutine;

		private EventChannel inventoryEventChannel;

		private AvatarDetailsData avatarDetailsData;

		private bool isShowing;

		private bool noInventoryWasActive;

		private readonly List<OutfitCell> cells = new List<OutfitCell>();

		private readonly List<Renderer> hiddenPenguinRenderers = new List<Renderer>();

		private PufflePet previewPet;

		private void Start()
		{
			cameraData = GetComponent<ImageBuilderCameraData>();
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
			if (puffleOutfitsButton != null)
			{
				puffleOutfitsButton.gameObject.SetActive(false);
				TintToggleGroupButton tint = puffleOutfitsButton.GetComponent<TintToggleGroupButton>();
				if (tint != null)
				{
					tint.SetTint(false);
				}
				puffleOutfitsButton.onClick.AddListener(show);
			}
			inventoryEventChannel = new EventChannel(InventoryContext.EventBus);
			inventoryEventChannel.AddListener<ClothingDesignerUIEvents.ShowAllTemplates>(onShowAllTemplates);
			inventoryEventChannel.AddListener<ClothingDesignerUIEvents.ShowEquippedItems>(onShowEquippedItems);
			inventoryEventChannel.AddListener<ClothingDesignerUIEvents.ShowHiddenItems>(onShowHiddenItems);
			inventoryEventChannel.AddListener<ClothingDesignerUIEvents.CategoryChange>(onCategoryChange);
			inventoryEventChannel.AddListener<ClothingDesignerUIEvents.ShowSavedOutfits>(onShowSavedOutfits);
			CPDataEntityCollection dataEntityCollection = Service.Get<CPDataEntityCollection>();
			if (dataEntityCollection.TryGetComponent(dataEntityCollection.LocalPlayerHandle, out avatarDetailsData))
			{
				avatarDetailsData.PlayerPuffleOutfitChanged += onPlayerPuffleOutfitChanged;
				avatarDetailsData.PlayerPuffleChanged += onPlayerPuffleChanged;
				onPlayerPuffleChanged(avatarDetailsData.PuffleId);
			}
		}

		private void onPlayerPuffleChanged(string puffleId)
		{
			bool hasPuffle = !string.IsNullOrEmpty(puffleId);
			if (puffleOutfitsButton != null)
			{
				puffleOutfitsButton.gameObject.SetActive(hasPuffle);
			}
			if (!hasPuffle)
			{
				hide();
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

		private bool onShowSavedOutfits(ClothingDesignerUIEvents.ShowSavedOutfits evt)
		{
			hide();
			return false;
		}

		private string getCurrentOutfit()
		{
			return avatarDetailsData != null ? avatarDetailsData.PuffleOutfit : null;
		}

		private void show()
		{
			if (isShowing)
			{
				return;
			}
			isShowing = true;
			InventoryContext.EventBus.DispatchEvent(default(ClothingDesignerUIEvents.ShowPuffleOutfits));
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
			buildCells();
			showPreviewPuffle();
		}

		private void hide()
		{
			if (!isShowing)
			{
				return;
			}
			isShowing = false;
			clearCells();
			hidePreviewPuffle();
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

		private void buildCells()
		{
			clearCells();
			PuffleOutfitCatalog catalog = PuffleOutfitCatalog.Instance;
			if (catalog == null || outfitTemplate == null || content == null)
			{
				return;
			}
			for (int i = 0; i < catalog.Outfits.Count; i++)
			{
				PuffleOutfitDefinition definition = catalog.Outfits[i];
				if (definition == null || string.IsNullOrEmpty(definition.Id))
				{
					continue;
				}
				string outfitId = definition.Id;
				GameObject cell = Object.Instantiate(outfitTemplate, content, false);
				cell.name = "PuffleOutfit_" + outfitId;
				cell.SetActive(true);
				Button button = cell.GetComponent<Button>();
				if (button != null)
				{
					button.onClick.AddListener(delegate
					{
						toggleOutfit(outfitId);
					});
				}
				RawImage preview = findPreview(cell);
				if (preview != null)
				{
					preview.texture = null;
					preview.enabled = false;
				}
				OutfitCell outfitCell = default(OutfitCell);
				outfitCell.Cell = cell;
				outfitCell.Outline = cell.GetComponent<Image>();
				outfitCell.Preview = preview;
				outfitCell.OutfitId = outfitId;
				cells.Add(outfitCell);
			}
			refreshSelection();
			iconRoutine = StartCoroutine(renderIcons());
		}

		private IEnumerator renderIcons()
		{
			PuffleDefinition puffle = getPreviewPuffle();
			if (puffle == null || puffle.Prefab == null || cameraData == null)
			{
				yield break;
			}
			IconRenderLightingRig lightingRig = IconRenderLightingRig.Acquire();
			holdsLightingRig = true;
			while (!lightingRig.IsReady)
			{
				yield return null;
			}
			int iconLayer = LayerMask.NameToLayer(ModelRenderer.ICON_RENDER_LAYER);
			for (int i = 0; i < cells.Count; i++)
			{
				PufflePet pet = Object.Instantiate(puffle.Prefab);
				GameObject petObject = pet.gameObject;
				pendingIconPets.Add(petObject);
				pet.ShowPreview();
				pet.SetOutfit(cells[i].OutfitId);
				Transform[] children = petObject.GetComponentsInChildren<Transform>(true);
				for (int j = 0; j < children.Length; j++)
				{
					children[j].gameObject.layer = iconLayer;
				}
				SkinnedMeshRenderer[] petRenderers = petObject.GetComponentsInChildren<SkinnedMeshRenderer>(true);
				for (int j = 0; j < petRenderers.Length; j++)
				{
					petRenderers[j].updateWhenOffscreen = true;
				}
				petObject.transform.rotation = Quaternion.Euler(cameraData.ModelRotation);
				for (int frame = 0; frame < iconRenderDelayFrames; frame++)
				{
					yield return null;
				}
				if (petObject == null || i >= cells.Count)
				{
					yield break;
				}
				pendingIconPets.Remove(petObject);
				ModelRendererConfig config = new ModelRendererConfig(petObject.transform, cameraData.ModelOffset, new Vector2(cameraData.IconSize, cameraData.IconSize));
				config.FieldOfView = cameraData.FieldOfView;
				ModelRenderer iconRenderer = new ModelRenderer(config);
				iconRenderers.Add(iconRenderer);
				if (cells[i].Preview != null)
				{
					cells[i].Preview.texture = iconRenderer.RenderTexture;
					cells[i].Preview.enabled = true;
				}
			}
			iconRoutine = null;
		}

		private void clearIcons()
		{
			if (iconRoutine != null)
			{
				StopCoroutine(iconRoutine);
				iconRoutine = null;
			}
			for (int i = 0; i < pendingIconPets.Count; i++)
			{
				if (pendingIconPets[i] != null)
				{
					Object.Destroy(pendingIconPets[i]);
				}
			}
			pendingIconPets.Clear();
			for (int i = 0; i < iconRenderers.Count; i++)
			{
				iconRenderers[i].Destroy();
			}
			iconRenderers.Clear();
			if (holdsLightingRig)
			{
				IconRenderLightingRig.Release();
				holdsLightingRig = false;
			}
		}

		private void clearCells()
		{
			clearIcons();
			for (int i = 0; i < cells.Count; i++)
			{
				if (cells[i].Cell != null)
				{
					Object.Destroy(cells[i].Cell);
				}
			}
			cells.Clear();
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

		private void refreshSelection()
		{
			string current = getCurrentOutfit();
			for (int i = 0; i < cells.Count; i++)
			{
				if (cells[i].Outline != null)
				{
					cells[i].Outline.color = (cells[i].OutfitId == current) ? selectedOutlineColor : outlineColor;
				}
			}
		}

		private void toggleOutfit(string outfitId)
		{
			string next = (outfitId == getCurrentOutfit()) ? null : outfitId;
			if (avatarDetailsData != null)
			{
				avatarDetailsData.PuffleOutfit = next;
			}
			Service.Get<INetworkServicesManager>().PlayerStateService.EquipPuffleOutfit(next);
			EventManager.Instance.PostEvent("SFX/UI/ClothingDesigner/ButtonAdd", EventAction.PlaySound);
		}

		private void onPlayerPuffleOutfitChanged(string puffleOutfit)
		{
			if (previewPet != null)
			{
				previewPet.SetOutfit(puffleOutfit);
			}
			refreshSelection();
		}

		private PuffleDefinition getPreviewPuffle()
		{
			PuffleCatalog catalog = PuffleCatalog.Instance;
			if (catalog == null)
			{
				return null;
			}
			PuffleDefinition puffle = (avatarDetailsData != null) ? catalog.Find(avatarDetailsData.PuffleId) : null;
			if (puffle == null && catalog.Puffles.Count > 0)
			{
				puffle = catalog.Puffles[0];
			}
			return puffle;
		}

		private void showPreviewPuffle()
		{
			hidePreviewPuffle();
			InventoryAvatarController avatarController = Object.FindAnyObjectByType<InventoryAvatarController>();
			PuffleDefinition puffle = getPreviewPuffle();
			if (avatarController == null || puffle == null || puffle.Prefab == null)
			{
				return;
			}
			Transform penguin = avatarController.transform;
			Renderer[] penguinRenderers = penguin.GetComponentsInChildren<Renderer>(true);
			for (int i = 0; i < penguinRenderers.Length; i++)
			{
				if (penguinRenderers[i].enabled)
				{
					penguinRenderers[i].enabled = false;
					hiddenPenguinRenderers.Add(penguinRenderers[i]);
				}
			}
			previewPet = Object.Instantiate(puffle.Prefab, penguin, false);
			Transform petTransform = previewPet.transform;
			petTransform.localPosition = puffleOffset;
			petTransform.localRotation = Quaternion.identity;
			petTransform.localScale = Vector3.one * puffleScale;
			previewPet.ShowPreview();
			Transform[] children = previewPet.GetComponentsInChildren<Transform>(true);
			for (int i = 0; i < children.Length; i++)
			{
				children[i].gameObject.layer = penguin.gameObject.layer;
			}
			SkinnedMeshRenderer[] petRenderers = previewPet.GetComponentsInChildren<SkinnedMeshRenderer>(true);
			for (int i = 0; i < petRenderers.Length; i++)
			{
				petRenderers[i].updateWhenOffscreen = true;
			}
			previewPet.SetOutfit(getCurrentOutfit());
		}

		private void hidePreviewPuffle()
		{
			if (previewPet != null)
			{
				Object.Destroy(previewPet.gameObject);
				previewPet = null;
			}
			for (int i = 0; i < hiddenPenguinRenderers.Count; i++)
			{
				if (hiddenPenguinRenderers[i] != null)
				{
					hiddenPenguinRenderers[i].enabled = true;
				}
			}
			hiddenPenguinRenderers.Clear();
		}

		private void OnDestroy()
		{
			clearCells();
			hidePreviewPuffle();
			if (puffleOutfitsButton != null)
			{
				puffleOutfitsButton.onClick.RemoveListener(show);
			}
			if (inventoryEventChannel != null)
			{
				inventoryEventChannel.RemoveAllListeners();
			}
			if (avatarDetailsData != null)
			{
				avatarDetailsData.PlayerPuffleOutfitChanged -= onPlayerPuffleOutfitChanged;
				avatarDetailsData.PlayerPuffleChanged -= onPlayerPuffleChanged;
			}
		}
	}
}
