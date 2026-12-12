using System.Text;
using FMOD.Studio;
using ModdedArmsHelper.API;
using ModdedArmsHelper.API.ArmHandlers;
using ModdedArmsHelper.API.Interfaces;
using SeamothArms.ArmPrefabs;
using UWE;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SeamothArms.InternalArmHandlers;

internal class InternalDrillArmHandler : DrillArmHandler, ISeamothArm
{
	private bool isResetted;

	private Renderer[] tintRenderers;

	/// <summary>Damage per hit against resource deposits. Stock is 10f; the MK2 request hardcodes 20f (2x).</summary>
	public float miningDamage = 10f;

	/// <summary>Damage per hit against living targets. Stock is 4f; the MK2 request hardcodes 8f (2x).</summary>
	public float creatureDamage = 4f;

	/// <summary>
	/// The game's SubName vehicle-colour system recolours mounted arms to the Seamoth's colour scheme, which
	/// would overwrite the MK2's purple tint. Re-apply it after Start so the arm stays purple once mounted.
	/// </summary>
	public override void Start()
	{
		base.Start();
		tintRenderers = ((Component)this).GetComponentsInChildren<Renderer>(true);
	}

	private void LateUpdate()
	{
		if (tintRenderers == null)
		{
			tintRenderers = ((Component)this).GetComponentsInChildren<Renderer>(true);
		}

		SeamothDrillArmMK2Prefab.ReapplyTint(tintRenderers);
	}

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
		base.drilling = true;
		((FMOD_CustomEmitter)((DrillArmHandler)this).loop).Play();
		cooldownDuration = 0f;
		base.drillTarget = null;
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
		base.drilling = false;
		StopEffects();
		cooldownDuration = 0f;
		return true;
	}

	bool ISeamothArm.OnAltDown()
	{
		return false;
	}

	void ISeamothArm.Update(ref Quaternion aimDirection)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		if (((Vehicle)((ArmHandler)this).seamoth).docked && !isResetted)
		{
			((ArmHandler)this).animator.SetBool("use_tool", false);
			base.drilling = false;
			StopEffects();
			isResetted = true;
		}
		if ((Object)(object)base.drillTarget != (Object)null)
		{
			Bounds encapsulatedAABB = ApiShims.GetEncapsulatedAABB(base.drillTarget, -1);
			Quaternion val = Quaternion.LookRotation(Vector3.Normalize((encapsulatedAABB).center - ((Component)MainCamera.camera).transform.position), Vector3.up);
			base.smoothedDirection = Quaternion.Lerp(base.smoothedDirection, val, Time.deltaTime * 6f);
			aimDirection = base.smoothedDirection;
		}
		else
		{
			base.smoothedDirection = Quaternion.Lerp(base.smoothedDirection, aimDirection, Time.deltaTime * 15f);
			aimDirection = base.smoothedDirection;
		}
	}

	void ISeamothArm.ResetArm()
	{
		((ArmHandler)this).animator.SetBool("use_tool", false);
		base.drilling = false;
		StopEffects();
	}

	public void OnHit()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		if (!((Vehicle)((ArmHandler)this).seamoth).CanPilot() || !((Vehicle)((ArmHandler)this).seamoth).GetPilotingMode())
		{
			return;
		}
		Vector3 zero = Vector3.zero;
		GameObject val = null;
		base.drillTarget = null;
		ApiShims.TraceFPSTargetPosition(((Component)((ArmHandler)this).seamoth).gameObject, base.attackDist, ref val, ref zero, true);
		if ((Object)(object)val == (Object)null)
		{
			InteractionVolumeUser component = ((Component)Player.main).gameObject.GetComponent<InteractionVolumeUser>();
			if ((Object)(object)component != (Object)null && (Object)(object)component.GetMostRecent() != (Object)null)
			{
				val = ((Component)component.GetMostRecent()).gameObject;
			}
		}
		// Never let the drill damage the vehicle it is mounted on (or any of its children). The aim
		// ray starts inside the Seamoth's own collision sphere, and the InteractionVolumeUser fallback
		// can also resolve to a child of the vehicle, so this must be guarded here too.
		if ((Object)(object)val != (Object)null && (Object)(object)val.GetComponentInParent<SeaMoth>() != (Object)null)
		{
			return;
		}
		if (val != null && base.drilling)
		{
			SeamothDrillable val2 = SystemExtensions.FindAncestor<SeamothDrillable>(val);
			((FMOD_CustomEmitter)((DrillArmHandler)this).loopHit).Play();
			if (val2 != null)
			{
				GameObject val3 = default(GameObject);
				val2.OnDrill(((DrillArmHandler)this).fxSpawnPoint.position, ((ArmHandler)this).seamoth, miningDamage, out val3);
				if (val3 == null)
				{
					StopEffects();
				}
				base.drillTarget = val3;
				if ((Object)(object)((DrillArmHandler)this).fxControl.emitters[0].fxPS != (Object)null)
				{
					ParticleSystem.EmissionModule emission = ((DrillArmHandler)this).fxControl.emitters[0].fxPS.emission;
					if (!(emission).enabled)
					{
						((DrillArmHandler)this).fxControl.Play(0);
					}
				}
				return;
			}
			LiveMixin val4 = SystemExtensions.FindAncestor<LiveMixin>(val);
			if (val4 != null)
			{
				val4.IsAlive();
				val4.TakeDamage(creatureDamage, zero, (DamageType)9, (GameObject)null);
				base.drillTarget = val;
			}
			VFXSurface component2 = val.GetComponent<VFXSurface>();
			if ((Object)(object)base.drillFXinstance == (Object)null)
			{
				base.drillFXinstance = VFXSurfaceTypeManager.main.Play(component2, ((DrillArmHandler)this).vfxEventType, ((DrillArmHandler)this).fxSpawnPoint.position, ((DrillArmHandler)this).fxSpawnPoint.rotation, ((DrillArmHandler)this).fxSpawnPoint);
			}
			else if ((Object)(object)component2 != (Object)null && ((DrillArmHandler)this).prevSurfaceType != component2.surfaceType)
			{
				((Component)base.drillFXinstance).GetComponent<VFXLateTimeParticles>().Stop();
				Object.Destroy((Object)(object)((Component)base.drillFXinstance).gameObject, 1.6f);
				base.drillFXinstance = VFXSurfaceTypeManager.main.Play(component2, ((DrillArmHandler)this).vfxEventType, ((DrillArmHandler)this).fxSpawnPoint.position, ((DrillArmHandler)this).fxSpawnPoint.rotation, ((DrillArmHandler)this).fxSpawnPoint);
				((DrillArmHandler)this).prevSurfaceType = component2.surfaceType;
			}
			val.SendMessage("BashHit", (object)this, (SendMessageOptions)1);
		}
		else
		{
			StopEffects();
		}
	}

	private void StopEffects()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)base.drillFXinstance != (Object)null)
		{
			((Component)base.drillFXinstance).GetComponent<VFXLateTimeParticles>().Stop();
			Object.Destroy((Object)(object)((Component)base.drillFXinstance).gameObject, 1.6f);
			base.drillFXinstance = null;
		}
		if ((Object)(object)((DrillArmHandler)this).fxControl.emitters[0].fxPS != (Object)null)
		{
			ParticleSystem.EmissionModule emission = ((DrillArmHandler)this).fxControl.emitters[0].fxPS.emission;
			if ((emission).enabled)
			{
				((DrillArmHandler)this).fxControl.Stop(0);
			}
		}
		((FMOD_CustomEmitter)((DrillArmHandler)this).loop).Stop((STOP_MODE)0);
		((FMOD_CustomEmitter)((DrillArmHandler)this).loopHit).Stop((STOP_MODE)0);
	}

	bool ISeamothArm.HasClaw()
	{
		return false;
	}

	bool ISeamothArm.HasDrill()
	{
		return true;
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

	void ISeamothArm.GetCustomUseText(GameObject activeTarget, TargetObjectType targetObjectType, ref StringBuilder sb, ref HandReticle.TextType textType, ref HandReticle.IconType iconType, ref bool skipSetIcon)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if ((int)targetObjectType == 3)
		{
			GUIHand component = ((Component)Player.main).GetComponent<GUIHand>();
			GUIHand.Send(activeTarget, (HandTargetEventType)1, component);
			iconType = (HandReticle.IconType)7;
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
