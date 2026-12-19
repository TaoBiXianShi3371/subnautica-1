using HarmonyLib;

namespace SpyWatch;

// Nautilus builds the Mods page heading from the English [Menu] name; rewrite it when the
// active language file has a translation. Other mods and English are untouched.
[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddHeading))]
internal static class AddHeading_Localize
{
    [HarmonyPrefix]
    private static void Prefix(ref string label)
    {
        label = Localization.Translate(label);
    }
}
