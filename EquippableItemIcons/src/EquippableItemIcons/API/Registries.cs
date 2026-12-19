using System;
using System.Collections;
using System.Collections.Generic;
using UWE;
using UnityEngine;

namespace EquippableItemIcons.API;

public static class Registries
{
	internal static List<HudItemIcon> hudItemIcons = new List<HudItemIcon>();

	internal static List<HudItemIcon> activeIcons = new List<HudItemIcon>();

	private static bool CoroutineActive = false;

	public static void RegisterHudItemIcon(HudItemIcon icon)
	{
		if (icon == null)
		{
			return;
		}
		if (hudItemIcons.Contains(icon))
		{
			if (QMod.Logger != null)
			{
				QMod.Logger.LogWarning("Blocked duplicate HudItemIcon: " + icon.name);
			}
			return;
		}
		hudItemIcons.Add(icon);
		icon.makeIcon();
		UpdatePositions();
	}

	private static void SetContainerActive(GameObject container, bool active)
	{
		if (container != null && container.activeSelf != active)
		{
			container.SetActive(active);
		}
	}

	public static void UpdatePositions()
	{
		if (CoroutineActive)
		{
			return;
		}
		activeIcons.Clear();
		for (int i = 0; i < hudItemIcons.Count; i++)
		{
			HudItemIcon hudItemIcon = hudItemIcons[i];
			if (hudItemIcon == null)
			{
				hudItemIcons.RemoveAt(i);
				i--;
				continue;
			}
			if (hudItemIcon.iconActive)
			{
				activeIcons.Add(hudItemIcon);
			}
			if (hudItemIcon.container == null && hudItemIcon.ShouldMakeIcon)
			{
				hudItemIcon.makeIcon();
			}
		}
		uGUI gui = GameAccess.MainUI;
		if (gui == null || gui.quickSlots == null || GameAccess.GetQuickSlotIcons(gui.quickSlots) == null)
		{
			foreach (HudItemIcon hudItemIcon2 in hudItemIcons)
			{
				if (hudItemIcon2 != null && hudItemIcon2.container != null)
				{
					SetContainerActive(hudItemIcon2.container, false);
				}
			}
			CoroutineActive = true;
			CoroutineHost.StartCoroutine(WaitForQuickSlots());
			return;
		}
		uGUI_QuickSlots quickSlots = gui.quickSlots;
		IQuickSlots target = GameAccess.GetQuickSlotTarget(quickSlots);
		Type targetType = target != null ? ((object)target).GetType() : null;
		float scale = QMod.config != null ? QMod.config.iconSizeScale : 1f;
		Vector2 position = GameAccess.GetQuickSlotPosition(quickSlots, 0);
		Vector2 position2 = GameAccess.GetQuickSlotPosition(quickSlots, GameAccess.GetQuickSlotIcons(quickSlots).Length);
		int num = 0;
		bool flag = true;
		List<HudItemIcon> list = new List<HudItemIcon>();
		foreach (HudItemIcon activeIcon in activeIcons)
		{
			if (activeIcon.container == null)
			{
				list.Add(activeIcon);
				continue;
			}
			activeIcon.container.transform.localScale = new Vector3(scale, scale, scale);
			bool visible = targetType != null && (targetType == activeIcon.targetQuickslotType || targetType.IsSubclassOf(activeIcon.targetQuickslotType));
			SetContainerActive(activeIcon.container, visible);
			float num2 = 50f;
			activeIcon.container.transform.localPosition = !flag
				? new Vector2(position.x - 80f - (float)(80 * ((num - 1) / 2)), num2)
				: new Vector2(position2.x + 10f + (float)(80 * (num / 2)), num2);
			flag = !flag;
			num++;
		}
		foreach (HudItemIcon hudItemIcon3 in hudItemIcons)
		{
			if (hudItemIcon3 != null && !hudItemIcon3.iconActive && hudItemIcon3.container != null)
			{
				SetContainerActive(hudItemIcon3.container, false);
			}
		}
		list.ForEach(delegate(HudItemIcon icon)
		{
			activeIcons.Remove(icon);
		});
	}

	private static IEnumerator WaitForQuickSlots()
	{
		yield return new WaitUntil(() => GameAccess.MainUI != null);
		yield return new WaitUntil(delegate
		{
			uGUI gui = GameAccess.MainUI;
			return gui != null && gui.quickSlots != null;
		});
		yield return new WaitUntil(delegate
		{
			uGUI gui = GameAccess.MainUI;
			return gui != null && gui.quickSlots != null && GameAccess.GetQuickSlotIcons(gui.quickSlots) != null;
		});
		CoroutineActive = false;
		UpdatePositions();
	}
}
