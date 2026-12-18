using System.Collections.Generic;
using System.Reflection;
using System.Text;
using HarmonyLib;
using UnityEngine;

namespace ImprovedGravTrap;

/// <summary>
/// The upstream DLL was compiled against a publicized Assembly-CSharp and accessed a handful of private /
/// protected game members directly. The real game assemblies hide them, so every one of them goes through a
/// cached Harmony accessor here. Nothing in this class runs on a hot path except the field refs.
/// </summary>
internal static class GameAccess
{
    private static readonly AccessTools.FieldRef<Gravsphere, List<Rigidbody>> AttractableListField =
        AccessTools.FieldRefAccess<Gravsphere, List<Rigidbody>>("attractableList");

    private static readonly MethodInfo AddAttractableMethod =
        AccessTools.Method(typeof(Gravsphere), "AddAttractable", new[] { typeof(Rigidbody) });

    private static readonly MethodInfo DeactivatePadsMethod =
        AccessTools.Method(typeof(Gravsphere), "DeactivatePads");

    private static readonly MethodInfo SetAnimationStateMethod =
        AccessTools.Method(typeof(QuickSlots), "SetAnimationState", new[] { typeof(string) });

    private static readonly AccessTools.FieldRef<StorageContainer, bool> StorageOpenField =
        AccessTools.FieldRefAccess<StorageContainer, bool>("open");

    private static readonly MethodInfo OnClosePDAMethod =
        AccessTools.Method(typeof(StorageContainer), "OnClosePDA", new[] { typeof(PDA) });

    private static readonly AccessTools.FieldRef<PDA, PDA.OnClose> PdaOnCloseField =
        AccessTools.FieldRefAccess<PDA, PDA.OnClose>("onCloseCallback");

    private static readonly AccessTools.FieldRef<GasPod, bool> GasDetonatedField =
        AccessTools.FieldRefAccess<GasPod, bool>("detonated");

    private static readonly AccessTools.FieldRef<GasPod, bool> GasGrabbedField =
        AccessTools.FieldRefAccess<GasPod, bool>("grabbedByPropCannon");

    private static readonly MethodInfo PrepareDetonationMethod =
        AccessTools.Method(typeof(GasPod), "PrepareDetonationTime");

    private static readonly MethodInfo WriteDescriptionMethod =
        AccessTools.Method(typeof(TooltipFactory), "WriteDescription", new[] { typeof(StringBuilder), typeof(string) });

    private static readonly MethodInfo WriteActionMethod =
        AccessTools.Method(typeof(TooltipFactory), "WriteAction", new[] { typeof(StringBuilder), typeof(string), typeof(string) });

    public static List<Rigidbody> AttractableList(Gravsphere sphere) => AttractableListField(sphere);

    public static void AddAttractable(Gravsphere sphere, Rigidbody body) =>
        AddAttractableMethod?.Invoke(sphere, new object[] { body });

    public static void DeactivatePads(Gravsphere sphere) => DeactivatePadsMethod?.Invoke(sphere, null);

    public static void SetAnimationState(QuickSlots slots, string toolName) =>
        SetAnimationStateMethod?.Invoke(slots, new object[] { toolName });

    public static void SetStorageOpen(StorageContainer container, bool open) => StorageOpenField(container) = open;

    public static void CloseStoragePDA(StorageContainer container, PDA pda) =>
        OnClosePDAMethod?.Invoke(container, new object[] { pda });

    public static PDA.OnClose GetOnCloseCallback(PDA pda) => PdaOnCloseField(pda);

    public static void SetOnCloseCallback(PDA pda, PDA.OnClose callback) => PdaOnCloseField(pda) = callback;

    public static bool IsGasDetonated(GasPod pod) => GasDetonatedField(pod);

    public static void SetGasGrabbed(GasPod pod, bool grabbed) => GasGrabbedField(pod) = grabbed;

    public static void PrepareDetonation(GasPod pod) => PrepareDetonationMethod?.Invoke(pod, null);

    public static void WriteDescription(StringBuilder sb, string description) =>
        WriteDescriptionMethod?.Invoke(null, new object[] { sb, description });

    public static void WriteAction(StringBuilder sb, string key, string action) =>
        WriteActionMethod?.Invoke(null, new object[] { sb, key, action });
}
