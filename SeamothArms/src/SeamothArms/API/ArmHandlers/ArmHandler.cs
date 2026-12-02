using UnityEngine;
using Object = UnityEngine.Object;

namespace ModdedArmsHelper.API.ArmHandlers;

/// <summary>
/// The abstract component to inherit for handling the arm.
/// </summary>
public abstract class ArmHandler : MonoBehaviour
{
	private Vehicle _vehicle;

	private SeaMoth _seamoth;

	private Exosuit _exosuit;

	private Animator _animator;

	private EnergyInterface _energyInterface;

	private ArmTag _armTag;

	private GameObject _lowerArm;

	private WorldForces _worldForces;

	/// <summary>
	/// This property is returning the <see cref="T:Vehicle" /> component.
	/// </summary>
	public Vehicle vehicle
	{
		get
		{
			if ((Object)(object)_vehicle == (Object)null)
			{
				_vehicle = ((Component)this).GetComponentInParent<Vehicle>();
			}
			return _vehicle;
		}
	}

	/// <summary>
	/// This property is returning the <see cref="T:SeaMoth" /> component. If exists.
	/// </summary> 
	public SeaMoth seamoth
	{
		get
		{
			if ((Object)(object)_seamoth == (Object)null)
			{
				_seamoth = ((Component)this).GetComponentInParent<SeaMoth>();
			}
			return _seamoth;
		}
	}

	/// <summary>
	/// This property is returning the <see cref="T:Exosuit" /> component. If exists.
	/// </summary>
	public Exosuit exosuit
	{
		get
		{
			if ((Object)(object)_exosuit == (Object)null)
			{
				_exosuit = ((Component)this).GetComponentInParent<Exosuit>();
			}
			return _exosuit;
		}
	}

	/// <summary>
	/// This property is returning the <see cref="T:UnityEngine.Animator" /> component. If exists in the arm gameobject.
	/// </summary>
	public Animator animator
	{
		get
		{
			if ((Object)(object)_animator == (Object)null)
			{
				_animator = ((Component)this).GetComponent<Animator>();
			}
			return _animator;
		}
	}

	/// <summary>
	/// This property is returning the <see cref="T:EnergyInterface" /> component. If exists in the arm parent gameobject.
	/// </summary>
	public EnergyInterface energyInterface
	{
		get
		{
			if ((Object)(object)_energyInterface == (Object)null)
			{
				_energyInterface = ((Component)this).GetComponentInParent<EnergyInterface>();
			}
			return _energyInterface;
		}
	}

	/// <summary>
	/// This property is returning the <see cref="T:ModdedArmsHelper.API.ArmTag" /> component.
	/// </summary>
	public ArmTag armTag
	{
		get
		{
			if ((Object)(object)_armTag == (Object)null)
			{
				_armTag = ((Component)this).GetComponent<ArmTag>();
			}
			return _armTag;
		}
	}

	/// <summary>
	/// This property is returning the lower arm gameobject container. Pivot point is the upper arm elbow.
	/// </summary>
	public GameObject lowerArm
	{
		get
		{
			if ((Object)(object)_lowerArm == (Object)null)
			{
				_lowerArm = ArmServices.main.objectHelper.FindDeepChild(((Component)this).transform, "ModdedLowerArmContainer");
			}
			return _lowerArm;
		}
	}

	/// <summary>
	/// This property is returning the <see cref="T:WorldForces" /> component.
	/// </summary>
	public WorldForces worldForces
	{
		get
		{
			if ((Object)(object)_worldForces == (Object)null)
			{
				_worldForces = ((Component)this).GetComponentInParent<WorldForces>();
			}
			return _worldForces;
		}
	}

	/// <summary>
	/// Implement this method in your arm handler.
	/// </summary>
	public abstract void Awake();

	/// <summary>
	/// Implement this method in your arm handler.
	/// </summary>
	public abstract void Start();
}
