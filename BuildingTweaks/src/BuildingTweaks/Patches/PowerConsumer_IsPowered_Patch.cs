using System;
using HarmonyLib;

namespace BuildingTweaks.Patches;

[HarmonyPatch(typeof(PowerConsumer), "IsPowered")]
public static class PowerConsumer_IsPowered_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(PowerConsumer __instance, ref bool __result)
	{
		try
		{
			if (__instance == null)
			{
				return true;
			}

			Base baseComp = GameAccess.PowerConsumerBase(__instance);
			PowerRelay powerRelay = GameAccess.PowerConsumerRelay(__instance);
			if (baseComp != null || powerRelay == null)
			{
				return true;
			}

			__result = powerRelay.IsPowered();
			return false;
		}
		catch (Exception ex)
		{
			Main.LogErrorOnce("PowerConsumer_IsPowered_Patch", ex);
			return true;
		}
	}
}
