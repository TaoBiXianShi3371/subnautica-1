using HarmonyLib;
using UnityEngine;

namespace SlotExtender.Patches;

[HarmonyPatch(typeof(Exosuit), "Awake")]
internal static class ExosuitControlPatch
{
	[HarmonyPostfix]
	private static void Postfix(Exosuit __instance)
	{
		SeaMothControlPatch.Ensure(((Component)__instance).gameObject);
	}
}
