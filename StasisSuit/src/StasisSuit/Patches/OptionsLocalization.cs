using HarmonyLib;
using UnityEngine;
using UnityEngine.Events;

namespace StasisSuit.Patches;

// Nautilus builds the options screen from the Config attributes with English labels.
// Labels are rewritten in prefixes; tooltips are rewritten on MenuTooltip in a postfix
// because the by-ref tooltip argument does not reliably reach the UI. Only strings present
// in the active language file change, so other mods and other languages are untouched.

[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddHeading))]
internal static class AddHeading_Localize
{
	// Must run before Nautilus' own collapsible-heading prefix (default priority), which consumes the label.
	[HarmonyPriority(Priority.High)]
	[HarmonyPrefix]
	private static void Prefix(ref string label)
	{
		label = Localization.Translate(label);
	}
}

// The int overload is used by Nautilus for Choice options backed by string[] (including [Keybind]).
[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddChoiceOption),
	new[] { typeof(int), typeof(string), typeof(string[]), typeof(int), typeof(UnityAction<int>), typeof(string) })]
internal static class AddChoiceOption_Localize
{
	[HarmonyPrefix]
	private static void Prefix(ref string label)
	{
		label = Localization.Translate(label);
	}
}

[HarmonyPatch(typeof(uGUI_Controls), nameof(uGUI_Controls.AssignTooltip))]
internal static class AssignTooltip_Localize
{
	[HarmonyPostfix]
	private static void Postfix(GameObject instance, string value)
	{
		if (instance == null || string.IsNullOrEmpty(value))
		{
			return;
		}

		string translated = Localization.Translate(value);
		if (ReferenceEquals(translated, value))
		{
			return;
		}

		MenuTooltip tip = instance.GetComponentInChildren<MenuTooltip>();
		if (tip != null)
		{
			tip.key = translated;
		}
	}
}
