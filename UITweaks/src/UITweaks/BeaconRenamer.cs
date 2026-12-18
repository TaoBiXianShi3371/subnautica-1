using System.Text;

using HarmonyLib;
using UnityEngine;

namespace UITweaks
{
	using Common;
	using Common.Harmony;

	internal static class BeaconRenamer
	{
		static readonly System.Reflection.MethodInfo writeActionMethod =
			typeof(TooltipFactory).GetMethod("WriteAction", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);

		static void writeAction(StringBuilder sb, string key, string action)
		{
			if (writeActionMethod != null)
			{
				writeActionMethod.Invoke(null, new object[] { sb, key, action });
				return;
			}

			if (sb.Length > 0)
				sb.Append('\n');

			sb.AppendFormat("<size=20><color=#ffffffff>{0}</color> - <color=#00ffffff>{1}</color></size>", key, action);
		}

		static void writeDescription(StringBuilder sb, string description)
		{
			if (sb.Length > 0)
				sb.Append('\n');

			sb.AppendFormat("<size=20><color=#DDDEDEFF>{0}</color></size>", description);
		}

		static void renameBeacon(Beacon beacon)
		{
			if (beacon == null || beacon.beaconLabel == null)
				return;

			beacon.beaconLabel.SetLabel(beacon.label);

			uGUI_UserInput input = uGUI.main.userInput;

			// for receiving events from mouse when opened from inventory
			input.gameObject.ensureComponent<uGUI_GraphicRaycaster>().guiCameraSpace = true;

			uGUI_UserInput.UserInputCallback callback = new(label =>
			{
				beacon.label = label;
				beacon.beaconLabel.SetLabel(label);
			});

			input.RequestString(Language.main.Get("BeaconLabel"), Language.main.Get("BeaconSubmit"),
				beacon.label, 25, callback);

			Cursor.lockState = CursorLockMode.Locked; // resetting cursor to the center of the screen on the next frame
		}

		[OptionalPatch, PatchClass]
		static class Patches
		{
			static bool prepare() => Settings.RenameBeacons.Value;

			[HarmonyPostfix, Patch(typeof(TooltipFactory), "ItemActions")]
			static void TooltipFactory_ItemActions_Postfix(StringBuilder sb, InventoryItem item)
			{
				if (item?.item == null || item.item.GetTechType() != TechType.Beacon)
					return;

				KeyCode customKey = Settings.renameBeaconsKey;
				string btn = customKey == default ? Strings.Mouse.middleButton : GameAccess.keyCodeToString(customKey);
				writeAction(sb, btn, L10n.str(L10n.ids_beaconRename));

				if (customKey != default && Input.GetKeyDown(customKey))
					renameBeacon(item.item.GetComponent<Beacon>());
			}

			[HarmonyPostfix, Patch(typeof(TooltipFactory), "ItemCommons")]
			static void TooltipFactory_ItemCommons_Postfix(StringBuilder sb, TechType techType, GameObject obj)
			{
				if (techType != TechType.Beacon)
					return;

				var beacon = obj != null ? obj.GetComponent<Beacon>() : null;
				if (beacon != null)
					writeDescription(sb, $"{L10n.str(L10n.ids_beaconName)}: \"{beacon.label}\"");
			}

			[HarmonyPostfix, Patch(typeof(Beacon), "OnPickedUp")]
			static void Beacon_OnPickedUp_Postfix(Beacon __instance)
			{
				if (__instance.beaconLabel != null)
					__instance.label = __instance.beaconLabel.GetLabel();
			}

			[HarmonyPostfix, Patch(typeof(uGUI_InventoryTab), "OnPointerClick")]
			static void uGUIInventoryTab_OnPointerClick_Postfix(InventoryItem item, int button)
			{
				if (Settings.renameBeaconsKey == default && item?.item != null &&
					item.item.GetTechType() == TechType.Beacon && button == 2)
					renameBeacon(item.item.GetComponent<Beacon>());
			}
		}
	}
}
