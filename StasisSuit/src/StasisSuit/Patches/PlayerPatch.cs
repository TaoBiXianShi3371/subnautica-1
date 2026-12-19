using HarmonyLib;

namespace StasisSuit.Patches;

[HarmonyPatch(typeof(Player))]
internal class PlayerPatch
{
	[HarmonyPatch("Awake")]
	[HarmonyPostfix]
	public static void Postfix(Player __instance)
	{
		if (__instance != null)
		{
			Radical.EnsureComponent<StasisSuitMono>(__instance.gameObject);
		}
	}
}
