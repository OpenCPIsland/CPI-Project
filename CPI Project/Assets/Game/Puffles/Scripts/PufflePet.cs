using ClubPenguin.BlobShadows;
using ClubPenguin.Core;
using ClubPenguin.Locomotion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ClubPenguin.Puffles
{
	public class PufflePet : MonoBehaviour
	{
		private const float COLLISION_SKIN = 0.03f;

		private const float WALKABLE_NORMAL_Y = 0.6f;

		private const float JUMP_HEIGHT_STEP = 0.1f;

		private const float MIN_JUMP_LOOK_DISTANCE = 0.15f;

		private static readonly int movingParam = Animator.StringToHash("Moving");

		private static readonly int hopSpeedParam = Animator.StringToHash("HopSpeed");

		private static readonly int blinkParam = Animator.StringToHash("Blink");

		private static readonly int lookAroundParam = Animator.StringToHash("LookAround");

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
		private float maxSpeed = 7f;

		[SerializeField]
		private float acceleration = 14f;

		[SerializeField]
		private float turnSpeed = 600f;

		[SerializeField]
		private float trailSpacing = 0.15f;

		[SerializeField]
		private float tubeExtraDistance = 0.35f;

		[SerializeField]
		private float playerSpeedMultiplier = 1.2f;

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

		[Header("Animation")]
		[SerializeField]
		private float normalHopSpeed = 2.6f;

		[SerializeField]
		private Vector2 hopSpeedRange = new Vector2(0.8f, 0.8f);

		[SerializeField]
		private Vector2 idleActionDelay = new Vector2(3f, 6f);

		[SerializeField]
		private float lookAroundChance = 0.3f;

		[SerializeField]
		private Vector2 previewBlinkDelay = new Vector2(1.5f, 3f);

		private readonly List<Vector3> trail = new List<Vector3>();

		private Transform player;

		private LocomotionTracker locomotion;

		private int collisionMask;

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

		private bool shown = true;

		private bool isPreview;

		public void Follow(GameObject target)
		{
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
			resetIdleTimer();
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
			bool canFollow = canPlayerBeFollowed();
			if (canFollow != shown)
			{
				setShown(canFollow);
			}
			if (!canFollow)
			{
				return;
			}
			updatePlayerSpeed();
			float distance = getTrailDistance();
			if (distance > teleportDistance || blockedTime > maxBlockedTime || airTime > maxAirTime)
			{
				placeBehindPlayer();
				return;
			}
			updateMoving(distance);
			if (moving)
			{
				recordTrail();
				float target = Mathf.Clamp((distance - getFollowDistance()) * catchUp, minSpeed, Mathf.Max(maxSpeed, playerSpeed * playerSpeedMultiplier));
				speed = Mathf.MoveTowards(speed, target, acceleration * Time.deltaTime);
				advance(Mathf.Min(speed * Time.deltaTime, Mathf.Max(0f, distance - getFollowDistance())));
			}
			else
			{
				speed = 0f;
				turnTowards(player.position - transform.position);
				updateIdleActions();
			}
			updateHeight();
			animator.SetBool(movingParam, moving || !grounded);
			animator.SetFloat(hopSpeedParam, Mathf.Clamp(speed / normalHopSpeed, hopSpeedRange.x, hopSpeedRange.y));
		}

		private bool canPlayerBeFollowed()
		{
			if (!player.gameObject.activeInHierarchy || locomotion == null)
			{
				return false;
			}
			LocomotionController controller = locomotion.GetCurrentController();
			inTube = controller is SlideController || controller is RaceController;
			collisionMask = (inTube ? LayerConstants.GetTubeLayerCollisionMask() : LayerConstants.GetPlayerLayerCollisionMask());
			return inTube || controller is RunController || controller is SitController;
		}

		private float getFollowDistance()
		{
			return inTube ? followDistance + tubeExtraDistance : followDistance;
		}

		private void updatePlayerSpeed()
		{
			if (Time.deltaTime > 0f)
			{
				float currentSpeed = flatDistance(player.position, lastPlayerPosition) / Time.deltaTime;
				playerSpeed = Mathf.Lerp(playerSpeed, currentSpeed, 10f * Time.deltaTime);
			}
			lastPlayerPosition = player.position;
		}

		private void setShown(bool show)
		{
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
			trail.Clear();
			moving = false;
			speed = 0f;
			verticalSpeed = 0f;
			airTime = 0f;
			blockedTime = 0f;
			playerSpeed = 0f;
			lastPlayerPosition = player.position;
			Vector3 position = moveWithCollision(player.position, -player.forward * getFollowDistance());
			float ground;
			grounded = tryGetGroundHeight(position, out ground);
			if (grounded)
			{
				position.y = ground;
			}
			transform.SetPositionAndRotation(position, Quaternion.Euler(0f, player.eulerAngles.y, 0f));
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
			else if (distance <= getFollowDistance() + 0.01f || flatDistance(transform.position, player.position) <= getFollowDistance())
			{
				moving = false;
				blockedTime = 0f;
				trail.Clear();
				resetIdleTimer();
			}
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
				verticalSpeed = 0f;
				airTime = 0f;
			}
			transform.position = position;
		}

		private bool tryGetGroundHeight(Vector3 position, out float height)
		{
			RaycastHit hit;
			bool hasGround = Physics.Raycast(position + Vector3.up * groundCheckUp, Vector3.down, out hit, groundCheckUp + groundCheckDown, collisionMask, QueryTriggerInteraction.Ignore);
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
			idleTimer -= Time.deltaTime;
			if (idleTimer <= 0f)
			{
				resetIdleTimer();
				animator.SetTrigger(Random.value < lookAroundChance ? lookAroundParam : blinkParam);
			}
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
