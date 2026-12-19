using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;
using ShakeMode = MainCameraControl.ShakeMode;

namespace ShadowStalkerLeviathanMod;

public class ShadowStalkerAI : Creature, IOnTakeDamage
{
	public enum AIState
	{
		PatrolDeepWater,
		InvestigateNoise,
		StalkingBlindSpot,
		RoarTelegraph,
		HuntingCharge,
		CloseBiteThrash,
		GrabbingPrey,
		PostAttackRetreat,
		TacticalFlankArc,
		BreachingAirborne,
		LeviathanDuel,
		VoidAbyssalStare,
		RammingPlayerBase,
		DeadSinking
	}

	private struct CachedTargetEntry
	{
		public GameObject gameObject;

		public LiveMixin liveMixin;
	}

	private struct CachedLightsEntry
	{
		public Light[] lights;

		public float nextRefreshTime;
	}

	private struct BodyCollisionSegment
	{
		public float localX;

		public float localZ;

		public float radius;

		public BodyCollisionSegment(float localX, float localZ, float radius)
		{
			this.localX = localX;
			this.localZ = localZ;
			this.radius = radius;
		}
	}

	private struct FeelerRay
	{
		public Vector3 origin;

		public Vector3 dir;

		public float dist;

		public float weight;

		public FeelerRay(Vector3 origin, Vector3 dir, float dist, float weight)
		{
			this.origin = origin;
			this.dir = dir;
			this.dist = dist;
			this.weight = weight;
		}
	}

	public AIState currentState;

	public float currentSpeed = 18f;

	public float targetSpeed = 18f;

	private Vector3 smoothMoveDir = Vector3.forward;

	private Vector3 smoothAvoidance = Vector3.zero;

	public bool isAirborne;

	private Vector3 airborneVelocity = Vector3.zero;

	private float lastWaterExitTime = -999f;

	public bool isFrozenInStasis;

	private readonly HashSet<StasisSphere> activeStasisSpheres = new HashSet<StasisSphere>();

	private float savedPreFreezeSpeed;

	public bool isNaturalSpawn;

	public GameObject currentTarget;

	private Vector3 targetLastVelocity = Vector3.zero;

	private Vector3 targetLastPosition = Vector3.zero;

	private float nextTargetScanTime;

	private float stateTimer;

	private float stalkAngle;

	private Vector3 flankCenter = Vector3.zero;

	public bool hasVisualOnTarget;

	private float lastKnownTargetTime;

	private Vector3 lastKnownTargetPos = Vector3.zero;

	private float lastPursuitRoarTime;

	private float timeEnteredCharge;

	private float nextFirstSightingCheckTime;

	private float firstSightingVisibleDuration;

	private float nextCrystalDropCheckTime;

	private float lastHitCrystalDropTime = -99f;

	private int droppedCrystalCount;

	private const int MaxCrystalsPerSpecimen = 6;

	public float attackCooldownEndTime;

	public Vector3 retreatWaypoint = Vector3.zero;

	public Vector3 lastAttackedTargetPos = Vector3.zero;

	private float nextLeviathanDuelCheckTime;

	private float duelEndTime;

	public GameObject rivalLeviathanTarget;

	private int duelRamHits;

	private float lastDuelRamTime;

	private bool isVoidPostAttackHunt;

	private SubRoot targetBaseSub;

	private SubRoot siegedBaseSub;

	private int baseRamStrikeCount;

	private bool isPostBaseRamOrbit;

	private Vector3 baseRamTargetPos = Vector3.zero;

	private float nextBaseRamTime;

	private float nextBaseRamCheckTime;

	private float baseRamStartTime;

	public bool isVoidTitan;

	private bool isRetreatingFromCrater;

	private float nextVoidLifecycleCheckTime;

	private float voidStareTimer;

	private float voidLookAwayGraceTimer;

	private float voidOrbitSideSign = 1f;

	private bool wasLookingAtVoidTitan;

	private static readonly Vector3 VoidEyeCenterLocalOffset = new Vector3(0f, 6.7f, 4.7f);

	private const float NaturalVoidDespawnFarDistance = 600f;

	private const float NaturalVoidRetreatDespawnDistance = 350f;

	private const float NaturalVoidDuelMaxPlayerDistance = 320f;

	private Vector3 currentPatrolWaypoint = Vector3.zero;

	private float waypointChangeTime;

	private Vector3 territoryOrigin = Vector3.zero;

	private Vector3 lastRecordedPos = Vector3.zero;

	private float stuckCheckTimer;

	private bool isStuckRecovering;

	private float stuckRecoveryEndTime;

	private Vector3 stuckRecoveryDir = Vector3.forward;

	private ShadowStalkerAudioController audioCtrl;

	private ShadowStalkerMeleeAttack meleeAttack;

	private ShadowStalkerVehicleGrabber grabber;

	private SpineUndulationController undulationCtrl;

	private Rigidbody rb;

	private float lastPainRoarTime = -99f;

	private static readonly int ObstacleLayerMask = -269230101;

	public string assignedBiomeCategory = "";

	public static readonly List<ShadowStalkerAI> allCreatures = new List<ShadowStalkerAI>();

	private static readonly List<CachedTargetEntry> cachedTargets = new List<CachedTargetEntry>(16);

	private static float nextTargetCacheTime = 0f;

	private static readonly Dictionary<int, CachedLightsEntry> targetLightsCache = new Dictionary<int, CachedLightsEntry>(32);

	private static readonly Dictionary<int, bool> terrainColliderCache = new Dictionary<int, bool>(512);

	private static readonly RaycastHit[] losRaycastBuffer = (RaycastHit[])(object)new RaycastHit[32];

	private static readonly Collider[] rivalOverlapBuffer = (Collider[])(object)new Collider[128];

	private static readonly float[] seafloorProbeForwardOffsets = new float[4] { -18f, 12f, 38f, 68f };

	private static bool firstSightingLoggedCache = false;

	private readonly Vector3[] firstSightingSamples = (Vector3[])(object)new Vector3[4];

	private readonly Vector3[] sweepOriginsBuffer = (Vector3[])(object)new Vector3[4];

	private readonly float[] sweepRadiiBuffer = new float[4];

	private readonly FeelerRay[] feelerBuffer = new FeelerRay[11];

	private float nextSeafloorProbeTime;

	private float cachedSeafloorAltitude = 999f;

	private float cachedSeafloorY = -9999f;

	private bool hasCachedSeafloor;

	private float cachedCeilingY;

	private bool hasCachedCeiling;

	private float preferredAvoidSign = 1f;

	private float smoothedVerticalLiftRate;

	private float nextAvoidanceProbeTime;

	private Vector3 cachedRawAvoidance = Vector3.zero;

	private float nextForwardSweepTime;

	private bool cachedSweepHitWall;

	private Vector3 cachedSweepWallNormal = Vector3.zero;

	private float cachedSweepHitDistance = 999f;

	private float nextSolidCollisionProbeTime;

	private float cachedMaxPenetrationLift;

	private Vector3 cachedLateralPush = Vector3.zero;

	private float nextVoidStareProbeTime;

	private bool cachedVoidHasFloor;

	private float cachedVoidFloorY = -9999f;

	private bool cachedVoidEyeLOS = true;

	private static readonly BodyCollisionSegment[] BodySegments = new BodyCollisionSegment[10]
	{
		new BodyCollisionSegment(0f, 14f, 5.5f),
		new BodyCollisionSegment(0f, 4f, 6.5f),
		new BodyCollisionSegment(0f, -6f, 8f),
		new BodyCollisionSegment(0f, -18f, 9.2f),
		new BodyCollisionSegment(0f, -35f, 9f),
		new BodyCollisionSegment(0f, -54f, 8f),
		new BodyCollisionSegment(0f, -74f, 6.8f),
		new BodyCollisionSegment(0f, -92f, 5.5f),
		new BodyCollisionSegment(0f, -106f, 4.8f),
		new BodyCollisionSegment(0f, -116f, 4.2f)
	};

	public bool IsVoidBlueEyesOnlyCloakActive
	{
		get
		{
			if (!isVoidTitan || currentState == AIState.DeadSinking)
			{
				return false;
			}
			if (IsPlayerIgnoredByMode())
			{
				return false;
			}
			if (currentState != AIState.VoidAbyssalStare)
			{
				return isRetreatingFromCrater;
			}
			return true;
		}
	}

	public float VoidStareProgress
	{
		get
		{
			if (!isVoidTitan || currentState != AIState.VoidAbyssalStare)
			{
				return 0f;
			}
			return Mathf.Clamp01(voidStareTimer / Mathf.Max(0.1f, CreatureConfig.VoidTitanStareTriggerSeconds));
		}
	}

	private float ScaleFactor
	{
		get
		{
			if (!isVoidTitan)
			{
				return 1f;
			}
			return 2f;
		}
	}

	public static bool IsPlayerIgnoredByMode()
	{
		if (!GameModeUtils.IsInvisible() && !GameModeUtils.IsOptionActive((GameModeOption)128))
		{
			return GameModeUtils.IsOptionActive((GameModeOption)1790);
		}
		return true;
	}

	public Vector3 GetVoidEyeCenterWorldPos()
	{
		return ((Component)this).transform.TransformPoint(VoidEyeCenterLocalOffset);
	}

	public void BeginVoidAbyssalStare()
	{
		if (!isVoidTitan || currentState == AIState.DeadSinking)
		{
			return;
		}
		if (IsPlayerIgnoredByMode())
		{
			currentState = AIState.PatrolDeepWater;
			currentTarget = null;
			hasVisualOnTarget = false;
			voidStareTimer = 0f;
			voidLookAwayGraceTimer = 0f;
			wasLookingAtVoidTitan = false;
			if (currentPatrolWaypoint == Vector3.zero)
			{
				currentPatrolWaypoint = PickNewOceanicWaypoint();
			}
			if (nextLeviathanDuelCheckTime < Time.time)
			{
				nextLeviathanDuelCheckTime = Time.time + Random.Range(8f, 16f);
			}
			if ((Object)(object)undulationCtrl == (Object)null)
			{
				undulationCtrl = ((Component)this).GetComponent<SpineUndulationController>();
			}
			if ((Object)(object)undulationCtrl != (Object)null)
			{
				undulationCtrl.ApplyVoidTitanVisualProfile();
			}
		}
		else
		{
			currentState = AIState.VoidAbyssalStare;
			voidStareTimer = 0f;
			voidLookAwayGraceTimer = 0f;
			wasLookingAtVoidTitan = false;
			voidOrbitSideSign = ((Random.value < 0.5f) ? 1f : (-1f));
			rivalLeviathanTarget = null;
			currentTarget = GetPlayerOrVehicleTarget();
			if ((Object)(object)Player.main != (Object)null)
			{
				territoryOrigin = ((Component)Player.main).transform.position;
			}
			if ((Object)(object)undulationCtrl == (Object)null)
			{
				undulationCtrl = ((Component)this).GetComponent<SpineUndulationController>();
			}
			if ((Object)(object)undulationCtrl != (Object)null)
			{
				undulationCtrl.ApplyVoidTitanVisualProfile();
			}
		}
	}

	private void TriggerVoidStareAttack()
	{
		voidStareTimer = 0f;
		voidLookAwayGraceTimer = 0f;
		wasLookingAtVoidTitan = false;
		GameObject val = GetPlayerOrVehicleTarget();
		if ((Object)(object)val == (Object)null && (Object)(object)Player.main != (Object)null && (Object)(object)Player.main.liveMixin != (Object)null && Player.main.liveMixin.IsAlive())
		{
			val = ((Component)Player.main).gameObject;
		}
		currentTarget = val;
		if ((Object)(object)val != (Object)null)
		{
			lastKnownTargetPos = val.transform.position;
			lastKnownTargetTime = Time.time;
			hasVisualOnTarget = true;
		}
		currentState = AIState.RoarTelegraph;
		stateTimer = Time.time + 1.55f;
		timeEnteredCharge = Time.time;
		lastPursuitRoarTime = Time.time;
		if ((Object)(object)undulationCtrl != (Object)null)
		{
			undulationCtrl.TriggerRoarJawAnimation();
		}
		if ((Object)(object)audioCtrl != (Object)null)
		{
			audioCtrl.PlayAttackScream();
		}
		if ((Object)(object)MainCameraControl.main != (Object)null)
		{
			MainCameraControl.main.ShakeCamera(3.8f, 1.5f, (ShakeMode)1, 1f);
		}
	}

	public void ApplyVoidTitanProperties()
	{
		isVoidTitan = true;
		currentState = ((!IsPlayerIgnoredByMode()) ? AIState.VoidAbyssalStare : AIState.PatrolDeepWater);
		voidStareTimer = 0f;
		voidLookAwayGraceTimer = 0f;
		base.SetScale(2f);
		if ((Object)(object)rb == (Object)null)
		{
			rb = ((Component)this).GetComponent<Rigidbody>();
		}
		if ((Object)(object)rb != (Object)null)
		{
			rb.mass = 120000f;
		}
		LiveMixin component = ((Component)this).GetComponent<LiveMixin>();
		if ((Object)(object)component != (Object)null)
		{
			component.data = ShadowStalkerPrefab.CreateLeviathanLiveMixinData(CreatureConfig.VoidTitanMaxHealth);
			component.health = CreatureConfig.VoidTitanMaxHealth;
			base.liveMixin = component;
		}
		ShadowStalkerAudioController component2 = ((Component)this).GetComponent<ShadowStalkerAudioController>();
		if ((Object)(object)component2 != (Object)null)
		{
			component2.ApplyVoidTitanAudioProfile();
		}
		SpineUndulationController component3 = ((Component)this).GetComponent<SpineUndulationController>();
		if ((Object)(object)component3 != (Object)null)
		{
			component3.ApplyVoidTitanVisualProfile();
		}
	}

	private GameObject GetPlayerOrVehicleTarget()
	{
		if (IsPlayerIgnoredByMode())
		{
			return null;
		}
		if ((Object)(object)Player.main == (Object)null || (Object)(object)Player.main.liveMixin == (Object)null || !Player.main.liveMixin.IsAlive())
		{
			return null;
		}
		Vehicle val = Player.main.GetVehicle() ?? Player.main.currentMountedVehicle;
		if ((Object)(object)val != (Object)null && (Object)(object)((Component)val).gameObject != (Object)null && ((Component)val).gameObject.activeInHierarchy && (Object)(object)val.liveMixin != (Object)null && val.liveMixin.IsAlive())
		{
			return ((Component)val).gameObject;
		}
		if ((Object)(object)Player.main.currentSub != (Object)null && Player.main.currentSub.isCyclops && ((Component)Player.main.currentSub).gameObject.activeInHierarchy)
		{
			LiveMixin val2 = ((Component)Player.main.currentSub).GetComponent<LiveMixin>() ?? ((Component)Player.main.currentSub).GetComponentInChildren<LiveMixin>();
			if ((Object)(object)val2 != (Object)null && val2.IsAlive())
			{
				return ((Component)Player.main.currentSub).gameObject;
			}
		}
		if (!IsPlayerInAnyVehicleOrSub(Player.main) && !Lifepod18Manager.IsPlayerInsideLifepod18(Player.main))
		{
			return ((Component)Player.main).gameObject;
		}
		return null;
	}

	public void AcquireVoidPlayerTarget()
	{
		if (isVoidTitan && !isRetreatingFromCrater && currentState != AIState.DeadSinking && (!isNaturalSpawn || WorldLeviathanSpawner.IsPlayerInDeadZone()) && (currentState == AIState.PatrolDeepWater || currentState == AIState.InvestigateNoise || currentState == AIState.StalkingBlindSpot))
		{
			BeginVoidAbyssalStare();
		}
	}

	private bool UpdateVoidTitanLifecycle()
	{
		if (!isVoidTitan || !isNaturalSpawn)
		{
			return false;
		}
		if (Time.time < nextVoidLifecycleCheckTime)
		{
			return false;
		}
		nextVoidLifecycleCheckTime = Time.time + 1f;
		if ((Object)(object)Player.main == (Object)null)
		{
			return false;
		}
		Vector3 position = ((Component)Player.main).transform.position;
		float num = Vector3.Distance(((Component)this).transform.position, position);
		if (WorldLeviathanSpawner.IsPlayerInDeadZone())
		{
			if (isRetreatingFromCrater)
			{
				isRetreatingFromCrater = false;
			}
			float num2 = ((currentState == AIState.LeviathanDuel && isVoidPostAttackHunt) ? 850f : 600f);
			if (num > num2)
			{
				Object.Destroy((Object)(object)((Component)this).gameObject);
				return true;
			}
			territoryOrigin = position;
			if (!IsPlayerIgnoredByMode() && currentState != AIState.VoidAbyssalStare && currentState != AIState.RoarTelegraph && currentState != AIState.HuntingCharge && currentState != AIState.GrabbingPrey && currentState != AIState.CloseBiteThrash && currentState != AIState.PostAttackRetreat && currentState != AIState.LeviathanDuel)
			{
				BeginVoidAbyssalStare();
			}
		}
		else
		{
			if (!isRetreatingFromCrater)
			{
				isRetreatingFromCrater = true;
				currentTarget = null;
				rivalLeviathanTarget = null;
				hasVisualOnTarget = false;
				if ((Object)(object)grabber != (Object)null && grabber.IsHoldingAnyPrey)
				{
					grabber.ForceReleaseAll();
				}
			}
			if (num > 350f)
			{
				Object.Destroy((Object)(object)((Component)this).gameObject);
				return true;
			}
		}
		return false;
	}

	public static void ClearStaticRuntimeCaches()
	{
		terrainColliderCache.Clear();
		targetLightsCache.Clear();
		cachedTargets.Clear();
		nextTargetCacheTime = 0f;
		firstSightingLoggedCache = false;
	}

	public static bool IsActualTerrain(Collider col)
	{
		if ((Object)(object)col == (Object)null || col.isTrigger)
		{
			return false;
		}
		GameObject gameObject = ((Component)col).gameObject;
		if ((Object)(object)gameObject == (Object)null)
		{
			return false;
		}
		int layer = gameObject.layer;
		if (LayerID.TerrainCollider > 0 && layer == LayerID.TerrainCollider)
		{
			return true;
		}
		if ((LayerID.Player > 0 && layer == LayerID.Player) || (LayerID.Vehicle > 0 && layer == LayerID.Vehicle))
		{
			return false;
		}
		int instanceID = ((Object)col).GetInstanceID();
		if (terrainColliderCache.TryGetValue(instanceID, out var value))
		{
			return value;
		}
		bool flag = EvaluateIsActualTerrainSlow(col, gameObject);
		if (terrainColliderCache.Count >= 4096)
		{
			terrainColliderCache.Clear();
		}
		terrainColliderCache[instanceID] = flag;
		return flag;
	}

