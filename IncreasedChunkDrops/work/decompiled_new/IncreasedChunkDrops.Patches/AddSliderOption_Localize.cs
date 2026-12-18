using System;
using HarmonyLib;
using UnityEngine.Events;

namespace IncreasedChunkDrops.Patches;

[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), "AddSliderOption", new Type[]
{
	typeof(int),
	typeof(string),
	typeof(float),
	typeof(float),
	typeof(float),
	typeof(float),
	typeof(float),
	typeof(UnityAction<float>),
	typeof(SliderLabelMode),
	typeof(string),
	typeof(string)
})]
internal static class AddSliderOption_Localize
{
	[HarmonyPrefix]
	private static void Prefix(ref string label)
	{
		label = Localization.Translate(label);
	}
}
