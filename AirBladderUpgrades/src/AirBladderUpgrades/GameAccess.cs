using HarmonyLib;

namespace AirBladderUpgrades;

/// <summary>
/// Upstream was compiled against a publicized Assembly-CSharp and touched AirBladder's private
/// serialized fields directly. The real game assembly keeps them private, so the same fields are
/// reached through cached Harmony field refs.
/// </summary>
internal static class GameAccess
{
    internal static readonly AccessTools.FieldRef<AirBladder, float> OxygenCapacity =
        AccessTools.FieldRefAccess<AirBladder, float>("oxygenCapacity");

    internal static readonly AccessTools.FieldRef<AirBladder, float> BuoyancyForce =
        AccessTools.FieldRefAccess<AirBladder, float>("buoyancyForce");

    internal static readonly AccessTools.FieldRef<AirBladder, float> Oxygen =
        AccessTools.FieldRefAccess<AirBladder, float>("oxygen");
}
