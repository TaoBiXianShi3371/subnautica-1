using System.Collections.Generic;
using UnityEngine;
using ShakeMode = MainCameraControl.ShakeMode;

namespace ShadowStalkerLeviathanMod;

public class ShadowStalkerVehicleGrabber : MonoBehaviour, IOnTakeDamage
{
	private bool isHoldingVehicleFlag;

	private bool isHoldingPlayerFlag;

	private Vector3 lastPreyWorldPos = Vector3.zero;

	private float timeGrabbed;

	private float holdDuration = 6.5f;

	private float nextDamageTime;

	private float grabCooldownUntil;

	private Vector3 preyInitialPos;

	private Quaternion preyInitialRot;

	private bool playerWasKinematic;

	private int playerDamageStage;

	private readonly List<Collider> ignoredPreyColliders = new List<Collider>();

	private Collider[] myCollidersCache;

	private ShadowStalkerAudioController audioController;

	private SpineUndulationController undulationController;

	private ShadowStalkerAI ai;

	private LiveMixin liveMixin;

	private const float VehicleDamagePerSecond = 14f;

	private const float CooldownAfterRelease = 14f;

	private const float PlayerHoldDuration = 2.65f;

	public Vehicle holdingVehicle { get; private set; }

	public Player holdingPlayer { get; private set; }

	public bool IsHoldingVehicle
	{
		get
		{
			if (isHoldingVehicleFlag)
			{
				return (Object)(object)holdingVehicle != (Object)null;
			}
			return false;
		}
	}

	public bool IsHoldingPlayer
	{
		get
		{
			if (isHoldingPlayerFlag)
			{
				return (Object)(object)holdingPlayer != (Object)null;
			}
			return false;
		}
	}

	public bool IsHoldingAnyPrey
	{
		get
		{
			if (!IsHoldingVehicle)
			{
				return IsHoldingPlayer;
			}
			return true;
		}
	}

	private void Awake()
	{
		audioController = ((Component)this).GetComponent<ShadowStalkerAudioController>();
		undulationController = ((Component)this).GetComponent<SpineUndulationController>();
		ai = ((Component)this).GetComponent<ShadowStalkerAI>();
		liveMixin = ((Component)this).GetComponent<LiveMixin>();
	}

	private void CacheMyColliders()
	{
		myCollidersCache = ((Component)this).GetComponentsInChildren<Collider>(true);
	}

	private void SetIgnorePreyCollisions(GameObject preyRoot, bool ignore)
	{
		if (myCollidersCache == null || myCollidersCache.Length == 0)
		{
			CacheMyColliders();
		}
		if (ignore)
		{
			ignoredPreyColliders.Clear();
			if (!((Object)(object)preyRoot != (Object)null))
			{
				return;
			}
			Collider[] componentsInChildren = preyRoot.GetComponentsInChildren<Collider>(true);
			foreach (Collider val in componentsInChildren)
			{
				if ((Object)(object)val == (Object)null)
				{
					continue;
				}
				ignoredPreyColliders.Add(val);
				for (int j = 0; j < myCollidersCache.Length; j++)
				{
					Collider val2 = myCollidersCache[j];
					if ((Object)(object)val2 != (Object)null && (Object)(object)val2 != (Object)(object)val)
					{
						Physics.IgnoreCollision(val2, val, true);
					}
				}
			}
			return;
		}
		for (int k = 0; k < ignoredPreyColliders.Count; k++)
		{
			Collider val3 = ignoredPreyColliders[k];
			if ((Object)(object)val3 == (Object)null || myCollidersCache == null)
			{
				continue;
			}
			for (int l = 0; l < myCollidersCache.Length; l++)
			{
				Collider val4 = myCollidersCache[l];
				if ((Object)(object)val4 != (Object)null && (Object)(object)val4 != (Object)(object)val3)
				{
					Physics.IgnoreCollision(val4, val3, false);
				}
			}
		}
		ignoredPreyColliders.Clear();
	}

