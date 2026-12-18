using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using GrapplingArmUpgrade_BepInEx.Monobehaviours;
using HarmonyLib;
using UnityEngine;

namespace GrapplingArmUpgrade_BepInEx.Patches;

[HarmonyPatch(typeof(ExosuitGrapplingArm))]
internal static class OnHit_Patch
{
	[HarmonyTranspiler]
	[HarmonyPatch("OnHit")]
	private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
	{
		CodeMatch speedMatch = new CodeMatch((CodeInstruction i) => i.opcode == OpCodes.Ldc_R4 && (float)i.operand == 25f, null);
		CodeMatcher matcher = new CodeMatcher(instructions, null);

		matcher.MatchForward(false, new CodeMatch[1] { speedMatch });
		if (matcher.IsInvalid)
		{
			return instructions;
		}
		matcher.SetInstructionAndAdvance(new CodeInstruction(OpCodes.Ldarg_0, null))
			.Insert(new CodeInstruction[1] { Transpilers.EmitDelegate<Func<ExosuitGrapplingArm, float>>(GetHookSpeed) });

		matcher.MatchForward(false, new CodeMatch[1] { speedMatch });
		if (matcher.IsInvalid)
		{
			return instructions;
		}
		matcher.SetInstructionAndAdvance(new CodeInstruction(OpCodes.Ldarg_0, null))
			.Insert(new CodeInstruction[1] { Transpilers.EmitDelegate<Func<ExosuitGrapplingArm, float>>(GetHookSpeed) });

		return matcher.InstructionEnumeration();
	}

	public static float GetHookSpeed(ExosuitGrapplingArm arm)
	{
		float result = 25f;
		if (Main_Plugin.IsEnabled && arm != null && arm.GetComponent<UpgradedArm_Identifier>() != null)
		{
			return Main_Plugin.InitialHookSpeed.Value;
		}
		return result;
	}
}
