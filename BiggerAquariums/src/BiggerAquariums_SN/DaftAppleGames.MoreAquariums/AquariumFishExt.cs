using System.Collections.Generic;
using UnityEngine;

namespace DaftAppleGames.MoreAquariums;

public class AquariumFishExt : MonoBehaviour
{
	[Header("Settings")]
	[SerializeField]
	private List<Collider> movementColliders = new List<Collider>();

	[SerializeField]
	private List<Collider> exclusionColliders = new List<Collider>();

	[SerializeField]
	private FishManager fishManager;

	[SerializeField]
	private FishSettings fishSettings;

	[Header("Debug")]
	[SerializeField]
	private Vector3 currentDirection;

	[SerializeField]
	private float currentSpeed;

	[SerializeField]
	private float normalSpeed;

	[SerializeField]
	private Vector3 targetPosition = Vector3.zero;

	[SerializeField]
	private Vector3 directionToTargetRaw;

	[SerializeField]
	private Vector3 directionToTargetModified;

	[SerializeField]
	private bool isDarting;

	[SerializeField]
	private float dartEndTime;

	[SerializeField]
	private float nextDartTime;

	private float _noiseOffsetX;

	private float _noiseOffsetY;

	private float _noiseOffsetZ;

	internal void Initialize(FishManager newFishManager, FishSettings newFishSettings, List<Collider> newMovementColliders, List<Collider> newExclusionColliders)
	{
		if (!(newFishManager != null) || !(newFishSettings != null) || newMovementColliders == null || newMovementColliders.Count == 0)
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("Cannot initialize fish movement with invalid settings.");
			DisableOnError();
			return;
		}
		fishManager = newFishManager;
		fishSettings = newFishSettings;
		movementColliders = newMovementColliders;
		exclusionColliders = newExclusionColliders ?? new List<Collider>();
		this.enabled = false;
	}

	internal void ActivateMovement()
	{
		if (!(fishManager != null) || !(fishSettings != null) || movementColliders == null || movementColliders.Count == 0)
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("Cannot activate fish movement before it is initialized.");
			DisableOnError();
			return;
		}
		currentDirection = Random.onUnitSphere;
		normalSpeed = fishSettings.baseSpeed + Random.Range(0f, fishSettings.randomSpeedModifier);
		currentSpeed = normalSpeed;
		_noiseOffsetX = Random.value * 100f;
		_noiseOffsetY = Random.value * 100f;
		_noiseOffsetZ = Random.value * 100f;
		PickNewTarget();
		ScheduleNextDart();
		this.enabled = true;
	}

	internal void DeactivateMovement()
	{
		this.enabled = false;
	}

	private void DisableOnError()
	{
		fishManager = null;
		fishSettings = null;
		movementColliders = null;
		exclusionColliders = null;
		this.enabled = false;
	}

	private void Update()
	{
		if (movementColliders.Count != 0)
		{
			HandleDarting();
			Vector3 val = targetPosition - this.transform.position;
			directionToTargetRaw = val.normalized;
			if (directionToTargetRaw.sqrMagnitude < 0.0001f)
			{
				PickNewTarget();
				val = targetPosition - this.transform.position;
				directionToTargetRaw = val.normalized;
			}
			directionToTargetModified = directionToTargetRaw;
			if (fishSettings.steerFromBounds)
			{
				directionToTargetModified += GetBoundsDirectionMulti();
			}
			if (fishSettings.avoidOtherFish)
			{
				directionToTargetModified += AvoidOtherFish();
			}
			if (fishSettings.applyNoise)
			{
				directionToTargetModified += GetNoiseDirection() * fishSettings.noiseInfluence;
			}
			directionToTargetModified = directionToTargetModified.normalized;
			currentDirection = Vector3.Slerp(currentDirection, directionToTargetModified, fishSettings.turnSpeed * Time.deltaTime);
			if (fishSettings.limitPitch)
			{
				Quaternion val2 = Quaternion.LookRotation(currentDirection, Vector3.up);
				Vector3 eulerAngles = val2.eulerAngles;
				val2 = Quaternion.Euler(0f - Mathf.Clamp(Vector3.Dot(currentDirection.normalized, Vector3.up) * fishSettings.pitchScaling, fishSettings.minPitch, fishSettings.maxPitch), eulerAngles.y, 0f);
				this.transform.rotation = Quaternion.Slerp(this.transform.rotation, val2, fishSettings.turnSpeed * Time.deltaTime);
			}
			else
			{
				this.transform.rotation = Quaternion.LookRotation(currentDirection, Vector3.up);
			}
			Transform transform = this.transform;
			transform.position += currentDirection * (currentSpeed * Time.deltaTime);
			if (fishSettings.clampToBounds)
			{
				this.transform.position = GetNearestValidPoint(this.transform.position);
			}
			Vector3 pos = this.transform.position;
			if (PushOutsideExclusions(ref pos))
			{
				this.transform.position = pos;
				PickNewTarget();
			}
			if (Vector3.Distance(this.transform.position, targetPosition) < fishSettings.arrivalDistance)
			{
				PickNewTarget();
			}
		}
	}

	private void PickNewTarget()
	{
		for (int i = 0; i < 20; i++)
		{
			Collider col = movementColliders[Random.Range(0, movementColliders.Count)];
			Vector3 randomPointInsideCollider = GetRandomPointInsideCollider(col);
			if (IsPathContained(this.transform.position, randomPointInsideCollider))
			{
				targetPosition = randomPointInsideCollider;
				return;
			}
		}
		targetPosition = GetNearestValidPoint(this.transform.position);
	}

	private bool IsPathContained(Vector3 from, Vector3 to)
	{
		for (int i = 0; i <= 10; i++)
		{
			Vector3 pos = Vector3.Lerp(from, to, (float)i / 10f);
			if (!IsPointInsideAnyCollider(pos) || IsPointInsideExclusion(pos))
			{
				return false;
			}
		}
		return true;
	}

	private bool IsPointInsideAnyCollider(Vector3 pos)
	{
		foreach (Collider movementCollider in movementColliders)
		{
			if (IsPointInsideCollider(movementCollider, pos))
			{
				return true;
			}
		}
		return false;
	}

	private bool IsPointInsideExclusion(Vector3 pos)
	{
		foreach (Collider exclusionCollider in exclusionColliders)
		{
			if (IsPointInsideCollider(exclusionCollider, pos))
			{
				return true;
			}
		}
		return false;
	}

	private bool PushOutsideExclusions(ref Vector3 pos)
	{
		bool result = false;
		foreach (Collider exclusionCollider in exclusionColliders)
		{
			if (IsPointInsideCollider(exclusionCollider, pos))
			{
				pos = GetNearestPointOutsideCollider(exclusionCollider, pos);
				result = true;
			}
		}
		return result;
	}

	private Vector3 GetNearestPointOutsideCollider(Collider col, Vector3 pos)
	{
		BoxCollider val = (BoxCollider)((col is BoxCollider) ? col : null);
		if ((val != null))
		{
			Vector3 val2 = val.transform.InverseTransformPoint(pos);
			Vector3 val3 = val.center - val.size * 0.5f;
			Vector3 val4 = val.center + val.size * 0.5f;
			float num = val2.x - val3.x;
			int num2 = 0;
			float num3 = val4.x - val2.x;
			if (num3 < num)
			{
				num = num3;
				num2 = 1;
			}
			num3 = val2.y - val3.y;
			if (num3 < num)
			{
				num = num3;
				num2 = 2;
			}
			num3 = val4.y - val2.y;
			if (num3 < num)
			{
				num = num3;
				num2 = 3;
			}
			num3 = val2.z - val3.z;
			if (num3 < num)
			{
				num = num3;
				num2 = 4;
			}
			if (val4.z - val2.z < num)
			{
				num2 = 5;
			}
			switch (num2)
			{
			case 0:
				val2.x = val3.x - 0.01f;
				break;
			case 1:
				val2.x = val4.x + 0.01f;
				break;
			case 2:
				val2.y = val3.y - 0.01f;
				break;
			case 3:
				val2.y = val4.y + 0.01f;
				break;
			case 4:
				val2.z = val3.z - 0.01f;
				break;
			case 5:
				val2.z = val4.z + 0.01f;
				break;
			}
			return val.transform.TransformPoint(val2);
		}
		SphereCollider val5 = (SphereCollider)((col is SphereCollider) ? col : null);
		if ((val5 != null))
		{
			Vector3 val6 = val5.transform.TransformPoint(val5.center);
			float num4 = val5.radius * Mathf.Max(val5.transform.lossyScale.x, Mathf.Max(val5.transform.lossyScale.y, val5.transform.lossyScale.z));
			Vector3 val7 = pos - val6;
			if (val7.sqrMagnitude < 0.0001f)
			{
				val7 = Vector3.up;
			}
			return val6 + val7.normalized * (num4 + 0.01f);
		}
		return pos;
	}

	private bool IsPointInsideCollider(Collider col, Vector3 worldPos)
	{
		BoxCollider val;
		if ((val = (BoxCollider)((col is BoxCollider) ? col : null)) != null)
		{
			Vector3 val2 = val.transform.InverseTransformPoint(worldPos);
			Vector3 center = val.center;
			Vector3 val3 = val.size * 0.5f;
			if (val2.x >= center.x - val3.x && val2.x <= center.x + val3.x && val2.y >= center.y - val3.y && val2.y <= center.y + val3.y && val2.z >= center.z - val3.z)
			{
				return val2.z <= center.z + val3.z;
			}
			return false;
		}
		SphereCollider val4;
		if ((val4 = (SphereCollider)((col is SphereCollider) ? col : null)) != null)
		{
			Vector3 val5 = val4.transform.TransformPoint(val4.center);
			float num = val4.radius * Mathf.Max(val4.transform.lossyScale.x, Mathf.Max(val4.transform.lossyScale.y, val4.transform.lossyScale.z));
			return Vector3.Distance(val5, worldPos) <= num;
		}
		return false;
	}

	private Vector3 GetRandomPointInsideCollider(Collider col)
	{
		BoxCollider val;
		if ((val = (BoxCollider)((col is BoxCollider) ? col : null)) != null)
		{
			Vector3 center = val.center;
			Vector3 val2 = val.size * 0.5f;
			Vector3 val3 = default(Vector3);
			val3 = new Vector3(Random.Range(center.x - val2.x, center.x + val2.x), Random.Range(center.y - val2.y, center.y + val2.y), Random.Range(center.z - val2.z, center.z + val2.z));
			return val.transform.TransformPoint(val3);
		}
		SphereCollider val4;
		if ((val4 = (SphereCollider)((col is SphereCollider) ? col : null)) != null)
		{
			Vector3 center2 = val4.center;
			float radius = val4.radius;
			Vector3 val5 = Random.insideUnitSphere * radius + center2;
			return val4.transform.TransformPoint(val5);
		}
		Bounds bounds = col.bounds;
		return bounds.center;
	}

	private Vector3 GetNearestValidPoint(Vector3 pos)
	{
		Vector3 result = pos;
		float num = float.MaxValue;
		foreach (Collider movementCollider in movementColliders)
		{
			Vector3 val = ClampToCollider(movementCollider, pos);
			float num2 = Vector3.Distance(pos, val);
			if (num2 < num)
			{
				num = num2;
				result = val;
			}
		}
		return result;
	}

	private Vector3 ClampToCollider(Collider col, Vector3 pos)
	{
		BoxCollider val;
		if ((val = (BoxCollider)((col is BoxCollider) ? col : null)) != null)
		{
			Vector3 val2 = val.transform.InverseTransformPoint(pos);
			Vector3 center = val.center;
			Vector3 val3 = val.size * 0.5f;
			val2.x = Mathf.Clamp(val2.x, center.x - val3.x, center.x + val3.x);
			val2.y = Mathf.Clamp(val2.y, center.y - val3.y, center.y + val3.y);
			val2.z = Mathf.Clamp(val2.z, center.z - val3.z, center.z + val3.z);
			return val.transform.TransformPoint(val2);
		}
		SphereCollider val4;
		if ((val4 = (SphereCollider)((col is SphereCollider) ? col : null)) != null)
		{
			Vector3 val5 = val4.transform.TransformPoint(val4.center);
			float num = val4.radius * Mathf.Max(val4.transform.lossyScale.x, Mathf.Max(val4.transform.lossyScale.y, val4.transform.lossyScale.z));
			Vector3 val6 = pos - val5;
			if (val6.magnitude > num)
			{
				return val5 + val6.normalized * (num - 0.01f);
			}
		}
		return pos;
	}

	private Vector3 GetBoundsDirectionMulti()
	{
		Vector3 val = Vector3.zero;
		foreach (Collider movementCollider in movementColliders)
		{
			val += GetBoundsDirectionForCollider(movementCollider);
		}
		return val.normalized * fishSettings.boundarySteerStrength;
	}

	private Vector3 GetBoundsDirectionForCollider(Collider col)
	{
		BoxCollider val;
		if ((val = (BoxCollider)((col is BoxCollider) ? col : null)) != null)
		{
			Vector3 val2 = val.transform.InverseTransformPoint(this.transform.position) - val.center;
			Vector3 val3 = val.size * 0.5f;
			Vector3 zero = Vector3.zero;
			if (Mathf.Abs(val2.x) > val3.x - fishSettings.boundaryMargin)
			{
				zero.x = 0f - Mathf.Sign(val2.x);
			}
			if (Mathf.Abs(val2.y) > val3.y - fishSettings.boundaryMargin)
			{
				zero.y = 0f - Mathf.Sign(val2.y);
			}
			if (Mathf.Abs(val2.z) > val3.z - fishSettings.boundaryMargin)
			{
				zero.z = 0f - Mathf.Sign(val2.z);
			}
			return val.transform.TransformDirection(zero);
		}
		SphereCollider val4;
		if ((val4 = (SphereCollider)((col is SphereCollider) ? col : null)) != null)
		{
			Vector3 val5 = val4.transform.TransformPoint(val4.center);
			float num = val4.radius * Mathf.Max(val4.transform.lossyScale.x, Mathf.Max(val4.transform.lossyScale.y, val4.transform.lossyScale.z));
			Vector3 val6 = val5 - this.transform.position;
			float magnitude = val6.magnitude;
			if (magnitude > num - fishSettings.boundaryMargin)
			{
				float num2 = Mathf.InverseLerp(num, num - fishSettings.boundaryMargin, magnitude);
				return val6.normalized * num2;
			}
		}
		return Vector3.zero;
	}

	private Vector3 GetNoiseDirection()
	{
		float num = Time.time * fishSettings.noiseSpeed;
		float num2 = Mathf.PerlinNoise(_noiseOffsetX, num) * 2f - 1f;
		float num3 = Mathf.PerlinNoise(_noiseOffsetY, num + 10f) * 2f - 1f;
		float num4 = Mathf.PerlinNoise(_noiseOffsetZ, num + 20f) * 2f - 1f;
		Vector3 val = new Vector3(num2, num3, num4);
		return val.normalized;
	}

	private Vector3 AvoidOtherFish()
	{
		Vector3 val = Vector3.zero;
		int num = 0;
		foreach (AquariumFishExt fish in fishManager.FishList)
		{
			if ((fish != null) && !((Object)fish == (Object)this) && fish.enabled && fish.gameObject.activeInHierarchy)
			{
				float num2 = Vector3.Distance(this.transform.position, fish.transform.position);
				if (!(num2 <= 0.0001f) && num2 < fishSettings.avoidanceRadius)
				{
					Vector3 val2 = val;
					Vector3 val3 = this.transform.position - fish.transform.position;
					val = val2 + val3.normalized / num2;
					num++;
				}
			}
		}
		if (num > 0)
		{
			val = val / (float)num * fishSettings.avoidanceStrength;
		}
		return val;
	}

	private void HandleDarting()
	{
		if (fishSettings.randomDarting)
		{
			if (isDarting && Time.time > dartEndTime)
			{
				isDarting = false;
				currentSpeed = normalSpeed;
				ScheduleNextDart();
			}
			else if (!isDarting && Time.time > nextDartTime)
			{
				isDarting = true;
				currentSpeed = normalSpeed * fishSettings.dartSpeedMultiplier;
				dartEndTime = Time.time + fishSettings.dartDuration;
			}
		}
	}

	private void ScheduleNextDart()
	{
		nextDartTime = Time.time + Random.Range(fishSettings.dartIntervalMin, fishSettings.dartIntervalMax);
	}

	private void OnDrawGizmosSelected()
	{
		if (targetPosition != Vector3.zero)
		{
			Gizmos.color = Color.cyan;
			Gizmos.DrawSphere(targetPosition, 0.1f);
			Gizmos.DrawLine(this.transform.position, targetPosition);
		}
	}
}
