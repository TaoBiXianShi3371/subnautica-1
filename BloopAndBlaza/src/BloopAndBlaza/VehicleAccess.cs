using HarmonyLib;
using UnityEngine;

namespace BloopAndBlaza;

/// <summary>
/// Upstream compiled against a publicized Assembly-CSharp, so it read <c>Vehicle.collisionModel</c>
/// (private) directly. In the real assembly the field is reached through a cached Harmony delegate.
/// </summary>
internal static class VehicleAccess
{
    private static readonly AccessTools.FieldRef<Vehicle, GameObject[]> CollisionModelField =
        AccessTools.FieldRefAccess<Vehicle, GameObject[]>("collisionModel");

    /// <summary>The visual collision meshes of a vehicle; may be null for vehicles that do not use them.</summary>
    public static GameObject[] CollisionModel(Vehicle vehicle) => CollisionModelField(vehicle);
}
