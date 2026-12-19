using HarmonyLib;

namespace WarpChip;

[HarmonyPatch(typeof(PDAScanner))]
public static class PDAScannerUnlockPatch
{
	[HarmonyPatch("Unlock")]
	[HarmonyPostfix]
	public static void Postfix(PDAScanner.EntryData entryData)
	{
		if (entryData != null && entryData.key == TechType.Warper && WarpChipItem.thisTechType != TechType.None && !KnownTech.Contains(WarpChipItem.thisTechType))
		{
			KnownTech.Add(WarpChipItem.thisTechType, true);
			ErrorMessage.AddMessage(Localization.Translate("synthesized blueprint for warp chip"));
		}
	}
}
