using HarmonyLib;
using PersistentCommands.Configuration;
using UnityEngine;

namespace PersistentCommands.Patches;

[HarmonyPatch]
public static class Patches
{
	[HarmonyPatch(typeof(DevConsole), "Submit")]
	[HarmonyPostfix]
	public static void SubmitPostfix()
	{
		SMLConfig config = Main.Config;
		if (config.NoAggression && !GameModeUtils.IsCheatActive(GameModeOption.NoAggression))
		{
			GameModeUtils.ActivateCheat(GameModeOption.NoAggression);
		}
		if (config.NoBlueprints && !GameModeUtils.IsCheatActive(GameModeOption.NoBlueprints))
		{
			GameModeUtils.ActivateCheat(GameModeOption.NoBlueprints);
		}
		if (config.NoCost && !GameModeUtils.IsCheatActive(GameModeOption.NoCost))
		{
			GameModeUtils.ActivateCheat(GameModeOption.NoCost);
		}
		if (config.NoEnergy && !GameModeUtils.IsCheatActive(GameModeOption.NoEnergy))
		{
			GameModeUtils.ActivateCheat(GameModeOption.NoEnergy);
		}
		if (config.NoOxygen && !GameModeUtils.IsCheatActive(GameModeOption.NoOxygen))
		{
			GameModeUtils.ActivateCheat(GameModeOption.NoOxygen);
		}
		if (config.NoPressure && !GameModeUtils.IsCheatActive(GameModeOption.NoPressure))
		{
			GameModeUtils.ActivateCheat(GameModeOption.NoPressure);
		}
		if (config.NoRadiation && !GameModeUtils.IsCheatActive(GameModeOption.NoRadiation))
		{
			GameModeUtils.ActivateCheat(GameModeOption.NoRadiation);
		}
		if ((Object)NoCostConsoleCommand.main != (Object)null)
		{
			if (config.FastBuild)
			{
				FastCheatAccess.SetFastBuildCheat(NoCostConsoleCommand.main, true);
			}
			if (config.FastGrow)
			{
				FastCheatAccess.SetFastGrowCheat(NoCostConsoleCommand.main, true);
			}
			if (config.FastHatch)
			{
				FastCheatAccess.SetFastHatchCheat(NoCostConsoleCommand.main, true);
			}
			if (config.FastScan)
			{
				FastCheatAccess.SetFastScanCheat(NoCostConsoleCommand.main, true);
			}
		}
	}

	[HarmonyPatch(typeof(DevConsole), "HasUsedConsole")]
	[HarmonyPostfix]
	[HarmonyPriority(0)]
	public static void SubmitPostfix(ref bool __result)
	{
		__result = false;
	}

	[HarmonyPatch(typeof(GameModeUtils), "AllowsAchievements")]
	[HarmonyPostfix]
	[HarmonyPriority(0)]
	public static void AllowsAchievementsPostfix(ref bool __result)
	{
		__result = true;
	}

	[HarmonyPatch(typeof(NoCostConsoleCommand), "Awake")]
	[HarmonyPostfix]
	public static void Postfix(NoCostConsoleCommand __instance)
	{
		if ((Object)__instance == (Object)null)
		{
			return;
		}
		SMLConfig config = Main.Config;
		if (config.FastBuild)
		{
			FastCheatAccess.SetFastBuildCheat(__instance, true);
		}
		if (config.FastGrow)
		{
			FastCheatAccess.SetFastGrowCheat(__instance, true);
		}
		if (config.FastHatch)
		{
			FastCheatAccess.SetFastHatchCheat(__instance, true);
		}
		if (config.FastScan)
		{
			FastCheatAccess.SetFastScanCheat(__instance, true);
		}
	}

	[HarmonyPatch(typeof(Player), "Awake")]
	[HarmonyPostfix]
	public static void Postfix(Player __instance)
	{
		SMLConfig config = Main.Config;
		if (config.NoAggression)
		{
			GameModeUtils.ActivateCheat(GameModeOption.NoAggression);
		}
		if (config.NoBlueprints)
		{
			GameModeUtils.ActivateCheat(GameModeOption.NoBlueprints);
		}
		if (config.NoCost)
		{
			GameModeUtils.ActivateCheat(GameModeOption.NoCost);
		}
		if (config.NoEnergy)
		{
			GameModeUtils.ActivateCheat(GameModeOption.NoEnergy);
		}
		if (config.NoOxygen)
		{
			GameModeUtils.ActivateCheat(GameModeOption.NoOxygen);
		}
		if (config.NoPressure)
		{
			GameModeUtils.ActivateCheat(GameModeOption.NoPressure);
		}
		if (config.NoRadiation)
		{
			GameModeUtils.ActivateCheat(GameModeOption.NoRadiation);
		}
	}
}
