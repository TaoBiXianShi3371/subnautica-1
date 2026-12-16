using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;

namespace MoonpoolVehicleRepair.Patchers;

[HarmonyPatch(typeof(Vehicle), "UpdateEnergyRecharge")]
internal class Vehicle_UpdateEnergyRecharge_Patch
{
    public static float GetChargeSpeed(float a, float b)
    {
        return Mathf.Min(a, b * Main.config.ChargeSpeedMultiplier);
    }

    [HarmonyTranspiler]
    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        List<CodeInstruction> list = new List<CodeInstruction>(instructions);
        for (int i = 1; i < list.Count; i++)
        {
            CodeInstruction previous = list[i - 1];
            CodeInstruction current = list[i];
            if (current.opcode == OpCodes.Call && previous.opcode == OpCodes.Mul)
            {
                list[i] = new CodeInstruction(OpCodes.Call, typeof(Vehicle_UpdateEnergyRecharge_Patch).GetMethod("GetChargeSpeed"));
                break;
            }
        }
        return list;
    }
}
