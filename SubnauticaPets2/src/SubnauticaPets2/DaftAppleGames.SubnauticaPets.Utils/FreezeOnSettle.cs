using System.Collections;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaftAppleGames.SubnauticaPets.Utils;

internal class FreezeOnSettle : MonoBehaviour
{
	public float FloorOffset = 0.08f;

	public float VelocityThreshold = 0.035f;

	public float StartDelay = 1f;

	public float RayCastDistance = 0.5f;

	public float MaxTimeToWait = 3f;

	private float CheckTime = 2f;

	public FreezeCheckType CheckType = FreezeCheckType.Both;

	private bool _isStarted;

	private float _checkTimer;

	private float _movingTimer;

	private float _waitTimer;

	private Rigidbody _rigidbody;

	[SerializeField]
	private bool _isFrozen;

	[SerializeField]
	private float _distanceToBottom;

	[SerializeField]
	private float _velocityMagnitude;

	[SerializeField]
	private bool _isOnFloor;

	[SerializeField]
	private bool _hasStoppedMoving;

	[SerializeField]
	private bool _hasStartedMoving;

	private void Start()
	{
		_rigidbody = ((Component)this).GetComponent<Rigidbody>();
		((MonoBehaviour)this).StartCoroutine(WaitToStartAsync());
	}

	public void Update()
	{
		if (_isFrozen || !_isStarted)
		{
			return;
		}
		if (!_hasStartedMoving)
		{
			_hasStartedMoving = HasStartedMoving();
			return;
		}
		_waitTimer += Time.deltaTime;
		if (_waitTimer > MaxTimeToWait)
		{
			FreezeMovement();
		}
		_isOnFloor = IsOnFloor();
		_hasStoppedMoving = HasStoppedMoving();
		if (CheckType == FreezeCheckType.Velocity && _hasStoppedMoving)
		{
			FreezeMovement();
		}
		if (CheckType == FreezeCheckType.GroundCheck && _isOnFloor)
		{
			FreezeMovement();
		}
		if (CheckType == FreezeCheckType.Both && _hasStoppedMoving && _isOnFloor)
		{
			FreezeMovement();
		}
		if (CheckType == FreezeCheckType.Either && (_hasStoppedMoving || _isOnFloor))
		{
			FreezeMovement();
		}
	}

	private bool HasStartedMoving()
	{
		Vector3 velocity = _rigidbody.velocity;
		if (velocity.magnitude > 0f)
		{
			_movingTimer += Time.deltaTime;
		}
		else
		{
			_movingTimer = 0f;
		}
		return _movingTimer > CheckTime;
	}

	private void FreezeMovement()
	{
		_rigidbody.isKinematic = true;
		_rigidbody.collisionDetectionMode = (CollisionDetectionMode)3;
		_isFrozen = true;
		Object.Destroy(this);
	}

	private IEnumerator WaitToStartAsync()
	{
		yield return (object)new WaitForSeconds(StartDelay);
		_rigidbody.isKinematic = false;
		_rigidbody.useGravity = true;
		_isStarted = true;
	}

	private bool IsOnFloor()
	{
		if (CheckType == FreezeCheckType.Velocity)
		{
			return false;
		}
		RaycastHit val = default(RaycastHit);
		bool flag = Physics.Raycast(((Component)this).transform.position, -Vector3.up, out val, RayCastDistance);
		_distanceToBottom = Vector3.Distance(((Component)this).transform.position, val.point);
		return _distanceToBottom < FloorOffset && flag;
	}

	private bool HasStoppedMoving()
	{
		if (CheckType == FreezeCheckType.GroundCheck)
		{
			return false;
		}
		Vector3 velocity = _rigidbody.velocity;
		_velocityMagnitude = velocity.magnitude;
		velocity = _rigidbody.velocity;
		if (velocity.magnitude < VelocityThreshold)
		{
			_checkTimer += Time.deltaTime;
		}
		else
		{
			_checkTimer = 0f;
		}
		return _checkTimer > CheckTime;
	}
}
