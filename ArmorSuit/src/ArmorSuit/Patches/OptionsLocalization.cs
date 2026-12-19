using HarmonyLib;
using UnityEngine;
using UnityEngine.Events;

namespace ArmorSuit.Patches;

// Nautilus builds the options screen from the Config attributes verbatim.
// Labels are rewritten before the row is built; the tooltip is rewritten on MenuTooltip in a postfix.
// Only strings present in the active language file change, so other mods are untouched.

[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddHeading))]
internal static class AddHeading_Localize
{
	// Must run before Nautilus' own collapsible-heading prefix (default priority), which consumes the label.
	[HarmonyPrefix]
	[HarmonyPriority(Priority.High)]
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

// AddChoiceOption has a generic overload; target the string[] one used by Nautilus.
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

// AddSliderOption has two overloads; name the full signature so Harmony picks the right one.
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
