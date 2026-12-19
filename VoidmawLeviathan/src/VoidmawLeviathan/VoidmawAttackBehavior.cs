using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using FMOD;
using FMOD.Studio;
using Nautilus.Handlers;
using Nautilus.Utility;
using UnityEngine;

namespace VoidmawLeviathan;

public class VoidmawAttackBehavior : MonoBehaviour
{
	public Transform mouthTransform;

	public Transform headTransform;

	public VoidmawSpineDynamics spineDynamics;

	private Creature _creature;

	private Rigidbody _rb;

	private LiveMixin _selfLiveMixin;

	private Collider[] _selfColliders;

	private FMODAsset _closeRoarSound;

	private FMODAsset _playerBiteSound;

	private FMODAsset _vehicleAttackSound;

	private FMOD_CustomEmitter _vehicleGrabEmitter;

	private LastTarget _lastTarget;

	private SwimBehaviour _swimBehaviour;

	private float _nextAttackTime;

	private float _nextRoarTime;

	private float _nextHuntScanTime;

	private Vehicle _trackedVehicle;

	private SubRoot _trackedCyclops;

	private Vector3 _trackedCyclopsHitPoint;

	private const float FishFeedingCooldown = 30f;

	private float _nextFishBiteTime;

	private static readonly Dictionary<int, int> CyclopsHitCounts = new Dictionary<int, int>();

	private bool _isHoldingVehicle;

	private Vehicle _grabbedVehicle;

	private Collider[] _grabbedVehicleColliders;

	private float _grabStartTime;

	private const float GrabDuration = 3.2f;

	private float _grabDamagePerTick;

	private float _nextGrabDamageTickTime;

	private const int VehicleScanBufferSize = 256;

	private const int DockingCheckBufferSize = 64;

	private readonly Collider[] _vehicleScanBuffer = new Collider[VehicleScanBufferSize];

	private readonly Collider[] _dockingCheckBuffer = new Collider[DockingCheckBufferSize];

	private static readonly FieldInfo DockingBayInterpolatingField = typeof(VehicleDockingBay).GetField("interpolatingVehicle", BindingFlags.Instance | BindingFlags.NonPublic);

	private void Start()
	{
		_creature = GetComponent<Creature>();
		_rb = GetComponent<Rigidbody>();
		_selfLiveMixin = GetComponent<LiveMixin>();
		_selfColliders = GetComponentsInChildren<Collider>(true);
		_lastTarget = GetComponent<LastTarget>();
		_swimBehaviour = GetComponent<SwimBehaviour>();
		if (_rb != null)
		{
			_rb.centerOfMass = Vector3.zero;
			if (!_rb.isKinematic)
			{
				_rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
			}
		}
		if (mouthTransform == null)
		{
			mouthTransform = VoidmawAsset.FindDeepChild(transform, "Snout") ?? transform;
		}
		if (headTransform == null)
		{
			headTransform = VoidmawAsset.FindDeepChild(transform, "Head") ?? mouthTransform;
		}
		if (spineDynamics == null)
		{
			spineDynamics = GetComponent<VoidmawSpineDynamics>();
		}
		_closeRoarSound = AudioUtils.GetFmodAsset("event:/creature/reaper/idle", null);
		_playerBiteSound = AudioUtils.GetFmodAsset("event:/creature/reaper/attack_player_bite", null);
		_vehicleAttackSound = AudioUtils.GetFmodAsset("event:/creature/reaper/attack_seamoth", null);
		Transform emitterTransform = mouthTransform != null ? mouthTransform : transform;
		_vehicleGrabEmitter = emitterTransform.gameObject.AddComponent<FMOD_CustomEmitter>();
		_vehicleGrabEmitter.SetAsset(_vehicleAttackSound);
		_vehicleGrabEmitter.followParent = true;
		_vehicleGrabEmitter.restartOnPlay = true;
		_vehicleGrabEmitter.stopImmediatelyOnDisable = true;
		_nextRoarTime = Time.time + UnityEngine.Random.Range(3f, 8f);
		SetupBodyColliders();
	}

	private void SetupBodyColliders()
	{
		Transform spine1 = VoidmawAsset.FindDeepChild(transform, "Spine1");
		if (spine1 == null)
		{
			return;
		}
		Collider[] colliders = spine1.GetComponentsInChildren<Collider>(true);
		foreach (Collider collider in colliders)
		{
			if (collider != null && !collider.isTrigger)
			{
				VoidmawIgnoreStaticCollision ignore = collider.gameObject.AddComponent<VoidmawIgnoreStaticCollision>();
				ignore.targetCollider = collider;
			}
		}
	}

