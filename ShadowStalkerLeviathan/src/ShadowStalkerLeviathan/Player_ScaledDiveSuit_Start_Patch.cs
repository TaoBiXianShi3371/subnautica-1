using System;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ShadowStalkerLeviathanMod;

[HarmonyPatch(typeof(Player), "Start")]
public static class Player_ScaledDiveSuit_Start_Patch
{
	[HarmonyPostfix]
	public static void Postfix(Player __instance)
	{
		if ((Object)(object)__instance == (Object)null)
		{
			return;
		}
		try
		{
			ScaledDiveSuitPrefab.RegisterWornSuitModelOnPlayer(__instance);
			if ((Object)(object)((Component)__instance).GetComponent<ScaledDiveSuitController>() == (Object)null)
			{
				((Component)__instance).gameObject.AddComponent<ScaledDiveSuitController>();
			}
		}
		catch (Exception ex)
		{
			if (Plugin.ModLogger != null)
			{
				Plugin.ModLogger.LogError((object)("[ScaledDiveSuit] Error initializing worn suit model/controller on Player: " + ex));
			}
		}
	}
}
