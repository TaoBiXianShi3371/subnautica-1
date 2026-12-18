using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace Ramune.ShowUnlockRequirements.Patches;

[HarmonyPatch(typeof(uGUI_CraftingMenu))]
public static class uGUI_CraftingMenuPatch
{
	// uGUI_CraftingMenu.Node is a private nested class, so read its fields through cached reflection.
	private static readonly Type NodeType = typeof(uGUI_CraftingMenu).GetNestedType("Node", BindingFlags.NonPublic);
	private static readonly FieldInfo ActionField = NodeType?.GetField("action");
	private static readonly FieldInfo TechTypeField = NodeType?.GetField("techType");
	private static readonly FieldInfo IconField = NodeType?.GetField("icon");

	// uGUI_ItemIcon.foreground / background are protected fields.
	private static readonly FieldInfo ForegroundField = AccessTools.Field(typeof(uGUI_ItemIcon), "foreground");
	private static readonly FieldInfo BackgroundField = AccessTools.Field(typeof(uGUI_ItemIcon), "background");

	[HarmonyPrepare]
	public static bool Prepare()
	{
		return NodeType != null && ActionField != null && TechTypeField != null && IconField != null
			&& ForegroundField != null && BackgroundField != null;
	}

	[HarmonyPatch("UpdateNotification")]
	[HarmonyPostfix]
	public static void UpdateNotification(object __0)
	{
		object node = __0;
		if (node == null || (TreeAction)ActionField.GetValue(node) != TreeAction.Craft)
		{
			return;
		}

		uGUI_ItemIcon icon = (uGUI_ItemIcon)IconField.GetValue(node);
		if (icon == null)
		{
			return;
		}

		float shade = 1f - ShowUnlockRequirements.config.DarkenNodePercent / 100f;
		TechType techType = (TechType)TechTypeField.GetValue(node);
		Color color = CrafterLogic.IsCraftRecipeUnlocked(techType) ? Color.white : new Color(shade, shade, shade);

		Graphic foreground = ForegroundField.GetValue(icon) as Graphic;
		if (foreground != null && foreground.color != color)
		{
			foreground.color = color;
		}

		Graphic background = BackgroundField.GetValue(icon) as Graphic;
		if (background != null && background.color != color)
		{
			background.color = color;
		}
	}
}
