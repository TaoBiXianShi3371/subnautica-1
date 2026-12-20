using UWE;
using UnityEngine;

namespace AncientSword;

public class AncientSwordHandler : PlayerTool
{
	public FMODAsset attackSound;

	public FMODAsset underwaterMissSound;

	public FMODAsset surfaceMissSound;

	public DamageType damageType;

	public float damage = 100f;

	public float attackDist = 6f;

	public VFXEventTypes vfxEventType = VFXEventTypes.knife;

	public override string animToolName => "knife";

	public override void OnToolUseAnim(GUIHand hand)
	{
		Vector3 position = default(Vector3);
		GameObject closestObj = null;
		UWE.Utils.TraceFPSTargetPosition(Player.main.gameObject, attackDist, ref closestObj, ref position, true);
		if (closestObj == null)
		{
			InteractionVolumeUser component = Player.main.gameObject.GetComponent<InteractionVolumeUser>();
			if (component != null && component.GetMostRecent() != null)
			{
				closestObj = component.GetMostRecent().gameObject;
			}
		}
		if (closestObj != null)
		{
			LiveMixin liveMixin = closestObj.FindAncestor<LiveMixin>();
			if (IsValidTarget(liveMixin))
			{
				if (liveMixin != null)
				{
					bool wasAlive = liveMixin.IsAlive();
					liveMixin.TakeDamage(damage, position, damageType, null);
					GiveResourceOnDamage(closestObj, liveMixin.IsAlive(), wasAlive);
				}
				Utils.PlayFMODAsset(attackSound, base.transform, 20f);
				VFXSurface component2 = closestObj.GetComponent<VFXSurface>();
				Vector3 val4 = MainCameraControl.main.transform.eulerAngles + new Vector3(300f, 90f, 0f);
				VFXSurfaceTypeManager.main.Play(component2, vfxEventType, position, Quaternion.Euler(val4), Player.main.transform);
			}
			else
			{
				closestObj = null;
			}
		}
		if (closestObj == null && hand.GetActiveTarget() == null)
		{
			if (Player.main.IsUnderwater())
			{
				Utils.PlayFMODAsset(underwaterMissSound, base.transform, 20f);
			}
			else
			{
				Utils.PlayFMODAsset(surfaceMissSound, base.transform, 20f);
			}
		}
	}

	private static bool IsValidTarget(LiveMixin liveMixin)
	{
		if (liveMixin == null)
		{
			return true;
		}
		if (liveMixin.weldable)
		{
			return false;
		}
		if (!liveMixin.knifeable)
		{
			return false;
		}
		return liveMixin.GetComponent<EscapePod>() == null;
	}

	protected virtual int GetUsesPerHit()
	{
		return 1;
	}

	private void GiveResourceOnDamage(GameObject target, bool isAlive, bool wasAlive)
	{
		TechType techType = CraftData.GetTechType(target);
		HarvestType harvestType = TechData.GetHarvestType(techType);
		if (techType == TechType.Creepvine)
		{
			GoalManager.main.OnCustomGoalEvent("Cut_Creepvine");
		}
		if ((harvestType == HarvestType.DamageAlive && wasAlive) || (harvestType == HarvestType.DamageDead && !isAlive))
		{
			int num = 1;
			if (harvestType == HarvestType.DamageAlive && !isAlive)
			{
				num += TechData.GetHarvestFinalCutBonus(techType);
			}
			TechType harvestOutput = TechData.GetHarvestOutput(techType);
			if (harvestOutput != TechType.None)
			{
				CraftData.AddToInventory(harvestOutput, num, false, false);
			}
		}
	}
}
