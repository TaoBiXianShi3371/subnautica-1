using System;
using CustomInventoryColors.ColorChoices;
using HarmonyLib;
using UnityEngine;

namespace CustomInventoryColors.Patches;

[HarmonyPatch(typeof(SpriteManager), "GetBackground", new Type[] { typeof(TechType) })]
internal static class SpriteManagerPatches
{
	private static bool _loggedFailure;

	[HarmonyPrefix]
	private static bool GetBackgroundPrefix(TechType techType, ref Sprite __result)
	{
		try
		{
			BackgroundType backgroundType = BackgroundTypeAssociations.GetBackgroundType(techType);
			BackgroundData data = backgroundType.GetData();
			if (data == null)
			{
				return true;
			}
			string id = data.ID;
			int selectedIndexForBackground = Plugin.ModConfig != null ? Plugin.ModConfig.GetSelectedIndexForBackground(id) : -1;
			if (selectedIndexForBackground < 0 || selectedIndexForBackground >= ColorChoiceManager.ColorChoices.Count)
			{
				return true;
			}
			ColorChoice colorChoiceAtIndex = ColorChoiceManager.GetColorChoiceAtIndex(selectedIndexForBackground);
			__result = colorChoiceAtIndex.GetSprite(backgroundType);
			return false;
		}
		catch (Exception ex)
		{
			if (!_loggedFailure)
			{
				_loggedFailure = true;
				Plugin.Logger?.LogWarning("Inventory color patch failed; using vanilla backgrounds. " + ex.Message);
			}
			return true;
		}
	}
}
