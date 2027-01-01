using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ClubPenguin.Puffles
{
	[RequireComponent(typeof(RawImage))]
	public class PufflePreview : MonoBehaviour, IDragHandler
	{
		private const string PREVIEW_LAYER = "IconRender";

		private static readonly Vector3 STAGE_POSITION = new Vector3(0f, -500f, 0f);

		private const float STAGE_SPACING = 20f;

		private static readonly HashSet<int> usedStageIndices = new HashSet<int>();

		private static Light sharedLight;

		private static int sharedLightUsers;

		[SerializeField]
		private RawImage image;

		[SerializeField]
		private Vector3 modelPosition = new Vector3(0f, -0.14f, 1f);

		[SerializeField]
		private Vector3 modelRotation = new Vector3(0f, 180f, 0f);

		[SerializeField]
		private Vector3 lightRotation = new Vector3(40f, 20f, 0f);

		[SerializeField]
		private Vector3 cameraRotation = Vector3.zero;

		[SerializeField]
		private float fieldOfView = 21f;

		[SerializeField]
		private float dragRotationSpeed = 0f;

		[SerializeField]
		private int textureSize = 512;

		private PuffleDefinition puffle;

		private string outfitId;

		private GameObject stage;

		private GameObject pet;

		private RenderTexture renderTexture;

		private int stageIndex = -1;

		private float yaw;

		public void Show(PuffleDefinition puffle)
		{
			Show(puffle, null);
		}

		public void Show(PuffleDefinition puffle, string outfitId)
		{
			string normalizedOutfit = string.IsNullOrEmpty(outfitId) ? null : outfitId;
			if (this.puffle != puffle)
			{
				this.puffle = puffle;
				this.outfitId = normalizedOutfit;
				yaw = 0f;
				if (stage != null)
				{
					showPet();
				}
			}
			else if (this.outfitId != normalizedOutfit)
			{
				this.outfitId = normalizedOutfit;
				if (pet != null)
				{
					PufflePet instance = pet.GetComponent<PufflePet>();
					if (instance != null)
					{
						instance.SetOutfit(this.outfitId);
						applyPreviewLayer();
					}
				}
			}
		}

		public void Rotate(float degrees)
		{
			yaw += degrees;
			if (pet != null)
			{
				pet.transform.localRotation = getPetRotation();
			}
		}

		public void OnDrag(PointerEventData eventData)
		{
			if (dragRotationSpeed > 0f)
			{
				Rotate((0f - eventData.delta.x) * dragRotationSpeed);
			}
		}

		private void Awake()
		{
			image.raycastTarget = dragRotationSpeed > 0f;
		}

		private void OnEnable()
		{
			createStage();
			showPet();
		}

		private void OnDisable()
		{
			image.enabled = false;
			image.texture = null;
			Destroy(stage);
			stage = null;
			pet = null;
			renderTexture.Release();
			Destroy(renderTexture);
			renderTexture = null;
			usedStageIndices.Remove(stageIndex);
			stageIndex = -1;
			sharedLightUsers--;
			if (sharedLightUsers <= 0 && sharedLight != null)
			{
				Destroy(sharedLight.gameObject);
				sharedLight = null;
				sharedLightUsers = 0;
			}
		}

		private void createStage()
		{
			int layer = LayerMask.NameToLayer(PREVIEW_LAYER);
			renderTexture = new RenderTexture(textureSize, textureSize, 24, RenderTextureFormat.ARGB32);
			renderTexture.antiAliasing = 4;
			stage = new GameObject("PufflePreviewStage");
			stageIndex = 0;
			while (usedStageIndices.Contains(stageIndex))
			{
				stageIndex++;
			}
			usedStageIndices.Add(stageIndex);
			stage.transform.position = STAGE_POSITION + Vector3.right * (STAGE_SPACING * stageIndex);
			Camera previewCamera = createStageObject("Camera", layer).AddComponent<Camera>();
			previewCamera.transform.localRotation = Quaternion.Euler(cameraRotation);
			previewCamera.clearFlags = CameraClearFlags.SolidColor;
			previewCamera.backgroundColor = Color.clear;
			previewCamera.cullingMask = 1 << layer;
			previewCamera.useOcclusionCulling = false;
			previewCamera.nearClipPlane = 0.1f;
			previewCamera.farClipPlane = 10f;
			previewCamera.fieldOfView = fieldOfView;
			previewCamera.targetTexture = renderTexture;
			if (sharedLight == null)
			{
				GameObject lightObject = new GameObject("PufflePreviewLight");
				lightObject.layer = layer;
				sharedLight = lightObject.AddComponent<Light>();
				sharedLight.type = LightType.Directional;
				sharedLight.cullingMask = 1 << layer;
				sharedLight.shadows = LightShadows.None;
				lightObject.transform.rotation = Quaternion.Euler(lightRotation);
				sharedLightUsers = 0;
			}
			sharedLightUsers++;
		}

		private GameObject createStageObject(string objectName, int layer)
		{
			GameObject stageObject = new GameObject(objectName);
			stageObject.layer = layer;
			stageObject.transform.SetParent(stage.transform, false);
			return stageObject;
		}

		private void showPet()
		{
			if (pet != null)
			{
				Destroy(pet);
				pet = null;
			}
			image.enabled = puffle != null;
			if (puffle == null)
			{
				return;
			}
			PufflePet instance = Instantiate(puffle.Prefab, stage.transform, false);
			instance.transform.localPosition = modelPosition + instance.PreviewOffset;
			instance.transform.localRotation = getPetRotation();
			instance.ShowPreview();
			instance.SetOutfit(outfitId);
			pet = instance.gameObject;
			applyPreviewLayer();
			image.texture = renderTexture;
		}

		private void applyPreviewLayer()
		{
			int layer = LayerMask.NameToLayer(PREVIEW_LAYER);
			Renderer[] renderers = pet.GetComponentsInChildren<Renderer>(true);
			for (int i = 0; i < renderers.Length; i++)
			{
				renderers[i].gameObject.layer = layer;
				SkinnedMeshRenderer skinnedRenderer = renderers[i] as SkinnedMeshRenderer;
				if (skinnedRenderer != null)
				{
					skinnedRenderer.updateWhenOffscreen = true;
				}
			}
		}

		private Quaternion getPetRotation()
		{
			return Quaternion.Euler(modelRotation) * Quaternion.Euler(0f, yaw, 0f);
		}
	}
}
