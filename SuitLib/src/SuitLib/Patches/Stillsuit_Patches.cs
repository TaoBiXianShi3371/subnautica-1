using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using SuitLib.API;

namespace SuitLib.Patches;

[HarmonyPatch(typeof(Stillsuit))]
internal static class Stillsuit_Patches
{
    [HarmonyPatch("IEquippable.UpdateEquipped")]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> WaterCaptured_Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        CodeMatch deltaReductionMatch = new CodeMatch(i => i.opcode == OpCodes.Ldc_R4 && (float)i.operand == 1800f);
        CodeMatch deltaMultiplierMatch = new CodeMatch(i => i.opcode == OpCodes.Ldc_R4 && (float)i.operand == 100f);
        CodeMatcher matcher = new CodeMatcher(instructions)
            .MatchForward(false, deltaReductionMatch);
        if (matcher.IsValid)
        {
            matcher.SetInstruction(Transpilers.EmitDelegate<Func<float>>(GetDeltaTimeReduction));
            matcher.MatchForward(false, deltaMultiplierMatch);
            if (matcher.IsValid)
            {
                matcher.SetInstruction(Transpilers.EmitDelegate<Func<float>>(GetDeltaMultiplier));
            }
        }
        return matcher.InstructionEnumeration();
    }

    private static float GetDeltaTimeReduction()
    {
        return AverageStillsuitValue(values => values.stillsuitDeltaTimeReduction, 1800f);
    }

    private static float GetDeltaMultiplier()
    {
        return AverageStillsuitValue(values => values.stillsuitWaterIncreaseMultiplier, 100f);
    }

    private static float AverageStillsuitValue(Func<ModdedSuitsManager.StillsuitValues, float> selector, float vanillaValue)
    {
        float sum = 0f;
        int count = 0;

        List<ModdedSuit> suits = ModdedSuitsManager.ModdedSuitsList;
        for (int i = 0; i < suits.Count; i++)
        {
            ModdedSuit suit = suits[i];
            if (suit == null || suit.stillsuitValues == null)
            {
                continue;
            }
            if (Player_Patches.WearingItem(suit.itemTechType, "Body"))
            {
                sum += selector(suit.stillsuitValues);
                count++;
            }
        }

        List<ModdedGloves> glovesList = ModdedSuitsManager.ModdedGlovesList;
        for (int i = 0; i < glovesList.Count; i++)
        {
            ModdedGloves gloves = glovesList[i];
            if (gloves == null || gloves.stillsuitValues == null)
            {
                continue;
            }
            if (Player_Patches.WearingItem(gloves.itemTechType, "Gloves"))
            {
                sum += selector(gloves.stillsuitValues);
                count++;
            }
        }

        if (count != 0)
        {
            sum /= count;
        }
        return sum != 0f ? sum : vanillaValue;
    }
}
