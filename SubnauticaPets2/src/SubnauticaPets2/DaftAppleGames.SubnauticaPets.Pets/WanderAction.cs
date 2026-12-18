using UnityEngine;
using UnityEngine.Events;

namespace DaftAppleGames.SubnauticaPets.Pets;

internal class WanderAction : PetAction
{
	private const float CornerDetectionWindow = 0.75f;

	private const float DistinctWallNormalDot = 0.75f;

	[Header("Action Settings")]
	[SerializeField]
	private float minTravelDistance = 2f;

	[SerializeField]
	private float maxTravelDistance = 10f;

	[SerializeField]
	private float minTravelAngle = 30f;

	[SerializeField]
	private float maxTravelAngle = 140f;

	private float avoidanceTurnSign;

	private Vector3 lastWallNormal;

	private float lastWallHitTime;

	private SimpleMovement simpleMovement;

	internal override void Init()
	{
		simpleMovement = ((Component)this).GetComponent<SimpleMovement>();
	}

	internal override void StartAction()
	{
		avoidanceTurnSign = ((Random.value < 0.5f) ? (-1f) : 1f);
		lastWallNormal = Vector3.zero;
		simpleMovement.onArrived.AddListener(new UnityAction(ArrivedAtTarget));
		((UnityEvent<Vector3>)simpleMovement.OnHitObstacle).AddListener((UnityAction<Vector3>)HitObstacle);
		((UnityEvent<Vector3>)simpleMovement.OnUnsafeBoundary).AddListener((UnityAction<Vector3>)HitBoundary);
		simpleMovement.MoveToNewTarget(GetNewTargetPosition(((Component)this).transform.forward));
	}

	internal override void EndAction()
	{
		simpleMovement.onArrived.RemoveListener(new UnityAction(ArrivedAtTarget));
		((UnityEvent<Vector3>)simpleMovement.OnHitObstacle).RemoveListener((UnityAction<Vector3>)HitObstacle);
		((UnityEvent<Vector3>)simpleMovement.OnUnsafeBoundary).RemoveListener((UnityAction<Vector3>)HitBoundary);
		simpleMovement.Stop();
	}

	internal override void UpdateAction()
	{
	}

	private void ArrivedAtTarget()
	{
		ActionCompleted();
	}

	private void HitObstacle(Vector3 direction)
	{
		Vector3 val = Vector3.ProjectOnPlane(direction, Vector3.up);
		Vector3 normalized = val.normalized;
		bool flag = lastWallNormal != Vector3.zero && Time.time - lastWallHitTime <= 0.75f && Vector3.Dot(lastWallNormal, normalized) < 0.75f;
		Vector3 target = (flag ? GetCornerAvoidanceTargetPosition(lastWallNormal, normalized) : GetWallAvoidanceTargetPosition(normalized));
		lastWallNormal = (flag ? Vector3.zero : normalized);
		lastWallHitTime = Time.time;
		simpleMovement.MoveToNewTarget(target);
	}

	private void HitBoundary(Vector3 safeDirection)
	{
		lastWallNormal = Vector3.zero;
		simpleMovement.MoveToNewTarget(GetBoundaryAvoidanceTargetPosition(safeDirection));
	}

	private Vector3 GetNewTargetPosition(Vector3 direction)
	{
		float num = Random.Range(minTravelDistance, maxTravelDistance);
		float num2 = Random.Range(minTravelAngle, maxTravelAngle);
		float num3 = ((Random.value < 0.5f) ? (-1f) : 1f);
		Vector3 val = Vector3.ProjectOnPlane(direction, Vector3.up);
		Vector3 val2 = val.normalized;
		if (val2 == Vector3.zero)
		{
			val2 = ((Component)this).transform.forward;
		}
		Vector3 val3 = Quaternion.AngleAxis(num2 * num3, Vector3.up) * val2;
		return ((Component)this).transform.position + val3 * num;
	}

	private Vector3 GetWallAvoidanceTargetPosition(Vector3 wallNormal)
	{
		Vector3 val = Vector3.ProjectOnPlane(wallNormal, Vector3.up);
		Vector3 val2 = val.normalized;
		if (val2 == Vector3.zero)
		{
			val2 = -((Component)this).transform.forward;
		}
		val = Vector3.Cross(Vector3.up, val2);
		Vector3 normalized = val.normalized;
		Vector3 val3 = -normalized;
		Vector3 val4 = ((Vector3.Dot(normalized, ((Component)this).transform.forward) >= Vector3.Dot(val3, ((Component)this).transform.forward)) ? normalized : val3);
		Vector3 position = ((Component)this).transform.position;
		val = val4 + val2 * 0.35f;
		return position + val.normalized * GetAvoidanceDistance();
	}

	private Vector3 GetBoundaryAvoidanceTargetPosition(Vector3 safeDirection)
	{
		Vector3 val = Vector3.ProjectOnPlane(safeDirection, Vector3.up);
		Vector3 val2 = val.normalized;
		if (val2 == Vector3.zero)
		{
			val2 = -((Component)this).transform.forward;
		}
		Vector3 val3 = -val2;
		val = Quaternion.AngleAxis(90f * avoidanceTurnSign, Vector3.up) * val3 + val2 * 0.5f;
		Vector3 normalized = val.normalized;
		return ((Component)this).transform.position + normalized * GetAvoidanceDistance();
	}

	private Vector3 GetCornerAvoidanceTargetPosition(Vector3 firstNormal, Vector3 secondNormal)
	{
		Vector3 val = firstNormal + secondNormal;
		Vector3 val2 = val.normalized;
		if (val2 == Vector3.zero)
		{
			val2 = -((Component)this).transform.forward;
		}
		return ((Component)this).transform.position + val2 * GetAvoidanceDistance();
	}

	private float GetAvoidanceDistance()
	{
		return Random.Range(minTravelDistance, Mathf.Min(maxTravelDistance, 4f));
	}
}
