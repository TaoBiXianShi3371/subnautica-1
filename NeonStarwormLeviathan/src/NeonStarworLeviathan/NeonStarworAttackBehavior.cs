using System;
using System.Collections;
using System.Reflection;
using BepInEx.Logging;
using FMOD;
using Nautilus.Handlers;
using Nautilus.Utility;
using UnityEngine;

namespace NeonStarworLeviathan;

public class NeonStarworAttackBehavior : MonoBehaviour
{
	public Transform mouthTransform;

	public Transform headTransform;

	public NeonStarworSpineDynamics spineDynamics;

	private Creature _creature;

	private Rigidbody _rb;

	private LiveMixin _selfLiveMixin;

	private Collider[] _selfColliders;

	private LastTarget _lastTarget;

	private FMODAsset _closeRoarSound;

	private FMODAsset _farRoarSound;

	private FMODAsset _playerBiteSound;

	private FMODAsset _fishBiteSound;

	private FMODAsset _fishSplatSound;

	private FMODAsset _vehicleAttackSound;

	private FMOD_CustomLoopingEmitter _vehicleGrabEmitter;

	private float _nextAttackTime;

	private float _nextFishBiteTime;

	private float _feedingCooldownUntil;

	private float _nextCheckTime;

	private float _nextRoarTime;

	private Vehicle _grabbedVehicle;

	private Collider[] _grabbedVehicleColliders;

	private float _grabStartTime;

	private const float GrabDuration = 3f;

	private float _grabDamagePerTick;

