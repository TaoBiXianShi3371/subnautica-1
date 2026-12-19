using System.Reflection;
using HarmonyLib;
using RamuneLib.Utils;
using UnityEngine;

namespace Ramune.RamunesWorkbench.Patches;

[HarmonyPatch(typeof(uGUI_CraftingMenu))]
public static class uGUI_CraftingMenuPatches
{
	public static CraftTree.Type CurrentCraftTreeType;

	public static Sprite[] Vanilla = new Sprite[2]
	{
		ImageUtils.GetSprite("Vanilla.TabNode"),
		ImageUtils.GetSprite("Vanilla.TabNodeHover")
	};

	public static Sprite[] Fancy = new Sprite[2]
	{
		ImageUtils.GetSprite("Fancy.TabNode"),
		ImageUtils.GetSprite("Fancy.TabNodeHover")
	};

	// uGUI_CraftingMenu.Node is a private nested class in the shipping assembly, so the node fields and
	// the GetNode helper are accessed through cached reflection.
	private static readonly FieldInfo NodeActionField =
		AccessTools.Field(AccessTools.Inner(typeof(uGUI_CraftingMenu), "Node"), "action");

	private static readonly FieldInfo NodeIconField =
		AccessTools.Field(AccessTools.Inner(typeof(uGUI_CraftingMenu), "Node"), "icon");

	private static readonly MethodInfo GetNodeMethod =
		AccessTools.Method(typeof(uGUI_CraftingMenu), "GetNode", new[] { typeof(uGUI_ItemIcon) });

	public static Sprite GetBackgroundSprite(int index)
	{
		return RamunesWorkbench.config.tabStyle == Config.NodeStyle.Vanilla ? Vanilla[index] : Fancy[index];
	}

	[HarmonyPatch("Open")]
	[HarmonyPrefix]
	public static void Open(CraftTree.Type treeType)
	{
		CurrentCraftTreeType = treeType;
	}

	[HarmonyPatch("Close")]
	[HarmonyPrefix]
	public static void Close()
	{
		CurrentCraftTreeType = default(CraftTree.Type);
	}

	[HarmonyPatch("CreateIcon")]
	[HarmonyPostfix]
	public static void CreateIcon(object node)
	{
		if (CurrentCraftTreeType != Prefabs.Buildables.RamunesWorkbench.craftTreeType || !IsExpandNode(node))
		{
			return;
		}

		if (NodeIconField?.GetValue(node) is uGUI_ItemIcon icon)
		{
			icon.SetBackgroundSprite(GetBackgroundSprite(0));
		}
	}

	[HarmonyPatch("uGUI_IIconManager.OnPointerEnter")]
	[HarmonyPostfix]
	public static void OnPointerEnter(uGUI_CraftingMenu __instance, uGUI_ItemIcon icon)
	{
		if (CurrentCraftTreeType != Prefabs.Buildables.RamunesWorkbench.craftTreeType || __instance == null || icon == null)
		{
			return;
		}

		object node = GetNodeMethod?.Invoke(__instance, new object[] { icon });
		if (IsExpandNode(node))
		{
			icon.SetBackgroundSprite(GetBackgroundSprite(1));
		}
	}

	[HarmonyPatch("uGUI_IIconManager.OnPointerExit")]
	[HarmonyPostfix]
	public static void OnPointerExit(uGUI_CraftingMenu __instance, uGUI_ItemIcon icon)
	{
		if (CurrentCraftTreeType != Prefabs.Buildables.RamunesWorkbench.craftTreeType || __instance == null || icon == null)
		{
			return;
		}

		object node = GetNodeMethod?.Invoke(__instance, new object[] { icon });
		if (IsExpandNode(node))
		{
			icon.SetBackgroundSprite(GetBackgroundSprite(0));
		}
	}

	private static bool IsExpandNode(object node)
	{
		if (node == null || NodeActionField == null)
		{
			return false;
		}

		object action = NodeActionField.GetValue(node);
		return action is TreeAction treeAction && treeAction == TreeAction.Expand;
	}
}
