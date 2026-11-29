using System;
using ECCLibrary.Data;
using ECCLibrary.Mono;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ECCLibrary;

/// <summary>
/// Utility methods to help with constructing a creature prefab.
/// </summary>
/// <summary>
/// Utilities related to creating a creature prefab object.
/// </summary>
public static class CreaturePrefabUtils
{
	private static AnimationCurve maxRangeMultiplierCurve = new AnimationCurve((Keyframe[])(object)new Keyframe[3]
	{
		new Keyframe(0f, 1f, 0f, 0f, 0.333f, 0.333f),
		new Keyframe(0.5f, 0.5f, 0f, 0f, 0.333f, 0.333f),
		new Keyframe(1f, 1f, 0f, 0f, 0.333f, 0.333f)
	});

	private static AnimationCurve distanceAggressionMultiplierCurve = new AnimationCurve((Keyframe[])(object)new Keyframe[2]
	{
		new Keyframe(0f, 1f, 0f, 0f, 0.333f, 0.333f),
		new Keyframe(1f, 0f, -3f, -3f, 0.333f, 0.333f)
	});

	/// <summary>
	/// Makes a given GameObject scannable with the Scanner Room by adding the <see cref="T:ResourceTracker" /> component.
	/// </summary>
	/// <param name="gameObject"></param>
	/// <param name="updatePositionPeriodically">Whether to automatically update the position of this ResourceTracker or not (should always be true for creatures).</param>
	public static void MakeObjectScannerRoomScannable(GameObject gameObject, bool updatePositionPeriodically)
	{
		ResourceTracker val = gameObject.AddComponent<ResourceTracker>();
		val.prefabIdentifier = gameObject.GetComponent<PrefabIdentifier>();
		val.rb = gameObject.GetComponent<Rigidbody>();
		if (updatePositionPeriodically)
		{
			gameObject.AddComponent<ResourceTrackerUpdater>();
		}
	}

