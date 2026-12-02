using System.Collections;
using System.Text;
using ModdedArmsHelper.API;
using ModdedArmsHelper.API.ArmHandlers;
using ModdedArmsHelper.API.Interfaces;
using UWE;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SeamothArms.InternalArmHandlers;

internal class InternalClawArmHandler : ClawArmHandler, ISeamothArm
{
	GameObject ISeamothArm.GetGameObject()
	{
		return ((Component)this).gameObject;
	}

	GameObject ISeamothArm.GetInteractableRoot(GameObject target)
	{
		Pickupable componentInParent = target.GetComponentInParent<Pickupable>();
		if ((Object)(object)componentInParent != (Object)null && componentInParent.isPickupable)
		{
			return ((Component)componentInParent).gameObject;
		}
		PickPrefab componentProfiled = SystemExtensions.GetComponentProfiled<PickPrefab>(target);
		if ((Object)(object)componentProfiled != (Object)null)
		{
			return ((Component)componentProfiled).gameObject;
		}
		BreakableResource componentInParent2 = target.GetComponentInParent<BreakableResource>();
		if ((Object)(object)componentInParent2 != (Object)null)
		{
			return ((Component)componentInParent2).gameObject;
		}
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
		return TryUse(out cooldownDuration);
	}

	bool ISeamothArm.OnUseHeld(out float cooldownDuration)
	{
		return TryUse(out cooldownDuration);
	}

	bool ISeamothArm.OnUseUp(out float cooldownDuration)
	{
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
	}

	private bool TryUse(out float cooldownDuration)
	{
		if (Time.time - base.timeUsed >= base.cooldownTime)
		{
			Pickupable val = null;
			PickPrefab val2 = null;
			GameObject activeTarget = ArmServices.main.GetActiveTarget(((ArmHandler)this).seamoth);
			if (activeTarget != null)
			{
				val = activeTarget.GetComponent<Pickupable>();
				val2 = activeTarget.GetComponent<PickPrefab>();
			}
			if (!((Object)(object)val != (Object)null) || !val.isPickupable)
			{
				if ((Object)(object)val2 != (Object)null)
				{
					((ArmHandler)this).animator.SetTrigger("use_tool");
					base.cooldownTime = (cooldownDuration = base.cooldownPickup);
					return true;
				}
				((ArmHandler)this).animator.SetTrigger("bash");
				base.cooldownTime = (cooldownDuration = base.cooldownPunch);
				((ClawArmHandler)this).fxControl.Play(0);
				return true;
			}
			if (ArmServices.main.GetRoomForItem(((ArmHandler)this).seamoth, val) != null)
			{
				((ArmHandler)this).animator.SetTrigger("use_tool");
				base.cooldownTime = (cooldownDuration = base.cooldownPickup);
				base.shownNoRoomNotification = false;
				return true;
			}
			if (!base.shownNoRoomNotification)
			{
				ErrorMessage.AddMessage(Language.main.Get("ContainerCantFit"));
				base.shownNoRoomNotification = true;
			}
		}
		cooldownDuration = 0f;
		return false;
	}