	public bool CanGrabVehicle(Vehicle vehicle)
	{
		if ((Object)(object)vehicle == (Object)null)
		{
			return false;
		}
		if (ShadowStalkerAI.IsPlayerIgnoredByMode())
		{
			return false;
		}
		if ((Object)(object)ai != (Object)null && ai.isFrozenInStasis)
		{
			return false;
		}
		if (Time.time < grabCooldownUntil)
		{
			return false;
		}
		if (IsHoldingAnyPrey)
		{
			return false;
		}
		if ((Object)(object)liveMixin != (Object)null && !liveMixin.IsAlive())
		{
			return false;
		}
		if ((Object)(object)vehicle.liveMixin == (Object)null || !vehicle.liveMixin.IsAlive())
		{
			return false;
		}
		if (vehicle.docked)
		{
			return false;
		}
		return true;
	}

	public bool CanGrabPlayer(Player player)
	{
		if ((Object)(object)player == (Object)null)
		{
			return false;
		}
		if (ShadowStalkerAI.IsPlayerIgnoredByMode())
		{
			return false;
		}
		if ((Object)(object)ai != (Object)null && ai.isFrozenInStasis)
		{
			return false;
		}
		if (Time.time < grabCooldownUntil)
		{
			return false;
		}
		if (IsHoldingAnyPrey)
		{
			return false;
		}
		if ((Object)(object)liveMixin != (Object)null && !liveMixin.IsAlive())
		{
			return false;
		}
		if ((Object)(object)player.liveMixin == (Object)null || !player.liveMixin.IsAlive())
		{
			return false;
		}
		if (ShadowStalkerAI.IsPlayerInAnyVehicleOrSub(player))
		{
			return false;
		}
		if (Lifepod18Manager.IsPlayerInsideLifepod18(player))
		{
			return false;
		}
		return true;
	}

	public bool GrabPlayer(Player player)
	{
		if (!CanGrabPlayer(player))
		{
			return false;
		}
		holdingPlayer = player;
		holdingVehicle = null;
		isHoldingPlayerFlag = true;
		isHoldingVehicleFlag = false;
		lastPreyWorldPos = ((Component)player).transform.position;
		timeGrabbed = Time.time;
		holdDuration = 2.65f;
		playerDamageStage = 0;
		preyInitialPos = ((Component)player).transform.position;
		preyInitialRot = ((Component)player).transform.rotation;
		SetIgnorePreyCollisions(((Component)player).gameObject, ignore: true);
		Rigidbody rigidBody = player.rigidBody;
		if ((Object)(object)rigidBody != (Object)null)
		{
			playerWasKinematic = rigidBody.isKinematic;
			rigidBody.velocity = Vector3.zero;
			rigidBody.angularVelocity = Vector3.zero;
			rigidBody.isKinematic = true;
		}
		if ((Object)(object)audioController != (Object)null)
		{
			audioController.PlayAttackScream();
			audioController.PlayVehicleGrabSound();
		}
		if ((Object)(object)undulationController != (Object)null)
		{
			undulationController.StartVehicleHoldThrash(holdDuration + 0.25f, 1.06f);
		}
		if ((Object)(object)ai != (Object)null)
		{
			ai.OnVehicleGrabbed(((Component)player).gameObject);
		}
		if ((Object)(object)MainCameraControl.main != (Object)null)
		{
			MainCameraControl.main.ShakeCamera(4.2f, holdDuration, (ShakeMode)1, 1f);
		}
		return true;
	}

