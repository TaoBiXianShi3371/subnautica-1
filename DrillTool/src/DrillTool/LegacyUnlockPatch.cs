using System;
using HarmonyLib;

namespace DrillTool;

/// <summary>
/// The drill tool blueprint is unlocked through the analysis entry attached to TechType.Seamoth
/// (see DrillToolAuthoring.Register). The game only evaluates that entry at the moment the
/// Seamoth blueprint is unlocked, so saves that already know the Seamoth before this version
/// was installed never receive the drill tool blueprint. Grant it quietly on load instead.
/// </summary>
[HarmonyPatch(typeof(PDAScanner), "Deserialize")]
internal static class LegacyUnlockPatch
{
    [HarmonyPostfix]
    private static void Postfix()
    {
        try
        {
            TechType drillTool = DrillToolAuthoring.Info.TechType;
            if (drillTool == TechType.None || KnownTech.Contains(drillTool))
            {
                return;
            }

            if (KnownTech.Contains(TechType.Seamoth))
            {
                KnownTech.Add(drillTool, false);
            }
        }
        catch (Exception)
        {
            // Never break save loading because of a blueprint grant.
        }
    }
}
