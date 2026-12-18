using HarmonyLib;

namespace BuildingTweaks.Patches;

/// <summary>
/// Nautilus builds the options screen from the attribute labels verbatim. Labels and headings are
/// rewritten before the control is built. Only strings present in the language file change, so
/// other mods are untouched.
/// </summary>
[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddHeading))]
internal static class AddHeading_Localize
{
	[HarmonyPrefix]
	private static void Prefix(ref string label)
	{
		label = Localization.Translate(label);
	}
}

[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddToggleOption))]
internal static class AddToggleOption_Localize
{
	[HarmonyPrefix]
	private static void Prefix(ref string label)
	{
		label = Localization.Translate(label);
	}
}
