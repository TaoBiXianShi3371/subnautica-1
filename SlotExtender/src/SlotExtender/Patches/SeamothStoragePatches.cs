using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;

namespace SlotExtender.Patches
{
    /// <summary>
    /// The four Seamoth hatches only know their own slot 0-3. When a storage module sits in an
    /// extra slot the hatch falls back to slotID + offset, and opening a slot through a hotkey
    /// enables the matching hatch model.
    /// </summary>
    internal static class SeamothStoragePatches
    {
        private static ItemsContainer GetStorageInSlot(Vehicle vehicle, int slotID, TechType techType)
        {
            ItemsContainer container = vehicle.GetStorageInSlot(slotID, techType);
            if (container != null || SlotConfig.SeamothStorageOffset <= 0)
            {
                return container;
            }

            return vehicle.GetStorageInSlot(slotID + SlotConfig.SeamothStorageOffset, techType);
        }

        private static IEnumerable<CodeInstruction> ReplaceStorageGetter(IEnumerable<CodeInstruction> instructions)
        {
            MethodInfo original = AccessTools.Method(typeof(Vehicle), "GetStorageInSlot",
                new[] { typeof(int), typeof(TechType) });
            MethodInfo replacement = AccessTools.Method(typeof(SeamothStoragePatches), nameof(GetStorageInSlot));

            List<CodeInstruction> list = instructions.ToList();
            foreach (CodeInstruction instruction in list)
            {
                if (instruction.opcode == OpCodes.Callvirt && Equals(instruction.operand, original))
                {
                    instruction.opcode = OpCodes.Call;
                    instruction.operand = replacement;
                }
            }

            return list;
        }

        [HarmonyPatch(typeof(SeamothStorageInput), "OpenPDA")]
        internal static class OpenPdaPatch
        {
            [HarmonyTranspiler]
            private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                return ReplaceStorageGetter(instructions);
            }
        }

        [HarmonyPatch(typeof(SeamothStorageInput), "OnHandClick")]
        internal static class OnHandClickPatch
        {
            [HarmonyTranspiler]
            private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                return ReplaceStorageGetter(instructions);
            }
        }

        [HarmonyPatch(typeof(SeamothStorageInput), "OpenFromExternal")]
        internal static class OpenFromExternalPatch
        {
            [HarmonyTranspiler]
            private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                return ReplaceStorageGetter(instructions);
            }
        }

        /// <summary>
        /// Keeps the hatch models in sync: a storage module in slot N+offset lights up hatch N,
        /// and an empty hatch stays usable when slot N holds something else.
        /// </summary>
        [HarmonyPatch(typeof(Vehicle), "OnUpgradeModuleChange")]
        internal static class UpgradeModuleChangePatch
        {
            [HarmonyPostfix]
            private static void Postfix(Vehicle __instance, int slotID, TechType techType, bool added)
            {
                if (SlotConfig.SeamothStorageOffset <= 0 || !(__instance is SeaMoth seamoth) || seamoth.storageInputs == null)
                {
                    return;
                }

                int offset = SlotConfig.SeamothStorageOffset;

                if (slotID >= 0 && slotID < offset && slotID < seamoth.storageInputs.Length
                    && techType != TechType.VehicleStorageModule)
                {
                    InventoryItem extra = seamoth.GetSlotItem(slotID + offset);
                    if (extra != null && extra.item.GetTechType() == TechType.VehicleStorageModule)
                    {
                        seamoth.storageInputs[slotID].SetEnabled(true);
                    }
                }
                else if (slotID >= offset && slotID < offset + seamoth.storageInputs.Length
                         && techType == TechType.VehicleStorageModule)
                {
                    seamoth.storageInputs[slotID - offset].SetEnabled(added);
                }
            }
        }
    }
}
