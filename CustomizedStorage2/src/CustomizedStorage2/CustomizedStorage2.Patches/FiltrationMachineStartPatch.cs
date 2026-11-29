using HarmonyLib;

namespace CustomizedStorage2.Patches;

[HarmonyPatch(typeof(FiltrationMachine), "Start")]
internal static class FiltrationMachineStartPatch
{
	[HarmonyPrefix]
	private static void Prefix(FiltrationMachine __instance)
	{
		StorageSizing.ApplyFiltration(__instance);
	}
}
