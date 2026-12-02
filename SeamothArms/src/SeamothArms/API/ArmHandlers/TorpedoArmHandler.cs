using Common.Helpers;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ModdedArmsHelper.API.ArmHandlers;

/// <summary>
/// The abstract class to inherit for handling the Torpedo arm base mechanics.
/// </summary>
public abstract class TorpedoArmHandler : ArmHandler
{
	public ItemsContainer container;

	public float cooldownTime = 5f;

	public float cooldownInterval = 1f;

	public float timeFirstShot = float.NegativeInfinity;

	public float timeSecondShot = float.NegativeInfinity;

	public GenericHandTarget handTarget { get; private set; }

	public Transform siloFirst { get; private set; }

	public Transform siloSecond { get; private set; }

	public GameObject visualTorpedoFirst { get; private set; }

	public GameObject visualTorpedoSecond { get; private set; }

	public GameObject visualTorpedoReload { get; private set; }

	public FMODAsset fireSound { get; private set; }

	public FMODAsset torpedoDisarmed { get; private set; }

	/// <summary>
	/// If you implement this method in your modded arm handler, the first line should be 'base.Awake()'
	/// </summary>
	public override void Awake()
	{
		ObjectHelper objectHelper = ArmServices.main.objectHelper;
		siloFirst = objectHelper.FindDeepChild(((Component)this).gameObject, "TorpedoSiloFirst").transform;
		siloSecond = objectHelper.FindDeepChild(((Component)this).gameObject, "TorpedoSiloSecond").transform;
		visualTorpedoFirst = objectHelper.FindDeepChild(((Component)this).gameObject, "TorpedoFirst");
		visualTorpedoSecond = objectHelper.FindDeepChild(((Component)this).gameObject, "TorpedoSecond");
		visualTorpedoReload = objectHelper.FindDeepChild(((Component)this).gameObject, "TorpedoReload");
		handTarget = ((Component)this).GetComponentInChildren<GenericHandTarget>(true);
		fireSound = ScriptableObject.CreateInstance<FMODAsset>();
		fireSound.path = "event:/sub/seamoth/torpedo_fire";
		((Object)fireSound).name = "torpedo_fire";
		torpedoDisarmed = ScriptableObject.CreateInstance<FMODAsset>();
		torpedoDisarmed.path = "event:/sub/seamoth/torpedo_disarmed";
		((Object)torpedoDisarmed).name = "torpedo_disarmed";
	}

	/// <summary>
	/// If you implement this method in your modded arm handler, the first line should be 'base.Start()'
	/// </summary>
	public override void Start()
	{
	}

	/// <summary>
	/// If you implement this method in your modded arm handler, the first line should be 'base.GetTorpedoTypes()'
	/// </summary>
	public TechType[] GetTorpedoTypes()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected I4, but got Unknown
		TechType[] array = (TechType[])(object)new TechType[base.vehicle.torpedoTypes.Length];
		for (int i = 0; i < base.vehicle.torpedoTypes.Length; i++)
		{
			array[i] = (TechType)(int)base.vehicle.torpedoTypes[i].techType;
		}
		return array;
	}
}
