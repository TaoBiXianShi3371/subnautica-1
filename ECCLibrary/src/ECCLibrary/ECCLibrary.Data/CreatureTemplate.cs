using CellLevel = LargeWorldEntity.CellLevel;
using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;
using UnityEngine.AddressableAssets;
using UWE;

namespace ECCLibrary.Data;

/// <summary>
/// This class contains all settings related to the registering and automatic prefab initialization of creatures by the library.
/// </summary>
public sealed class CreatureTemplate
{
	private GameObject _model;

	internal TechType TechTypeToClone { get; }

	/// <summary>
	/// <para>The model that is cloned to create the creature prefab.</para>
	/// </summary>
	/// <remarks><para>If assigned a value, this will be prioritized over <see cref="P:ECCLibrary.Data.CreatureTemplate.ModelDelegate" />.</para>
	/// <para>For anything that isn't directly loaded from an asset bundle, it is recommended to use <see cref="M:UnityEngine.Object.DontDestroyOnLoad(UnityEngine.Object)" />.
	/// If you want to be even safer, add the <see cref="T:SceneCleanerPreserve" /> to your object.</para></remarks>
	public GameObject Model
	{
		get
		{
			if ((Object)(object)_model != (Object)null)
			{
				return _model;
			}
			_model = ModelDelegate();
			return _model;
		}
		set
		{
			_model = value;
		}
	}

	/// <summary>
	/// <para>The function for getting the creature prefab model on-demand.</para>
	/// </summary>
	/// <remarks>
	/// <para>Using this over the <see cref="P:ECCLibrary.Data.CreatureTemplate.Model" /> property can lead to faster load times,
	/// because creature assets are not loaded at patch time. If <see cref="P:ECCLibrary.Data.CreatureTemplate.Model" /> is assigned a value, this property will be ignored.</para>
	/// <para>With default implementation this is only called once for each creature, only when it is first spawned.
	/// </para></remarks>
	public Func<GameObject> ModelDelegate { get; set; }

	/// <summary>
	/// Physic material used for all colliders. If unassigned, will default to <see cref="P:ECCLibrary.ECCUtility.FrictionlessPhysicMaterial" />.
	/// </summary>
	public PhysicMaterial PhysicMaterial { get; set; }

	/// <summary>
	/// Contains data pertaining to creating the <see cref="T:Locomotion" /> component.
	/// </summary>
	public LocomotionData LocomotionData { get; set; } = new LocomotionData();


	/// <summary>
	/// Contains data pertaining to creating the <see cref="T:SwimBehaviour" /> component.
	/// </summary>
	public SwimBehaviourData SwimBehaviourData { get; set; } = new SwimBehaviourData();


	/// <summary>
	/// Contains data pertaining to the <see cref="T:AnimateByVelocity" /> component. This component sets animation parameters based on the creature's direction &amp; velocity.
	/// <br /> Means the 'speed' parameter can be used in the creature's Animator.
	/// <br /> NOT assigned by default!
	/// </summary>
	public AnimateByVelocityData AnimateByVelocityData { get; set; } = null;


	/// <summary>
	/// Contains data pertaining to the <see cref="T:SwimRandom" /> action. Assigned a generic value by default, but can be changed or set to null.
	/// </summary>
	public SwimRandomData SwimRandomData { get; set; } = new SwimRandomData(0.2f, 3f, Vector3.one * 20f);


	/// <summary>
	/// Contains data pertaining to the <see cref="T:StayAtLeashPosition" /> action. This component keeps creatures from wandering too far. Not assigned by default.
	/// </summary>
	public StayAtLeashData StayAtLeashData { get; set; }

	/// <summary>
	/// Contains data pertaining to the <see cref="T:FleeWhenScared" /> action. Not assigned by default.
	/// </summary>
	public FleeWhenScaredData FleeWhenScaredData { get; set; }

	/// <summary>
	/// Contains data pertaining to the <see cref="T:FleeOnDamage" /> action. Assigned by default with default values and a priority of 0.8f.
	/// </summary>
	public FleeOnDamageData FleeOnDamageData { get; set; } = new FleeOnDamageData(0.8f);


	/// <summary>
	/// Contains data pertaining to the <see cref="T:Scareable" /> component. This component is what enables small fish to swim away from the player and potential predators. Not assigned by default.
	/// </summary>
	public ScareableData ScareableData { get; set; } = null;


