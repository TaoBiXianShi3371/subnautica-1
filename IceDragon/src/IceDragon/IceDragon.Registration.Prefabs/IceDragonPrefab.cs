using System;
using System.Collections;
using System.Collections.Generic;
using ECCLibrary;
using ECCLibrary.Data;
using ECCLibrary.Mono;
using IceDragon.MaterialModifiers;
using IceDragon.MonoBehaviours;
using Nautilus.Assets;
using Nautilus.Extensions;
using Nautilus.Handlers;
using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using UWE;
using UnityEngine;

namespace IceDragon.Registration.Prefabs;

public class IceDragonPrefab : CreatureAsset
{
	private const float SwimPriority = 0.3f;
	private const float AvoidTerrainPriority = 0.7f;
	private const float AvoidObstaclesPriority = 0.69f;
	private const float StayAtLeashPriority = 0.74f;
	private const float FleePriority = 0.35f;
	private const float AttackLastTargetPriority = 0.75f;
	private const float AttackCyclopsPriority = 0.83f;
	private const float RangedAttackPriority = 0.9f;

	private static readonly AnimationCurve MaxRangeMultiplierCurve = new AnimationCurve(new Keyframe[3]
	{
		new Keyframe(0f, 1f, 0f, 0f, 0.333f, 0.333f),
		new Keyframe(0.5f, 0.5f, 0f, 0f, 0.333f, 0.333f),
		new Keyframe(1f, 1f, 0f, 0f, 0.333f, 0.333f)
	});

	private static readonly AnimationCurve DistanceAggressionMultiplierCurve = new AnimationCurve(new Keyframe[2]
	{
		new Keyframe(0f, 1f, 0f, 0f, 0.333f, 0.333f),
		new Keyframe(1f, 0f, -3f, -3f, 0.333f, 0.333f)
	});

	private readonly bool _baby;

	private float SwimVelocity => _baby ? 4f : 16f;

	private float ChaseVelocity => _baby ? 6f : 22f;

	private float MaxVelocity => _baby ? 1.4f : 18f;

	public IceDragonPrefab(PrefabInfo info, bool baby)
		: base(info)
	{
		_baby = baby;
	}

	protected override CreatureTemplate CreateTemplate()
	{
		CreatureTemplate template = new CreatureTemplate(() => ModRegistration.Assets.LoadAsset<GameObject>(_baby ? "IceDragonBaby" : "IceDragonPrefab"), BehaviourType.Leviathan, EcoTargetType.Leviathan, 8000f)
		{
			SwimRandomData = new SwimRandomData(0.3f, SwimVelocity, new Vector3(33f, 2f, 33f), 3.5f, 1f, true),
			SwimBehaviourData = new SwimBehaviourData(0.3f),
			LocomotionData = new LocomotionData(12f, 0.15f, 1f, 0f, true, false, false),
			Mass = (_baby ? 550 : 1500),
			AvoidTerrainData = (_baby ? null : new AvoidTerrainData(0.7f, SwimVelocity, 30f, 30f, 0.5f, 10f)),
			AvoidObstaclesData = new AvoidObstaclesData(0.69f, SwimVelocity, !_baby, (_baby ? 3f : 10f), (_baby ? 3f : 10f), 2f, 1f, 0f, 10),
			AnimateByVelocityData = new AnimateByVelocityData(MaxVelocity, 30f, 3f, false, 3f),
			StayAtLeashData = new StayAtLeashData(0.74f, SwimVelocity, (_baby ? 25f : 90f), 1f, 3f),
			FleeOnDamageData = new FleeOnDamageData(0.35f, SwimVelocity, 400f, 2f, 5f, 1f),
			EyeFOV = -0.9f,
			BioReactorCharge = 1000f,
			CellLevel = (_baby ? LargeWorldEntity.CellLevel.Medium : LargeWorldEntity.CellLevel.Far),
			RespawnData = new RespawnData(false, false, 300f),
			CanBeInfected = false,
			BehaviourLODData = new BehaviourLODData(1000f, 2000f, 5000f),
			AggressiveToPilotingVehicleData = (_baby ? null : new AggressiveToPilotingVehicleData(40f, 0.3f, 1f)),
			AttackCyclopsData = (_baby ? null : new AttackCyclopsData(0.83f, ChaseVelocity, 140f, 0.4f, 4f, 0.01f, 0.6f)),
			AggressiveWhenSeeTargetList = new List<AggressiveWhenSeeTargetData>
			{
				new AggressiveWhenSeeTargetData(EcoTargetType.Leviathan, 0.5f, 100f, 2, true, false, 0f, 0f)
			}
		};
		if (_baby)
		{
			template.SetWaterParkCreatureData(new WaterParkCreatureDataStruct(0.1f, 0.3f, 0.8f, 4f, false, true, new CustomGameObjectReference("IceDragonEgg"), null));
		}
		return template;
	}

