using ClubPenguin.Audio;
using ClubPenguin.BlobShadows;
using ClubPenguin.Cinematography;
using ClubPenguin.Core;
using ClubPenguin.Locomotion;
using ClubPenguin.MiniGames.TiltATube;
using ClubPenguin.Net;
using ClubPenguin.Props;
using Disney.Kelowna.Common.DataModel;
using Disney.Kelowna.Common;
using Disney.LaunchPadFramework;
using Disney.MobileNetwork;
using System.Collections;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace ClubPenguin.Puffles
{
	public class PufflePet : MonoBehaviour
	{
		private const float COLLISION_SKIN = 0.03f;

		private const float WALKABLE_NORMAL_Y = 0.6f;

		private const float JUMP_HEIGHT_STEP = 0.1f;

		private const float MIN_JUMP_LOOK_DISTANCE = 0.15f;

		private const float PLAYER_STOPPED_SPEED = 0.2f;

		private const float TAP_SCREEN_PADDING = 12f;

		private const float MAX_ALIGN_TIME = 1.5f;

		private const int CAMERA_TRANSITION_PRIORITY = 1000;

		private const float CAMERA_CLEANUP_DELAY = 1f;

		private const float WATER_GROUND_TOLERANCE = 0.05f;

		private const string WATER_TAG = "Water";

		private const string WATER_VOLUME_TAG = "WaterVolume";

		private const string TRAMPOLINE_NAME = "Trampoline";

		private const float PROP_REACTION_FADE = 0.2f;

		private const float PLAYER_AIR_HEIGHT = 0.3f;

		private const float ALIGN_TURN_TIME = 0.3f;

		private const string DANCE_STATE_PREFIX = "Dance";

		private const float DANCE_FOLLOW_SPEED = 0.5f;

		private const float ROAM_SPEED = 1.2f;

		private const float ROAM_ARRIVE_DISTANCE = 0.1f;

		private const float ROAM_WATER_LOOK = 0.35f;

		private const float ROAM_MIN_STEP = 2f;

		private const float ROAM_MAX_STEP = 8f;

		private const float ROAM_MAX_IDLE_HOLD = 20f;

		private const int ROAM_PICK_TRIES = 16;

		private static readonly Vector2 roamWaitRange = new Vector2(4f, 12f);

		private static readonly int movingParam = Animator.StringToHash("Moving");

		private static readonly int hopSpeedParam = Animator.StringToHash("HopSpeed");

		private static readonly int blinkParam = Animator.StringToHash("Blink");

		private static readonly int lookAroundParam = Animator.StringToHash("LookAround");

		private static readonly int idleState = Animator.StringToHash("Base Layer.Idle");

		private static readonly int toEatState = Animator.StringToHash("Base Layer.ToEat");

		private static readonly int zipLineState = Animator.StringToHash("Base Layer.ZipLine");

		private static readonly int sitDownState = Animator.StringToHash("Base Layer.SitDown");

		private static readonly int sitUpState = Animator.StringToHash("Base Layer.SitUp");

		private static readonly int toEatShortState = Animator.StringToHash("ToEat");

		private static readonly int fromEatState = Animator.StringToHash("Base Layer.FromEat");

		private static readonly int fromEatShortState = Animator.StringToHash("FromEat");

		[SerializeField]
		private Animator animator;

		private PuffleSpecialIdle specialIdle;

		[SerializeField]
		private BlobShadowCaster shadow;

		[SerializeField]
		private float shadowSize = 0.4f;

		[Header("Following")]
		[SerializeField]
		private float followDistance = 0.65f;

		[SerializeField]
		private float startDistance = 0.95f;

		[SerializeField]
		private float teleportDistance = 10f;

		[SerializeField]
		private float catchUp = 4f;

		[SerializeField]
		private float minSpeed = 0.8f;

		[SerializeField]
		private float maxSpeed = 5f;

		[SerializeField]
		private float acceleration = 12f;

		[SerializeField]
		private float turnSpeed = 600f;

		[SerializeField]
		private float trailSpacing = 0.15f;

		[SerializeField]
		private float tubeExtraDistance = 0.35f;

		[SerializeField]
		private float playerSpeedMultiplier = 1.2f;

		[SerializeField]
		private float tubeGroundSnap = 1f;

		[SerializeField]
		private float trampolineCheckDistance = 8f;

		[Header("Ground")]
		[SerializeField]
		private float groundCheckUp = 0.5f;

		[SerializeField]
		private float groundCheckDown = 4f;

		[SerializeField]
		private float heightSpeed = 5f;

		[SerializeField]
		private float dropHeight = 0.3f;

		[SerializeField]
		private float gravity = 9.8f;

		[SerializeField]
		private float maxAirTime = 3f;

		[SerializeField]
		private float fallCheckDistance = 100f;

		[Header("Obstacles")]
		[SerializeField]
		private float bodyRadius = 0.18f;

		[SerializeField]
		private float stepHeight = 0.2f;

		[SerializeField]
		private float maxJumpHeight = 1.2f;

		[SerializeField]
		private float jumpClearance = 0.1f;

		[SerializeField]
		private float jumpLookTime = 0.35f;

		[SerializeField]
		private float maxBlockedTime = 1.5f;

		[Header("Catching Up")]
		[SerializeField]
		private float leapHeight = 1f;

		[SerializeField]
		private float leapSpeed = 6f;

		[SerializeField]
		private Vector2 leapTimeRange = new Vector2(0.4f, 1.2f);

		[Header("Animation")]
		[SerializeField]
		private float normalHopSpeed = 2f;

		[SerializeField]
		private Vector2 hopSpeedRange = new Vector2(0.8f, 0.8f);

		[SerializeField]
		private Vector2 idleActionDelay = new Vector2(3f, 6f);

		[SerializeField]
		private float lookAroundChance = 0.3f;

		[SerializeField]
		private Vector2 previewBlinkDelay = new Vector2(1.5f, 3f);

		[SerializeField]
		private Vector3 previewOffset = Vector3.zero;

		[SerializeField]
		private float idleTurnChance = 0.35f;

		[SerializeField]
		private Vector2 idleTurnAngle = new Vector2(40f, 140f);

		[SerializeField]
		private Vector2 idleTurnHold = new Vector2(2f, 4f);

		[SerializeField]
		private float idleTurnSpeed = 160f;

		[Header("Feeding")]
		[SerializeField]
		private GameObject berryPrefab;

		[SerializeField]
		private GameObject[] berryPrefabs = new GameObject[0];

		[SerializeField]
		private float berryScale = 0.18f;

		[SerializeField]
		private Vector3 berryStart = new Vector3(0f, 0.75f, 0.55f);

		[SerializeField]
		private Vector3 berryMouth = new Vector3(0f, 0.09f, 0.16f);

		[SerializeField]
		private float berryFlightTime = 0.5f;

		[SerializeField]
		private float berryArc = 0.3f;

		[SerializeField]
		private float berrySpin = 540f;

		[SerializeField]
		private float chewDuration = 0.8f;

		[SerializeField]
		private float feedCameraLead = 0.8f;

		[SerializeField]
		private float feedCameraHold = 0.5f;

		[SerializeField]
		private float feedCameraInTime = 1f;

		[SerializeField]
		private float feedCameraOutTime = 1.2f;

		[SerializeField]
		private float feedCameraDistance = 3f;

		[SerializeField]
		private float feedCameraHeight = 1f;

		[SerializeField]
		private Vector3 feedCameraLookOffset = new Vector3(0f, 0.2f, 0f);

		[SerializeField]
		private float tapRadius = 0.3f;

		[SerializeField]
		private float tapHeight = 0.2f;

		[Header("Reactions")]
		[SerializeField]
		private PuffleReaction[] reactions = new PuffleReaction[0];

		[Header("Poses")]
		[SerializeField]
		private AudioClip[] zipLineSounds = new AudioClip[0];

		[SerializeField]
		private float zipLineHeight = 0.8f;

		[SerializeField]
		private float zipLineHeightSpeed = 3f;

		[SerializeField]
		private GameObject zipLineHandlePrefab;

		[SerializeField]
		private Vector3 zipLineHandleOffset = new Vector3(0f, 0.5f, 0f);

		[SerializeField]
		private float sitDelay = 0.5f;

		[SerializeField]
		private float alignSpeed = 2f;

		[Header("Sounds")]
		[SerializeField]
		private AudioSource audioSource;

		[SerializeField]
		private float soundVolume = 0.5f;

		[SerializeField]
		private float eatSoundVolume = 1.5f;

		[SerializeField]
		private AudioClip[] feedSounds = new AudioClip[0];

		[SerializeField]
		private AudioClip[] eatSounds = new AudioClip[0];

		[SerializeField]
		private float busyCancelDistance = 3f;

		private readonly List<Vector3> trail = new List<Vector3>();

		private Transform player;

		private LocomotionTracker locomotion;

		private CharacterController playerController;

		private bool jumpBlocked;

		private int collisionMask;

		private int groundMask;

		private int waterMask;

		private float speed;

		private float verticalSpeed;

		private float airTime;

		private float blockedTime;

		private float playerSpeed;

		private Vector3 lastPlayerPosition;

		private bool inTube;

		private float idleTimer;

		private bool moving;

		private bool grounded;

		private bool jumping;

		private bool leaping;

		private Vector3 leapStart;

		private float leapTime;

		private float leapDuration;

		private bool playerWarped;

		private bool playerStopped;

		private bool shown = true;

		private bool isPreview;

		private bool waiting;

		private bool cameraFocused;

		private readonly RaycastHit[] rayHits = new RaycastHit[32];

		private PropUser playerPropUser;

		private Animator playerAnimator;

		private bool hasPropActionParam;

		private PuffleReaction propReaction;

		private static readonly int propActionParam = Animator.StringToHash("GameMode");

		private CameraController feedCamera;

		private float zipLineOffset;

		private GameObject zipLineHandle;

		private bool onZipLine;

		private bool playerLaunched;

		private bool playerSitting;

		private float sitTimer;

		private Pose pose;

		private enum Pose
		{
			None,
			ZipLine,
			Sit
		}

		private readonly HashSet<string> tiltATubeVolumes = new HashSet<string>();

		private enum FollowState
		{
			Hidden,
			Waiting,
			Following
		}

		private bool isLocal;

		private bool roaming;

		private Vector3 roamHome;

		private float roamRadius;

		private Vector3 roamTarget;

		private float roamWaitTimer;

		private float roamHoldTime;

		private Transform roamViewer;

		private float busyTime;

		private bool dancing;

		private float danceTurnTimer;

		private float idleTurnOffset;

		private float idleTurnTimer;

		private GameObject berry;

		private EventChannel eventChannel;

		[NoAutoStaticsCleanup]
		private static PufflePet localPet;

		[NoAutoStaticsCleanup]
		private static readonly List<PufflePet> localRoamingPets = new List<PufflePet>();

		[NoAutoStaticsCleanup]
		private static readonly List<PufflePet> namedPets = new List<PufflePet>();

		private string displayName;

		private DataEntityHandle ownerHandle;

		private GameObject outfit;

		private string outfitId;

		private readonly List<Renderer> outfitHiddenRenderers = new List<Renderer>();

		private readonly List<KeyValuePair<Renderer, Material[]>> outfitReplacedMaterials = new List<KeyValuePair<Renderer, Material[]>>();

		private RenderTexture outfitBodyTexture;

		private Material outfitBodyMaterial;

		private RenderTexture outfitItemTexture;

		private Material outfitItemMaterial;

		private readonly List<Mesh> outfitMeshes = new List<Mesh>();

		private static readonly int puffleCullProperty = Shader.PropertyToID("_PuffleCull");

		public static List<PufflePet> NamedPets
		{
			get
			{
				return namedPets;
			}
		}

		public string DisplayName
		{
			get
			{
				return displayName;
			}
		}

		public DataEntityHandle OwnerHandle
		{
			get
			{
				return ownerHandle;
			}
		}

		public bool IsRoaming
		{
			get
			{
				return roaming;
			}
		}

		public bool IsNameVisible
		{
			get
			{
				return shown && !isPreview && (player != null || roaming) && animator.gameObject.activeInHierarchy;
			}
		}

		public void SetName(string puffleName, DataEntityHandle owner)
		{
			displayName = puffleName;
			ownerHandle = owner;
			if (string.IsNullOrEmpty(puffleName))
			{
				namedPets.Remove(this);
			}
			else if (!namedPets.Contains(this))
			{
				namedPets.Add(this);
			}
		}

		public static bool IsLocalPetAt(Vector2 screenPosition)
		{
			if (localPet != null && localPet.canBeTapped() && localPet.isAt(screenPosition))
			{
				return true;
			}
			for (int i = 0; i < localRoamingPets.Count; i++)
			{
				if (localRoamingPets[i] != null && localRoamingPets[i].canBeTapped() && localRoamingPets[i].isAt(screenPosition))
				{
					return true;
				}
			}
			return false;
		}

		public void Follow(GameObject target, bool isLocalPlayer)
		{
			isLocal = isLocalPlayer;
			if (isLocal)
			{
				localPet = this;
			}
			if (eventChannel == null && Service.IsSet<EventDispatcher>())
			{
				eventChannel = new EventChannel(Service.Get<EventDispatcher>());
				eventChannel.AddListener<TiltATubesEvents.AddPlayer>(onTiltATubeAddPlayer);
				eventChannel.AddListener<TiltATubesEvents.RemovePlayer>(onTiltATubeRemovePlayer);
				if (reactions.Length > 0 && isLocal)
				{
					eventChannel.AddListener<ChatMessageSender.SendChatMessage>(onSendChatMessage);
				}
				else if (reactions.Length > 0)
				{
					eventChannel.AddListener<ChatServiceEvents.ChatMessageReceived>(onChatMessageReceived);
				}
			}
			player = target.transform;
			locomotion = target.GetComponent<LocomotionTracker>();
			playerController = target.GetComponent<CharacterController>();
			lastPlayerPosition = player.position;
			placeBehindPlayer();
		}

		public void Roam(Vector3 home, float radius, Transform localOwner)
		{
			roaming = true;
			roamViewer = localOwner;
			isLocal = localOwner != null;
			if (isLocal && !localRoamingPets.Contains(this))
			{
				localRoamingPets.Add(this);
			}
			roamHome = home;
			roamRadius = radius;
			collisionMask = LayerConstants.GetPlayerLayerCollisionMask();
			groundMask = LayerMask.GetMask(LayerConstants.TerrainBarrierLayer);
			resetMotion();
			Vector3 spot;
			if (!tryPickRoamSpot(home, 0f, radius, out spot))
			{
				spot = home;
				float ground;
				if (tryGetGroundHeight(home, fallCheckDistance, out ground))
				{
					spot.y = ground;
				}
			}
			transform.SetPositionAndRotation(spot, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
			grounded = true;
			roamWaitTimer = Random.Range(0f, roamWaitRange.y);
			resetIdleTimer();
		}

		public string OutfitId
		{
			get
			{
				return outfitId;
			}
		}

		public void SetOutfit(string id)
		{
			string normalizedId = string.IsNullOrEmpty(id) ? null : id;
			if (normalizedId == outfitId)
			{
				return;
			}
			removeOutfit();
			outfitId = normalizedId;
			if (outfitId == null || animator == null)
			{
				return;
			}
			PuffleOutfitCatalog catalog = PuffleOutfitCatalog.Instance;
			GameObject prefab = PuffleOutfitCatalog.LoadPrefab(outfitId);
			if (prefab == null)
			{
				return;
			}
			Transform model = animator.transform;
			Dictionary<string, Transform> bones = new Dictionary<string, Transform>();
			Transform[] modelTransforms = model.GetComponentsInChildren<Transform>(true);
			for (int i = 0; i < modelTransforms.Length; i++)
			{
				if (!bones.ContainsKey(modelTransforms[i].name))
				{
					bones.Add(modelTransforms[i].name, modelTransforms[i]);
				}
			}
			SkinnedMeshRenderer[] modelRenderers = model.GetComponentsInChildren<SkinnedMeshRenderer>(true);
			SkinnedMeshRenderer template = modelRenderers.Length > 0 ? modelRenderers[0] : null;
			Material skinMaterial = template != null ? template.sharedMaterial : null;
			PuffleOutfitDefinition definition = catalog != null ? catalog.Find(outfitId) : null;
			if (definition != null && definition.BodyOverlay != null && skinMaterial != null && catalog.BodyOverlayMaterial != null)
			{
				Material overlaid = createOverlaidMaterial(skinMaterial, definition.BodyOverlay, catalog.BodyOverlayMaterial, "PuffleOutfitBody", out outfitBodyTexture);
				outfitBodyMaterial = overlaid;
				if (overlaid != null)
				{
					for (int i = 0; i < modelRenderers.Length; i++)
					{
						Material[] current = modelRenderers[i].sharedMaterials;
						Material[] replaced = (Material[])current.Clone();
						bool changed = false;
						for (int j = 0; j < replaced.Length; j++)
						{
							if (replaced[j] == skinMaterial)
							{
								replaced[j] = overlaid;
								changed = true;
							}
						}
						if (changed)
						{
							outfitReplacedMaterials.Add(new KeyValuePair<Renderer, Material[]>(modelRenderers[i], current));
							modelRenderers[i].sharedMaterials = replaced;
						}
					}
					skinMaterial = overlaid;
				}
			}
			outfit = Instantiate(prefab, model, false);
			bool replacesHair = definition != null && definition.HideHair;
			List<SkinnedMeshRenderer> hairRenderers = new List<SkinnedMeshRenderer>();
			if (catalog != null && !string.IsNullOrEmpty(catalog.HairRendererName))
			{
				for (int i = 0; i < modelRenderers.Length; i++)
				{
					if (modelRenderers[i].name == catalog.HairRendererName)
					{
						hairRenderers.Add(modelRenderers[i]);
					}
				}
			}
			SkinnedMeshRenderer[] renderers = outfit.GetComponentsInChildren<SkinnedMeshRenderer>(true);
			for (int i = 0; i < renderers.Length; i++)
			{
				SkinnedMeshRenderer outfitRenderer = renderers[i];
				Transform[] sourceBones = outfitRenderer.bones;
				Transform[] mappedBones = new Transform[sourceBones.Length];
				for (int j = 0; j < sourceBones.Length; j++)
				{
					Transform bone;
					mappedBones[j] = (sourceBones[j] != null && bones.TryGetValue(sourceBones[j].name, out bone)) ? bone : sourceBones[j];
				}
				outfitRenderer.bones = mappedBones;
				Transform rootBone;
				if (outfitRenderer.rootBone != null && bones.TryGetValue(outfitRenderer.rootBone.name, out rootBone))
				{
					outfitRenderer.rootBone = rootBone;
				}
				Material[] materials = outfitRenderer.sharedMaterials;
				Material hairMaterial = catalog != null ? catalog.HairMaterial : null;
				Material itemMaterial = null;
				List<int> hairSubmeshes = new List<int>();
				for (int j = 0; j < materials.Length; j++)
				{
					if (hairMaterial != null && materials[j] == hairMaterial)
					{
						hairSubmeshes.Add(j);
					}
					else if (itemMaterial == null)
					{
						itemMaterial = materials[j];
					}
				}
				if (outfitItemMaterial == null && itemMaterial != null && itemMaterial.mainTexture != null && skinMaterial != null && catalog != null && catalog.BodyOverlayMaterial != null)
				{
					outfitItemMaterial = createOverlaidMaterial(skinMaterial, itemMaterial.mainTexture, catalog.BodyOverlayMaterial, "PuffleOutfitItem", out outfitItemTexture);
					if (outfitItemMaterial != null && itemMaterial.HasProperty(puffleCullProperty) && outfitItemMaterial.HasProperty(puffleCullProperty))
					{
						outfitItemMaterial.SetFloat(puffleCullProperty, itemMaterial.GetFloat(puffleCullProperty));
					}
				}
				for (int j = 0; j < materials.Length; j++)
				{
					if (hairSubmeshes.Contains(j))
					{
						materials[j] = hairRenderers.Count > 0 ? skinMaterial : outfitItemMaterial;
					}
					else if (outfitItemMaterial != null)
					{
						materials[j] = outfitItemMaterial;
					}
				}
				outfitRenderer.sharedMaterials = materials;
				if (hairSubmeshes.Count > 0 && hairRenderers.Count == 0 && outfitRenderer.sharedMesh != null)
				{
					Mesh trimmed = Instantiate(outfitRenderer.sharedMesh);
					for (int j = 0; j < hairSubmeshes.Count; j++)
					{
						if (hairSubmeshes[j] < trimmed.subMeshCount)
						{
							trimmed.SetTriangles(new int[0], hairSubmeshes[j]);
						}
					}
					outfitMeshes.Add(trimmed);
					outfitRenderer.sharedMesh = trimmed;
				}
				if (template != null)
				{
					outfitRenderer.shadowCastingMode = template.shadowCastingMode;
					outfitRenderer.receiveShadows = template.receiveShadows;
					outfitRenderer.updateWhenOffscreen = template.updateWhenOffscreen;
				}
			}
			Transform[] outfitTransforms = outfit.GetComponentsInChildren<Transform>(true);
			for (int i = 0; i < outfitTransforms.Length; i++)
			{
				outfitTransforms[i].gameObject.layer = model.gameObject.layer;
			}
			if (replacesHair)
			{
				for (int i = 0; i < hairRenderers.Count; i++)
				{
					if (hairRenderers[i].enabled)
					{
						hairRenderers[i].enabled = false;
						outfitHiddenRenderers.Add(hairRenderers[i]);
					}
				}
			}
		}

		private Material createOverlaidMaterial(Material skinMaterial, Texture overlay, Material blendMaterial, string textureName, out RenderTexture texture)
		{
			texture = null;
			Texture skin = skinMaterial.mainTexture;
			if (skin == null)
			{
				return null;
			}
			texture = new RenderTexture(skin.width, skin.height, 0, RenderTextureFormat.ARGB32);
			texture.name = textureName;
			Graphics.Blit(skin, texture);
			Graphics.Blit(overlay, texture, blendMaterial);
			Material material = new Material(skinMaterial);
			material.mainTexture = texture;
			return material;
		}

		private void removeOutfit()
		{
			if (outfit != null)
			{
				Destroy(outfit);
				outfit = null;
			}
			for (int i = 0; i < outfitHiddenRenderers.Count; i++)
			{
				if (outfitHiddenRenderers[i] != null)
				{
					outfitHiddenRenderers[i].enabled = true;
				}
			}
			outfitHiddenRenderers.Clear();
			for (int i = 0; i < outfitReplacedMaterials.Count; i++)
			{
				if (outfitReplacedMaterials[i].Key != null)
				{
					outfitReplacedMaterials[i].Key.sharedMaterials = outfitReplacedMaterials[i].Value;
				}
			}
			outfitReplacedMaterials.Clear();
			if (outfitBodyMaterial != null)
			{
				Destroy(outfitBodyMaterial);
				outfitBodyMaterial = null;
			}
			if (outfitBodyTexture != null)
			{
				outfitBodyTexture.Release();
				Destroy(outfitBodyTexture);
				outfitBodyTexture = null;
			}
			if (outfitItemMaterial != null)
			{
				Destroy(outfitItemMaterial);
				outfitItemMaterial = null;
			}
			if (outfitItemTexture != null)
			{
				outfitItemTexture.Release();
				Destroy(outfitItemTexture);
				outfitItemTexture = null;
			}
			for (int i = 0; i < outfitMeshes.Count; i++)
			{
				if (outfitMeshes[i] != null)
				{
					Destroy(outfitMeshes[i]);
				}
			}
			outfitMeshes.Clear();
			outfitId = null;
		}

		public Vector3 PreviewOffset
		{
			get
			{
				return previewOffset;
			}
		}

		public void ShowPreview()
		{
			isPreview = true;
			shadow.enabled = false;
			resetIdleTimer();
		}

		private void Awake()
		{
			groundMask = LayerMask.GetMask(LayerConstants.TerrainBarrierLayer);
			waterMask = LayerMask.GetMask(LayerConstants.WaterLayer);
			specialIdle = animator != null ? animator.GetComponent<PuffleSpecialIdle>() : null;
			resetIdleTimer();
		}

		private void OnDestroy()
		{
			namedPets.Remove(this);
			localRoamingPets.Remove(this);
			if (localPet == this)
			{
				localPet = null;
			}
			setCameraFocus(false);
			if (eventChannel != null)
			{
				eventChannel.RemoveAllListeners();
				eventChannel = null;
			}
			removeBerry();
			removeOutfit();
		}

		private IEnumerator Start()
		{
			yield return null;
			shadow.ScaleX = shadowSize;
			shadow.ScaleZ = shadowSize;
		}

		private void LateUpdate()
		{
			if (isPreview)
			{
				updatePreviewBlink();
				return;
			}
			if (roaming)
			{
				updateRoaming();
				return;
			}
			if (player == null)
			{
				return;
			}
			FollowState state = getFollowState();
			updateZipLineVisuals();
			bool canShow = state != FollowState.Hidden;
			if (canShow != shown)
			{
				setShown(canShow);
			}
			if (!canShow)
			{
				return;
			}
			if (state == FollowState.Waiting)
			{
				waitForPlayer();
				return;
			}
			updatePlayerSpeed();
			jumpBlocked = isPlayerAirborne() && !isInSafeZone();
			if (playerWarped)
			{
				waiting = false;
				placeBehindPlayer();
				return;
			}
			if (waiting)
			{
				waiting = false;
				if (busyTime <= 0f && !jumpBlocked && getTrailDistance() > startDistance + getFollowDistance())
				{
					startLeap();
					return;
				}
			}
			updatePropReactions();
			if (busyTime > 0f)
			{
				updateBusy();
				return;
			}
			if (canBeTapped() && wasTapped())
			{
				startFeeding();
				return;
			}
			if (leaping)
			{
				if (!jumpBlocked)
				{
					updateLeap();
					return;
				}
				dropFromAir();
			}
			else if (jumpBlocked && jumping)
			{
				dropFromAir();
			}
			float distance = getTrailDistance();
			if (inTube || onZipLine)
			{
				followTubePath(distance);
				return;
			}
			if (!jumpBlocked && ((grounded && (distance > teleportDistance || blockedTime > maxBlockedTime)) || airTime > maxAirTime))
			{
				startLeap();
				return;
			}
			bool falling = !grounded && !jumping;
			updateMoving(distance);
			if (falling)
			{
				speed = 0f;
			}
			else if (moving)
			{
				recordTrail();
				float target = Mathf.Clamp((distance - getFollowDistance()) * catchUp, minSpeed, Mathf.Max(maxSpeed, playerSpeed * playerSpeedMultiplier));
				speed = Mathf.MoveTowards(speed, target, acceleration * Time.deltaTime);
				advance(Mathf.Min(speed * Time.deltaTime, Mathf.Max(0f, distance - getFollowDistance())));
			}
			else
			{
				speed = 0f;
				turnIdle();
				updateIdleActions();
			}
			updateHeight();
			updateSitPose();
			if (moving && pose == Pose.None && isInState(sitUpState))
			{
				animator.CrossFadeInFixedTime(idleState, 0.1f);
			}
			animator.SetBool(movingParam, jumping || (moving && grounded));
			animator.SetFloat(hopSpeedParam, Mathf.Clamp(speed / normalHopSpeed, hopSpeedRange.x, hopSpeedRange.y));
		}

		private void updateRoaming()
		{
			if (busyTime > 0f)
			{
				updateRoamingBusy();
				return;
			}
			if (canBeTapped() && wasTapped())
			{
				startFeeding();
				return;
			}
			if (!moving)
			{
				speed = 0f;
				updateIdleActions();
				roamWaitTimer -= Time.deltaTime;
				if (roamWaitTimer <= 0f && grounded)
				{
					bool idling = (specialIdle != null && specialIdle.IsPlaying) || !isInState(idleState);
					if (idling && roamHoldTime < ROAM_MAX_IDLE_HOLD)
					{
						roamHoldTime += Time.deltaTime;
					}
					else
					{
						roamHoldTime = 0f;
						startRoamMove();
					}
				}
			}
			else
			{
				Vector3 position = transform.position;
				float distance = flatDistance(position, roamTarget);
				Vector3 ahead = position + flatOffset(position, roamTarget).normalized * ROAM_WATER_LOOK;
				if (distance <= ROAM_ARRIVE_DISTANCE || blockedTime > maxBlockedTime || isOverUnsafeWater(ahead))
				{
					stopRoamMove();
				}
				else if (grounded || jumping)
				{
					speed = Mathf.MoveTowards(speed, ROAM_SPEED, acceleration * Time.deltaTime);
					advance(Mathf.Min(speed * Time.deltaTime, distance));
				}
			}
			updateHeight();
			if (airTime > maxAirTime)
			{
				Roam(roamHome, roamRadius, roamViewer);
				return;
			}
			animator.SetBool(movingParam, jumping || (moving && grounded));
			animator.SetFloat(hopSpeedParam, Mathf.Clamp(speed / normalHopSpeed, hopSpeedRange.x, hopSpeedRange.y));
		}

		private void updateRoamingBusy()
		{
			busyTime -= Time.deltaTime;
			updateHeight();
			animator.SetBool(movingParam, false);
			if (busyTime <= 0f)
			{
				busyTime = 0f;
				setCameraFocus(false);
				animator.CrossFadeInFixedTime(idleState, 0.2f);
				roamWaitTimer = Random.Range(roamWaitRange.x, roamWaitRange.y);
				resetIdleTimer();
			}
		}

		private void startRoamMove()
		{
			Vector3 target;
			if (!tryPickRoamSpot(transform.position, ROAM_MIN_STEP, ROAM_MAX_STEP, out target))
			{
				roamWaitTimer = roamWaitRange.x;
				return;
			}
			roamTarget = target;
			trail.Clear();
			trail.Add(target);
			moving = true;
			blockedTime = 0f;
			clearIdleTurn();
		}

		private void stopRoamMove()
		{
			moving = false;
			speed = 0f;
			blockedTime = 0f;
			trail.Clear();
			roamWaitTimer = Random.Range(roamWaitRange.x, roamWaitRange.y);
			resetIdleTimer();
		}

		private bool tryPickRoamSpot(Vector3 center, float minDistance, float maxDistance, out Vector3 spot)
		{
			for (int i = 0; i < ROAM_PICK_TRIES; i++)
			{
				Vector2 direction = Random.insideUnitCircle.normalized;
				float distance = Random.Range(minDistance, maxDistance);
				Vector3 candidate = center + new Vector3(direction.x, 0f, direction.y) * distance;
				candidate.y = center.y + maxJumpHeight;
				float ground;
				if (!tryGetGroundHeight(candidate, maxJumpHeight + groundCheckDown, out ground))
				{
					continue;
				}
				candidate.y = ground;
				RaycastHit hit;
				if (isOverUnsafeWater(candidate) || Physics.CheckSphere(candidate + Vector3.up * (stepHeight + bodyRadius), bodyRadius, collisionMask, QueryTriggerInteraction.Ignore) || castBody(center, flatOffset(center, candidate), out hit))
				{
					continue;
				}
				spot = candidate;
				return true;
			}
			spot = center;
			return false;
		}

		private void followTubePath(float distance)
		{
			grounded = true;
			jumping = false;
			verticalSpeed = 0f;
			airTime = 0f;
			blockedTime = 0f;
			if (onZipLine)
			{
				moving = distance > getFollowDistance() + 0.01f;
			}
			else
			{
				updateMoving(distance);
			}
			if (moving)
			{
				recordTrail();
				float target = Mathf.Clamp((distance - getFollowDistance()) * catchUp, minSpeed, Mathf.Max(maxSpeed, playerSpeed * playerSpeedMultiplier));
				speed = Mathf.MoveTowards(speed, target, acceleration * Time.deltaTime);
				Vector3 start = transform.position;
				int passedPoints;
				Vector3 point = getTrailPoint(start, Mathf.Min(speed * Time.deltaTime, Mathf.Max(0f, distance - getFollowDistance())), out passedPoints);
				trail.RemoveRange(0, passedPoints);
				float ground;
				if (!onZipLine && tryGetGroundHeight(point, out ground) && point.y - ground <= tubeGroundSnap)
				{
					point.y = ground;
				}
				if (onZipLine)
				{
					faceZipLine();
				}
				else
				{
					turnTowards(point - start);
				}
				transform.position = point;
			}
			else
			{
				speed = 0f;
				if (onZipLine)
				{
					faceZipLine();
				}
				else
				{
					turnIdle();
				}
				if (!onZipLine)
				{
					updateIdleActions();
					updateHeight();
				}
			}
			setPose(onZipLine ? Pose.ZipLine : Pose.None, true);
			animator.SetBool(movingParam, moving && !onZipLine);
			animator.SetFloat(hopSpeedParam, Mathf.Clamp(speed / normalHopSpeed, hopSpeedRange.x, hopSpeedRange.y));
		}

		private FollowState getFollowState()
		{
			if (!player.gameObject.activeInHierarchy || locomotion == null)
			{
				return FollowState.Hidden;
			}
			LocomotionController controller = locomotion.GetCurrentController();
			if (controller is RaceController || tiltATubeVolumes.Count > 0)
			{
				return FollowState.Hidden;
			}
			inTube = controller is SlideController;
			onZipLine = controller is ZiplineController;
			playerSitting = controller is SitController;
			if (onZipLine)
			{
				return FollowState.Following;
			}
			collisionMask = (inTube ? LayerConstants.GetTubeLayerCollisionMask() : LayerConstants.GetPlayerLayerCollisionMask());
			groundMask = LayerMask.GetMask(LayerConstants.TerrainBarrierLayer);
			if (controller is SwimController)
			{
				return FollowState.Waiting;
			}
			if (!inTube && !(controller is RunController) && !(controller is SitController))
			{
				return FollowState.Hidden;
			}
			if (!inTube && isOnTrampoline())
			{
				playerLaunched = true;
				return FollowState.Waiting;
			}
			if (playerLaunched)
			{
				if (!inTube && isPlayerAirborne())
				{
					return FollowState.Waiting;
				}
				playerLaunched = false;
			}
			if (isOverUnsafeWater(player.position) || isOverUnsafeWater(player.position - player.forward * getFollowDistance()))
			{
				return FollowState.Waiting;
			}
			return FollowState.Following;
		}

		private void waitForPlayer()
		{
			lastPlayerPosition = player.position;
			playerSpeed = 0f;
			if (!waiting)
			{
				waiting = true;
				setPose(Pose.None, true);
				resetMotion();
				resetIdleTimer();
			}
			if (busyTime > 0f)
			{
				busyTime -= Time.deltaTime;
				if (busyTime <= 0f)
				{
					busyTime = 0f;
					setCameraFocus(false);
					resetIdleTimer();
				}
			}
			else
			{
				turnIdle();
				updateIdleActions();
			}
			updateHeight();
			animator.SetBool(movingParam, false);
		}

		private bool isOverUnsafeWater(Vector3 position)
		{
			return !PuffleSafeZone.Contains(position) && isOverWater(position);
		}

		private bool isInSafeZone()
		{
			return PuffleSafeZone.Contains(player.position) || PuffleSafeZone.Contains(transform.position);
		}

		private bool isPlayerAirborne()
		{
			if (playerController != null && playerController.enabled && playerController.isGrounded)
			{
				return false;
			}
			RaycastHit hit;
			if (!Physics.Raycast(player.position + Vector3.up * groundCheckUp, Vector3.down, out hit, groundCheckUp + fallCheckDistance, collisionMask | groundMask, QueryTriggerInteraction.Ignore))
			{
				return true;
			}
			return player.position.y - hit.point.y > PLAYER_AIR_HEIGHT;
		}

		private void dropFromAir()
		{
			leaping = false;
			jumping = false;
			grounded = false;
			speed = 0f;
			airTime = 0f;
			verticalSpeed = Mathf.Min(verticalSpeed, 0f);
		}

		private bool isOverWater(Vector3 position)
		{
			int count = Physics.RaycastNonAlloc(position + Vector3.up * groundCheckUp, Vector3.down, rayHits, groundCheckUp + groundCheckDown, ~0, QueryTriggerInteraction.Collide);
			float groundDistance = float.MaxValue;
			float waterDistance = float.MaxValue;
			for (int i = 0; i < count; i++)
			{
				Collider hitCollider = rayHits[i].collider;
				if (isWater(hitCollider))
				{
					waterDistance = Mathf.Min(waterDistance, rayHits[i].distance);
				}
				else if (!hitCollider.isTrigger && ((1 << hitCollider.gameObject.layer) & groundMask) != 0)
				{
					groundDistance = Mathf.Min(groundDistance, rayHits[i].distance);
				}
			}
			return waterDistance < float.MaxValue && waterDistance <= groundDistance + WATER_GROUND_TOLERANCE;
		}

		private bool isWater(Collider hitCollider)
		{
			return ((1 << hitCollider.gameObject.layer) & waterMask) != 0 || hitCollider.CompareTag(WATER_TAG) || hitCollider.CompareTag(WATER_VOLUME_TAG);
		}

		private bool isOnTrampoline()
		{
			int count = Physics.RaycastNonAlloc(player.position + Vector3.up * groundCheckUp, Vector3.down, rayHits, groundCheckUp + trampolineCheckDistance, ~0, QueryTriggerInteraction.Collide);
			for (int i = 0; i < count; i++)
			{
				Transform current = rayHits[i].collider.transform;
				while (current != null)
				{
					if (current.name.IndexOf(TRAMPOLINE_NAME, System.StringComparison.OrdinalIgnoreCase) >= 0 || isBouncy(current))
					{
						return true;
					}
					current = current.parent;
				}
			}
			return false;
		}

		private static bool isBouncy(Transform target)
		{
			return target.GetComponent<BoxImpulse>() != null || target.GetComponent<SoftSphericalImpulse>() != null || target.GetComponent<SoftCapsuleImpulse>() != null || target.GetComponent<SuperTrampolineCollider>() != null || target.GetComponent<ClubPenguin.Actions.ImpulseAction>() != null;
		}

		private float getFollowDistance()
		{
			return inTube ? followDistance + tubeExtraDistance : followDistance;
		}

		private void updatePlayerSpeed()
		{
			float moved = flatDistance(player.position, lastPlayerPosition);
			playerWarped = moved > teleportDistance;
			playerStopped = Time.deltaTime <= 0f || moved / Time.deltaTime < PLAYER_STOPPED_SPEED;
			if (Time.deltaTime > 0f && !playerWarped)
			{
				float currentSpeed = moved / Time.deltaTime;
				playerSpeed = Mathf.Lerp(playerSpeed, currentSpeed, 10f * Time.deltaTime);
			}
			lastPlayerPosition = player.position;
		}

		private void setShown(bool show)
		{
			waiting = false;
			pose = Pose.None;
			if (!show)
			{
				stopBusy();
			}
			shown = show;
			animator.gameObject.SetActive(show);
			shadow.SetIsActive(show);
			if (show)
			{
				placeBehindPlayer();
			}
		}

		private void placeBehindPlayer()
		{
			resetMotion();
			playerSpeed = 0f;
			lastPlayerPosition = player.position;
			Vector3 position = getSpotBehindPlayer(out grounded);
			transform.SetPositionAndRotation(position, Quaternion.Euler(0f, player.eulerAngles.y, 0f));
		}

		private void resetMotion()
		{
			trail.Clear();
			moving = false;
			jumping = false;
			leaping = false;
			speed = 0f;
			verticalSpeed = 0f;
			airTime = 0f;
			blockedTime = 0f;
		}

		private Vector3 getSpotBehindPlayer(out bool hasGround)
		{
			Vector3 position = moveWithCollision(player.position, -player.forward * getFollowDistance());
			float ground;
			hasGround = tryGetGroundHeight(position, fallCheckDistance, out ground);
			if (hasGround)
			{
				position.y = ground;
			}
			return position;
		}

		private void startLeap()
		{
			stopBusy();
			setPose(Pose.None, true);
			resetMotion();
			bool hasGround;
			Vector3 target = getSpotBehindPlayer(out hasGround);
			leaping = true;
			grounded = false;
			leapStart = transform.position;
			leapTime = 0f;
			leapDuration = Mathf.Clamp(Vector3.Distance(leapStart, target) / leapSpeed, leapTimeRange.x, leapTimeRange.y);
			animator.SetBool(movingParam, true);
			animator.SetFloat(hopSpeedParam, hopSpeedRange.y);
		}

		private void updateLeap()
		{
			bool hasGround;
			Vector3 target = getSpotBehindPlayer(out hasGround);
			leapTime += Time.deltaTime;
			float t = Mathf.Clamp01(leapTime / leapDuration);
			float arc = leapHeight + Mathf.Max(0f, target.y - leapStart.y);
			Vector3 position = Vector3.Lerp(leapStart, target, t);
			position.y += arc * 4f * t * (1f - t);
			turnTowards(target - transform.position);
			transform.position = position;
			if (t >= 1f)
			{
				leaping = false;
				grounded = hasGround;
				resetIdleTimer();
			}
		}

		private void updateMoving(float distance)
		{
			if (!moving)
			{
				moving = distance > startDistance + getFollowDistance() - followDistance;
			}
			else if (!grounded)
			{
				return;
			}
			else if (distance <= getFollowDistance() + 0.01f || isCloseEnough(getFollowDistance()) || (playerStopped && isCloseEnough(startDistance + getFollowDistance() - followDistance)))
			{
				moving = false;
				blockedTime = 0f;
				trail.Clear();
				resetIdleTimer();
			}
		}

		private bool isCloseEnough(float range)
		{
			return flatDistance(transform.position, player.position) <= range;
		}

		private float getTrailDistance()
		{
			Vector3 from = transform.position;
			float distance = 0f;
			for (int i = 0; i < trail.Count; i++)
			{
				distance += flatDistance(from, trail[i]);
				from = trail[i];
			}
			return distance + flatDistance(from, player.position);
		}

		private void recordTrail()
		{
			if (trail.Count == 0 || flatDistance(trail[trail.Count - 1], player.position) >= trailSpacing)
			{
				trail.Add(player.position);
			}
		}

		private void advance(float step)
		{
			if (step <= 0f)
			{
				return;
			}
			Vector3 start = transform.position;
			if (grounded && !jumpBlocked)
			{
				tryJump(start);
			}
			int passedPoints;
			Vector3 movement = flatOffset(start, getTrailPoint(start, step, out passedPoints));
			Vector3 position = moveWithCollision(start, movement);
			if (flatDistance(position, start + movement) < 0.001f)
			{
				trail.RemoveRange(0, passedPoints);
				blockedTime = 0f;
			}
			else
			{
				blockedTime += Time.deltaTime;
			}
			turnTowards(movement);
			transform.position = position;
		}

		private Vector3 getTrailPoint(Vector3 from, float distance, out int passedPoints)
		{
			passedPoints = 0;
			while (passedPoints < trail.Count)
			{
				Vector3 point = trail[passedPoints];
				float length = flatDistance(from, point);
				if (length > distance)
				{
					return Vector3.Lerp(from, point, distance / length);
				}
				distance -= length;
				from = point;
				passedPoints++;
			}
			return from;
		}

		private void tryJump(Vector3 position)
		{
			int passedPoints;
			float lookDistance = Mathf.Max(speed * jumpLookTime, MIN_JUMP_LOOK_DISTANCE);
			Vector3 path = flatOffset(position, getTrailPoint(position, lookDistance, out passedPoints));
			RaycastHit hit;
			if (!castBody(position, path, out hit))
			{
				return;
			}
			for (float height = JUMP_HEIGHT_STEP; height <= maxJumpHeight; height += JUMP_HEIGHT_STEP)
			{
				if (!castBody(position + Vector3.up * height, path, out hit))
				{
					verticalSpeed = Mathf.Sqrt(2f * gravity * (height + jumpClearance));
					grounded = false;
					jumping = true;
					return;
				}
			}
		}

		private Vector3 moveWithCollision(Vector3 position, Vector3 movement)
		{
			RaycastHit hit;
			if (!castBody(position, movement, out hit))
			{
				return position + movement;
			}
			Vector3 direction = movement.normalized;
			float allowed = Mathf.Clamp(hit.distance - COLLISION_SKIN, 0f, movement.magnitude);
			position += direction * allowed;
			Vector3 wallNormal = new Vector3(hit.normal.x, 0f, hit.normal.z).normalized;
			Vector3 slide = Vector3.ProjectOnPlane(movement - direction * allowed, wallNormal);
			return castBody(position, slide, out hit) ? position : position + slide;
		}

		private bool castBody(Vector3 position, Vector3 movement, out RaycastHit hit)
		{
			Vector3 center = position + Vector3.up * (stepHeight + bodyRadius);
			return Physics.SphereCast(center, bodyRadius, movement, out hit, movement.magnitude + COLLISION_SKIN, collisionMask, QueryTriggerInteraction.Ignore) && hit.normal.y < WALKABLE_NORMAL_Y;
		}

		private void updateHeight()
		{
			Vector3 position = transform.position;
			float ground;
			bool hasGround = tryGetGroundHeight(position, grounded ? groundCheckDown : fallCheckDistance, out ground);
			if (grounded && hasGround && position.y - ground <= dropHeight)
			{
				position.y = Mathf.MoveTowards(position.y, ground, heightSpeed * Time.deltaTime);
				transform.position = position;
				return;
			}
			if (grounded)
			{
				grounded = false;
				verticalSpeed = 0f;
			}
			airTime += Time.deltaTime;
			verticalSpeed -= gravity * Time.deltaTime;
			position.y += verticalSpeed * Time.deltaTime;
			if (hasGround && verticalSpeed <= 0f && position.y <= ground)
			{
				position.y = ground;
				grounded = true;
				jumping = false;
				verticalSpeed = 0f;
				airTime = 0f;
			}
			transform.position = position;
		}

		private bool tryGetGroundHeight(Vector3 position, out float height)
		{
			return tryGetGroundHeight(position, groundCheckDown, out height);
		}

		private bool tryGetGroundHeight(Vector3 position, float checkDown, out float height)
		{
			RaycastHit hit;
			bool hasGround = Physics.Raycast(position + Vector3.up * groundCheckUp, Vector3.down, out hit, groundCheckUp + checkDown, groundMask, QueryTriggerInteraction.Ignore);
			height = hit.point.y;
			return hasGround;
		}

		private void turnTowards(Vector3 direction)
		{
			direction.y = 0f;
			if (direction.sqrMagnitude > 0.000001f)
			{
				transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction), turnSpeed * Time.deltaTime);
			}
		}

		private void updateIdleActions()
		{
			if (idleTurnTimer > 0f)
			{
				idleTurnTimer -= Time.deltaTime;
				if (idleTurnTimer <= 0f)
				{
					idleTurnOffset = 0f;
				}
			}
			if (specialIdle != null && specialIdle.IsPlaying)
			{
				return;
			}
			idleTimer -= Time.deltaTime;
			if (idleTimer <= 0f)
			{
				resetIdleTimer();
				if (idleTurnOffset == 0f && Random.value < idleTurnChance)
				{
					idleTurnOffset = Random.Range(idleTurnAngle.x, idleTurnAngle.y) * (Random.value < 0.5f ? -1f : 1f);
					idleTurnTimer = Random.Range(idleTurnHold.x, idleTurnHold.y);
				}
				else if (specialIdle == null || !specialIdle.TryPlay())
				{
					animator.SetTrigger(Random.value < lookAroundChance ? lookAroundParam : blinkParam);
				}
			}
		}

		private void turnIdle()
		{
			Vector3 direction = player.position - transform.position;
			direction.y = 0f;
			if (idleTurnOffset == 0f || direction.sqrMagnitude < 0.000001f)
			{
				turnTowards(direction);
				return;
			}
			Quaternion target = Quaternion.LookRotation(Quaternion.Euler(0f, idleTurnOffset, 0f) * direction);
			transform.rotation = Quaternion.RotateTowards(transform.rotation, target, idleTurnSpeed * Time.deltaTime);
		}

		private void clearIdleTurn()
		{
			idleTurnOffset = 0f;
			idleTurnTimer = 0f;
		}

		private bool wasTapped()
		{
			Vector2 screenPosition;
			return tryGetPress(out screenPosition) && isAt(screenPosition);
		}

		private bool canBeTapped()
		{
			return isLocal && shown && !isPreview && (player != null || roaming) && animator.gameObject.activeInHierarchy && !leaping && !inTube && busyTime <= 0f;
		}

		private bool isAt(Vector2 screenPosition)
		{
			Camera camera = Camera.main;
			if (camera == null || (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()))
			{
				return false;
			}
			Bounds bounds = new Bounds(transform.position + Vector3.up * tapHeight, Vector3.one * tapRadius * 2f);
			Renderer[] renderers = animator.GetComponentsInChildren<Renderer>();
			for (int i = 0; i < renderers.Length; i++)
			{
				bounds.Encapsulate(renderers[i].bounds);
			}
			Vector3 center = bounds.center;
			Vector3 extents = bounds.extents;
			Vector2 min = new Vector2(float.MaxValue, float.MaxValue);
			Vector2 max = new Vector2(float.MinValue, float.MinValue);
			for (int i = 0; i < 8; i++)
			{
				Vector3 corner = center + Vector3.Scale(extents, new Vector3((i & 1) == 0 ? -1f : 1f, (i & 2) == 0 ? -1f : 1f, (i & 4) == 0 ? -1f : 1f));
				Vector3 point = camera.WorldToScreenPoint(corner);
				if (point.z <= 0f)
				{
					return false;
				}
				min = Vector2.Min(min, point);
				max = Vector2.Max(max, point);
			}
			return screenPosition.x >= min.x - TAP_SCREEN_PADDING && screenPosition.x <= max.x + TAP_SCREEN_PADDING && screenPosition.y >= min.y - TAP_SCREEN_PADDING && screenPosition.y <= max.y + TAP_SCREEN_PADDING;
		}

		private static bool tryGetPress(out Vector2 screenPosition)
		{
			if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
			{
				screenPosition = Touchscreen.current.primaryTouch.position.ReadValue();
				return true;
			}
			if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
			{
				screenPosition = Mouse.current.position.ReadValue();
				return true;
			}
			screenPosition = Vector2.zero;
			return false;
		}

		private bool hasState(int state)
		{
			return animator.gameObject.activeInHierarchy && animator.HasState(0, state);
		}

		private void startFeeding()
		{
			beginBusy(feedCameraLead + berryFlightTime + chewDuration + 1f);
			setCameraFocus(true);
			StartCoroutine(feed());
		}

		private IEnumerator feed()
		{
			float wait = 0f;
			while (wait < feedCameraLead)
			{
				if (busyTime <= 0f)
				{
					yield break;
				}
				wait += Time.deltaTime;
				yield return null;
			}
			crossFade(toEatState, toEatShortState, 0.1f);
			playSound(feedSounds);
			removeBerry();
			GameObject current = null;
			GameObject prefab = pickBerryPrefab();
			if (prefab != null)
			{
				current = Instantiate(prefab, transform);
				current.transform.localPosition = berryStart;
				current.transform.localRotation = Quaternion.identity;
				current.transform.localScale = Vector3.one * berryScale;
				berry = current;
			}
			float time = 0f;
			while (time < berryFlightTime)
			{
				if (busyTime <= 0f)
				{
					yield break;
				}
				time += Time.deltaTime;
				if (current != null)
				{
					float t = Mathf.Clamp01(time / berryFlightTime);
					Vector3 position = Vector3.Lerp(berryStart, berryMouth, t);
					position.y += berryArc * 4f * t * (1f - t);
					current.transform.localPosition = position;
					current.transform.localRotation = Quaternion.Euler(berrySpin * time, 0f, 0f);
				}
				yield return null;
			}
			removeBerry();
			if (busyTime <= 0f)
			{
				yield break;
			}
			playSound(eatSounds, eatSoundVolume);
			crossFade(fromEatState, fromEatShortState, 0.08f);
			busyTime = chewDuration;
			float hold = 0f;
			while (hold < feedCameraHold && busyTime > 0f)
			{
				hold += Time.deltaTime;
				yield return null;
			}
			setCameraFocus(false);
		}

		private static void addCameraTransition(GameObject cameraObject, bool transitionIn, float duration)
		{
			CameraControllerTransition transition = cameraObject.AddComponent<CameraControllerTransition>();
			transition.TransitionType = CameraControllerTransition.CameraTransitionType.CURVE;
			transition.Curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
			transition.Duration = duration;
			transition.DefaultTransitionIn = transitionIn;
			transition.DefaultTransitionOut = !transitionIn;
			transition.DefaultTransitionInPriority = CAMERA_TRANSITION_PRIORITY;
			transition.DefaultTransitionOutPriority = CAMERA_TRANSITION_PRIORITY;
		}

		private GameObject pickBerryPrefab()
		{
			int count = 0;
			for (int i = 0; i < berryPrefabs.Length; i++)
			{
				if (berryPrefabs[i] != null)
				{
					count++;
				}
			}
			if (count == 0)
			{
				return berryPrefab;
			}
			int pick = Random.Range(0, count);
			for (int i = 0; i < berryPrefabs.Length; i++)
			{
				if (berryPrefabs[i] != null && pick-- == 0)
				{
					return berryPrefabs[i];
				}
			}
			return berryPrefab;
		}

		private void setCameraFocus(bool focus)
		{
			if (focus == cameraFocused || !isLocal || (player == null && roamViewer == null) || !Service.IsSet<EventDispatcher>())
			{
				return;
			}
			cameraFocused = focus;
			EventDispatcher dispatcher = Service.Get<EventDispatcher>();
			if (focus)
			{
				Camera camera = Camera.main;
				if (camera == null)
				{
					cameraFocused = false;
					return;
				}
				GameObject cameraObject = new GameObject("PuffleFeedCameraController");
				addCameraTransition(cameraObject, true, feedCameraInTime);
				addCameraTransition(cameraObject, false, feedCameraOutTime);
				cameraObject.AddComponent<FixedPositionGoalPlanner>();
				cameraObject.AddComponent<FixedOffsetFramer>().Offset = transform.position - (player != null ? player : roamViewer).position + feedCameraLookOffset;
				feedCamera = cameraObject.AddComponent<CameraController>();
				Vector3 forward = camera.transform.position - transform.position;
				forward.y = 0f;
				cameraObject.transform.position = transform.position + forward.normalized * feedCameraDistance + new Vector3(0f, feedCameraHeight, 0f);
				CinematographyEvents.CameraLogicChangeEvent evt = default(CinematographyEvents.CameraLogicChangeEvent);
				evt.Controller = feedCamera;
				dispatcher.DispatchEvent(evt);
			}
			else if (feedCamera != null)
			{
				CinematographyEvents.CameraLogicResetEvent evt = default(CinematographyEvents.CameraLogicResetEvent);
				evt.Controller = feedCamera;
				dispatcher.DispatchEvent(evt);
				Destroy(feedCamera.gameObject, feedCameraOutTime + CAMERA_CLEANUP_DELAY);
				feedCamera = null;
			}
		}

		private void crossFade(int fullPathState, int shortState, float duration)
		{
			if (hasState(fullPathState))
			{
				animator.CrossFadeInFixedTime(fullPathState, duration);
			}
			else if (hasState(shortState))
			{
				animator.CrossFadeInFixedTime(shortState, duration);
			}
		}

		private void removeBerry()
		{
			if (berry != null)
			{
				Destroy(berry);
				berry = null;
			}
		}

		private bool onTiltATubeAddPlayer(TiltATubesEvents.AddPlayer evt)
		{
			if (player != null && evt.PlayerGameObj == player.gameObject)
			{
				tiltATubeVolumes.Add(evt.VolumeId);
			}
			return false;
		}

		private bool onTiltATubeRemovePlayer(TiltATubesEvents.RemovePlayer evt)
		{
			if (player != null && evt.PlayerGameObj == player.gameObject)
			{
				tiltATubeVolumes.Remove(evt.VolumeId);
			}
			return false;
		}

		private bool onSendChatMessage(ChatMessageSender.SendChatMessage evt)
		{
			react(findReaction(evt.SizzleClip != null ? evt.SizzleClip.Id : 0, evt.Message));
			return false;
		}

		private bool onChatMessageReceived(ChatServiceEvents.ChatMessageReceived evt)
		{
			PuffleReaction reaction = findReaction(evt.SizzleClipID, evt.Message);
			if (reaction != null && isOwnedBy(evt.SessionId))
			{
				react(reaction);
			}
			return false;
		}

		private void updatePropReactions()
		{
			if (playerPropUser == null || playerPropUser.transform != player)
			{
				playerPropUser = player.GetComponent<PropUser>();
				playerAnimator = player.GetComponent<Animator>();
				hasPropActionParam = false;
				if (playerAnimator != null)
				{
					AnimatorControllerParameter[] parameters = playerAnimator.parameters;
					for (int i = 0; i < parameters.Length; i++)
					{
						if (parameters[i].nameHash == propActionParam && parameters[i].type == AnimatorControllerParameterType.Int)
						{
							hasPropActionParam = true;
							break;
						}
					}
				}
				propReaction = null;
			}
			if (playerPropUser == null || !hasPropActionParam)
			{
				return;
			}
			Prop prop = playerPropUser.Prop;
			PuffleReaction reaction = null;
			if (prop != null && playerAnimator.GetInteger(propActionParam) != 0)
			{
				for (int i = 0; i < reactions.Length; i++)
				{
					if (reactions[i] != null && reactions[i].MatchesProp(prop.PropDef))
					{
						reaction = reactions[i];
						break;
					}
				}
			}
			if (reaction == null)
			{
				if (propReaction != null && busyTime > PROP_REACTION_FADE)
				{
					busyTime = PROP_REACTION_FADE;
				}
				propReaction = null;
				return;
			}
			if (propReaction == reaction && busyTime > 0f)
			{
				busyTime = Mathf.Max(busyTime, PROP_REACTION_FADE * 2f);
			}
			else if (busyTime <= 0f && canReact() && playerSpeed <= DANCE_FOLLOW_SPEED)
			{
				react(reaction);
				propReaction = (busyTime > 0f) ? reaction : null;
			}
		}

		private PuffleReaction findReaction(int sizzleClipId, string message)
		{
			for (int i = 0; i < reactions.Length; i++)
			{
				if (reactions[i] != null && reactions[i].MatchesSizzleClip(sizzleClipId))
				{
					return reactions[i];
				}
			}
			for (int i = 0; i < reactions.Length; i++)
			{
				if (reactions[i] != null && reactions[i].MatchesMessage(message))
				{
					return reactions[i];
				}
			}
			return null;
		}

		private bool isOwnedBy(long sessionId)
		{
			if (player == null || !Service.IsSet<CPDataEntityCollection>())
			{
				return false;
			}
			CPDataEntityCollection dataEntityCollection = Service.Get<CPDataEntityCollection>();
			DataEntityHandle handle = dataEntityCollection.FindEntity<SessionIdData, long>(sessionId);
			if (DataEntityHandle.IsNullValue(handle))
			{
				return false;
			}
			GameObjectReferenceData reference = dataEntityCollection.GetComponent<GameObjectReferenceData>(handle);
			return reference != null && reference.GameObject == player.gameObject;
		}

		private void react(PuffleReaction reaction)
		{
			if (reaction == null || string.IsNullOrEmpty(reaction.State))
			{
				return;
			}
			int state = Animator.StringToHash("Base Layer." + reaction.State);
			if (canReact() && hasState(state))
			{
				if (reaction.AlignToPlayer)
				{
					beginBusy(reaction.Duration + MAX_ALIGN_TIME + ALIGN_TURN_TIME);
					StartCoroutine(alignedReaction(reaction, state));
					return;
				}
				beginBusy(reaction.Duration);
				dancing = reaction.State.StartsWith(DANCE_STATE_PREFIX, System.StringComparison.Ordinal);
				danceTurnTimer = Random.Range(idleActionDelay.x, idleActionDelay.y);
				animator.CrossFadeInFixedTime(state, 0.15f);
				playSound(reaction.Sounds);
			}
		}

		private IEnumerator alignedReaction(PuffleReaction reaction, int state)
		{
			trail.Clear();
			Vector3 alignOffset = getCameraSideOffset(reaction.AlignOffset);
			animator.SetBool(movingParam, true);
			animator.SetFloat(hopSpeedParam, 1f);
			float time = 0f;
			while (time < MAX_ALIGN_TIME)
			{
				if (busyTime <= 0f)
				{
					animator.SetBool(movingParam, false);
					yield break;
				}
				Vector3 target = player.position + Quaternion.Euler(0f, player.eulerAngles.y, 0f) * alignOffset;
				Vector3 offset = target - transform.position;
				offset.y = 0f;
				if (offset.magnitude <= 0.03f)
				{
					break;
				}
				Vector3 next = Vector3.MoveTowards(transform.position, new Vector3(target.x, transform.position.y, target.z), alignSpeed * Time.deltaTime);
				float ground;
				if (tryGetGroundHeight(next, out ground))
				{
					next.y = ground;
				}
				transform.position = next;
				turnTowards(offset);
				time += Time.deltaTime;
				yield return null;
			}
			animator.SetBool(movingParam, false);
			time = 0f;
			while (time < ALIGN_TURN_TIME && busyTime > 0f)
			{
				transform.rotation = Quaternion.RotateTowards(transform.rotation, getAlignRotation(reaction), turnSpeed * Time.deltaTime);
				time += Time.deltaTime;
				yield return null;
			}
			if (busyTime <= 0f)
			{
				yield break;
			}
			transform.rotation = getAlignRotation(reaction);
			animator.CrossFadeInFixedTime(state, 0.15f);
			playSound(reaction.Sounds);
			busyTime = reaction.Duration;
			while (busyTime > 0f)
			{
				transform.rotation = Quaternion.RotateTowards(transform.rotation, getAlignRotation(reaction), turnSpeed * Time.deltaTime);
				yield return null;
			}
		}

		private Vector3 getCameraSideOffset(Vector3 offset)
		{
			Camera camera = Camera.main;
			if (camera == null)
			{
				return offset;
			}
			Quaternion rotation = Quaternion.Euler(0f, player.eulerAngles.y, 0f);
			Vector3 cameraPosition = camera.transform.position;
			Vector3 best = offset;
			float bestDistance = float.MaxValue;
			for (int x = -1; x <= 1; x += 2)
			{
				for (int z = -1; z <= 1; z += 2)
				{
					Vector3 candidate = new Vector3(Mathf.Abs(offset.x) * x, offset.y, Mathf.Abs(offset.z) * z);
					float distance = flatDistance(player.position + rotation * candidate, cameraPosition);
					if (distance < bestDistance)
					{
						bestDistance = distance;
						best = candidate;
					}
				}
			}
			return best;
		}

		private Quaternion getAlignRotation(PuffleReaction reaction)
		{
			Camera camera = Camera.main;
			Vector3 direction = (camera != null) ? (camera.transform.position - transform.position) : (player.position - transform.position);
			direction.y = 0f;
			if (direction.sqrMagnitude < 0.000001f)
			{
				return transform.rotation;
			}
			Vector3 toPlayer = player.position - transform.position;
			float side = (Vector3.Cross(direction, toPlayer).y > 0f) ? -1f : 1f;
			return Quaternion.LookRotation(direction) * Quaternion.Euler(0f, reaction.AlignYaw * side, 0f);
		}

		private bool canReact()
		{
			return shown && !isPreview && player != null && !inTube && !onZipLine && !leaping && grounded && !moving && busyTime <= 0f;
		}

		private void faceZipLine()
		{
			Quaternion target = Quaternion.Euler(0f, player.eulerAngles.y, 0f);
			transform.rotation = Quaternion.RotateTowards(transform.rotation, target, idleTurnSpeed * 2f * Time.deltaTime);
		}

		private void updateZipLineVisuals()
		{
			float target = (onZipLine && shown) ? zipLineHeight : 0f;
			zipLineOffset = Mathf.MoveTowards(zipLineOffset, target, zipLineHeightSpeed * Time.deltaTime);
			Transform model = animator.transform;
			Vector3 local = model.localPosition;
			if (!Mathf.Approximately(local.y, zipLineOffset))
			{
				local.y = zipLineOffset;
				model.localPosition = local;
			}
			bool wantHandle = onZipLine && shown && zipLineHandlePrefab != null;
			if (wantHandle && zipLineHandle == null)
			{
				zipLineHandle = Instantiate(zipLineHandlePrefab, model);
				zipLineHandle.transform.localPosition = zipLineHandleOffset;
			}
			else if (!wantHandle && zipLineHandle != null)
			{
				Destroy(zipLineHandle);
				zipLineHandle = null;
			}
			bool showShadow = zipLineOffset <= 0f;
			if (shadow != null && !isPreview && shadow.enabled != showShadow)
			{
				shadow.enabled = showShadow;
			}
		}

		private void updateSitPose()
		{
			bool canSit = playerSitting && grounded && !moving && !jumping;
			sitTimer = canSit ? sitTimer + Time.deltaTime : 0f;
			if (canSit && sitTimer >= sitDelay)
			{
				setPose(Pose.Sit, true);
			}
			else if (!canSit)
			{
				setPose(Pose.None, true);
			}
		}

		private void setPose(Pose next, bool animate)
		{
			if (pose == next)
			{
				return;
			}
			Pose previous = pose;
			pose = next;
			if (!animate || !animator.gameObject.activeInHierarchy)
			{
				return;
			}
			switch (next)
			{
			case Pose.ZipLine:
				crossFadeIfPresent(zipLineState, 0.15f);
				playSound(zipLineSounds);
				break;
			case Pose.Sit:
				crossFadeIfPresent(sitDownState, 0.2f);
				break;
			default:
				if (previous == Pose.Sit && !moving && hasState(sitUpState))
				{
					animator.CrossFadeInFixedTime(sitUpState, 0.15f);
				}
				else
				{
					animator.CrossFadeInFixedTime(idleState, 0.15f);
				}
				break;
			}
		}

		private bool isInState(int state)
		{
			if (!animator.gameObject.activeInHierarchy)
			{
				return false;
			}
			if (animator.IsInTransition(0))
			{
				return animator.GetNextAnimatorStateInfo(0).fullPathHash == state;
			}
			return animator.GetCurrentAnimatorStateInfo(0).fullPathHash == state;
		}

		private void crossFadeIfPresent(int state, float duration)
		{
			if (hasState(state))
			{
				animator.CrossFadeInFixedTime(state, duration);
			}
		}

		private void beginBusy(float duration)
		{
			setPose(Pose.None, false);
			busyTime = duration;
			dancing = false;
			clearIdleTurn();
			resetMotion();
			animator.SetBool(movingParam, false);
			animator.ResetTrigger(blinkParam);
			animator.ResetTrigger(lookAroundParam);
			if (specialIdle != null)
			{
				specialIdle.Cancel();
			}
		}

		private void updateBusy()
		{
			busyTime -= Time.deltaTime;
			if (inTube || getTrailDistance() > busyCancelDistance || (dancing && playerSpeed > DANCE_FOLLOW_SPEED))
			{
				stopBusy();
				return;
			}
			updateHeight();
			if (dancing && player != null)
			{
				updateDanceTurn();
			}
			if (busyTime <= 0f)
			{
				busyTime = 0f;
				dancing = false;
				setCameraFocus(false);
				animator.CrossFadeInFixedTime(idleState, 0.2f);
				resetIdleTimer();
			}
		}

		private void updateDanceTurn()
		{
			if (idleTurnTimer > 0f)
			{
				idleTurnTimer -= Time.deltaTime;
				if (idleTurnTimer <= 0f)
				{
					idleTurnOffset = 0f;
				}
			}
			danceTurnTimer -= Time.deltaTime;
			if (danceTurnTimer <= 0f)
			{
				danceTurnTimer = Random.Range(idleActionDelay.x, idleActionDelay.y);
				if (idleTurnOffset == 0f && Random.value < idleTurnChance)
				{
					idleTurnOffset = Random.Range(idleTurnAngle.x, idleTurnAngle.y) * (Random.value < 0.5f ? -1f : 1f);
					idleTurnTimer = Random.Range(idleTurnHold.x, idleTurnHold.y);
				}
			}
			Camera camera = Camera.main;
			Vector3 direction = ((camera != null) ? camera.transform.position : player.position) - transform.position;
			direction.y = 0f;
			if (direction.sqrMagnitude < 0.000001f)
			{
				return;
			}
			Quaternion target = Quaternion.LookRotation(Quaternion.Euler(0f, idleTurnOffset, 0f) * direction);
			transform.rotation = Quaternion.RotateTowards(transform.rotation, target, idleTurnSpeed * Time.deltaTime);
		}

		private void stopBusy()
		{
			if (busyTime <= 0f)
			{
				return;
			}
			busyTime = 0f;
			dancing = false;
			setCameraFocus(false);
			removeBerry();
			if (animator.gameObject.activeInHierarchy)
			{
				animator.CrossFadeInFixedTime(idleState, 0.1f);
			}
			resetIdleTimer();
		}

		private void playSound(AudioClip[] clips)
		{
			playSound(clips, soundVolume);
		}

		private void playSound(AudioClip[] clips, float volume)
		{
			if (audioSource == null || clips.Length == 0 || !Service.IsSet<AudioController>())
			{
				return;
			}
			audioSource.pitch = 1f;
			audioSource.volume = 1f;
			audioSource.PlayOneShot(clips[Random.Range(0, clips.Length)], volume * Service.Get<AudioController>().SFXVolume);
		}

		private void updatePreviewBlink()
		{
			idleTimer -= Time.deltaTime;
			if (idleTimer <= 0f)
			{
				resetIdleTimer();
				animator.SetTrigger(blinkParam);
			}
		}

		private void resetIdleTimer()
		{
			Vector2 delay = isPreview ? previewBlinkDelay : idleActionDelay;
			idleTimer = Random.Range(delay.x, delay.y);
			animator.ResetTrigger(blinkParam);
			animator.ResetTrigger(lookAroundParam);
			if (specialIdle != null)
			{
				specialIdle.Cancel();
			}
		}

		private static Vector3 flatOffset(Vector3 from, Vector3 to)
		{
			return new Vector3(to.x - from.x, 0f, to.z - from.z);
		}

		private static float flatDistance(Vector3 a, Vector3 b)
		{
			a.y = b.y;
			return Vector3.Distance(a, b);
		}
	}
}
