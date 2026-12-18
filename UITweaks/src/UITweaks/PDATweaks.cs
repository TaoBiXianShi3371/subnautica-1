using System.Linq;
using System.Collections;
using System.Collections.Generic;

using HarmonyLib;
using UnityEngine;

namespace UITweaks
{
	using Common;
	using Common.Harmony;

	using NMGroup = NotificationManager.Group;

	internal static class PDATweaks
	{
		const int tooltipTextSize = 25;
		const int tooltipSmallTextSize = 20;
		const int tooltipSmallTextSizeSpacing = 5;

		static NMGroup getGroupByTabIndex(int index)
		{
			return index switch
			{
				0 => NMGroup.Inventory,
				1 => NMGroup.Blueprints,
				3 => NMGroup.Gallery,
				4 => NMGroup.Log,
				5 => NMGroup.Encyclopedia,
				_ => NMGroup.Undefined
			};
		}

		static void removeNotifications(NMGroup group)
		{
			if (group == NMGroup.Undefined || NotificationManager.main == null)
				return;

			if (GameAccess.notifications(NotificationManager.main) is not IDictionary notifications)
				return;

			List<string> keys = new();

			foreach (DictionaryEntry entry in notifications)
			{
				if (entry.Key is NotificationManager.NotificationId id && id.group == group)
					keys.Add(id.key);
			}

			foreach (string key in keys)
				NotificationManager.main.Remove(group, key);
		}

		static void modifyTooltip(int tabIndex, TooltipData data)
		{
			NMGroup group = getGroupByTabIndex(tabIndex);

			if (Settings.TabHotkeysEnabled.Value && Settings.showToolbarHotkeys)
			{
				KeyCode keycode = Settings.getTabHotkey((PDATab)(tabIndex + 1));
				string key = GameAccess.keyCodeToString(keycode);
				data.prefix.Insert(0, $"<size={tooltipTextSize}><color=#ADF8FFFF>{key}</color> - </size>");
			}

			if (Settings.ShowItemCount.Value)
			{
				int itemCount;

				if (group == NMGroup.Encyclopedia)
					itemCount = PDAEncyclopedia.Serialize()?.Count ?? 0;
				else if (group == NMGroup.Blueprints)
					itemCount = GameAccess.blueprintCount(uGUI_PDA.main);
				else if (tabIndex == 2) // beacons
					itemCount = GameAccess.pingEntries(uGUI_PDA.main?.tabPing as uGUI_PingTab)?.Count ?? 0;
				else
				{
					itemCount = 0;
					if (GameAccess.targets(NotificationManager.main) is IDictionary targets)
					{
						foreach (DictionaryEntry entry in targets)
							if (entry.Key is NotificationManager.NotificationId id && id.group == group)
								itemCount++;
					}
				}

				data.prefix.Append($"<size={tooltipTextSize}> ({itemCount})</size>");
			}

			if (Settings.AllowClearNotifications.Value && NotificationManager.main != null &&
				group != NMGroup.Undefined && NotificationManager.main.GetCount(group) > 0)
			{
				string nextline = $"\n<size={tooltipSmallTextSizeSpacing}>\n</size>";
				string hint = $"{Strings.Mouse.rightButton} - <color=#00ffffff>{L10n.str(L10n.ids_PDAClearNotifications)}</color>";
				data.prefix.Append($"{nextline}<size={tooltipSmallTextSize}>{hint}</size>");
			}
		}

		static IEnumerator tabHotkeys(bool ignoreFirstKey)
		{
			bool ignoreKey = ignoreFirstKey;

			while (uGUI_PDA.main != null && uGUI_PDA.main.currentTabType != PDATab.None)
			{
				foreach (var key in Settings.tabHotkeys)
				{
					if (key.Value >= KeyCode.Alpha1 && key.Value <= KeyCode.Alpha9 && _isHoveredItemBindable()) // ignore alpha keys if we binding slots
						continue;

					if ((FPSInputModule.current == null || !FPSInputModule.current.lockMovement) && Input.GetKeyDown(key.Value))
					{
						if (!ignoreKey || (ignoreKey = false))
							uGUI_PDA.main.OpenTab(key.Key);
					}
				}

				yield return null;
			}

			static bool _isHoveredItemBindable() =>
				uGUI_PDA.main?.currentTabType == PDATab.Inventory &&
				Inventory.main != null && Inventory.main.GetCanBindItem(ItemDragManager.hoveredItem);
		}

		[OptionalPatch, PatchClass]
		static class Patches
		{
			static bool prepare() => Settings.PdaEnabled.Value;

			[HarmonyPostfix, Patch(typeof(uGUI_PDA), "OnToolbarClick")]
			static void toolbarClick(int index, int button)
			{
				if (Settings.AllowClearNotifications.Value && button == 1)
					removeNotifications(getGroupByTabIndex(index));
			}

			[HarmonyPostfix, Patch(typeof(uGUI_PDA), "GetToolbarTooltip")]
			static void getTooltip(int index, TooltipData data)
			{
				if (data != null)
					modifyTooltip(index, data);
			}

			[HarmonyPostfix, Patch(typeof(uGUI_PDA), "OnOpenPDA")]
			static void openPDA()
			{
				// if tab hotkey is pressed before PDA is open it's probably to open storage slot, so ignore first pressed key
				if (Settings.TabHotkeysEnabled.Value)
					UnityHelper.startCoroutine(tabHotkeys(Settings.tabHotkeys.Any(key => Input.GetKeyDown(key.Value))));
			}

			// compatibility patch for SlotExtender mod: don't close PDA when tab hotkey is pressed inside a vehicle
			[HarmonyPrefix, Patch("SlotExtender.SlotExtender, SlotExtender", "TryUseSlotItem", true)]
			static bool keepPDAOpen() =>
				!(Settings.TabHotkeysEnabled.Value && Player.main?.GetPDA()?.isOpen == true);
		}
	}
}
