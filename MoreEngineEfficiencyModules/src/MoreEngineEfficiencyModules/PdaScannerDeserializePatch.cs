using System;
using HarmonyLib;

namespace MoreEngineEfficiencyModules;

/// <summary>
/// Both blueprints hang off TechType.BaseUpgradeConsole through the analysis table, which the game only
/// consults at the moment the console is unlocked/analysed. Saves that already know the console never
/// trigger that lookup for newly added TechTypes, so grant the blueprints quietly after loading.
/// </summary>
[HarmonyPatch(typeof(PDAScanner), "Deserialize")]
internal static class PdaScannerDeserializePatch
{
    [HarmonyPostfix]
    private static void Postfix()
    {
        try
        {
            if (!KnownTech.Contains(TechType.BaseUpgradeConsole))
            {
                return;
            }

            if (VehiclePowerUpgradeModuleMK2.thisTechType != TechType.None
                && !KnownTech.Contains(VehiclePowerUpgradeModuleMK2.thisTechType))
            {
                KnownTech.Add(VehiclePowerUpgradeModuleMK2.thisTechType, false);
            }

            if (VehiclePowerUpgradeModuleMK3.thisTechType != TechType.None
                && !KnownTech.Contains(VehiclePowerUpgradeModuleMK3.thisTechType))
            {
                KnownTech.Add(VehiclePowerUpgradeModuleMK3.thisTechType, false);
            }
        }
        catch (Exception)
        {
            // Never break save loading because of a blueprint grant.
        }
    }
}
