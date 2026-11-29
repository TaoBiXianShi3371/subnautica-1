using System.Collections.Generic;
using UnityEngine;

namespace SlotExtender
{
    internal enum SlotTemplate
    {
        Chip,
        Module,
        ArmLeft,
        ArmRight
    }

    /// <summary>One equipment icon inside the PDA panel.</summary>
    internal sealed class UiSlot
    {
        internal string NodeName;      // GameObject name in the uGUI_Equipment hierarchy
        internal string SlotName;      // key in Equipment.slotMapping / uGUI_EquipmentSlot.slot
        internal Vector2 Position;
        internal SlotTemplate Template;
        internal bool Clone;           // false = vanilla node that only needs repositioning
        internal int LabelIndex = -1;  // module index whose hotkey is drawn above the icon
        internal string Label;         // explicit hotkey text (arm sockets), null = none
    }

    /// <summary>
    /// Builds every slot name once at startup. The arrays returned here become the vehicle
    /// slotIDs / equipment slot lists, so they must keep the vanilla entries in their original
    /// order and only append after them.
    /// </summary>
    internal static class SlotHelper
    {
        private const string SeamothPrefix = "SeamothModule";
        private const string ExosuitPrefix = "ExosuitModule";
        private const string CyclopsPrefix = "Module";
        private const string ChipPrefix = "Chip";

        /// <summary>Custom EquipmentType used by Seamoth arm mods (vanilla has no such type).</summary>
        internal const EquipmentType SeamothArmEquipmentType = (EquipmentType)100;

        internal static string[] ChipExtraSlotIds { get; private set; }
        internal static string[] SeamothSlotIds { get; private set; }
        internal static string[] ExosuitSlotIds { get; private set; }
        internal static string[] CyclopsExtraSlotIds { get; private set; }

        internal static readonly List<UiSlot> UiSlots = new List<UiSlot>();

        internal static bool CyclopsEnabled => SlotConfig.CyclopsExtraSlots;

        internal static void Initialize()
        {
            var extra = SlotConfig.ExtraModuleSlots;

            ChipExtraSlotIds = new string[2];
            for (int i = 0; i < ChipExtraSlotIds.Length; i++)
            {
                ChipExtraSlotIds[i] = ChipPrefix + (i + 3);
            }

            CyclopsExtraSlotIds = new string[extra];
            for (int i = 0; i < extra; i++)
            {
                CyclopsExtraSlotIds[i] = CyclopsPrefix + (SlotConfig.VanillaCyclopsSlots + i + 1);
            }

            var seamoth = new List<string>
            {
                "SeamothModule1", "SeamothModule2", "SeamothModule3", "SeamothModule4"
            };
            for (int i = 0; i < extra; i++)
            {
                seamoth.Add(SeamothPrefix + (SlotConfig.VanillaModuleSlots + i + 1));
            }

            if (SlotConfig.SeamothArmSlots)
            {
                seamoth.Add("SeamothArmLeft");
                seamoth.Add("SeamothArmRight");
            }

            SeamothSlotIds = seamoth.ToArray();

            var exosuit = new List<string>
            {
                "ExosuitArmLeft", "ExosuitArmRight",
                "ExosuitModule1", "ExosuitModule2", "ExosuitModule3", "ExosuitModule4"
            };
            for (int i = 0; i < extra; i++)
            {
                exosuit.Add(ExosuitPrefix + (SlotConfig.VanillaModuleSlots + i + 1));
            }

            ExosuitSlotIds = exosuit.ToArray();

            RegisterSlotMapping();
            BuildUiSlots();
        }

        private static void RegisterSlotMapping()
        {
            foreach (var chip in ChipExtraSlotIds)
            {
                Map(chip, EquipmentType.Chip);
            }

            for (int i = SlotConfig.VanillaModuleSlots; i < SlotConfig.MaxModuleSlots; i++)
            {
                Map(SeamothPrefix + (i + 1), EquipmentType.SeamothModule);
                Map(ExosuitPrefix + (i + 1), EquipmentType.ExosuitModule);
            }

            if (SlotConfig.SeamothArmSlots)
            {
                Map("SeamothArmLeft", SeamothArmEquipmentType);
                Map("SeamothArmRight", SeamothArmEquipmentType);
            }

            if (SlotConfig.CyclopsExtraSlots)
            {
                for (int i = SlotConfig.VanillaCyclopsSlots; i < SlotConfig.VanillaCyclopsSlots + SlotConfig.ExtraModuleSlots; i++)
                {
                    Map(CyclopsPrefix + (i + 1), EquipmentType.CyclopsModule);
                }
            }
        }

