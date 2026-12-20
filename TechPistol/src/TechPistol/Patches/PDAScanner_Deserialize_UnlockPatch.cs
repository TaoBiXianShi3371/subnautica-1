using System;
using HarmonyLib;
using TechPistol.Module;

namespace TechPistol.Patches;

/// <summary>
/// Grants the TechPistol blueprint to existing saves that already know the Workbench.
/// Player.Deserialize restores KnownTech before PDAScanner, so this postfix sees both.
/// Saves without the Workbench stay locked and must still scan the fragments.
/// </summary>
[HarmonyPatch(typeof(PDAScanner), "Deserialize")]
internal static class PDAScanner_Deserialize_UnlockPatch
{
    [HarmonyPostfix]
    private static void Postfix()
    {
        try
        {
            PistolPrefab pistol = Main.Pistol;
            if (pistol == null)
            {
                return;
            }

            TechType pistolTechType = pistol.Info.TechType;
            if (pistolTechType == TechType.None || KnownTech.Contains(pistolTechType))
            {
                return;
            }

            if (!KnownTech.Contains(TechType.Workbench))
            {
                return;
            }

            KnownTech.Add(pistolTechType, false);
            Main.Log?.LogInfo("Unlocked TechPistol blueprint for a save that already knows the Workbench.");
        }
        catch (Exception ex)
        {
            Main.Log?.LogWarning("Could not unlock TechPistol blueprint on load: " + ex.Message);
        }
    }
}
