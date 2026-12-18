using HarmonyLib;

namespace MAC.WarpShield;

[HarmonyPatch(typeof(PDAScanner), "Unlock")]
public static class PDAScannerUnlockPatch
{
    public static bool Prefix(PDAScanner.EntryData entryData)
    {
        if (entryData != null && entryData.key == TechType.Warper && !KnownTech.Contains(WarpShieldModule.TechTypeID))
        {
            KnownTech.Add(WarpShieldModule.TechTypeID, true);
            ErrorMessage.AddMessage(Localization.Translate("Added blueprint for phasic stabilizer to database"));
        }

        return true;
    }
}
