using HarmonyLib;
using WarpChip.Monobehaviours;

namespace WarpChip.Patches;

[HarmonyPatch(typeof(Vehicle))]
internal class VehiclePatches
{
	[HarmonyPatch("Awake")]
	[HarmonyPrefix]
	public static void Prefix(Vehicle __instance)
	{
		Radical.EnsureComponent<TelePingVehicleInstance>(__instance.gameObject);
	}
}