	/// <summary>
	/// Contains data pertaining to picking up and/or holding fish in your hands. Not assigned by default.
	/// </summary>
	public PickupableFishData PickupableFishData { get; set; } = null;


	/// <summary>
	/// Contains data pertaining to creating the <see cref="T:AvoidObstacles" /> CreatureAction. This component is used by most creatures (everything besides leviathans) to avoid objects and/or terrain. Not assigned by default.
	/// </summary>
	public AvoidObstaclesData AvoidObstaclesData { get; set; } = null;


	/// <summary>
	/// Contains data pertaining to creating the <see cref="T:AvoidTerrain" /> CreatureAction. This is a more advanced and expensive collision avoidance system used by leviathans.
	/// </summary>
	public AvoidTerrainData AvoidTerrainData { get; set; } = null;


	/// <summary>
	/// Contains data pertaining to the <see cref="T:CreatureDeath" /> component. Assigned by default to enable respawning. MUST be assigned!
	/// </summary>
	public RespawnData RespawnData { get; set; } = new RespawnData(respawn: true);


	/// <summary>
	/// Contains data pertaining to the <see cref="T:AggressiveToPilotingVehicle" /> component, which encourages creatures to target any small vehicle that the player may be piloting
	/// (this includes ANY vehicle that inherits from the <see cref="T:Vehicle" /> component i.e. the Seamoth or Prawn Suit). Not many creatures use this component, but ones that do
	/// will be VERY aggressive (Boneshark levels of aggression!).
	/// </summary>
	public AggressiveToPilotingVehicleData AggressiveToPilotingVehicleData { get; set; } = null;


	/// <summary>
	/// The Type of the main component that must inherit from <see cref="T:Creature" />.
	/// </summary>
	public Type CreatureComponentType { get; private set; } = typeof(Creature);


	/// <summary>
	/// A list of all data pertaining to the <see cref="T:AggressiveWhenSeeTarget" /> component, which enables the creature to become aggressive towards specific fauna/the player.
	/// </summary>
	public List<AggressiveWhenSeeTargetData> AggressiveWhenSeeTargetList { get; set; }

	/// <summary>
	/// Contains data pertaining to creating the <see cref="T:AttackLastTarget" /> CreatureAction. Not assigned by default.
	/// </summary>
	public AttackLastTargetData AttackLastTargetData { get; set; } = null;


	/// <summary>
	/// Contains data pertaining to creating the <see cref="T:AttackCyclops" /> CreatureAction. Not assigned by default.
	/// </summary>
	public AttackCyclopsData AttackCyclopsData { get; set; } = null;


	/// <summary>
	/// <para>Contains data pertaining to adding the <see cref="T:SwimInSchool" /> CreatureAction.</para>
	/// <para>Each schooling creature chooses a single "leader" larger than itself (and of the same TechType) to follow. Therefore, the <see cref="P:ECCLibrary.Data.CreatureTemplate.SizeDistribution" /> property should be defined for this action to function properly.</para>
	/// <para>Not assigned by default.</para>
	/// </summary>
	public SwimInSchoolData SwimInSchoolData { get; set; } = null;


	/// <summary>
	/// Mass in kg. Ranges from about 1.8f to 4050f. Default is 15kg.
	/// </summary>
	public float Mass { get; set; } = 10f;


	/// <summary>
	/// Determines the distance for which certain calculations (such as Trail Managers) perform (or don't). It is recommended to increase these values for large creatures.
	/// </summary>
	public BehaviourLODData BehaviourLODData { get; set; } = default(BehaviourLODData);


	/// <summary>
	/// The FOV is used for detecting things such as prey. SHOULD BE NEGATIVE! This value has an expected range of [-1, 0]. Is 0f by default. A value of -1 means a given object is ALWAYS in view.
	/// </summary>
	public float EyeFOV { get; set; } = 0f;


	/// <summary>
	/// Whether the creature is immune to brine or not. False by default. Typically useful for Lost River creatures.
	/// </summary>
	public bool AcidImmune { get; set; } = false;


	/// <summary>
	/// Total power output of this creature. All ECC creatures can be put in the bioreactor as long as this value is greater than 0. Default value is 200.
	/// </summary>
	public float BioReactorCharge { get; set; } = 200f;


