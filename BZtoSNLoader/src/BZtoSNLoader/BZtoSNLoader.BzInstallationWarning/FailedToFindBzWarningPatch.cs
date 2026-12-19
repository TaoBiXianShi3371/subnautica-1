using System;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace BZtoSNLoader.BzInstallationWarning;

[HarmonyPatch]
internal static class FailedToFindBzWarningPatch
{
	[HarmonyPostfix]
	[HarmonyPatch(typeof(uGUI_MainMenu), "Start")]
	private static void MainMenuStartPostfix(uGUI_MainMenu __instance)
	{
		if (!BZGameData.BelowZeroFound)
		{
			TryShowPopup(__instance);
		}
	}

	private static void TryShowPopup(uGUI_MainMenu mainMenu)
	{
		if ((Object)(object)mainMenu == (Object)null)
		{
			Plugin.Logger.LogError((object)"Main menu not found while trying to show missing BZ installation popup");
		}
		try
		{
			BzWarningPopupBuilder.CreateMissingBzWarningPopup(mainMenu);
		}
		catch
		{
			throw new Exception("Failed to create missing BZ warning popup! Exception thrown");
		}
	}
}
