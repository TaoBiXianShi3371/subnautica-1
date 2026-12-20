using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;

namespace TrfHabitatBuilder;

/// <summary>
/// Doubles construction and deconstruction speed while the TrfBuilder is the held tool.
/// Both vanilla formulas add/subtract Time.deltaTime scaled by the construct interval:
///   Constructable.Construct:      constructedAmount += Time.deltaTime / (count * interval)
///   Constructable.DeconstructAsync (state machine MoveNext):
///                                 constructedAmount -= Time.deltaTime * 2f / (resourceCount * interval)
/// The 2f in DeconstructAsync is vanilla (deconstruction is natively twice as fast as construction)
/// and is left untouched; only the Time.deltaTime getter call is replaced by GetDeltaTime().
/// Vanilla Builder (or any other tool) keeps the original 1x speed.
/// </summary>
internal static class ConstructableSpeed
{
    private const float SpeedMultiplier = 2f;

    private static readonly MethodInfo TimeDeltaTimeGetter =
        AccessTools.PropertyGetter(typeof(Time), nameof(Time.deltaTime));

    private static readonly MethodInfo BoostedDeltaTimeMethod =
        AccessTools.Method(typeof(ConstructableSpeed), nameof(GetDeltaTime));

    public static float GetDeltaTime()
    {
        float deltaTime = Time.deltaTime;
        return TrfBuilderControl.IsHeldByPlayer ? deltaTime * SpeedMultiplier : deltaTime;
    }

    public static IEnumerable<CodeInstruction> ReplaceDeltaTime(IEnumerable<CodeInstruction> instructions, string context)
    {
        if (instructions == null || TimeDeltaTimeGetter == null || BoostedDeltaTimeMethod == null)
        {
            Main.Log?.LogWarning($"Constructable speed boost unavailable in {context}; keeping vanilla speed.");
            return instructions;
        }

        bool copied = !(instructions is List<CodeInstruction>);
        List<CodeInstruction> codes = copied ? new List<CodeInstruction>(instructions) : (List<CodeInstruction>)instructions;
        int replaced = 0;
        for (int i = 0; i < codes.Count; i++)
        {
            CodeInstruction code = codes[i];
            if (code != null && code.opcode == OpCodes.Call && Equals(code.operand, TimeDeltaTimeGetter))
            {
                // Same call opcode and stack effect (static, no args, returns float); keep labels/blocks.
                code.operand = BoostedDeltaTimeMethod;
                replaced++;
            }
        }

        if (replaced == 0)
        {
            Main.Log?.LogWarning($"Constructable speed boost: Time.deltaTime not found in {context}; keeping vanilla speed.");
            return instructions;
        }

        return codes;
    }
}

[HarmonyPatch(typeof(Constructable), nameof(Constructable.Construct))]
internal static class ConstructableConstructSpeedPatch
{
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        try
        {
            return ConstructableSpeed.ReplaceDeltaTime(instructions, "Constructable.Construct");
        }
        catch (Exception e)
        {
            Main.Log?.LogWarning("Constructable.Construct transpiler failed: " + e.Message);
            return instructions;
        }
    }
}

// DeconstructAsync is a C# iterator: its body lives in the compiler-generated state machine MoveNext,
// so the transpiler targets the type named by the [IteratorStateMachine] attribute instead of the stub.
internal static class DeconstructStateMachineAccess
{
    public static readonly MethodBase MoveNextMethod = FindMoveNext();

    private static MethodBase FindMoveNext()
    {
        try
        {
            MethodInfo deconstruct = AccessTools.Method(typeof(Constructable), "DeconstructAsync");
            IteratorStateMachineAttribute attribute = deconstruct != null
                ? deconstruct.GetCustomAttribute<IteratorStateMachineAttribute>(false)
                : null;
            Type stateMachineType = attribute != null ? attribute.StateMachineType : null;
            return stateMachineType != null ? AccessTools.Method(stateMachineType, "MoveNext") : null;
        }
        catch (Exception e)
        {
            Main.Log?.LogWarning("Could not resolve Constructable.DeconstructAsync state machine: " + e.Message);
            return null;
        }
    }
}

[HarmonyPatch]
internal static class ConstructableDeconstructSpeedPatch
{
    [HarmonyPrepare]
    private static bool Prepare()
    {
        if (DeconstructStateMachineAccess.MoveNextMethod != null)
        {
            return true;
        }

        Main.Log?.LogWarning("Constructable.DeconstructAsync state machine not found; deconstruction speed boost disabled.");
        return false;
    }

    [HarmonyTargetMethod]
    private static MethodBase TargetMethod()
    {
        return DeconstructStateMachineAccess.MoveNextMethod;
    }

    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        try
        {
            return ConstructableSpeed.ReplaceDeltaTime(instructions, "Constructable.DeconstructAsync");
        }
        catch (Exception e)
        {
            Main.Log?.LogWarning("Constructable.DeconstructAsync transpiler failed: " + e.Message);
            return instructions;
        }
    }
}
