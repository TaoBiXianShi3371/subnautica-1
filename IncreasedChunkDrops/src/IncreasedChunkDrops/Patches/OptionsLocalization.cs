using HarmonyLib;
using UnityEngine.Events;

namespace IncreasedChunkDrops.Patches;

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

// AddSliderOption has two overloads: specify the full 11-parameter signature explicitly.
[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddSliderOption),
	new[]
	{
		typeof(int), typeof(string), typeof(float), typeof(float), typeof(float), typeof(float), typeof(float),
		typeof(UnityAction<float>), typeof(SliderLabelMode), typeof(string), typeof(string)
	})]
internal static class AddSliderOption_Localize
{
	[HarmonyPrefix]
	private static void Prefix(ref string label)
	{
		label = Localization.Translate(label);
	}
}
