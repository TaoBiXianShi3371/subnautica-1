using System.Collections.Generic;
using HarmonyLib;

namespace MoreModifiedItems.Patchers;

[HarmonyPatch(typeof(Equipment))]
internal static class EquipmentPatcher
{
	internal static Dictionary<TechType, TechType> OverrideMap = new Dictionary<TechType, TechType>();

	[HarmonyPatch(typeof(Equipment), "GetTechTypeInSlot")]
	[HarmonyPostfix]
	public static void Equipment_GetTechTypeInSlot_Postfix(Equipment __instance, string slot, ref TechType __result)
	{
		if (OverrideMap.TryGetValue(__result, out var value))
		{
			__result = (TechType)(int)value;
		}
	}
}
