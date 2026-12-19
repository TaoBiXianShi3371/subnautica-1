using HarmonyLib;

namespace ShadowStalkerLeviathanMod;

[HarmonyPatch(typeof(PlayerTool), "animToolName", MethodType.Getter)]
public static class PlayerTool_CrystalKnife_AnimToolName_Patch
{
	[HarmonyPostfix]
	public static void Postfix(PlayerTool __instance, ref string __result)
	{
		if (CrystalKnifePrefab.IsCrystalKnife(__instance))
		{
			__result = "knife";
		}
	}
}
