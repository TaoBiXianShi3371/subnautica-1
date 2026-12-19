using HarmonyLib;
using ShieldSuit.Hud;

namespace ShieldSuit.Patches;

[HarmonyPatch(typeof(Player), "Awake")]
internal class PlayerPatch
{
	[HarmonyPostfix]
	public static void Postfix(Player __instance)
	{
		if (__instance.gameObject.GetComponent<ShieldSuitMono>() == null)
		{
			__instance.gameObject.AddComponent<ShieldSuitMono>();
		}
	}
}

[HarmonyPatch(typeof(Player), "Start")]
internal static class PlayerStartPatch
{
	[HarmonyPostfix]
	private static void Postfix(Player __instance)
	{
		HudItemIconManager manager = __instance.gameObject.GetComponent<HudItemIconManager>();
		if (manager == null)
		{
			manager = __instance.gameObject.AddComponent<HudItemIconManager>();
		}

		manager.HookEquipment();
	}
}
