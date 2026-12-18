using System;
using System.Reflection;

namespace MoreEngineEfficiencyModules;

/// <summary>
/// Optional bridge for UpgradedVehicles. The type is looked up lazily on every call (never caching a miss)
/// so a late-loading UpgradedVehicles plugin is still picked up.
/// </summary>
internal class VehicleUpgraderFix
{
    private const string UpgraderTypeName = "UpgradedVehicles.VehicleUpgrader, UpgradedVehicles";

    private static MethodInfo addEfficiencyBonus;

    private static bool registered;

    private static MethodInfo FindAddEfficiencyBonus()
    {
        if (addEfficiencyBonus != null)
        {
            return addEfficiencyBonus;
        }

        Type upgraderType = Type.GetType(UpgraderTypeName, throwOnError: false, ignoreCase: false);
        if (upgraderType == null)
        {
            return null;
        }

        addEfficiencyBonus = upgraderType.GetMethod("AddEfficiencyBonus", BindingFlags.Static | BindingFlags.Public);
        return addEfficiencyBonus;
    }

    internal static bool IsPresent => FindAddEfficiencyBonus() != null;

    internal static void RegisterAll()
    {
        if (registered || !IsPresent)
        {
            return;
        }

        AddUVEfficiencyBonus(VehiclePowerUpgradeModuleMK2.thisTechType);
        AddUVEfficiencyBonus(VehiclePowerUpgradeModuleMK3.thisTechType);
        registered = true;
    }

    public static bool AddUVEfficiencyBonus(TechType module, bool bForce = false)
    {
        MethodInfo method = FindAddEfficiencyBonus();
        if (method == null)
        {
            return false;
        }

        float bonus;
        if (module == VehiclePowerUpgradeModuleMK2.thisTechType)
        {
            bonus = 1.75f;
            method.Invoke(null, new object[] { VehiclePowerUpgradeModuleMK2.thisTechType, bonus, bForce });
            return true;
        }

        bonus = 2.5f;
        method.Invoke(null, new object[] { VehiclePowerUpgradeModuleMK3.thisTechType, bonus, bForce });
        return true;
    }
}
