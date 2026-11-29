using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;

namespace SlotExtender.Patches;

internal static class SeamothStoragePatches
{
	[HarmonyPatch(typeof(SeamothStorageInput), "OpenPDA")]
	internal static class OpenPdaPatch
	{
		[HarmonyTranspiler]
		private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
		{
			return ReplaceStorageGetter(instructions);
		}
	}

	[HarmonyPatch(typeof(SeamothStorageInput), "OnHandClick")]
	internal static class OnHandClickPatch
	{
		[HarmonyTranspiler]
		private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
		{
			return ReplaceStorageGetter(instructions);
		}
	}

	[HarmonyPatch(typeof(SeamothStorageInput), "OpenFromExternal")]
	internal static class OpenFromExternalPatch
	{
		[HarmonyTranspiler]
		private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
		{
			return ReplaceStorageGetter(instructions);
		}
	}

	[HarmonyPatch(typeof(Vehicle), "OnUpgradeModuleChange")]
	internal static class UpgradeModuleChangePatch
	{
		[HarmonyPostfix]
		private static void Postfix(Vehicle __instance, int slotID, TechType techType, bool added)
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Invalid comparison between Unknown and I4
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Invalid comparison between Unknown and I4
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Invalid comparison between Unknown and I4
			SeaMoth val = (SeaMoth)(object)((__instance is SeaMoth) ? __instance : null);
			if (val == null || val.storageInputs == null)
			{
				return;
			}
			int num = 4;
			if (slotID >= 0 && slotID < num && slotID < val.storageInputs.Length && (int)techType != 2103)
			{
				InventoryItem slotItem = ((Vehicle)val).GetSlotItem(slotID + num);
				if (slotItem != null && (int)slotItem.item.GetTechType() == 2103)
				{
					val.storageInputs[slotID].SetEnabled(true);
				}
			}
			else if (slotID >= num && slotID < num + val.storageInputs.Length && (int)techType == 2103)
			{
				val.storageInputs[slotID - num].SetEnabled(added);
			}
		}
	}

	private static ItemsContainer GetStorageInSlot(Vehicle vehicle, int slotID, TechType techType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		ItemsContainer storageInSlot = vehicle.GetStorageInSlot(slotID, techType);
		if (storageInSlot != null)
		{
			return storageInSlot;
		}
		return vehicle.GetStorageInSlot(slotID + 4, techType);
	}

	private static IEnumerable<CodeInstruction> ReplaceStorageGetter(IEnumerable<CodeInstruction> instructions)
	{
		MethodInfo objB = AccessTools.Method(typeof(Vehicle), "GetStorageInSlot", new Type[2]
		{
			typeof(int),
			typeof(TechType)
		}, (Type[])null);
		MethodInfo operand = AccessTools.Method(typeof(SeamothStoragePatches), "GetStorageInSlot", (Type[])null, (Type[])null);
		List<CodeInstruction> list = instructions.ToList();
		foreach (CodeInstruction item in list)
		{
			if (item.opcode == OpCodes.Callvirt && object.Equals(item.operand, objB))
			{
				item.opcode = OpCodes.Call;
				item.operand = operand;
			}
		}
		return list;
	}
}
