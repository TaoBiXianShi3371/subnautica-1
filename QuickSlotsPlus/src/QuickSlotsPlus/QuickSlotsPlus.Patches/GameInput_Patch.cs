using static GameInput;
using System;
using HarmonyLib;
using QuickSlotsPlus.Utility;

namespace QuickSlotsPlus.Patches;

[HarmonyPatch(typeof(GameInput), "TryBind", new Type[]
{
	typeof(Device),
	typeof(Button),
	typeof(BindingSet),
	typeof(string)
})]
internal class GameInput_Patch
{
	private static void Postfix()
	{
		QuickSlotsPlus.logger.LogDebug((object)"Redraw quickslots after keybind change");
		QuickSlotsPlus.RedrawQuickSlots();
		BindingState.Refresh();
	}
}
