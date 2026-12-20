using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;

namespace UpgradedJumpJetModule;

[HarmonyPatch(typeof(Exosuit))]
internal static class Exosuit_OverrideAcceleration_Patch
{
	[HarmonyTranspiler]
	[HarmonyPatch("OverrideAcceleration")]
	private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
	{
		CodeMatch match = new CodeMatch(i => i.opcode == OpCodes.Ldc_R4 && (float)i.operand == 0.3f);
		CodeMatcher matcher = new CodeMatcher(instructions).MatchForward(false, match);
		if (matcher.IsInvalid)
		{
			return matcher.InstructionEnumeration();
		}

		// The ternary branch jumps straight to this ldc.r4 instruction, so it carries an IL label.
		// CodeMatcher.SetInstruction replaces the CodeInstruction object without copying labels/blocks;
		// copy them or the branch target label is never marked and Mono throws "Label #N is not marked".
		CodeInstruction replacement = new CodeInstruction(matcher.Instruction)
		{
			opcode = OpCodes.Ldarg_0,
			operand = null
		};
		matcher.SetInstructionAndAdvance(replacement)
			.Insert(new CodeInstruction(OpCodes.Call,
				AccessTools.Method(typeof(Exosuit_OverrideAcceleration_Patch), "GetAccelerationForce", new[] { typeof(Exosuit) })));
		return matcher.InstructionEnumeration();
	}

	public static float GetAccelerationForce(Exosuit exosuit)
	{
		const float baseAcceleration = 0.22f;
		const float upgradedAcceleration = 0.3f;
		if (exosuit == null || exosuit.modules == null)
		{
			return baseAcceleration;
		}

		int count = exosuit.modules.GetCount(UpgradedJetsModule.techType);
		if (count > 0)
		{
			return Main_Plugin.UpgradedJetAcceleration.Value * count;
		}
		if (exosuit.modules.GetCount(TechType.ExosuitJetUpgradeModule) > 0)
		{
			return upgradedAcceleration;
		}
		return baseAcceleration;
	}
}
