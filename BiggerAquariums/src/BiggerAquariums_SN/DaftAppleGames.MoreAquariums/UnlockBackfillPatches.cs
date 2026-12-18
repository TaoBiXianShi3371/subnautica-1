using HarmonyLib;

namespace DaftAppleGames.MoreAquariums;

/// <summary>
/// The room aquariums unlock when the vanilla Aquarium blueprint is unlocked. Saves that already
/// have the Aquarium blueprint never replay that unlock event, so backfill the four blueprints
/// after the PDA scanner data has been restored.
/// </summary>
[HarmonyPatch(typeof(PDAScanner), "Deserialize")]
internal static class UnlockBackfillPatches
{
	[HarmonyPostfix]
	private static void Postfix()
	{
		if (!KnownTech.Contains(TechType.Aquarium) && !PDAScanner.ContainsCompleteEntry(TechType.AquariumFragment))
		{
			return;
		}
		KnownTech.Add(DeskAquariumPrefab.PrefabInfo.TechType, false);
		KnownTech.Add(DoubleAquariumPrefab.PrefabInfo.TechType, false);
		KnownTech.Add(CornerAquariumPrefab.PrefabInfo.TechType, false);
		KnownTech.Add(SphericalAquariumPrefab.PrefabInfo.TechType, false);
	}
}
