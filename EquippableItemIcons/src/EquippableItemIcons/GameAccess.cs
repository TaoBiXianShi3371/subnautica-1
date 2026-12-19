using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace EquippableItemIcons;

// Accessors for members the upstream mod reached through a publicized Assembly-CSharp.
internal static class GameAccess
{
	private static readonly FieldInfo MainUIField = AccessTools.Field(typeof(uGUI), "_main");

	public static readonly AccessTools.FieldRef<uGUI_ItemIcon, uGUI_Icon> Foreground =
		AccessTools.FieldRefAccess<uGUI_ItemIcon, uGUI_Icon>("foreground");

	public static readonly AccessTools.FieldRef<uGUI_ItemIcon, uGUI_Icon> Background =
		AccessTools.FieldRefAccess<uGUI_ItemIcon, uGUI_Icon>("background");

	public static readonly AccessTools.FieldRef<uGUI_QuickSlots, uGUI_ItemIcon[]> QuickSlotIcons =
		AccessTools.FieldRefAccess<uGUI_QuickSlots, uGUI_ItemIcon[]>("icons");

	public static readonly AccessTools.FieldRef<uGUI_QuickSlots, IQuickSlots> QuickSlotTarget =
		AccessTools.FieldRefAccess<uGUI_QuickSlots, IQuickSlots>("target");

	public static readonly AccessTools.FieldRef<Player, Player.Mode> PlayerMode =
		AccessTools.FieldRefAccess<Player, Player.Mode>("mode");

	private static readonly MethodInfo CreateBackgroundMethod =
		AccessTools.Method(typeof(uGUI_ItemIcon), "CreateBackground");

	private static readonly MethodInfo GetQuickSlotPositionMethod =
		AccessTools.Method(typeof(uGUI_QuickSlots), "GetPosition", new[] { typeof(int) });

	public static uGUI MainUI
	{
		get
		{
			if (MainUIField == null)
			{
				return uGUI.main;
			}
			return (uGUI)MainUIField.GetValue(null);
		}
	}

	public static uGUI_ItemIcon[] GetQuickSlotIcons(uGUI_QuickSlots slots)
	{
		return slots != null ? QuickSlotIcons(slots) : null;
	}

	public static IQuickSlots GetQuickSlotTarget(uGUI_QuickSlots slots)
	{
		return slots != null ? QuickSlotTarget(slots) : null;
	}

	public static Vector2 GetQuickSlotPosition(uGUI_QuickSlots slots, int index)
	{
		if (slots == null || GetQuickSlotPositionMethod == null)
		{
			return Vector2.zero;
		}
		return (Vector2)GetQuickSlotPositionMethod.Invoke(slots, new object[] { index });
	}

	public static void CreateBackground(uGUI_ItemIcon icon)
	{
		if (icon != null && CreateBackgroundMethod != null)
		{
			CreateBackgroundMethod.Invoke(icon, null);
		}
	}
}
