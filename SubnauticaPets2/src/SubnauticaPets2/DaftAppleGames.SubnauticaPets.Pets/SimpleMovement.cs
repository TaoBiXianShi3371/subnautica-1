using UnityEngine;
using UnityEngine.Events;
using Object = UnityEngine.Object;

namespace DaftAppleGames.SubnauticaPets.Pets;

[RequireComponent(typeof(PetAnimator), typeof(Pet), typeof(PetStateController))]
internal class SimpleMovement : MonoBehaviour
{
	internal class ControllerColliderHitEvent : UnityEvent<Vector3>
	{
	}

	internal class MovementBoundaryEvent : UnityEvent<Vector3>
	{
	}

	private const float BoundaryEventCooldown = 0.25f;

	private const float GroundProbeHeight = 0.4f;

	private const float GroundProbeDistance = 0.6f;

	private const float GroundProbeRadiusScale = 0.45f;

	private const float LookAheadDistance = 0.2f;

	private const float SafePositionInterval = 0.2f;

	private const float SpawnSettlementMinimumDistance = 0.75f;

	private const float SpawnSettlementMinimumDrop = 0.35f;

	private const float SpawnSettlementTimeout = 6f;

	private const float UngroundedRecoveryDelay = 0.5f;

	private const float StuckCheckInterval = 1f;

	private const float StuckDistanceThreshold = 0.05f;

	[Header("Movement Settings")]
	[SerializeField]
	private float moveSpeed = 0.8f;

	[SerializeField]
	private float rotateSpeed = 4f;

	[SerializeField]
	private float arrivalTolerance = 0.05f;

	[Header("Debug Movement")]
	[SerializeField]
	private Transform targetMarker;

	[SerializeField]
	private bool isGrounded;

	[SerializeField]
	private Vector3 moveDirection;

	[SerializeField]
	private Vector3 moveTarget;

	[SerializeField]
	private float distanceToTarget;

	[SerializeField]
	private bool isMoving;

	[SerializeField]
	private Vector3 lastSafePosition;

	[SerializeField]
	private bool hasSafePosition;

	[SerializeField]
	private bool isSettlingAfterSpawn;

	[SerializeField]
	internal UnityEvent onArrived = new UnityEvent();

	[SerializeField]
	internal ControllerColliderHitEvent OnHitObstacle = new ControllerColliderHitEvent();

	[SerializeField]
	internal MovementBoundaryEvent OnUnsafeBoundary = new MovementBoundaryEvent();

	private readonly RaycastHit[] groundHits = (RaycastHit[])(object)new RaycastHit[8];

	private CharacterController characterController;

	private PetAnimator petAnimator;

	private Pet pet;

	private PetStateController stateController;

	private Rigidbody rigidbodyComponent;

	private float boundaryEventTimer;

	private float safePositionTimer;

	private float stuckCheckTimer;

	private float ungroundedTimer;

	private Vector3 lastStuckCheckPosition;

	private Vector3 spawnSettlementDirection;

	private Vector3 spawnSettlementStartPosition;

	private float spawnSettlementStartHeight;

	private float spawnSettlementTimer;

	private bool hasLeftSpawnSurface;

	private bool IsMoving
	{
		get
		{
			return isMoving;
		}
		set
		{
			isMoving = value;
			petAnimator.SetMoving(value);
		}
	}

	private void Awake()
	{
		characterController = ((Component)this).GetComponent<CharacterController>();
		petAnimator = ((Component)this).GetComponent<PetAnimator>();
		pet = ((Component)this).GetComponent<Pet>();
		stateController = ((Component)this).GetComponent<PetStateController>();
		lastStuckCheckPosition = ((Component)this).transform.position;
	}

	private void OnEnable()
	{
		rigidbodyComponent = ((Component)this).GetComponent<Rigidbody>();
		rigidbodyComponent.isKinematic = true;
		rigidbodyComponent.useGravity = false;
	}