	public bool GrabVehicle(Vehicle vehicle)
	{
		if (!CanGrabVehicle(vehicle))
		{
			return false;
		}
		holdingVehicle = vehicle;
		holdingPlayer = null;
		isHoldingVehicleFlag = true;
		isHoldingPlayerFlag = false;
		lastPreyWorldPos = ((Component)vehicle).transform.position;
		timeGrabbed = Time.time;
		holdDuration = Random.Range(5.5f, 7.2f);
		nextDamageTime = Time.time + 0.85f;
		preyInitialPos = ((Component)vehicle).transform.position;
		preyInitialRot = ((Component)vehicle).transform.rotation;
		SetIgnorePreyCollisions(((Component)vehicle).gameObject, ignore: true);
		vehicle.SetPhysicsGrabbed(true);
		Rigidbody component = ((Component)vehicle).GetComponent<Rigidbody>();
		if ((Object)(object)component != (Object)null)
		{
			component.velocity = Vector3.zero;
			component.angularVelocity = Vector3.zero;
		}
		Exosuit component2 = ((Component)vehicle).GetComponent<Exosuit>();
		if ((Object)(object)component2 != (Object)null)
		{
			component2.cinematicMode = true;
			if ((Object)(object)vehicle.mainAnimator != (Object)null)
			{
				SafeAnimator.SetBool(vehicle.mainAnimator, "reaper_attack", true);
			}
		}
		if ((Object)(object)audioController != (Object)null)
		{
			audioController.PlayAttackScream();
			audioController.PlayVehicleGrabSound();
		}
		if ((Object)(object)undulationController != (Object)null)
		{
			undulationController.StartVehicleHoldThrash(holdDuration, 0.96f);
		}
		if ((Object)(object)ai != (Object)null)
		{
			ai.OnVehicleGrabbed(((Component)vehicle).gameObject);
		}
		return true;
	}

	private void Update()
	{
		if (isHoldingPlayerFlag || (Object)(object)holdingPlayer != (Object)null)
		{
			UpdatePlayerGrab();
		}
		else if (isHoldingVehicleFlag || (Object)(object)holdingVehicle != (Object)null)
		{
			UpdateVehicleGrab();
		}
	}

	private void LateUpdate()
	{
		if ((Object)(object)holdingPlayer != (Object)null && (Object)(object)holdingPlayer.liveMixin != (Object)null && holdingPlayer.liveMixin.IsAlive())
		{
			ApplyPlayerMouthTransform(Time.time - timeGrabbed);
		}
		else if ((Object)(object)holdingVehicle != (Object)null && (Object)(object)holdingVehicle.liveMixin != (Object)null && holdingVehicle.liveMixin.IsAlive())
		{
			ApplyVehicleMouthTransform(Time.time - timeGrabbed);
		}
	}

	private void ApplyPlayerMouthTransform(float elapsed)
	{
		int num;
		float num2;
		if ((Object)(object)ai != (Object)null)
		{
			num = (ai.isVoidTitan ? 1 : 0);
			if (num != 0)
			{
				num2 = 16.4f;
				goto IL_002b;
			}
		}
		else
		{
			num = 0;
		}
		num2 = 8.2f;
		goto IL_002b;
		IL_002b:
		float num3 = num2;
		float num4 = ((num != 0) ? (-1.1f) : (-0.55f));
		Vector3 val = ((Component)this).transform.position + ((Component)this).transform.forward * num3 + ((Component)this).transform.up * num4;
		float num5 = 13.5f;
		float num6 = ((num != 0) ? 1.5f : 1f);
		Vector3 val2 = (((Component)this).transform.right * (Mathf.Sin(Time.time * num5) * 0.65f) + ((Component)this).transform.up * (Mathf.Cos(Time.time * (num5 * 1.25f)) * 0.42f)) * num6;
		Vector3 val3 = val + val2;
		Vector3 val4 = -((Component)this).transform.forward + ((Component)this).transform.up * 0.14f;
		Quaternion val5 = Quaternion.LookRotation((val4).normalized, Vector3.up);
		Quaternion val6 = Quaternion.Euler(Mathf.Sin(Time.time * 14f) * 9f, Mathf.Cos(Time.time * 11f) * 12f, Mathf.Sin(Time.time * 16f) * 8f);
		Quaternion val7 = val5 * val6;
		float num7 = Mathf.Clamp01(elapsed / 0.28f);
		float num8 = num7 * num7 * (3f - 2f * num7);
		((Component)holdingPlayer).transform.position = Vector3.Lerp(preyInitialPos, val3, num8);
		((Component)holdingPlayer).transform.rotation = Quaternion.Slerp(preyInitialRot, val7, num8);
		if ((Object)(object)holdingPlayer.rigidBody != (Object)null)
		{
			holdingPlayer.rigidBody.velocity = Vector3.zero;
			holdingPlayer.rigidBody.angularVelocity = Vector3.zero;
		}
	}

