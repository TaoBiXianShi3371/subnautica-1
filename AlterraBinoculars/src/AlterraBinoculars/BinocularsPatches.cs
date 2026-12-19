using HarmonyLib;
using UnityEngine;

namespace AlterraBinoculars;

[HarmonyPatch]
public static class BinocularsPatches
{
	[HarmonyPatch(typeof(GameInput), "GetLookDelta")]
	[HarmonyPostfix]
	public static void GameInput_GetLookDelta_Postfix(ref Vector2 __result)
	{
		if (AlterraBinocularsTool.IsAnyBinocularsZoomed)
		{
			__result *= AlterraBinocularsTool.ActiveSensitivityMultiplier;
		}
	}

	[HarmonyPatch(typeof(QuickSlots), "SlotNext")]
	[HarmonyPrefix]
	public static bool QuickSlots_SlotNext_Prefix()
	{
		return !AlterraBinocularsTool.IsAnyBinocularsZoomed;
	}

	[HarmonyPatch(typeof(QuickSlots), "SlotPrevious")]
	[HarmonyPrefix]
	public static bool QuickSlots_SlotPrevious_Prefix()
	{
		return !AlterraBinocularsTool.IsAnyBinocularsZoomed;
	}

	[HarmonyPatch(typeof(GUIHand), "OnUpdate")]
	[HarmonyPrefix]
	public static bool GUIHand_OnUpdate_Prefix()
	{
		return !AlterraBinocularsTool.IsAnyBinocularsZoomed;
	}

	[HarmonyPatch(typeof(PDA), "Open")]
	[HarmonyPrefix]
	public static void PDA_Open_Prefix()
	{
		if (AlterraBinocularsTool.ActiveInstance != null)
		{
			AlterraBinocularsTool.ActiveInstance.ForceExitZoom(playAudio: false);
		}
	}
}