	private void Update()
	{
		boundaryEventTimer -= Time.deltaTime;
		Vector3 val = Vector3.zero;
		if (isSettlingAfterSpawn)
		{
			if (!IsMoving)
			{
				IsMoving = true;
			}
			moveDirection = spawnSettlementDirection;
			val = moveDirection * moveSpeed;
			RotateToTarget();
		}
		else if (IsMoving)
		{
			SetMoveDirection();
			if (HasFloorAhead())
			{
				val = moveDirection * moveSpeed;
				RotateToTarget();
			}
			else
			{
				NotifyUnsafeBoundary(-moveDirection);
			}
		}
		characterController.SimpleMove(val);
		if (isSettlingAfterSpawn)
		{
			UpdateSpawnSettlement();
			if (isSettlingAfterSpawn)
			{
				return;
			}
		}
		CheckGroundSafety();
		CheckForStuckMovement();
		if (IsMoving && HasArrived())
		{
			IsMoving = false;
			onArrived.Invoke();
		}
	}

	private void OnControllerColliderHit(ControllerColliderHit hit)
	{
		if (!(Vector3.Angle(hit.normal, Vector3.up) < 45f) && !(boundaryEventTimer > 0f))
		{
			boundaryEventTimer = 0.25f;
			ControllerColliderHitEvent onHitObstacle = OnHitObstacle;
			Vector3 val = Vector3.ProjectOnPlane(hit.normal, Vector3.up);
			((UnityEvent<Vector3>)onHitObstacle).Invoke(val.normalized);
		}
	}

	internal void SetMoveSpeed(float newMoveSpeed)
	{
		moveSpeed = newMoveSpeed;
	}

	internal void MoveToNewTarget(Vector3 target)
	{
		moveTarget = target;
		IsMoving = true;
		if ((targetMarker) != null)
		{
			targetMarker.position = target;
		}
	}

	internal void Stop()
	{
		IsMoving = false;
	}

	internal void DisableForDeath()
	{
		isSettlingAfterSpawn = false;
		Stop();
		if ((characterController) != null)
		{
			((Collider)characterController).enabled = false;
		}
		((Behaviour)this).enabled = false;
	}

	internal void BeginSpawnSettlement(Vector3 exitDirection)
	{
		Vector3 val = Vector3.ProjectOnPlane(exitDirection, Vector3.up);
		Vector3 val2 = val.normalized;
		if (val2 == Vector3.zero)
		{
			val2 = ((Component)this).transform.forward;
		}
		spawnSettlementDirection = val2;
		spawnSettlementStartPosition = ((Component)this).transform.position;
		spawnSettlementStartHeight = ((Component)this).transform.position.y;
		spawnSettlementTimer = 0f;
		hasLeftSpawnSurface = false;
		hasSafePosition = false;
		isSettlingAfterSpawn = true;
		IsMoving = true;
	}

	private void SetMoveDirection()
	{
		moveTarget.y = ((Component)this).transform.position.y;
		Vector3 val = moveTarget - ((Component)this).transform.position;
		moveDirection = val.normalized;
		moveDirection.y = 0f;
	}

	private bool HasFloorAhead()
	{
		if (moveDirection == Vector3.zero)
		{
			return true;
		}
		float num = characterController.radius * 0.55f;
		Vector3 val = ((Component)this).transform.position + moveDirection * (characterController.radius + 0.2f);
		Vector3 val2 = Vector3.Cross(Vector3.up, moveDirection);
		Vector3 normalized = val2.normalized;
		if (HasValidFloor(val) && HasValidFloor(val + normalized * num))
		{
			return HasValidFloor(val - normalized * num);
		}
		return false;
	}

	private void RotateToTarget()
	{
		if (moveDirection != Vector3.zero)
		{
			Quaternion val = Quaternion.LookRotation(moveDirection);
			((Component)this).transform.rotation = Quaternion.Slerp(((Component)this).transform.rotation, val, rotateSpeed * Time.deltaTime);
		}
	}

