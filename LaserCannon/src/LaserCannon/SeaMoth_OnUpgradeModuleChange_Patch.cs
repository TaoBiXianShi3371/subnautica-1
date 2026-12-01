using HarmonyLib;
using UnityEngine;

namespace LaserCannon;

[HarmonyPatch(typeof(SeaMoth))]
[HarmonyPatch("OnUpgradeModuleChange")]
public class SeaMoth_OnUpgradeModuleChange_Patch
{
	[HarmonyPostfix]
	private static void Postfix(SeaMoth __instance, int slotID, TechType techType, bool added)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (added && LaserVariant.FromTechType(techType) != null)
		{
			// All three tiers share one component. OnEnable re-reads the slot and the tier, which also
			// covers swapping the module for a different tier while one is already installed.
			LaserCannonControl control = Radical.EnsureComponent<LaserCannonControl>(((Component)__instance).gameObject);
			control.moduleSlotID = slotID;
			control.OnEnable();
		}
	}
}