	/// <summary>
	/// Multiplies incoming damage of the given DamageType <paramref name="type" /> by <paramref name="multiplier" />.
	/// </summary>
	public static DamageModifier AddDamageModifier(GameObject creature, DamageType type, float multiplier)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		DamageModifier val = creature.AddComponent<DamageModifier>();
		val.damageType = type;
		val.multiplier = multiplier;
		return val;
	}

	/// <summary>
	/// Adds the <see cref="T:VFXFabricating" /> component onto a prefab to set up a model for when it is crafted in the Fabricator.
	/// This utility attempts to automatically determine settings when <paramref name="data" /> is null.
	/// </summary>
	public static VFXFabricating AddVFXFabricating(GameObject creature, VFXFabricatingData data)
	{
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = creature;
		if (data != null && !string.IsNullOrEmpty(data.pathToModel))
		{
			val = ((Component)creature.transform.Find(data.pathToModel)).gameObject;
		}
		VFXFabricating val2 = val.AddComponent<VFXFabricating>();
		if (data == null)
		{
			Renderer componentInChildren = val.GetComponentInChildren<Renderer>();
			val2.scaleFactor = val.transform.localScale.x;
			val2.eulerOffset = val.transform.localEulerAngles;
			Bounds bounds = componentInChildren.bounds;
			val2.posOffset = new Vector3(0f, bounds.extents.y, 0f);
			bounds = componentInChildren.bounds;
			val2.localMinY = 0f - bounds.extents.y;
			bounds = componentInChildren.bounds;
			val2.localMaxY = bounds.extents.y;
			return val2;
		}
		val2.localMinY = data.minY;
		val2.localMaxY = data.maxY;
		val2.posOffset = data.posOffset;
		val2.scaleFactor = data.scaleFactor;
		val2.eulerOffset = data.eulerOffset;
		return val2;
	}

	/// <summary>
	/// Adds the <see cref="T:Eatable" /> component to the given GameObject.
	/// </summary>
	public static Eatable AddEatable(GameObject prefab, EdibleData data)
	{
		Eatable val = Radical.EnsureComponent<Eatable>(prefab);
		val.foodValue = data.foodAmount;
		val.waterValue = data.waterAmount;
		val.kDecayRate = 0.015f * data.decomposeSpeed;
		val.decomposes = data.decomposes;
		return val;
	}

	/// <summary>
	/// Adds the <see cref="T:AggressiveWhenSeeTarget" /> component onto the object with the given <paramref name="data" />.
	/// </summary>
	public static AggressiveWhenSeeTarget AddAggressiveWhenSeeTarget(GameObject creature, AggressiveWhenSeeTargetData data, LastTarget lastTarget, Creature creatureComponent)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		AggressiveWhenSeeTarget val = creature.AddComponent<AggressiveWhenSeeTarget>();
		val.maxRangeMultiplier = maxRangeMultiplierCurve;
		val.distanceAggressionMultiplier = distanceAggressionMultiplierCurve;
		val.lastTarget = lastTarget;
		PrivateAccess.AggressiveWhenSeeTargetCreature(val) = creatureComponent;
		val.targetType = data.targetType;
		val.aggressionPerSecond = data.aggressionPerSecond;
		val.maxRangeScalar = data.maxRangeScalar;
		val.maxSearchRings = data.maxSearchRings;
		val.ignoreSameKind = data.ignoreSameKind;
		val.targetShouldBeInfected = data.targetShouldBeInfected;
		val.minimumVelocity = data.minimumVelocity;
		val.hungerThreshold = data.hungerThreshold;
		return val;
	}

	/// <summary>
	/// Creates a <see cref="T:TrailManager" />, which controls the procedural animations of tail-like objects.
	/// </summary>
	/// <param name="trailParent">The root of the spine and object that the <see cref="T:TrailManager" /> is added to. The first child of this object and all children of the first child are used for the trail.</param>
	/// <param name="components">The CreatureComponents of this creature.</param>
	/// <param name="segmentSnapSpeed">How fast each segment snaps back into the default position. A higher value gives a more rigid appearance.</param>
	/// <param name="maxSegmentOffset">How far each segment can be from the original position.</param>
	/// <param name="multiplier">The total strength of the movement. A value too low or too high will break the trail completely.</param>
	[Obsolete("See ECCLibrary.Data.TrailManagerBuilder instead.")]
	public static TrailManager CreateTrailManagerWithAllChildren(GameObject trailParent, CreatureComponents components, float segmentSnapSpeed, float maxSegmentOffset = -1f, float multiplier = 1f)
	{
		return CreateTrailManagerWithAllChildren(trailParent, components.BehaviourLOD, ((Component)components.Creature).transform, segmentSnapSpeed, maxSegmentOffset, multiplier);
	}

	/// <summary>
	/// Creates a <see cref="T:TrailManager" />, which controls the procedural animations of tail-like objects.
	/// </summary>
	/// <param name="trailParent">The root of the spine and object that the <see cref="T:TrailManager" /> is added to. The first child of this object and all children of the first child are used for the trail.</param>
	/// <param name="behaviourLOD">The BehaviourLOD of this creature.</param>
	/// <param name="creatureRoot">The creature's uppermost Transform.</param>
	/// <param name="segmentSnapSpeed">How fast each segment snaps back into the default position. A higher value gives a more rigid appearance.</param>
	/// <param name="maxSegmentOffset">How far each segment can be from the original position.</param>
	/// <param name="multiplier">The total strength of the movement. A value too low or too high will break the trail completely.</param>
	[Obsolete("See ECCLibrary.Data.TrailManagerBuilder instead.")]
	public static TrailManager CreateTrailManagerWithAllChildren(GameObject trailParent, BehaviourLOD behaviourLOD, Transform creatureRoot, float segmentSnapSpeed, float maxSegmentOffset = -1f, float multiplier = 1f)
	{
		trailParent.gameObject.SetActive(false);
		TrailManager val = trailParent.AddComponent<TrailManager>();
		val.trails = ((Component)trailParent.transform.GetChild(0)).GetComponentsInChildren<Transform>();
		val.rootTransform = creatureRoot;
		val.rootSegment = ((Component)val).transform;
		val.levelOfDetail = behaviourLOD;
		val.segmentSnapSpeed = segmentSnapSpeed;
		val.maxSegmentOffset = maxSegmentOffset;
		val.allowDisableOnScreen = false;
		TrailManagerUtilities.SetAllMultiplierCurves(val, TrailManagerUtilities.FlatMultiplierAnimationCurve);
		trailParent.gameObject.SetActive(true);
		return val;
	}

	/// <summary>
	/// Creates a <see cref="T:TrailManager" />, which controls the procedural animations of tail-like objects.
	/// </summary>
	/// <param name="trailRoot">The root of the spine and object that the <see cref="T:TrailManager" /> is added to.</param>
	/// <param name="components">The CreatureComponents of this creature.</param>
	/// <param name="trails">Any objects that are simulated. Should NOT include the <paramref name="trailRoot" />'s transform.</param>
	/// <param name="segmentSnapSpeed">How fast each segment snaps back into the default position. A higher value gives a more rigid appearance.</param>
	/// <param name="maxSegmentOffset">How far each segment can be from the original position.</param>
	[Obsolete("See ECCLibrary.Data.TrailManagerBuilder instead.")]
	public static TrailManager CreateTrailManagerManually(GameObject trailRoot, CreatureComponents components, Transform[] trails, float segmentSnapSpeed, float maxSegmentOffset = -1f)
	{
		return CreateTrailManagerManually(trailRoot, components.BehaviourLOD, ((Component)components.Creature).transform, trails, segmentSnapSpeed, maxSegmentOffset);
	}

	/// <summary>
	/// Creates a <see cref="T:TrailManager" />, which controls the procedural animations of tail-like objects.
	/// </summary>
	/// <param name="trailRoot">The root of the spine and object that the <see cref="T:TrailManager" /> is added to.</param>
	/// <param name="behaviourLOD">The BehaviourLOD of this creature.</param>
	/// <param name="creatureRoot">The creature's uppermost Transform.</param>
	/// <param name="trails">Any objects that are simulated. Should NOT include the <paramref name="trailRoot" />'s transform.</param>
	/// <param name="segmentSnapSpeed">How fast each segment snaps back into the default position. A higher value gives a more rigid appearance.</param>
	/// <param name="maxSegmentOffset">How far each segment can be from the original position.</param>
	[Obsolete("See ECCLibrary.Data.TrailManagerBuilder instead.")]
	public static TrailManager CreateTrailManagerManually(GameObject trailRoot, BehaviourLOD behaviourLOD, Transform creatureRoot, Transform[] trails, float segmentSnapSpeed, float maxSegmentOffset = -1f)
	{
		trailRoot.gameObject.SetActive(false);
		TrailManager val = trailRoot.AddComponent<TrailManager>();
		val.trails = trails;
		val.rootTransform = creatureRoot;
		val.rootSegment = ((Component)val).transform;
		val.levelOfDetail = behaviourLOD;
		val.segmentSnapSpeed = segmentSnapSpeed;
		val.maxSegmentOffset = maxSegmentOffset;
		val.allowDisableOnScreen = false;
		TrailManagerUtilities.SetAllMultiplierCurves(val, TrailManagerUtilities.FlatMultiplierAnimationCurve);
		trailRoot.gameObject.SetActive(true);
		return val;
	}

	/// <summary>
	/// Adds an instance of the <see cref="T:OnTouch" /> component onto <paramref name="triggerObject" /> that calls the method as defined by the parameters.
	/// </summary>
	/// <param name="triggerObject">The object that holds the touch trigger, for example a creature's mouth collider. Must have Collider with <see cref="P:UnityEngine.Collider.isTrigger" /> set to TRUE.</param>
	/// <param name="callbackObject">The GameObject that holds the callback component and method.</param>
	/// <param name="callbackComponentTypeName">The name of the type that holds the action performed when the object is collided with.</param>
	/// <param name="callbackMethodName">The name of the method that is performed when the object is collided with.</param>
	/// <returns></returns>
	public static OnTouch AddOnTouchTrigger(GameObject triggerObject, GameObject callbackObject, string callbackComponentTypeName, string callbackMethodName)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Radical.EnsureComponent<VFXSurface>(triggerObject).surfaceType = (VFXSurfaceTypes)6;
		Collider component = triggerObject.GetComponent<Collider>();
		if ((Object)(object)component == (Object)null)
		{
			ECCPlugin.logger.LogError((object)$"No Collider found on trigger object '{triggerObject}'. This WILL cause errors!");
		}
		else if (!component.isTrigger)
		{
			ECCPlugin.logger.LogError((object)$"Collider '{component}' is not a trigger! This will NOT work!");
		}
		OnTouch val = Radical.EnsureComponent<OnTouch>(triggerObject);
		SetOnTouchCallbackDelayed setOnTouchCallbackDelayed = Radical.EnsureComponent<SetOnTouchCallbackDelayed>(triggerObject);
		setOnTouchCallbackDelayed.onTouch = val;
		setOnTouchCallbackDelayed.callbackGameObject = callbackObject;
		setOnTouchCallbackDelayed.callbackTypeName = callbackComponentTypeName;
		setOnTouchCallbackDelayed.callbackMethodName = callbackMethodName;
		return val;
	}

	/// <summary>
	/// Assigns the essential fields of any sort of MeleeAttack component. This utility does not cover all possible features.
	/// </summary>
	/// <typeparam name="T">Type which must be the same as or inherit from MeleeAttack.</typeparam>
	/// <param name="creature">The creature prefab root.</param>
	/// <param name="components">Components reference object.</param>
	/// <param name="mouth">The object that has the bite trigger.</param>
	/// <param name="automaticallyAddOnTouchCallback">If true, the <see cref="T:OnTouch" /> component will be added and properly assigned.</param>
	/// <param name="damage">Bite damage.</param>
	/// <param name="interval">Seconds between each bite.</param>
	/// <param name="canBiteVehicle">If false, this creature is unable to attack the Seamoth and PRAWN Suit.</param>
	/// <returns>The newly added instance of the component.</returns>
	public static T AddMeleeAttack<T>(GameObject creature, CreatureComponents components, GameObject mouth, bool automaticallyAddOnTouchCallback, float damage, float interval = 1f, bool canBiteVehicle = true) where T : MeleeAttack
	{
		T val = creature.AddComponent<T>();
		((MeleeAttack)val).mouth = mouth;
		if (automaticallyAddOnTouchCallback)
		{
			AddOnTouchTrigger(mouth, creature, typeof(T).Name, "OnTouch");
		}
		((MeleeAttack)val).lastTarget = components.LastTarget;
		((MeleeAttack)val).creature = components.Creature;
		((MeleeAttack)val).liveMixin = components.LiveMixin;
		((MeleeAttack)val).animator = components.Animator;
		((MeleeAttack)val).biteDamage = damage;
		((MeleeAttack)val).biteInterval = interval;
		((MeleeAttack)val).canBiteVehicle = canBiteVehicle;
		return val;
	}

	internal static SwimBehaviour AddSwimBehaviour(GameObject creature, SwimBehaviourData data, SplineFollowing splineFollowing)
	{
		SwimBehaviour val = Radical.EnsureComponent<SwimBehaviour>(creature);
		val.turnSpeed = data.turnSpeed;
		val.splineFollowing = splineFollowing;
		return val;
	}

	internal static SwimRandom AddSwimRandom(GameObject creature, SwimRandomData data)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		SwimRandom val = Radical.EnsureComponent<SwimRandom>(creature);
		((CreatureAction)val).evaluatePriority = data.evaluatePriority;
		val.swimRadius = data.swimRadius;
		val.swimForward = data.swimForward;
		val.swimVelocity = data.swimVelocity;
		val.swimInterval = data.swimInterval;
		val.onSphere = data.onSphere;
		return val;
	}

	internal static Locomotion AddLocomotion(GameObject creature, LocomotionData data, BehaviourLOD levelOfDetail, Rigidbody rigidbody)
	{
		Locomotion val = Radical.EnsureComponent<Locomotion>(creature);
		val.levelOfDetail = levelOfDetail;
		val.useRigidbody = rigidbody;
		val.maxAcceleration = data.maxAcceleration;
		val.forwardRotationSpeed = data.forwardRotationSpeed;
		val.upRotationSpeed = data.upRotationSpeed;
		val.driftFactor = data.driftFactor;
		val.canMoveAboveWater = data.canMoveAboveWater;
		val.canWalkOnSurface = data.canWalkOnSurface;
		val.freezeHorizontalRotation = data.freezeHorizontalRotation;
		return val;
	}

	internal static SplineFollowing AddSplineFollowing(GameObject creature, Rigidbody rb, Locomotion locomotion, BehaviourLOD behaviourLOD)
	{
		SplineFollowing val = Radical.EnsureComponent<SplineFollowing>(creature);
		val.useRigidbody = rb;
		val.locomotion = locomotion;
		val.levelOfDetail = behaviourLOD;
		return val;
	}

	internal static LiveMixin AddLiveMixin(GameObject creature, LiveMixinData data)
	{
		LiveMixin val = Radical.EnsureComponent<LiveMixin>(creature);
		val.data = data;
		val.health = data.maxHealth;
		return val;
	}

	internal static StayAtLeashPosition AddStayAtLeashPosition(GameObject creature, StayAtLeashData stayAtLeashData)
	{
		StayAtLeashPosition val = Radical.EnsureComponent<StayAtLeashPosition>(creature);
		((CreatureAction)val).evaluatePriority = stayAtLeashData.evaluatePriority;
		val.leashDistance = stayAtLeashData.leashDistance;
		val.swimVelocity = stayAtLeashData.swimVelocity;
		val.swimInterval = stayAtLeashData.swimInterval;
		val.minSwimDuration = stayAtLeashData.minSwimDuration;
		return val;
	}

	internal static FleeOnDamage AddFleeOnDamage(GameObject creature, FleeOnDamageData data)
	{
		FleeOnDamage val = Radical.EnsureComponent<FleeOnDamage>(creature);
		((CreatureAction)val).evaluatePriority = data.evaluatePriority;
		val.damageThreshold = data.damageThreshold;
		val.fleeDuration = data.fleeDuration;
		val.minFleeDistance = data.minFleeDistance;
		val.swimVelocity = data.swimVelocity;
		val.swimInterval = data.swimInterval;
		return val;
	}

	internal static Scareable AddScareable(GameObject creature, ScareableData data, CreatureFear fear, Creature creatureComponent, FleeWhenScared fleeWhenScared)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Scareable val = Radical.EnsureComponent<Scareable>(creature);
		val.targetType = data.targetType;
		val.creatureFear = fear;
		val.creature = creatureComponent;
		PrivateAccess.ScareableFleeAction(val) = fleeWhenScared;
		val.scarePerSecond = data.scarePerSecond;
		val.maxRangeScalar = data.maxRangeScalar;
		val.minMass = data.minMass;
		val.updateTargetInterval = data.updateTargetInterval;
		val.updateRange = data.updateRange;
		return val;
	}

	internal static AnimateByVelocity AddAnimateByVelocity(GameObject creatureRoot, GameObject modelRoot, AnimateByVelocityData data, Animator animator, Rigidbody rigidbody, BehaviourLOD behaviourLOD)
	{
		AnimateByVelocity val = Radical.EnsureComponent<AnimateByVelocity>(modelRoot);
		val.animator = animator;
		val.animationMoveMaxSpeed = data.animationMoveMaxSpeed;
		val.animationMaxPitch = data.animationMaxPitch;
		val.animationMaxTilt = data.animationMaxTilt;
		val.useStrafeAnimation = data.useStrafeAnimation;
		val.rootGameObject = creatureRoot;
		val.dampTime = data.dampTime;
		val.levelOfDetail = behaviourLOD;
		return val;
	}

	internal static FleeWhenScared AddFleeWhenScared(GameObject creature, FleeWhenScaredData data, CreatureFear fear)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		FleeWhenScared val = Radical.EnsureComponent<FleeWhenScared>(creature);
		val.creatureFear = fear;
		PrivateAccess.FleeWhenScaredExhausted(val) = new CreatureTrait(0f, 0.05f);
		((CreatureAction)val).evaluatePriority = data.evaluatePriority;
		val.swimVelocity = data.swimVelocity;
		PrivateAccess.FleeWhenScaredSwimInterval(val) = data.swimInterval;
		PrivateAccess.FleeWhenScaredAvoidanceIterations(val) = data.avoidanceIterations;
		PrivateAccess.FleeWhenScaredSwimTiredness(val) = data.swimTiredness;
		PrivateAccess.FleeWhenScaredTiredVelocity(val) = data.tiredVelocity;
		PrivateAccess.FleeWhenScaredSwimExhaustion(val) = data.swimExhaustion;
		PrivateAccess.FleeWhenScaredExhaustedVelocity(val) = data.exhaustedVelocity;
		return val;
	}

	internal static AvoidObstacles AddAvoidObstacles(GameObject creature, AvoidObstaclesData data, LastTarget lastTarget)
	{
		AvoidObstacles val = Radical.EnsureComponent<AvoidObstacles>(creature);
		val.lastTarget = lastTarget;
		((CreatureAction)val).evaluatePriority = data.evaluatePriority;
		val.avoidTerrainOnly = data.avoidTerrainOnly;
		val.avoidanceIterations = data.avoidanceIterations;
		val.avoidanceDistance = data.avoidanceDistance;
		val.avoidanceDuration = data.avoidanceDuration;
		val.scanInterval = data.scanInterval;
		val.scanDistance = data.scanDistance;
		val.scanRadius = data.scanRadius;
		val.swimVelocity = data.swimVelocity;
		val.swimInterval = 1f;
		PrivateAccess.CreatureActionMinCheckInterval((CreatureAction)val) = 3f;
		return val;
	}

	internal static AvoidTerrain AddAvoidTerrain(GameObject creature, AvoidTerrainData data)
	{
		AvoidTerrain val = Radical.EnsureComponent<AvoidTerrain>(creature);
		((CreatureAction)val).evaluatePriority = data.evaluatePriority;
		val.avoidanceDistance = data.avoidanceDistance;
		val.avoidanceForward = data.avoidanceForward;
		val.swimVelocity = data.swimVelocity;
		val.scanDistance = data.scanDistance;
		val.avoidanceIterations = data.avoidanceIterations;
		PrivateAccess.CreatureActionMinCheckInterval((CreatureAction)val) = 2f;
		return val;
	}

	internal static SwimInSchool AddSwimInSchool(GameObject creature, SwimInSchoolData data)
	{
		SwimInSchool val = Radical.EnsureComponent<SwimInSchool>(creature);
		((CreatureAction)val).evaluatePriority = data.evaluatePriority;
		PrivateAccess.SwimInSchoolBreakDistance(val) = data.breakDistance;
		PrivateAccess.SwimInSchoolFindLeaderRespond(val) = data.percentFindLeaderRespond;
		PrivateAccess.SwimInSchoolChanceLoseLeader(val) = data.chanceLoseLeader;
		val.schoolSize = data.schoolSize;
		val.swimVelocity = data.swimVelocity;
		val.swimInterval = data.swimInterval;
		SwimInSchoolFieldSetter swimInSchoolFieldSetter = creature.AddComponent<SwimInSchoolFieldSetter>();
		swimInSchoolFieldSetter.behaviour = val;
		swimInSchoolFieldSetter.breakDistance = data.breakDistance;
		swimInSchoolFieldSetter.chanceLoseLeader = data.chanceLoseLeader;
		swimInSchoolFieldSetter.percentFindLeaderRespond = data.percentFindLeaderRespond;
		return val;
	}

	internal static CreatureFlinch AddCreatureFlinch(GameObject creature, Animator animator)
	{
		CreatureFlinch val = Radical.EnsureComponent<CreatureFlinch>(creature);
		PrivateAccess.CreatureFlinchAnimator(val) = animator;
		return val;
	}

	internal static AttackLastTarget AddAttackLastTargetData(GameObject creature, AttackLastTargetData data, LastTarget lastTarget)
	{
		AttackLastTarget val = creature.AddComponent<AttackLastTarget>();
		((CreatureAction)val).evaluatePriority = data.evaluatePriority;
		val.swimVelocity = data.swimVelocity;
		val.aggressionThreshold = data.aggressionThreshold;
		val.minAttackDuration = data.minAttackDuration;
		val.maxAttackDuration = data.maxAttackDuration;
		val.pauseInterval = data.pauseInterval;
		val.rememberTargetTime = data.rememberTargetTime;
		val.resetAggressionOnTime = data.resetAggressionOnTime;
		val.lastTarget = lastTarget;
		PrivateAccess.CreatureActionMinCheckInterval((CreatureAction)val) = 3f;
		return val;
	}

	internal static AttackCyclops AddAttackCyclops(GameObject creature, AttackCyclopsData data, LastTarget lastTarget)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		AttackCyclops val = creature.AddComponent<AttackCyclops>();
		val.lastTarget = lastTarget;
		((CreatureAction)val).evaluatePriority = data.evaluatePriority;
		val.aggressPerSecond = data.aggressPerSecond;
		val.attackAggressionThreshold = data.attackAggressionThreshold;
		val.attackPause = data.attackPause;
		val.maxDistToLeash = data.maxDistToLeash;
		val.swimVelocity = data.swimVelocity;
		val.aggressiveToNoise = new CreatureTrait(0f, data.aggressionFalloff);
		PrivateAccess.CreatureActionMinCheckInterval((CreatureAction)val) = 2f;
		return val;
	}

	internal static AggressiveToPilotingVehicle AddAggressiveToPilotingVehicle(GameObject creature, AggressiveToPilotingVehicleData data, Creature creatureComponent, LastTarget lastTarget)
	{
		AggressiveToPilotingVehicle val = creature.AddComponent<AggressiveToPilotingVehicle>();
		val.lastTarget = lastTarget;
		val.creature = creatureComponent;
		val.range = data.range;
		val.aggressionPerSecond = data.aggressionPerSecond;
		PrivateAccess.AggressiveToPilotingUpdateInterval(val) = data.updateAggressionInterval;
		return val;
	}

	internal static WaterParkCreature AddWaterParkCreature(GameObject creature, WaterParkCreatureData dataScriptableObject)
	{
		WaterParkCreature val = Radical.EnsureComponent<WaterParkCreature>(creature);
		PrivateAccess.WaterParkCreatureData(val) = dataScriptableObject;
		return val;
	}
}
