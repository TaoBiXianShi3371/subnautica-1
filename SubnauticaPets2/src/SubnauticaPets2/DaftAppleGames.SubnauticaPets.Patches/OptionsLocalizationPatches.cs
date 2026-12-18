using System;
using HarmonyLib;
using UnityEngine.Events;

namespace DaftAppleGames.SubnauticaPets.Patches;

[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddHeading))]
internal static class AddHeading_Localize
{
	[HarmonyPrefix]
	private static void Prefix(ref string label)
	{
		label = Localization.Translate(label);
	}
}

[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddChoiceOption), new[] { typeof(int), typeof(string), typeof(string[]), typeof(int), typeof(UnityAction<int>), typeof(string) })]
internal static class AddChoiceOption_Localize
{
	[HarmonyPrefix]
	private static void Prefix(string[] items)
	{
		if (items == null)
		{
			return;
		}
		for (int i = 0; i < items.Length; i++)
		{
			items[i] = Localization.TranslateChoice(items[i]);
		}
	}
}
