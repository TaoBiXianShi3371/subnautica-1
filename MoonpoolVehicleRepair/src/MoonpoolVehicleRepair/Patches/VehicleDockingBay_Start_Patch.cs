using HarmonyLib;

namespace MoonpoolVehicleRepair.Patchers;

[HarmonyPatch(typeof(VehicleDockingBay))]
[HarmonyPatch("Start")]
public class VehicleDockingBay_Start_Patch
{
    private static void Postfix(VehicleDockingBay __instance)
    {
        if (__instance.subRoot is BaseRoot)
        {
            __instance.subRoot.vehicleRepairUpgrade = true;
            __instance.CancelInvoke("RepairVehicle");
            __instance.InvokeRepeating("RepairVehicle", 0f, 5f);
        }
    }
}
