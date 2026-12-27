using System.Collections;
using SeamothAirBladder.Items;
using SeamothAirBladder.UI;
using SeamothAirBladder.Utilities;
using UnityEngine;

namespace SeamothAirBladder.Mono;

public class SeamothAirBladderBehavior : MonoBehaviour
{
	private const int MaxFramesWithoutModule = 10;

	private const float RechargeSurfaceLevel = Constants.SurfaceLevel - 0.5f;

	private SeamothAirBladderBar? bar;

	private SeamothAirBladderAudio? audio;

	private Rigidbody? seamothRigidbody;

	private float prevYPosition = float.MinValue;

	private Vehicle? cachedVehicle;

	private int framesWithoutModule;

	private Coroutine? barPositionRetryCoroutine;

	private float lastRechargeSoundTime = -10f;

	private bool warnedMissingRigidbody;

	public float AirCapacity { get; } = 100f;

	public float AirDischargeRate { get; } = 10f;

	public float AirRechargeRate { get; } = 40f;

	public float AirRemaining { get; private set; } = 100f;

	public bool IsInflated { get; private set; }

	private void Awake()
	{
		bar = new SeamothAirBladderBar();
		bar.Create();

		PrefabIdentifier component = GetComponent<PrefabIdentifier>();
		if (component != null && SeamothAirBladderStateManager.TryRestoreAirState(component.Id, out float airRemaining))
		{
			AirRemaining = airRemaining;
		}

		cachedVehicle = GetComponent<Vehicle>();
		seamothRigidbody = GetComponentInParent<Rigidbody>();

		audio = GetComponent<SeamothAirBladderAudio>();
		if (audio == null)
		{
			audio = gameObject.AddComponent<SeamothAirBladderAudio>();
		}

		prevYPosition = transform.position.y;
	}

	private void Update()
	{
		if (!HasAirBladderModule())
		{
			framesWithoutModule++;
			if (framesWithoutModule >= MaxFramesWithoutModule)
			{
				Destroy(this);
				return;
			}
		}
		else
		{
			framesWithoutModule = 0;
		}

		HandleInflation();
		HandleRechargeWithSurfaceCrossing();
		bar?.Update(AirRemaining, AirCapacity);
		prevYPosition = transform.position.y;
	}

	private void OnDestroy()
	{
		PrefabIdentifier component = GetComponent<PrefabIdentifier>();
		if (component != null)
		{
			SeamothAirBladderStateManager.UpdateAirState(component.Id, AirRemaining);
		}

		bar?.DestroyBar();
	}

	public void Inflate()
	{
		if (IsBelowSurface() && AirRemaining > 0f && !IsInflated)
		{
			IsInflated = true;
			audio?.PlayInflateSound();
		}
	}

	public void Deflate()
	{
		if (IsInflated)
		{
			IsInflated = false;
			audio?.StopInflateSound();
		}
	}

	public void StartDockedRecharge()
	{
		if (AirRemaining < AirCapacity)
		{
			AirRemaining = AirCapacity;
			StartCoroutine(PlayRechargeSoundWithDelay(1f));
		}
	}

	public void UpdateAirStateInConfig()
	{
		PrefabIdentifier component = GetComponent<PrefabIdentifier>();
		if (component != null)
		{
			SeamothAirBladderStateManager.UpdateAirState(component.Id, AirRemaining);
		}
	}

	public void RefreshBarPosition()
	{
		bar?.RefreshPosition();
	}

	public void HideBar()
	{
		bar?.HideBar();
	}

	public void RefreshBarPositionWithRetry()
	{
		if (barPositionRetryCoroutine != null)
		{
			StopCoroutine(barPositionRetryCoroutine);
		}

		barPositionRetryCoroutine = StartCoroutine(RetryRefreshBarPosition());
	}

	private IEnumerator RetryRefreshBarPosition()
	{
		for (int attempt = 0; attempt < 20; attempt++)
		{
			bar?.RefreshPosition();
			if (bar != null && bar.IsPositioned())
			{
				yield break;
			}

			yield return new WaitForSeconds(0.1f);
		}

		Plugin.Log?.LogWarning("[AirBladderBehavior] Failed to position bar after 20 attempts");
	}

