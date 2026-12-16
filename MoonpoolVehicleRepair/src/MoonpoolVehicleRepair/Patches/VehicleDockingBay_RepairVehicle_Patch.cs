using HarmonyLib;

namespace MoonpoolVehicleRepair.Patchers;

[HarmonyPatch(typeof(VehicleDockingBay))]
[HarmonyPatch("RepairVehicle")]
public class VehicleDockingBay_RepairVehicle_Patch
{
    private static bool Prefix(VehicleDockingBay __instance)
    {
        if (__instance.GetDockedVehicle() == null || __instance.GetDockedVehicle().liveMixin.IsFullHealth() || !__instance.subRoot.vehicleRepairUpgrade)
        {
            return false;
        }
        __instance.GetDockedVehicle().liveMixin.AddHealth(Main.config.RepairAmount);
        return false;
    }
}
