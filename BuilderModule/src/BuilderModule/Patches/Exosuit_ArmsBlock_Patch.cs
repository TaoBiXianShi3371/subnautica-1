using HarmonyLib;

namespace BuilderModule.Patches;

[HarmonyPatch(typeof(Exosuit))]
internal static class Exosuit_ArmsBlock_Patch
{
	private static bool CanUseArms(Exosuit __instance)
	{
		return !BuilderComponent.IsModuleActive(__instance);
	}

	[HarmonyPrefix]
	[HarmonyPatch("SlotLeftDown")]
	private static bool SlotLeftDownPrefix(Exosuit __instance)
	{
		return CanUseArms(__instance);
	}

	[HarmonyPrefix]
	[HarmonyPatch("SlotLeftHeld")]
	private static bool SlotLeftHeldPrefix(Exosuit __instance)
	{
		return CanUseArms(__instance);
	}

	[HarmonyPrefix]
	[HarmonyPatch("SlotLeftUp")]
	private static bool SlotLeftUpPrefix(Exosuit __instance)
	{
		return CanUseArms(__instance);
	}

	[HarmonyPrefix]
	[HarmonyPatch("SlotRightDown")]
	private static bool SlotRightDownPrefix(Exosuit __instance)
	{
		return CanUseArms(__instance);
	}

	[HarmonyPrefix]
	[HarmonyPatch("SlotRightHeld")]
	private static bool SlotRightHeldPrefix(Exosuit __instance)
	{
		return CanUseArms(__instance);
	}

	[HarmonyPrefix]
	[HarmonyPatch("SlotRightUp")]
	private static bool SlotRightUpPrefix(Exosuit __instance)
	{
		return CanUseArms(__instance);
	}
}
