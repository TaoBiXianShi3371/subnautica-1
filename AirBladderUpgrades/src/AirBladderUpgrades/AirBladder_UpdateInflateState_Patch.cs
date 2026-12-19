using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;

namespace AirBladderUpgrades;

[HarmonyPatch(typeof(AirBladder))]
[HarmonyPatch("UpdateInflateState")]
public static class AirBladder_UpdateInflateState_Patch
{
    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        List<CodeInstruction> list = instructions.ToList();
        CodeMatcher matcher = new CodeMatcher(list)
            .MatchForward(true, new CodeMatch(OpCodes.Call, AccessTools.PropertyGetter(typeof(Time), "deltaTime")));
        if (matcher.IsInvalid)
        {
            return list;
        }
        matcher.Advance(1)
            .SetAndAdvance(OpCodes.Ldarg_0, null)
            .Insert(new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(UpgradeData), "GetOxygenConsumption", new[] { typeof(AirBladder) })));
        return matcher.InstructionEnumeration();
    }
}