	/// <summary>
	/// The Surface Type applied to the main collider. Default is <see cref="F:VFXSurfaceTypes.organic" />.
	/// </summary>
	public VFXSurfaceTypes SurfaceType { get; set; } = (VFXSurfaceTypes)6;


	/// <summary>
	/// Settings that determine basic attributes of the creature.
	/// </summary>
	public CreatureTraitsData TraitsData { get; set; } = new CreatureTraitsData(0.1f);


	/// <summary>
	/// Contains data pertaining to the <see cref="T:Eatable" /> [sic] component. Not assigned by default.
	/// </summary>
	public EdibleData EdibleData { get; set; } = null;


	/// <summary>
	/// Whether this creature can randomly spawn with Kharaa symptoms. True by default.
	/// </summary>
	public bool CanBeInfected { get; set; } = true;


	/// <summary>
	/// If set to true, the Scanner Room can scan for this creature. False by default.
	/// </summary>
	public bool ScannerRoomScannable { get; set; } = false;


	/// <summary>
	/// Possible sizes for this creature. Randomly picks a value in the range of 0 to 1. This value can not go above 1. Flat curve at 1 by default.
	/// </summary>
	public AnimationCurve SizeDistribution { get; set; } = new AnimationCurve((Keyframe[])(object)new Keyframe[2]
	{
		new Keyframe(0f, 1f),
		new Keyframe(1f, 1f)
	});


	/// <summary>
	/// Roughly determines how far this creature can be loaded in. Default value is <see cref="F:LargeWorldEntity.CellLevel.Medium" />.
	/// </summary>
	public CellLevel CellLevel { get; set; } = (CellLevel)1;


	/// <summary>
	/// Goes hand in hand with the EcoTargetType. Please note the Player is a SHARK! Determines very few creature behaviours/interactions.
	/// </summary>
	public BehaviourType BehaviourType { get; set; }

	/// <summary>
	/// Goes hand in hand with the BehaviourType. Determines many interactions with creatures, specifically how this creature is "located" or "targeted" by other creatures.
	/// </summary>
	public EcoTargetType EcoTargetType { get; set; }

	/// <summary>
	/// Controls health and damage-taking aspects of this creature.
	/// </summary>
	public LiveMixinData LiveMixinData { get; set; }

	/// <summary>
	/// Settings for growth in Alien Containment. Not assigned by default.
	/// </summary>
	public WaterParkCreatureData WaterParkCreatureData { get; private set; }

	/// <summary>
	/// Pickup sounds of the item.
	/// </summary>
	public ItemSoundsType ItemSoundsType { get; set; } = ItemSoundsType.Fish;


