using UnityEngine;
using Object = UnityEngine.Object;

namespace ModdedArmsHelper.API.ArmHandlers;

/// <summary>
/// The abstract class to inherit for handling the Seamoth grappling arm base mechanics.
/// </summary>
public abstract class SeamothGrapplingArmHandler : ArmHandler
{
	public float energyCost = 0.5f;

	public float maxDistance = 50f;

	public float damage = 5f;

	public float seamothGrapplingAccel = 25f;

	public float targetGrapplingAccel = 400f;

	public Vector3 grapplingStartPos = Vector3.zero;

	public VFXGrapplingRope rope { get; private set; }

	public SeamothGrapplingHook hook { get; private set; }

	public FMOD_CustomLoopingEmitter grapplingLoopSound { get; private set; }

	public FMODAsset shootSound { get; private set; }

	public Transform front { get; private set; }

	public GameObject hookPrefab { get; private set; }

	public DamageType damageType { get; set; } = (DamageType)4;


	/// <summary>
	/// If you implement this method in your modded arm handler, the first line should be 'base.Awake()'
	/// </summary>
	public override void Awake()
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		front = ArmServices.main.objectHelper.FindDeepChild(((Component)this).gameObject, "hook").transform;
		hookPrefab = Object.Instantiate<GameObject>(Main.armsGraphics.HookPrefab);
		Object.DestroyImmediate((Object)(object)hookPrefab.GetComponent<GrapplingHook>());
		hook = hookPrefab.AddComponent<SeamothGrapplingHook>();
		((Component)hook).transform.parent = front;
		((Component)hook).transform.localPosition = Vector3.zero;
		((Component)hook).transform.localRotation = Quaternion.identity;
		((Component)hook).transform.localScale = new Vector3(1f, 1f, 1f);
		Object obj = Object.FindObjectOfType(typeof(VFXGrapplingRope));
		rope = (VFXGrapplingRope)(object)((obj is VFXGrapplingRope) ? obj : null);
		rope.origin = front.parent;
		rope.attachPoint = ((Component)hook).transform;
		grapplingLoopSound = ((Component)this).GetComponent<FMOD_CustomLoopingEmitter>();
		shootSound = ScriptableObject.CreateInstance<FMODAsset>();
		shootSound.path = "event:/sub/exo/hook_shoot";
		((Object)shootSound).name = "hook_shoot";
	}

	/// <summary>
	/// If you implement this method in your modded arm handler, the first line should be 'base.Start()'
	/// </summary>
	public override void Start()
	{
	}
}
