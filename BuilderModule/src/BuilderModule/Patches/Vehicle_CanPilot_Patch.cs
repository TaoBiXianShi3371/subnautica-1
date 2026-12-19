using HarmonyLib;

namespace BuilderModule.Patches;

[HarmonyPatch(typeof(Vehicle), "CanPilot")]
public static class Vehicle_CanPilot_Patch
{
	[HarmonyPostfix]
	public static void Postfix(Vehicle __instance, ref bool __result)
	{
		if (Player.main != null && Player.main.GetVehicle() == __instance && BuilderComponent.IsModuleActive(__instance) && Builder.isPlacing)
		{
			__result = true;
		}
	}
}