	private void FixedUpdate()
	{
		if (_rb == null)
		{
			return;
		}
		if (_rb.velocity.sqrMagnitude > 484f)
		{
			_rb.velocity = Vector3.ClampMagnitude(_rb.velocity, 22f);
		}
		if (transform.position.y > -4f && _rb.velocity.y > 0f)
		{
			Vector3 velocity = _rb.velocity;
			velocity.y = 0f;
			_rb.velocity = velocity;
		}
		if (transform.position.y > -0.5f)
		{
			Vector3 position = transform.position;
			position.y = -0.5f;
			transform.position = position;
		}
		if (_rb.angularVelocity.sqrMagnitude > 6.25f)
		{
			_rb.angularVelocity = Vector3.ClampMagnitude(_rb.angularVelocity, 2.5f);
		}
	}

	private void StopVehicleGrabSound()
	{
		if (_vehicleGrabEmitter == null)
		{
			return;
		}
		try
		{
			_vehicleGrabEmitter.Stop(STOP_MODE.IMMEDIATE);
			EventInstance eventInstance = _vehicleGrabEmitter.GetEventInstance();
			if (eventInstance.hasHandle())
			{
				eventInstance.stop(STOP_MODE.IMMEDIATE);
			}
		}
		catch
		{
		}
	}

