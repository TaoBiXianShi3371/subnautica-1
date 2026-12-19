using HarmonyLib;
using UnityEngine;

namespace WarpChip;

[HarmonyPatch(typeof(Player))]
internal class PlayerPatch
{
	[HarmonyPatch("Start")]
	[HarmonyPostfix]
	public static void StartPostfix(Player __instance)
	{
		Radical.EnsureComponent<WarpChipFunction>(__instance.gameObject);
	}
}
