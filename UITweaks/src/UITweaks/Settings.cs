using System;
using System.Collections.Generic;
using BepInEx.Configuration;
using Nautilus.Handlers;
using Nautilus.Options;
using UnityEngine;

namespace UITweaks
{
	using Common;
	using Common.Harmony;
	using UITweaks.StorageTweaks;

	internal static class Settings
	{
		// ---- Bulk crafting ----
		public static ConfigEntry<bool> BulkCraftEnabled;
		public static ConfigEntry<bool> ChangeCraftDuration;
		public static ConfigEntry<bool> ChangePowerConsumption;
		public static ConfigEntry<bool> FasterAnim;

		// ---- PDA tweaks ----
		public static ConfigEntry<bool> PdaEnabled;
		public static ConfigEntry<bool> PingTogglesEnabled;
		public static ConfigEntry<bool> AllowClearNotifications;
		public static ConfigEntry<bool> TabHotkeysEnabled;
		public static ConfigEntry<bool> ShowItemCount;
		public static ConfigEntry<PingType> PrimaryPingType;
		public static ConfigEntry<PingType> SecondaryPingType;
		public static ConfigEntry<PingType> TertiaryPingType;
		public static ConfigEntry<bool> ShowToolbarHotkeys;
		public static ConfigEntry<string> TabHotkeyInventory;
		public static ConfigEntry<string> TabHotkeyJournal;
		public static ConfigEntry<string> TabHotkeyPing;
		public static ConfigEntry<string> TabHotkeyGallery;
		public static ConfigEntry<string> TabHotkeyLog;
		public static ConfigEntry<string> TabHotkeyEncyclopedia;

		// ---- Storage tweaks ----
		public static ConfigEntry<bool> StorageEnabled;
		public static ConfigEntry<bool> AllInOneActions;
		public static ConfigEntry<bool> ShowContentsInfo;
		public static ConfigEntry<int> ShowMaxItemCount;
		public static ConfigEntry<bool> ShowSlotsInfo;
		public static ConfigEntry<bool> MultilineLabels;
		public static ConfigEntry<bool> Autoname;
		public static ConfigEntry<int> AutonameMaxItemCount;

		// ---- General ----
		public static ConfigEntry<bool> RenameBeacons;
		public static ConfigEntry<string> RenameBeaconsKey;
		public static ConfigEntry<bool> BuilderMenuHotkeys;
		public static ConfigEntry<bool> ShowSaveSlotID;
		public static ConfigEntry<bool> HideMessagesWhileLoading;
		public static ConfigEntry<string> OptionsSpacing;

		public static KeyCode renameBeaconsKey => parseKeyCode(RenameBeaconsKey.Value, KeyCode.None);
		public static bool showToolbarHotkeys => ShowToolbarHotkeys.Value;

		public static KeyCode parseKeyCode(string str, KeyCode fallback) =>
			Enum.TryParse(str, true, out KeyCode key) ? key : fallback;

		static KeyValuePair<PDATab, KeyCode>[] _tabHotkeys;

		public static KeyValuePair<PDATab, KeyCode>[] tabHotkeys
		{
			get
			{
				return _tabHotkeys ??= new[]
				{
					new KeyValuePair<PDATab, KeyCode>(PDATab.Inventory, parseKeyCode(TabHotkeyInventory.Value, KeyCode.Alpha1)),
					new KeyValuePair<PDATab, KeyCode>(PDATab.Journal, parseKeyCode(TabHotkeyJournal.Value, KeyCode.Alpha2)),
					new KeyValuePair<PDATab, KeyCode>(PDATab.Ping, parseKeyCode(TabHotkeyPing.Value, KeyCode.Alpha3)),
					new KeyValuePair<PDATab, KeyCode>(PDATab.Gallery, parseKeyCode(TabHotkeyGallery.Value, KeyCode.Alpha4)),
					new KeyValuePair<PDATab, KeyCode>(PDATab.Log, parseKeyCode(TabHotkeyLog.Value, KeyCode.Alpha5)),
					new KeyValuePair<PDATab, KeyCode>(PDATab.Encyclopedia, parseKeyCode(TabHotkeyEncyclopedia.Value, KeyCode.Alpha6))
				};
			}
		}

		public static KeyCode getTabHotkey(PDATab tab)
		{
			foreach (var pair in tabHotkeys)
				if (pair.Key == tab)
					return pair.Value;

			return KeyCode.None;
		}