	private bool HasValidFloor(Vector3 position)
	{
		Vector3 val = position + Vector3.up * 0.4f;
		float num = Mathf.Max(0.03f, characterController.radius * 0.45f);
		int num2 = Physics.SphereCastNonAlloc(val, num, Vector3.down, groundHits, 1f, -1, QueryTriggerInteraction.Ignore);
		for (int i = 0; i < num2; i++)
		{
			RaycastHit val2 = groundHits[i];
			if ((val2.collider) != null && !((Component)val2.collider).transform.IsChildOf(((Component)this).transform) && !(Vector3.Angle(val2.normal, Vector3.up) > characterController.slopeLimit) && BelongsToPetBase(val2.collider))
			{
				return true;
			}
		}
		return false;
	}

	private bool BelongsToPetBase(Collider floorCollider)
	{
		if ((pet) == null || (pet.Base) == null)
		{
			return true;
		}
		if (((Component)floorCollider).transform.IsChildOf(((Component)pet.Base).transform))
		{
			return true;
		}
		Base componentInParent = ((Component)floorCollider).GetComponentInParent<Base>();
		if ((componentInParent) != null)
		{
			return (Object)(object)componentInParent == (Object)(object)pet.Base;
		}
		return false;
	}

	private void CheckGroundSafety()
	{
		isGrounded = characterController.isGrounded && HasValidFloor(((Component)this).transform.position);
		if (isGrounded)
		{
			ungroundedTimer = 0f;
			safePositionTimer += Time.deltaTime;
			if (safePositionTimer >= 0.2f)
			{
				lastSafePosition = ((Component)this).transform.position;
				hasSafePosition = true;
				safePositionTimer = 0f;
			}
		}
		else
		{
			safePositionTimer = 0f;
			ungroundedTimer += Time.deltaTime;
			if (hasSafePosition && ungroundedTimer >= 0.5f)
			{
				RecoverToLastSafePosition();
			}
		}
	}

	private void UpdateSpawnSettlement()
	{
		spawnSettlementTimer += Time.deltaTime;
		Vector3 val = Vector3.ProjectOnPlane(((Component)this).transform.position - spawnSettlementStartPosition, Vector3.up);
		float magnitude = val.magnitude;
		float num = spawnSettlementStartHeight - ((Component)this).transform.position.y;
		if (!characterController.isGrounded || num >= 0.35f)
		{
			hasLeftSpawnSurface = true;
		}
		bool flag = hasLeftSpawnSurface && characterController.isGrounded && magnitude >= 0.75f && num >= 0.35f;
		bool flag2 = spawnSettlementTimer >= 6f;
		if (flag || flag2)
		{
			isSettlingAfterSpawn = false;
			IsMoving = false;
			ungroundedTimer = 0f;
			safePositionTimer = 0f;
			lastStuckCheckPosition = ((Component)this).transform.position;
			if ((stateController) != null)
			{
				stateController.SetNewState(flag ? PetState.Wandering : PetState.Idle);
			}
		}
	}

	private void RecoverToLastSafePosition()
	{
		Vector3 val = Vector3.ProjectOnPlane(lastSafePosition - ((Component)this).transform.position, Vector3.up);
		((Collider)characterController).enabled = false;
		((Component)this).transform.position = lastSafePosition;
		((Collider)characterController).enabled = true;
		ungroundedTimer = 0f;
		NotifyUnsafeBoundary(val.normalized);
	}

	private void CheckForStuckMovement()
	{
		stuckCheckTimer += Time.deltaTime;
		if (!(stuckCheckTimer < 1f))
		{
			if (IsMoving && Vector3.Distance(((Component)this).transform.position, lastStuckCheckPosition) < 0.05f)
			{
				NotifyUnsafeBoundary(-moveDirection);
			}
			lastStuckCheckPosition = ((Component)this).transform.position;
			stuckCheckTimer = 0f;
		}
	}

	private void NotifyUnsafeBoundary(Vector3 safeDirection)
	{
		if (!(boundaryEventTimer > 0f))
		{
			boundaryEventTimer = 0.25f;
			((UnityEvent<Vector3>)OnUnsafeBoundary).Invoke(safeDirection);
		}
	}

	private bool HasArrived()
	{
		distanceToTarget = Vector3.Distance(((Component)this).transform.position, moveTarget);
		return distanceToTarget < arrivalTolerance;
	}
}
