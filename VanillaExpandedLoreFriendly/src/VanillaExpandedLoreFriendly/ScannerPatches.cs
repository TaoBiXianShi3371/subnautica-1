using HarmonyLib;
using EntryData = PDAScanner.EntryData;

namespace VanillaExpandedLoreFriendly;

[HarmonyPatch(typeof(PDAScanner))]
public static class ScannerPatches
{
	[HarmonyPatch("Unlock")]
	[HarmonyPrefix]
	public static bool Prefix(ref EntryData entryData, ref bool unlockBlueprint)
	{
		if ((int)entryData.key == 4207)
		{
			unlockBlueprint = true;
			entryData.blueprint = Registries.telepad;
		}
		return true;
	}
}
