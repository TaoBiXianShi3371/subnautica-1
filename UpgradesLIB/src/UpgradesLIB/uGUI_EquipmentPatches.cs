using HarmonyLib;

namespace UpgradesLIB;

[HarmonyPatch(typeof(uGUI_Equipment))]
public class uGUI_EquipmentPatches
{
    [HarmonyPatch("Awake")]
    [HarmonyPrefix]
    public static void Awake_Patches(uGUI_Equipment __instance)
    {
        foreach (DataTypes slot in DataTypes.Slots)
        {
            Utilities.CloneSlots(__instance, slot);
        }
    }
}
