using System;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace UITweaks
{
	using Common.Harmony;

	// Changes vertical spacing between options in the 'Mods' tab of the game's options panel.
	internal static class OptionsSpacing
	{
		static float spacing = -1f; // -1: keep vanilla spacing

		public static void applyFromSettings() => apply(spacingFromSettings());

		public static void apply(float value)
		{
			spacing = value;
			var panel = UnityEngine.Object.FindObjectOfType<uGUI_OptionsPanel>();
			if (panel != null)
				applyToModsTab(panel);
		}

		static float spacingFromSettings() =>
			Settings.OptionsSpacing.Value switch
			{
				"Tight" => 10f,
				"Compact" => 5f,
				_ => 15f
			};

		static int getModsTabIndex(uGUI_TabbedControlsPanel panel)
		{
			if (panel.tabsContainer == null)
				return -1;

			for (int i = 0; i < panel.tabsContainer.childCount; i++)
			{
				var text = panel.tabsContainer.GetChild(i).GetComponentInChildren<TextMeshProUGUI>(true);
				if (text != null && text.text == Language.main.Get("Mods"))
					return i;
			}

			return -1;
		}

		static void applyToModsTab(uGUI_OptionsPanel panel)
		{
			if (spacing < 0f || panel.panesContainer == null)
				return;

			int index = getModsTabIndex(panel);
			if (index < 0 || index >= panel.panesContainer.childCount)
				return;

			Transform pane = panel.panesContainer.GetChild(index);
			Transform content = findChild(pane, "Content") ?? pane;
			var layout = content.GetComponent<VerticalLayoutGroup>();
			if (layout != null)
				layout.spacing = spacing;
		}

		static Transform findChild(Transform parent, string name)
		{
			for (int i = 0; i < parent.childCount; i++)
			{
				Transform child = parent.GetChild(i);
				if (child.name == name)
					return child;
				Transform nested = findChild(child, name);
				if (nested != null)
					return nested;
			}
			return null;
		}

		[PatchClass]
		static class Patches
		{
			[HarmonyPostfix, Patch(typeof(uGUI_TabbedControlsPanel), "SetVisibleTab")]
			static void setVisibleTabPostfix(uGUI_TabbedControlsPanel __instance, int tabIndex)
			{
				if (__instance is not uGUI_OptionsPanel panel || spacing < 0f)
					return;

				if (tabIndex == getModsTabIndex(panel))
					applyToModsTab(panel);
			}
		}
	}
}
