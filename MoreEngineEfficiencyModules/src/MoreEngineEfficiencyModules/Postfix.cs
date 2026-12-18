using HarmonyLib;

namespace MoreEngineEfficiencyModules;

[HarmonyPatch(typeof(Vehicle), "OnUpgradeModuleChange")]
internal class Postfix
{
    private static readonly AccessTools.FieldRef<Vehicle, float> EnginePowerRating =
        AccessTools.FieldRefAccess<Vehicle, float>("enginePowerRating");

    [HarmonyPostfix]
    public static void PostUpgradeModuleChange(Vehicle __instance, TechType techType)
    {
        if (__instance == null || __instance.modules == null)
        {
            return;
        }

        if (VehicleUpgraderFix.IsPresent)
        {
            VehicleUpgraderFix.RegisterAll();
            return;
        }

        if (techType != VehiclePowerUpgradeModuleMK2.thisTechType
            && techType != TechType.VehiclePowerUpgradeModule
            && techType != VehiclePowerUpgradeModuleMK3.thisTechType)
        {
            return;
        }

        float rating = 1f + (__instance.modules.GetCount(TechType.VehiclePowerUpgradeModule)
            + 1.75f * __instance.modules.GetCount(VehiclePowerUpgradeModuleMK2.thisTechType)
            + 2.5f * __instance.modules.GetCount(VehiclePowerUpgradeModuleMK3.thisTechType));
        EnginePowerRating(__instance) = rating;

        if (Language.main != null)
        {
            ErrorMessage.AddMessage(Language.main.GetFormat<float>("PowerRatingNowFormat", rating));
        }
    }
}
