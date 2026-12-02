using System.Collections.Generic;
using System.Text;
using ModdedArmsHelper.API;
using ModdedArmsHelper.API.ArmHandlers;
using ModdedArmsHelper.API.Interfaces;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SeamothArms.InternalArmHandlers;

internal class InternalPropulsionArmHandler : PropulsionArmHandler, ISeamothArm
{
	public override void Start()
	{
	}

	GameObject ISeamothArm.GetGameObject()
	{
		return ((Component)this).gameObject;
	}

	GameObject ISeamothArm.GetInteractableRoot(GameObject target)
	{
		if (((PropulsionArmHandler)this).propulsionCannon.ValidateObject(target))
		{
			return target;
		}
		return null;
	}

	void ISeamothArm.SetSide(SeamothArm arm)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if ((int)arm == 2)
		{
			((Component)this).transform.localScale = new Vector3(-0.8f, 0.8f, 0.8f);
			((PropulsionArmHandler)this).propulsionCannon.localObjectOffset = new Vector3(0.75f, 0f, 0f);
		}
		else
		{
			((Component)this).transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
			((PropulsionArmHandler)this).propulsionCannon.localObjectOffset = new Vector3(-0.75f, 0f, 0f);
		}
	}

	bool ISeamothArm.OnUseDown(out float cooldownDuration)
	{
		base.usingTool = true;
		cooldownDuration = 1f;
		return ((PropulsionArmHandler)this).propulsionCannon.OnShoot();
	}

	bool ISeamothArm.OnUseHeld(out float cooldownDuration)
	{
		cooldownDuration = 0f;
		return false;
	}

	bool ISeamothArm.OnUseUp(out float cooldownDuration)
	{
		base.usingTool = false;
		cooldownDuration = 0f;
		return true;
	}

	bool ISeamothArm.OnAltDown()
	{
		if (((PropulsionArmHandler)this).propulsionCannon.IsGrabbingObject())
		{
			((PropulsionArmHandler)this).propulsionCannon.ReleaseGrabbedObject();
		}
		else if ((Object)(object)((ArmHandler)this).seamoth != (Object)null && ((PropulsionArmHandler)this).propulsionCannon.HasChargeForShot())
		{
			List<IItemsContainer> list = new List<IItemsContainer>();
			((Vehicle)((ArmHandler)this).seamoth).GetAllStorages(list);
			if (list.Count < 1)
			{
				ErrorMessage.AddMessage(Language.main.Get("SeamothPropulsionCannonNoContainers"));
			}
			else if (!((PropulsionArmHandler)this).propulsionCannon.OnReload(list))
			{
				ErrorMessage.AddMessage(Language.main.Get("SeamothPropulsionCannonNoItems"));
			}
		}
		return true;
	}

	void ISeamothArm.Update(ref Quaternion aimDirection)
	{
		((PropulsionArmHandler)this).propulsionCannon.usingCannon = base.usingTool;
		((PropulsionArmHandler)this).propulsionCannon.UpdateActive();
	}

	void ISeamothArm.ResetArm()
	{
		((PropulsionArmHandler)this).propulsionCannon.usingCannon = (base.usingTool = false);
		((PropulsionArmHandler)this).propulsionCannon.ReleaseGrabbedObject();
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
		return true;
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
				((Component)this).transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
			}
		}
		else
		{
			((Component)this).transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
		}
	}

	float ISeamothArm.GetEnergyCost()
	{
		return 0f;
	}

	void ISeamothArm.GetCustomUseText(GameObject activeTarget, TargetObjectType targetObjectType, ref StringBuilder sb, ref HandReticle.TextType textType, ref HandReticle.IconType iconType, ref bool skipSetIcon)
	{
		sb.AppendLine(LanguageCache.GetButtonFormat("PropulsionCannonToRelease", (GameInput.Button)13));
		skipSetIcon = true;
	}

	void ISeamothArm.OnArmSlotToggled(SeamothArm arm, bool state)
	{
	}
}
