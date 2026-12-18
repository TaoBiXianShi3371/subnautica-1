using HarmonyLib;

namespace IncreasedChunkDrops.Patches;

[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), "AddHeading")]
internal static class AddHeading_Localize
{
	[HarmonyPrefix]
	private static void Prefix(ref string label)
	{
		label = Localization.Translate(label);
	}
}
