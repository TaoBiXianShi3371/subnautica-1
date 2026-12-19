using System.Collections;
using System.Reflection;
using HarmonyLib;

namespace UpgradesLIB;

/// <summary>
/// Cached accessors for game members that the upstream DLL touched through a publicized
/// Assembly-CSharp. The real game assembly keeps them private/protected.
/// </summary>
internal static class GameAccess
{
    public static readonly AccessTools.FieldRef<Equipment, string> EquipmentLabel =
        AccessTools.FieldRefAccess<Equipment, string>("_label");

    public static readonly AccessTools.FieldRef<GhostCrafter, PowerRelay> GhostCrafterPowerRelay =
        AccessTools.FieldRefAccess<GhostCrafter, PowerRelay>("powerRelay");

    public static readonly AccessTools.FieldRef<BatterySource, PowerRelay> BatterySourceConnectedRelay =
        AccessTools.FieldRefAccess<BatterySource, PowerRelay>("connectedRelay");

    public static readonly AccessTools.FieldRef<PlayerTool, bool> SavedIkAimRightArm =
        AccessTools.FieldRefAccess<PlayerTool, bool>("savedIkAimRightArm");

    public static readonly AccessTools.FieldRef<PlayerTool, bool> SavedIkAimLeftArm =
        AccessTools.FieldRefAccess<PlayerTool, bool>("savedIkAimLeftArm");

    public static readonly AccessTools.FieldRef<Crafter, bool> CrafterState =
        AccessTools.FieldRefAccess<Crafter, bool>("_state");

    public static readonly AccessTools.FieldRef<PowerRelay, bool> PowerRelayLastCanConnect =
        AccessTools.FieldRefAccess<PowerRelay, bool>("lastCanConnect");

    public static readonly AccessTools.FieldRef<PowerRelay, bool> PowerRelayIsPowered =
        AccessTools.FieldRefAccess<PowerRelay, bool>("isPowered");

    public static readonly AccessTools.FieldRef<PowerRelay, bool> PowerRelayLastPowered =
        AccessTools.FieldRefAccess<PowerRelay, bool>("lastPowered");

    public static readonly AccessTools.FieldRef<PowerRelay, PowerSystem.Status> PowerRelayPowerStatus =
        AccessTools.FieldRefAccess<PowerRelay, PowerSystem.Status>("powerStatus");

    private static readonly MethodInfo PowerRelayUpdateConnectionAsync =
        AccessTools.Method(typeof(PowerRelay), "UpdateConnectionAsync");

    private static readonly MethodInfo GhostCrafterOpenedSetter =
        AccessTools.PropertySetter(typeof(GhostCrafter), "opened");

    public static IEnumerator PowerRelay_UpdateConnectionAsync(PowerRelay relay)
    {
        return PowerRelayUpdateConnectionAsync?.Invoke(relay, null) as IEnumerator;
    }

    public static void GhostCrafter_SetOpened(GhostCrafter crafter, bool opened)
    {
        GhostCrafterOpenedSetter?.Invoke(crafter, new object[] { opened });
    }
}
