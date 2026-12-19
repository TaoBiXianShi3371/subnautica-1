using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace ArmorSuit;

/// <summary>
/// Accessors for members the upstream mod reached through a publicized Assembly-CSharp
/// (uGUI._main, uGUI_ItemIcon.CreateBackground, uGUI_QuickSlots.icons/target/GetPosition).
/// </summary>
internal static class GameAccess
{
    private static readonly FieldInfo MainUIField = AccessTools.Field(typeof(uGUI), "_main");

    private static readonly MethodInfo CreateBackgroundMethod =
        AccessTools.Method(typeof(uGUI_ItemIcon), "CreateBackground");

    private static readonly MethodInfo GetQuickSlotPositionMethod =
        AccessTools.Method(typeof(uGUI_QuickSlots), "GetPosition", new[] { typeof(int) });

    private static readonly AccessTools.FieldRef<uGUI_QuickSlots, uGUI_ItemIcon[]> QuickSlotIcons =
        AccessTools.FieldRefAccess<uGUI_QuickSlots, uGUI_ItemIcon[]>("icons");

    private static readonly AccessTools.FieldRef<uGUI_QuickSlots, IQuickSlots> QuickSlotTarget =
        AccessTools.FieldRefAccess<uGUI_QuickSlots, IQuickSlots>("target");

    public static uGUI MainUI
    {
        get
        {
            if (MainUIField != null)
            {
                return MainUIField.GetValue(null) as uGUI;
            }

            return uGUI.main;
        }
    }

    public static uGUI_ItemIcon[] GetQuickSlotIcons(uGUI_QuickSlots slots)
    {
        return slots != null && QuickSlotIcons != null ? QuickSlotIcons(slots) : null;
    }

    public static IQuickSlots GetQuickSlotTarget(uGUI_QuickSlots slots)
    {
        return slots != null && QuickSlotTarget != null ? QuickSlotTarget(slots) : null;
    }

    public static Vector2 GetQuickSlotPosition(uGUI_QuickSlots slots, int index)
    {
        if (slots == null || GetQuickSlotPositionMethod == null)
        {
            return Vector2.zero;
        }

        try
        {
            return (Vector2)GetQuickSlotPositionMethod.Invoke(slots, new object[] { index });
        }
        catch (Exception)
        {
            return Vector2.zero;
        }
    }

    public static void CreateBackground(uGUI_ItemIcon icon)
    {
        if (icon == null || CreateBackgroundMethod == null)
        {
            return;
        }

        try
        {
            CreateBackgroundMethod.Invoke(icon, null);
        }
        catch (Exception)
        {
            // The background sprite call below creates it when missing.
        }
    }
}
