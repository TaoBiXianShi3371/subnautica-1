using System.Collections;
using DaftAppleGames.SubnauticaPets.BaseParts;
using DaftAppleGames.SubnauticaPets.Utils;
using HarmonyLib;
using Nautilus.Assets;
using UnityEngine;

namespace DaftAppleGames.SubnauticaPets.Patches;

[HarmonyPatch(typeof(Player))]
internal class PlayerPatches
{
	private static float secondsToWaitBeforeCheck = 3f;

	[HarmonyPatch("Start")]
	[HarmonyPostfix]
	public static void Start_Postfix(Player __instance)
	{
		((MonoBehaviour)__instance).StartCoroutine(CheckUnlockStateSync(__instance));
	}

	private static IEnumerator CheckUnlockStateSync(Player player)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("In CheckUnlockStateSync");
		yield return (object)new WaitForSeconds(secondsToWaitBeforeCheck);
		SubnauticaPetsPlugin.ModDebugLog.LogDebug($"Player.Awake (After delay): KnownText UnlockState for 'PetFabricatorPrefab' is: {KnownTech.GetTechUnlockState(PetFabricatorPrefab.Info.TechType)}");
		SubnauticaPetsPlugin.ModDebugLog.LogDebug($"Player.Awake (After delay): KnownText UnlockState for 'PetConsolePrefab' is: {KnownTech.GetTechUnlockState(PetConsolePrefab.Info.TechType)}");
		UnlockUtils.UnlockAllIfCreativeMode();
	}
}
