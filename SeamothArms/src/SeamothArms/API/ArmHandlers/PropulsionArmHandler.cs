using UnityEngine;
using Object = UnityEngine.Object;

namespace ModdedArmsHelper.API.ArmHandlers;

/// <summary>
/// The abstract class to inherit for handling the Propulsion arm base mechanics.
/// </summary>
public abstract class PropulsionArmHandler : ArmHandler
{
	private PropulsionCannon _propulsionCannon;

	public bool usingTool;

	public PropulsionCannon propulsionCannon
	{
		get
		{
			if ((Object)(object)_propulsionCannon == (Object)null)
			{
				_propulsionCannon = ((Component)this).GetComponent<PropulsionCannon>();
			}
			return _propulsionCannon;
		}
	}

	/// <summary>
	/// If you implement this method in your modded arm handler, the first line should be 'base.Awake()'
	/// </summary>
	public override void Awake()
	{
		Radical.EnsureComponent<ImmuneToPropulsioncannon>(((Component)base.vehicle).gameObject);
		propulsionCannon.energyInterface = base.energyInterface;
		propulsionCannon.shootForce = 60f;
		propulsionCannon.attractionForce = 145f;
		propulsionCannon.massScalingFactor = 0.005f;
		propulsionCannon.pickupDistance = 25f;
		propulsionCannon.maxMass = 1800f;
		propulsionCannon.maxAABBVolume = 400f;
	}

	/// <summary>
	/// If you implement this method in your modded arm handler, the first line should be 'base.Start()'
	/// </summary>
	public override void Start()
	{
	}
}
