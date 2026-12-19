using HarmonyLib;
using UnityEngine;

namespace SonarChip;

[HarmonyPatch(typeof(Player))]
internal class PlayerPatch
{
	[HarmonyPatch("Start")]
	[HarmonyPostfix]
	public static void StartPostfix(Player __instance)
	{
		Radical.EnsureComponent<SonarChipMono>(__instance.gameObject);
	}
}
