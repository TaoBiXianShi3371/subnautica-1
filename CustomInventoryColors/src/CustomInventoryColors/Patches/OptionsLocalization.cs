using HarmonyLib;
using UnityEngine;
using UnityEngine.Events;

namespace CustomInventoryColors.Patches;

// Localises the Nautilus-generated options page (heading, choice labels and visible choice values).
// The tooltip is rewritten on MenuTooltip in a postfix because the by-ref tooltip argument did not
// reach the game on this Mono. Only strings present in the active language file change, so other
// mods sharing these controls are untouched.

[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddHeading))]
internal static class AddHeading_Localize
{
	[HarmonyPrefix]
	private static void Prefix(ref string label)
	{
		label = Localization.Translate(label);
	}
}

// AddChoiceOption has a generic and a string[] overload; name the full signature so Harmony picks the string[] one.
[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddChoiceOption),
	new[] { typeof(int), typeof(string), typeof(string[]), typeof(int), typeof(UnityAction<int>), typeof(string) })]
internal static class AddChoiceOption_Localize
{
	[HarmonyPrefix]
	private static void Prefix(ref string label, string[] items)
	{
		label = Localization.Translate(label);
		if (items == null)
		{
			return;
		}
		for (int i = 0; i < items.Length; i++)
		{
			items[i] = Localization.Translate(items[i]);
		}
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