	private static bool EvaluateIsActualTerrainSlow(Collider col, GameObject go)
	{
		if ((Object)(object)Player.main != (Object)null && ((Object)(object)go == (Object)(object)((Component)Player.main).gameObject || (Object)(object)((Component)col).transform.root == (Object)(object)((Component)Player.main).transform.root))
		{
			return false;
		}
		if ((Object)(object)((Component)col).GetComponentInParent<Player>() != (Object)null)
		{
			return false;
		}
		if ((Object)(object)((Component)col).GetComponentInParent<Vehicle>() != (Object)null || (Object)(object)((Component)col).GetComponentInParent<SubRoot>() != (Object)null)
		{
			return false;
		}
		if ((Object)(object)((Component)col).GetComponentInParent<LiveMixin>() != (Object)null || (Object)(object)((Component)col).GetComponentInParent<Creature>() != (Object)null || (Object)(object)((Component)col).GetComponentInParent<Pickupable>() != (Object)null)
		{
			return false;
		}
		if (Utils.IsTerrain(go))
		{
			return true;
		}
		if ((Object)(object)((Component)col).GetComponent<TerrainColliderMarker>() != (Object)null || (Object)(object)((Component)col).GetComponentInParent<TerrainColliderMarker>() != (Object)null)
		{
			return true;
		}
		Transform root = ((Component)col).transform.root;
		if ((Object)(object)root != (Object)null)
		{
			string name = ((Object)root).name;
			if (name.StartsWith("Voxeland") || name.StartsWith("Batch") || name.StartsWith("WorldStreamer"))
			{
				return true;
			}
		}
		return false;
	}

	public override void OnEnable()
	{
		base.OnEnable();
		if (!allCreatures.Contains(this))
		{
			allCreatures.Add(this);
		}
	}

	public override void OnDisable()
	{
		base.OnDisable();
		allCreatures.Remove(this);
		activeStasisSpheres.Clear();
		isFrozenInStasis = false;
	}

	public void RegisterStasisSphere(StasisSphere sphere)
	{
		if ((Object)(object)sphere != (Object)null)
		{
			activeStasisSpheres.Add(sphere);
		}
		ApplyStasisFreeze();
	}

	public void UnregisterStasisSphere(StasisSphere sphere)
	{
		if ((Object)(object)sphere != (Object)null)
		{
			activeStasisSpheres.Remove(sphere);
		}
		PruneInactiveStasisSpheres();
		if (activeStasisSpheres.Count == 0)
		{
			ReleaseStasisFreeze();
		}
	}

	private void PruneInactiveStasisSpheres()
	{
		if (activeStasisSpheres.Count != 0)
		{
			activeStasisSpheres.RemoveWhere((StasisSphere s) => (Object)(object)s == (Object)null || (Object)(object)((Component)s).gameObject == (Object)null || !((Component)s).gameObject.activeInHierarchy || !((Behaviour)s).enabled);
		}
	}

	private void ApplyStasisFreeze()
	{
		if (!isFrozenInStasis)
		{
			savedPreFreezeSpeed = currentSpeed;
			isFrozenInStasis = true;
			currentSpeed = 0f;
			targetSpeed = 0f;
			if ((Object)(object)grabber == (Object)null)
			{
				grabber = ((Component)this).GetComponent<ShadowStalkerVehicleGrabber>();
			}
			if ((Object)(object)grabber != (Object)null && grabber.IsHoldingAnyPrey)
			{
				grabber.ForceReleaseAll();
			}
			if ((Object)(object)rb == (Object)null)
			{
				rb = ((Component)this).GetComponent<Rigidbody>();
			}
			if ((Object)(object)rb != (Object)null)
			{
				rb.isKinematic = true;
				rb.interpolation = (RigidbodyInterpolation)0;
				rb.velocity = Vector3.zero;
				rb.angularVelocity = Vector3.zero;
			}
		}
	}

	private void ReleaseStasisFreeze()
	{
		if (isFrozenInStasis)
		{
			isFrozenInStasis = false;
			currentSpeed = Mathf.Clamp(savedPreFreezeSpeed * 0.4f, 0f, CreatureConfig.NormalSwimSpeed);
			lastRecordedPos = ((Component)this).transform.position;
			stuckCheckTimer = Time.time + 2.5f;
			if ((Object)(object)rb == (Object)null)
			{
				rb = ((Component)this).GetComponent<Rigidbody>();
			}
			if ((Object)(object)rb != (Object)null)
			{
				rb.isKinematic = true;
				rb.interpolation = (RigidbodyInterpolation)0;
				rb.velocity = Vector3.zero;
				rb.angularVelocity = Vector3.zero;
			}
		}
	}

	public void OnFreezeByStasisSphere()
	{
		ApplyStasisFreeze();
	}

	public void OnUnfreezeByStasisSphere()
	{
		PruneInactiveStasisSpheres();
		if (activeStasisSpheres.Count == 0)
		{
			ReleaseStasisFreeze();
		}
	}

	public override void Start()
	{
		base.Start();
		if (isVoidTitan)
		{
			base.SetScale(2f);
		}
		if (isNaturalSpawn)
		{
			allCreatures.RemoveAll((ShadowStalkerAI c) => (Object)(object)c == (Object)null || (Object)(object)((Component)c).gameObject == (Object)null);
			if (WorldLeviathanSpawner.IsVoidTitanCreature(this))
			{
				for (int i = 0; i < allCreatures.Count; i++)
				{
					ShadowStalkerAI shadowStalkerAI = allCreatures[i];
					if ((Object)(object)shadowStalkerAI != (Object)null && (Object)(object)shadowStalkerAI != (Object)(object)this && WorldLeviathanSpawner.IsCreatureAlive(shadowStalkerAI) && WorldLeviathanSpawner.IsVoidTitanCreature(shadowStalkerAI) && Vector3.Distance(((Component)this).transform.position, ((Component)shadowStalkerAI).transform.position) < 300f)
					{
						Object.Destroy((Object)(object)((Component)this).gameObject);
						return;
					}
				}
			}
			else
			{
				int num = 0;
				int num2 = 0;
				for (int j = 0; j < allCreatures.Count; j++)
				{
					ShadowStalkerAI shadowStalkerAI2 = allCreatures[j];
					if (!((Object)(object)shadowStalkerAI2 != (Object)null) || !((Object)(object)shadowStalkerAI2 != (Object)(object)this) || !WorldLeviathanSpawner.IsCreatureAlive(shadowStalkerAI2) || WorldLeviathanSpawner.IsVoidTitanCreature(shadowStalkerAI2))
					{
						continue;
					}
					if (shadowStalkerAI2.isNaturalSpawn)
					{
						num2++;
						if (!string.IsNullOrEmpty(assignedBiomeCategory) && string.Equals(shadowStalkerAI2.assignedBiomeCategory, assignedBiomeCategory, StringComparison.OrdinalIgnoreCase))
						{
							num++;
						}
					}
					if (Vector3.Distance(((Component)this).transform.position, ((Component)shadowStalkerAI2).transform.position) < 160f)
					{
						num++;
					}
				}
				if (num > 0 || num2 >= 3)
				{
					Object.Destroy((Object)(object)((Component)this).gameObject);
					return;
				}
			}
		}
		audioCtrl = ((Component)this).GetComponent<ShadowStalkerAudioController>();
		meleeAttack = ((Component)this).GetComponent<ShadowStalkerMeleeAttack>();
		grabber = ((Component)this).GetComponent<ShadowStalkerVehicleGrabber>();
		undulationCtrl = ((Component)this).GetComponent<SpineUndulationController>();
		rb = ((Component)this).GetComponent<Rigidbody>();
		if ((Object)(object)((Component)this).GetComponent<ShadowStalkerScannerTracker>() == (Object)null)
		{
			((Component)this).gameObject.AddComponent<ShadowStalkerScannerTracker>();
		}
		if (isVoidTitan && (Object)(object)undulationCtrl != (Object)null)
		{
			undulationCtrl.ApplyVoidTitanVisualProfile();
		}
		LiveMixin val = ((Component)this).GetComponent<LiveMixin>();
		if ((Object)(object)val == (Object)null)
		{
			val = ((Component)this).gameObject.AddComponent<LiveMixin>();
		}
		float num3 = (isVoidTitan ? CreatureConfig.VoidTitanMaxHealth : CreatureConfig.MaxHealth);
		if ((Object)(object)val.data == (Object)null || !val.data.knifeable || val.data.maxHealth < num3)
		{
			val.data = ShadowStalkerPrefab.CreateLeviathanLiveMixinData(num3);
		}
		if (val.health <= 0f || val.health > num3)
		{
			val.health = num3;
		}
		base.liveMixin = val;
		if ((Object)(object)meleeAttack != (Object)null)
		{
			meleeAttack.liveMixin = val;
		}
		if ((Object)(object)rb != (Object)null)
		{
			rb.mass = (isVoidTitan ? 120000f : 45000f);
			rb.drag = 1.6f;
			rb.angularDrag = 2.2f;
			rb.useGravity = false;
			rb.isKinematic = true;
			rb.interpolation = (RigidbodyInterpolation)0;
		}
		friendlyToPlayer = false;
		base.hearingSensitivity = 2.8f;
		territoryOrigin = ((Component)this).transform.position;
		if (territoryOrigin.y > -60f)
		{
			RaycastHit val2 = default(RaycastHit);
			if (Physics.Raycast(new Vector3(territoryOrigin.x, Mathf.Min(territoryOrigin.y + 5f, -1f), territoryOrigin.z), Vector3.down, out val2, 250f, ObstacleLayerMask, (QueryTriggerInteraction)1) && IsActualTerrain((val2).collider))
			{
				float num4 = (val2).point.y + CreatureConfig.MinSeafloorClearance + 10f;
				territoryOrigin.y = Mathf.Max(Mathf.Min(territoryOrigin.y, -55f), Mathf.Min(num4, -12f));
			}
			else
			{
				territoryOrigin.y = -65f;
			}
		}
		smoothMoveDir = ((Component)this).transform.forward;
		currentPatrolWaypoint = PickNewOceanicWaypoint();
		lastRecordedPos = ((Component)this).transform.position;
		nextCrystalDropCheckTime = Time.time + Random.Range(22f, 40f);
		nextBaseRamTime = Time.time + Random.Range(8f, 14f);
		if (isVoidTitan)
		{
			BeginVoidAbyssalStare();
		}
		else
		{
			ScanForTargets();
		}
	}

	public void OnTakeDamage(DamageInfo damageInfo)
	{
		if (currentState == AIState.DeadSinking || damageInfo.damage <= 0f)
		{
			return;
		}
		if (!isFrozenInStasis)
		{
			if ((Object)(object)undulationCtrl != (Object)null)
			{
				Vector3 hitWorldPos = ((damageInfo.position != Vector3.zero) ? damageInfo.position : (((Component)this).transform.position + ((Component)this).transform.forward * 8f));
				undulationCtrl.TriggerDamageFlinch(hitWorldPos);
			}
			if (Time.time >= lastPainRoarTime + 2.4f && (Object)(object)audioCtrl != (Object)null)
			{
				lastPainRoarTime = Time.time;
				audioCtrl.PlayCloseRoar();
			}
			if (!isVoidTitan && droppedCrystalCount < 6 && Time.time >= lastHitCrystalDropTime + 12f && Random.value < 0.28f)
			{
				lastHitCrystalDropTime = Time.time;
				TryDropStalkerCrystal();
			}
		}
		if ((Object)(object)base.liveMixin != (Object)null)
		{
			if (!base.liveMixin.IsAlive() || base.liveMixin.health <= 0f)
			{
				HandleLeviathanDeath();
				return;
			}
		}
		if (isFrozenInStasis || IsPlayerIgnoredByMode())
		{
			return;
		}
		if (currentState == AIState.VoidAbyssalStare)
		{
			if (Time.time >= attackCooldownEndTime)
			{
				TriggerVoidStareAttack();
			}
		}
		else if ((currentState == AIState.PatrolDeepWater || currentState == AIState.InvestigateNoise || currentState == AIState.StalkingBlindSpot) && Time.time >= attackCooldownEndTime && (Object)(object)Player.main != (Object)null && !Lifepod18Manager.IsPlayerInsideLifepod18(Player.main))
		{
			currentTarget = (((Object)(object)Player.main.GetVehicle() != (Object)null) ? ((Component)Player.main.GetVehicle()).gameObject : ((Component)Player.main).gameObject);
			currentState = AIState.HuntingCharge;
			timeEnteredCharge = Time.time;
		}
	}

	public override void OnKill()
	{
		base.OnKill();
		HandleLeviathanDeath();
	}

	private void HandleLeviathanDeath()
	{
		if (currentState != AIState.DeadSinking)
		{
			currentState = AIState.DeadSinking;
			currentSpeed = 0f;
			targetSpeed = 0f;
			currentTarget = null;
			if ((Object)(object)grabber != (Object)null)
			{
				grabber.ForceReleaseAll();
			}
			ShadowStalkerScannerTracker component = ((Component)this).GetComponent<ShadowStalkerScannerTracker>();
			if ((Object)(object)component != (Object)null)
			{
				component.UnregisterFromScanner();
			}
			if ((Object)(object)undulationCtrl != (Object)null)
			{
				undulationCtrl.TriggerDeathAnimation();
			}
			if ((Object)(object)audioCtrl != (Object)null)
			{
				audioCtrl.PlayAttackScream();
			}
			if (!isVoidTitan)
			{
				TryDropStalkerCrystal(ignoreCap: true);
				TryDropStalkerCrystal(ignoreCap: true);
			}
		}
	}

	private void Update()
	{
		if (isFrozenInStasis)
		{
			if (activeStasisSpheres.Count > 0)
			{
				PruneInactiveStasisSpheres();
				if (activeStasisSpheres.Count == 0)
				{
					ReleaseStasisFreeze();
				}
			}
			if (isFrozenInStasis)
			{
				currentSpeed = 0f;
				targetSpeed = 0f;
				lastRecordedPos = ((Component)this).transform.position;
				if ((Object)(object)rb != (Object)null)
				{
					rb.isKinematic = true;
					rb.interpolation = (RigidbodyInterpolation)0;
				}
				return;
			}
		}
		if (currentState == AIState.DeadSinking || ((Object)(object)base.liveMixin != (Object)null && !base.liveMixin.IsAlive()))
		{
			if (currentState != AIState.DeadSinking)
			{
				HandleLeviathanDeath();
			}
			ExecuteDeadSinkingStep(Time.deltaTime);
		}
		else if (!UpdateVoidTitanLifecycle())
		{
			UpdateFirstSightingPdaCheck();
			UpdatePeriodicStalkerCrystalDrop();
			if (Time.time >= nextTargetScanTime)
			{
				ScanForTargets();
				nextTargetScanTime = Time.time + 0.14f;
			}
			UpdateTargetVelocity();
			UpdateStateMachine();
			UpdateStuckDetector();
			ExecuteKinematicsAndPhysics();
		}
	}