	/// <summary>
	/// Creates a new basic creature template instance. Beyond the constructor, this instance also contains several properties that can be modified.
	/// </summary>
	/// <param name="model">The model that is cloned to create the creature GameObject.</param>
	/// <param name="behaviourType">Goes hand in hand with the EcoTargetType. Please note the Player is a SHARK! Determines very few creature behaviours/interactions.</param>
	/// <param name="ecoTargetType">Goes hand in hand with the BehaviourType. Determines many interactions with creatures, specifically how this creature is "located" or "targeted" by other creatures</param>
	/// <param name="maxHealth">Maximum health of this creature.</param>
	public CreatureTemplate(GameObject model, BehaviourType behaviourType, EcoTargetType ecoTargetType, float maxHealth)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected O, but got Unknown
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		Model = model;
		BehaviourType = behaviourType;
		EcoTargetType = ecoTargetType;
		LiveMixinData = CreatureDataUtils.CreateLiveMixinData(maxHealth);
	}

	/// <summary>
	/// Creates a new basic creature template instance. Beyond the constructor, this instance also contains several properties that can be modified.
	/// </summary>
	/// <param name="modelDelegate">The function that returns the model that will be cloned to create the creature GameObject.</param>
	/// <param name="behaviourType">Goes hand in hand with the EcoTargetType. Please note the Player is a SHARK! Determines very few creature behaviours/interactions.</param>
	/// <param name="ecoTargetType">Goes hand in hand with the BehaviourType. Determines many interactions with creatures, specifically how this creature is "located" or "targeted" by other creatures</param>
	/// <param name="maxHealth">Maximum health of this creature.</param>
	public CreatureTemplate(Func<GameObject> modelDelegate, BehaviourType behaviourType, EcoTargetType ecoTargetType, float maxHealth)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected O, but got Unknown
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		ModelDelegate = modelDelegate;
		BehaviourType = behaviourType;
		EcoTargetType = ecoTargetType;
		LiveMixinData = CreatureDataUtils.CreateLiveMixinData(maxHealth);
	}

	/// <summary>
	/// Creates a new basic creature template instance based on an existing prefab. Beyond the constructor, this instance also contains several properties that can be modified.
	/// </summary>
	/// <param name="techTypeToClone">The tech type to clone and use for this template.</param>
	/// <param name="maxHealth">Maximum health of this creature.</param>
	public CreatureTemplate(TechType techTypeToClone, float maxHealth)
		: this(techTypeToClone, CreatureData.GetBehaviourType(techTypeToClone), CreatureData.GetEcoTargetType(techTypeToClone), maxHealth)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	//IL_0003: Unknown result type (might be due to invalid IL or missing references)
	//IL_0008: Unknown result type (might be due to invalid IL or missing references)
	//IL_0009: Unknown result type (might be due to invalid IL or missing references)


	/// <summary>
	/// Creates a new basic creature template instance based on an existing prefab. Beyond the constructor, this instance also contains several properties that can be modified.
	/// </summary>
	/// <param name="techTypeToClone">The tech type to clone and use for this template.</param>
	/// <param name="behaviourType">Goes hand in hand with the EcoTargetType. Please note the Player is a SHARK! Determines very few creature behaviours/interactions.</param>
	/// <param name="ecoTargetType">Goes hand in hand with the BehaviourType. Determines many interactions with creatures, specifically how this creature is "located" or "targeted" by other creatures</param>
	/// <param name="maxHealth">Maximum health of this creature.</param>
	public CreatureTemplate(TechType techTypeToClone, BehaviourType behaviourType, EcoTargetType ecoTargetType, float maxHealth)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected O, but got Unknown
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		TechTypeToClone = techTypeToClone;
		BehaviourType = behaviourType;
		EcoTargetType = ecoTargetType;
		LiveMixinData = CreatureDataUtils.CreateLiveMixinData(maxHealth);
	}

	/// <summary>
	/// Sets the Type of the main component. Must inherit from <see cref="T:Creature" />.
	/// </summary>
	/// <typeparam name="T"></typeparam>
	public CreatureTemplate SetCreatureComponentType<T>() where T : Creature
	{
		CreatureComponentType = typeof(T);
		return this;
	}

	/// <summary>
	/// Adds a single type of aggression to this creature. This method can be called MULTIPLE TIMES to add multiple types of aggression! Not functional without the <see cref="T:AttackLastTarget" /> component.
	/// </summary>
	/// <param name="data"></param>
	public CreatureTemplate AddAggressiveWhenSeeTargetData(AggressiveWhenSeeTargetData data)
	{
		if (AggressiveWhenSeeTargetList == null)
		{
			List<AggressiveWhenSeeTargetData> list2 = (AggressiveWhenSeeTargetList = new List<AggressiveWhenSeeTargetData>());
		}
		AggressiveWhenSeeTargetList.Add(data);
		return this;
	}

	/// <summary>
	/// Properly assigns values to the <see cref="P:ECCLibrary.Data.CreatureTemplate.WaterParkCreatureData" /> property, and creates a new instance of the ScriptableObject if null.
	/// </summary>
	/// <param name="dataStruct"></param>
	public CreatureTemplate SetWaterParkCreatureData(WaterParkCreatureDataStruct dataStruct)
	{
		if ((Object)(object)WaterParkCreatureData == (Object)null)
		{
			WaterParkCreatureData = ScriptableObject.CreateInstance<WaterParkCreatureData>();
		}
		WaterParkCreatureData.initialSize = dataStruct.initialSize;
		WaterParkCreatureData.maxSize = dataStruct.maxSize;
		WaterParkCreatureData.outsideSize = dataStruct.outsideSize;
		WaterParkCreatureData.daysToGrow = dataStruct.daysToGrow;
		WaterParkCreatureData.isPickupableOutside = dataStruct.isPickupableOutside;
		WaterParkCreatureData.canBreed = dataStruct.canBreed;
		WaterParkCreatureData.eggOrChildPrefab = (AssetReferenceGameObject)(object)dataStruct.eggOrChildPrefab;
		WaterParkCreatureData.adultPrefab = (AssetReferenceGameObject)(object)dataStruct.adultPrefab;
		return this;
	}
}
