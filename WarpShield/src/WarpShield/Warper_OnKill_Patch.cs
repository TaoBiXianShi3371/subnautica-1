using HarmonyLib;

namespace MAC.WarpShield;

[HarmonyPatch(typeof(Warper), "OnKill")]
public class Warper_OnKill_Patch
{
    [HarmonyPrefix]
    public static bool Prefix()
    {
        KnownTech.Add(WarpShieldModule.TechTypeID, true);
        return true;
    }
}
