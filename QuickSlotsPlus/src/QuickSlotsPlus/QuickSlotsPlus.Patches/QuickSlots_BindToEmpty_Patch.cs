using System.Collections.Generic;
using HarmonyLib;

namespace QuickSlotsPlus.Patches;

[HarmonyPatch(typeof(QuickSlots), "BindToEmpty")]
internal class QuickSlots_BindToEmpty_Patch
{
	private static bool Prefix(InventoryItem item, ref int __result, QuickSlots __instance)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		QuickSlotsPlus.logger.LogDebug((object)$"Picked up item, TechType: {item.techType}");
		if (!QuickSlotsPlus.Options.disableBindToEmpty || IntroLifepodDirector.IsActive || ItemHelper.AllowedTechType(item))
		{
			int num = ItemHelper.ReservedSlot(item);
			if (num > 0 && num <= PrivateAccess.QuickSlotsBinding(__instance).Length)
			{
				__instance.Bind(num - 1, item);
				__result = num - 1;
				return false;
			}
			int num2 = FirstEmpty(__instance);
			if (num2 != -1)
			{
				__instance.Bind(num2, item);
				__result = num2;
				return false;
			}
		}
		__result = -1;
		return false;
	}

	private static int FirstEmpty(QuickSlots slots)
	{
		List<int> list = ItemHelper.ReservedSlots();
		InventoryItem[] binding = PrivateAccess.QuickSlotsBinding(slots);
		for (int i = 0; i < binding.Length; i++)
		{
			if (binding[i] == null && !list.Contains(i + 1))
			{
				return i;
			}
		}
		return -1;
	}
}
