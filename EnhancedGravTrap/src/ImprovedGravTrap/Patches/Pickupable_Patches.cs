using HarmonyLib;
using UnityEngine;

namespace ImprovedGravTrap.Patches;

[HarmonyPatch(typeof(Pickupable))]
internal class Pickupable_Patches
{
	[HarmonyPatch("OnHandHover")]
	[HarmonyPostfix]
	private static void OnHandHover_Postfix(Pickupable __instance)
	{
		if (__instance.TryGetComponent(out EnhancedGravSphere _))
		{
			HandReticle.main.SetText(HandReticle.TextType.HandSubscript, Localization.Translate("Open storage"), false, GameInput.Button.AltTool);
		}
	}
}
