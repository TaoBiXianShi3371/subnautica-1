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

		matcher.SetInstructionAndAdvance(new CodeInstruction(OpCodes.Ldarg_0))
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
