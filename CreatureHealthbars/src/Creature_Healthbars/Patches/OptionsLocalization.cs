using HarmonyLib;
using UnityEngine;
using UnityEngine.Events;

namespace Ungeziefi.Creature_Healthbars.Patches;

// Nautilus builds the options screen from the Config attributes with English labels.
// Labels are rewritten in prefixes; tooltips are rewritten on MenuTooltip in a postfix
// because the by-ref tooltip argument does not reliably reach the UI. Only strings present
// in the active language file change, so other languages and other mods are untouched.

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

// AddChoiceOption also has a generic overload; target the string[] one used by Nautilus.
[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddChoiceOption),
	new[] { typeof(int), typeof(string), typeof(string[]), typeof(int), typeof(UnityAction<int>), typeof(string) })]
internal static class AddChoiceOption_Localize
{
	[HarmonyPrefix]
	private static void Prefix(ref string label, ref string[] items)
	{
		label = Localization.Translate(label);
		if (items == null)
		{
			return;
		}

		string[] translated = null;
		for (int i = 0; i < items.Length; i++)
		{
			string translatedItem = Localization.Translate(items[i]);
			if (!ReferenceEquals(translatedItem, items[i]))
			{
				if (translated == null)
				{
					translated = (string[])items.Clone();
				}

				translated[i] = translatedItem;
			}
		}

		if (translated != null)
		{
			items = translated;
		}
	}
}

[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddColorOption))]
internal static class AddColorOption_Localize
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