	protected override IEnumerator ModifyPrefab(GameObject prefab, CreatureComponents components)
	{
		Transform tailRoot = prefab.transform.SearchChild("Tail");
		TrailManagerBuilder tailTrailManager = new TrailManagerBuilder(components, tailRoot, _baby ? 10f : 6f, -1f);
		tailTrailManager.SetTrailArrayToChildrenWithCondition((Transform t) => t.name.ToLowerInvariant().StartsWith("tail"));
		TrailManager trailManager = tailTrailManager.Apply();
		if (_baby)
		{
			prefab.AddComponent<BabyIceDragonTailUpdater>().manager = trailManager;
		}
		components.Rigidbody.angularDrag = 0.1f;
		components.WorldForces.underwaterDrag = 0.1f;

		DamageModifier modifier = prefab.AddComponent<DamageModifier>();
		modifier.damageType = DamageType.Cold;
		modifier.multiplier = 0f;
		if (Plugin.RedPlagueInstalled)
		{
			InfectedMixin infectedMixin = prefab.AddComponent<InfectedMixin>();
			infectedMixin.renderers = prefab.GetComponentsInChildren<Renderer>(true);
		}

		GameObject head = prefab.transform.SearchChild("Head").gameObject;
		FMOD_CustomEmitter emitter = head.AddComponent<FMOD_CustomEmitter>();
		emitter.followParent = true;
		FMODAsset roarSound = (_baby ? ModAudio.BabyRoar : ModAudio.Roar);
		emitter.SetAsset(roarSound);
		CreatureVoice voice = prefab.AddComponent<CreatureVoice>();
		voice.emitter = emitter;
		voice.closeIdleSound = roarSound;
		voice.animator = components.Animator;
		voice.animatorTriggerParam = "roar";
		if (_baby)
		{
			voice.minInterval = 45f;
			voice.maxInterval = 65f;
		}
		else
		{
			voice.minInterval = 20f;
			voice.maxInterval = 30f;
		}
		voice.playSoundOnStart = true;
		voice.farThreshold = 50f;
		if (_baby && prefab.TryGetComponent<WaterParkCreature>(out WaterParkCreature waterParkCreature))
		{
			BabyIceDragonDontRoarInAcu dontRoarInAcu = prefab.AddComponent<BabyIceDragonDontRoarInAcu>();
			dontRoarInAcu.creature = waterParkCreature;
			dontRoarInAcu.voice = voice;
			voice.playSoundOnStart = false;
		}
		if (_baby)
		{
			prefab.AddComponent<SoundOnDamage>().sound = ModAudio.BabyFlinch;
		}

		AggressiveWhenSeeTarget aggression = _baby
			? prefab.AddComponent<BabyIceDragonAggression>()
			: prefab.AddComponent<AggressiveWhenSeePlayer>();
		aggression.targetType = EcoTargetType.Leviathan;
		aggression.maxRangeMultiplier = MaxRangeMultiplierCurve;
		aggression.distanceAggressionMultiplier = DistanceAggressionMultiplierCurve;
		aggression.lastTarget = components.LastTarget;
		GameAccess.SetAggressiveWhenSeeTargetCreature(aggression, components.Creature);
		aggression.aggressionPerSecond = 1.6f;
		aggression.maxRangeScalar = 150f;
		aggression.maxSearchRings = 3;
		aggression.ignoreSameKind = true;
		aggression.targetShouldBeInfected = false;
		aggression.minimumVelocity = 0f;
		aggression.hungerThreshold = 0f;
		if (aggression is AggressiveWhenSeePlayer aggressionToPlayer)
		{
			aggressionToPlayer.playerAttackInterval = 10f;
		}

		IceDragonAttack attackLastTarget = prefab.AddComponent<IceDragonAttack>();
		attackLastTarget.isBaby = _baby;
		attackLastTarget.evaluatePriority = 0.75f;
		attackLastTarget.swimVelocity = ChaseVelocity;
		attackLastTarget.aggressionThreshold = 0.6f;
		attackLastTarget.minAttackDuration = 10f;
		attackLastTarget.maxAttackDuration = 17f;
		attackLastTarget.pauseInterval = 13f;
		attackLastTarget.rememberTargetTime = 15f;
		attackLastTarget.resetAggressionOnTime = true;
		attackLastTarget.lastTarget = components.LastTarget;
		attackLastTarget.voice = voice;
		GameAccess.SetCreatureActionMinCheckInterval(attackLastTarget, 2f);

		IceDragonGrab grab = null;
		if (!_baby)
		{
			grab = prefab.AddComponent<IceDragonGrab>();
			grab.creature = components.Creature;
			Transform vehicleAttachPoint = prefab.transform.SearchChild("VehicleAttachPoint");
			grab.seamothAttachPoint = vehicleAttachPoint;
			FMOD_CustomEmitter grabSound = vehicleAttachPoint.gameObject.AddComponent<FMOD_CustomEmitter>();
			grabSound.followParent = true;
			grabSound.playOnAwake = false;
			grabSound.SetAsset(ModAudio.VehicleAttack);
			grab.grabSound = grabSound;

			CoroutineTask<GameObject> seaglideTask = CraftData.GetPrefabForTechTypeAsync(TechType.Seaglide, true);
			yield return seaglideTask;
			GameObject seaglide = seaglideTask.GetResult();
			GameObject particlePrefab = seaglide.transform.Find("xSeaGlideTrail/WaterTrail_smk").gameObject;
			GameObject particleObj = UnityEngine.Object.Instantiate(particlePrefab, prefab.transform.SearchChild("ColdParticleSource"));
			particleObj.transform.localPosition = Vector3.zero;
			particleObj.transform.localScale = Vector3.one * 0.8f;
			ParticleSystem coldParticles = particleObj.GetComponent<ParticleSystem>();
			ParticleSystem.MainModule coldParticlesMain = coldParticles.main;
			coldParticlesMain.playOnAwake = false;
			coldParticlesMain.scalingMode = ParticleSystemScalingMode.Local;
			coldParticlesMain.simulationSpace = ParticleSystemSimulationSpace.Local;
			coldParticlesMain.maxParticles = 60;
			grab.coldEffect = coldParticles;
		}

		Transform meleeTrigger = prefab.transform.SearchChild("AttackTrigger");
		Transform lowerMeleeTrigger = prefab.transform.SearchChild("LowerAttackTrigger");
		if (_baby)
		{
			MeleeAttack meleeAttack = prefab.AddComponent<MeleeAttack>();
			meleeAttack.creature = components.Creature;
			meleeAttack.animator = components.Animator;
			meleeAttack.lastTarget = components.LastTarget;
			meleeAttack.liveMixin = components.LiveMixin;
			meleeAttack.mouth = meleeAttack.gameObject;
			meleeAttack.canBiteVehicle = false;
			meleeAttack.canBitePlayer = false;
			meleeAttack.canBiteCyclops = false;
			meleeAttack.biteInterval = 2f;
			meleeAttack.biteDamage = 100f;
			CreaturePrefabUtils.AddOnTouchTrigger(meleeTrigger.gameObject, prefab, "MeleeAttack", "OnTouch");
			FMOD_StudioEventEmitter biteSound = head.AddComponent<FMOD_StudioEventEmitter>();
			biteSound.minInterval = 1.2f;
			biteSound.asset = ModAudio.BabyBite;
			biteSound.path = ModAudio.BabyBite.path;
			meleeAttack.attackSound = biteSound;
		}
		else
		{
			IceDragonMeleeAttack meleeAttack = prefab.AddComponent<IceDragonMeleeAttack>();
			meleeAttack.grab = grab;
			meleeAttack.creature = components.Creature;
			meleeAttack.animator = components.Animator;
			meleeAttack.lastTarget = components.LastTarget;
			meleeAttack.liveMixin = components.LiveMixin;
			meleeAttack.mouth = meleeAttack.gameObject;
			meleeAttack.lowerTrigger = lowerMeleeTrigger.gameObject;

			FMOD_CustomEmitter biteSound = head.AddComponent<FMOD_CustomEmitter>();
			biteSound.followParent = true;
			biteSound.playOnAwake = false;
			biteSound.SetAsset(ModAudio.Bite);
			meleeAttack.biteSoundEmitter = biteSound;

			PlayerCinematicController killCinematic = prefab.AddComponent<PlayerCinematicController>();
			killCinematic.animatedTransform = prefab.transform.SearchChild("PlayerAttachTransform");
			killCinematic.animator = components.Animator;
			killCinematic.animParam = string.Empty;
			killCinematic.playerViewAnimationName = "reaper_attack";
			killCinematic.interpolationTime = 0.25f;
			killCinematic.interpolationTimeOut = 0.25f;
			killCinematic.animParamReceivers = Array.Empty<GameObject>();
			killCinematic.interpolateAnimParam = string.Empty;
			meleeAttack.cinematicController = killCinematic;

			meleeTrigger.gameObject.AddComponent<IceDragonMeleeTrigger>().melee = meleeAttack;
			IceDragonMeleeTrigger lower = lowerMeleeTrigger.gameObject.AddComponent<IceDragonMeleeTrigger>();
			lower.melee = meleeAttack;
			lower.lower = true;
		}

		prefab.AddComponent<VFXSchoolFishRepulsor>();
		components.SkyApplier.dynamic = true;

		Transform iceProjectileSource = prefab.transform.SearchChild("IceProjectileSpawn");
		IceDragonRangedAttack ranged = prefab.AddComponent<IceDragonRangedAttack>();
		ranged.evaluatePriority = 0.9f;
		ranged.swimVelocity = SwimVelocity;
		ranged.swimInterval = 0.5f;
		ranged.aggressionThreshold = 0.5f;
		ranged.minAttackDuration = 4f;
		ranged.maxAttackDuration = 7f;
		ranged.pauseInterval = 14f;
		ranged.rememberTargetTime = 8f;
		ranged.lastTarget = components.LastTarget;
		ranged.minDistanceToTarget = (_baby ? 5f : 12f);
		ranged.maxCastingDistance = (_baby ? 50f : 100f);
		ranged.lookDirectionTransform = iceProjectileSource;
		ranged.grab = grab;
		ranged.attackTypes = new RangedAttackLastTarget.RangedAttackType[1]
		{
			new RangedAttackLastTarget.RangedAttackType
			{
				ammoPrefab = null,
				ammoVelocity = 0f,
				animChargeParameter = null,
				animParameter = null,
				attackChance = 1f,
				attackSound = null,
				castDelay = 1f,
				chargeTime = 1f,
				castProjectileInterval = 15f,
				maxProjectiles = 1,
				projectilesSpread = 0f
			}
		};
		GameAccess.SetCreatureActionCreature(ranged, components.Creature);
		ranged.projectile = ModRegistration.Assets.LoadAsset<GameObject>("IceDragonProjectile");
		ranged.ammoSpawnPoint = iceProjectileSource;
		ranged.bodyColliders = prefab.GetComponentsInChildren<Collider>(true);
		GameAccess.SetCreatureActionMinCheckInterval(ranged, 3f);
		ranged.isBaby = _baby;
		yield return null;
	}

	protected override void PostRegister()
	{
		if (!_baby)
		{
			PDAScanner.EntryData entryData = new PDAScanner.EntryData
			{
				key = TechType,
				encyclopedia = "IceDragon",
				scanTime = 8f,
				isFragment = false,
				destroyAfterScan = false
			};
			PDAHandler.AddCustomScannerEntry(entryData);
			PDAHandler.AddEncyclopediaEntry("IceDragon", "Lifeforms/Fauna/Leviathans", null, null, ModRegistration.Assets.LoadAsset<Texture2D>("IceDragonEncyFramed"), ModRegistration.Assets.LoadAsset<Sprite>("IceDragonPopup"), null, null);
		}
	}

	protected override void ApplyMaterials(GameObject prefab)
	{
		MaterialUtils.ApplySNShaders(prefab, 5.2f, _baby ? 1.5f : 5f, 1f, new MaterialModifier[2]
		{
			new IceDragonMaterialModifier(_baby),
			new IgnoreParticleSystemsModifier()
		});
	}
}
