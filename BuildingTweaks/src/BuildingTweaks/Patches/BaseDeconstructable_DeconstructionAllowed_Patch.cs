using System;
using HarmonyLib;

namespace BuildingTweaks.Patches;

[HarmonyPatch(typeof(BaseDeconstructable), "DeconstructionAllowed")]
public static class BaseDeconstructable_DeconstructionAllowed_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(ref bool __result)
	{
		try
		{
			if (Main.Config.FullOverride)
			{
				__result = true;
				return false;
			}
		}
		catch (Exception ex)
		{
			Main.LogErrorOnce("BaseDeconstructable_DeconstructionAllowed_Patch", ex);
		}

		return true;
	}
}
