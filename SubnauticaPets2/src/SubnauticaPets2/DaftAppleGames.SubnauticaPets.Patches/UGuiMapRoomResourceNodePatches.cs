using DaftAppleGames.SubnauticaPets.Pets;
using HarmonyLib;
using Nautilus.Assets;
using TMPro;
using UnityEngine;

namespace DaftAppleGames.SubnauticaPets.Patches;

[HarmonyPatch(typeof(uGUI_MapRoomResourceNode))]
internal class UGuiMapRoomResourceNodePatches
{
	[HarmonyPatch("SetTechType")]
	[HarmonyPostfix]
	public static void SetTechType_Postfix(uGUI_MapRoomResourceNode __instance, TechType techType)
	{
		if (techType == PetDnaPrefabs.AlienRobotDnaPrefab.Info.TechType || techType == PetDnaPrefabs.CaveCrawlerDnaPrefab.Info.TechType || techType == PetDnaPrefabs.BloodCrawlerDnaPrefab.Info.TechType || techType == PetDnaPrefabs.CrabSquidDnaPrefab.Info.TechType)
		{
			string text = Language.main.Get($"Scanner_{techType}");
			SubnauticaPetsPlugin.ModDebugLog.LogDebug("uGUI_MapRoomResourceNode: Setting item text to: " + text + ".");
			((TMP_Text)__instance.text).text = text;
			((Behaviour)__instance.icon).enabled = true;
		}
	}
}
