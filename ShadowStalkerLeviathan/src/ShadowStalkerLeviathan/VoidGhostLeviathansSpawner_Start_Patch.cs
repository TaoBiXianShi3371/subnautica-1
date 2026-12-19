using HarmonyLib;

namespace ShadowStalkerLeviathanMod;

[HarmonyPatch(typeof(VoidGhostLeviathansSpawner), "Start")]
public static class VoidGhostLeviathansSpawner_Start_Patch
{
	[HarmonyPostfix]
	public static void Postfix()
	{
		WorldLeviathanSpawner.EnsureActiveForWorld();
	}
}