	private void Update()
	{
		float time = Time.time;
		if (_selfLiveMixin != null && !_selfLiveMixin.IsAlive())
		{
			if (_isHoldingVehicle || _grabbedVehicle != null)
			{
				EndVehicleGrab();
			}
			StopVehicleGrabSound();
			return;
		}
		if (_isHoldingVehicle || _grabbedVehicle != null)
		{
			if (_grabbedVehicle != null && !GameModeUtils.IsInvisible() && IsVehicleAttackable(_grabbedVehicle))
			{
				UpdateVehicleGrab(time);
				return;
			}
			EndVehicleGrab();
		}
		else if (_vehicleGrabEmitter != null && _vehicleGrabEmitter.playing)
		{
			StopVehicleGrabSound();
		}
		if (_trackedVehicle != null && !IsVehicleAttackable(_trackedVehicle))
		{
			_trackedVehicle = null;
			if (_creature != null)
			{
				_creature.Aggression.Value = 0f;
			}
			if (_lastTarget != null)
			{
				_lastTarget.SetTarget(null);
			}
		}
		if (_trackedCyclops != null && !IsCyclopsAttackable(_trackedCyclops))
		{
			_trackedCyclops = null;
			if (_creature != null)
			{
				_creature.Aggression.Value = 0f;
			}
			if (_lastTarget != null)
			{
				_lastTarget.SetTarget(null);
			}
		}
		if (_lastTarget != null && _lastTarget.target != null)
		{
			Vehicle targetVehicle = _lastTarget.target.GetComponent<Vehicle>() ?? _lastTarget.target.GetComponentInParent<Vehicle>();
			if (targetVehicle != null && !IsVehicleAttackable(targetVehicle))
			{
				_lastTarget.SetTarget(null);
				if (_creature != null)
				{
					_creature.Aggression.Value = 0f;
				}
			}
			else
			{
				SubRoot targetSub = _lastTarget.target.GetComponent<SubRoot>() ?? _lastTarget.target.GetComponentInParent<SubRoot>();
				if (targetSub != null && targetSub.isCyclops && !IsCyclopsAttackable(targetSub))
				{
					_lastTarget.SetTarget(null);
					if (_creature != null)
					{
						_creature.Aggression.Value = 0f;
					}
				}
			}
		}
		if (time >= _nextRoarTime)
		{
			Roar(time);
		}
		bool lunging = false;
		Vector3 mouthPosition = mouthTransform != null ? mouthTransform.position : transform.position;
		Vector3 forwardProbe = mouthPosition + transform.forward * 2.5f;
		if (time >= _nextAttackTime && !GameModeUtils.IsInvisible())
		{
			if (time >= _nextHuntScanTime)
			{
				_nextHuntScanTime = time + 0.65f;
				_trackedVehicle = null;
				_trackedCyclops = null;
				if (Player.main != null && Player.main.GetVehicle() != null)
				{
					Vehicle playerVehicle = Player.main.GetVehicle();
					if (IsVehicleAttackable(playerVehicle) && Vector3.Distance(mouthPosition, playerVehicle.transform.position) <= 75f)
					{
						_trackedVehicle = playerVehicle;
					}
				}
				int hitCount = Physics.OverlapSphereNonAlloc(mouthPosition, 85f, _vehicleScanBuffer, -1, QueryTriggerInteraction.Collide);
				if (hitCount >= _vehicleScanBuffer.Length)
				{
					Collider[] all = Physics.OverlapSphere(mouthPosition, 85f, -1, QueryTriggerInteraction.Collide);
					ScanTargets(all, all.Length, mouthPosition);
				}
				else
				{
					ScanTargets(_vehicleScanBuffer, hitCount, mouthPosition);
				}
				if (_trackedVehicle != null && Vector3.Distance(mouthPosition, _trackedVehicle.transform.position) <= 55f)
				{
					if (_creature != null)
					{
						_creature.Aggression.Value = Mathf.Max(_creature.Aggression.Value, 0.75f);
					}
					if (_lastTarget != null)
					{
						_lastTarget.SetTarget(_trackedVehicle.gameObject);
					}
					if (_swimBehaviour != null)
					{
						_swimBehaviour.SwimTo(_trackedVehicle.transform.position, 17.5f);
					}
				}
				else if (_trackedCyclops != null && Vector3.Distance(mouthPosition, _trackedCyclopsHitPoint) <= 80f)
				{
					if (_creature != null)
					{
						_creature.Aggression.Value = Mathf.Max(_creature.Aggression.Value, 0.9f);
					}
					if (_lastTarget != null)
					{
						_lastTarget.SetTarget(_trackedCyclops.gameObject);
					}
					if (_swimBehaviour != null)
					{
						_swimBehaviour.SwimTo(_trackedCyclopsHitPoint, 18.5f);
					}
				}
			}
			if (IsVehicleAttackable(_trackedVehicle))
			{
				float dist = Vector3.Distance(mouthPosition, _trackedVehicle.transform.position);
				float forwardDist = Vector3.Distance(forwardProbe, _trackedVehicle.transform.position);
				if (dist <= 15f || forwardDist <= 13.5f)
				{
					lunging = true;
				}
				if (dist <= 12.5f || forwardDist <= 10.5f)
				{
					StartVehicleGrab(_trackedVehicle);
					return;
				}
			}
			else if (IsCyclopsAttackable(_trackedCyclops))
			{
				if (_swimBehaviour != null)
				{
					_swimBehaviour.SwimTo(_trackedCyclopsHitPoint, 18.5f);
				}
				float dist2 = Vector3.Distance(mouthPosition, _trackedCyclopsHitPoint);
				float forwardDist2 = Vector3.Distance(forwardProbe, _trackedCyclopsHitPoint);
				if (dist2 <= 18f || forwardDist2 <= 16.5f)
				{
					lunging = true;
				}
				if (dist2 <= 14.5f || forwardDist2 <= 13f)
				{
					AttackCyclops(_trackedCyclops);
					return;
				}
			}
			if (Player.main != null && Player.main.CanBeAttacked() && Player.main.GetVehicle() == null && _creature != null && _creature.Aggression.Value >= 0.35f && Vector3.Distance(mouthPosition, Player.main.transform.position) <= 12f)
			{
				lunging = true;
			}
		}
		if (_lastTarget != null && _lastTarget.target != null)
		{
			Creature targetCreature = _lastTarget.target.GetComponent<Creature>() ?? _lastTarget.target.GetComponentInParent<Creature>();
			if (targetCreature != null)
			{
				LiveMixin targetLive = targetCreature.liveMixin ?? targetCreature.GetComponent<LiveMixin>();
				if (!IsLeviathanCreature(targetCreature, targetLive))
				{
					if (time < _nextFishBiteTime)
					{
						_lastTarget.SetTarget(null);
						if (_creature != null)
						{
							_creature.Aggression.Value = 0f;
						}
					}
					else if (targetLive != null && targetLive.IsAlive())
					{
						if (Vector3.Distance(mouthPosition, targetCreature.transform.position) <= 16f)
						{
							KillPreyCreature(targetLive, mouthPosition, _lastTarget);
						}
					}
					else
					{
						_lastTarget.SetTarget(null);
					}
				}
			}
		}
		if (spineDynamics != null)
		{
			spineDynamics.SetLungingState(lunging);
		}
	}

