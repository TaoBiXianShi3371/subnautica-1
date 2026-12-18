using HarmonyLib;

namespace VanillaExpandedLoreFriendly.Patches;

/// <summary>
/// Nautilus builds the options screen from attribute labels verbatim. Labels, headings and
/// tooltips are rewritten before the control is built. Only strings present in our language
/// file change, so other mods are untouched.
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

[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddToggleOption))]
internal static class AddToggleOption_Localize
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
		typeof(UnityEngine.Events.UnityAction<float>), typeof(SliderLabelMode), typeof(string), typeof(string)
	})]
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
	private static void Postfix(UnityEngine.GameObject instance, string value)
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
