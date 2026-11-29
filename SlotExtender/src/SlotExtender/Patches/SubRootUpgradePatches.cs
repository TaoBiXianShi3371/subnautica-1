using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace SlotExtender.Patches
{
    /// <summary>
    /// Both SubRoot methods are hardcoded to six "ModuleN" slots. Replacing them keeps the
    /// vanilla behaviour for slots 1-6 and simply keeps counting up to Module14.
    /// </summary>
    internal static class SubRootUpgradePatches
    {
        private static int CyclopsSlotCount => SlotConfig.VanillaCyclopsSlots + SlotConfig.ExtraModuleSlots;

        private static Dictionary<TechType, float> _hullReinforcement;

        private static Dictionary<TechType, float> HullReinforcement
        {
            get
            {
                if (_hullReinforcement == null)
                {
                    var field = AccessTools.Field(typeof(SubRoot), "hullReinforcement");
                    _hullReinforcement = field != null ? field.GetValue(null) as Dictionary<TechType, float> : null;
                }

                return _hullReinforcement;
            }
        }

        [HarmonyPatch(typeof(SubRoot), "SetCyclopsUpgrades")]
        internal static class SetCyclopsUpgradesPatch
        {
            [HarmonyPrefix]
            private static bool Prefix(SubRoot __instance)
            {
                if (!SlotConfig.CyclopsExtraSlots)
                {
                    return true;
                }

                if (__instance.upgradeConsole == null)
                {
                    return false;
                }

                var live = __instance.GetComponent<LiveMixin>();
                if (live != null && !live.IsAlive())
                {
                    return false;
                }

                __instance.shieldUpgrade = false;
                __instance.sonarUpgrade = false;
                __instance.vehicleRepairUpgrade = false;
                __instance.decoyTubeSizeIncreaseUpgrade = false;
                __instance.thermalReactorUpgrade = false;

                int count = CyclopsSlotCount;
                var types = new TechType[count];
                Equipment modules = __instance.upgradeConsole.modules;

                for (int i = 0; i < count; i++)
                {
                    TechType type = modules.GetTechTypeInSlot("Module" + (i + 1));
                    switch (type)
                    {
                        case TechType.CyclopsShieldModule:
                            __instance.shieldUpgrade = true;
                            break;
                        case TechType.CyclopsSonarModule:
                            __instance.sonarUpgrade = true;
                            break;
                        case TechType.CyclopsSeamothRepairModule:
                            __instance.vehicleRepairUpgrade = true;
                            break;
                        case TechType.CyclopsDecoyModule:
                            __instance.decoyTubeSizeIncreaseUpgrade = true;
                            break;
                        case TechType.CyclopsThermalReactorModule:
                            __instance.thermalReactorUpgrade = true;
                            break;
                        default:
                            // Modded modules (MoreCyclopsUpgrades and friends) listen to this
                            // message, exactly like the vanilla six slot implementation.
                            if (type != TechType.None)
                            {
                                __instance.BroadcastMessage("CyclopsUpgradeModuleChange", type,
                                    SendMessageOptions.DontRequireReceiver);
                            }

                            break;
                    }

                    types[i] = type;
                }

                if (__instance.slotModSFX != null)
                {
                    __instance.slotModSFX.Play();
                }

                __instance.BroadcastMessage("RefreshUpgradeConsoleIcons", types, SendMessageOptions.RequireReceiver);
                return false;
            }
        }

        [HarmonyPatch(typeof(SubRoot), "SetExtraDepth")]
        internal static class SetExtraDepthPatch
        {
            [HarmonyPrefix]
            private static bool Prefix(SubRoot __instance)
            {
                if (!SlotConfig.CyclopsExtraSlots)
                {
                    return true;
                }

                if (__instance.upgradeConsole == null)
                {
                    return false;
                }

                var hull = HullReinforcement;
                float best = 0f;
                Equipment modules = __instance.upgradeConsole.modules;

                for (int i = 1; i <= CyclopsSlotCount; i++)
                {
                    TechType type = modules.GetTechTypeInSlot("Module" + i);
                    if (hull != null && hull.TryGetValue(type, out float depth) && depth > best)
                    {
                        best = depth;
                    }
                }

                var crush = __instance.GetComponent<CrushDamage>();
                if (crush != null)
                {
                    crush.SetExtraCrushDepth(best);
                }

                return false;
            }
        }
    }
}
