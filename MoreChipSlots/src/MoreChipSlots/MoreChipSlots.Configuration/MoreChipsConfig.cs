using BepInEx.Configuration;
using Nautilus.Handlers;
using Nautilus.Options;

namespace MoreChipSlots.Configuration
{
    public class MoreChipsConfig
    {
        // The three chip-count options are mutually exclusive; SyncChipSlots keeps them so.
        private const bool DefaultFour = false;
        private const bool DefaultSix = false;
        private const bool DefaultEight = true;
        private const bool DefaultExtra = true;

        public class MoreChipSlotsModOptions : ModOptions
        {
            public MoreChipSlotsModOptions()
                : base("TooManySlots")
            {
                AddItem(FourSlotNumberChoiceIndex.ToModToggleOption());
                AddItem(SixSlotNumberChoiceIndex.ToModToggleOption());
                AddItem(EightSlotNumberChoiceIndex.ToModToggleOption());
                AddItem(MoreBodySlotsNumberChoiceIndex.ToModToggleOption());
                AddItem(MoreFootSlotsNumberChoiceIndex.ToModToggleOption());
                AddItem(MoreGloveSlotsNumberChoiceIndex.ToModToggleOption());
                AddItem(MoreHeadSlotsNumberChoiceIndex.ToModToggleOption());
            }
        }

        public static ConfigEntry<bool> FourSlotNumberChoiceIndex;
        public static ConfigEntry<bool> SixSlotNumberChoiceIndex;
        public static ConfigEntry<bool> EightSlotNumberChoiceIndex;
        public static ConfigEntry<bool> MoreBodySlotsNumberChoiceIndex;
        public static ConfigEntry<bool> MoreGloveSlotsNumberChoiceIndex;
        public static ConfigEntry<bool> MoreFootSlotsNumberChoiceIndex;
        public static ConfigEntry<bool> MoreHeadSlotsNumberChoiceIndex;

        public static void LoadConfig(ConfigFile config)
        {
            // Labels are the English texts; the options screen translates them through language/*.json.
            FourSlotNumberChoiceIndex = config.Bind("ChipSlots", "4 ChipSlots", DefaultFour, "Adds 2 extra chip slots");
            SixSlotNumberChoiceIndex = config.Bind("ChipSlots", "6 ChipSlots", DefaultSix, "Adds 4 extra chip slots");
            EightSlotNumberChoiceIndex = config.Bind("ChipSlots", "8 ChipSlots", DefaultEight, "Adds 6 extra chip slots + bonus slots");
            MoreBodySlotsNumberChoiceIndex = config.Bind("ExtraSlots", "Body Slots", DefaultExtra, "Adds 1 extra body slot");
            MoreFootSlotsNumberChoiceIndex = config.Bind("ExtraSlots", "Foot Slots", DefaultExtra, "Adds 1 extra foot slot");
            MoreGloveSlotsNumberChoiceIndex = config.Bind("ExtraSlots", "Glove Slots", DefaultExtra, "Adds 1 extra glove slot");
            MoreHeadSlotsNumberChoiceIndex = config.Bind("ExtraSlots", "Head Slots", DefaultExtra, "Adds 1 extra head slot");

            // A config file written by an older build holds the old defaults (all false); those
            // values are the player's, so they are kept and only a fresh install gets the new ones.

            FourSlotNumberChoiceIndex.SettingChanged += delegate { SyncChipSlots(FourSlotNumberChoiceIndex); };
            SixSlotNumberChoiceIndex.SettingChanged += delegate { SyncChipSlots(SixSlotNumberChoiceIndex); };
            EightSlotNumberChoiceIndex.SettingChanged += delegate { SyncChipSlots(EightSlotNumberChoiceIndex); };

            OptionsPanelHandler.RegisterModOptions(new MoreChipSlotsModOptions());
        }

        private static void SyncChipSlots(ConfigEntry<bool> changed)
        {
            if (changed == FourSlotNumberChoiceIndex && FourSlotNumberChoiceIndex.Value)
            {
                SixSlotNumberChoiceIndex.Value = false;
                EightSlotNumberChoiceIndex.Value = false;
            }

            if (changed == SixSlotNumberChoiceIndex && SixSlotNumberChoiceIndex.Value)
            {
                FourSlotNumberChoiceIndex.Value = false;
                EightSlotNumberChoiceIndex.Value = false;
            }

            if (changed == EightSlotNumberChoiceIndex && EightSlotNumberChoiceIndex.Value)
            {
                FourSlotNumberChoiceIndex.Value = false;
                SixSlotNumberChoiceIndex.Value = false;
            }
        }
    }
}
