using System;
using System.Reflection;
using HarmonyLib;

namespace PrawnDrillArmUpgrades;

[HarmonyPatch(typeof(Exosuit), "OnUpgradeModuleChange")]
internal static class Exosuit_OnUpgradeModuleChange_RefreshArms
{
	private static readonly MethodInfo UpdateExosuitArmsMethod = AccessTools.Method(typeof(Exosuit), "UpdateExosuitArms");

	private static void Postfix(Exosuit __instance, int slotID, TechType techType, bool added)
	{
		if (__instance == null || !PrawnDrillArmUpgrades.IsUpgradedDrill(techType))
		{
			return;
		}

		try
		{
			__instance.MarkArmsDirty();
			if (UpdateExosuitArmsMethod != null)
			{
				UpdateExosuitArmsMethod.Invoke(__instance, null);
			}
		}
		catch (Exception)
		{
			// Never break module changes because of an arm refresh.
		}
	}
}
