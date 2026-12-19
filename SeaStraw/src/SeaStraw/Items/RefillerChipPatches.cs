using HarmonyLib;
using UnityEngine;

namespace SeaStraw.Items;

[HarmonyPatch]
public class RefillerChipPatches
{
	[HarmonyPatch(typeof(Player), "Awake")]
	[HarmonyPrefix]
	private static void PlayerAwakePrefix(Player __instance)
	{
		Radical.EnsureComponent<Refiller>(__instance.gameObject);
	}
}
