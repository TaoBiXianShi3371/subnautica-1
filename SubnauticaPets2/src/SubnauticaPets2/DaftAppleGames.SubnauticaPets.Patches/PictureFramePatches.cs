using DaftAppleGames.SubnauticaPets.BaseParts;
using HarmonyLib;
using UnityEngine;

namespace DaftAppleGames.SubnauticaPets.Patches;

[HarmonyPatch(typeof(PictureFrame))]
internal static class PictureFramePatches
{
	[HarmonyPatch("OnEnable")]
	[HarmonyPrefix]
	private static bool OnEnable_Prefix(PictureFrame __instance)
	{
		if ((((Component)__instance).GetComponentInChildren<PetConsole>()) == null)
		{
			return true;
		}
		SubnauticaPetsPlugin.Log.LogDebug((object)"Disabling PictureFrame...");
		((Behaviour)__instance).enabled = false;
		return false;
	}
}