	private void ScanTargets(Collider[] colliders, int count, Vector3 mouthPosition)
	{
		float nearestVehicle = 999f;
		float nearestCyclops = 999f;
		for (int i = 0; i < count; i++)
		{
			Collider collider = colliders[i];
			if (collider == null || collider.transform.IsChildOf(transform))
			{
				continue;
			}
			if (_trackedVehicle == null)
			{
				Vehicle vehicle = collider.GetComponentInParent<Vehicle>();
				if (IsVehicleAttackable(vehicle))
				{
					float distance = Vector3.Distance(mouthPosition, vehicle.transform.position);
					if (distance <= 60f && distance < nearestVehicle)
					{
						nearestVehicle = distance;
						_trackedVehicle = vehicle;
					}
				}
			}
			SubRoot cyclops = collider.GetComponentInParent<SubRoot>();
			if (IsCyclopsAttackable(cyclops))
			{
				Vector3 closest = collider.bounds.ClosestPoint(mouthPosition);
				float distance2 = Vector3.Distance(mouthPosition, closest);
				if (distance2 < nearestCyclops)
				{
					nearestCyclops = distance2;
					_trackedCyclops = cyclops;
					_trackedCyclopsHitPoint = closest;
				}
			}
		}
	}

	private void Roar(float time)
	{
		_nextRoarTime = time + UnityEngine.Random.Range(10f, 22f);
		if (spineDynamics != null)
		{
			spineDynamics.TriggerRoarAnim(3.1f);
		}
		PlayRoarAudio();
	}

	private void PlayRoarAudio()
	{
		if (VoidmawAsset.HasCustomRoarSound)
		{
			if (CustomSoundHandler.TryPlayCustomSound("voidmaw_roar", out Channel channel))
			{
				channel.set3DMinMaxDistance(30f, 260f);
				channel.setVolume(1f);
				CustomSoundHandler.AttachChannelToGameObject(channel, mouthTransform != null ? mouthTransform : transform);
			}
		}
		else if (_closeRoarSound != null)
		{
			Vector3 position = mouthTransform != null ? mouthTransform.position : transform.position;
			Utils.PlayFMODAsset(_closeRoarSound, position, 25f);
		}
	}

	private bool IsCyclopsAttackable(SubRoot sub)
	{
		if (sub == null || !sub.gameObject.activeInHierarchy)
		{
			return false;
		}
		if (!sub.isCyclops || sub.isBase || sub.subDestroyed)
		{
			return false;
		}
		LiveMixin live = sub.GetComponent<LiveMixin>();
		if (live == null || !live.IsAlive())
		{
			return false;
		}
		if (ModConfig.Instance == null || ModConfig.Instance.IgnoreCyclopsWhenEngineOff)
		{
			if (sub.powerRelay != null && !sub.powerRelay.IsPowered())
			{
				return false;
			}
			CyclopsMotorMode motorMode = sub.GetComponent<CyclopsMotorMode>() ?? sub.GetComponentInChildren<CyclopsMotorMode>();
			if (motorMode != null && !motorMode.engineOn)
			{
				return false;
			}
		}
		return true;
	}

	private bool IsVehicleAttackable(Vehicle v)
	{
		if (v == null || !v.gameObject.activeInHierarchy)
		{
			return false;
		}
		LiveMixin live = v.liveMixin != null ? v.liveMixin : v.GetComponent<LiveMixin>();
		if (live == null || !live.IsAlive())
		{
			return false;
		}
		if (v.docked || v.GetRecentlyUndocked() || v.precursorOutOfWater)
		{
			return false;
		}
		if (v.GetComponentInParent<SubRoot>() != null || v.GetComponentInParent<VehicleDockingBay>() != null)
		{
			return false;
		}
		if (Player.main != null && Player.main.GetVehicle() == v && (Player.main.cinematicModeActive || Player.main.IsInsideWalkable() || Player.main.GetCurrentSub() != null))
		{
			return false;
		}
		Vector3 position = v.transform.position;
		int count = Physics.OverlapSphereNonAlloc(position, 14f, _dockingCheckBuffer, -1, QueryTriggerInteraction.Collide);
		if (count >= _dockingCheckBuffer.Length)
		{
			Collider[] all = Physics.OverlapSphere(position, 14f, -1, QueryTriggerInteraction.Collide);
			return CheckDockingBays(all, all.Length, v);
		}
		return CheckDockingBays(_dockingCheckBuffer, count, v);
	}

