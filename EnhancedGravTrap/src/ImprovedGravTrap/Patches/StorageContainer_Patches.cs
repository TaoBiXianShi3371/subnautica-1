using HarmonyLib;
using UnityEngine;

namespace ImprovedGravTrap.Patches;

[HarmonyPatch(typeof(StorageContainer))]
internal class StorageContainer_Patches
{
	[HarmonyPatch("Awake")]
	[HarmonyPostfix]
	private static void Awake_Postfix(StorageContainer __instance)
	{
		if (__instance.GetComponentInParent<EnhancedGravSphere>() == null)
		{
			return;
		}
		__instance.container.isAllowedToAdd = (Pickupable pickupable, bool verbose) => !pickupable.GetTechType().IsEnhancedGravTrap();
	}
}
