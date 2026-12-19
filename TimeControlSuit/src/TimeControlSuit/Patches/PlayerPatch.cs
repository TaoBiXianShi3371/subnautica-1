using HarmonyLib;

namespace TimeControlSuit.Patches;

[HarmonyPatch(typeof(Player))]
internal class PlayerPatch
{
	[HarmonyPatch("Awake")]
	[HarmonyPostfix]
	public static void Postfix(Player __instance)
	{
		if (__instance != null)
		{
			Radical.EnsureComponent<TimeSuitMono>(__instance.gameObject);
		}
	}
}