	private void UpdateFirstSightingPdaCheck()
	{
		if (firstSightingLoggedCache || isVoidTitan || currentState == AIState.DeadSinking || Time.time < nextFirstSightingCheckTime)
		{
			return;
		}
		nextFirstSightingCheckTime = Time.time + 0.2f;
		if (WaitScreen.IsWaiting || (Object)(object)Player.main == (Object)null || (Object)(object)MainCamera.camera == (Object)null || ((Object)(object)Player.main.liveMixin != (Object)null && !Player.main.liveMixin.IsAlive()))
		{
			return;
		}
		if (PDALog.Contains("ShadowStalker_FirstSighting_Warning"))
		{
			firstSightingLoggedCache = true;
			return;
		}
		Camera camera = MainCamera.camera;
		Vector3 position = ((Component)camera).transform.position;
		Vector3 val = position - ((Component)this).transform.position;
		if ((val).sqrMagnitude > 84100f)
		{
			return;
		}
		Vector3 position2 = ((Component)this).transform.position;
		Vector3 forward = ((Component)this).transform.forward;
		Vector3 up = ((Component)this).transform.up;
		firstSightingSamples[0] = position2 + forward * 10f + up * 3.5f;
		firstSightingSamples[1] = position2 - forward * 14f + up * 4.5f;
		firstSightingSamples[2] = position2 - forward * 42f + up * 3.5f;
		firstSightingSamples[3] = position2 - forward * 70f + up * 2.5f;
		bool flag = false;
		GameObject gameObject = ((Component)Player.main).gameObject;
		for (int i = 0; i < 4; i++)
		{
			Vector3 val2 = firstSightingSamples[i];
			float num = Vector3.Distance(position, val2);
			if (!(num > 200f))
			{
				Vector3 val3 = camera.WorldToViewportPoint(val2);
				if (val3.z > 0f && val3.x >= 0.08f && val3.x <= 0.92f && val3.y >= 0.08f && val3.y <= 0.92f && (num <= 30f || CheckLineOfSight(position, val2, gameObject)))
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			firstSightingVisibleDuration += 0.2f;
			if (firstSightingVisibleDuration >= 0.4f)
			{
				Plugin.TriggerFirstSightingPdaWarning();
				firstSightingLoggedCache = true;
			}
		}
		else
		{
			firstSightingVisibleDuration = 0f;
		}
	}

	private void UpdatePeriodicStalkerCrystalDrop()
	{
		if (!isVoidTitan && currentState != AIState.DeadSinking && !isFrozenInStasis && droppedCrystalCount < 6 && !(Time.time < nextCrystalDropCheckTime))
		{
			nextCrystalDropCheckTime = Time.time + Random.Range(28f, 46f);
			if (!((Object)(object)Player.main == (Object)null) && !(Vector3.Distance(((Component)this).transform.position, ((Component)Player.main).transform.position) > 175f) && Random.value < 0.38f)
			{
				TryDropStalkerCrystal();
			}
		}
	}

	public void TryDropStalkerCrystal(bool ignoreCap = false)
	{
		if (!isVoidTitan && (ignoreCap || droppedCrystalCount < 6) && (int)StalkerCrystalPrefab.TechType != 0)
		{
			droppedCrystalCount++;
			float num = Random.Range(22f, 50f);
			float num2 = Random.Range(-2f, 2f);
			Vector3 dropPos = ((Component)this).transform.position - ((Component)this).transform.forward * num + ((Component)this).transform.up * 15f + ((Component)this).transform.right * num2;
			Vector3 initialImpulse = ((Component)this).transform.up * Random.Range(1.5f, 3.2f) + ((Component)this).transform.right * Random.Range(-2.5f, 2.5f) - ((Component)this).transform.forward * Random.Range(1f, 2.5f);
			if ((Object)(object)Plugin.Instance != (Object)null)
			{
				((MonoBehaviour)Plugin.Instance).StartCoroutine(StalkerCrystalPrefab.SpawnDroppedCrystalCoroutine(dropPos, initialImpulse));
			}
			else
			{
				((MonoBehaviour)this).StartCoroutine(StalkerCrystalPrefab.SpawnDroppedCrystalCoroutine(dropPos, initialImpulse));
			}
		}
	}

	private void ExecuteDeadSinkingStep(float dt)
	{
		if (!(dt <= 0.0001f))
		{
			currentSpeed = 0f;
			targetSpeed = 0f;
			float num = 999f;
			RaycastHit val = default(RaycastHit);
			if (Physics.Raycast(((Component)this).transform.position + Vector3.up * 4f, Vector3.down, out val, 150f, ObstacleLayerMask, (QueryTriggerInteraction)1) && IsActualTerrain((val).collider))
			{
				num = (val).distance - 4f;
			}
			if (num > 8.5f * ScaleFactor)
			{
				Transform transform = ((Component)this).transform;
				transform.position += Vector3.down * (3.2f * dt);
			}
			Vector3 forward = ((Component)this).transform.forward;
			forward.y = Mathf.MoveTowards(forward.y, 0f, dt * 0.4f);
			if ((forward).sqrMagnitude > 0.01f)
			{
				((Component)this).transform.rotation = Quaternion.Slerp(((Component)this).transform.rotation, Quaternion.LookRotation((forward).normalized, Vector3.up), dt * 0.8f);
			}
		}
	}

	public void OnBiteAttackTriggered(GameObject targetObj = null)
	{
		attackCooldownEndTime = Time.time + (isVoidTitan ? CreatureConfig.VoidTitanAttackCooldown : CreatureConfig.AttackCooldown);
		currentSpeed = Mathf.Min(currentSpeed, 3f);
		targetSpeed = 0f;
		if ((Object)(object)targetObj != (Object)null)
		{
			lastAttackedTargetPos = targetObj.transform.position;
		}
		else if ((Object)(object)currentTarget != (Object)null)
		{
			lastAttackedTargetPos = currentTarget.transform.position;
		}
		else if ((Object)(object)Player.main != (Object)null)
		{
			lastAttackedTargetPos = ((Component)Player.main).transform.position;
		}
		if ((Object)(object)undulationCtrl != (Object)null)
		{
			undulationCtrl.TriggerBiteJawAnimation();
		}
		if (currentState != AIState.GrabbingPrey && currentState != AIState.CloseBiteThrash && currentState != AIState.PostAttackRetreat)
		{
			currentState = AIState.CloseBiteThrash;
			stateTimer = Time.time + 0.8f;
		}
	}

	public void StartPostAttackRetreat(Vector3 preyPos)
	{
		currentState = AIState.PostAttackRetreat;
		lastAttackedTargetPos = preyPos;
		float retreatDist = (isVoidTitan ? 115f : CreatureConfig.PostAttackDisengageDistance);
		retreatWaypoint = CalculateSafeRetreatWaypoint(preyPos, retreatDist);
		if (attackCooldownEndTime <= Time.time)
		{
			attackCooldownEndTime = Time.time + (isVoidTitan ? CreatureConfig.VoidTitanAttackCooldown : CreatureConfig.AttackCooldown);
		}
		stateTimer = attackCooldownEndTime;
	}

	public Vector3 CalculateSafeRetreatWaypoint(Vector3 preyPos, float retreatDist)
	{
		Vector3 val = ((Component)this).transform.position - preyPos;
		val.y = 0f;
		if ((val).sqrMagnitude < 4f)
		{
			val = ((Component)this).transform.forward;
			val.y = 0f;
		}
		Vector3 normalized = (val).normalized;
		if (Vector3.Dot(((Component)this).transform.forward, normalized) > -0.2f)
		{
			Vector3 val2 = ((Component)this).transform.forward * 0.65f + normalized * 0.35f;
			normalized = (val2).normalized;
			normalized.y = 0f;
			(normalized).Normalize();
		}
		Vector3 val3 = preyPos + normalized * (retreatDist + 15f);
		float num = Mathf.Min(((Component)this).transform.position.y - 12f, -65f);
		float num2 = CreatureConfig.SurfaceCeilingDepth - 10f;
		if (num > num2)
		{
			num = num2;
		}
		RaycastHit val4 = default(RaycastHit);
		if (Physics.Raycast(new Vector3(val3.x, Mathf.Min(((Component)this).transform.position.y + 50f, -5f), val3.z), Vector3.down, out val4, 260f, ObstacleLayerMask, (QueryTriggerInteraction)1) && IsActualTerrain((val4).collider))
		{
			float num3 = (val4).point.y + CreatureConfig.MinSeafloorClearance + 15f;
			if (num < num3)
			{
				num = num3;
			}
		}
		RaycastHit val5 = default(RaycastHit);
		if (Physics.Raycast(new Vector3(val3.x, ((Component)this).transform.position.y, val3.z), Vector3.up, out val5, 140f, ObstacleLayerMask, (QueryTriggerInteraction)1) && IsActualTerrain((val5).collider))
		{
			float num4 = (val5).point.y - 16f;
			if (num > num4)
			{
				num = num4;
			}
		}
		val3.y = num;
		return val3;
	}

	private void UpdateTargetVelocity()
	{
		if ((Object)(object)currentTarget != (Object)null)
		{
			Vector3 position = currentTarget.transform.position;
			if (targetLastPosition != Vector3.zero && Time.deltaTime > 0.0001f)
			{
				Vector3 val = (position - targetLastPosition) / Time.deltaTime;
				targetLastVelocity = Vector3.Lerp(targetLastVelocity, val, Time.deltaTime * 5f);
			}
			targetLastPosition = position;
		}
		else
		{
			targetLastVelocity = Vector3.zero;
			targetLastPosition = Vector3.zero;
		}
	}

	public bool CheckLineOfSight(Vector3 eyePos, Vector3 targetPos, GameObject targetObj)
	{
		Vector3 val = targetPos - eyePos;
		float magnitude = (val).magnitude;
		if (magnitude < 0.01f || magnitude <= 50f * ScaleFactor)
		{
			return true;
		}
		int num = Physics.RaycastNonAlloc(eyePos, val / magnitude, losRaycastBuffer, magnitude, ObstacleLayerMask, (QueryTriggerInteraction)1);
		Transform val2 = (((Object)(object)targetObj != (Object)null) ? targetObj.transform : null);
		Transform val3 = (((Object)(object)val2 != (Object)null) ? val2.root : null);
		for (int i = 0; i < num; i++)
		{
			Collider collider = (losRaycastBuffer[i]).collider;
			if (!((Object)(object)collider == (Object)null) && !collider.isTrigger)
			{
				Transform transform = ((Component)collider).transform;
				if (!((Object)(object)((Component)collider).gameObject == (Object)(object)((Component)this).gameObject) && !transform.IsChildOf(((Component)this).transform) && !((Object)(object)transform.root == (Object)(object)((Component)this).transform) && (!((Object)(object)targetObj != (Object)null) || (!((Object)(object)((Component)collider).gameObject == (Object)(object)targetObj) && !transform.IsChildOf(val2) && !val2.IsChildOf(transform) && !((Object)(object)transform.root == (Object)(object)val3))) && IsActualTerrain(collider))
				{
					return false;
				}
			}
		}
		return true;
	}

	private static bool HasActiveLightsCached(GameObject targetObj)
	{
		if ((Object)(object)targetObj == (Object)null)
		{
			return false;
		}
		int instanceID = ((Object)targetObj).GetInstanceID();
		float time = Time.time;
		if (!targetLightsCache.TryGetValue(instanceID, out var value) || time >= value.nextRefreshTime || value.lights == null)
		{
			if (targetLightsCache.Count >= 64)
			{
				targetLightsCache.Clear();
			}
			value.lights = targetObj.GetComponentsInChildren<Light>(false);
			value.nextRefreshTime = time + 3.5f;
			targetLightsCache[instanceID] = value;
		}
		Light[] lights = value.lights;
		foreach (Light val in lights)
		{
			if ((Object)(object)val != (Object)null && ((Behaviour)val).enabled && ((Component)val).gameObject.activeInHierarchy && val.intensity > 0.05f)
			{
				return true;
			}
		}
		return false;
	}

	public Vector3 GetClosestTorsoPoint(Vector3 worldPos)
	{
		float scaleFactor = ScaleFactor;
		Vector3 val = ((Component)this).transform.position + ((Component)this).transform.forward * (6f * scaleFactor);
		Vector3 val2 = ((Component)this).transform.position - ((Component)this).transform.forward * (76f * scaleFactor) - val;
		float sqrMagnitude = (val2).sqrMagnitude;
		if (sqrMagnitude < 0.001f)
		{
			return ((Component)this).transform.position;
		}
		float num = Mathf.Clamp01(Vector3.Dot(worldPos - val, val2) / sqrMagnitude);
		return val + val2 * num;
	}

	private bool IsTargetVisible(Vector3 eyePos, Vector3 eyeForward, GameObject targetObj, out float detectedScore)
	{
		detectedScore = 0f;
		if ((Object)(object)targetObj == (Object)null)
		{
			return false;
		}
		Vector3 position = targetObj.transform.position;
		Vector3 closestTorsoPoint = GetClosestTorsoPoint(position);
		Vector3 val = position - closestTorsoPoint;
		float magnitude = (val).magnitude;
		float scaleFactor = ScaleFactor;
		float num = (isVoidTitan ? 420f : CreatureConfig.VisualDetectRadius);
		bool flag = HasActiveLightsCached(targetObj);
		if (flag)
		{
			num = Mathf.Max(num, isVoidTitan ? 500f : CreatureConfig.FlashlightDetectRadius);
		}
		float num2 = 1f;
		float num3 = 0f;
		if ((Object)(object)Player.main != (Object)null && (Object)(object)targetObj == (Object)(object)((Component)Player.main).gameObject)
		{
			if ((int)Player.main.motorMode == 2)
			{
				num3 = CreatureConfig.PlayerDetectRadius;
				num2 = 2f;
			}
			else if (Player.main.movementSpeed > 3f)
			{
				num3 = 140f;
				num2 = 1.5f;
			}
			else
			{
				num3 = 95f;
				num2 = 1.2f;
			}
			if (isVoidTitan)
			{
				num3 = Mathf.Max(num3, 260f);
			}
		}
		else
		{
			SubRoot val2 = targetObj.GetComponent<SubRoot>() ?? targetObj.GetComponentInParent<SubRoot>();
			if ((Object)(object)val2 != (Object)null && val2.isCyclops)
			{
				num3 = CreatureConfig.CyclopsDetectRadius;
				num2 = 2.2f;
			}
			else
			{
				num3 = CreatureConfig.VehicleDetectRadius;
				num2 = 2f;
			}
			if (isVoidTitan)
			{
				num3 = Mathf.Max(num3, 500f);
			}
		}
		float num4 = Mathf.Max(num, num3);
		if (!isVoidTitan)
		{
			num4 = Mathf.Min(num4, CreatureConfig.VisualDetectRadius);
		}
		if (magnitude > num4)
		{
			return false;
		}
		bool flag2 = magnitude <= 85f * scaleFactor;
		Vector3 val3 = position - eyePos;
		float num5 = Vector3.Angle(eyeForward, val3);
		bool flag3 = magnitude <= num && num5 <= CreatureConfig.VisualFovAngle * 0.5f;
		bool flag4 = flag && magnitude <= num;
		int num6;
		int num7;
		if (!flag2)
		{
			Vector3 targetPos = position + Vector3.up * 0.9f;
			Vector3 targetPos2 = position - Vector3.up * 0.5f;
			if (!CheckLineOfSight(closestTorsoPoint, position, targetObj) && !CheckLineOfSight(closestTorsoPoint, targetPos, targetObj))
			{
				num6 = (CheckLineOfSight(closestTorsoPoint, targetPos2, targetObj) ? 1 : 0);
				if (num6 == 0)
				{
					num7 = ((CheckLineOfSight(eyePos, position, targetObj) || CheckLineOfSight(eyePos, targetPos, targetObj) || CheckLineOfSight(eyePos, targetPos2, targetObj)) ? 1 : 0);
					goto IL_0263;
				}
			}
			else
			{
				num6 = 1;
			}
			num7 = 0;
			goto IL_0263;
		}
		goto IL_026d;
		IL_0263:
		bool flag5 = (byte)num7 != 0;
		if (num6 == 0 && !flag5)
		{
			return false;
		}
		goto IL_026d;
		IL_026d:
		detectedScore = (num4 - magnitude) * num2;
		if (flag4)
		{
			detectedScore += 180f;
		}
		if (flag3)
		{
			detectedScore += 100f;
		}
		if (flag2)
		{
			detectedScore += 250f;
		}
		return true;
	}

	private static void RefreshCachedTargets()
	{
		if (!(Time.time >= nextTargetCacheTime))
		{
			return;
		}
		nextTargetCacheTime = Time.time + 4.5f;
		cachedTargets.Clear();
		Vehicle[] array = Object.FindObjectsOfType<Vehicle>();
		if (array != null)
		{
			foreach (Vehicle val in array)
			{
				if ((Object)(object)val != (Object)null && (Object)(object)((Component)val).gameObject != (Object)null)
				{
					LiveMixin liveMixin = val.liveMixin ?? ((Component)val).GetComponent<LiveMixin>() ?? ((Component)val).GetComponentInParent<LiveMixin>();
					cachedTargets.Add(new CachedTargetEntry
					{
						gameObject = ((Component)val).gameObject,
						liveMixin = liveMixin
					});
				}
			}
		}
		SubRoot[] array2 = Object.FindObjectsOfType<SubRoot>();
		if (array2 == null)
		{
			return;
		}
		foreach (SubRoot val2 in array2)
		{
			if ((Object)(object)val2 != (Object)null && val2.isCyclops && (Object)(object)((Component)val2).gameObject != (Object)null)
			{
				LiveMixin liveMixin2 = ((Component)val2).GetComponent<LiveMixin>() ?? ((Component)val2).GetComponentInChildren<LiveMixin>();
				cachedTargets.Add(new CachedTargetEntry
				{
					gameObject = ((Component)val2).gameObject,
					liveMixin = liveMixin2
				});
			}
		}
	}

	public static bool IsPlayerInAnyVehicleOrSub(Player player)
	{
		if ((Object)(object)player == (Object)null)
		{
			return false;
		}
		if (!player.IsInSub() && !player.IsInBase() && !player.inSeamoth && !player.inExosuit && !player.isPiloting && !((Object)(object)player.GetVehicle() != (Object)null) && !((Object)(object)player.currentMountedVehicle != (Object)null))
		{
			return (Object)(object)player.currentSub != (Object)null;
		}
		return true;
	}

	private void ScanForTargets()
	{
		if (isRetreatingFromCrater || IsPlayerIgnoredByMode())
		{
			currentTarget = null;
			hasVisualOnTarget = false;
			return;
		}
		if (isVoidTitan && currentState == AIState.VoidAbyssalStare)
		{
			currentTarget = GetPlayerOrVehicleTarget();
			if ((Object)(object)currentTarget != (Object)null)
			{
				lastKnownTargetPos = currentTarget.transform.position;
				lastKnownTargetTime = Time.time;
				hasVisualOnTarget = true;
			}
			return;
		}
		bool flag = isVoidTitan && isNaturalSpawn && WorldLeviathanSpawner.IsPlayerInDeadZone();
		Vector3 eyePos = ((Component)this).transform.position + ((Component)this).transform.forward * (14f * ScaleFactor) + ((Component)this).transform.up * (1.5f * ScaleFactor);
		Vector3 forward = ((Component)this).transform.forward;
		GameObject val = null;
		float num = -1f;
		bool flag2 = false;
		if ((Object)(object)Player.main != (Object)null && (Object)(object)Player.main.liveMixin != (Object)null && Player.main.liveMixin.IsAlive() && !IsPlayerInAnyVehicleOrSub(Player.main) && !Lifepod18Manager.IsPlayerInsideLifepod18(Player.main) && IsTargetVisible(eyePos, forward, ((Component)Player.main).gameObject, out var detectedScore))
		{
			detectedScore += 300f;
			num = detectedScore;
			val = ((Component)Player.main).gameObject;
			flag2 = true;
		}
		RefreshCachedTargets();
		float num2 = (isVoidTitan ? 520f : CreatureConfig.CyclopsDetectRadius);
		float num3 = num2 * num2;
		for (int i = 0; i < cachedTargets.Count; i++)
		{
			CachedTargetEntry cachedTargetEntry = cachedTargets[i];
			GameObject gameObject = cachedTargetEntry.gameObject;
			if ((Object)(object)gameObject == (Object)null || !gameObject.activeInHierarchy)
			{
				continue;
			}
			Vector3 position = gameObject.transform.position;
			Vector3 val2 = GetClosestTorsoPoint(position) - position;
			if ((val2).sqrMagnitude > num3)
			{
				continue;
			}
			LiveMixin liveMixin = cachedTargetEntry.liveMixin;
			if ((Object)(object)liveMixin != (Object)null && liveMixin.IsAlive() && IsTargetVisible(eyePos, forward, gameObject, out var detectedScore2))
			{
				detectedScore2 += 200f;
				if (detectedScore2 > num)
				{
					num = detectedScore2;
					val = gameObject;
					flag2 = true;
				}
			}
		}
		if ((Object)(object)val == (Object)null && flag)
		{
			GameObject playerOrVehicleTarget = GetPlayerOrVehicleTarget();
			if ((Object)(object)playerOrVehicleTarget != (Object)null)
			{
				val = playerOrVehicleTarget;
				flag2 = true;
			}
		}
		hasVisualOnTarget = flag2;
		if ((Object)(object)val != (Object)null && !flag && Vector3.Distance(((Component)this).transform.position, territoryOrigin) > CreatureConfig.TerritoryLeashRadius)
		{
			val = null;
			currentTarget = null;
			currentState = AIState.PatrolDeepWater;
			currentPatrolWaypoint = territoryOrigin;
		}
		if ((Object)(object)val != (Object)null)
		{
			lastKnownTargetPos = val.transform.position;
			lastKnownTargetTime = Time.time;
			if (currentState == AIState.PostAttackRetreat || Time.time < attackCooldownEndTime)
			{
				currentTarget = val;
			}
			else if ((Object)(object)currentTarget != (Object)(object)val)
			{
				currentTarget = val;
				timeEnteredCharge = Time.time;
				if ((Object)(object)audioCtrl != (Object)null)
				{
					audioCtrl.PlayCloseRoar();
				}
				currentState = AIState.HuntingCharge;
				stateTimer = Time.time + 30f;
			}
			else if (currentState == AIState.PatrolDeepWater || currentState == AIState.InvestigateNoise || currentState == AIState.StalkingBlindSpot)
			{
				timeEnteredCharge = Time.time;
				if ((Object)(object)audioCtrl != (Object)null)
				{
					audioCtrl.PlayCloseRoar();
				}
				currentState = AIState.HuntingCharge;
				stateTimer = Time.time + 30f;
			}
		}
		else
		{
			if (!((Object)(object)currentTarget != (Object)null))
			{
				return;
			}
			if ((Object)(object)Player.main != (Object)null && (Object)(object)currentTarget == (Object)(object)((Component)Player.main).gameObject && IsPlayerInAnyVehicleOrSub(Player.main))
			{
				Vehicle val3 = Player.main.GetVehicle() ?? Player.main.currentMountedVehicle;
				if ((Object)(object)val3 != (Object)null)
				{
					currentTarget = ((Component)val3).gameObject;
				}
				else if ((Object)(object)Player.main.currentSub != (Object)null && Player.main.currentSub.isCyclops)
				{
					currentTarget = ((Component)Player.main.currentSub).gameObject;
				}
			}
			bool flag3 = false;
			if ((Object)(object)currentTarget != (Object)null && currentTarget.activeInHierarchy)
			{
				LiveMixin val4 = currentTarget.GetComponent<LiveMixin>() ?? currentTarget.GetComponentInParent<LiveMixin>();
				if ((Object)(object)val4 != (Object)null && val4.IsAlive())
				{
					if ((Object)(object)Player.main != (Object)null && (Object)(object)currentTarget == (Object)(object)((Component)Player.main).gameObject)
					{
						if (!IsPlayerInAnyVehicleOrSub(Player.main) && !Lifepod18Manager.IsPlayerInsideLifepod18(Player.main))
						{
							flag3 = true;
						}
					}
					else
					{
						flag3 = true;
					}
				}
			}
			if (flag3)
			{
				float num4 = Vector3.Distance(GetClosestTorsoPoint(currentTarget.transform.position), currentTarget.transform.position);
				float num5 = Vector3.Distance(((Component)this).transform.position, territoryOrigin);
				lastKnownTargetPos = currentTarget.transform.position;
				if (flag)
				{
					lastKnownTargetTime = Time.time;
					return;
				}
				bool num6 = num5 > CreatureConfig.TerritoryLeashRadius;
				bool flag4 = num4 > CreatureConfig.LoseTargetDistance;
				bool flag5 = Time.time - lastKnownTargetTime > CreatureConfig.MaxTargetLostTime;
				if (num6 || flag4 || flag5)
				{
					currentTarget = null;
					currentState = AIState.PatrolDeepWater;
					currentPatrolWaypoint = territoryOrigin;
					waypointChangeTime = Time.time + 15f;
				}
			}
			else
			{
				currentTarget = null;
				currentState = AIState.PatrolDeepWater;
				currentPatrolWaypoint = PickNewOceanicWaypoint();
			}
		}
	}

	public void OnVehicleGrabbed(GameObject vehicle)
	{
		currentState = AIState.GrabbingPrey;
		currentSpeed = 0f;
		targetSpeed = 0f;
		if ((Object)(object)rb != (Object)null)
		{
			rb.velocity = Vector3.zero;
			rb.angularVelocity = Vector3.zero;
		}
	}

	public void OnVehicleReleased(GameObject vehicle, bool wasShocked)
	{
		Vector3 preyPos = (((Object)(object)vehicle != (Object)null) ? vehicle.transform.position : ((Component)this).transform.position);
		if (!TryStartVoidPostAttackLeviathanHunt(preyPos))
		{
			StartPostAttackRetreat(preyPos);
		}
	}

	private bool TryStartVoidPostAttackLeviathanHunt(Vector3 preyPos)
	{
		if (!isVoidTitan || isRetreatingFromCrater || currentState == AIState.DeadSinking)
		{
			return false;
		}
		float value = Random.value;
		if (value >= CreatureConfig.VoidTitanPostAttackDuelChance)
		{
			return false;
		}
		GameObject val = FindNearbyRivalLeviathan(CreatureConfig.VoidTitanPostAttackDuelSearchRadius, includeAnyLeviathan: true);
		if ((Object)(object)val == (Object)null)
		{
			return false;
		}
		float num = Vector3.Distance(((Component)this).transform.position, val.transform.position);
		currentTarget = null;
		rivalLeviathanTarget = val;
		isVoidPostAttackHunt = true;
		currentState = AIState.LeviathanDuel;
		duelEndTime = Time.time + 55f;
		duelRamHits = 0;
		lastDuelRamTime = 0f;
		attackCooldownEndTime = Time.time + CreatureConfig.VoidTitanAttackCooldown;
		if ((Object)(object)audioCtrl != (Object)null)
		{
			audioCtrl.PlayDuelRoar();
		}
		if ((Object)(object)undulationCtrl != (Object)null)
		{
			undulationCtrl.TriggerRoarJawAnimation(3f);
		}
		return true;
	}

	private bool CanInitiateLeviathanDuel()
	{
		if (isRetreatingFromCrater)
		{
			return false;
		}
		if (Time.time < nextLeviathanDuelCheckTime)
		{
			return false;
		}
		if (currentState == AIState.PostAttackRetreat || currentState == AIState.BreachingAirborne || currentState == AIState.LeviathanDuel)
		{
			return false;
		}
		if (isVoidTitan)
		{
			if (IsPlayerIgnoredByMode())
			{
				return true;
			}
			if (isNaturalSpawn && (Object)(object)Player.main != (Object)null && WorldLeviathanSpawner.IsPlayerInDeadZone() && Vector3.Distance(((Component)this).transform.position, ((Component)Player.main).transform.position) > 320f)
			{
				return false;
			}
			return true;
		}
		bool result = false;
		if ((Object)(object)Player.main == (Object)null || IsPlayerIgnoredByMode())
		{
			result = true;
		}
		else if (Vector3.Distance(((Component)this).transform.position, ((Component)Player.main).transform.position) > 120f)
		{
			result = true;
		}
		return result;
	}

	private bool IsValidCreativeVoidPrey(GameObject candidateObj, out bool isLeviathan, out float maxHp)
	{
		isLeviathan = false;
		maxHp = 0f;
		if ((Object)(object)candidateObj == (Object)null || (Object)(object)candidateObj == (Object)(object)((Component)this).gameObject || !candidateObj.activeInHierarchy)
		{
			return false;
		}
		if ((Object)(object)Player.main != (Object)null && ((Object)(object)candidateObj == (Object)(object)((Component)Player.main).gameObject || (Object)(object)candidateObj.transform.root == (Object)(object)((Component)Player.main).transform.root))
		{
			return false;
		}
		if ((Object)(object)candidateObj.GetComponentInParent<Player>() != (Object)null)
		{
			return false;
		}
		if ((Object)(object)candidateObj.GetComponentInParent<Vehicle>() != (Object)null || (Object)(object)candidateObj.GetComponentInParent<SubRoot>() != (Object)null)
		{
			return false;
		}
		if ((Object)(object)candidateObj.GetComponentInParent<Base>() != (Object)null || (Object)(object)candidateObj.GetComponentInParent<WaterParkCreature>() != (Object)null)
		{
			return false;
		}
		ShadowStalkerAI component = candidateObj.GetComponent<ShadowStalkerAI>();
		if ((Object)(object)component != (Object)null)
		{
			if (component.currentState == AIState.DeadSinking)
			{
				return false;
			}
			isLeviathan = true;
		}
		else if ((Object)(object)candidateObj.GetComponent<GhostLeviathan>() != (Object)null || (Object)(object)candidateObj.GetComponent<GhostLeviatanVoid>() != (Object)null || (Object)(object)candidateObj.GetComponent<ReaperLeviathan>() != (Object)null || (Object)(object)candidateObj.GetComponent<SeaDragon>() != (Object)null || (Object)(object)candidateObj.GetComponent<Reefback>() != (Object)null)
		{
			isLeviathan = true;
		}
		else
		{
			EcoTarget val = candidateObj.GetComponent<EcoTarget>() ?? candidateObj.GetComponentInChildren<EcoTarget>();
			if ((Object)(object)val != (Object)null && (int)val.type == 2045)
			{
				isLeviathan = true;
			}
			else if ((Object)(object)candidateObj.GetComponent<Creature>() == (Object)null && (Object)(object)candidateObj.GetComponentInParent<Creature>() == (Object)null)
			{
				return false;
			}
		}
		LiveMixin val2 = candidateObj.GetComponent<LiveMixin>() ?? candidateObj.GetComponentInChildren<LiveMixin>();
		if ((Object)(object)val2 == (Object)null || !val2.IsAlive() || val2.invincible)
		{
			return false;
		}
		maxHp = val2.maxHealth;
		return true;
	}

	private GameObject FindNearbyCreatureOrLeviathanTarget(float maxLeviathanRadius = 340f, float maxCreatureRadius = 220f)
	{
		Vector3 position = ((Component)this).transform.position;
		float num = maxLeviathanRadius * maxLeviathanRadius;
		float num2 = maxCreatureRadius * maxCreatureRadius;
		GameObject result = null;
		float num3 = float.MaxValue;
		Vector3 val;
		for (int i = 0; i < allCreatures.Count; i++)
		{
			ShadowStalkerAI shadowStalkerAI = allCreatures[i];
			if ((Object)(object)shadowStalkerAI == (Object)null || (Object)(object)shadowStalkerAI == (Object)(object)this || (Object)(object)((Component)shadowStalkerAI).gameObject == (Object)null)
			{
				continue;
			}
			val = ((Component)shadowStalkerAI).transform.position - position;
			float sqrMagnitude = (val).sqrMagnitude;
			if (!(sqrMagnitude > num) && IsValidCreativeVoidPrey(((Component)shadowStalkerAI).gameObject, out var _, out var _))
			{
				float num4 = Mathf.Sqrt(sqrMagnitude) - 220f;
				if (num4 < num3)
				{
					num3 = num4;
					result = ((Component)shadowStalkerAI).gameObject;
				}
			}
		}
		EcoTarget[] array = Object.FindObjectsOfType<EcoTarget>();
		foreach (EcoTarget val2 in array)
		{
			if ((Object)(object)val2 == (Object)null || (int)val2.type != 2045)
			{
				continue;
			}
			Creature componentInParent = ((Component)val2).GetComponentInParent<Creature>();
			GameObject val3 = (((Object)(object)componentInParent != (Object)null) ? ((Component)componentInParent).gameObject : ((Component)val2).gameObject);
			if ((Object)(object)val3 == (Object)null || (Object)(object)val3 == (Object)(object)((Component)this).gameObject)
			{
				continue;
			}
			val = val3.transform.position - position;
			float sqrMagnitude2 = (val).sqrMagnitude;
			if (!(sqrMagnitude2 > num) && IsValidCreativeVoidPrey(val3, out var _, out var _))
			{
				float num5 = Mathf.Sqrt(sqrMagnitude2) - 220f;
				if (num5 < num3)
				{
					num3 = num5;
					result = val3;
				}
			}
		}
		int num6 = Physics.OverlapSphereNonAlloc(position, maxCreatureRadius, rivalOverlapBuffer, -1, (QueryTriggerInteraction)2);
		for (int k = 0; k < num6; k++)
		{
			Collider val4 = rivalOverlapBuffer[k];
			if ((Object)(object)val4 == (Object)null)
			{
				continue;
			}
			Creature componentInParent2 = ((Component)val4).GetComponentInParent<Creature>();
			if ((Object)(object)componentInParent2 == (Object)null || (Object)(object)((Component)componentInParent2).gameObject == (Object)(object)((Component)this).gameObject)
			{
				continue;
			}
			GameObject gameObject = ((Component)componentInParent2).gameObject;
			val = gameObject.transform.position - position;
			float sqrMagnitude3 = (val).sqrMagnitude;
			if (!(sqrMagnitude3 > num2) && IsValidCreativeVoidPrey(gameObject, out var isLeviathan3, out var maxHp3))
			{
				float num7 = Mathf.Sqrt(sqrMagnitude3);
				float num8 = (isLeviathan3 ? 220f : ((maxHp3 >= 80f) ? 95f : 0f));
				float num9 = num7 - num8;
				if (num9 < num3)
				{
					num3 = num9;
					result = gameObject;
				}
			}
		}
		return result;
	}

	private bool IsValidLeviathanDuelTarget(GameObject candidateObj, bool includeAnyLeviathan)
	{
		if ((Object)(object)candidateObj == (Object)null || (Object)(object)candidateObj == (Object)(object)((Component)this).gameObject || !candidateObj.activeInHierarchy)
		{
			return false;
		}
		ShadowStalkerAI component = candidateObj.GetComponent<ShadowStalkerAI>();
		if ((Object)(object)component != (Object)null)
		{
			if (!includeAnyLeviathan)
			{
				return false;
			}
			if (component.currentState == AIState.DeadSinking)
			{
				return false;
			}
		}
		bool flag = (Object)(object)candidateObj.GetComponent<Reefback>() != (Object)null || ((Object)candidateObj).name.IndexOf("Reefback", StringComparison.OrdinalIgnoreCase) >= 0;
		if (flag && !includeAnyLeviathan)
		{
			return false;
		}
		bool flag2 = false;
		if ((Object)(object)component != (Object)null || (Object)(object)candidateObj.GetComponent<GhostLeviathan>() != (Object)null || (Object)(object)candidateObj.GetComponent<GhostLeviatanVoid>() != (Object)null || (Object)(object)candidateObj.GetComponent<ReaperLeviathan>() != (Object)null || (Object)(object)candidateObj.GetComponent<SeaDragon>() != (Object)null || (includeAnyLeviathan && flag))
		{
			flag2 = true;
		}
		else
		{
			EcoTarget val = candidateObj.GetComponent<EcoTarget>() ?? candidateObj.GetComponentInChildren<EcoTarget>();
			if ((Object)(object)val != (Object)null && (int)val.type == 2045)
			{
				flag2 = true;
			}
		}
		if (!flag2)
		{
			return false;
		}
		LiveMixin val2 = candidateObj.GetComponent<LiveMixin>() ?? candidateObj.GetComponentInChildren<LiveMixin>();
		if ((Object)(object)val2 == (Object)null || !val2.IsAlive() || val2.invincible)
		{
			return false;
		}
		return true;
	}

	private GameObject FindNearbyRivalLeviathan(float maxRadius = 160f, bool includeAnyLeviathan = false)
	{
		float num = (includeAnyLeviathan ? maxRadius : (isVoidTitan ? Mathf.Max(260f, maxRadius) : maxRadius));
		float num2 = num * num;
		Vector3 position = ((Component)this).transform.position;
		GameObject result = null;
		float num3 = num2;
		Vector3 val;
		if (includeAnyLeviathan)
		{
			for (int i = 0; i < allCreatures.Count; i++)
			{
				ShadowStalkerAI shadowStalkerAI = allCreatures[i];
				if (!((Object)(object)shadowStalkerAI == (Object)null) && !((Object)(object)shadowStalkerAI == (Object)(object)this) && !((Object)(object)((Component)shadowStalkerAI).gameObject == (Object)null))
				{
					val = ((Component)shadowStalkerAI).transform.position - position;
					float sqrMagnitude = (val).sqrMagnitude;
					if (sqrMagnitude <= num3 && IsValidLeviathanDuelTarget(((Component)shadowStalkerAI).gameObject, includeAnyLeviathan: true))
					{
						num3 = sqrMagnitude;
						result = ((Component)shadowStalkerAI).gameObject;
					}
				}
			}
		}
		if (includeAnyLeviathan)
		{
			EcoTarget[] array = Object.FindObjectsOfType<EcoTarget>();
			foreach (EcoTarget val2 in array)
			{
				if ((Object)(object)val2 == (Object)null || (int)val2.type != 2045)
				{
					continue;
				}
				Creature componentInParent = ((Component)val2).GetComponentInParent<Creature>();
				GameObject val3 = (((Object)(object)componentInParent != (Object)null) ? ((Component)componentInParent).gameObject : ((Component)val2).gameObject);
				if (!((Object)(object)val3 == (Object)null) && !((Object)(object)val3 == (Object)(object)((Component)this).gameObject))
				{
					val = val3.transform.position - position;
					float sqrMagnitude2 = (val).sqrMagnitude;
					if (sqrMagnitude2 <= num3 && IsValidLeviathanDuelTarget(val3, includeAnyLeviathan: true))
					{
						num3 = sqrMagnitude2;
						result = val3;
					}
				}
			}
		}
		int num4 = Physics.OverlapSphereNonAlloc(position, num, rivalOverlapBuffer, -1, (QueryTriggerInteraction)2);
		for (int k = 0; k < num4; k++)
		{
			Collider val4 = rivalOverlapBuffer[k];
			if ((Object)(object)val4 == (Object)null)
			{
				continue;
			}
			GameObject val5 = null;
			Creature componentInParent2 = ((Component)val4).GetComponentInParent<Creature>();
			if ((Object)(object)componentInParent2 != (Object)null)
			{
				val5 = ((Component)componentInParent2).gameObject;
			}
			else
			{
				EcoTarget componentInParent3 = ((Component)val4).GetComponentInParent<EcoTarget>();
				if ((Object)(object)componentInParent3 != (Object)null && (int)componentInParent3.type == 2045)
				{
					val5 = ((Component)componentInParent3).gameObject;
				}
			}
			if (!((Object)(object)val5 == (Object)null) && !((Object)(object)val5 == (Object)(object)((Component)this).gameObject))
			{
				val = val5.transform.position - position;
				float sqrMagnitude3 = (val).sqrMagnitude;
				if (sqrMagnitude3 <= num3 && IsValidLeviathanDuelTarget(val5, includeAnyLeviathan))
				{
					num3 = sqrMagnitude3;
					result = val5;
				}
			}
		}
		return result;
	}

	private void ExecuteLeviathanDuelStep()
	{
		if (isRetreatingFromCrater || (Object)(object)rivalLeviathanTarget == (Object)null || !rivalLeviathanTarget.activeInHierarchy)
		{
			EndLeviathanDuel();
			return;
		}
		if (Time.time >= duelEndTime)
		{
			EndLeviathanDuel();
			return;
		}
		float num = (isVoidPostAttackHunt ? 750f : (IsPlayerIgnoredByMode() ? 520f : 320f));
		if (isVoidTitan && isNaturalSpawn && (Object)(object)Player.main != (Object)null && Vector3.Distance(((Component)this).transform.position, ((Component)Player.main).transform.position) > num)
		{
			EndLeviathanDuel();
			return;
		}
		LiveMixin val = rivalLeviathanTarget.GetComponent<LiveMixin>() ?? rivalLeviathanTarget.GetComponentInChildren<LiveMixin>();
		if ((Object)(object)val == (Object)null || !val.IsAlive())
		{
			if ((Object)(object)audioCtrl != (Object)null)
			{
				audioCtrl.PlayDuelRoar();
			}
			EndLeviathanDuel();
			return;
		}
		float num2 = (isVoidTitan ? 28f : 14f);
		float num3 = Mathf.Min(Vector3.Distance(((Component)this).transform.position + ((Component)this).transform.forward * num2, rivalLeviathanTarget.transform.position), Vector3.Distance(((Component)this).transform.position, rivalLeviathanTarget.transform.position));
		float num4 = (isVoidTitan ? 30f : 18f);
		if (num3 < num4 && Time.time >= lastDuelRamTime + 2.4f)
		{
			lastDuelRamTime = Time.time;
			duelRamHits++;
			float num5 = (isVoidTitan ? 3500f : 2000f);
			val.TakeDamage(num5, ((Component)this).transform.position, (DamageType)0, ((Component)this).gameObject);
			Rigidbody component = rivalLeviathanTarget.GetComponent<Rigidbody>();
			if ((Object)(object)component != (Object)null && !component.isKinematic)
			{
				Vector3 val2 = rivalLeviathanTarget.transform.position - ((Component)this).transform.position;
				Vector3 val3 = (val2).normalized + Vector3.up * 0.15f;
				component.AddForce(val3 * (isVoidTitan ? 55f : 32f), (ForceMode)1);
			}
			if ((Object)(object)undulationCtrl != (Object)null)
			{
				undulationCtrl.TriggerAttackLunge(1.6f);
				undulationCtrl.TriggerBiteJawAnimation(0.9f);
			}
			if ((Object)(object)audioCtrl != (Object)null)
			{
				audioCtrl.PlayDuelRoar();
			}
			if ((Object)(object)Player.main != (Object)null && (Object)(object)MainCameraControl.main != (Object)null && Vector3.Distance(((Component)Player.main).transform.position, ((Component)this).transform.position) < (isVoidTitan ? 160f : 90f))
			{
				MainCameraControl.main.ShakeCamera(isVoidTitan ? 5.5f : 4f, 1.4f, (ShakeMode)1, 1f);
			}
			if (!val.IsAlive())
			{
				EndLeviathanDuel();
			}
			else if (!isVoidTitan && duelRamHits >= 2)
			{
				EndLeviathanDuel();
			}
		}
	}

	private void EndLeviathanDuel()
	{
		bool flag = isVoidTitan && IsPlayerIgnoredByMode();
		nextLeviathanDuelCheckTime = Time.time + (flag ? Random.Range(16f, 28f) : (isVoidTitan ? Random.Range(30f, 60f) : Random.Range(180f, 300f)));
		Vector3 preyPos = (((Object)(object)rivalLeviathanTarget != (Object)null) ? rivalLeviathanTarget.transform.position : ((Component)this).transform.position);
		rivalLeviathanTarget = null;
		isVoidPostAttackHunt = false;
		if (!isVoidTitan)
		{
			if (IsPlayerIgnoredByMode())
			{
				currentState = AIState.PatrolDeepWater;
				currentPatrolWaypoint = PickNewOceanicWaypoint();
			}
			else
			{
				StartPostAttackRetreat(preyPos);
			}
		}
		else if (flag)
		{
			currentState = AIState.PatrolDeepWater;
			currentPatrolWaypoint = PickNewOceanicWaypoint();
		}
		else if (!isRetreatingFromCrater)
		{
			attackCooldownEndTime = Time.time + CreatureConfig.VoidTitanAttackCooldown;
			BeginVoidAbyssalStare();
		}
		else
		{
			currentState = AIState.PatrolDeepWater;
		}
	}

	private void ResetBaseSiegeState()
	{
		targetBaseSub = null;
		siegedBaseSub = null;
		baseRamStrikeCount = 0;
		isPostBaseRamOrbit = false;
	}

	private void UpdateStateMachine()
	{
		if (isRetreatingFromCrater)
		{
			currentState = AIState.PatrolDeepWater;
			currentTarget = null;
			ResetBaseSiegeState();
			return;
		}
		bool flag = IsPlayerIgnoredByMode();
		if (flag)
		{
			currentTarget = null;
			hasVisualOnTarget = false;
			ResetBaseSiegeState();
			if ((Object)(object)grabber != (Object)null && grabber.IsHoldingAnyPrey)
			{
				grabber.ForceReleaseAll();
			}
			if (currentState != 0 && currentState != AIState.LeviathanDuel && currentState != AIState.BreachingAirborne)
			{
				currentState = AIState.PatrolDeepWater;
				currentPatrolWaypoint = PickNewOceanicWaypoint();
			}
		}
		if ((Object)(object)grabber != (Object)null && grabber.IsHoldingAnyPrey)
		{
			currentState = AIState.GrabbingPrey;
			currentSpeed = 0f;
			targetSpeed = 0f;
		}
		else if (currentState == AIState.GrabbingPrey)
		{
			if ((Object)(object)grabber != (Object)null)
			{
				grabber.ForceReleaseAll();
			}
			if (currentState == AIState.GrabbingPrey)
			{
				StartPostAttackRetreat(((Component)this).transform.position);
			}
		}
		else
		{
			if (isVoidTitan && currentState == AIState.VoidAbyssalStare)
			{
				return;
			}
			if (currentState == AIState.LeviathanDuel)
			{
				ExecuteLeviathanDuelStep();
				return;
			}
			if (currentState == AIState.RammingPlayerBase)
			{
				ExecuteBaseRamStep();
				return;
			}
			if ((Object)(object)Player.main != (Object)null && (Object)(object)currentTarget == (Object)(object)((Component)Player.main).gameObject && Lifepod18Manager.IsPlayerInsideLifepod18(Player.main))
			{
				currentTarget = null;
				if (isVoidTitan)
				{
					BeginVoidAbyssalStare();
				}
				else
				{
					StartPostAttackRetreat(((Component)Player.main).transform.position);
				}
				return;
			}
			if ((Object)(object)currentTarget == (Object)null)
			{
				if (currentState == AIState.PostAttackRetreat && Time.time >= attackCooldownEndTime)
				{
					if (isVoidTitan && !flag)
					{
						BeginVoidAbyssalStare();
						return;
					}
					currentState = AIState.PatrolDeepWater;
					currentPatrolWaypoint = PickNewOceanicWaypoint();
				}
				if ((Object)(object)siegedBaseSub != (Object)null && (flag || !((Object)(object)Player.main != (Object)null) || !((Object)(object)Player.main.liveMixin != (Object)null) || !Player.main.liveMixin.IsAlive() || !((Object)(object)Player.main.currentSub == (Object)(object)siegedBaseSub) || !siegedBaseSub.isBase || !((Component)siegedBaseSub).gameObject.activeInHierarchy))
				{
					ResetBaseSiegeState();
					if (currentState == AIState.TacticalFlankArc)
					{
						currentState = AIState.PatrolDeepWater;
						currentPatrolWaypoint = PickNewOceanicWaypoint();
					}
				}
				if (!flag && Time.time >= nextBaseRamCheckTime && TryStartPeriodicBaseRam())
				{
					return;
				}
				if (CanInitiateLeviathanDuel())
				{
					if (isVoidTitan && flag)
					{
						nextLeviathanDuelCheckTime = Time.time + Random.Range(14f, 24f);
						if (Random.value < 0.65f)
						{
							GameObject val = FindNearbyCreatureOrLeviathanTarget();
							if ((Object)(object)val != (Object)null)
							{
								currentState = AIState.LeviathanDuel;
								rivalLeviathanTarget = val;
								duelEndTime = Time.time + 36f;
								duelRamHits = 0;
								lastDuelRamTime = 0f;
								if ((Object)(object)audioCtrl != (Object)null)
								{
									audioCtrl.PlayDuelRoar();
								}
								if ((Object)(object)undulationCtrl != (Object)null)
								{
									undulationCtrl.TriggerRoarJawAnimation(2.6f);
								}
								return;
							}
						}
					}
					else
					{
						nextLeviathanDuelCheckTime = Time.time + Random.Range(45f, 65f);
						if (Random.value < 0.35f)
						{
							GameObject val2 = FindNearbyRivalLeviathan();
							if ((Object)(object)val2 != (Object)null)
							{
								currentState = AIState.LeviathanDuel;
								rivalLeviathanTarget = val2;
								duelEndTime = Time.time + (isVoidTitan ? 24f : 16f);
								duelRamHits = 0;
								lastDuelRamTime = 0f;
								if ((Object)(object)audioCtrl != (Object)null)
								{
									audioCtrl.PlayDuelRoar();
								}
								if ((Object)(object)undulationCtrl != (Object)null)
								{
									undulationCtrl.TriggerRoarJawAnimation(3f);
								}
								return;
							}
						}
					}
				}
				if (isVoidTitan)
				{
					if (flag)
					{
						if (currentState != 0 && currentState != AIState.BreachingAirborne)
						{
							currentState = AIState.PatrolDeepWater;
							currentPatrolWaypoint = PickNewOceanicWaypoint();
						}
					}
					else if (currentState != AIState.PostAttackRetreat && currentState != AIState.BreachingAirborne)
					{
						BeginVoidAbyssalStare();
					}
				}
				else if ((!isPostBaseRamOrbit || !((Object)(object)siegedBaseSub != (Object)null) || currentState != AIState.TacticalFlankArc) && currentState != 0 && currentState != AIState.BreachingAirborne && currentState != AIState.PostAttackRetreat)
				{
					currentState = AIState.PatrolDeepWater;
					currentPatrolWaypoint = PickNewOceanicWaypoint();
				}
				return;
			}
			float scaleFactor = ScaleFactor;
			Vector3 val3 = ((Component)this).transform.position + ((Component)this).transform.forward * (14f * scaleFactor);
			Vector3 position = currentTarget.transform.position;
			float num = Vector3.Distance(val3, position);
			float num2 = Vector3.Distance(((Component)this).transform.position, position);
			switch (currentState)
			{
			case AIState.PatrolDeepWater:
			case AIState.InvestigateNoise:
			case AIState.StalkingBlindSpot:
				if (Time.time >= attackCooldownEndTime)
				{
					currentState = AIState.HuntingCharge;
					timeEnteredCharge = Time.time;
					if ((Object)(object)audioCtrl != (Object)null)
					{
						audioCtrl.PlayCloseRoar();
					}
				}
				break;
			case AIState.RoarTelegraph:
				if (Time.time >= stateTimer)
				{
					currentState = AIState.HuntingCharge;
					timeEnteredCharge = Time.time;
				}
				break;
			case AIState.TacticalFlankArc:
				if (!(Time.time >= stateTimer))
				{
					break;
				}
				if (Time.time >= attackCooldownEndTime)
				{
					currentState = AIState.HuntingCharge;
					timeEnteredCharge = Time.time;
					if ((Object)(object)audioCtrl != (Object)null)
					{
						audioCtrl.PlayCloseRoar();
					}
				}
				else
				{
					StartPostAttackRetreat(currentTarget.transform.position);
				}
				break;
			case AIState.PostAttackRetreat:
			{
				if (!(Time.time >= attackCooldownEndTime))
				{
					break;
				}
				if (isVoidTitan)
				{
					BeginVoidAbyssalStare();
					break;
				}
				bool flag3 = isVoidTitan && isNaturalSpawn && WorldLeviathanSpawner.IsPlayerInDeadZone();
				if (!flag3 && Vector3.Distance(((Component)this).transform.position, territoryOrigin) > CreatureConfig.TerritoryLeashRadius)
				{
					currentTarget = null;
					currentState = AIState.PatrolDeepWater;
					currentPatrolWaypoint = territoryOrigin;
					break;
				}
				bool flag4 = false;
				Vector3 eyePos = ((Component)this).transform.position + ((Component)this).transform.forward * (14f * scaleFactor) + ((Component)this).transform.up * (1.5f * scaleFactor);
				if ((Object)(object)currentTarget != (Object)null && currentTarget.activeInHierarchy)
				{
					LiveMixin val5 = currentTarget.GetComponent<LiveMixin>() ?? currentTarget.GetComponentInParent<LiveMixin>();
					if ((Object)(object)val5 != (Object)null && val5.IsAlive() && (flag3 || IsTargetVisible(eyePos, ((Component)this).transform.forward, currentTarget, out var _)))
					{
						flag4 = true;
					}
				}
				float detectedScore2;
				if (!flag4 && flag3)
				{
					GameObject playerOrVehicleTarget = GetPlayerOrVehicleTarget();
					if ((Object)(object)playerOrVehicleTarget != (Object)null)
					{
						currentTarget = playerOrVehicleTarget;
						flag4 = true;
					}
				}
				else if (!flag4 && (Object)(object)Player.main != (Object)null && (Object)(object)Player.main.liveMixin != (Object)null && Player.main.liveMixin.IsAlive() && !IsPlayerInAnyVehicleOrSub(Player.main) && !Lifepod18Manager.IsPlayerInsideLifepod18(Player.main) && IsTargetVisible(eyePos, ((Component)this).transform.forward, ((Component)Player.main).gameObject, out detectedScore2))
				{
					currentTarget = ((Component)Player.main).gameObject;
					flag4 = true;
				}
				if (flag4)
				{
					currentState = AIState.StalkingBlindSpot;
					stateTimer = Time.time + 3.5f;
					if ((Object)(object)audioCtrl != (Object)null)
					{
						audioCtrl.PlayCloseRoar();
					}
				}
				else
				{
					currentState = AIState.PatrolDeepWater;
					currentPatrolWaypoint = PickNewOceanicWaypoint();
				}
				break;
			}
			case AIState.HuntingCharge:
				if (Time.time < attackCooldownEndTime)
				{
					StartPostAttackRetreat(currentTarget.transform.position);
					break;
				}
				if (isVoidTitan && Time.time - timeEnteredCharge > 24f)
				{
					BeginVoidAbyssalStare();
					break;
				}
				if (Time.time - lastPursuitRoarTime > 10f && num2 < 120f * scaleFactor)
				{
					lastPursuitRoarTime = Time.time;
					if ((Object)(object)audioCtrl != (Object)null)
					{
						audioCtrl.PlayCloseRoar();
					}
				}
				if (!(num <= CreatureConfig.AttackBiteRange * scaleFactor) && !(num2 <= 24f * scaleFactor))
				{
					break;
				}
				if ((Object)(object)meleeAttack != (Object)null)
				{
					meleeAttack.TryAttack(currentTarget);
				}
				if ((Object)(object)grabber != (Object)null && grabber.IsHoldingAnyPrey)
				{
					currentState = AIState.GrabbingPrey;
					currentSpeed = 0f;
					targetSpeed = 0f;
					break;
				}
				if ((Object)(object)undulationCtrl != (Object)null)
				{
					undulationCtrl.TriggerBiteJawAnimation();
				}
				currentSpeed = Mathf.Min(currentSpeed, 3f);
				targetSpeed = 0f;
				currentState = AIState.CloseBiteThrash;
				stateTimer = Time.time + 0.8f;
				break;
			case AIState.CloseBiteThrash:
			{
				if ((Object)(object)meleeAttack != (Object)null)
				{
					meleeAttack.TryAttack(currentTarget);
				}
				if (!(Time.time >= stateTimer))
				{
					break;
				}
				bool flag2 = false;
				if ((Object)(object)currentTarget != (Object)null && currentTarget.activeInHierarchy)
				{
					LiveMixin val4 = currentTarget.GetComponent<LiveMixin>() ?? currentTarget.GetComponentInParent<LiveMixin>();
					if ((Object)(object)val4 != (Object)null && val4.IsAlive())
					{
						flag2 = !((Object)(object)Player.main != (Object)null) || !((Object)(object)currentTarget == (Object)(object)((Component)Player.main).gameObject) || !IsPlayerInAnyVehicleOrSub(Player.main);
					}
				}
				Vector3 preyPos = (((Object)(object)currentTarget != (Object)null) ? currentTarget.transform.position : lastAttackedTargetPos);
				if (isVoidTitan && TryStartVoidPostAttackLeviathanHunt(preyPos))
				{
					break;
				}
				if (flag2)
				{
					StartPostAttackRetreat(currentTarget.transform.position);
					break;
				}
				currentTarget = null;
				if (isVoidTitan)
				{
					BeginVoidAbyssalStare();
					break;
				}
				currentState = AIState.PatrolDeepWater;
				currentPatrolWaypoint = PickNewOceanicWaypoint();
				break;
			}
			case AIState.GrabbingPrey:
				break;
			}
		}
	}

	private bool TryStartPeriodicBaseRam()
	{
		nextBaseRamCheckTime = Time.time + 0.25f;
		if (isVoidTitan || isRetreatingFromCrater || currentState == AIState.DeadSinking)
		{
			return false;
		}
		if (IsPlayerIgnoredByMode())
		{
			return false;
		}
		if (currentState == AIState.BreachingAirborne || currentState == AIState.LeviathanDuel || currentState == AIState.RammingPlayerBase || currentState == AIState.GrabbingPrey)
		{
			return false;
		}
		if ((Object)(object)Player.main == (Object)null || (Object)(object)Player.main.liveMixin == (Object)null || !Player.main.liveMixin.IsAlive())
		{
			return false;
		}
		SubRoot currentSub = Player.main.currentSub;
		if ((Object)(object)currentSub == (Object)null || !currentSub.isBase || !((Component)currentSub).gameObject.activeInHierarchy)
		{
			return false;
		}
		Vector3 position = ((Component)Player.main).transform.position;
		Vector3 val = BaseLeviathanRamTracker.FindClosestBaseImpactPoint(currentSub, position, ((Component)this).transform.position);
		float num = Vector3.Distance(GetClosestTorsoPoint(val), val);
		bool flag = (Object)(object)siegedBaseSub == (Object)(object)currentSub;
		float num2 = (flag ? (CreatureConfig.BaseRamDetectRadius + 100f) : CreatureConfig.BaseRamDetectRadius);
		if (num > num2)
		{
			if (flag)
			{
				ResetBaseSiegeState();
			}
			return false;
		}
		if (!flag)
		{
			siegedBaseSub = currentSub;
			baseRamStrikeCount = 0;
			isPostBaseRamOrbit = true;
			flankCenter = val;
			nextBaseRamTime = Time.time + 3f;
			if (currentState != AIState.PostAttackRetreat)
			{
				currentState = AIState.TacticalFlankArc;
				stateTimer = nextBaseRamTime;
			}
			return false;
		}
		flankCenter = val;
		if (Time.time < nextBaseRamTime)
		{
			return false;
		}
		targetBaseSub = currentSub;
		baseRamTargetPos = val;
		baseRamStartTime = Time.time;
		isPostBaseRamOrbit = false;
		currentState = AIState.RammingPlayerBase;
		if ((Object)(object)audioCtrl != (Object)null)
		{
			audioCtrl.PlayCloseRoar();
		}
		if ((Object)(object)undulationCtrl != (Object)null)
		{
			undulationCtrl.TriggerRoarJawAnimation(1.5f);
		}
		float num3 = CreatureConfig.BaseRamHullDamage + (float)baseRamStrikeCount * CreatureConfig.BaseRamEscalationStep;
		return true;
	}

	private void ExecuteBaseRamStep()
	{
		if (IsPlayerIgnoredByMode() || (Object)(object)targetBaseSub == (Object)null || !((Component)targetBaseSub).gameObject.activeInHierarchy || (Object)(object)Player.main == (Object)null || (Object)(object)Player.main.liveMixin == (Object)null || !Player.main.liveMixin.IsAlive() || (Object)(object)Player.main.currentSub != (Object)(object)targetBaseSub)
		{
			ResetBaseSiegeState();
			currentState = AIState.PatrolDeepWater;
			currentPatrolWaypoint = PickNewOceanicWaypoint();
			return;
		}
		baseRamTargetPos = BaseLeviathanRamTracker.FindClosestBaseImpactPoint(targetBaseSub, ((Component)Player.main).transform.position, ((Component)this).transform.position);
		if (Time.time - baseRamStartTime > 15f)
		{
			flankCenter = baseRamTargetPos;
			targetBaseSub = null;
			isPostBaseRamOrbit = true;
			nextBaseRamTime = Time.time + 8f;
			currentState = AIState.TacticalFlankArc;
			stateTimer = nextBaseRamTime;
			return;
		}
		float scaleFactor = ScaleFactor;
		float num = Vector3.Distance(((Component)this).transform.position + ((Component)this).transform.forward * (14f * scaleFactor), baseRamTargetPos);
		float num2 = Vector3.Distance(((Component)this).transform.position, baseRamTargetPos);
		if (num <= 22f * scaleFactor || num2 <= 25f * scaleFactor)
		{
			float integrityReduction = CreatureConfig.BaseRamHullDamage + (float)baseRamStrikeCount * CreatureConfig.BaseRamEscalationStep;
			BaseLeviathanRamTracker.ApplyLeviathanBaseRam(targetBaseSub, baseRamTargetPos, integrityReduction);
			baseRamStrikeCount++;
			if ((Object)(object)audioCtrl != (Object)null)
			{
				audioCtrl.PlayAttackScream();
			}
			if ((Object)(object)undulationCtrl != (Object)null)
			{
				undulationCtrl.TriggerAttackLunge(1.4f);
				undulationCtrl.TriggerBiteJawAnimation(0.95f);
			}
			if ((Object)(object)MainCameraControl.main != (Object)null)
			{
				float num3 = Mathf.Clamp(4.6f + (float)baseRamStrikeCount * 0.45f, 4.6f, 8f);
				MainCameraControl.main.ShakeCamera(num3, 1.35f, (ShakeMode)1, 1f);
			}
			Vector3 val = baseRamTargetPos;
			siegedBaseSub = targetBaseSub;
			targetBaseSub = null;
			flankCenter = val;
			isPostBaseRamOrbit = true;
			nextBaseRamTime = Time.time + Mathf.Max(4f, CreatureConfig.BaseRamInterval - 2f);
			attackCooldownEndTime = Time.time + 5f;
			currentState = AIState.TacticalFlankArc;
			stateTimer = nextBaseRamTime;
		}
	}

	private bool IsBypassingSeafloorBarrierForPrey()
	{
		if (isRetreatingFromCrater)
		{
			return false;
		}
		if (currentState == AIState.LeviathanDuel && (Object)(object)rivalLeviathanTarget != (Object)null)
		{
			return true;
		}
		if (currentState == AIState.RammingPlayerBase && (Object)(object)targetBaseSub != (Object)null)
		{
			return true;
		}
		if ((Object)(object)currentTarget == (Object)null)
		{
			return false;
		}
		if (currentState != AIState.HuntingCharge && currentState != AIState.CloseBiteThrash && currentState != AIState.StalkingBlindSpot && currentState != AIState.RoarTelegraph)
		{
			return currentState == AIState.InvestigateNoise;
		}
		return true;
	}

	private void ExecuteKinematicsAndPhysics()
	{
		float num = Mathf.Min(Time.deltaTime, 0.05f);
		if (num <= 1E-05f)
		{
			return;
		}
		if (isVoidTitan && currentState == AIState.VoidAbyssalStare && !isRetreatingFromCrater)
		{
			ExecuteVoidAbyssalStareKinematics(num);
			return;
		}
		float waterSurfaceLevel = CreatureConfig.WaterSurfaceLevel;
		float y = ((Component)this).transform.position.y;
		if (y > waterSurfaceLevel + 2.2f && !isAirborne)
		{
			isAirborne = true;
			currentState = AIState.BreachingAirborne;
			lastWaterExitTime = Time.time;
			airborneVelocity = ((Component)this).transform.forward * Mathf.Max(currentSpeed, CreatureConfig.NormalSwimSpeed);
		}
		else if (y <= waterSurfaceLevel && airborneVelocity.y <= 0f && isAirborne)
		{
			isAirborne = false;
			airborneVelocity.y *= 0.2f;
			currentSpeed = Mathf.Clamp((airborneVelocity).magnitude * 0.7f, 12f, CreatureConfig.NormalSwimSpeed);
			Vector3 val = ((Component)this).transform.forward * 0.3f + Vector3.down * 0.95f;
			smoothMoveDir = (val).normalized;
			if ((Object)(object)currentTarget != (Object)null)
			{
				flankCenter = currentTarget.transform.position + Vector3.down * 60f;
				if (flankCenter.y > -75f)
				{
					flankCenter.y = -75f;
				}
				currentState = AIState.TacticalFlankArc;
				stateTimer = Time.time + 4.5f;
			}
			else
			{
				currentState = AIState.PatrolDeepWater;
				currentPatrolWaypoint = PickNewOceanicWaypoint();
			}
		}
		if (isAirborne)
		{
			ExecuteAirborneGravityPhysics(num);
			return;
		}
		ExecuteUnderwaterSwimmingKinematics(num);
		EnforceAbsoluteTerrainSolidCollisions(num);
	}

	private void ExecuteVoidAbyssalStareKinematics(float dt)
	{
		Transform val = (((Object)(object)MainCamera.camera != (Object)null) ? ((Component)MainCamera.camera).transform : (((Object)(object)Player.main != (Object)null) ? ((Component)Player.main).transform : null));
		if ((Object)(object)val == (Object)null)
		{
			return;
		}
		Vector3 position = val.position;
		Vector3 forward = val.forward;
		if ((forward).sqrMagnitude < 0.001f)
		{
			forward = Vector3.forward;
		}
		else
		{
			(forward).Normalize();
		}
		float voidTitanStareDistance = CreatureConfig.VoidTitanStareDistance;
		Vector3 val2 = position + forward * voidTitanStareDistance;
		if (val2.y > -3.5f)
		{
			val2.y = -3.5f;
		}
		Vector3 voidEyeCenterWorldPos = GetVoidEyeCenterWorldPos();
		Vector3 val3 = voidEyeCenterWorldPos - position;
		float magnitude = (val3).magnitude;
		if (Time.time >= nextVoidStareProbeTime)
		{
			nextVoidStareProbeTime = Time.time + 0.1f;
			cachedVoidHasFloor = false;
			RaycastHit val4 = default(RaycastHit);
			if (Physics.Raycast(new Vector3(val2.x, Mathf.Min(val2.y + 45f, -1f), val2.z), Vector3.down, out val4, 120f, ObstacleLayerMask, (QueryTriggerInteraction)1) && IsActualTerrain((val4).collider))
			{
				cachedVoidHasFloor = true;
				cachedVoidFloorY = (val4).point.y;
			}
			cachedVoidEyeLOS = magnitude <= 22f || CheckLineOfSight(position, voidEyeCenterWorldPos, ((Object)(object)Player.main != (Object)null) ? ((Component)Player.main).gameObject : null);
		}
		if (cachedVoidHasFloor)
		{
			float num = Mathf.Min(cachedVoidFloorY + 7.5f, -3.5f);
			if (val2.y < num)
			{
				val2.y = num;
			}
		}
		Vector3 val5 = val2 - position;
		if ((val5).sqrMagnitude < 1f)
		{
			Vector3 val6 = default(Vector3);
			val6 = new Vector3(forward.x, 0f, forward.z);
			val5 = (((val6).sqrMagnitude > 0.01f) ? (val6).normalized : Vector3.forward);
		}
		else
		{
			(val5).Normalize();
		}
		Vector3 val7 = ((magnitude > 0.5f) ? (val3 / magnitude) : val5);
		float num2 = Vector3.Angle(forward, val7);
		bool flag = magnitude <= 22f || cachedVoidEyeLOS;
		bool flag2 = num2 <= CreatureConfig.VoidTitanStareAngleThreshold && flag;
		bool flag3 = magnitude <= 95f;
		bool flag4 = Lifepod18Manager.IsPlayerInsideLifepod18(Player.main);
		if (flag2 && flag3 && !flag4)
		{
			voidLookAwayGraceTimer = 0f;
			wasLookingAtVoidTitan = true;
			if (Time.time >= attackCooldownEndTime)
			{
				voidStareTimer += dt;
				if (voidStareTimer >= CreatureConfig.VoidTitanStareTriggerSeconds)
				{
					TriggerVoidStareAttack();
					return;
				}
			}
		}
		else if (flag4)
		{
			voidStareTimer = 0f;
		}
		else if (!flag2)
		{
			if (wasLookingAtVoidTitan)
			{
				Vector3 right = val.right;
				float num3 = Vector3.Dot(val7, right);
				voidOrbitSideSign = ((Mathf.Abs(num3) > 0.1f) ? Mathf.Sign(num3) : ((Random.value < 0.5f) ? 1f : (-1f)));
				wasLookingAtVoidTitan = false;
			}
			voidLookAwayGraceTimer += dt;
			if (voidLookAwayGraceTimer >= 0.22f)
			{
				voidStareTimer = 0f;
			}
		}
		float num4 = Mathf.Clamp(Mathf.Abs(voidTitanStareDistance - magnitude) * 1.45f, 16f, 46f);
		float num5 = Mathf.MoveTowards(magnitude, voidTitanStareDistance, num4 * dt);
		float num6 = Vector3.Angle(val7, val5);
		float num7 = (flag2 ? Mathf.Lerp(4.5f, 15f, Mathf.Clamp01(num6 / 30f)) : Mathf.Lerp(34f, 82f, Mathf.Clamp01(num6 / 95f)));
		Vector3 val9;
		if (Vector3.Dot(val7, val5) < -0.96f)
		{
			Vector3 val8 = Quaternion.AngleAxis(voidOrbitSideSign * num7 * dt, Vector3.up) * val7;
			val9 = (val8).normalized;
		}
		else
		{
			val9 = Vector3.RotateTowards(val7, val5, num7 * ((float)Math.PI / 180f) * dt, 0f);
			if ((val9).sqrMagnitude < 0.001f)
			{
				val9 = val5;
			}
			else
			{
				(val9).Normalize();
			}
		}
		Vector3 val10 = position + val9 * num5;
		Vector3 val11 = Vector3.Cross(Vector3.up, -val9);
		if ((val11).sqrMagnitude > 0.01f)
		{
			(val11).Normalize();
			val10 += val11 * (Mathf.Sin(Time.time * 0.65f) * 0.55f);
		}
		val10.y += Mathf.Sin(Time.time * 0.92f) * 0.65f;
		if (val10.y > -3.5f)
		{
			val10.y = -3.5f;
		}
		Vector3 val12 = position - val10;
		Vector2 val13 = new Vector2(val12.x, val12.z);
		float magnitude2 = (val13).magnitude;
		val12.y = Mathf.Clamp(val12.y, (0f - magnitude2) * 0.65f, magnitude2 * 0.65f);
		if ((val12).sqrMagnitude > 0.01f)
		{
			Quaternion val14 = Quaternion.LookRotation((val12).normalized, Vector3.up);
			((Component)this).transform.rotation = Quaternion.Slerp(((Component)this).transform.rotation, val14, 1f - Mathf.Exp((0f - dt) * 7.5f));
		}
		Vector3 position2 = ((Component)this).transform.position;
		Vector3 val15 = val10 - ((Component)this).transform.rotation * (VoidEyeCenterLocalOffset * ScaleFactor);
		if (val15.y > -6f)
		{
			val15.y = -6f;
		}
		float num8 = 1f - Mathf.Exp((0f - dt) * 9.5f);
		((Component)this).transform.position = Vector3.Lerp(((Component)this).transform.position, val15, num8);
		smoothMoveDir = ((Component)this).transform.forward;
		float num9 = Vector3.Distance(position2, ((Component)this).transform.position) / Mathf.Max(dt, 0.001f);
		currentSpeed = Mathf.Lerp(currentSpeed, Mathf.Clamp(num9, 8f, 40f), 1f - Mathf.Exp((0f - dt) * 5f));
		targetSpeed = currentSpeed;
		lastRecordedPos = ((Component)this).transform.position;
	}

	private void ExecuteAirborneGravityPhysics(float dt)
	{
		airborneVelocity.y -= CreatureConfig.AirborneGravity * dt;
		float num = Mathf.Clamp01(1f - CreatureConfig.AirborneAirDrag * dt);
		airborneVelocity.x *= num;
		airborneVelocity.z *= num;
		Transform transform = ((Component)this).transform;
		transform.position += airborneVelocity * dt;
		if ((airborneVelocity).sqrMagnitude > 1f)
		{
			Quaternion val = Quaternion.LookRotation((airborneVelocity).normalized, Vector3.up);
			((Component)this).transform.rotation = Quaternion.Slerp(((Component)this).transform.rotation, val, dt * 3.6f);
		}
		if ((Object)(object)currentTarget != (Object)null && (Object)(object)meleeAttack != (Object)null)
		{
			float scaleFactor = ScaleFactor;
			if (Vector3.Distance(((Component)this).transform.position + ((Component)this).transform.forward * (14f * scaleFactor), currentTarget.transform.position) <= (CreatureConfig.AttackBiteRange + 4f) * scaleFactor)
			{
				meleeAttack.TryAttack(currentTarget);
			}
		}
	}

	private void ExecuteUnderwaterSwimmingKinematics(float dt)
	{
		if (currentState == AIState.GrabbingPrey || ((Object)(object)grabber != (Object)null && grabber.IsHoldingAnyPrey))
		{
			currentSpeed = 0f;
			targetSpeed = 0f;
			Vector3 forward = ((Component)this).transform.forward;
			forward.y = Mathf.MoveTowards(forward.y, 0f, dt * 0.8f);
			if ((forward).sqrMagnitude > 0.01f)
			{
				((Component)this).transform.rotation = Quaternion.Slerp(((Component)this).transform.rotation, Quaternion.LookRotation((forward).normalized, Vector3.up), dt * 2.5f);
			}
			return;
		}
		Vector3 val4;
		Vector3 val5 = default(Vector3);
		if (isRetreatingFromCrater && (Object)(object)Player.main != (Object)null)
		{
			Vector3 val = ((Component)this).transform.position - ((Component)Player.main).transform.position;
			val.y = 0f;
			Vector3 val2 = default(Vector3);
			val2 = new Vector3(((Component)this).transform.position.x, 0f, ((Component)this).transform.position.z);
			Vector3 val3 = (((val).sqrMagnitude > 1f) ? (val).normalized : ((Component)this).transform.forward);
			if ((val2).sqrMagnitude > 1f)
			{
				val4 = val3 * 0.65f + (val2).normalized * 0.35f;
				val3 = (val4).normalized;
			}
			val5 = ((Component)this).transform.position + val3 * 120f;
			val5.y = Mathf.Min(((Component)this).transform.position.y, -75f);
			targetSpeed = CreatureConfig.PostAttackRetreatSpeed;
		}
		else if (isStuckRecovering)
		{
			val5 = ((Component)this).transform.position + stuckRecoveryDir * 50f;
			targetSpeed = CreatureConfig.NormalSwimSpeed;
		}
		else
		{
			switch (currentState)
			{
			case AIState.InvestigateNoise:
				val5 = (((Object)(object)currentTarget != (Object)null) ? (currentTarget.transform.position + Vector3.down * 18f) : currentPatrolWaypoint);
				targetSpeed = CreatureConfig.NormalSwimSpeed * 1.2f;
				break;
			case AIState.StalkingBlindSpot:
				if ((Object)(object)currentTarget != (Object)null)
				{
					Vector3 val8 = -currentTarget.transform.forward * (CreatureConfig.StalkDistance * 0.75f);
					Vector3 val9 = default(Vector3);
					val9 = new Vector3(Mathf.Cos(stalkAngle) * CreatureConfig.StalkDistance, -16f, Mathf.Sin(stalkAngle) * CreatureConfig.StalkDistance);
					val5 = currentTarget.transform.position + Vector3.Lerp(val8, val9, 0.6f);
					targetSpeed = CreatureConfig.StalkingSpeed;
				}
				else
				{
					val5 = currentPatrolWaypoint;
					targetSpeed = CreatureConfig.NormalSwimSpeed;
				}
				break;
			case AIState.RoarTelegraph:
				val5 = ((!((Object)(object)currentTarget != (Object)null)) ? (((Component)this).transform.position + ((Component)this).transform.forward * 20f) : currentTarget.transform.position);
				targetSpeed = CreatureConfig.NormalSwimSpeed * 0.35f;
				break;
			case AIState.HuntingCharge:
				if (!((Object)(object)currentTarget != (Object)null))
				{
					val5 = ((!(lastKnownTargetPos != Vector3.zero)) ? (((Component)this).transform.position + ((Component)this).transform.forward * 60f) : lastKnownTargetPos);
				}
				else
				{
					Vector3 position = currentTarget.transform.position;
					float num7 = Vector3.Distance(((Component)this).transform.position, position);
					float num8 = Mathf.Clamp(num7 / Mathf.Max(CreatureConfig.SprintChargeSpeed, 1f), 0.05f, 1f);
					Vector3 val7 = position + targetLastVelocity * (num8 * 0.75f);
					val4 = val7 - ((Component)this).transform.position;
					Vector3 normalized = (val4).normalized;
					if (Vector3.Angle(((Component)this).transform.forward, normalized) > 95f && num7 < 50f)
					{
						val4 = Vector3.Cross(Vector3.up, ((Component)this).transform.forward);
						Vector3 normalized2 = (val4).normalized;
						float num9 = ((Vector3.Dot(normalized, normalized2) >= 0f) ? 1f : (-1f));
						val5 = ((Component)this).transform.position + ((Component)this).transform.forward * 40f + normalized2 * (num9 * 40f);
					}
					else
					{
						val5 = val7;
					}
				}
				targetSpeed = CreatureConfig.SprintChargeSpeed;
				break;
			case AIState.CloseBiteThrash:
				val5 = ((!((Object)(object)currentTarget != (Object)null)) ? (((Component)this).transform.position + ((Component)this).transform.forward * 12f) : currentTarget.transform.position);
				targetSpeed = CreatureConfig.NormalSwimSpeed * 0.5f;
				break;
			case AIState.PostAttackRetreat:
			{
				Vector3 val6 = (((Object)(object)currentTarget != (Object)null) ? currentTarget.transform.position : lastAttackedTargetPos);
				if (Vector3.Distance(((Component)this).transform.position, val6) < CreatureConfig.PostAttackDisengageDistance)
				{
					if (Vector3.Distance(((Component)this).transform.position, retreatWaypoint) < 35f || retreatWaypoint == Vector3.zero)
					{
						retreatWaypoint = CalculateSafeRetreatWaypoint(val6, CreatureConfig.PostAttackDisengageDistance);
					}
					val5 = retreatWaypoint;
					targetSpeed = CreatureConfig.PostAttackRetreatSpeed;
				}
				else
				{
					float num2 = Time.time * 0.8f;
					val5 = new Vector3(val6.x + Mathf.Cos(num2) * (CreatureConfig.PostAttackDisengageDistance + 25f), Mathf.Min(((Component)this).transform.position.y, -75f), val6.z + Mathf.Sin(num2) * (CreatureConfig.PostAttackDisengageDistance + 25f));
					targetSpeed = CreatureConfig.FlankOrbitSpeed;
				}
				break;
			}
			case AIState.TacticalFlankArc:
				if (isPostBaseRamOrbit && (Object)(object)siegedBaseSub != (Object)null)
				{
					float num3 = Time.time * 0.65f;
					float num4 = Mathf.Min(flankCenter.y + 4f, -10f);
					val5 = new Vector3(flankCenter.x + Mathf.Cos(num3) * 72f, num4 + Mathf.Sin(num3 * 0.7f) * 8f, flankCenter.z + Mathf.Sin(num3) * 72f);
					targetSpeed = CreatureConfig.FlankOrbitSpeed;
				}
				else
				{
					float num5 = Time.time * 1.05f;
					float num6 = Mathf.Min(flankCenter.y, -75f);
					val5 = new Vector3(flankCenter.x + Mathf.Cos(num5) * 65f, num6 + Mathf.Sin(num5 * 0.5f) * 10f, flankCenter.z + Mathf.Sin(num5) * 65f);
					targetSpeed = CreatureConfig.FlankOrbitSpeed;
				}
				break;
			case AIState.LeviathanDuel:
				val5 = (((Object)(object)rivalLeviathanTarget != (Object)null) ? rivalLeviathanTarget.transform.position : currentPatrolWaypoint);
				targetSpeed = (isVoidTitan ? 48f : CreatureConfig.SprintChargeSpeed);
				break;
			case AIState.RammingPlayerBase:
				val5 = (((Object)(object)targetBaseSub != (Object)null) ? baseRamTargetPos : currentPatrolWaypoint);
				targetSpeed = CreatureConfig.SprintChargeSpeed * 0.92f;
				break;
			default:
			{
				float num = (isVoidTitan ? 55f : 35f);
				if (Vector3.Distance(((Component)this).transform.position, currentPatrolWaypoint) < num || Time.time >= waypointChangeTime)
				{
					currentPatrolWaypoint = PickNewOceanicWaypoint();
				}
				val5 = currentPatrolWaypoint;
				targetSpeed = (isVoidTitan ? 23f : CreatureConfig.NormalSwimSpeed);
				break;
			}
			}
		}
		bool flag = currentState == AIState.HuntingCharge || currentState == AIState.CloseBiteThrash || currentState == AIState.LeviathanDuel || currentState == AIState.RammingPlayerBase;
		GameObject val10 = ((currentState == AIState.LeviathanDuel) ? rivalLeviathanTarget : ((currentState == AIState.RammingPlayerBase && (Object)(object)targetBaseSub != (Object)null) ? ((Component)targetBaseSub).gameObject : currentTarget));
		bool flag2 = isVoidTitan && isNaturalSpawn && !isRetreatingFromCrater && (Object)(object)Player.main != (Object)null && WorldLeviathanSpawner.IsPlayerInDeadZone() && ((Component)Player.main).transform.position.y > CreatureConfig.SurfaceCeilingDepth;
		bool flag3 = (flag && (Object)(object)val10 != (Object)null && val10.transform.position.y > CreatureConfig.SurfaceCeilingDepth) || (flag2 && (flag || currentState == AIState.StalkingBlindSpot));
		bool flag4 = flag && (Object)(object)val10 != (Object)null && val10.transform.position.y < ((Component)this).transform.position.y - 3f;
		float scaleFactor = ScaleFactor;
		int num10;
		if (!isVoidTitan && currentState == AIState.PatrolDeepWater && (Object)(object)Player.main != (Object)null)
		{
			val4 = ((Component)this).transform.position - ((Component)Player.main).transform.position;
			num10 = (((val4).sqrMagnitude > 67600f) ? 1 : 0);
		}
		else
		{
			num10 = 0;
		}
		bool flag5 = (byte)num10 != 0;
		if (Time.time >= nextSeafloorProbeTime)
		{
			nextSeafloorProbeTime = Time.time + (flag5 ? 0.3f : 0.14f);
			float num11 = -9999f;
			bool flag6 = false;
			Vector3 forward2 = ((Component)this).transform.forward;
			forward2.y = 0f;
			if ((forward2).sqrMagnitude < 0.01f)
			{
				forward2 = Vector3.forward;
			}
			else
			{
				(forward2).Normalize();
			}
			RaycastHit val12 = default(RaycastHit);
			for (int i = 0; i < seafloorProbeForwardOffsets.Length; i++)
			{
				Vector3 val11 = ((Component)this).transform.position + forward2 * (seafloorProbeForwardOffsets[i] * scaleFactor) + Vector3.up * 8f;
				if (val11.y > -2f)
				{
					val11.y = -2f;
				}
				if (Physics.Raycast(val11, Vector3.down, out val12, 260f, ObstacleLayerMask, (QueryTriggerInteraction)1) && IsActualTerrain((val12).collider) && !((Component)(val12).collider).transform.IsChildOf(((Component)this).transform))
				{
					float y = (val12).point.y;
					if (!flag6 || y > num11)
					{
						num11 = y;
						flag6 = true;
					}
				}
			}
			if (flag6)
			{
				cachedSeafloorY = num11;
				cachedSeafloorAltitude = ((Component)this).transform.position.y - cachedSeafloorY;
				hasCachedSeafloor = true;
			}
			else
			{
				cachedSeafloorAltitude = 999f;
				cachedSeafloorY = -9999f;
				hasCachedSeafloor = false;
			}
			float num12 = 0f;
			bool flag7 = false;
			RaycastHit val13 = default(RaycastHit);
			if (Physics.Raycast(((Component)this).transform.position + forward2 * (14f * scaleFactor), Vector3.up, out val13, 120f, ObstacleLayerMask, (QueryTriggerInteraction)1) && IsActualTerrain((val13).collider) && !((Component)(val13).collider).transform.IsChildOf(((Component)this).transform))
			{
				num12 = (val13).point.y;
				flag7 = true;
			}
			hasCachedCeiling = flag7;
			cachedCeilingY = (flag7 ? num12 : 0f);
		}
		float num13 = (hasCachedSeafloor ? (((Component)this).transform.position.y - cachedSeafloorY) : 999f);
		float num14 = cachedSeafloorY;
		bool flag8 = IsBypassingSeafloorBarrierForPrey();
		float num15 = (hasCachedSeafloor ? Mathf.Max(0f, 0f - num14) : 999f);
		float num16 = (flag8 ? 0f : Mathf.Min(CreatureConfig.MinSeafloorClearance * scaleFactor, Mathf.Max(4f, num15 * 0.4f)));
		float num17 = (hasCachedSeafloor ? (num14 + num16) : (-9999f));
		float num18 = CreatureConfig.SurfaceCeilingDepth;
		if (flag3 || flag8)
		{
			num18 = ((!isVoidTitan) ? (-2.2f) : (flag ? (-8f) : (-25f)));
		}
		else if (flag2)
		{
			num18 = -30f;
		}
		else if (isPostBaseRamOrbit && (Object)(object)siegedBaseSub != (Object)null)
		{
			num18 = Mathf.Max(num18, Mathf.Min(flankCenter.y + 10f, -6f));
		}
		if (!flag8 && hasCachedSeafloor && num17 > num18 - 12f)
		{
			num18 = Mathf.Clamp(num17 + 8f, num18, -3.5f);
		}
		if (hasCachedCeiling)
		{
			num18 = Mathf.Min(num18, cachedCeilingY - 14f * scaleFactor);
		}
		num18 = Mathf.Min(num18, -2f);
		if (val5.y > num18)
		{
			val5.y = num18;
		}
		if (!flag8 && hasCachedSeafloor)
		{
			float num19 = num16 + Mathf.Min(6f, num15 * 0.12f);
			float num20 = Mathf.Min(num14 + num19, num18);
			if (hasCachedCeiling && num20 > num18)
			{
				num20 = (num14 + cachedCeilingY) * 0.5f;
			}
			if (val5.y < num20)
			{
				val5.y = num20;
			}
		}
		val4 = val5 - ((Component)this).transform.position;
		Vector3 val14 = (val4).normalized;
		if ((val14).sqrMagnitude < 0.001f)
		{
			val14 = ((Component)this).transform.forward;
		}
		Vector3 val15 = Calculate3DObstacleAvoidanceVector();
		if (!flag8 && hasCachedSeafloor && num15 > 22f)
		{
			float num21 = num16 + 22f;
			if (num13 < num21)
			{
				float num22 = Mathf.Clamp01((num21 - num13) / 22f);
				val15 += Vector3.up * (num22 * num22 * 1.45f);
			}
		}
		if (hasCachedCeiling && cachedCeilingY - ((Component)this).transform.position.y < 26f * scaleFactor)
		{
			float num23 = Mathf.Clamp01((26f * scaleFactor - (cachedCeilingY - ((Component)this).transform.position.y)) / (26f * scaleFactor));
			val15 += Vector3.down * (num23 * num23 * 1.1f);
		}
		float num24 = 1f - Mathf.Exp((0f - dt) * 3.8f);
		smoothAvoidance = Vector3.Lerp(smoothAvoidance, val15, num24);
		Vector3 val16;
		if ((smoothAvoidance).sqrMagnitude > 0.0004f)
		{
			float num25 = CreatureConfig.AvoidanceTurnWeight;
			if (flag8 && (Object)(object)val10 != (Object)null && Vector3.Distance(((Component)this).transform.position, val10.transform.position) < 55f * scaleFactor)
			{
				num25 *= 0.35f;
			}
			val16 = Vector3.Normalize(val14 + smoothAvoidance * num25);
		}
		else
		{
			val16 = val14;
		}
		float num26 = ((currentState == AIState.HuntingCharge || currentState == AIState.LeviathanDuel || currentState == AIState.RammingPlayerBase) ? CreatureConfig.MaxClimbPitchAngle : 32f);
		float num27 = (flag8 ? 48f : CreatureConfig.MaxDivePitchAngle);
		float num28 = Mathf.Sin(num26 * ((float)Math.PI / 180f));
		float num29 = Mathf.Sin(num27 * ((float)Math.PI / 180f));
		val16.y = Mathf.Clamp(val16.y, 0f - num29, num28);
		if (flag4 && (Object)(object)val10 != (Object)null)
		{
			float num30 = ((Component)this).transform.position.y - val10.transform.position.y;
			float num31 = Vector2.Distance(new Vector2(((Component)this).transform.position.x, ((Component)this).transform.position.z), new Vector2(val10.transform.position.x, val10.transform.position.z));
			float num32 = Mathf.Clamp(num30 / Mathf.Max(num31 + 5f, 8f), 0.12f, num29);
			if (val16.y > 0f - num32)
			{
				val16.y = 0f - num32;
			}
		}
		if (!flag8 && currentState != AIState.HuntingCharge && currentState != AIState.CloseBiteThrash && currentState != AIState.LeviathanDuel && currentState != AIState.RammingPlayerBase && (!hasCachedSeafloor || num13 >= num16 + 6f))
		{
			val16.y = Mathf.Lerp(val16.y, 0f, 1f - Mathf.Exp((0f - dt) * CreatureConfig.PitchLevelRate));
		}
		bool flag9 = !hasCachedSeafloor || ((Component)this).transform.position.y > num17 + 22f;
		float num33 = num18 - 14f;
		float num34 = num28;
		if (!flag3 && !flag8 && ((Component)this).transform.position.y > num33)
		{
			float num35 = Mathf.Clamp01((((Component)this).transform.position.y - num33) / 14f);
			float num36 = (flag9 ? (-0.22f) : (-0.02f));
			num34 = Mathf.Lerp(num28, num36, num35);
		}
		Vector3 val17 = ((Component)this).transform.position + ((Component)this).transform.forward * (14f * scaleFactor);
		if (((Component)this).transform.position.y > -6.5f || val17.y > -2.5f)
		{
			float num37 = Mathf.Clamp01((Mathf.Max(((Component)this).transform.position.y, val17.y - 3.5f) - -6.5f) / 4.5f);
			float num38 = Mathf.Lerp(num28, -0.18f, num37);
			num34 = Mathf.Min(num34, num38);
		}
		float num39 = 0f - num29;
		if (!flag8 && hasCachedSeafloor && ((Component)this).transform.position.y < -4f)
		{
			float num40 = Mathf.Min(20f, Mathf.Max(6f, num15 * 0.35f));
			if (num13 < num16 + num40)
			{
				if (num13 >= num16)
				{
					float num41 = Mathf.Clamp01((num16 + num40 - num13) / num40);
					num39 = Mathf.Lerp(0f - num29, 0.02f, num41);
				}
				else
				{
					float num42 = Mathf.Clamp01((num16 - num13) / Mathf.Max(num16, 1f));
					num39 = Mathf.Lerp(0.05f, 0.32f, num42);
				}
			}
		}
		if (num39 > num34)
		{
			if (((Component)this).transform.position.y > -5f)
			{
				num39 = Mathf.Min(num39, 0f);
				num34 = Mathf.Max(num34, 0f);
			}
			else
			{
				num34 = Mathf.Min(num28, num39 + 0.12f);
			}
		}
		val16.y = Mathf.Clamp(val16.y, num39, num34);
		(val16).Normalize();
		float num43 = ((currentState == AIState.HuntingCharge || currentState == AIState.LeviathanDuel || currentState == AIState.RammingPlayerBase) ? 2.5f : ((currentState == AIState.PostAttackRetreat) ? 1.9f : 1.35f));
		smoothMoveDir = Vector3.RotateTowards(smoothMoveDir, val16, num43 * dt, 0f);
		if ((smoothMoveDir).sqrMagnitude < 0.001f)
		{
			smoothMoveDir = ((Component)this).transform.forward;
		}
		smoothMoveDir.y = Mathf.Clamp(smoothMoveDir.y, num39, num34);
		(smoothMoveDir).Normalize();
		Quaternion val18 = Quaternion.LookRotation(smoothMoveDir, Vector3.up);
		float num44 = ((currentState == AIState.HuntingCharge || currentState == AIState.PostAttackRetreat || currentState == AIState.LeviathanDuel || currentState == AIState.RammingPlayerBase) ? 3.5f : 2.1f);
		float num45 = 1f - Mathf.Exp((0f - dt) * num44);
		((Component)this).transform.rotation = Quaternion.Slerp(((Component)this).transform.rotation, val18, num45);
		float num46 = currentSpeed * dt;
		Vector3 val19 = ((Component)this).transform.forward * num46;
		if (Time.time >= nextForwardSweepTime)
		{
			float num47 = (flag5 ? 0.15f : 0.033f);
			nextForwardSweepTime = Time.time + num47;
			Vector3 position2 = ((Component)this).transform.position;
			Vector3 forward3 = ((Component)this).transform.forward;
			sweepOriginsBuffer[0] = position2 + forward3 * (16f * scaleFactor);
			sweepOriginsBuffer[1] = position2 + forward3 * (6f * scaleFactor);
			sweepOriginsBuffer[2] = position2 - forward3 * (4f * scaleFactor) + Vector3.down * (2f * scaleFactor);
			sweepOriginsBuffer[3] = position2 - forward3 * (18f * scaleFactor) + Vector3.down * (3f * scaleFactor);
			float num48 = (flag8 ? 0.55f : 1f);
			float num49 = scaleFactor * num48;
			sweepRadiiBuffer[0] = 5.2f * num49;
			sweepRadiiBuffer[1] = 6.2f * num49;
			sweepRadiiBuffer[2] = 6.8f * num49;
			sweepRadiiBuffer[3] = 7.8f * num49;
			float num50 = Mathf.Max(num46, currentSpeed * num47) + 2.5f;
			cachedSweepHitWall = false;
			cachedSweepHitDistance = num50;
			RaycastHit val20 = default(RaycastHit);
			for (int j = 0; j < 4; j++)
			{
				if (Physics.SphereCast(sweepOriginsBuffer[j], sweepRadiiBuffer[j], forward3, out val20, num50, ObstacleLayerMask, (QueryTriggerInteraction)1) && IsActualTerrain((val20).collider) && !((Object)(object)((Component)(val20).collider).gameObject == (Object)(object)((Component)this).gameObject) && !((Component)(val20).collider).transform.IsChildOf(((Component)this).transform) && (!flag8 || !((val20).normal.y > 0.45f)))
				{
					cachedSweepHitWall = true;
					if ((val20).distance < cachedSweepHitDistance)
					{
						cachedSweepHitDistance = (val20).distance;
						cachedSweepWallNormal = (val20).normal;
					}
				}
			}
		}
		else if (cachedSweepHitWall)
		{
			cachedSweepHitDistance = Mathf.Max(0f, cachedSweepHitDistance - num46);
		}
		if (cachedSweepHitWall && cachedSweepHitDistance < num46 + 1.5f)
		{
			float num51 = Mathf.Min(num46, Mathf.Max(0f, cachedSweepHitDistance - 0.5f));
			Vector3 val21 = ((Component)this).transform.forward * num51;
			float num52 = Mathf.Max(0f, num46 - num51);
			Vector3 val22 = Vector3.ProjectOnPlane(((Component)this).transform.forward, cachedSweepWallNormal);
			if (!flag8 && cachedSweepWallNormal.y > 0.25f)
			{
				val22 += Vector3.up * 0.25f;
			}
			if ((val22).sqrMagnitude > 0.001f)
			{
				(val22).Normalize();
				val19 = val21 + val22 * (num52 * 0.85f);
			}
			else
			{
				val19 = val21 + Vector3.up * (num52 * 0.25f);
			}
		}
		float num53 = -1.2f;
		if (((Component)this).transform.position.y + val19.y > num53)
		{
			val19.y = Mathf.Min(val19.y, num53 - ((Component)this).transform.position.y);
		}
		float num54 = ((currentState == AIState.HuntingCharge || currentState == AIState.PostAttackRetreat || currentState == AIState.LeviathanDuel || currentState == AIState.RammingPlayerBase) ? 10f : 4f);
		currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, dt * num54);
		Transform transform = ((Component)this).transform;
		transform.position += val19;
	}

