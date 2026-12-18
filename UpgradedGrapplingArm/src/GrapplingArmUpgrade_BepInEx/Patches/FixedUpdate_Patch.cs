using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using GrapplingArmUpgrade_BepInEx.Monobehaviours;
using HarmonyLib;
using UnityEngine;

namespace GrapplingArmUpgrade_BepInEx.Patches;

[HarmonyPatch(typeof(ExosuitGrapplingArm))]
internal static class FixedUpdate_Patch
{
	[HarmonyTranspiler]
	[HarmonyPatch("FixedUpdate")]
	private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
	{
		CodeMatch accelerationMatch = new CodeMatch((CodeInstruction i) => i.opcode == OpCodes.Ldc_R4 && (float)i.operand == 15f, null);
		CodeMatch forceMatch = new CodeMatch((CodeInstruction i) => i.opcode == OpCodes.Ldc_R4 && (float)i.operand == 400f, null);
		CodeMatch distanceMatch = new CodeMatch((CodeInstruction i) => i.opcode == OpCodes.Ldc_R4 && (float)i.operand == 35f, null);
		CodeMatcher matcher = new CodeMatcher(instructions, null);

		matcher.MatchForward(false, new CodeMatch[1] { accelerationMatch });
		if (matcher.IsInvalid)
		{
			return instructions;
		}
		matcher.SetInstructionAndAdvance(new CodeInstruction(OpCodes.Ldarg_0, null))
			.Insert(new CodeInstruction[1] { Transpilers.EmitDelegate<Func<ExosuitGrapplingArm, float>>(GetAcceleration) });

		matcher.MatchForward(false, new CodeMatch[1] { forceMatch });
		if (matcher.IsInvalid)
		{
			return instructions;
		}
		matcher.SetInstructionAndAdvance(new CodeInstruction(OpCodes.Ldarg_0, null))
			.Insert(new CodeInstruction[1] { Transpilers.EmitDelegate<Func<ExosuitGrapplingArm, float>>(GetForce) });

		matcher.MatchForward(false, new CodeMatch[1] { distanceMatch });
		if (matcher.IsInvalid)
		{
			return instructions;
		}
		matcher.SetInstructionAndAdvance(new CodeInstruction(OpCodes.Ldarg_0, null))
			.Insert(new CodeInstruction[1] { Transpilers.EmitDelegate<Func<ExosuitGrapplingArm, float>>(GetMaxDistance) });

		return matcher.InstructionEnumeration();
	}

	public static float GetAcceleration(ExosuitGrapplingArm arm)
	{
		float result = 15f;
		if (Main_Plugin.IsEnabled && arm != null && arm.GetComponent<UpgradedArm_Identifier>() != null)
		{
			return Main_Plugin.ExosuitAcceleration.Value;
		}
		return result;
	}

	public static float GetForce(ExosuitGrapplingArm arm)
	{
		float result = 400f;
		if (Main_Plugin.IsEnabled && arm != null && arm.GetComponent<UpgradedArm_Identifier>() != null)
		{
			return Main_Plugin.AttachedObjectAcceleration.Value;
		}
		return result;
	}

	public static float GetMaxDistance(ExosuitGrapplingArm arm)
	{
		float result = 35f;
		if (Main_Plugin.IsEnabled && arm != null && arm.GetComponent<UpgradedArm_Identifier>() != null)
		{
			return Main_Plugin.HookMaxDistance.Value;
		}
		return result;
	}
}
