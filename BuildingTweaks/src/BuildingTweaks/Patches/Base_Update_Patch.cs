using System;
using HarmonyLib;

namespace BuildingTweaks.Patches;

[HarmonyPatch(typeof(Base), "Update")]
public static class Base_Update_Patch
{
	[HarmonyPostfix]
	public static void Postfix(Base __instance)
	{
		try
		{
			if (__instance != null && GameAccess.BaseWaitingForWorld(__instance))
			{
				GameAccess.BaseWaitingForWorld(__instance) = false;
				__instance.RebuildGeometry();
			}
		}
		catch (Exception ex)
		{
			Main.LogErrorOnce("Base_Update_Patch", ex);
		}
	}
}