	private void UpdatePlayerGrab()
	{
		if ((Object)(object)holdingPlayer == (Object)null || (Object)(object)((Component)holdingPlayer).gameObject == (Object)null || (Object)(object)holdingPlayer.liveMixin == (Object)null || !holdingPlayer.liveMixin.IsAlive() || ShadowStalkerAI.IsPlayerInAnyVehicleOrSub(holdingPlayer))
		{
			ReleasePlayer(interruptedByAttack: false);
			return;
		}
		float num = Time.time - timeGrabbed;
		ApplyPlayerMouthTransform(num);
		float num2 = (((Object)(object)ai != (Object)null && ai.isVoidTitan) ? 105f : CreatureConfig.PlayerDamage);
		if (playerDamageStage == 0 && num >= 0.45f)
		{
			playerDamageStage = 1;
			holdingPlayer.liveMixin.TakeDamage(num2 * 0.35f, ((Component)this).transform.position + ((Component)this).transform.forward * 8f, (DamageType)0, ((Component)this).gameObject);
			if ((Object)(object)MainCameraControl.main != (Object)null)
			{
				MainCameraControl.main.ShakeCamera(4.8f, 0.5f, (ShakeMode)1, 1f);
			}
		}
		else if (playerDamageStage == 1 && num >= 1.35f)
		{
			playerDamageStage = 2;
			holdingPlayer.liveMixin.TakeDamage(num2 * 0.3f, ((Component)this).transform.position + ((Component)this).transform.forward * 8f, (DamageType)0, ((Component)this).gameObject);
			if ((Object)(object)MainCameraControl.main != (Object)null)
			{
				MainCameraControl.main.ShakeCamera(5.2f, 0.5f, (ShakeMode)1, 1f);
			}
		}
		else if (playerDamageStage == 2 && num >= 2.25f)
		{
			playerDamageStage = 3;
			if ((Object)(object)undulationController != (Object)null)
			{
				undulationController.StopVehicleHoldThrash();
				undulationController.TriggerBiteJawAnimation(0.75f);
			}
			holdingPlayer.liveMixin.TakeDamage(num2 * 0.35f, ((Component)this).transform.position + ((Component)this).transform.forward * 8f, (DamageType)0, ((Component)this).gameObject);
			if ((Object)(object)MainCameraControl.main != (Object)null)
			{
				MainCameraControl.main.ShakeCamera(6f, 0.7f, (ShakeMode)1, 1f);
			}
		}
		if (num >= holdDuration || !holdingPlayer.liveMixin.IsAlive())
		{
			ReleasePlayer(interruptedByAttack: false);
		}
	}

