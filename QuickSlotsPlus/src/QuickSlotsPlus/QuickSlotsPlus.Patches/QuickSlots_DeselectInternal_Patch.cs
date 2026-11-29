using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using QuickSlotsPlus.Utility;

namespace QuickSlotsPlus.Patches;

[HarmonyPatch(typeof(QuickSlots), "DeselectInternal")]
internal class QuickSlots_DeselectInternal_Patch
{
	private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
	{
		List<CodeInstruction> list = new List<CodeInstruction>(instructions);
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].opcode == OpCodes.Ldsfld && list[i + 1].opcode == OpCodes.Ldloc_1)
			{
				list[i].operand = AccessTools.Field(typeof(LabelUtil), "slotNames");
				QuickSlotsPlus.logger.LogInfo((object)"Transpiled DeselectInternal method with new slotnames.");
				break;
			}
		}
		return list;
	}
}
