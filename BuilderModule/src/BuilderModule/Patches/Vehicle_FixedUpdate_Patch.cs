using HarmonyLib;

namespace BuilderModule.Patches;

[HarmonyPatch(typeof(Vehicle), "FixedUpdate")]
public static class Vehicle_FixedUpdate_Patch
{
	[HarmonyPrefix]
	public static void Prefix(Vehicle __instance)
	{
		if (Player.main != null && Player.main.GetVehicle() == __instance && BuilderComponent.IsModuleActive(__instance) && FPSInputModule.current != null)
		{
			FPSInputModule.current.lockMovement = false;
		}
	}
}
