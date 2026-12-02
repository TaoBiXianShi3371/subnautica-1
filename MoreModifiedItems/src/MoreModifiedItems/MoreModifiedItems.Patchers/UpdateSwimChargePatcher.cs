using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using HarmonyLib;
using MoreModifiedItems.BasicEquipment;

namespace MoreModifiedItems.Patchers;

[HarmonyPatch(typeof(UpdateSwimCharge))]
internal static class UpdateSwimChargePatcher
{
	[HarmonyPatch(typeof(UpdateSwimCharge), "FixedUpdate")]
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
	{
		List<CodeInstruction> list = instructions.ToList();
		int index = list.FindIndex((CodeInstruction o) => o.opcode == OpCodes.Ldc_I4_0);
		list.InsertRange(index, new List<CodeInstruction>
		{
			new CodeInstruction(OpCodes.Call, (object)AccessTools.Method(typeof(Inventory), "Get", (Type[])null, (Type[])null)),
			new CodeInstruction(OpCodes.Callvirt, (object)AccessTools.Property(typeof(Inventory), "equipment").GetGetMethod()),
			new CodeInstruction(OpCodes.Callvirt, (object)AccessTools.Property(typeof(UltraGlideSwimChargeFins), "TechType").GetGetMethod()),
			new CodeInstruction(OpCodes.Callvirt, (object)AccessTools.Method(typeof(Equipment), "GetCount", (Type[])null, (Type[])null)),
			new CodeInstruction(OpCodes.Add, (object)null)
		});
		return list;
	}
}