		public static void Initialize(ConfigFile config)
		{
			BulkCraftEnabled = config.Bind("Bulk crafting", "Enabled", true,
				"Ability to change the craft amount for the item using mouse wheel on the crafting tooltip");
			ChangeCraftDuration = config.Bind("Bulk crafting", "Change craft duration", false,
				"Increase the duration for crafting the items based on the craft amount");
			ChangePowerConsumption = config.Bind("Bulk crafting", "Change power consumption", false,
				"Increase the power consumption for crafting the items based on the craft amount");
			FasterAnim = config.Bind("Bulk crafting", "Faster animations for the items", false,
				"Ingredients for crafting and crafted items will fly from/to inventory faster, based on the craft amount");

			PdaEnabled = config.Bind("PDA tweaks", "Enabled", true, "PDA tweaks");
			PingTogglesEnabled = config.Bind("PDA tweaks", "Toggles for beacons", false,
				"Additional buttons in the Beacon Manager for toggling beacons and signals based on their color");
			AllowClearNotifications = config.Bind("PDA tweaks", "Allow to clear notifications", false,
				"Notifications on the PDA tabs can be cleared with right mouse click");
			TabHotkeysEnabled = config.Bind("PDA tweaks", "Tab hotkeys", false,
				"Switch between the tabs in the PDA with 1-6 keys (or custom keys)");
			ShowItemCount = config.Bind("PDA tweaks", "Show item count", false,
				"Show number of items for the each tab on the tab tooltip");
			PrimaryPingType = config.Bind("PDA tweaks", "Primary ping type", PingType.Beacon,
				"Ping type for the first group of beacon manager toggle buttons");
			SecondaryPingType = config.Bind("PDA tweaks", "Secondary ping type", PingType.Signal,
				"Ping type for the second group of beacon manager toggle buttons");
			TertiaryPingType = config.Bind("PDA tweaks", "Tertiary ping type", PingType.MapRoomCamera,
				"Ping type for the single tertiary beacon manager toggle button");
			ShowToolbarHotkeys = config.Bind("PDA tweaks", "Show hotkeys in tooltips", false,
				"Show tab hotkeys and builder menu hotkeys in tooltips");
			TabHotkeyInventory = config.Bind("PDA tweaks", "Tab hotkey: Inventory", "Alpha1", "KeyCode name for the Inventory tab");
			TabHotkeyJournal = config.Bind("PDA tweaks", "Tab hotkey: Journal", "Alpha2", "KeyCode name for the Journal tab");
			TabHotkeyPing = config.Bind("PDA tweaks", "Tab hotkey: Ping", "Alpha3", "KeyCode name for the Ping tab");
			TabHotkeyGallery = config.Bind("PDA tweaks", "Tab hotkey: Gallery", "Alpha4", "KeyCode name for the Gallery tab");
			TabHotkeyLog = config.Bind("PDA tweaks", "Tab hotkey: Log", "Alpha5", "KeyCode name for the Log tab");
			TabHotkeyEncyclopedia = config.Bind("PDA tweaks", "Tab hotkey: Encyclopedia", "Alpha6", "KeyCode name for the Encyclopedia tab");

			StorageEnabled = config.Bind("Storage tweaks", "Enabled", true, "Storage tweaks");
			AllInOneActions = config.Bind("Storage tweaks", "All-in-one actions", false,
				"All available storage actions (open, change label, pack up) will be accessible by hovering over the storage rather than over different parts of it");
			ShowContentsInfo = config.Bind("Storage tweaks", "Show storage contents info", false,
				"Contents of the storage and free slots count will be shown by hovering over the storage");
			ShowMaxItemCount = config.Bind("Storage tweaks", "Max item count shown", 5,
				new ConfigDescription("If the storage has different types of items, show first N of them (sorted by the count)",
					new AcceptableValueRange<int>(0, 10)));
			ShowSlotsInfo = config.Bind("Storage tweaks", "Show free slots count", false,
				"Number of free slots in the storage (and total number) will be shown by hovering over the storage");
			MultilineLabels = config.Bind("Storage tweaks", "Multiline labels", false,
				"Allows for storage labels to be multiline. Required for storage auto-naming. To apply it properly restart the game to the main menu.");
			Autoname = config.Bind("Storage tweaks", "Storage auto-naming", false,
				"For storages with labels, change label automatically to reflect the contents.\n" +
				"<color=#ffffff><b>Doesn't apply to manually changed labels.\n" +
				"To enable auto-naming for changed labels again, delete the label.</b></color>");
			AutonameMaxItemCount = config.Bind("Storage tweaks", "Max item count for auto-naming", 3,
				new ConfigDescription("If the storage has different types of items, use first N of them (sorted by the count) for auto-naming",
					new AcceptableValueRange<int>(1, 5)));

			RenameBeacons = config.Bind("General", "Rename beacons in inventory", true,
				"Use middle mouse button (or custom hotkey) to rename beacons that are in the inventory");
			RenameBeaconsKey = config.Bind("General", "Rename beacon hotkey", "None",
				"Custom KeyCode for renaming a beacon under the cursor in the inventory; None uses the middle mouse button");
			BuilderMenuHotkeys = config.Bind("General", "Hotkeys for builder menu tabs", true,
				"Switch between the tabs in the builder menu with 1-5 keys");
			ShowSaveSlotID = config.Bind("General", "Show save slot ID", true,
				"Show save slot ID on the load buttons");
			HideMessagesWhileLoading = config.Bind("General", "Hide messages while loading", true,
				"Don't show messages that are added during loading the game");
			OptionsSpacing = config.Bind("General", "Options spacing", "Default",
				"Vertical spacing between options in the 'Mods' options tab: Default, Tight or Compact");
		}

