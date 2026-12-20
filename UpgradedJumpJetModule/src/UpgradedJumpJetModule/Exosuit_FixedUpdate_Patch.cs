using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;

namespace UpgradedJumpJetModule;

[HarmonyPatch(typeof(Exosuit))]
internal static class Exosuit_FixedUpdate_Patch
{
	[HarmonyTranspiler]
	[HarmonyPatch("FixedUpdate")]
	private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
	{
		CodeMatch match = new CodeMatch(i => i.opcode == OpCodes.Ldc_R4 && (float)i.operand == 8.5f);
		CodeMatcher matcher = new CodeMatcher(instructions).MatchForward(false, match);
		if (matcher.IsInvalid)
		{
			return matcher.InstructionEnumeration();
		}

		matcher.SetInstructionAndAdvance(new CodeInstruction(OpCodes.Ldarg_0))
			.Insert(new CodeInstruction(OpCodes.Call,
				AccessTools.Method(typeof(Exosuit_FixedUpdate_Patch), "GetJetForce", new[] { typeof(Exosuit) })));
		return matcher.InstructionEnumeration();
	}

	public static float GetJetForce(Exosuit exosuit)
	{
		const float baseJetForce = 6.5f;
		const float upgradedJetForce = 8.5f;
		if (exosuit == null || exosuit.modules == null)
		{
			return baseJetForce;
		}

		int count = exosuit.modules.GetCount(UpgradedJetsModule.techType);
		if (count > 0)
		{
			return Main_Plugin.UpgradedJetForce.Value * count;
		}
		if (exosuit.modules.GetCount(TechType.ExosuitJetUpgradeModule) > 0)
		{
			return upgradedJetForce;
		}
		return baseJetForce;
	}
}