	private void ApplyVehicleMouthTransform(float elapsed)
	{
		int num;
		float num2;
		if ((Object)(object)ai != (Object)null)
		{
			num = (ai.isVoidTitan ? 1 : 0);
			if (num != 0)
			{
				num2 = 17.6f;
				goto IL_002b;
			}
		}
		else
		{
			num = 0;
		}
		num2 = 8.8f;
		goto IL_002b;
		IL_002b:
		float num3 = num2;
		float num4 = ((num != 0) ? (-1.4f) : (-0.7f));
		Vector3 val = ((Component)this).transform.position + ((Component)this).transform.forward * num3 + ((Component)this).transform.up * num4;
		float num5 = 12.5f;
		float num6 = ((num != 0) ? 1.75f : 1f);
		Vector3 val2 = (((Component)this).transform.right * (Mathf.Sin(Time.time * num5) * 0.85f) + ((Component)this).transform.up * (Mathf.Cos(Time.time * (num5 * 1.2f)) * 0.55f)) * num6;
		Vector3 val3 = val + val2;
		Quaternion val4 = ((Component)this).transform.rotation * Quaternion.Euler(Mathf.Sin(Time.time * 11f) * 9f, 180f + Mathf.Cos(Time.time * 9.5f) * 11f, Mathf.Sin(Time.time * 13f) * 8f);
		float num7 = Mathf.Clamp01(elapsed / 0.42f);
		float num8 = num7 * num7 * (3f - 2f * num7);
		((Component)holdingVehicle).transform.position = Vector3.Lerp(preyInitialPos, val3, num8);
		((Component)holdingVehicle).transform.rotation = Quaternion.Slerp(preyInitialRot, val4, num8);
	}

	private void UpdateVehicleGrab()
	{
		if ((Object)(object)holdingVehicle == (Object)null || (Object)(object)((Component)holdingVehicle).gameObject == (Object)null || !((Component)holdingVehicle).gameObject.activeInHierarchy || (Object)(object)holdingVehicle.liveMixin == (Object)null || !holdingVehicle.liveMixin.IsAlive())
		{
			ReleaseVehicle(shockedByDefense: false);
			return;
		}
		lastPreyWorldPos = ((Component)holdingVehicle).transform.position;
		float num = Time.time - timeGrabbed;
		if (num >= holdDuration)
		{
			ReleaseVehicle(shockedByDefense: false);
			return;
		}
		ApplyVehicleMouthTransform(num);
		if (!(Time.time >= nextDamageTime))
		{
			return;
		}
		nextDamageTime = Time.time + 1f;
		bool flag = (Object)(object)ai != (Object)null && ai.isVoidTitan;
		float num2 = (flag ? 26f : 14f);
		holdingVehicle.liveMixin.TakeDamage(num2, ((Component)this).transform.position + ((Component)this).transform.forward * 8f, (DamageType)0, ((Component)this).gameObject);
		if ((Object)(object)Player.main != (Object)null && (Object)(object)MainCameraControl.main != (Object)null)
		{
			float num3 = Vector3.Distance(((Component)Player.main).transform.position, ((Component)this).transform.position);
			float num4 = (flag ? 50f : 28f);
			if (num3 < num4)
			{
				MainCameraControl.main.ShakeCamera(flag ? 5.2f : 3.6f, 0.8f, (ShakeMode)1, 1f);
			}
		}
		if ((Object)(object)holdingVehicle == (Object)null || (Object)(object)((Component)holdingVehicle).gameObject == (Object)null || !((Component)holdingVehicle).gameObject.activeInHierarchy || (Object)(object)holdingVehicle.liveMixin == (Object)null || !holdingVehicle.liveMixin.IsAlive())
		{
			ReleaseVehicle(shockedByDefense: false);
		}
	}

	public void ReleasePlayer(bool interruptedByAttack)
	{
		if (!isHoldingPlayerFlag && (Object)(object)holdingPlayer == (Object)null)
		{
			return;
		}
		Player val = holdingPlayer;
		holdingPlayer = null;
		isHoldingPlayerFlag = false;
		grabCooldownUntil = Time.time + 14f;
		if ((Object)(object)audioController != (Object)null)
		{
			audioController.StopVehicleGrabSound();
		}
		if ((Object)(object)undulationController != (Object)null)
		{
			undulationController.StopVehicleHoldThrash();
		}
		if ((Object)(object)val != (Object)null && (Object)(object)((Component)val).gameObject != (Object)null)
		{
			Rigidbody rigidBody = val.rigidBody;
			if ((Object)(object)rigidBody != (Object)null)
			{
				rigidBody.isKinematic = playerWasKinematic;
				if ((Object)(object)val.liveMixin != (Object)null && val.liveMixin.IsAlive())
				{
					Vector3 val2 = ((Component)this).transform.forward * 0.75f + Vector3.up * 0.25f;
					Vector3 normalized = (val2).normalized;
					rigidBody.velocity = normalized * 13.5f;
				}
			}
		}
		SetIgnorePreyCollisions(null, ignore: false);
		if (interruptedByAttack && (Object)(object)audioController != (Object)null)
		{
			audioController.PlayAttackScream();
		}
		if ((Object)(object)ai != (Object)null)
		{
			ai.OnVehicleReleased(((Object)(object)val != (Object)null) ? ((Component)val).gameObject : null, interruptedByAttack);
		}
	}