		public static void RegisterOptions()
		{
			// labels/tooltips use the English text as key; these two choice labels are not in the game language tables
			LanguageHandler.SetLanguageLine("Tight", "Tight", "English");
			LanguageHandler.SetLanguageLine("Compact", "Compact", "English");

			OptionsPanelHandler.RegisterModOptions(new UITweaksModOptions());
		}

		internal static void applySideEffects(string id)
		{
			HarmonyHelper.updateOptionalPatches();

			switch (id)
			{
				case "storage.showContentsInfo":
				case "storage.showMaxItemCount":
				case "storage.showSlotsInfo":
					StorageContentsInfo.invalidateAll();
					break;

				case "storage.enabled":
				case "storage.allInOneActions":
					StorageActions.updateStorages();
					StorageAutoname.updateAllLabels();
					break;

				case "storage.multilineLabels":
				case "storage.autoname":
				case "storage.autonameMaxItemCount":
					StorageAutoname.updateAllLabels();
					break;

				case "general.optionsSpacing":
					global::UITweaks.OptionsSpacing.applyFromSettings();
					break;
			}
		}

		private sealed class UITweaksModOptions : ModOptions
		{
			readonly List<(OptionItem item, Func<bool> visible)> items = new();

			public UITweaksModOptions() : base("UI Tweaks")
			{
				var subBulk = new Func<bool>(() => BulkCraftEnabled.Value);
				var subPda = new Func<bool>(() => PdaEnabled.Value);
				var storageOn = new Func<bool>(() => StorageEnabled.Value);
				var contentsOn = new Func<bool>(() => StorageEnabled.Value && ShowContentsInfo.Value);
				var autonameOn = new Func<bool>(() => StorageEnabled.Value && MultilineLabels.Value);
				var autonameCountOn = new Func<bool>(() => StorageEnabled.Value && MultilineLabels.Value && Autoname.Value);

				// Bulk crafting
				addToggle("bulkCrafting.enabled", "Bulk crafting",
					"Ability to change the craft amount for the item using mouse wheel on the crafting tooltip",
					BulkCraftEnabled.Value, id => BulkCraftEnabled.Value = id);
				addToggle("bulkCrafting.changeCraftDuration", "Change craft duration",
					"Increase the duration for crafting the items based on the craft amount",
					ChangeCraftDuration.Value, id => ChangeCraftDuration.Value = id, subBulk);
				addToggle("bulkCrafting.changePowerConsumption", "Change power consumption",
					"Increase the power consumption for crafting the items based on the craft amount",
					ChangePowerConsumption.Value, id => ChangePowerConsumption.Value = id, subBulk);
				addToggle("bulkCrafting.inventoryItemsFasterAnim", "Faster animations for the items",
					"Ingredients for crafting and crafted items will fly from/to inventory faster, based on the craft amount",
					FasterAnim.Value, id => FasterAnim.Value = id, subBulk);

				// PDA tweaks
				addToggle("pdaTweaks.enabled", "PDA tweaks", null, PdaEnabled.Value, id => PdaEnabled.Value = id);
				addToggle("pdaTweaks.pingTogglesEnabled", "Toggles for beacons",
					"Additional buttons in the Beacon Manager for toggling beacons and signals based on their color",
					PingTogglesEnabled.Value, id => PingTogglesEnabled.Value = id, subPda);
				addToggle("pdaTweaks.allowClearNotifications", "Allow to clear notifications",
					"Notifications on the PDA tabs can be cleared with right mouse click",
					AllowClearNotifications.Value, id => AllowClearNotifications.Value = id, subPda);
				addToggle("pdaTweaks.tabHotkeysEnabled", "Tab hotkeys",
					"Switch between the tabs in the PDA with 1-6 keys (or custom keys)",
					TabHotkeysEnabled.Value, id => TabHotkeysEnabled.Value = id, subPda);
				addToggle("pdaTweaks.showItemCount", "Show item count",
					"Show number of items for the each tab on the tab tooltip",
					ShowItemCount.Value, id => ShowItemCount.Value = id, subPda);

				// Storage tweaks
				addToggle("storageTweaks.enabled", "Storage tweaks", null, StorageEnabled.Value, id => StorageEnabled.Value = id);
				addToggle("storageTweaks.allInOneActions", "All-in-one actions",
					"All available storage actions (open, change label, pack up) will be accessible by hovering over the storage rather than over different parts of it",
					AllInOneActions.Value, id => AllInOneActions.Value = id, storageOn);
				addToggle("storageTweaks.showContentsInfo", "Show storage contents info",
					"Contents of the storage and free slots count will be shown by hovering over the storage",
					ShowContentsInfo.Value, id => ShowContentsInfo.Value = id, storageOn);
				addSlider("storageTweaks.showMaxItemCount", "Max item count shown",
					"If the storage has different types of items, show first N of them (sorted by the count)",
					0f, 10f, ShowMaxItemCount.Value, id => ShowMaxItemCount.Value = id, contentsOn);
				addToggle("storageTweaks.showSlotsInfo", "Show free slots count",
					"Number of free slots in the storage (and total number) will be shown by hovering over the storage",
					ShowSlotsInfo.Value, id => ShowSlotsInfo.Value = id, contentsOn);
				addToggle("storageTweaks.multilineLabels", "Multiline labels",
					"Allows for storage labels to be multiline. Required for storage auto-naming. To apply it properly restart the game to the main menu.",
					MultilineLabels.Value, id => MultilineLabels.Value = id, storageOn);
				addToggle("storageTweaks.autoname", "Storage auto-naming",
					"For storages with labels, change label automatically to reflect the contents.\n" +
					"<color=#ffffff><b>Doesn't apply to manually changed labels.\n" +
					"To enable auto-naming for changed labels again, delete the label.</b></color>",
					Autoname.Value, id => Autoname.Value = id, autonameOn);
				addSlider("storageTweaks.autonameMaxItemCount", "Max item count for auto-naming",
					"If the storage has different types of items, use first N of them (sorted by the count) for auto-naming",
					1f, 5f, AutonameMaxItemCount.Value, id => AutonameMaxItemCount.Value = id, autonameCountOn);

				// General
				addToggle("general.renameBeacons", "Rename beacons in the inventory",
					"Use middle mouse button (or custom hotkey) to rename beacons that are in the inventory",
					RenameBeacons.Value, id => RenameBeacons.Value = id);
				addToggle("general.builderMenuTabHotkeysEnabled", "Hotkeys for builder menu tabs",
					"Switch between the tabs in the builder menu with 1-5 keys",
					BuilderMenuHotkeys.Value, id => BuilderMenuHotkeys.Value = id);
				addToggle("general.showSaveSlotID", "Show save slot ID",
					"Show save slot ID on the load buttons",
					ShowSaveSlotID.Value, id => ShowSaveSlotID.Value = id);
				addToggle("general.hideMessagesWhileLoading", "Hide messages while loading",
					"Don't show messages that are added during loading the game",
					HideMessagesWhileLoading.Value, id => HideMessagesWhileLoading.Value = id);

				var spacing = ModChoiceOption<string>.Create("general.optionsSpacing", "Options spacing",
					new[] { "Default", "Tight", "Compact" }, OptionsSpacing.Value,
					"Vertical spacing between options in the 'Mods' options tab");
				spacing.OnChanged += (_, e) =>
				{
					if (OptionsSpacing.Value != e.Value)
						OptionsSpacing.Value = e.Value;

					applySideEffects("general.optionsSpacing");
				};
				AddItem(spacing);
				items.Add((spacing, null));
			}

			void addToggle(string id, string label, string tooltip, bool value, Action<bool> setter, Func<bool> visible = null)
			{
				var opt = ModToggleOption.Create(id, label, value, tooltip);
				opt.OnChanged += (_, e) =>
				{
					setter(e.Value);
					applySideEffects(id);
				};
				AddItem(opt);
				items.Add((opt, visible));
			}

			void addSlider(string id, string label, string tooltip, float min, float max, int value, Action<int> setter, Func<bool> visible = null)
			{
				var opt = ModSliderOption.Create(id, label, min, max, value, value, "{0:F0}", 1f, tooltip);
				opt.OnChanged += (_, e) =>
				{
					setter(Mathf.RoundToInt(e.Value));
					applySideEffects(id);
				};
				AddItem(opt);
				items.Add((opt, visible));
			}

			public override void BuildModOptions(uGUI_TabbedControlsPanel panel, int modsTabIndex, IReadOnlyCollection<OptionItem> options)
			{
				string title = Language.main != null ? Language.main.Get(Name) : Name;
				panel.AddHeading(modsTabIndex, title);

				foreach (var (item, visible) in items)
					if (visible == null || visible())
						item.AddToPanel(panel, modsTabIndex);
			}
		}
	}
}
