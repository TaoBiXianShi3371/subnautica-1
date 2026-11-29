using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using QuickSlotsPlus.Utility;

namespace QuickSlotsPlus.Patches;

[HarmonyPatch(typeof(QuickSlots), "Update")]
internal class QuickSlots_SlotNames_Patch
{
	private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
	{
		List<CodeInstruction> list = new List<CodeInstruction>(instructions);
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].opcode == OpCodes.Ldsfld)
			{
				list[i].operand = AccessTools.Field(typeof(LabelUtil), "slotNames");
				QuickSlotsPlus.logger.LogInfo((object)"Transpiled Update method with new slotnames.");
				break;
			}
		}
		return list;
	}
}
