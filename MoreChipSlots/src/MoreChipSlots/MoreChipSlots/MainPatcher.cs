using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using MoreChipSlots.Configuration;
using MoreChipSlots.InfoObjects;

namespace MoreChipSlots
{
    [BepInPlugin("MoreChipSlots", "MoreChipSlots", "1.0.1")]
    [BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
    public class MainPatcher : BaseUnityPlugin
    {
        public static ManualLogSource logger;

        private const string MODNAME = "MoreChipSlots";
        private const string AUTHOR = "Upgrader Cookay";
        private const string GUID = "MoreChipSlots";
        private const string VERSION = "1.0.1";

        public void Awake()
        {
            logger = base.Logger;
            logger.LogInfo($"{MODNAME} {VERSION} loading...");

            // Options are registered first so a failed patch still leaves the settings reachable.
            MoreChipsConfig.LoadConfig(Config);

            try
            {
                Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), "com.mimes.subnautica.TooManyslots");
            }
            catch (Exception ex)
            {
                logger.LogError("Harmony patches failed; extra slots will not appear in the PDA.");
                logger.LogError(ex);
            }

            // Equipment.slotMapping is what the game consults when it decides which slot an item may
            // go into; it has to list every extra slot regardless of what the UI patch managed to do.
            RegisterSlotTypes();
            logger.LogInfo($"{MODNAME} plugin has been loaded!");
        }

        private static void RegisterSlotTypes()
        {
            if (MoreChipsConfig.FourSlotNumberChoiceIndex.Value)
            {
                Equipment.slotMapping[ModInfo.SlotName13] = EquipmentType.Chip;
                Equipment.slotMapping[ModInfo.SlotName14] = EquipmentType.Chip;
            }

            if (MoreChipsConfig.SixSlotNumberChoiceIndex.Value)
            {
                Equipment.slotMapping[ModInfo.SlotName13] = EquipmentType.Chip;
                Equipment.slotMapping[ModInfo.SlotName14] = EquipmentType.Chip;
                Equipment.slotMapping[ModInfo.SlotName5] = EquipmentType.Chip;
                Equipment.slotMapping[ModInfo.SlotName6] = EquipmentType.Chip;
            }

            if (MoreChipsConfig.EightSlotNumberChoiceIndex.Value)
            {
                Equipment.slotMapping[ModInfo.SlotName13] = EquipmentType.Chip;
                Equipment.slotMapping[ModInfo.SlotName14] = EquipmentType.Chip;
                Equipment.slotMapping[ModInfo.SlotName5] = EquipmentType.Chip;
                Equipment.slotMapping[ModInfo.SlotName6] = EquipmentType.Chip;
                Equipment.slotMapping[ModInfo.SlotName7] = EquipmentType.Chip;
                Equipment.slotMapping[ModInfo.SlotName8] = EquipmentType.Chip;
            }

            if (MoreChipsConfig.MoreBodySlotsNumberChoiceIndex.Value)
            {
                Equipment.slotMapping[ModInfo.SlotName12] = EquipmentType.Body;
            }

            if (MoreChipsConfig.MoreGloveSlotsNumberChoiceIndex.Value)
            {
                Equipment.slotMapping[ModInfo.SlotName9] = EquipmentType.Gloves;
            }

            if (MoreChipsConfig.MoreFootSlotsNumberChoiceIndex.Value)
            {
                Equipment.slotMapping[ModInfo.SlotName11] = EquipmentType.Foots;
            }

            if (MoreChipsConfig.MoreHeadSlotsNumberChoiceIndex.Value)
            {
                Equipment.slotMapping[ModInfo.SlotName10] = EquipmentType.Head;
            }
        }
    }
}