	private Vector3 PickNewOceanicWaypoint()
	{
		waypointChangeTime = Time.time + Random.Range(25f, 45f);
		float num = Random.Range(0f, (float)Math.PI * 2f);
		float num2 = (isVoidTitan ? Random.Range(120f, 240f) : Random.Range(70f, 160f));
		Vector3 val = ((territoryOrigin != Vector3.zero) ? territoryOrigin : ((Component)this).transform.position);
		if (territoryOrigin == Vector3.zero)
		{
			territoryOrigin = ((Component)this).transform.position;
		}
		Vector3 val2 = default(Vector3);
		val2 = new Vector3(val.x + Mathf.Cos(num) * num2, val.y, val.z + Mathf.Sin(num) * num2);
		float y = val.y;
		float num3 = CreatureConfig.SurfaceCeilingDepth - 8f;
		float num4 = (isVoidTitan ? (-7500f) : (-1700f));
		float num5 = Mathf.Min(val.y + 55f, -5f);
		bool flag = false;
		float num6 = -9999f;
		RaycastHit val3 = default(RaycastHit);
		if (Physics.Raycast(new Vector3(val2.x, num5, val2.z), Vector3.down, out val3, 280f, ObstacleLayerMask, (QueryTriggerInteraction)1) && IsActualTerrain((val3).collider))
		{
			flag = true;
			num6 = (val3).point.y;
		}
		float num7 = num3;
		RaycastHit val4 = default(RaycastHit);
		if (Physics.Raycast(new Vector3(val2.x, val.y, val2.z), Vector3.up, out val4, 160f, ObstacleLayerMask, (QueryTriggerInteraction)1) && IsActualTerrain((val4).collider))
		{
			num7 = Mathf.Min(num7, (val4).point.y - 16f);
		}
		if (flag)
		{
			float num8 = num6 + CreatureConfig.MinSeafloorClearance + 12f;
			if (num8 < num7)
			{
				float num9 = Mathf.Min(num7, val.y + 35f);
				if (num9 <= num8)
				{
					num9 = num7;
				}
				float num10 = Random.Range(0.15f, 0.7f);
				y = Mathf.Lerp(num8, num9, num10);
			}
			else
			{
				y = Mathf.Min(num6 + CreatureConfig.MinSeafloorClearance + 8f, num7);
			}
		}
		else
		{
			y = Mathf.Clamp(val.y + Random.Range(-25f, 15f), num4, num7);
		}
		return new Vector3(val2.x, y, val2.z);
	}