	private static bool CheckDockingBays(Collider[] colliders, int count, Vehicle vehicle)
	{
		for (int i = 0; i < count; i++)
		{
			Collider collider = colliders[i];
			if (collider == null)
			{
				continue;
			}
			VehicleDockingBay dockingBay = collider.GetComponentInParent<VehicleDockingBay>();
			if (dockingBay != null)
			{
				if (dockingBay.GetDockedVehicle() == vehicle)
				{
					return false;
				}
				if (DockingBayInterpolatingField != null && ReferenceEquals(DockingBayInterpolatingField.GetValue(dockingBay), vehicle))
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool IsLeviathanCreature(Creature c, LiveMixin liveMixin)
	{
		if (c == null)
		{
			return false;
		}
		if (c.GetComponent<VoidmawAttackBehavior>() != null)
		{
			return true;
		}
		if (liveMixin != null && liveMixin.maxHealth >= 900f)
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

	private void KillPreyCreature(LiveMixin creatureLive, Vector3 jawPosition, LastTarget lastTarget)
	{
		if (creatureLive == null)
		{
			return;
		}
		GameObject targetObject = creatureLive.gameObject;
		creatureLive.TakeDamage(10000f, jawPosition, DamageType.Normal, gameObject);
		if (creatureLive.IsAlive())
		{
			creatureLive.Kill(DamageType.Normal);
		}
		if (_playerBiteSound != null)
		{
			Utils.PlayFMODAsset(_playerBiteSound, jawPosition, 20f);
		}
		if (spineDynamics != null)
		{
			spineDynamics.TriggerPlayerBiteAnim(1.2f);
		}
		gameObject.SendMessage("OnMeleeAttack", targetObject, SendMessageOptions.DontRequireReceiver);
		if (_creature != null)
		{
			_creature.Aggression.Value = 0f;
			_creature.Hunger.Value = 0f;
			_creature.Happy.Add(0.5f);
		}
		if (lastTarget != null)
		{
			lastTarget.SetTarget(null);
		}
		EcoTarget ecoTarget = targetObject.GetComponent<EcoTarget>();
		bool smallTarget = creatureLive.maxHealth <= 120f || (ecoTarget != null && (ecoTarget.GetTargetType() == EcoTargetType.SmallFish || ecoTarget.GetTargetType() == EcoTargetType.MediumFish));
		if (smallTarget && targetObject.GetComponent<Creature>() != null)
		{
			UnityEngine.Object.Destroy(targetObject, 0.15f);
		}
		_nextFishBiteTime = Time.time + FishFeedingCooldown;
	}

	public void OnTouchTarget(GameObject target)
	{
		if (target == null || _isHoldingVehicle || _grabbedVehicle != null || GameModeUtils.IsInvisible())
		{
			return;
		}
		Vector3 mouthPosition = mouthTransform != null ? mouthTransform.position : transform.position;
		if (Time.time >= _nextAttackTime)
		{
			Vehicle vehicle = target.GetComponent<Vehicle>() ?? target.GetComponentInParent<Vehicle>();
			if (vehicle != null)
			{
				if (IsVehicleAttackable(vehicle) && Vector3.Distance(mouthPosition, vehicle.transform.position) <= 13.5f)
				{
					StartVehicleGrab(vehicle);
				}
				return;
			}
			Player player = target.GetComponent<Player>() ?? target.GetComponentInParent<Player>();
			if (player != null && player.CanBeAttacked() && player.GetVehicle() == null)
			{
				if (Vector3.Distance(mouthPosition, player.transform.position) <= 8.5f)
				{
					AttackPlayer(player);
				}
				return;
			}
			SubRoot sub = target.GetComponent<SubRoot>() ?? target.GetComponentInParent<SubRoot>();
			if (sub == null)
			{
				SubControl subControl = target.GetComponent<SubControl>() ?? target.GetComponentInParent<SubControl>();
				if (subControl != null)
				{
					sub = subControl.GetComponent<SubRoot>() ?? subControl.GetComponentInParent<SubRoot>();
				}
			}
			if (IsCyclopsAttackable(sub))
			{
				AttackCyclops(sub);
				return;
			}
		}
		if (!(Time.time >= _nextFishBiteTime))
		{
			return;
		}
		Creature targetCreature = target.GetComponent<Creature>() ?? target.GetComponentInParent<Creature>();
		if (targetCreature != null && targetCreature != _creature)
		{
			LiveMixin live = targetCreature.liveMixin ?? targetCreature.GetComponent<LiveMixin>();
			if (live != null && live.IsAlive() && !IsLeviathanCreature(targetCreature, live))
			{
				KillPreyCreature(live, mouthPosition, _lastTarget);
			}
		}
	}

	private void AttackPlayer(Player player)
	{
		LiveMixin liveMixin = player.liveMixin;
		if (liveMixin == null || !liveMixin.IsAlive())
		{
			return;
		}
		Vector3 mouthPosition = mouthTransform != null ? mouthTransform.position : transform.position;
		_nextAttackTime = Time.time + 8.5f;
		liveMixin.TakeDamage(33f, mouthPosition, DamageType.Normal, gameObject);
		if (spineDynamics != null)
		{
			spineDynamics.SetLungingState(false);
			spineDynamics.TriggerPlayerBiteAnim(1.5f);
		}
		if (_playerBiteSound != null)
		{
			Utils.PlayFMODAsset(_playerBiteSound, mouthPosition, 20f);
		}
		if (MainCameraControl.main != null)
		{
			MainCameraControl.main.ShakeCamera(3.5f, 1.2f, MainCameraControl.ShakeMode.Cos, 1f);
		}
		if (_creature != null)
		{
			_creature.Aggression.Value = 0f;
		}
		if (_lastTarget != null)
		{
			_lastTarget.SetTarget(null);
		}
		if (_swimBehaviour != null)
		{
			Vector3 retreat = transform.position - transform.forward * 45f + Vector3.up * 10f;
			_swimBehaviour.SwimTo(retreat, 16f);
		}
	}

	private void StartVehicleGrab(Vehicle vehicle)
	{
		if (!IsVehicleAttackable(vehicle))
		{
			return;
		}
		LiveMixin vehicleLive = vehicle.liveMixin != null ? vehicle.liveMixin : vehicle.GetComponent<LiveMixin>();
		if (vehicleLive == null || !vehicleLive.IsAlive())
		{
			return;
		}
		_isHoldingVehicle = true;
		_grabbedVehicle = vehicle;
		_grabStartTime = Time.time;
		_nextAttackTime = Time.time + GrabDuration + 11f;
		_grabDamagePerTick = vehicleLive.maxHealth * 0.35f / 6.4f;
		_nextGrabDamageTickTime = Time.time + 0.5f;
		if (_creature != null)
		{
			_creature.Aggression.Value = 0f;
		}
		if (_lastTarget != null)
		{
			_lastTarget.SetTarget(null);
		}
		if (_selfColliders == null || _selfColliders.Length == 0)
		{
			_selfColliders = GetComponentsInChildren<Collider>(true);
		}
		_grabbedVehicleColliders = vehicle.GetComponentsInChildren<Collider>(true);
		SetIgnoreVehicleCollisions(_grabbedVehicleColliders, true);
		if (spineDynamics != null)
		{
			spineDynamics.SetLungingState(false);
			spineDynamics.SetVehicleGrabState(true, 0f, GrabDuration);
		}
		if (_vehicleGrabEmitter != null)
		{
			_vehicleGrabEmitter.Play();
		}
		PlayRoarAudio();
	}

	private void UpdateVehicleGrab(float time)
	{
		float elapsed = time - _grabStartTime;
		LiveMixin vehicleLive = _grabbedVehicle != null ? (_grabbedVehicle.liveMixin ?? _grabbedVehicle.GetComponent<LiveMixin>()) : null;
		if (elapsed >= GrabDuration || _grabbedVehicle == null || vehicleLive == null || !vehicleLive.IsAlive() || !IsVehicleAttackable(_grabbedVehicle))
		{
			EndVehicleGrab();
			return;
		}
		if (spineDynamics != null)
		{
			spineDynamics.SetVehicleGrabState(true, elapsed, GrabDuration);
		}
		if (_rb != null && !_rb.isKinematic)
		{
			_rb.velocity = Vector3.Lerp(_rb.velocity, Vector3.zero, Time.deltaTime * 4f);
		}
		Transform mouth = mouthTransform != null ? mouthTransform : (headTransform != null ? headTransform : transform);
		Transform head = headTransform != null ? headTransform : mouth;
		float sideSway = Mathf.Sin(elapsed * 9.5f) * 0.9f;
		float verticalSway = Mathf.Cos(elapsed * 13f) * 0.45f;
		Vector3 holdPoint = mouth.position + transform.forward * 3.8f - transform.up * (3.6f + verticalSway) + transform.right * sideSway;
		Rigidbody vehicleRigidbody = _grabbedVehicle.useRigidbody != null ? _grabbedVehicle.useRigidbody : _grabbedVehicle.GetComponent<Rigidbody>();
		if (vehicleRigidbody != null && !vehicleRigidbody.isKinematic)
		{
			vehicleRigidbody.velocity = Vector3.zero;
			vehicleRigidbody.angularVelocity = Vector3.zero;
		}
		_grabbedVehicle.transform.position = Vector3.Lerp(_grabbedVehicle.transform.position, holdPoint, Time.deltaTime * 15f);
		Vector3 toVehicle = head.position - transform.up * 2.2f - _grabbedVehicle.transform.position;
		Vector3 direction = toVehicle.normalized;
		if (_grabbedVehicle is Exosuit)
		{
			Vector3 flatDirection = new Vector3(direction.x, 0f, direction.z);
			if (flatDirection.sqrMagnitude > 0.001f)
			{
				Quaternion look = Quaternion.LookRotation(flatDirection.normalized, Vector3.up);
				_grabbedVehicle.transform.rotation = Quaternion.Slerp(_grabbedVehicle.transform.rotation, look, Time.deltaTime * 8f);
			}
		}
		else if (direction.sqrMagnitude > 0.01f)
		{
			float roll = Mathf.Sin(elapsed * 11f) * 14f;
			Quaternion look2 = Quaternion.LookRotation(direction, transform.up) * Quaternion.Euler(0f, 0f, roll);
			_grabbedVehicle.transform.rotation = Quaternion.Slerp(_grabbedVehicle.transform.rotation, look2, Time.deltaTime * 8f);
		}
		if (time >= _nextGrabDamageTickTime)
		{
			_nextGrabDamageTickTime = time + 0.5f;
			vehicleLive.TakeDamage(_grabDamagePerTick, holdPoint, DamageType.Normal, gameObject);
			if (MainCameraControl.main != null)
			{
				MainCameraControl.main.ShakeCamera(4f, 0.4f, MainCameraControl.ShakeMode.Cos, 1f);
			}
			if (_grabbedVehicle == null || !vehicleLive.IsAlive())
			{
				EndVehicleGrab();
			}
		}
	}

	private void EndVehicleGrab()
	{
		_isHoldingVehicle = false;
		Vehicle releasedVehicle = _grabbedVehicle;
		Collider[] releasedColliders = _grabbedVehicleColliders;
		_grabbedVehicle = null;
		_grabbedVehicleColliders = null;
		_nextAttackTime = Time.time + 11f;
		StopVehicleGrabSound();
		if (spineDynamics != null)
		{
			spineDynamics.SetVehicleGrabState(false, 0f, 0f);
			spineDynamics.SetLungingState(false);
		}
		if (releasedVehicle != null && !releasedVehicle.docked && releasedVehicle.GetComponentInParent<SubRoot>() == null)
		{
			Quaternion upright = Quaternion.Euler(0f, releasedVehicle.transform.eulerAngles.y, 0f);
			releasedVehicle.transform.rotation = upright;
			Rigidbody rigidbody = releasedVehicle.useRigidbody != null ? releasedVehicle.useRigidbody : releasedVehicle.GetComponent<Rigidbody>();
			if (rigidbody != null && !rigidbody.isKinematic)
			{
				rigidbody.rotation = upright;
				rigidbody.velocity = Vector3.zero;
				rigidbody.angularVelocity = Vector3.zero;
				Vector3 launch = (transform.forward - transform.up * 0.15f).normalized * 18f;
				rigidbody.AddForce(launch, (ForceMode)2);
			}
		}
		if (releasedColliders != null && gameObject.activeInHierarchy)
		{
			StartCoroutine(RestoreCollisionsDelayed(releasedColliders, releasedVehicle, 1.8f));
		}
		else if (releasedColliders != null)
		{
			SetIgnoreVehicleCollisions(releasedColliders, false);
		}
		if (_creature != null)
		{
			_creature.Aggression.Value = 0f;
		}
		if (_lastTarget != null)
		{
			_lastTarget.SetTarget(null);
		}
		if (_rb != null && !_rb.isKinematic)
		{
			_rb.velocity = (-transform.forward + Vector3.up * 0.25f).normalized * 10f;
		}
		if (_swimBehaviour != null)
		{
			Vector3 retreat = transform.position - transform.forward * 45f + Vector3.up * 10f;
			_swimBehaviour.SwimTo(retreat, 16f);
		}
	}

	private void SetIgnoreVehicleCollisions(Collider[] vehicleColliders, bool ignore)
	{
		if (_selfColliders == null || vehicleColliders == null)
		{
			return;
		}
		for (int i = 0; i < _selfColliders.Length; i++)
		{
			Collider selfCollider = _selfColliders[i];
			if (selfCollider == null)
			{
				continue;
			}
			for (int j = 0; j < vehicleColliders.Length; j++)
			{
				Collider vehicleCollider = vehicleColliders[j];
				if (vehicleCollider != null)
				{
					Physics.IgnoreCollision(selfCollider, vehicleCollider, ignore);
				}
			}
		}
	}

	private IEnumerator RestoreCollisionsDelayed(Collider[] vehicleCols, Vehicle releasedVehicle, float delay)
	{
		float elapsed = 0f;
		while (elapsed < delay)
		{
			if (elapsed < 0.5f && releasedVehicle is Exosuit && releasedVehicle != null && !releasedVehicle.docked)
			{
				Quaternion upright = Quaternion.Euler(0f, releasedVehicle.transform.eulerAngles.y, 0f);
				releasedVehicle.transform.rotation = upright;
				Rigidbody rigidbody = releasedVehicle.useRigidbody != null ? releasedVehicle.useRigidbody : releasedVehicle.GetComponent<Rigidbody>();
				if (rigidbody != null && !rigidbody.isKinematic)
				{
					rigidbody.rotation = upright;
				}
			}
			elapsed += Time.deltaTime;
			yield return null;
		}
		SetIgnoreVehicleCollisions(vehicleCols, false);
	}

	private void OnDisable()
	{
		StopVehicleGrabSound();
		if (_isHoldingVehicle || _grabbedVehicle != null)
		{
			if (_grabbedVehicle != null && !_grabbedVehicle.docked)
			{
				_grabbedVehicle.transform.rotation = Quaternion.Euler(0f, _grabbedVehicle.transform.eulerAngles.y, 0f);
			}
			if (_grabbedVehicleColliders != null)
			{
				SetIgnoreVehicleCollisions(_grabbedVehicleColliders, false);
			}
			_isHoldingVehicle = false;
			_grabbedVehicle = null;
			_grabbedVehicleColliders = null;
		}
		if (spineDynamics != null)
		{
			spineDynamics.SetVehicleGrabState(false, 0f, 0f);
		}
	}

	private void OnDestroy()
	{
		StopVehicleGrabSound();
	}

	private void AttackCyclops(SubRoot subRoot)
	{
		if (!IsCyclopsAttackable(subRoot))
		{
			return;
		}
		LiveMixin liveMixin = subRoot.GetComponent<LiveMixin>();
		if (liveMixin == null || !liveMixin.IsAlive())
		{
			return;
		}
		_nextAttackTime = Time.time + 5f;
		Vector3 mouthPosition = mouthTransform != null ? mouthTransform.position : transform.position;
		int instanceId = subRoot.GetInstanceID();
		if (!CyclopsHitCounts.TryGetValue(instanceId, out int hitCount) || liveMixin.health >= liveMixin.maxHealth - 5f)
		{
			hitCount = 0;
		}
		hitCount++;
		CyclopsHitCounts[instanceId] = hitCount;
		if (hitCount >= 13)
		{
			CyclopsHitCounts.Remove(instanceId);
			liveMixin.health = 1f;
			liveMixin.TakeDamage(50000f, mouthPosition, DamageType.Normal, gameObject);
		}
		else
		{
			float floor = liveMixin.maxHealth * (1f - (float)hitCount / 13f);
			float damage = Mathf.Max(liveMixin.maxHealth / 13f, liveMixin.health - floor);
			liveMixin.TakeDamage(damage, mouthPosition, DamageType.Normal, gameObject);
			if (liveMixin.IsAlive() && liveMixin.health > floor)
			{
				liveMixin.health = floor;
			}
		}
		if (spineDynamics != null)
		{
			spineDynamics.SetLungingState(false);
			spineDynamics.TriggerPlayerBiteAnim(1.6f);
		}
		if (_playerBiteSound != null)
		{
			Utils.PlayFMODAsset(_playerBiteSound, mouthPosition, 25f);
		}
		PlayRoarAudio();
		if (MainCameraControl.main != null)
		{
			MainCameraControl.main.ShakeCamera(5f, 1.5f, MainCameraControl.ShakeMode.Cos, 1f);
		}
		gameObject.SendMessage("OnMeleeAttack", subRoot.gameObject, SendMessageOptions.DontRequireReceiver);
		if (_creature != null)
		{
			_creature.Aggression.Value = 0f;
		}
		if (_lastTarget != null)
		{
			_lastTarget.SetTarget(null);
		}
		if (_swimBehaviour != null)
		{
			Vector3 retreat = transform.position - transform.forward * 35f + Vector3.up * 8f;
			_swimBehaviour.SwimTo(retreat, 16f);
		}
	}
}
