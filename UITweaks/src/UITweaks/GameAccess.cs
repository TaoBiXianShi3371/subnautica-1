using System.Collections;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace UITweaks
{
	// Cached reflection for private members of the current game assembly
	internal static class GameAccess
	{
		const BindingFlags np = BindingFlags.Instance | BindingFlags.NonPublic;
		const BindingFlags sp = BindingFlags.Static | BindingFlags.NonPublic;

		// ---- uGUI_PingTab ----
		static readonly FieldInfo pingEntriesField = typeof(uGUI_PingTab).GetField("entries", np);
		public static IDictionary pingEntries(uGUI_PingTab tab) => tab == null ? null : pingEntriesField?.GetValue(tab) as IDictionary;

		static readonly FieldInfo pingsField = typeof(PingManager).GetField("pings", sp);
		public static int pingCount => (pingsField?.GetValue(null) as ICollection)?.Count ?? 0;

		// ---- uGUI_PingEntry progress / blueprint tab ----
		static readonly FieldInfo blueprintsEntriesField = typeof(uGUI_BlueprintsTab).GetField("entries", np);
		static readonly FieldInfo categoryEntriesField =
			typeof(uGUI_BlueprintsTab).GetNestedType("CategoryEntry", BindingFlags.NonPublic)?.GetField("entries", np);
		static readonly FieldInfo blueprintProgressField = typeof(uGUI_BlueprintEntry).GetField("_progress", np);
		static readonly FieldInfo blueprintProgressTotalField = typeof(uGUI_BlueprintProgress).GetField("total", np);

		public static int blueprintCount(uGUI_PDA pda)
		{
			if (pda == null || blueprintsEntriesField == null || categoryEntriesField == null || blueprintProgressField == null)
				return 0;

			int count = 0;

			if (blueprintsEntriesField.GetValue(pda.tabJournal) is not IDictionary categories)
				return 0;

			foreach (DictionaryEntry cat in categories)
			{
				if (categoryEntriesField.GetValue(cat.Value) is not IDictionary entries)
					continue;

				foreach (DictionaryEntry entry in entries)
				{
					var progress = blueprintProgressField.GetValue(entry.Value);
					if (progress == null)
					{
						count++;
						continue;
					}

					if (blueprintProgressTotalField != null &&
						blueprintProgressTotalField.GetValue(progress) is int total && total == -1)
						count++;
				}
			}

			return count;
		}

		// ---- NotificationManager ----
		static readonly FieldInfo notificationsField = typeof(NotificationManager).GetField("notifications", np);
		static readonly FieldInfo targetsField = typeof(NotificationManager).GetField("targets", np);

		public static IDictionary notifications(NotificationManager nm) => nm == null ? null : notificationsField?.GetValue(nm) as IDictionary;
		public static IDictionary targets(NotificationManager nm) => nm == null ? null : targetsField?.GetValue(nm) as IDictionary;

		// ---- uGUI_Tooltip ----
		static readonly FieldInfo tooltipVisibleField = typeof(uGUI_Tooltip).GetField("visible", sp);
		static readonly AccessTools.FieldRef<bool> tooltipVisibleRef =
			tooltipVisibleField != null ? AccessTools.StaticFieldRefAccess<bool>(tooltipVisibleField) : null;

		public static bool tooltipVisible => tooltipVisibleRef == null || tooltipVisibleRef();

		// ---- GhostCrafter ----
		public static readonly AccessTools.FieldRef<GhostCrafter, PowerRelay> ghostCrafterPowerRelay =
			AccessTools.FieldRefAccess<GhostCrafter, PowerRelay>("powerRelay");

		// ---- uGUI_IconNotifier ----
		static readonly FieldInfo iconNotifierQueueField = typeof(uGUI_IconNotifier).GetField("queue", np);

		public static int iconNotifierQueueCount(uGUI_IconNotifier notifier)
		{
			if (notifier == null || iconNotifierQueueField?.GetValue(notifier) is not ICollection queue)
				return 0;

			return queue.Count;
		}

		// ---- key code display ----
		public static string keyCodeToString(KeyCode keyCode)
		{
			if (keyCode >= KeyCode.Alpha0 && keyCode <= KeyCode.Alpha9)
				return ((int)keyCode - 48).ToString();

			return keyCode switch
			{
				KeyCode.Mouse0 => "MouseButtonLeft",
				KeyCode.Mouse1 => "MouseButtonRight",
				KeyCode.Mouse2 => "MouseButtonMiddle",
				_ => keyCode.ToString()
			};
		}
	}
}
