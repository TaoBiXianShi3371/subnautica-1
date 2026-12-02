using System.Text;
using FMOD.Studio;
using ModdedArmsHelper.API;
using ModdedArmsHelper.API.ArmHandlers;
using ModdedArmsHelper.API.Interfaces;
using UWE;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SeamothArms.InternalArmHandlers;

internal class InternalGrapplingArmHandler : SeamothGrapplingArmHandler, ISeamothArm
{
	GameObject ISeamothArm.GetGameObject()
	{
		return ((Component)this).gameObject;
	}

	GameObject ISeamothArm.GetInteractableRoot(GameObject target)
	{
		return null;
	}

	void ISeamothArm.SetSide(SeamothArm arm)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if ((int)arm == 2)
		{
			((Component)this).transform.localScale = new Vector3(-0.8f, 0.8f, 0.8f);
		}
		else
		{
			((Component)this).transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
		}
	}

	bool ISeamothArm.OnUseDown(out float cooldownDuration)
	{
		((ArmHandler)this).animator.SetBool("use_tool", true);
		if (!((SeamothGrapplingArmHandler)this).rope.isLaunching)
		{
			((SeamothGrapplingArmHandler)this).rope.LaunchHook(base.maxDistance);
		}
		cooldownDuration = 2f;
		return true;
	}

	bool ISeamothArm.OnUseHeld(out float cooldownDuration)
	{
		cooldownDuration = 0f;
		return false;
	}

	bool ISeamothArm.OnUseUp(out float cooldownDuration)
	{
		((ArmHandler)this).animator.SetBool("use_tool", false);
		ResetHook();
		cooldownDuration = 0f;
		return true;
	}

	bool ISeamothArm.OnAltDown()
	{
		return false;
	}

	void ISeamothArm.Update(ref Quaternion aimDirection)
	{
	}

	void ISeamothArm.ResetArm()
	{
		((ArmHandler)this).animator.SetBool("use_tool", false);
		ResetHook();
	}

	private void OnDestroy()
	{
		if (((SeamothGrapplingArmHandler)this).hook)
		{
			Object.Destroy((Object)(object)((Component)((SeamothGrapplingArmHandler)this).hook).gameObject);
		}
		if ((Object)(object)((SeamothGrapplingArmHandler)this).rope != (Object)null)
		{
			Object.Destroy((Object)(object)((Component)((SeamothGrapplingArmHandler)this).rope).gameObject);
		}
	}

	private void ResetHook()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		((SeamothGrapplingArmHandler)this).rope.Release();
		((SeamothGrapplingArmHandler)this).hook.Release();
		((SeamothGrapplingArmHandler)this).hook.SetFlying(false);
		((Component)((SeamothGrapplingArmHandler)this).hook).transform.parent = ((SeamothGrapplingArmHandler)this).front;
		((Component)((SeamothGrapplingArmHandler)this).hook).transform.localScale = new Vector3(1f, 1f, 1f);
	}

	public void OnHit()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		((Component)((SeamothGrapplingArmHandler)this).hook).transform.parent = null;
		((Component)((SeamothGrapplingArmHandler)this).hook).transform.position = ((Component)((SeamothGrapplingArmHandler)this).front).transform.position;
		((SeamothGrapplingArmHandler)this).hook.SetFlying(true);
		GameObject val = null;
		Vector3 val2 = default(Vector3);
		ApiShims.TraceFPSTargetPosition(((Component)((ArmHandler)this).seamoth).gameObject, 100f, ref val, ref val2, false);
		if ((Object)(object)val == (Object)null || (Object)(object)val == (Object)(object)((Component)((SeamothGrapplingArmHandler)this).hook).gameObject)
		{
			val2 = ((Component)MainCamera.camera).transform.position + ((Component)MainCamera.camera).transform.forward * 25f;
		}
		Vector3 val3 = Vector3.Normalize(val2 - ((Component)((SeamothGrapplingArmHandler)this).hook).transform.position);
		((SeamothGrapplingArmHandler)this).hook.rb.velocity = val3 * 25f;
		Utils.PlayFMODAsset(((SeamothGrapplingArmHandler)this).shootSound, ((SeamothGrapplingArmHandler)this).front, 15f);
		base.grapplingStartPos = ((Component)((ArmHandler)this).seamoth).transform.position;
	}

	public void FixedUpdate()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (((SeamothGrapplingArmHandler)this).hook.attached)
		{
			((FMOD_CustomEmitter)((SeamothGrapplingArmHandler)this).grapplingLoopSound).Play();
			Vector3 val = ((Component)((SeamothGrapplingArmHandler)this).hook).transform.position - ((SeamothGrapplingArmHandler)this).front.position;
			Vector3 val2 = Vector3.Normalize(val);
			if ((val).magnitude > 1f)
			{
				if (!IsUnderwater() && ((Component)((ArmHandler)this).seamoth).transform.position.y + 0.2f >= base.grapplingStartPos.y)
				{
					val2.y = Mathf.Min(val2.y, 0f);
				}
				((Component)((ArmHandler)this).seamoth).GetComponent<Rigidbody>().AddForce(val2 * base.seamothGrapplingAccel, (ForceMode)5);
				((Component)((SeamothGrapplingArmHandler)this).hook).GetComponent<Rigidbody>().AddForce(-val2 * 400f, (ForceMode)0);
			}
			((SeamothGrapplingArmHandler)this).rope.SetIsHooked();
			return;
		}
		if (((SeamothGrapplingArmHandler)this).rope && ((SeamothGrapplingArmHandler)this).rope.isHooked)
		{
			ResetHook();
			((FMOD_CustomEmitter)((SeamothGrapplingArmHandler)this).grapplingLoopSound).Play();
			return;
		}
		if (((SeamothGrapplingArmHandler)this).hook.flying)
		{
			Vector3 val3 = ((Component)((SeamothGrapplingArmHandler)this).hook).transform.position - ((SeamothGrapplingArmHandler)this).front.position;
			if ((val3).magnitude > base.maxDistance)
			{
				ResetHook();
			}
			((FMOD_CustomEmitter)((SeamothGrapplingArmHandler)this).grapplingLoopSound).Play();
		}
		else
		{
			((FMOD_CustomEmitter)((SeamothGrapplingArmHandler)this).grapplingLoopSound).Stop((STOP_MODE)0);
		}
		((FMOD_CustomEmitter)((SeamothGrapplingArmHandler)this).grapplingLoopSound).Stop((STOP_MODE)0);
	}

	bool ISeamothArm.HasClaw()
	{
		return false;
	}

	bool ISeamothArm.HasDrill()
	{
		return false;
	}

	bool ISeamothArm.HasPropCannon()
	{
		return false;
	}

	void ISeamothArm.SetRotation(SeamothArm arm, bool isDocked)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)((ArmHandler)this).seamoth == (Object)null)
		{
			return;
		}
		if (isDocked)
		{
			if (((Component)((ArmHandler)this).seamoth).GetComponentInParent<SubRoot>().isCyclops)
			{
				if ((int)arm == 2)
				{
					((Component)this).transform.localRotation = Quaternion.Euler(32f, 336f, 310f);
				}
				else
				{
					((Component)this).transform.localRotation = Quaternion.Euler(32f, 24f, 50f);
				}
			}
			else
			{
				((Component)this).transform.localRotation = Quaternion.Euler(346f, 0f, 0f);
			}
		}
		else
		{
			((Component)this).transform.localRotation = Quaternion.Euler(346f, 0f, 0f);
		}
	}

	float ISeamothArm.GetEnergyCost()
	{
		return base.energyCost;
	}

	private bool IsUnderwater()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (((Component)((ArmHandler)this).seamoth).transform.position.y < ((ArmHandler)this).worldForces.waterDepth + 2f)
		{
			return !((Vehicle)((ArmHandler)this).seamoth).precursorOutOfWater;
		}
		return false;
	}

	public bool GetIsGrappling()
	{
		if ((Object)(object)((SeamothGrapplingArmHandler)this).hook != (Object)null)
		{
			return ((SeamothGrapplingArmHandler)this).hook.attached;
		}
		return false;
	}

	void ISeamothArm.GetCustomUseText(GameObject activeTarget, TargetObjectType targetObjectType, ref StringBuilder sb, ref HandReticle.TextType textType, ref HandReticle.IconType iconType, ref bool skipSetIcon)
	{
	}

	void ISeamothArm.OnArmSlotToggled(SeamothArm arm, bool state)
	{
	}
}
