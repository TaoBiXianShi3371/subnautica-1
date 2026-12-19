using HarmonyLib;
using UnityEngine;
using UnityEngine.Events;

namespace MiniatureSuit;

// Nautilus builds the options screen from the Config attributes with English labels.
// Labels are rewritten in prefixes; tooltips are rewritten on MenuTooltip in a postfix
// because the by-ref tooltip argument does not reliably reach the UI. Only strings present
// in the active language file change, so other languages and other mods are untouched.
// Nautilus itself patches AddHeading on the Mods tab (collapsible headings), so this prefix
// runs first to make sure the translated heading is what Nautilus receives.

[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddHeading))]
internal static class AddHeading_Localize
{
	[HarmonyPriority(Priority.High)]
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

// AddSliderOption has two overloads; name the full signature so Harmony picks the 11-parameter one.
[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddSliderOption),
	new[] { typeof(int), typeof(string), typeof(float), typeof(float), typeof(float), typeof(float), typeof(float),
			typeof(UnityAction<float>), typeof(SliderLabelMode), typeof(string), typeof(string) })]
internal static class AddSliderOption_Localize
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
