using UnityEngine;
using Object = UnityEngine.Object;

namespace ModdedArmsHelper.API.ArmHandlers;

/// <summary>
/// The abstract class to inherit for handling the drill arm base mechanics.
/// </summary>
public abstract class DrillArmHandler : ArmHandler
{
	public float energyCost = 0.5f;

	public float attackDist = 4.8f;

	public bool drilling;

	public ParticleSystem drillFXinstance;

	public GameObject drillTarget;

	public Quaternion smoothedDirection = Quaternion.identity;

	public VFXController fxControl { get; private set; }

	public FMOD_CustomLoopingEmitter loop { get; private set; }

	public FMOD_CustomLoopingEmitter loopHit { get; private set; }

	public VFXEventTypes vfxEventType { get; set; }

	public Transform fxSpawnPoint { get; private set; }

	public DamageType damageType { get; set; } = (DamageType)9;


	public VFXSurfaceTypes prevSurfaceType { get; set; } = (VFXSurfaceTypes)1;


	public float drillDamage => ArmServices.main.customDrillDamageToLiveMixin;

	/// <summary>
	/// If you implement this method in your modded arm handler, the first line should be 'base.Awake()'
	/// </summary>
	public override void Awake()
	{
		fxControl = ((Component)this).GetComponent<VFXController>();
		vfxEventType = (VFXEventTypes)4;
		fxSpawnPoint = ArmServices.main.objectHelper.FindDeepChild(((Component)this).gameObject, "FXSpawnPoint").transform;
		FMOD_CustomLoopingEmitter[] components = ((Component)this).GetComponents<FMOD_CustomLoopingEmitter>();
		for (int i = 0; i < components.Length; i++)
		{
			if (((Object)((FMOD_CustomEmitter)components[i]).asset).name.Equals("drill_loop"))
			{
				loop = components[i];
				((FMOD_CustomEmitter)loop).followParent = true;
			}
			if (((Object)((FMOD_CustomEmitter)components[i]).asset).name.Equals("drill_hit_loop"))
			{
				loopHit = components[i];
				((FMOD_CustomEmitter)loopHit).followParent = true;
			}
		}
	}

	/// <summary>
	/// If you implement this method in your modded arm handler, the first line should be 'base.Start()'
	/// </summary>
	public override void Start()
	{
	}
}
