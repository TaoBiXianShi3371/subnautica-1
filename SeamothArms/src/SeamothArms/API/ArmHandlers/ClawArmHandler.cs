using UnityEngine;
using Object = UnityEngine.Object;

namespace ModdedArmsHelper.API.ArmHandlers;

/// <summary>
/// The abstract class to inherit for handling the claw arm base mechanics.
/// </summary>
public abstract class ClawArmHandler : ArmHandler
{
	/// <summary>
	/// This field can be set. See also <see cref="T:ExosuitClawArm" /> class.
	/// </summary>
	public float kGrabDistance = 4.8f;

	/// <summary>
	/// This field can be set. See also <see cref="T:ExosuitClawArm" /> class.
	/// </summary>
	public float cooldownPunch = 1f;

	/// <summary>
	/// This field can be set. See also <see cref="T:ExosuitClawArm" /> class.
	/// </summary>
	public float cooldownPickup = 1.533f;

	/// <summary>
	/// This field can be set. See also <see cref="T:ExosuitClawArm" /> class.
	/// </summary>
	public float attackDist = 5.2f;

	/// <summary>
	/// This field can be set. See also <see cref="T:ExosuitClawArm" /> class.
	/// </summary>
	public float damage = 50f;

	/// <summary>
	/// This field can be set. See also <see cref="T:DamageType" /> enum.
	/// </summary>
	public DamageType damageType;

	/// <summary>
	/// This field can be set. See also <see cref="T:ExosuitClawArm" /> class.
	/// </summary>
	public float timeUsed = float.NegativeInfinity;

	/// <summary>
	/// This field can be set. See also <see cref="T:ExosuitClawArm" /> class.
	/// </summary>
	public float cooldownTime;

	/// <summary>
	/// This field can be set. See also <see cref="T:ExosuitClawArm" /> class.
	/// </summary>
	public bool shownNoRoomNotification = true;

	/// <summary>
	/// This field can be set. See also <see cref="T:ExosuitClawArm" /> class.
	/// </summary>
	public float energyCost = 0.5f;

	/// <summary>
	/// This property is returning the <see cref="T:VFXController" /> component.
	/// </summary>
	public VFXController fxControl { get; private set; }

	/// <summary>
	/// This property is returning the 'hitTerrainSound'. See also <see cref="T:ExosuitClawArm" /> class.
	/// </summary>
	public FMODAsset hitTerrainSound { get; private set; }

	/// <summary>
	/// This property is returning the 'hitFishSound'. See also <see cref="T:ExosuitClawArm" /> class.
	/// </summary>
	public FMODAsset hitFishSound { get; private set; }

	/// <summary>
	/// This property is returning the 'pickupSound'. See also <see cref="T:ExosuitClawArm" /> class.
	/// </summary>
	public FMODAsset pickupSound { get; private set; }

	/// <summary>
	/// This property is returning the claw arm front. See also <see cref="T:ExosuitClawArm" /> class.
	/// </summary>
	public Transform front { get; private set; }

	/// <summary>
	/// This property can be set. See also <see cref="T:VFXEventTypes" /> enum.
	/// </summary>
	public VFXEventTypes vfxEventType { get; set; }

	/// <summary>
	/// If you implement this method in your modded arm handler, the first line should be 'base.Awake()'
	/// </summary>
	public override void Awake()
	{
		fxControl = ((Component)this).GetComponent<VFXController>();
		vfxEventType = (VFXEventTypes)2;
		FMODAsset[] components = ((Component)this).GetComponents<FMODAsset>();
		foreach (FMODAsset val in components)
		{
			if (((Object)val).name == "claw_hit_terrain")
			{
				hitTerrainSound = val;
			}
			if (((Object)val).name == "claw_hit_fish")
			{
				hitFishSound = val;
			}
			if (((Object)val).name == "claw_pickup")
			{
				pickupSound = val;
			}
		}
		front = ArmServices.main.objectHelper.FindDeepChild(((Component)this).gameObject, "wrist").transform;
	}

	/// <summary>
	/// If you implement this method in your modded arm handler, the first line should be 'base.Start()'
	/// </summary>
	public override void Start()
	{
	}
}
