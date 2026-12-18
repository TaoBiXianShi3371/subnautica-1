using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace VanillaExpandedLoreFriendly;

[HarmonyPatch(typeof(Knife))]
internal class KnifePatches
{
	[HarmonyPatch("GiveResourceOnDamage")]
	[HarmonyPostfix]
	public static void GiveResourceOnDamage_Postfix(Knife __instance, GameObject target, bool isAlive, bool wasAlive)
	{
		if (!((target) == null) && !isAlive && target.gameObject.name.ToLower().Contains("reaper"))
		{
			Radical.EnsureComponent<VEMeatHarvestCounter>(target).count++;
		}
	}
}
