using HarmonyLib;

namespace ForcefieldHatches;

[HarmonyPatch(typeof(HandTarget), "Awake")]
internal static class HandTargetAwakePatch
{
	private static void Postfix(HandTarget __instance)
	{
		if (__instance is UseableDiveHatch useableDiveHatch && useableDiveHatch.GetComponent<ForcefieldHatch>() == null)
		{
			useableDiveHatch.gameObject.AddComponent<ForcefieldHatch>();
		}
	}
}
