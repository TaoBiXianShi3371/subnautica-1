using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace TechPistol;

/// <summary>
/// Accessors for game members that are private in the real Assembly-CSharp and were only
/// directly visible in the upstream build because it compiled against a publicized assembly.
/// </summary>
internal static class GameAccess
{
    private static readonly FieldInfo BatteryChargerCompatibleTechField =
        AccessTools.Field(typeof(BatteryCharger), "compatibleTech");

    private static readonly FieldInfo PowerCellChargerCompatibleTechField =
        AccessTools.Field(typeof(PowerCellCharger), "compatibleTech");

    private static HashSet<TechType> batteryChargerCompatibleTech;
    private static HashSet<TechType> powerCellChargerCompatibleTech;

    public static HashSet<TechType> BatteryChargerCompatibleTech =>
        batteryChargerCompatibleTech ?? (batteryChargerCompatibleTech =
            (HashSet<TechType>)BatteryChargerCompatibleTechField?.GetValue(null) ?? new HashSet<TechType>());

    public static HashSet<TechType> PowerCellChargerCompatibleTech =>
        powerCellChargerCompatibleTech ?? (powerCellChargerCompatibleTech =
            (HashSet<TechType>)PowerCellChargerCompatibleTechField?.GetValue(null) ?? new HashSet<TechType>());
}
