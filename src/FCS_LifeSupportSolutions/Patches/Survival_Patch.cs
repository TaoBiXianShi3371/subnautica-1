using FCS_LifeSupportSolutions.Mods.EnergyPillVendingMachine.mono;
using FCS_LifeSupportSolutions.Spawnables;
using HarmonyLib;
using UnityEngine;

namespace FCS_LifeSupportSolutions.Patches
{
    [HarmonyPatch(typeof(Survival))]
    [HarmonyPatch("GetWeaknessSpeedScalar")]
    internal class Survival_GetWeaknessSpeedScalar
    {
        internal static PlayerAdrenaline PlayerAdrenaline;

        [HarmonyPrefix]
        public static bool Prefix(ref Survival __instance, ref float __result)
        {
            if (!QPatch.Configuration.IsEnergyPillVendingMachineEnabled) return true;

            // Never create the component from the speed path: it is created when
            // a pill is eaten, and until then this is a single null check.
            if (PlayerAdrenaline == null || !PlayerAdrenaline.HasAdrenaline) return true;

            // Vanilla returns 1 - (20-food)*0.02 - (20-water)*0.02, so a starving
            // player moves at 0.2x. Adrenaline keeps that at normal speed.
            __result = 1;
            return false;
        }
    }

    /// <summary>
    /// The pills cut oxygen consumption in half while adrenaline is active. The
    /// vanilla breath cost is computed here (depth class + rebreather), so a
    /// postfix multiplier covers every breath without touching the rebreather.
    /// </summary>
    [HarmonyPatch(typeof(Player), "GetOxygenPerBreath")]
    internal static class Player_OxygenPerBreath_Patch
    {
        [HarmonyPostfix]
        private static void Postfix(ref float __result)
        {
            var adrenaline = Survival_GetWeaknessSpeedScalar.PlayerAdrenaline;
            if (adrenaline == null || !adrenaline.HasAdrenaline) return;
            __result *= 0.5f;
        }
    }

    [HarmonyPatch(typeof(Survival))]
    [HarmonyPatch("Eat")]
    internal class Survival_Eat
    {
        [HarmonyPrefix]
        public static void Prefix(ref Survival __instance, ref GameObject useObj, ref bool __result)
        {
            if (!QPatch.Configuration.IsEnergyPillVendingMachineEnabled) return;

            if (useObj == null) return;

            var comp = useObj.GetComponent<PillComponent>();
            if (comp == null) return;

            var adrenaline = Survival_GetWeaknessSpeedScalar.PlayerAdrenaline;
            if (adrenaline == null && Player.main != null)
            {
                adrenaline = Player.main.gameObject.EnsureComponent<PlayerAdrenaline>();
                Survival_GetWeaknessSpeedScalar.PlayerAdrenaline = adrenaline;
            }

            if (adrenaline != null) adrenaline.AddAdrenaline(comp);

            if (Player.main == null) return;

            // Catalyst effect: pull ~80 oxygen straight out of the water.
            Player.main.oxygenMgr.AddOxygen(80f);

            // Vanilla Eat skips food changes while food > 99; the pill's -10
            // side effect must still land, so nudge the value under the guard.
            if (__instance.food > 99f) __instance.food = 99f;
        }
    }
}