	private static readonly FieldInfo VehicleEnergyField = typeof(Vehicle).GetField("energyInterface", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private float _nextGrabDamageTickTime;

	private readonly Collider[] _vehicleHitBuffer = new Collider[128];

	private readonly Collider[] _preyHitBuffer = new Collider[256];

	private void DrainVehiclePower(Vehicle vehicle, float amount)
	{
		if (vehicle == null || amount <= 0f)
		{
			return;
		}

		try
		{
			EnergyInterface energy = vehicle.GetComponent<EnergyInterface>();
			if (energy == null)
			{
				energy = vehicle.GetComponentInChildren<EnergyInterface>();
			}
			if (energy == null && VehicleEnergyField != null)
			{
				energy = VehicleEnergyField.GetValue(vehicle) as EnergyInterface;
			}

			if (energy != null)
			{
				energy.GetValues(out float charge, out float capacity);
				_ = charge;
				float drain = capacity > 0f ? capacity * (amount / 100f) : amount * 2f;
				energy.ConsumeEnergy(drain);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				log.LogError("[NeonStarwor] Error draining vehicle energy: " + ex.Message);
			}
		}
	}

	private void Start()
	{
		if (!IsSpawnAllowedAtCurrentPosition())
		{
			Destroy(gameObject);
			return;
		}

		_creature = GetComponent<Creature>();
		_rb = GetComponent<Rigidbody>();
		_selfLiveMixin = GetComponent<LiveMixin>();
		_lastTarget = GetComponent<LastTarget>();
		_selfColliders = GetComponentsInChildren<Collider>(true);
		if (_rb != null)
		{
			_rb.centerOfMass = Vector3.zero;
		}
		if (mouthTransform == null)
		{
			mouthTransform = NeonStarworAsset.FindDeepChild(transform, "Mouth") ?? transform;
		}
		if (headTransform == null)
		{
			headTransform = NeonStarworAsset.FindDeepChild(transform, "Head") ?? mouthTransform;
		}
		if (spineDynamics == null)
		{
			spineDynamics = GetComponent<NeonStarworSpineDynamics>();
		}

		_closeRoarSound = AudioUtils.GetFmodAsset("event:/creature/reaper/idle");
		_farRoarSound = AudioUtils.GetFmodAsset("event:/creature/ghostleviathan/idle");
		_playerBiteSound = AudioUtils.GetFmodAsset("event:/creature/reaper/attack_player_bite");
		_fishBiteSound = AudioUtils.GetFmodAsset("event:/creature/boneshark/bite");
		_fishSplatSound = AudioUtils.GetFmodAsset("event:/sub/common/fishsplat");
		_vehicleAttackSound = AudioUtils.GetFmodAsset("event:/creature/reaper/attack_seamoth");

		Transform emitterParent = mouthTransform != null ? mouthTransform : transform;
		_vehicleGrabEmitter = emitterParent.gameObject.AddComponent<FMOD_CustomLoopingEmitter>();
		_vehicleGrabEmitter.SetAsset(_vehicleAttackSound);
		_vehicleGrabEmitter.followParent = true;
		_nextRoarTime = Time.time + UnityEngine.Random.Range(3f, 8f);
	}

	private bool IsSpawnAllowedAtCurrentPosition()
	{
		if (ModConfig.Instance == null)
		{
			return true;
		}

		Vector3 position = transform.position;
		if (!ModConfig.Instance.SpawnDunes && Vector3.Distance(position, new Vector3(-1400f, -250f, 500f)) < 350f)
		{
			return false;
		}
		if (!ModConfig.Instance.SpawnMountains && Vector3.Distance(position, new Vector3(1050f, -270f, 1100f)) < 350f)
		{
			return false;
		}
		if (!ModConfig.Instance.SpawnBloodKelp && Vector3.Distance(position, new Vector3(-964f, -292f, -565f)) < 350f)
		{
			return false;
		}
		if (!ModConfig.Instance.SpawnVoid && Vector3.Distance(position, new Vector3(-1600f, -250f, 100f)) < 350f)
		{
			return false;
		}
		if (!ModConfig.Instance.SpawnLostRiver && Vector3.Distance(position, new Vector3(-317f, -685f, 255f)) < 350f)
		{
			return false;
		}
		if (!ModConfig.Instance.SpawnUnderwaterIslands && Vector3.Distance(position, new Vector3(-126f, -77f, 1092f)) < 350f)
		{
			return false;
		}
		return true;
	}

	public void OnMouthTouch(Collider other)
	{
		if (other == null || other.transform.IsChildOf(transform) || (_selfLiveMixin != null && !_selfLiveMixin.IsAlive()) || _grabbedVehicle != null || Time.time < _nextFishBiteTime || Time.time < _feedingCooldownUntil)
		{
			return;
		}

		Creature prey = other.GetComponentInParent<Creature>();
		if (prey != null && prey != _creature)
		{
			LiveMixin live = prey.liveMixin != null ? prey.liveMixin : prey.GetComponent<LiveMixin>();
			if (live != null && live.IsAlive() && !IsLeviathanCreature(prey, live))
			{
				Vector3 jawPos = mouthTransform != null ? mouthTransform.position : transform.position;
				KillPreyCreature(live, jawPos, _lastTarget);
			}
		}
	}

	private void Update()
	{
		if (_selfLiveMixin != null && !_selfLiveMixin.IsAlive())
		{
			if (_grabbedVehicle != null)
			{
				ReleaseGrabbedVehicle(false);
			}
			if (_vehicleGrabEmitter != null)
			{
				_vehicleGrabEmitter.Stop();
			}
			if (spineDynamics != null)
			{
				spineDynamics.SetLungingState(false);
			}
			return;
		}

		if (_grabbedVehicle == null && Time.time >= _nextRoarTime)
		{
			_nextRoarTime = Time.time + UnityEngine.Random.Range(13f, 22f);
			PlayRoarWithJawAnim();
		}

		bool invisible = GameModeUtils.IsInvisible();
		if (invisible && _grabbedVehicle != null)
		{
			ReleaseGrabbedVehicle(false);
			if (_vehicleGrabEmitter != null)
			{
				_vehicleGrabEmitter.Stop();
			}
		}

		if (_grabbedVehicle != null)
		{
			UpdateVehicleGrab();
			return;
		}

		Vector3 mouthPos = mouthTransform != null ? mouthTransform.position : transform.position;
		Vector3 headPos = headTransform != null ? headTransform.position : mouthPos;

		LastTarget lastTarget = _lastTarget;
		if (lastTarget != null && lastTarget.target != null)
		{
			Creature targetCreature = lastTarget.target.GetComponentInParent<Creature>();
			if (targetCreature != null)
			{
				LiveMixin targetLive = targetCreature.liveMixin != null ? targetCreature.liveMixin : targetCreature.GetComponent<LiveMixin>();
				if (IsLeviathanCreature(targetCreature, targetLive))
				{
					lastTarget.SetTarget(null);
					if (_creature != null)
					{
						_creature.Aggression.Value = 0f;
					}
				}
				else if (Time.time < _feedingCooldownUntil)
				{
					lastTarget.SetTarget(null);
					if (_creature != null)
					{
						_creature.Hunger.Value = 0f;
					}
				}
				else if (targetLive != null && targetLive.IsAlive() && Time.time >= _nextFishBiteTime)
				{
					float mouthDistance = Vector3.Distance(mouthPos, targetCreature.transform.position);
					float headDistance = Vector3.Distance(headPos, targetCreature.transform.position);
					if (mouthDistance <= 15f || headDistance <= 13f)
					{
						KillPreyCreature(targetLive, mouthPos, lastTarget);
						return;
					}
				}
			}
		}

		if (Time.time < _nextCheckTime)
		{
			return;
		}
		_nextCheckTime = Time.time + 0.1f;

		bool lunging = false;
		if (!invisible && _creature != null && _creature.Aggression.Value >= 0.25f && Player.main != null && Time.time >= _nextAttackTime && Vector3.Distance(mouthPos, Player.main.transform.position) < 24f && Player.main.transform.position.y < 0.5f)
		{
			lunging = true;
		}
		if (!lunging && lastTarget != null && lastTarget.target != null && Time.time >= _nextFishBiteTime && Vector3.Distance(mouthPos, lastTarget.target.transform.position) < 24f)
		{
			lunging = true;
		}
		if (spineDynamics != null)
		{
			spineDynamics.SetLungingState(lunging);
		}

		if (!invisible && Time.time >= _nextAttackTime && (_creature == null || _creature.Aggression.Value >= 0.2f))
		{
			int vehicleHitCount = Physics.OverlapSphereNonAlloc(mouthPos, 13f, _vehicleHitBuffer);
			for (int i = 0; i < vehicleHitCount; i++)
			{
				Collider hit = _vehicleHitBuffer[i];
				if (hit == null || hit.transform.IsChildOf(transform))
				{
					continue;
				}

				Vehicle vehicle = hit.GetComponentInParent<Vehicle>();
				if (vehicle != null && vehicle.liveMixin != null && vehicle.liveMixin.IsAlive())
				{
					StartVehicleGrab(vehicle);
					return;
				}

				SubRoot subRoot = hit.GetComponentInParent<SubRoot>();
				if (subRoot == null || subRoot.isBase)
				{
					continue;
				}

				LiveMixin subLive = subRoot.GetComponent<LiveMixin>() ?? subRoot.GetComponentInChildren<LiveMixin>();
				if (subLive == null || !subLive.IsAlive())
				{
					continue;
				}

				float subDamage = Mathf.Max(25f, subLive.maxHealth * 0.084f);
				subLive.TakeDamage(subDamage, mouthPos, DamageType.Normal, gameObject);
				if (ModConfig.Instance == null || ModConfig.Instance.DrainVehicleEnergy)
				{
					float drainPercent = ModConfig.Instance != null ? ModConfig.Instance.EnergyDrainAmount : 20f;
					if (drainPercent > 0f && subRoot.powerRelay != null)
					{
						float maxPower = subRoot.powerRelay.GetMaxPower();
						float energy = maxPower > 0f ? maxPower * (drainPercent / 100f) : drainPercent * 2f;
						subRoot.powerRelay.ModifyPower(0f - energy, out float _);
					}
				}
				PlayBiteSound(mouthPos, false);
				if (spineDynamics != null)
				{
					spineDynamics.TriggerPlayerBiteAnim();
				}
				if (MainCameraControl.main != null && Player.main != null && Player.main.currentSub == subRoot)
				{
					MainCameraControl.main.ShakeCamera(3.5f, 1.4f, MainCameraControl.ShakeMode.Linear, 1f);
				}
				if (_creature != null)
				{
					_creature.Aggression.Value = 0f;
				}
				_nextAttackTime = Time.time + 5f;
				return;
			}

			if (Player.main != null && Player.main.CanBeAttacked() && Player.main.liveMixin != null && Player.main.liveMixin.IsAlive() && Player.main.GetVehicle() == null && Player.main.currentSub == null)
			{
				float mouthDistance = Vector3.Distance(mouthPos, Player.main.transform.position);
				float headDistance = Vector3.Distance(headPos, Player.main.transform.position);
				if (mouthDistance <= 11.5f || headDistance <= 11.5f)
				{
					BitePlayer(mouthPos);
					return;
				}
			}
		}

		if (Time.time < _nextFishBiteTime || Time.time < _feedingCooldownUntil)
		{
			return;
		}

		int preyHitCount = Physics.OverlapSphereNonAlloc(mouthPos, 14f, _preyHitBuffer, ~0, QueryTriggerInteraction.Collide);
		for (int i = 0; i < preyHitCount; i++)
		{
			Collider hit = _preyHitBuffer[i];
			if (hit == null || hit.transform.IsChildOf(transform))
			{
				continue;
			}

			Creature prey = hit.GetComponentInParent<Creature>();
			if (prey != null && prey != _creature)
			{
				LiveMixin preyLive = prey.liveMixin != null ? prey.liveMixin : prey.GetComponent<LiveMixin>();
				if (!IsLeviathanCreature(prey, preyLive) && preyLive != null && preyLive.IsAlive())
				{
					KillPreyCreature(preyLive, mouthPos, lastTarget);
					break;
				}
			}
		}
	}

	private bool IsLeviathanCreature(Creature c, LiveMixin lm)
	{
		if (c == null)
		{
			return false;
		}
		if (c.GetComponent<NeonStarworAttackBehavior>() != null)
		{
			return true;
		}
		if (lm != null && lm.maxHealth >= 900f)
		{
			return true;
		}
		if (c is ReaperLeviathan || c is GhostLeviathan || c is SeaDragon || c is SeaTreader || c is Reefback)
		{
			return true;
		}
		EcoTarget ecoTarget = c.GetComponent<EcoTarget>();
		if (ecoTarget != null && ecoTarget.GetTargetType() == EcoTargetType.Leviathan)
		{
			return true;
		}
		return false;
	}

	private void PlayBiteSound(Vector3 jawPos, bool isFishBite)
	{
		if (NeonStarworAsset.HasCustomBiteSound && CustomSoundHandler.TryPlayCustomSound("neonstarwor_bite", out Channel channel))
		{
			channel.set3DMinMaxDistance(isFishBite ? 20f : 28f, isFishBite ? 170f : 220f);
			channel.setVolume(isFishBite ? 0.58f : 1f);
			if (isFishBite && channel.getFrequency(out float frequency) == RESULT.OK)
			{
				channel.setFrequency(frequency * 1.22f);
			}
			CustomSoundHandler.AttachChannelToGameObject(channel, mouthTransform != null ? mouthTransform : transform);
		}

		Vector3 soundPos = jawPos;
		if (MainCamera.camera != null)
		{
			Vector3 cameraPos = MainCamera.camera.transform.position;
			float distance = Vector3.Distance(cameraPos, jawPos);
			if (!isFishBite)
			{
				soundPos = cameraPos;
			}
			else if (distance <= 65f)
			{
				Vector3 direction = !(distance > 0.1f) ? MainCamera.camera.transform.forward : (jawPos - cameraPos).normalized;
				soundPos = cameraPos + direction * Mathf.Min(distance, 2f);
			}
		}

		if (isFishBite)
		{
			if (_fishBiteSound != null)
			{
				Utils.PlayFMODAsset(_fishBiteSound, soundPos, 20f);
			}
			if (_fishSplatSound != null)
			{
				Utils.PlayFMODAsset(_fishSplatSound, soundPos, 20f);
			}
		}
		else
		{
			if (_playerBiteSound != null)
			{
				Utils.PlayFMODAsset(_playerBiteSound, soundPos, 20f);
			}
			if (_fishSplatSound != null)
			{
				Utils.PlayFMODAsset(_fishSplatSound, soundPos, 20f);
			}
		}
	}

	private void KillPreyCreature(LiveMixin creatureLive, Vector3 jawPos, LastTarget lt)
	{
		if (creatureLive == null)
		{
			return;
		}

		GameObject preyObject = creatureLive.gameObject;
		creatureLive.TakeDamage(10000f, jawPos, DamageType.Normal, gameObject);
		if (creatureLive.IsAlive())
		{
			creatureLive.Kill(DamageType.Normal);
		}
		PlayBiteSound(jawPos, true);
		if (spineDynamics != null)
		{
			spineDynamics.SetLungingState(false);
			spineDynamics.TriggerPlayerBiteAnim(1.2f);
		}
		gameObject.SendMessage("OnMeleeAttack", preyObject, SendMessageOptions.DontRequireReceiver);
		_feedingCooldownUntil = Time.time + 45f;
		_nextFishBiteTime = _feedingCooldownUntil;
		if (_creature != null)
		{
			_creature.Aggression.Value = 0f;
			_creature.Hunger.Value = 0f;
			_creature.Happy.Add(0.5f);
		}
		if (lt != null)
		{
			lt.SetTarget(null);
		}
		EcoTarget ecoTarget = preyObject.GetComponent<EcoTarget>();
		if ((creatureLive.maxHealth <= 120f || (ecoTarget != null && (ecoTarget.GetTargetType() == EcoTargetType.SmallFish || ecoTarget.GetTargetType() == EcoTargetType.MediumFish))) && preyObject.GetComponent<Creature>() != null)
		{
			Destroy(preyObject, 0.15f);
		}
	}

	private void PlayRoarWithJawAnim()
	{
		Vector3 mouthPos = mouthTransform != null ? mouthTransform.position : transform.position;
		float cameraDistance = MainCamera.camera != null ? Vector3.Distance(MainCamera.camera.transform.position, mouthPos) : 30f;
		if (NeonStarworAsset.HasCustomRoarSound)
		{
			if (CustomSoundHandler.TryPlayCustomSound("neonstarwor_roar", out Channel channel))
			{
				channel.set3DMinMaxDistance(25f, 250f);
				channel.setVolume(1f);
				CustomSoundHandler.AttachChannelToGameObject(channel, mouthTransform != null ? mouthTransform : transform);
			}
		}
		else
		{
			FMODAsset roar = cameraDistance > 65f ? _farRoarSound : _closeRoarSound;
			if (roar != null)
			{
				Utils.PlayFMODAsset(roar, mouthPos, 20f);
			}
		}
		if (spineDynamics != null)
		{
			spineDynamics.TriggerRoarAnim(2.1f);
		}
	}

	private void BitePlayer(Vector3 jawPos)
	{
		if (spineDynamics != null)
		{
			spineDynamics.SetLungingState(false);
			spineDynamics.TriggerPlayerBiteAnim();
		}

		LiveMixin playerLive = Player.main.liveMixin;
		float healthBefore = playerLive.health;
		float damage = 34f;
		playerLive.TakeDamage(damage, jawPos, DamageType.Normal, gameObject);
		float damageDealt = healthBefore - playerLive.health;
		if (damageDealt > 0.1f && damageDealt < damage - 0.5f && playerLive.IsAlive())
		{
			// Keep the bite at its full value even when the suit reduces part of the hit.
			float remaining = damage - damageDealt;
			playerLive.health = Mathf.Max(0f, playerLive.health - remaining);
			if (playerLive.health <= 0f)
			{
				playerLive.Kill(DamageType.Normal);
			}
		}
		PlayBiteSound(jawPos, false);
		if (MainCameraControl.main != null)
		{
			MainCameraControl.main.ShakeCamera(2.5f, 1.1f, MainCameraControl.ShakeMode.Linear, 1.2f);
		}
		if (_creature != null)
		{
			_creature.Aggression.Value = 0f;
		}
		_nextAttackTime = Time.time + 4.5f;
	}

	private void StartVehicleGrab(Vehicle vehicle)
	{
		_grabbedVehicle = vehicle;
		_grabStartTime = Time.time;
		if (spineDynamics != null)
		{
			spineDynamics.SetLungingState(false);
		}
		_grabbedVehicleColliders = vehicle.GetComponentsInChildren<Collider>(true);
		SetIgnoreVehicleCollisions(true);
		float vehicleHealth = vehicle.liveMixin != null && vehicle.liveMixin.maxHealth > 0f ? vehicle.liveMixin.maxHealth : 200f;
		_grabDamagePerTick = vehicleHealth * 0.34f / 6f;
		_nextGrabDamageTickTime = Time.time + 0.45f;
		if (ModConfig.Instance == null || ModConfig.Instance.DrainVehicleEnergy)
		{
			float amount = ModConfig.Instance != null ? ModConfig.Instance.EnergyDrainAmount : 20f;
			DrainVehiclePower(vehicle, amount);
		}
		if (_vehicleGrabEmitter != null)
		{
			_vehicleGrabEmitter.Play();
		}
		if (MainCameraControl.main != null && Player.main != null && Player.main.GetVehicle() == vehicle)
		{
			MainCameraControl.main.ShakeCamera(3.2f, 3f, MainCameraControl.ShakeMode.Linear, 1.2f);
		}
		if (spineDynamics != null)
		{
			spineDynamics.SetVehicleGrabState(true, 0f, GrabDuration);
		}
	}

	private void UpdateVehicleGrab()
	{
		if (_grabbedVehicle == null || _grabbedVehicle.liveMixin == null || !_grabbedVehicle.liveMixin.IsAlive())
		{
			ReleaseGrabbedVehicle(false);
			return;
		}

		float elapsed = Time.time - _grabStartTime;
		if (spineDynamics != null)
		{
			spineDynamics.SetVehicleGrabState(true, elapsed, GrabDuration);
		}

		Vector3 forward;
		if (mouthTransform == null || headTransform == null || !(Vector3.SqrMagnitude(mouthTransform.position - headTransform.position) > 0.01f))
		{
			forward = transform.forward;
		}
		else
		{
			forward = (mouthTransform.position - headTransform.position).normalized;
		}
		Vector3 mouthPos = mouthTransform != null ? mouthTransform.position : transform.position;
		Vector3 wobble = transform.right * (Mathf.Sin(elapsed * 14f) * 0.8f) + transform.up * (Mathf.Cos(elapsed * 11f) * 0.5f);
		Vector3 grabTarget = mouthPos + forward * 3.2f + wobble;
		if (_grabbedVehicle.useRigidbody != null && !_grabbedVehicle.useRigidbody.isKinematic)
		{
			_grabbedVehicle.useRigidbody.velocity = Vector3.zero;
			_grabbedVehicle.useRigidbody.angularVelocity = Vector3.zero;
		}
		_grabbedVehicle.transform.position = Vector3.Lerp(_grabbedVehicle.transform.position, grabTarget, Time.deltaTime * 18f);
		Vector3 lookDirection = (headTransform != null ? headTransform.position : mouthPos) - _grabbedVehicle.transform.position;
		if (lookDirection.sqrMagnitude > 0.1f)
		{
			Quaternion lookRotation = Quaternion.LookRotation(lookDirection.normalized, transform.up);
			_grabbedVehicle.transform.rotation = Quaternion.Slerp(_grabbedVehicle.transform.rotation, lookRotation, Time.deltaTime * 10f);
		}
		if (Time.time >= _nextGrabDamageTickTime)
		{
			_nextGrabDamageTickTime = Time.time + 0.48f;
			_grabbedVehicle.liveMixin.TakeDamage(_grabDamagePerTick, mouthPos, DamageType.Normal, gameObject);
			if (_grabbedVehicle == null || !_grabbedVehicle.liveMixin.IsAlive())
			{
				ReleaseGrabbedVehicle(false);
				return;
			}
		}
		if (elapsed >= GrabDuration)
		{
			ReleaseGrabbedVehicle(true);
		}
	}

	private void ReleaseGrabbedVehicle(bool flingVehicle)
	{
		if (_vehicleGrabEmitter != null)
		{
			_vehicleGrabEmitter.Stop();
		}
		if (spineDynamics != null)
		{
			spineDynamics.SetVehicleGrabState(false, 0f, GrabDuration);
		}
		if (_grabbedVehicle != null && flingVehicle && _grabbedVehicle.useRigidbody != null && !_grabbedVehicle.useRigidbody.isKinematic)
		{
			Vector3 forward;
			if (mouthTransform == null || headTransform == null || !(Vector3.SqrMagnitude(mouthTransform.position - headTransform.position) > 0.01f))
			{
				forward = transform.forward;
			}
			else
			{
				forward = (mouthTransform.position - headTransform.position).normalized;
			}
			_grabbedVehicle.useRigidbody.AddForce(forward * 16f + Vector3.up * 4f, ForceMode.VelocityChange);
		}
		if (_grabbedVehicleColliders != null)
		{
			StartCoroutine(RestoreCollisionsDelayed(_grabbedVehicleColliders, 0.8f));
		}
		if (_creature != null)
		{
			_creature.Aggression.Value = 0f;
		}
		_grabbedVehicle = null;
		_grabbedVehicleColliders = null;
		_nextAttackTime = Time.time + 5.5f;
	}

	private void SetIgnoreVehicleCollisions(bool ignore)
	{
		if (_selfColliders == null || _grabbedVehicleColliders == null)
		{
			return;
		}
		for (int i = 0; i < _selfColliders.Length; i++)
		{
			Collider self = _selfColliders[i];
			if (self == null)
			{
				continue;
			}
			for (int j = 0; j < _grabbedVehicleColliders.Length; j++)
			{
				Collider other = _grabbedVehicleColliders[j];
				if (other != null)
				{
					Physics.IgnoreCollision(self, other, ignore);
				}
			}
		}
	}

	private IEnumerator RestoreCollisionsDelayed(Collider[] vehicleCols, float delay)
	{
		yield return new WaitForSeconds(delay);
		if (_selfColliders == null || vehicleCols == null)
		{
			yield break;
		}
		for (int i = 0; i < _selfColliders.Length; i++)
		{
			Collider self = _selfColliders[i];
			if (self == null)
			{
				continue;
			}
			for (int j = 0; j < vehicleCols.Length; j++)
			{
				Collider other = vehicleCols[j];
				if (other != null)
				{
					Physics.IgnoreCollision(self, other, false);
				}
			}
		}
	}

	private void OnDisable()
	{
		if (_vehicleGrabEmitter != null)
		{
			_vehicleGrabEmitter.Stop();
		}
		if (_grabbedVehicle != null)
		{
			SetIgnoreVehicleCollisions(false);
			_grabbedVehicle = null;
			_grabbedVehicleColliders = null;
		}
	}

	private void OnDestroy()
	{
		if (_vehicleGrabEmitter != null)
		{
			_vehicleGrabEmitter.Stop();
		}
	}
}
