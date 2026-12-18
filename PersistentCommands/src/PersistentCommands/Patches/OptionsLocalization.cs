using HarmonyLib;

namespace PersistentCommands.Patches;

// Nautilus builds the Mods options screen from the attribute labels verbatim. Headings and
// toggle labels are rewritten before the control is built; the reset-achievements button is
// drawn through uGUI_Controls.AssignLabel, so that call is rewritten too. Only strings present
// in the language file change, so other mods are untouched.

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

[HarmonyPatch(typeof(uGUI_Controls), nameof(uGUI_Controls.AssignLabel))]
internal static class AssignLabel_Localize
{
	[HarmonyPrefix]
	private static void Prefix(ref string value)
	{
		value = Localization.Translate(value);
	}
}
