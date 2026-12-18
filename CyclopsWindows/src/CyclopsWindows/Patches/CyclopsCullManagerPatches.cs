using HarmonyLib;
using UnityEngine;

namespace CyclopsWindows.Patches;

[HarmonyPatch(typeof(CyclopsCullManager))]
internal class CyclopsCullManagerPatches
{
	[HarmonyPatch("Start")]
	public static void Prefix(CyclopsCullManager __instance)
	{
		if (__instance == null)
		{
			return;
		}

		Transform parent = __instance.transform.parent;
		if (parent == null)
		{
			return;
		}

		CyclopsVehicleStorageTerminalManager terminal = parent.GetComponentInChildren<CyclopsVehicleStorageTerminalManager>();
		if (terminal == null)
		{
			return;
		}

		Canvas canvas = terminal.GetComponentInChildren<Canvas>();
		if (canvas == null)
		{
			return;
		}

		System.Collections.Generic.List<Canvas> canvases = CanvasesToExcludeFromCulling(__instance);
		if (canvases != null && !canvases.Contains(canvas))
		{
			canvases.Add(canvas);
		}
	}

	private static readonly AccessTools.FieldRef<CyclopsCullManager, System.Collections.Generic.List<Canvas>> CanvasesToExcludeFromCulling =
		AccessTools.FieldRefAccess<CyclopsCullManager, System.Collections.Generic.List<Canvas>>("canvasesToExcludeFromCulling");
}
