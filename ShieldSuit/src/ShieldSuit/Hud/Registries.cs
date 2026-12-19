using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace ShieldSuit.Hud;

/// <summary>
/// Embedded replacement for Equippable Item Icons' <c>Registries</c>: keeps track of the HUD icons
/// and lays them out next to the quick slots bar. Private quick slot members are read via cached reflection.
/// </summary>
internal static class Registries
{
	private static readonly List<HudItemIcon> HudItemIcons = new List<HudItemIcon>();

	private static readonly FieldInfo QuickSlotsIconsField = AccessTools.Field(typeof(uGUI_QuickSlots), "icons");
	private static readonly FieldInfo QuickSlotsTargetField = AccessTools.Field(typeof(uGUI_QuickSlots), "target");
	private static readonly MethodInfo QuickSlotsGetPositionMethod = AccessTools.Method(typeof(uGUI_QuickSlots), "GetPosition", new[] { typeof(int) });

	public static IReadOnlyList<HudItemIcon> Icons => HudItemIcons;

	public static void RegisterHudItemIcon(HudItemIcon icon)
	{
		if (icon == null || HudItemIcons.Contains(icon))
		{
			return;
		}

		HudItemIcons.Add(icon);
		icon.MakeIcon();
		UpdatePositions();
	}

	public static void UpdateEquippedAll()
	{
		foreach (HudItemIcon icon in HudItemIcons)
		{
			if (icon != null)
			{
				icon.UpdateEquipped();
			}
		}
	}

	public static void UpdatePositions()
	{
		if (uGUI.main == null || uGUI.main.quickSlots == null)
		{
			return;
		}

		uGUI_QuickSlots quickSlots = uGUI.main.quickSlots;
		Array slotIcons = QuickSlotsIconsField != null ? QuickSlotsIconsField.GetValue(quickSlots) as Array : null;
		if (slotIcons == null || slotIcons.Length == 0)
		{
			return;
		}

		Vector2 leftPos = GetSlotPosition(quickSlots, 0);
		Vector2 rightPos = GetSlotPosition(quickSlots, slotIcons.Length);

		object target = QuickSlotsTargetField != null ? QuickSlotsTargetField.GetValue(quickSlots) : null;
		Type quickslotsType = target != null ? target.GetType() : null;
		bool isPlayerQuickSlots = quickslotsType != null
			&& (quickslotsType == typeof(QuickSlots) || quickslotsType.IsSubclassOf(typeof(QuickSlots)));

		int count = 0;
		bool useRightSide = true;
		foreach (HudItemIcon icon in HudItemIcons)
		{
			if (icon == null)
			{
				continue;
			}

			if (icon.container == null)
			{
				// Container was destroyed (e.g. scene reload): rebuild it under the current quick slots.
				icon.MakeIcon();
			}

			if (icon.container == null)
			{
				continue;
			}

			if (!icon.iconActive)
			{
				icon.container.SetActive(false);
				continue;
			}

			icon.container.transform.localScale = new Vector3(HudItemIcon.IconSizeScale, HudItemIcon.IconSizeScale, HudItemIcon.IconSizeScale);
			icon.container.SetActive(isPlayerQuickSlots);

			float yPos = useRightSide ? rightPos.y : leftPos.y;
			icon.container.transform.localPosition = !useRightSide
				? new Vector2(leftPos.x - HudItemIcon.IconSpacing - (HudItemIcon.IconSpacing * ((count - 1) / 2)), yPos)
				: new Vector2(rightPos.x + 10f + (HudItemIcon.IconSpacing * (count / 2)), yPos);

			useRightSide = !useRightSide;
			count++;
		}
	}

	private static Vector2 GetSlotPosition(uGUI_QuickSlots quickSlots, int slotId)
	{
		if (QuickSlotsGetPositionMethod == null)
		{
			return Vector2.zero;
		}

		object result = QuickSlotsGetPositionMethod.Invoke(quickSlots, new object[] { slotId });
		return result is Vector2 position ? position : Vector2.zero;
	}
}
