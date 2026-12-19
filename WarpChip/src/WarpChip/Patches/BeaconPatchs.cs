using HarmonyLib;
using WarpChip.Monobehaviours;

namespace WarpChip.Patches;

[HarmonyPatch(typeof(Beacon))]
internal class BeaconPatchs
{
	[HarmonyPatch("Throw")]
	[HarmonyPostfix]
	public static void Postfix(Beacon __instance)
	{
		if (__instance.TryGetComponent<TelePingBeaconInstance>(out TelePingBeaconInstance telePingBeaconInstance) && Player.main != null)
		{
			telePingBeaconInstance.precursorOutOfWater = Player.main.precursorOutOfWater;
		}
	}
}