	private bool HasAirBladderModule()
	{
		if (cachedVehicle == null)
		{
			return false;
		}

		TechType airBladderTechType = SeamothAirBladderModule.TechType;
		int slotCount = cachedVehicle.GetSlotCount();
		for (int i = 0; i < slotCount; i++)
		{
			if (cachedVehicle.GetSlotBinding(i) == airBladderTechType)
			{
				return true;
			}
		}

		return false;
	}

	private void HandleInflation()
	{
		if (!IsInflated)
		{
			return;
		}

		float surfaceDistance = RechargeSurfaceLevel - transform.position.y;
		if (surfaceDistance <= 0f)
		{
			StopUpwardVelocity(seamothRigidbody);
			Deflate();
			return;
		}

		AirRemaining -= AirDischargeRate * Time.deltaTime;
		if (AirRemaining <= 0f)
		{
			AirRemaining = 0f;
			Deflate();
			return;
		}

		if (seamothRigidbody != null)
		{
			float buoyancyForce = Mathf.Clamp(Plugin.Options.BuoyancyForce, Constants.MinBuoyancyForce, Constants.MaxBuoyancyForce);
			ApplySafeBuoyancy(seamothRigidbody, buoyancyForce, surfaceDistance);
			return;
		}

		if (!warnedMissingRigidbody)
		{
			warnedMissingRigidbody = true;
			Plugin.Log?.LogWarning("Seamoth Rigidbody not found, cannot apply buoyancy.");
		}
	}

	private static void ApplySafeBuoyancy(Rigidbody rigidBody, float buoyancyForce, float surfaceDistance)
	{
		// Taper the maximum upward speed to zero before reaching the recharge depth.
		// This keeps the Seamoth from breaching the surface at high speed while still
		// allowing a brisk ascent from deeper water.
		float speedLimit = Constants.MaxAscentSpeed * Mathf.Clamp01(surfaceDistance / Constants.SurfaceBrakeDistance);
		float verticalSpeed = rigidBody.velocity.y;
		if (verticalSpeed >= speedLimit)
		{
			if (verticalSpeed > speedLimit)
			{
				Vector3 velocity = rigidBody.velocity;
				velocity.y = speedLimit;
				rigidBody.velocity = velocity;
			}

			return;
		}

		float acceleration = Mathf.Min(buoyancyForce / Mathf.Max(rigidBody.mass, 0.01f), 8f);
		float deltaSpeed = Mathf.Min(acceleration * Time.deltaTime, speedLimit - verticalSpeed);
		if (deltaSpeed > 0f)
		{
			rigidBody.AddForce(Vector3.up * deltaSpeed, ForceMode.VelocityChange);
		}
	}

	private static void StopUpwardVelocity(Rigidbody? rigidBody)
	{
		if (rigidBody != null && rigidBody.velocity.y > 0f)
		{
			Vector3 velocity = rigidBody.velocity;
			velocity.y = 0f;
			rigidBody.velocity = velocity;
		}
	}

	private void HandleRechargeWithSurfaceCrossing()
	{
		bool crossedFromBelow = prevYPosition < RechargeSurfaceLevel;
		if (transform.position.y >= RechargeSurfaceLevel)
		{
			if (crossedFromBelow && AirRemaining < AirCapacity && Time.time - lastRechargeSoundTime >= 2f)
			{
				audio?.PlayRechargeSound();
				lastRechargeSoundTime = Time.time;
			}

			AirRemaining = Mathf.Min(AirRemaining + AirRechargeRate * Time.deltaTime, AirCapacity);
		}
	}

	private IEnumerator PlayRechargeSoundWithDelay(float delay)
	{
		yield return new WaitForSeconds(delay);
		audio?.PlayRechargeSound();
	}

	private bool IsAboveSurface()
	{
		return transform.position.y >= Constants.SurfaceLevel;
	}

	private bool IsBelowSurface()
	{
		return transform.position.y < Constants.SurfaceLevel;
	}
}