	private void EnforceAbsoluteTerrainSolidCollisions(float dt)
	{
		if (isAirborne)
		{
			return;
		}
		bool flag = IsBypassingSeafloorBarrierForPrey();
		if (Time.time >= nextSolidCollisionProbeTime)
		{
			int num;
			if (!isVoidTitan && (Object)(object)Player.main != (Object)null)
			{
				Vector3 val = ((Component)this).transform.position - ((Component)Player.main).transform.position;
				num = (((val).sqrMagnitude > 48400f) ? 1 : 0);
			}
			else
			{
				num = 0;
			}
			bool flag2 = (byte)num != 0;
			nextSolidCollisionProbeTime = Time.time + (flag2 ? 0.16f : 0.05f);
			Vector3 forward = ((Component)this).transform.forward;
			Vector3 right = ((Component)this).transform.right;
			Vector3 position = ((Component)this).transform.position;
			float scaleFactor = ScaleFactor;
			float num2 = 0f;
			Vector3 val2 = Vector3.zero;
			RaycastHit val4 = default(RaycastHit);
			RaycastHit val5 = default(RaycastHit);
			for (int i = 0; i < BodySegments.Length; i++)
			{
				Vector3 val3 = position + forward * (BodySegments[i].localZ * scaleFactor) + right * (BodySegments[i].localX * scaleFactor);
				float num3 = BodySegments[i].radius * scaleFactor;
				if (!flag)
				{
					float num4 = num3 + 1.5f + 3f;
					if (Physics.Raycast(val3 + Vector3.up * 1.5f, Vector3.down, out val4, num4, ObstacleLayerMask, (QueryTriggerInteraction)1) && IsActualTerrain((val4).collider))
					{
						float num5 = num3 + 1.5f;
						if ((val4).distance < num5)
						{
							float num6 = num5 - (val4).distance;
							if (num6 > num2)
							{
								num2 = num6;
							}
						}
					}
				}
				float num7 = num3 + 2.5f;
				if (Physics.Raycast(val3, right, out val5, num7, ObstacleLayerMask, (QueryTriggerInteraction)1) && IsActualTerrain((val5).collider))
				{
					float num8 = num7 - (val5).distance;
					if (num8 > 0f)
					{
						val2 -= right * num8;
					}
				}
				if (Physics.Raycast(val3, -right, out val5, num7, ObstacleLayerMask, (QueryTriggerInteraction)1) && IsActualTerrain((val5).collider))
				{
					float num9 = num7 - (val5).distance;
					if (num9 > 0f)
					{
						val2 += right * num9;
					}
				}
			}
			cachedMaxPenetrationLift = num2;
			cachedLateralPush = val2;
		}
		float num10 = cachedMaxPenetrationLift;
		Vector3 val6 = cachedLateralPush;
		if (!flag)
		{
			float num11 = ((num10 > 0.02f) ? Mathf.Clamp(num10 * 3f, 3f, 14f) : 0f);
			smoothedVerticalLiftRate = Mathf.Lerp(smoothedVerticalLiftRate, num11, 1f - Mathf.Exp((0f - dt) * 8f));
			if (smoothedVerticalLiftRate > 0.05f && ((Component)this).transform.position.y < -2.2f)
			{
				float num12 = Mathf.Min((num10 > 0.01f) ? num10 : (smoothedVerticalLiftRate * dt), smoothedVerticalLiftRate * dt);
				float num13 = Mathf.Max(0f, -2.2f - ((Component)this).transform.position.y);
				num12 = Mathf.Min(num12, num13);
				if (num12 > 0.001f)
				{
					Transform transform = ((Component)this).transform;
					transform.position += Vector3.up * num12;
					cachedMaxPenetrationLift = Mathf.Max(0f, cachedMaxPenetrationLift - num12);
					if (((Component)this).transform.position.y < -6f && smoothMoveDir.y < 0.16f)
					{
						smoothMoveDir.y = Mathf.MoveTowards(smoothMoveDir.y, 0.24f, dt * 2.5f);
						(smoothMoveDir).Normalize();
					}
				}
			}
		}
		else
		{
			smoothedVerticalLiftRate = 0f;
			cachedMaxPenetrationLift = 0f;
		}
		if ((val6).sqrMagnitude > 0.04f)
		{
			float num14 = dt * 6f;
			Vector3 val7 = Vector3.ClampMagnitude(val6 * (dt * 2.2f), num14);
			Transform transform2 = ((Component)this).transform;
			transform2.position += val7;
		}
	}