        private static void Map(string slot, EquipmentType type)
        {
            if (!Equipment.slotMapping.ContainsKey(slot))
            {
                Equipment.slotMapping.Add(slot, type);
            }
        }

        private static void BuildUiSlots()
        {
            UiSlots.Clear();

            for (int i = 0; i < ChipExtraSlotIds.Length; i++)
            {
                UiSlots.Add(new UiSlot
                {
                    NodeName = ChipExtraSlotIds[i],
                    SlotName = ChipExtraSlotIds[i],
                    Position = SlotLayouts.Chips[i % SlotLayouts.Chips.Length],
                    Template = SlotTemplate.Chip,
                    Clone = true
                });
            }

            BuildVehicleSlots(SeamothPrefix, SlotConfig.VanillaModuleSlots);
            BuildVehicleSlots(ExosuitPrefix, SlotConfig.VanillaModuleSlots);
            BuildArmSlots("ExosuitArmLeft", "ExosuitArmRight", false);

            if (SlotConfig.SeamothArmSlots)
            {
                BuildArmSlots("SeamothArmLeft", "SeamothArmRight", true);
            }

            if (SlotConfig.CyclopsExtraSlots)
            {
                BuildCyclopsSlots();
            }
        }

        private static void BuildVehicleSlots(string prefix, int vanillaCount)
        {
            var slots = SlotLayouts.Slots;

            for (int module = 0; module < SlotConfig.MaxModuleSlots; module++)
            {
                string name = prefix + (module + 1);
                bool vanilla = module < vanillaCount;
                UiSlots.Add(new UiSlot
                {
                    NodeName = name,
                    SlotName = name,
                    Position = slots[module % slots.Length],
                    Template = SlotTemplate.Module,
                    Clone = !vanilla,
                    LabelIndex = module
                });
            }
        }

        private static void BuildArmSlots(string left, string right, bool labelled)
        {
            var arms = SlotLayouts.Arms;
            UiSlots.Add(new UiSlot
            {
                NodeName = left, SlotName = left, Position = arms[0],
                Template = SlotTemplate.ArmLeft, Clone = !ExistsVanilla(left),
                Label = labelled ? SlotConfig.QuickSlotLabel(false, SlotConfig.MaxModuleSlots) : null
            });
            UiSlots.Add(new UiSlot
            {
                NodeName = right, SlotName = right, Position = arms[1],
                Template = SlotTemplate.ArmRight, Clone = !ExistsVanilla(right),
                Label = labelled ? SlotConfig.QuickSlotLabel(false, SlotConfig.MaxModuleSlots + 1) : null
            });
        }

        private static bool ExistsVanilla(string node)
        {
            // Vanilla Prawn Suit arm sockets exist in the equipment prefab; Seamoth arm
            // sockets only exist when an arm mod added them, so they are cloned.
            return node.StartsWith("Exosuit");
        }

        private static void BuildCyclopsSlots()
        {
            var slots = SlotLayouts.Slots;
            var arms = SlotLayouts.Arms;

            for (int module = 0; module < SlotConfig.VanillaCyclopsSlots + SlotConfig.ExtraModuleSlots; module++)
            {
                bool vanilla = module < SlotConfig.VanillaCyclopsSlots;
                Vector2 position;
                if (module < slots.Length)
                {
                    position = slots[module];
                }
                else
                {
                    position = arms[(module - slots.Length) % arms.Length];
                }

                UiSlots.Add(new UiSlot
                {
                    // Cyclops slots are called Module1..Module14 in the equipment, but their
                    // PDA nodes are prefixed so they cannot collide with the vehicle modules.
                    NodeName = "Cyclops" + CyclopsPrefix + (module + 1),
                    SlotName = CyclopsPrefix + (module + 1),
                    Position = position,
                    Template = SlotTemplate.Module,
                    Clone = !vanilla
                });
            }
        }
    }
}