	public void ReleaseVehicle(bool shockedByDefense)
	{
		if (!isHoldingVehicleFlag && (Object)(object)holdingVehicle == (Object)null)
		{
			return;
		}
		Vehicle val = holdingVehicle;
		holdingVehicle = null;
		isHoldingVehicleFlag = false;
		grabCooldownUntil = Time.time + 14f;
		if ((Object)(object)audioController != (Object)null)
		{
			audioController.StopVehicleGrabSound();
		}
		if ((Object)(object)undulationController != (Object)null)
		{
			undulationController.StopVehicleHoldThrash();
		}
		if ((Object)(object)val != (Object)null && (Object)(object)((Component)val).gameObject != (Object)null)
		{
			val.SetPhysicsGrabbed(false);
			Exosuit component = ((Component)val).GetComponent<Exosuit>();
			if ((Object)(object)component != (Object)null)
			{
				component.cinematicMode = false;
				if ((Object)(object)val.mainAnimator != (Object)null)
				{
					SafeAnimator.SetBool(val.mainAnimator, "reaper_attack", false);
				}
			}
			Rigidbody component2 = ((Component)val).GetComponent<Rigidbody>();
			if ((Object)(object)component2 != (Object)null)
			{
				bool flag = (Object)(object)ai != (Object)null && ai.isVoidTitan;
				Vector3 val2 = ((Component)this).transform.forward * 0.8f + Vector3.up * 0.2f;
				Vector3 normalized = (val2).normalized;
				component2.AddForce(normalized * (flag ? 18f : 9.5f), (ForceMode)1);
				component2.angularVelocity = Vector3.zero;
			}
		}
		SetIgnorePreyCollisions(null, ignore: false);
		if (shockedByDefense)
		{
			if ((Object)(object)audioController != (Object)null)
			{
				audioController.PlayAttackScream();
			}
		}
		if ((Object)(object)ai != (Object)null)
		{
			ai.OnVehicleReleased(((Object)(object)val != (Object)null && (Object)(object)((Component)val).gameObject != (Object)null) ? ((Component)val).gameObject : null, shockedByDefense);
		}
	}

	public void ForceReleaseAll()
	{
		if (isHoldingPlayerFlag || (Object)(object)holdingPlayer != (Object)null)
		{
			ReleasePlayer(interruptedByAttack: true);
		}
		if (isHoldingVehicleFlag || (Object)(object)holdingVehicle != (Object)null)
		{
			ReleaseVehicle(shockedByDefense: true);
		}
		if ((Object)(object)audioController != (Object)null)
		{
			audioController.StopVehicleGrabSound();
		}
	}

	public void OnTakeDamage(DamageInfo damageInfo)
	{
		if ((Object)(object)holdingPlayer != (Object)null && damageInfo.damage > 5f)
		{
			ReleasePlayer(interruptedByAttack: true);
		}
		else if ((Object)(object)holdingVehicle != (Object)null && ((int)damageInfo.type == 8 || damageInfo.damage >= 25f))
		{
			ReleaseVehicle(shockedByDefense: true);
		}
	}

	public void OnShocked(float electricalDamage = 0f)
	{
		ForceReleaseAll();
	}

	private void OnDisable()
	{
		ForceReleaseAll();
	}
}
