using HarmonyLib;

namespace CyclopsLaserCannonModule.Patch;

[HarmonyPatch(typeof(PDAScanner))]
[HarmonyPatch("Unlock")]
public static class PDAScanner_Unlock_Patch
{
	public static bool Prefix(PDAScanner.EntryData entryData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if ((int)entryData.key == 4226 && !KnownTech.Contains(CannonPrefab.TechTypeID))
		{
			KnownTech.Add(CannonPrefab.TechTypeID, true);
			ErrorMessage.AddMessage(Localization.Translate(Localization.UnlockMessage));
		}
		return true;
	}
}
