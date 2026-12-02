using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using ModdedArmsHelper.API;
using SeamothArms.ArmPrefabs;

namespace SeamothArms;

/// <summary>
/// Seamoth Arms merged with its former dependency ModdedArmsHelper. The helper's plugin entry did nothing
/// but apply the shared patches, so that step is folded in here and both the patches and the five arms
/// now live in one assembly under the SeamothArms GUID.
/// </summary>
[BepInPlugin("com.senna.seamotharms", "SeamothArms", "2.2.0")]
[BepInProcess("Subnautica.exe")]
[BepInDependency("com.senna.slotextender")]
[BepInDependency("com.snmodding.nautilus")]
internal class SeamothArms_Main : BaseUnityPlugin
{
    private const string GUID = "com.senna.seamotharms";

    internal static ManualLogSource Log;

    internal void Awake()
    {
        Log = Logger;
        Logger.LogInfo("Awake");

        Localization.Register();

        // Formerly ModdedArmsHelper.Awake: apply the shared arm patches first. PatchAll stops at the
        // first failure, so it is guarded so one bad patch class cannot take the whole mod down.
        try
        {
            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), GUID);
        }
        catch (Exception ex)
        {
            Logger.LogError("Harmony patch failed: " + ex.Message);
        }

        var claw = new SeamothClawArmPrefab(null);
        var drill = new SeamothDrillArmPrefab(null);
        var drillMk2 = new SeamothDrillArmMK2Prefab(null);
        var grappling = new SeamothGrapplingArmPrefab(null);
        var propulsion = new SeamothPropulsionArmPrefab(null);
        var torpedo = new SeamothTorpedoArmPrefab(null);

        PDAScannerDeserialize_LegacyUnlock.ClawArm = claw.Info.TechType;
        PDAScannerDeserialize_LegacyUnlock.DrillArm = drill.Info.TechType;
        PDAScannerDeserialize_LegacyUnlock.DrillArmMK2 = drillMk2.Info.TechType;
        PDAScannerDeserialize_LegacyUnlock.GrapplingArm = grappling.Info.TechType;
        PDAScannerDeserialize_LegacyUnlock.PropulsionArm = propulsion.Info.TechType;
        PDAScannerDeserialize_LegacyUnlock.TorpedoArm = torpedo.Info.TechType;

        claw.Patch();
        drill.Patch();
        drillMk2.Patch();
        grappling.Patch();
        propulsion.Patch();
        torpedo.Patch();
    }
}