	private Vector3 Calculate3DObstacleAvoidanceVector()
	{
		if (Time.time < nextAvoidanceProbeTime)
		{
			return cachedRawAvoidance;
		}
		Vector3 val;
		int num;
		if (!isVoidTitan && currentState == AIState.PatrolDeepWater && (Object)(object)Player.main != (Object)null)
		{
			val = ((Component)this).transform.position - ((Component)Player.main).transform.position;
			num = (((val).sqrMagnitude > 67600f) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag = (byte)num != 0;
		nextAvoidanceProbeTime = Time.time + (flag ? 0.25f : 0.08f);
		float scaleFactor = ScaleFactor;
		Vector3 forward = ((Component)this).transform.forward;
		Vector3 up = Vector3.up;
		Vector3 right = ((Component)this).transform.right;
		Vector3 origin = ((Component)this).transform.position + forward * (16f * scaleFactor);
		Vector3 origin2 = ((Component)this).transform.position - forward * (10f * scaleFactor);
		Vector3 val2 = Vector3.zero;
		int num2 = 0;
		feelerBuffer[0] = new FeelerRay(origin, forward, CreatureConfig.ObstacleRaycastDistance * scaleFactor, 3.5f);
		FeelerRay[] array = feelerBuffer;
		val = forward - right * 0.4f;
		array[1] = new FeelerRay(origin, (val).normalized, CreatureConfig.SideWhiskerDistance * scaleFactor, 2.8f);
		FeelerRay[] array2 = feelerBuffer;
		val = forward + right * 0.4f;
		array2[2] = new FeelerRay(origin, (val).normalized, CreatureConfig.SideWhiskerDistance * scaleFactor, 2.8f);
		FeelerRay[] array3 = feelerBuffer;
		val = forward - right * 0.85f;
		array3[3] = new FeelerRay(origin, (val).normalized, 55f * scaleFactor, 2.2f);
		FeelerRay[] array4 = feelerBuffer;
		val = forward + right * 0.85f;
		array4[4] = new FeelerRay(origin, (val).normalized, 55f * scaleFactor, 2.2f);
		FeelerRay[] array5 = feelerBuffer;
		val = forward - up * 0.35f;
		array5[5] = new FeelerRay(origin, (val).normalized, 60f * scaleFactor, 2f);
		FeelerRay[] array6 = feelerBuffer;
		val = forward + up * 0.35f;
		array6[6] = new FeelerRay(origin, (val).normalized, 60f * scaleFactor, 1.8f);
		feelerBuffer[7] = new FeelerRay(origin2, -right, 38f * scaleFactor, 2.4f);
		feelerBuffer[8] = new FeelerRay(origin2, right, 38f * scaleFactor, 2.4f);
		FeelerRay[] array7 = feelerBuffer;
		val = forward - right * 0.5f;
		array7[9] = new FeelerRay(origin2, (val).normalized, 45f * scaleFactor, 2f);
		FeelerRay[] array8 = feelerBuffer;
		val = forward + right * 0.5f;
		array8[10] = new FeelerRay(origin2, (val).normalized, 45f * scaleFactor, 2f);
		bool flag2 = IsBypassingSeafloorBarrierForPrey();
		RaycastHit val3 = default(RaycastHit);
		for (int i = 0; i < 11; i++)
		{
			if (!Physics.Raycast(feelerBuffer[i].origin, feelerBuffer[i].dir, out val3, feelerBuffer[i].dist, ObstacleLayerMask, (QueryTriggerInteraction)1) || !IsActualTerrain((val3).collider) || (Object)(object)((Component)(val3).collider).gameObject == (Object)(object)((Component)this).gameObject || ((Component)(val3).collider).transform.IsChildOf(((Component)this).transform))
			{
				continue;
			}
			float num3 = 1f - Mathf.Clamp01((val3).distance / feelerBuffer[i].dist);
			float num4 = num3 * num3 * num3;
			if (num4 < 0.01f)
			{
				continue;
			}
			if ((val3).normal.y > 0.45f)
			{
				if (!flag2)
				{
					Vector3 val4 = val2;
					val = Vector3.up * 1.4f + (val3).normal * 0.6f;
					val2 = val4 + (val).normalized * (num4 * feelerBuffer[i].weight * 1.2f);
					num2++;
				}
				continue;
			}
			val = (val3).point - feelerBuffer[i].origin;
			Vector3 normalized = (val).normalized;
			float num5 = Vector3.Dot(right, normalized);
			Vector3 normalized2;
			if (Mathf.Abs(num5) > 0.18f)
			{
				val = right * (preferredAvoidSign = ((num5 > 0f) ? (-1f) : 1f)) * 1.4f + (val3).normal * 1f;
				normalized2 = (val).normalized;
			}
			else
			{
				Vector3 val5 = Vector3.ProjectOnPlane((val3).normal, up);
				if ((val5).sqrMagnitude > 0.15f)
				{
					float num6 = Vector3.Dot(right, (val5).normalized);
					if (Mathf.Abs(num6) > 0.15f)
					{
						preferredAvoidSign = Mathf.Sign(num6);
					}
					val = (val5).normalized * 1.2f + right * (preferredAvoidSign * 0.6f);
					normalized2 = (val).normalized;
				}
				else
				{
					val = right * preferredAvoidSign * 1.4f + (val3).normal * 0.6f;
					normalized2 = (val).normalized;
				}
			}
			val2 += normalized2 * (num4 * feelerBuffer[i].weight * 0.85f);
			num2++;
		}
		bool flag3 = isVoidTitan && isNaturalSpawn && !isRetreatingFromCrater && (Object)(object)Player.main != (Object)null && WorldLeviathanSpawner.IsPlayerInDeadZone() && ((Component)Player.main).transform.position.y > CreatureConfig.SurfaceCeilingDepth;
		bool num7 = ((currentState == AIState.HuntingCharge || currentState == AIState.CloseBiteThrash) && (Object)(object)currentTarget != (Object)null && currentTarget.transform.position.y > CreatureConfig.SurfaceCeilingDepth) || (flag3 && (currentState == AIState.HuntingCharge || currentState == AIState.CloseBiteThrash || currentState == AIState.StalkingBlindSpot));
		bool flag4 = !hasCachedSeafloor || ((Component)this).transform.position.y > cachedSeafloorY + CreatureConfig.MinSeafloorClearance + 26f;
		if (!num7 && flag4)
		{
			float num8 = (flag3 ? (-30f) : CreatureConfig.SurfaceCeilingDepth) - 14f;
			if (!isAirborne && ((Component)this).transform.position.y > num8)
			{
				float num9 = Mathf.Clamp01((((Component)this).transform.position.y - num8) / 14f);
				float num10 = num9 * num9 * 0.9f;
				val2 += Vector3.down * num10;
				num2++;
			}
		}
		cachedRawAvoidance = ((num2 > 0) ? Vector3.ClampMagnitude(val2, 1f) : Vector3.zero);
		return cachedRawAvoidance;
	}

	private void UpdateStuckDetector()
	{
		if (isVoidTitan && currentState == AIState.VoidAbyssalStare)
		{
			isStuckRecovering = false;
			lastRecordedPos = ((Component)this).transform.position;
		}
		else if (isStuckRecovering)
		{
			if (Time.time >= stuckRecoveryEndTime)
			{
				isStuckRecovering = false;
				currentPatrolWaypoint = PickNewOceanicWaypoint();
			}
		}
		else
		{
			if (!(Time.time >= stuckCheckTimer))
			{
				return;
			}
			stuckCheckTimer = Time.time + 2f;
			float num = Vector3.Distance(((Component)this).transform.position, lastRecordedPos);
			if (targetSpeed > 10f && num < 3f && !isAirborne)
			{
				isStuckRecovering = true;
				stuckRecoveryEndTime = Time.time + 2.8f;
				float num2 = ((Random.value > 0.5f) ? 110f : (-110f));
				Vector3 val = Quaternion.Euler(0f, num2, 0f) * ((Component)this).transform.forward;
				val.y = 0f;
				if ((val).sqrMagnitude < 0.01f)
				{
					val = Vector3.forward;
				}
				Vector3 val2 = (val).normalized + Vector3.up * Random.Range(0.15f, 0.35f);
				stuckRecoveryDir = (val2).normalized;
			}
			lastRecordedPos = ((Component)this).transform.position;
		}
	}
}
