using UWE;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ModdedArmsHelper.API;

public class SeamothGrapplingHook : MonoBehaviour
{
	public Rigidbody rb;

	public Collider collision;

	private Collider attachedCollider;

	public FMODAsset hitSound;

	public VFXController fxControl;

	private FixedJoint fixedJoint;

	private bool staticAttached;

	private const float grappleRetrieveSpeed = 10f;

	public bool attached
	{
		get
		{
			if (!((Object)(object)fixedJoint != (Object)null))
			{
				return staticAttached;
			}
			return true;
		}
	}

	public bool flying
	{
		get
		{
			if ((Object)(object)((Component)this).transform.parent == (Object)null)
			{
				return !rb.isKinematic;
			}
			return false;
		}
	}

	public bool resting => ((Component)this).transform.localPosition == Vector3.zero;

	public void Awake()
	{
		rb = ((Component)this).GetComponent<Rigidbody>();
		collision = ((Component)this).GetComponent<Collider>();
		fxControl = ((Component)this).GetComponent<VFXController>();
		fixedJoint = ((Component)this).GetComponent<FixedJoint>();
		hitSound = ScriptableObject.CreateInstance<FMODAsset>();
		hitSound.path = "event:/sub/exo/hook_hit";
		((Object)hitSound).name = "hook_hit";
	}

	public Rigidbody GetTargetRigidbody(GameObject go)
	{
		GameObject val = ApiShims.GetEntityRoot(go);
		if ((Object)(object)val == (Object)null)
		{
			val = go;
		}
		return val.GetComponent<Rigidbody>();
	}

	private void OnCollisionEnter(Collision collisionInfo)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		SeaMoth componentInParent = collisionInfo.gameObject.GetComponentInParent<SeaMoth>();
		SeamothGrapplingHook component = collisionInfo.gameObject.GetComponent<SeamothGrapplingHook>();
		if (staticAttached || (fixedJoint != null && fixedJoint.connectedBody) || (Object)(object)componentInParent != (Object)null || (Object)(object)component != (Object)null || IsPropulsionCannonAmmo(collisionInfo.gameObject))
		{
			return;
		}
		attachedCollider = collisionInfo.collider;
		Rigidbody targetRigidbody = GetTargetRigidbody(collisionInfo.gameObject);
		rb.velocity = Vector3.zero;
		if ((Object)(object)targetRigidbody != (Object)null && JointHelper.ConnectFixed(((Component)this).gameObject, targetRigidbody))
		{
			staticAttached = false;
		}
		else
		{
			staticAttached = true;
			MainGameController instance = MainGameController.Instance;
			if ((Object)(object)instance != (Object)null)
			{
				instance.DeregisterHighFixedTimestepBehavior(this);
			}
			ApiShims.SetIsKinematicAndUpdateInterpolation(rb, true, false);
		}
		Utils.PlayFMODAsset(hitSound, ((Component)this).transform, 5f);
		Vector3 val = default(Vector3);
		int num = 0;
		for (int i = 0; i < collisionInfo.contacts.Length; i++)
		{
			ContactPoint val2 = collisionInfo.contacts[i];
			val = ((num != 0) ? (val + (val2).normal) : (val2).normal);
			num++;
		}
		if (num > 0)
		{
			val /= (float)num;
			Quaternion val3 = Quaternion.LookRotation(((Component)this).transform.forward, val);
			Vector3 eulerAngles = (val3).eulerAngles;
			eulerAngles.z -= 90f;
			((Component)this).transform.eulerAngles = eulerAngles;
		}
		VFXSurface component2 = collisionInfo.gameObject.GetComponent<VFXSurface>();
		VFXSurfaceTypeManager.main.Play(component2, (VFXEventTypes)2, ((Component)this).transform.position, ((Component)this).transform.rotation, (Transform)null);
	}

	private void OnJointConnected(FixedJoint joint)
	{
		fixedJoint = joint;
	}

	private bool IsPropulsionCannonAmmo(GameObject gameObject)
	{
		GameObject val = ApiShims.GetEntityRoot(gameObject);
		if ((Object)(object)val == (Object)null)
		{
			val = gameObject;
		}
		return (Object)(object)val.GetComponent<PropulseCannonAmmoHandler>() != (Object)null;
	}

	private void FixedUpdate()
	{
		bool flag = false;
		if (fixedJoint != null || staticAttached)
		{
			if (fixedJoint != null && fixedJoint.connectedBody)
			{
				flag = true;
			}
			else if (attachedCollider == null || !((Component)attachedCollider).gameObject.activeInHierarchy)
			{
				flag = true;
			}
			else if (IsPropulsionCannonAmmo(((Component)attachedCollider).gameObject))
			{
				flag = true;
			}
		}
		if (flag)
		{
			Debug.Log((object)"disconnect, connected body lost");
			if (fixedJoint != null)
			{
				JointHelper.Disconnect((Joint)(object)fixedJoint, true);
				fixedJoint = null;
			}
			staticAttached = false;
		}
	}

	private void Update()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)((Component)this).transform.parent != (Object)null && !resting)
		{
			((Component)this).transform.localPosition = Vector3.Lerp(((Component)this).transform.localPosition, Vector3.zero, Time.deltaTime * 10f);
			((Component)this).transform.localRotation = Quaternion.Slerp(((Component)this).transform.localRotation, Quaternion.identity, Time.deltaTime * 20f);
		}
	}

	private void OnDisable()
	{
		MainGameController instance = MainGameController.Instance;
		if (!((Object)(object)instance == (Object)null))
		{
			instance.DeregisterHighFixedTimestepBehavior(this);
		}
	}

	public void Release()
	{
		if (fixedJoint != null)
		{
			JointHelper.Disconnect((Joint)(object)fixedJoint, true);
			fixedJoint = null;
		}
		fxControl.StopAndDestroy(0, 1.5f);
		staticAttached = false;
	}

	public void SetFlying(bool isFlying)
	{
		if (isFlying)
		{
			MainGameController instance = MainGameController.Instance;
			if ((Object)(object)instance != (Object)null)
			{
				instance.RegisterHighFixedTimestepBehavior(this);
			}
		}
		else
		{
			MainGameController instance2 = MainGameController.Instance;
			if ((Object)(object)instance2 != (Object)null)
			{
				instance2.DeregisterHighFixedTimestepBehavior(this);
			}
		}
		ApiShims.SetIsKinematicAndUpdateInterpolation(rb, !isFlying, false);
		collision.enabled = isFlying;
		fxControl.Play(0);
	}
}
