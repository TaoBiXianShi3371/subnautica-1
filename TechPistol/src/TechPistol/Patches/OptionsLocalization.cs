using HarmonyLib;

namespace TechPistol.Patches;

// Nautilus does not localize the ModOptions heading (MenuAttribute.Name); labels and tooltips
// use LabelLanguageId/TooltipLanguageId. Only strings present in our language file are replaced.
[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddHeading))]
internal static class AddHeading_Localize
{
    [HarmonyPrefix]
    private static void Prefix(ref string label)
    {
        label = Localization.Translate(label);
    }
}
