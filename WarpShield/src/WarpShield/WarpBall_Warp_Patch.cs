using HarmonyLib;
using UnityEngine;

namespace MAC.WarpShield;

[HarmonyPatch(typeof(WarpBall), "Warp")]
internal class WarpBall_Warp_Patch
{
    [HarmonyPrefix]
    public static bool Prefix(WarpBall __instance, GameObject target, Vector3 position)
    {
        if (target == null)
        {
            return true;
        }

        Player player = target.GetComponent<Player>();
        if (player == null)
        {
            return true;
        }

        if (!WarpShieldConfig.RequireKillValue)
        {
            KnownTech.Add(WarpShieldModule.TechTypeID, true);
        }

        if (player.GetMode() == Player.Mode.LockedPiloting)
        {
            Vehicle vehicle = player.GetVehicle();
            if (vehicle != null && vehicle.modules.GetCount(WarpShieldModule.TechTypeID) > 0)
            {
                return false;
            }
        }

        return true;
    }
}
