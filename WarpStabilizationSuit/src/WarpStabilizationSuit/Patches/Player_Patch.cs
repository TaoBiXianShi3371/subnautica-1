using HarmonyLib;

namespace WarpStabilizationSuit.Patches;

[HarmonyPatch(typeof(Player))]
internal static class Player_Patch
{
	[HarmonyPatch("Awake")]
	[HarmonyPostfix]
	private static void Awake_Patch()
	{
		PDAScanner.EntryData entry = PDAScanner.GetEntryData(TechType.PrecursorPrisonIonGenerator);
		if (entry != null)
		{
			entry.blueprint = TechType.PrecursorPrisonIonGenerator;
		}
	}
}
