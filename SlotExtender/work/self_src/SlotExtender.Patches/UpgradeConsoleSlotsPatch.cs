using HarmonyLib;
using UnityEngine;

namespace SlotExtender.Patches;

[HarmonyPatch(typeof(UpgradeConsole), "UnlockDefaultModuleSlots")]
internal static class UpgradeConsoleSlotsPatch
{
	[HarmonyPostfix]
	private static void Postfix(UpgradeConsole __instance)
	{
		if (SlotConfig.CyclopsExtraSlots && !((Object)(object)__instance == (Object)null) && __instance.modules != null)
		{
			__instance.modules.AddSlots(SlotHelper.CyclopsExtraSlotIds);
		}
	}
}
