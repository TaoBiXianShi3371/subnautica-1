using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TessopatherioIsReal;

[HarmonyPatch(typeof(TessopatherioMeleeAttack), "Start")]
public class ________________
{
    [HarmonyPostfix]
    public static void AddLeviathanTestDeath(TessopatherioMeleeAttack __instance)
    {
        Radical.EnsureComponent<_evia_a_Test_ath>(__instance.gameObject);
    }
}