	public void OnHit()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		if (!((Vehicle)((ArmHandler)this).seamoth).CanPilot() || !((Vehicle)((ArmHandler)this).seamoth).GetPilotingMode())
		{
			return;
		}
		Vector3 val = default(Vector3);
		GameObject val2 = null;
		ApiShims.TraceFPSTargetPosition(((Component)((ArmHandler)this).seamoth).gameObject, 6.5f, ref val2, ref val, true);
		if ((Object)(object)val2 == (Object)null)
		{
			InteractionVolumeUser component = ((Component)Player.main).gameObject.GetComponent<InteractionVolumeUser>();
			if ((Object)(object)component != (Object)null && (Object)(object)component.GetMostRecent() != (Object)null)
			{
				val2 = ((Component)component.GetMostRecent()).gameObject;
			}
		}
		if (val2 != null)
		{
			LiveMixin val3 = SystemExtensions.FindAncestor<LiveMixin>(val2);
			if (val3 != null)
			{
				val3.IsAlive();
				val3.TakeDamage(50f, val, (DamageType)0, (GameObject)null);
				Utils.PlayFMODAsset(((ClawArmHandler)this).hitFishSound, ((ClawArmHandler)this).front, 50f);
			}
			else
			{
				Utils.PlayFMODAsset(((ClawArmHandler)this).hitTerrainSound, ((ClawArmHandler)this).front, 50f);
			}
			VFXSurface component2 = val2.GetComponent<VFXSurface>();
			Vector3 val4 = ((Component)MainCameraControl.main).transform.eulerAngles + new Vector3(300f, 90f, 0f);
			VFXSurfaceTypeManager.main.Play(component2, ((ClawArmHandler)this).vfxEventType, val, Quaternion.Euler(val4), ((Component)((ArmHandler)this).seamoth).gameObject.transform);
			val2.SendMessage("BashHit", (object)this, (SendMessageOptions)1);
		}
	}

	public void OnPickup()
	{
		GameObject activeTarget = ArmServices.main.GetActiveTarget(((ArmHandler)this).seamoth);
		if (activeTarget != null)
		{
			Pickupable component = activeTarget.GetComponent<Pickupable>();
			PickPrefab component2 = activeTarget.GetComponent<PickPrefab>();
			((MonoBehaviour)this).StartCoroutine(OnPickupAsync(component, component2));
		}
	}

	private IEnumerator OnPickupAsync(Pickupable pickupable, PickPrefab pickPrefab)
	{
		ItemsContainer roomForItem = ArmServices.main.GetRoomForItem(((ArmHandler)this).seamoth, pickupable);
		if ((Object)(object)pickupable != (Object)null && pickupable.isPickupable && roomForItem.HasRoomFor(pickupable))
		{
			pickupable.Initialize();
			InventoryItem val = new InventoryItem(pickupable);
			roomForItem.UnsafeAdd(val);
			Utils.PlayFMODAsset(((ClawArmHandler)this).pickupSound, ((ClawArmHandler)this).front, 5f);
		}
		else if ((Object)(object)pickPrefab != (Object)null)
		{
			TaskResult<bool> result = new TaskResult<bool>();
			yield return pickPrefab.AddToContainerAsync(roomForItem, result);
			if ((Object)(object)pickPrefab != (Object)null && result.Get())
			{
				pickPrefab.SetPickedUp();
			}
		}
	}

	bool ISeamothArm.HasClaw()
	{
		return true;
	}

	bool ISeamothArm.HasDrill()
	{
		return false;
	}

	bool ISeamothArm.HasPropCannon()
	{
		return false;
	}

	float ISeamothArm.GetEnergyCost()
	{
		return base.energyCost;
	}

	void ISeamothArm.SetRotation(SeamothArm arm, bool isDocked)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Invalid comparison between Unknown and I4
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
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
					((Component)this).transform.localRotation = Quaternion.Euler(37f, 327f, 300f);
				}
				else
				{
					((Component)this).transform.localRotation = Quaternion.Euler(37f, 33f, 60f);
				}
			}
			else if ((int)arm == 2)
			{
				((Component)this).transform.localRotation = Quaternion.Euler(20f, 352f, 20f);
			}
			else
			{
				((Component)this).transform.localRotation = Quaternion.Euler(20f, 8f, 340f);
			}
		}
		else if ((int)arm == 2)
		{
			((Component)this).transform.localRotation = Quaternion.Euler(355f, 343f, 19f);
		}
		else
		{
			((Component)this).transform.localRotation = Quaternion.Euler(355f, 17f, 341f);
		}
	}

	void ISeamothArm.GetCustomUseText(GameObject activeTarget, TargetObjectType targetObjectType, ref StringBuilder sb, ref HandReticle.TextType textType, ref HandReticle.IconType iconType, ref bool skipSetIcon)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)targetObjectType == 2)
		{
			TechType techType = activeTarget.GetComponent<Pickupable>().GetTechType();
			textType = (HandReticle.TextType)0;
			iconType = (HandReticle.IconType)2;
			sb.Length = 0;
			sb.AppendLine(LanguageCache.GetPickupText(techType));
		}
		else if ((int)targetObjectType == 1)
		{
			GUIHand component = ((Component)Player.main).GetComponent<GUIHand>();
			GUIHand.Send(activeTarget, (HandTargetEventType)1, component);
			iconType = (HandReticle.IconType)2;
		}
		else if ((int)targetObjectType == 0)
		{
			iconType = (HandReticle.IconType)1;
		}
	}

	void ISeamothArm.OnArmSlotToggled(SeamothArm arm, bool state)
	{
	}
}
