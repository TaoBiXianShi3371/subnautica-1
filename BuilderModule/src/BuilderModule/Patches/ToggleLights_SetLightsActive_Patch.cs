using HarmonyLib;

namespace BuilderModule.Patches;

/// <summary>
/// While the builder module is selected, RightHand is used to open the builder menu on vehicles.
/// Block only the player-driven light toggle (ToggleLights.CheckLightToggle); automatic
/// power-loss light shutoff (SetLightsActive(false)) must keep working.
/// </summary>
[HarmonyPatch(typeof(ToggleLights), "CheckLightToggle")]
internal class ToggleLights_SetLightsActive_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(ToggleLights __instance)
	{
		Vehicle vehicle = __instance.GetComponentInParent<Vehicle>();
		if (vehicle != null && BuilderComponent.IsModuleActive(vehicle))
		{
			return false;
		}
		return true;
	}
}
