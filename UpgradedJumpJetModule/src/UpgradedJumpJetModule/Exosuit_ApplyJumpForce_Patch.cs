using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;

namespace UpgradedJumpJetModule;

[HarmonyPatch(typeof(Exosuit))]
internal static class Exosuit_ApplyJumpForce_Patch
{
	[HarmonyTranspiler]
	[HarmonyPatch("ApplyJumpForce")]
	private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
	{
		CodeMatch match = new CodeMatch(i => i.opcode == OpCodes.Ldc_R4 && (float)i.operand == 7f);
		CodeMatcher matcher = new CodeMatcher(instructions).MatchForward(false, match);
		if (matcher.IsInvalid)
		{
			return matcher.InstructionEnumeration();
		}

		matcher.SetInstructionAndAdvance(new CodeInstruction(OpCodes.Ldarg_0))
			.Insert(new CodeInstruction(OpCodes.Call,
				AccessTools.Method(typeof(Exosuit_ApplyJumpForce_Patch), "GetJumpForce", new[] { typeof(Exosuit) })));
		return matcher.InstructionEnumeration();
	}

	public static float GetJumpForce(Exosuit exosuit)
	{
		const float baseJumpForce = 5f;
		const float upgradedJumpForce = 7f;
		if (exosuit == null || exosuit.modules == null)
		{
			return baseJumpForce;
		}

		int count = exosuit.modules.GetCount(UpgradedJetsModule.techType);
		if (count > 0)
		{
			return Main_Plugin.UpgradedJumpForce.Value * count;
		}
		if (exosuit.modules.GetCount(TechType.ExosuitJetUpgradeModule) > 0)
		{
			return upgradedJumpForce;
		}
		return baseJumpForce;
	}
}
