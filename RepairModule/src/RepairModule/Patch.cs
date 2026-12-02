using HarmonyLib;

namespace RepairModule;

/// <summary>The repair controller is added to the vehicles that can mount the module: Seamoth and PRAWN.</summary>
[HarmonyPatch(typeof(SeaMoth))]
[HarmonyPatch("Start")]
internal static class SeaMoth_Start_Patch
{
	[HarmonyPostfix]
	public static void Postfix(SeaMoth __instance)
	{
		Radical.EnsureComponent<RepairModuleControl>(__instance.gameObject);
	}
}

[HarmonyPatch(typeof(Exosuit))]
[HarmonyPatch("Start")]
internal static class Exosuit_Start_Patch
{
	[HarmonyPostfix]
	public static void Postfix(Exosuit __instance)
	{
		Radical.EnsureComponent<RepairModuleControl>(__instance.gameObject);
	}
}
