using ClubPenguin.Audio;
using ClubPenguin.BlobShadows;
using ClubPenguin.Core;
using ClubPenguin.Locomotion;
using ClubPenguin.MiniGames.TiltATube;
using ClubPenguin.Net;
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

		private static readonly int movingParam = Animator.StringToHash("Moving");

		private static readonly int hopSpeedParam = Animator.StringToHash("HopSpeed");

		private static readonly int blinkParam = Animator.StringToHash("Blink");

		private static readonly int lookAroundParam = Animator.StringToHash("LookAround");

		private static readonly int idleState = Animator.StringToHash("Base Layer.Idle");

		private static readonly int toEatState = Animator.StringToHash("Base Layer.ToEat");

		private static readonly int reactState = Animator.StringToHash("Base Layer.React");

		private static readonly int toEatShortState = Animator.StringToHash("ToEat");

		private static readonly int fromEatState = Animator.StringToHash("Base Layer.FromEat");

		private static readonly int fromEatShortState = Animator.StringToHash("FromEat");

		[SerializeField]
		private Animator animator;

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
		private float tapRadius = 0.3f;

		[SerializeField]
		private float tapHeight = 0.2f;

		[Header("Reaction")]
		[SerializeField]
		private int[] reactSizzleClipIds = new int[0];

		[SerializeField]
		private float reactDuration = 3.6f;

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
		private AudioClip[] reactSounds = new AudioClip[0];

		[SerializeField]
		private float busyCancelDistance = 3f;

		private readonly List<Vector3> trail = new List<Vector3>();

		private Transform player;

		private LocomotionTracker locomotion;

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

		private readonly HashSet<string> tiltATubeVolumes = new HashSet<string>();

		private enum FollowState
		{
			Hidden,
			Waiting,
			Following
		}

		private bool isLocal;

		private float busyTime;

		private float idleTurnOffset;

		private float idleTurnTimer;

		private GameObject berry;

		private EventChannel eventChannel;

		[NoAutoStaticsCleanup]
		private static PufflePet localPet;

		public static bool IsLocalPetAt(Vector2 screenPosition)
		{
			return localPet != null && localPet.canBeTapped() && localPet.isAt(screenPosition);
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
				if (reactSizzleClipIds.Length > 0 && isLocal)
				{
					eventChannel.AddListener<ChatMessageSender.SendChatMessage>(onSendChatMessage);
				}
				else if (reactSizzleClipIds.Length > 0)
				{
					eventChannel.AddListener<ChatServiceEvents.ChatMessageReceived>(onChatMessageReceived);
				}
			}
			player = target.transform;
			locomotion = target.GetComponent<LocomotionTracker>();
			lastPlayerPosition = player.position;
			placeBehindPlayer();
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
			resetIdleTimer();
		}

		private void OnDestroy()
		{
			if (localPet == this)
			{
				localPet = null;
			}
			if (eventChannel != null)
			{
				eventChannel.RemoveAllListeners();
				eventChannel = null;
			}
			removeBerry();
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
			if (player == null)
			{
				return;
			}
			FollowState state = getFollowState();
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
			if (playerWarped)
			{
				waiting = false;
				placeBehindPlayer();
				return;
			}
			if (waiting)
			{
				waiting = false;
				if (busyTime <= 0f && getTrailDistance() > startDistance + getFollowDistance())
				{
					startLeap();
					return;
				}
			}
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
				updateLeap();
				return;
			}
			float distance = getTrailDistance();
			if (inTube)
			{
				followTubePath(distance);
				return;
			}
			if ((grounded && (distance > teleportDistance || blockedTime > maxBlockedTime)) || airTime > maxAirTime)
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
			animator.SetBool(movingParam, jumping || (moving && grounded));
			animator.SetFloat(hopSpeedParam, Mathf.Clamp(speed / normalHopSpeed, hopSpeedRange.x, hopSpeedRange.y));
		}

		private void followTubePath(float distance)
		{
			grounded = true;
			jumping = false;
			verticalSpeed = 0f;
			airTime = 0f;
			blockedTime = 0f;
			updateMoving(distance);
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
				if (tryGetGroundHeight(point, out ground) && point.y - ground <= tubeGroundSnap)
				{
					point.y = ground;
				}
				turnTowards(point - start);
				transform.position = point;
			}
			else
			{
				speed = 0f;
				turnIdle();
				updateIdleActions();
				updateHeight();
			}
			animator.SetBool(movingParam, moving);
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
			if (isOverWater(player.position) || isOverWater(player.position - player.forward * getFollowDistance()))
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
				resetMotion();
				resetIdleTimer();
			}
			if (busyTime > 0f)
			{
				busyTime -= Time.deltaTime;
				if (busyTime <= 0f)
				{
					busyTime = 0f;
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

		private bool isOverWater(Vector3 position)
		{
			RaycastHit hit;
			if (!Physics.Raycast(position + Vector3.up * groundCheckUp, Vector3.down, out hit, groundCheckUp + groundCheckDown, groundMask | waterMask, QueryTriggerInteraction.Collide))
			{
				return false;
			}
			return ((1 << hit.collider.gameObject.layer) & waterMask) != 0;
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
			hasGround = tryGetGroundHeight(position, out ground);
			if (hasGround)
			{
				position.y = ground;
			}
			return position;
		}

		private void startLeap()
		{
			stopBusy();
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
			if (grounded)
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
			bool hasGround = tryGetGroundHeight(position, out ground);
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
			RaycastHit hit;
			bool hasGround = Physics.Raycast(position + Vector3.up * groundCheckUp, Vector3.down, out hit, groundCheckUp + groundCheckDown, groundMask, QueryTriggerInteraction.Ignore);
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
			idleTimer -= Time.deltaTime;
			if (idleTimer <= 0f)
			{
				resetIdleTimer();
				if (idleTurnOffset == 0f && Random.value < idleTurnChance)
				{
					idleTurnOffset = Random.Range(idleTurnAngle.x, idleTurnAngle.y) * (Random.value < 0.5f ? -1f : 1f);
					idleTurnTimer = Random.Range(idleTurnHold.x, idleTurnHold.y);
				}
				else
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
			return isLocal && shown && !isPreview && player != null && animator.gameObject.activeInHierarchy && !leaping && !inTube && busyTime <= 0f;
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
			beginBusy(berryFlightTime + chewDuration + 1f);
			crossFade(toEatState, toEatShortState, 0.1f);
			playSound(feedSounds);
			StartCoroutine(feed());
		}

		private IEnumerator feed()
		{
			removeBerry();
			GameObject current = null;
			if (berryPrefab != null)
			{
				current = Instantiate(berryPrefab, transform);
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
			if (evt.SizzleClip != null && reactsTo(evt.SizzleClip.Id))
			{
				react();
			}
			return false;
		}

		private bool onChatMessageReceived(ChatServiceEvents.ChatMessageReceived evt)
		{
			if (reactsTo(evt.SizzleClipID) && isOwnedBy(evt.SessionId))
			{
				react();
			}
			return false;
		}

		private bool reactsTo(int sizzleClipId)
		{
			return sizzleClipId > 0 && System.Array.IndexOf(reactSizzleClipIds, sizzleClipId) >= 0;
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

		private void react()
		{
			if (canReact())
			{
				beginBusy(reactDuration);
				animator.CrossFadeInFixedTime(reactState, 0.15f);
				playSound(reactSounds);
			}
		}

		private bool canReact()
		{
			return shown && !isPreview && player != null && !inTube && !leaping && grounded && !moving && busyTime <= 0f && hasState(reactState);
		}

		private void beginBusy(float duration)
		{
			busyTime = duration;
			clearIdleTurn();
			resetMotion();
			animator.SetBool(movingParam, false);
			animator.ResetTrigger(blinkParam);
			animator.ResetTrigger(lookAroundParam);
		}

		private void updateBusy()
		{
			busyTime -= Time.deltaTime;
			if (inTube || getTrailDistance() > busyCancelDistance)
			{
				stopBusy();
				return;
			}
			updateHeight();
			if (busyTime <= 0f)
			{
				busyTime = 0f;
				resetIdleTimer();
			}
		}

		private void stopBusy()
		{
			if (busyTime <= 0f)
			{
				return;
			}
			busyTime = 0f;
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
