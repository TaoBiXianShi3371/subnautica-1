using HarmonyLib;

namespace VoidmawLeviathan;

/// <summary>
/// Nautilus generates the Mods options page from the [Menu]/[Toggle] attribute text.
/// Toggle labels are localized natively through LabelLanguageId; the menu heading is
/// translated here since Nautilus passes the [Menu] name through untranslated.
/// </summary>
[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddHeading))]
internal static class AddHeadingLocalizePatch
{
	[HarmonyPrefix]
	private static void Prefix(ref string label)
	{
		if (string.IsNullOrEmpty(label) || Language.main == null)
		{
			return;
		}
		if (Language.main.TryGet(label, out string translated) && !string.IsNullOrEmpty(translated))
		{
			label = translated;
		}
	}
}
