using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace TrfHabitatBuilder;

/// <summary>
/// Cached access to game members that are private in the current Assembly-CSharp.
/// FieldRef delegates are used for per-frame BuilderTool fields.
/// </summary>
internal static class GameAccess
{
    private static readonly AccessTools.FieldRef<BuilderTool, bool> isConstructingRef =
        AccessTools.FieldRefAccess<BuilderTool, bool>("isConstructing");
    private static readonly AccessTools.FieldRef<BuilderTool, Constructable> constructableRef =
        AccessTools.FieldRefAccess<BuilderTool, Constructable>("constructable");

    private static readonly FieldInfo toolbarIconsField = AccessTools.Field(typeof(uGUI_Toolbar), "icons");
    private static readonly FieldInfo builderMenuSingletonField = AccessTools.Field(typeof(uGUI_BuilderMenu), "singleton");
    private static readonly FieldInfo builderMenuItemsField = AccessTools.Field(typeof(uGUI_BuilderMenu), "items");
    private static readonly MethodInfo setCurrentTabMethod =
        AccessTools.Method(typeof(uGUI_BuilderMenu), "SetCurrentTab", new[] { typeof(int) });
    private static readonly MethodInfo updateItemsMethod =
        AccessTools.Method(typeof(uGUI_BuilderMenu), "UpdateItems");

    public static bool GetIsConstructing(BuilderTool tool) => isConstructingRef(tool);

    public static void SetIsConstructing(BuilderTool tool, bool value) => isConstructingRef(tool) = value;

    public static Constructable GetConstructable(BuilderTool tool) => constructableRef(tool);

    public static void SetConstructable(BuilderTool tool, Constructable value) => constructableRef(tool) = value;

    public static List<uGUI_ItemIcon> GetToolbarIcons(uGUI_Toolbar toolbar)
    {
        return toolbar != null && toolbarIconsField != null
            ? toolbarIconsField.GetValue(toolbar) as List<uGUI_ItemIcon>
            : null;
    }

    public static uGUI_BuilderMenu GetBuilderMenu()
    {
        return builderMenuSingletonField != null
            ? builderMenuSingletonField.GetValue(null) as uGUI_BuilderMenu
            : null;
    }

    public static Dictionary<string, TechType> GetBuilderMenuItems(uGUI_BuilderMenu menu)
    {
        return menu != null && builderMenuItemsField != null
            ? builderMenuItemsField.GetValue(menu) as Dictionary<string, TechType>
            : null;
    }

    public static void SetCurrentTab(uGUI_BuilderMenu menu, int index)
    {
        if (menu == null || setCurrentTabMethod == null)
        {
            return;
        }
        setCurrentTabMethod.Invoke(menu, new object[] { index });
    }

    public static void UpdateItems(uGUI_BuilderMenu menu)
    {
        if (menu == null || updateItemsMethod == null)
        {
            return;
        }
        updateItemsMethod.Invoke(menu, null);
    }

    public static TechType GetHeldToolType()
    {
        Inventory inventory = Inventory.main;
        if (inventory == null)
        {
            return TechType.None;
        }

        PlayerTool tool = inventory.GetHeldTool();
        if (tool == null)
        {
            return TechType.None;
        }

        Pickupable pickupable = tool.pickupable;
        return pickupable != null ? pickupable.GetTechType() : TechType.None;
    }

    public static Transform FindChild(Transform root, string name)
    {
        if (root == null)
        {
            return null;
        }
        if (root.name == name)
        {
            return root;
        }
        for (int i = 0; i < root.childCount; i++)
        {
            Transform found = FindChild(root.GetChild(i), name);
            if (found != null)
            {
                return found;
            }
        }
        return null;
    }
}
