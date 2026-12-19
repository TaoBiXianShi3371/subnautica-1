using HarmonyLib;

namespace MiniatureSuit.Patches;

[HarmonyPatch(typeof(Player))]
internal class PlayerPatch
{
	[HarmonyPatch("Awake")]
	public static void Postfix(Player __instance)
	{
		if (__instance != null)
		{
			Radical.EnsureComponent<MiniSuitMono>(__instance.gameObject);
		}
	}
}
