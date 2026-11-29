using UnityEngine;

namespace SlotExtender
{
    /// <summary>
    /// Every tunable value lives here as a compile-time constant on purpose: the shipped
    /// plugin folder must stay free of configuration files (DLL + language + LICENSE only).
    /// Change a value, rebuild, done.
    /// </summary>
    internal static class SlotConfig
    {
        /// <summary>Total module slots per vehicle (vanilla 4 + extra). Upstream allowed 5..12.</summary>
        internal const int MaxModuleSlots = 12;

        /// <summary>Vanilla Seamoth / Exosuit module slot count.</summary>
        internal const int VanillaModuleSlots = 4;

        /// <summary>Vanilla Cyclops module slot count.</summary>
        internal const int VanillaCyclopsSlots = 6;

        /// <summary>Extra module slots handed to the Seamoth and the Prawn Suit.</summary>
        internal static int ExtraModuleSlots => MaxModuleSlots - VanillaModuleSlots;

        /// <summary>Add the eight extra slots to the Cyclops upgrade console as well.</summary>
        internal static readonly bool CyclopsExtraSlots = true;

        /// <summary>
        /// Two extra Seamoth "arm" slots exist for arm-style mods. Vanilla has no such
        /// equipment type, so they stay off unless a modded arm module is installed.
        /// </summary>
        internal static readonly bool SeamothArmSlots = false;

        /// <summary>Grid layout (4 rows x 3 columns) instead of the radial layout.</summary>
        internal static readonly bool UseGridLayout = true;

        /// <summary>
        /// A Seamoth has four physical storage hatches. A storage module placed in slot
        /// 5..(4+offset) is reachable through hatch (slot % offset). 0 = no extra storage slots.
        /// </summary>
        internal const int SeamothStorageOffset = 4;

        /// <summary>Prawn Suit keeps at most four storage modules (its container grows per module).</summary>
        internal const int ExosuitStorageLimit = 4;

        internal static readonly Color SlotTextColor = new Color(0.45f, 1f, 0.45f, 1f);

        /// <summary>T opens the vehicle upgrade console while seated.</summary>
        internal const KeyCode UpgradeKey = KeyCode.T;

        /// <summary>R opens the Prawn Suit storage while seated.</summary>
        internal const KeyCode StorageKey = KeyCode.R;

        /// <summary>Hotkeys for module slots 6..12 (slots 1..5 keep the vanilla buttons).</summary>
        internal static readonly KeyCode[] ExtraSlotKeys =
        {
            KeyCode.Alpha6,
            KeyCode.Alpha7,
            KeyCode.Alpha8,
            KeyCode.Alpha9,
            KeyCode.Alpha0,
            KeyCode.Slash,
            KeyCode.Equals
        };

        /// <summary>Human readable label drawn above a slot for the given module index (0 based).</summary>
        internal static string KeyLabel(int moduleIndex)
        {
            if (moduleIndex < 5)
            {
                var button = (GameInput.Button)((int)GameInput.Button.Slot1 + moduleIndex);
                return GameInput.FormatButton(button, false);
            }

            int key = moduleIndex - 5;
            if (key >= ExtraSlotKeys.Length)
            {
                return string.Empty;
            }

            return KeyName(ExtraSlotKeys[key]);
        }

        private static string KeyName(KeyCode key)
        {
            switch (key)
            {
                case KeyCode.Alpha0: return "0";
                case KeyCode.Alpha1: return "1";
                case KeyCode.Alpha2: return "2";
                case KeyCode.Alpha3: return "3";
                case KeyCode.Alpha4: return "4";
                case KeyCode.Alpha5: return "5";
                case KeyCode.Alpha6: return "6";
                case KeyCode.Alpha7: return "7";
                case KeyCode.Alpha8: return "8";
                case KeyCode.Alpha9: return "9";
                case KeyCode.Slash: return "/";
                case KeyCode.Equals: return "=";
                default: return key.ToString();
            }
        }
    }
}
